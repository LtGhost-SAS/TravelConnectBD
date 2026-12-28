using TravelConnectBD.BLL.DTOs;

namespace TravelConnectBD.BLL.Interfaces;

public interface IFriendAndChatService
{
    Task<ServiceResult<List<TouristDirectoryDto>>> SearchTouristsAsync(int currentUserId, string? search, CancellationToken cancellationToken = default);
    Task<ServiceResult<List<FriendRequestDto>>> GetPendingRequestsAsync(int currentUserId, CancellationToken cancellationToken = default);
    Task<ServiceResult<List<ConversationSummaryDto>>> GetFriendsAndConversationsAsync(int currentUserId, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> SendFriendRequestAsync(int currentUserId, int targetUserId, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> RespondToFriendRequestAsync(int currentUserId, int friendshipId, bool accept, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> RemoveFriendAsync(int currentUserId, int friendUserId, CancellationToken cancellationToken = default);

    Task<ServiceResult<List<ChatMessageDto>>> GetMessagesAsync(int currentUserId, int friendUserId, CancellationToken cancellationToken = default);
    Task<ServiceResult<ChatMessageDto>> SendMessageAsync(int currentUserId, SendMessageDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<int>> MarkConversationReadAsync(int currentUserId, int friendUserId, CancellationToken cancellationToken = default);

    Task<ServiceResult<List<GroupMessageDto>>> GetGroupMessagesAsync(int currentUserId, int groupId, CancellationToken cancellationToken = default);
    Task<ServiceResult<GroupMessageDto>> SendGroupMessageAsync(int currentUserId, int groupId, SendGroupMessageDto request, CancellationToken cancellationToken = default);
}
