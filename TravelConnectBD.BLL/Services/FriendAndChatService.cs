using Microsoft.EntityFrameworkCore;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Entities;
using TravelConnectBD.DAL.Enums;
using TravelConnectBD.DAL.Interfaces;

namespace TravelConnectBD.BLL.Services;

public class FriendAndChatService : IFriendAndChatService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;

    public FriendAndChatService(IUnitOfWork unitOfWork, INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
    }

    public async Task<ServiceResult<List<TouristDirectoryDto>>> SearchTouristsAsync(
        int currentUserId,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var query = _unitOfWork.Users.Query()
            .AsNoTracking()
            .Where(u => u.Role == UserRole.Tourist && u.UserId != currentUserId && u.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(u => u.FullName.ToLower().Contains(term) || u.Email.ToLower().Contains(term));
        }

        var tourists = await query.OrderBy(u => u.FullName).Take(50).ToListAsync(cancellationToken);

        var friendships = await _unitOfWork.Friendships.Query()
            .AsNoTracking()
            .Where(f => f.RequesterId == currentUserId || f.AddresseeId == currentUserId)
            .ToListAsync(cancellationToken);

        var result = tourists.Select(t =>
        {
            var rel = friendships.FirstOrDefault(f =>
                (f.RequesterId == currentUserId && f.AddresseeId == t.UserId) ||
                (f.AddresseeId == currentUserId && f.RequesterId == t.UserId));

            var status = "None";
            if (rel is not null)
            {
                if (rel.Status == FriendshipStatus.Accepted) status = "Friends";
                else if (rel.Status == FriendshipStatus.Pending)
                    status = rel.RequesterId == currentUserId ? "PendingSent" : "PendingReceived";
            }

            return new TouristDirectoryDto
            {
                UserId = t.UserId,
                FullName = t.FullName,
                ProfilePicture = t.ProfilePicture,
                CurrentLocation = t.CurrentLocation,
                RelationshipStatus = status,
                FriendshipId = rel?.FriendshipId
            };
        }).ToList();

        return ServiceResult<List<TouristDirectoryDto>>.Ok(result);
    }

    public async Task<ServiceResult<List<FriendRequestDto>>> GetPendingRequestsAsync(
        int currentUserId,
        CancellationToken cancellationToken = default)
    {
        var requests = await _unitOfWork.Friendships.Query()
            .AsNoTracking()
            .Include(f => f.Requester)
            .Where(f => f.AddresseeId == currentUserId && f.Status == FriendshipStatus.Pending)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => new FriendRequestDto
            {
                FriendshipId = f.FriendshipId,
                UserId = f.RequesterId,
                FullName = f.Requester.FullName,
                ProfilePicture = f.Requester.ProfilePicture,
                Status = f.Status,
                CreatedAt = f.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return ServiceResult<List<FriendRequestDto>>.Ok(requests);
    }

    public async Task<ServiceResult<List<ConversationSummaryDto>>> GetFriendsAndConversationsAsync(
        int currentUserId,
        CancellationToken cancellationToken = default)
    {
        var friendships = await _unitOfWork.Friendships.Query()
            .AsNoTracking()
            .Include(f => f.Requester)
            .Include(f => f.Addressee)
            .Where(f => f.Status == FriendshipStatus.Accepted &&
                        (f.RequesterId == currentUserId || f.AddresseeId == currentUserId))
            .ToListAsync(cancellationToken);

        var messages = await _unitOfWork.ChatMessages.Query()
            .AsNoTracking()
            .Where(m => m.SenderId == currentUserId || m.ReceiverId == currentUserId)
            .OrderByDescending(m => m.SentAt)
            .ToListAsync(cancellationToken);

        var list = friendships.Select(f =>
        {
            var friend = f.RequesterId == currentUserId ? f.Addressee : f.Requester;
            var convo = messages.Where(m =>
                (m.SenderId == currentUserId && m.ReceiverId == friend.UserId) ||
                (m.SenderId == friend.UserId && m.ReceiverId == currentUserId)).ToList();
            var last = convo.FirstOrDefault();

            return new ConversationSummaryDto
            {
                FriendUserId = friend.UserId,
                FullName = friend.FullName,
                ProfilePicture = friend.ProfilePicture,
                LastMessage = last?.Content,
                LastMessageAt = last?.SentAt,
                UnreadCount = convo.Count(m => m.ReceiverId == currentUserId && !m.IsRead)
            };
        })
        .OrderByDescending(c => c.LastMessageAt ?? DateTime.MinValue)
        .ThenBy(c => c.FullName)
        .ToList();

        return ServiceResult<List<ConversationSummaryDto>>.Ok(list);
    }

    public async Task<ServiceResult<bool>> SendFriendRequestAsync(
        int currentUserId,
        int targetUserId,
        CancellationToken cancellationToken = default)
    {
        if (currentUserId == targetUserId)
            return ServiceResult<bool>.Fail("You cannot send a friend request to yourself.", 400);

        var currentUser = await _unitOfWork.Users.GetByIdAsync(currentUserId, cancellationToken);
        var targetUser = await _unitOfWork.Users.GetByIdAsync(targetUserId, cancellationToken);

        if (currentUser is null || targetUser is null)
            return ServiceResult<bool>.Fail("User not found.", 404);

        if (currentUser.Role != UserRole.Tourist || targetUser.Role != UserRole.Tourist)
            return ServiceResult<bool>.Fail("Friend requests are only available between tourists.", 403);

        var existing = await _unitOfWork.Friendships.Query()
            .FirstOrDefaultAsync(f =>
                (f.RequesterId == currentUserId && f.AddresseeId == targetUserId) ||
                (f.RequesterId == targetUserId && f.AddresseeId == currentUserId),
                cancellationToken);

        if (existing is not null)
        {
            if (existing.Status == FriendshipStatus.Accepted)
                return ServiceResult<bool>.Fail("You are already friends.", 409);
            if (existing.Status == FriendshipStatus.Pending)
                return ServiceResult<bool>.Fail("A friend request is already pending.", 409);

            // Re-send if previously rejected
            existing.RequesterId = currentUserId;
            existing.AddresseeId = targetUserId;
            existing.Status = FriendshipStatus.Pending;
            existing.CreatedAt = DateTime.UtcNow;
            existing.RespondedAt = null;
            _unitOfWork.Friendships.Update(existing);
        }
        else
        {
            await _unitOfWork.Friendships.AddAsync(new Friendship
            {
                RequesterId = currentUserId,
                AddresseeId = targetUserId,
                Status = FriendshipStatus.Pending,
                CreatedAt = DateTime.UtcNow
            }, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _notificationService.CreateNotificationAsync(new CreateNotificationDto
        {
            UserId = targetUserId,
            Title = "New Friend Request",
            Message = $"{currentUser.FullName} sent you a friend request.",
            Type = NotificationType.Social,
            ReferenceId = currentUserId
        }, cancellationToken);

        return ServiceResult<bool>.Ok(true, "Friend request sent.", 201);
    }

    public async Task<ServiceResult<bool>> RespondToFriendRequestAsync(
        int currentUserId,
        int friendshipId,
        bool accept,
        CancellationToken cancellationToken = default)
    {
        var req = await _unitOfWork.Friendships.Query()
            .Include(f => f.Addressee)
            .FirstOrDefaultAsync(f => f.FriendshipId == friendshipId && f.AddresseeId == currentUserId, cancellationToken);

        if (req is null)
            return ServiceResult<bool>.Fail("Friend request not found.", 404);

        if (req.Status != FriendshipStatus.Pending)
            return ServiceResult<bool>.Fail("This request has already been handled.", 400);

        req.Status = accept ? FriendshipStatus.Accepted : FriendshipStatus.Rejected;
        req.RespondedAt = DateTime.UtcNow;
        _unitOfWork.Friendships.Update(req);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (accept)
        {
            await _notificationService.CreateNotificationAsync(new CreateNotificationDto
            {
                UserId = req.RequesterId,
                Title = "Friend Request Accepted",
                Message = $"{req.Addressee.FullName} accepted your friend request.",
                Type = NotificationType.Social,
                ReferenceId = currentUserId
            }, cancellationToken);
        }

        return ServiceResult<bool>.Ok(true, accept ? "Friend request accepted." : "Friend request rejected.");
    }

    public async Task<ServiceResult<bool>> RemoveFriendAsync(
        int currentUserId,
        int friendUserId,
        CancellationToken cancellationToken = default)
    {
        var friendship = await _unitOfWork.Friendships.Query()
            .FirstOrDefaultAsync(f =>
                f.Status == FriendshipStatus.Accepted &&
                ((f.RequesterId == currentUserId && f.AddresseeId == friendUserId) ||
                 (f.RequesterId == friendUserId && f.AddresseeId == currentUserId)),
                cancellationToken);

        if (friendship is null)
            return ServiceResult<bool>.Fail("Friendship not found.", 404);

        _unitOfWork.Friendships.Remove(friendship);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true, "Friend removed.");
    }

    public async Task<ServiceResult<List<ChatMessageDto>>> GetMessagesAsync(
        int currentUserId,
        int friendUserId,
        CancellationToken cancellationToken = default)
    {
        var messages = await _unitOfWork.ChatMessages.Query()
            .AsNoTracking()
            .Include(m => m.Sender)
            .Where(m =>
                (m.SenderId == currentUserId && m.ReceiverId == friendUserId) ||
                (m.SenderId == friendUserId && m.ReceiverId == currentUserId))
            .OrderBy(m => m.SentAt)
            .Select(m => new ChatMessageDto
            {
                MessageId = m.MessageId,
                SenderId = m.SenderId,
                ReceiverId = m.ReceiverId,
                SenderName = m.Sender.FullName,
                Content = m.Content,
                IsRead = m.IsRead,
                SentAt = m.SentAt
            })
            .ToListAsync(cancellationToken);

        return ServiceResult<List<ChatMessageDto>>.Ok(messages);
    }

    public async Task<ServiceResult<ChatMessageDto>> SendMessageAsync(
        int currentUserId,
        SendMessageDto request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
            return ServiceResult<ChatMessageDto>.Fail("Message cannot be empty.", 400);

        var areFriends = await _unitOfWork.Friendships.Query()
            .AnyAsync(f =>
                f.Status == FriendshipStatus.Accepted &&
                ((f.RequesterId == currentUserId && f.AddresseeId == request.ReceiverId) ||
                 (f.RequesterId == request.ReceiverId && f.AddresseeId == currentUserId)),
                cancellationToken);

        if (!areFriends)
            return ServiceResult<ChatMessageDto>.Fail("You can only chat with accepted friends.", 403);

        var sender = await _unitOfWork.Users.GetByIdAsync(currentUserId, cancellationToken);
        if (sender is null)
            return ServiceResult<ChatMessageDto>.Fail("Sender not found.", 404);

        var msg = new ChatMessage
        {
            SenderId = currentUserId,
            ReceiverId = request.ReceiverId,
            Content = request.Content.Trim(),
            IsRead = false,
            SentAt = DateTime.UtcNow
        };

        // One notification per unread conversation, not one per message.
        var alreadyUnread = await _unitOfWork.ChatMessages.Query()
            .AnyAsync(m => m.SenderId == currentUserId && m.ReceiverId == request.ReceiverId && !m.IsRead, cancellationToken);

        await _unitOfWork.ChatMessages.AddAsync(msg, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var preview = msg.Content.Length > 100 ? msg.Content[..100] + "…" : msg.Content;
        await _notificationService.CreateNotificationAsync(new CreateNotificationDto
        {
            UserId = request.ReceiverId,
            Title = $"New message from {sender.FullName}",
            Message = preview,
            Type = NotificationType.Social,
            ReferenceId = currentUserId
        }, cancellationToken);

        if (!alreadyUnread)
        {
            await _notificationService.CreateNotificationAsync(new CreateNotificationDto
            {
                UserId = request.ReceiverId,
                Title = "New message",
                Message = $"{sender.FullName} sent you a message.",
                Type = NotificationType.Social,
                ReferenceId = currentUserId
            }, cancellationToken);
        }

        var dto = new ChatMessageDto
        {
            MessageId = msg.MessageId,
            SenderId = msg.SenderId,
            ReceiverId = msg.ReceiverId,
            SenderName = sender.FullName,
            Content = msg.Content,
            IsRead = msg.IsRead,
            SentAt = msg.SentAt
        };

        return ServiceResult<ChatMessageDto>.Ok(dto, "Message sent.", 201);
    }

    public async Task<ServiceResult<int>> MarkConversationReadAsync(
        int currentUserId,
        int friendUserId,
        CancellationToken cancellationToken = default)
    {
        var unread = await _unitOfWork.ChatMessages.Query()
            .Where(m => m.SenderId == friendUserId && m.ReceiverId == currentUserId && !m.IsRead)
            .ToListAsync(cancellationToken);

        foreach (var m in unread)
        {
            m.IsRead = true;
            _unitOfWork.ChatMessages.Update(m);
        }

        if (unread.Count > 0)
            await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<int>.Ok(unread.Count);
    }

    public async Task<ServiceResult<List<GroupMessageDto>>> GetGroupMessagesAsync(
        int currentUserId,
        int groupId,
        CancellationToken cancellationToken = default)
    {
        var messages = await _unitOfWork.GroupMessages.Query()
            .AsNoTracking()
            .Include(m => m.Sender)
            .Where(m => m.GroupId == groupId)
            .OrderBy(m => m.SentAt)
            .Select(m => new GroupMessageDto
            {
                GroupMessageId = m.GroupMessageId,
                GroupId = m.GroupId,
                SenderId = m.SenderId,
                SenderName = m.Sender.FullName,
                Content = m.Content,
                SentAt = m.SentAt
            })
            .ToListAsync(cancellationToken);

        return ServiceResult<List<GroupMessageDto>>.Ok(messages);
    }

    public async Task<ServiceResult<GroupMessageDto>> SendGroupMessageAsync(
        int currentUserId,
        int groupId,
        SendGroupMessageDto request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
            return ServiceResult<GroupMessageDto>.Fail("Message cannot be empty.", 400);

        var group = await _unitOfWork.Groups.GetByIdAsync(groupId, cancellationToken);
        if (group is null)
            return ServiceResult<GroupMessageDto>.Fail("Group not found.", 404);

        var isMember = group.CreatorId == currentUserId || await _unitOfWork.GroupMembers.Query()
            .AnyAsync(gm => gm.GroupId == groupId && gm.UserId == currentUserId && gm.Status == GroupMemberStatus.Approved, cancellationToken);

        if (!isMember)
            return ServiceResult<GroupMessageDto>.Fail("Only approved group members can send messages.", 403);

        var sender = await _unitOfWork.Users.GetByIdAsync(currentUserId, cancellationToken);
        if (sender is null)
            return ServiceResult<GroupMessageDto>.Fail("Sender not found.", 404);

        var msg = new GroupMessage
        {
            GroupId = groupId,
            SenderId = currentUserId,
            Content = request.Content.Trim(),
            SentAt = DateTime.UtcNow
        };

        await _unitOfWork.GroupMessages.AddAsync(msg, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<GroupMessageDto>.Ok(new GroupMessageDto
        {
            GroupMessageId = msg.GroupMessageId,
            GroupId = msg.GroupId,
            SenderId = msg.SenderId,
            SenderName = sender.FullName,
            Content = msg.Content,
            SentAt = msg.SentAt
        }, "Message sent.", 201);
    }
}
