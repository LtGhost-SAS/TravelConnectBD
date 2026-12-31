using Microsoft.EntityFrameworkCore;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Entities;
using TravelConnectBD.DAL.Enums;
using TravelConnectBD.DAL.Interfaces;

namespace TravelConnectBD.BLL.Services;

public class SocialService : ISocialService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;

    public SocialService(IUnitOfWork unitOfWork, INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
    }

    // Notifications are best-effort: a failure here must never undo the action itself.
    private async Task NotifyAsync(int userId, string title, string message, NotificationType type, int? referenceId, CancellationToken cancellationToken)
    {
        try
        {
            await _notificationService.CreateNotificationAsync(new CreateNotificationDto
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                ReferenceId = referenceId
            }, cancellationToken);
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
        }
    }

    public async Task<ServiceResult<List<PostDto>>> GetFeedAsync(
        int? currentUserId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var posts = await _unitOfWork.Posts.Query()
            .AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.Images)
            .Include(p => p.Likes)
            .Include(p => p.Comments).ThenInclude(c => c.User)
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return ServiceResult<List<PostDto>>.Ok(posts.Select(p => MapPost(p, currentUserId)).ToList());
    }

    public async Task<ServiceResult<List<PostDto>>> GetUserPostsAsync(
        int userId,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var posts = await _unitOfWork.Posts.Query()
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .Include(p => p.User)
            .Include(p => p.Images)
            .Include(p => p.Likes)
            .Include(p => p.Comments).ThenInclude(c => c.User)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        return ServiceResult<List<PostDto>>.Ok(posts.Select(p => MapPost(p, currentUserId)).ToList());
    }

    public async Task<ServiceResult<PostDto>> GetPostByIdAsync(
        int postId,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var post = await _unitOfWork.Posts.Query()
            .AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.Images)
            .Include(p => p.Likes)
            .Include(p => p.Comments).ThenInclude(c => c.User)
            .FirstOrDefaultAsync(p => p.PostId == postId, cancellationToken);

        if (post is null)
        {
            return ServiceResult<PostDto>.Fail("Post not found.", 404);
        }

        return ServiceResult<PostDto>.Ok(MapPost(post, currentUserId));
    }

    public async Task<ServiceResult<PostDto>> CreatePostAsync(
        int userId,
        CreatePostDto request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Caption) && request.ImagePaths.Count == 0)
        {
            return ServiceResult<PostDto>.Fail("Post must contain a caption or at least one image.", 400);
        }

        var post = new Post
        {
            UserId = userId,
            Caption = request.Caption?.Trim() ?? string.Empty,
            CreatedAt = DateTime.UtcNow,
            Images = request.ImagePaths.Select(path => new PostImage
            {
                ImagePath = path,
                UploadedAt = DateTime.UtcNow
            }).ToList()
        };

        await _unitOfWork.Posts.AddAsync(post, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetPostByIdAsync(post.PostId, userId, cancellationToken);
    }

    public async Task<ServiceResult<PostDto>> UpdatePostAsync(
        int postId,
        int userId,
        UpdatePostDto request,
        CancellationToken cancellationToken = default)
    {
        var post = await _unitOfWork.Posts.GetByIdAsync(postId, cancellationToken);
        if (post is null)
        {
            return ServiceResult<PostDto>.Fail("Post not found.", 404);
        }

        if (post.UserId != userId)
        {
            return ServiceResult<PostDto>.Fail("You can only edit your own posts.", 403);
        }

        if (string.IsNullOrWhiteSpace(request.Caption))
        {
            return ServiceResult<PostDto>.Fail("Caption cannot be empty.", 400);
        }

        post.Caption = request.Caption.Trim();
        post.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Posts.Update(post);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetPostByIdAsync(postId, userId, cancellationToken);
    }

    public async Task<ServiceResult<bool>> DeletePostAsync(
        int postId,
        int userId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var post = await _unitOfWork.Posts.GetByIdAsync(postId, cancellationToken);
        if (post is null)
        {
            return ServiceResult<bool>.Fail("Post not found.", 404);
        }

        if (post.UserId != userId && !isAdmin)
        {
            return ServiceResult<bool>.Fail("You can only delete your own posts.", 403);
        }

        _unitOfWork.Posts.Remove(post);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Ok(true, "Post deleted.");
    }

    public async Task<ServiceResult<LikeToggleResultDto>> ToggleLikeAsync(
        int postId,
        int userId,
        ReactionType reaction = ReactionType.Like,
        CancellationToken cancellationToken = default)
    {
        var post = await _unitOfWork.Posts.GetByIdAsync(postId, cancellationToken);
        if (post is null)
        {
            return ServiceResult<LikeToggleResultDto>.Fail("Post not found.", 404);
        }

        var existingLike = await _unitOfWork.Likes.FirstOrDefaultAsync(
            l => l.PostId == postId && l.UserId == userId,
            cancellationToken);

        bool isLiked;
        ReactionType? activeReaction = null;
        if (existingLike is not null)
        {
            if (existingLike.ReactionType == reaction)
            {
                _unitOfWork.Likes.Remove(existingLike);
                isLiked = false;
            }
            else
            {
                existingLike.ReactionType = reaction;
                _unitOfWork.Likes.Update(existingLike);
                isLiked = true;
                activeReaction = reaction;
            }
        }
        else
        {
            await _unitOfWork.Likes.AddAsync(new Like
            {
                PostId = postId,
                UserId = userId,
                ReactionType = reaction,
                CreatedAt = DateTime.UtcNow
            }, cancellationToken);
            isLiked = true;
            activeReaction = reaction;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var totalLikes = await _unitOfWork.Likes.Query()
            .CountAsync(l => l.PostId == postId, cancellationToken);

        if (isLiked && post.UserId != userId)
        {
            var liker = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
            await NotifyAsync(post.UserId, $"New {reaction} on your post",
                $"{liker?.FullName ?? "Someone"} reacted ({reaction}) to your post.", NotificationType.Social, postId, cancellationToken);
        }

        return ServiceResult<LikeToggleResultDto>.Ok(new LikeToggleResultDto
        {
            IsLiked = isLiked,
            ReactionType = activeReaction,
            TotalLikes = totalLikes
        });
    }

    public async Task<ServiceResult<CommentDto>> AddCommentAsync(
        int postId,
        int userId,
        CreateCommentDto request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.CommentText) && string.IsNullOrWhiteSpace(request.ImagePath))
        {
            return ServiceResult<CommentDto>.Fail("Comment text or photo is required.", 400);
        }

        var post = await _unitOfWork.Posts.GetByIdAsync(postId, cancellationToken);
        if (post is null)
        {
            return ServiceResult<CommentDto>.Fail("Post not found.", 404);
        }

        Comment? parent = null;
        if (request.ParentCommentId.HasValue)
        {
            parent = await _unitOfWork.Comments.GetByIdAsync(request.ParentCommentId.Value, cancellationToken);
            if (parent is null || parent.PostId != postId)
            {
                return ServiceResult<CommentDto>.Fail("The comment you are replying to was not found.", 404);
            }
        }

        var comment = new Comment
        {
            PostId = postId,
            UserId = userId,
            ParentCommentId = request.ParentCommentId,
            CommentText = request.CommentText?.Trim() ?? string.Empty,
            ImagePath = request.ImagePath,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Comments.AddAsync(comment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        var authorName = user?.FullName ?? "Someone";

        if (parent is not null && parent.UserId != userId)
        {
            await NotifyAsync(parent.UserId, "New reply to your comment",
                $"{authorName} replied: \"{Shorten(comment.CommentText)}\"", NotificationType.Social, postId, cancellationToken);
        }
        if (post.UserId != userId && post.UserId != parent?.UserId)
        {
            await NotifyAsync(post.UserId, "New comment on your post",
                $"{authorName} commented: \"{Shorten(comment.CommentText)}\"", NotificationType.Social, postId, cancellationToken);
        }

        return ServiceResult<CommentDto>.Ok(new CommentDto
        {
            CommentId = comment.CommentId,
            PostId = comment.PostId,
            UserId = comment.UserId,
            ParentCommentId = comment.ParentCommentId,
            AuthorName = user?.FullName ?? "Traveler",
            AuthorProfilePicture = user?.ProfilePicture,
            CommentText = comment.CommentText,
            ImagePath = comment.ImagePath,
            CreatedAt = comment.CreatedAt
        }, "Comment added.", 201);
    }

    public async Task<ServiceResult<CommentDto>> UpdateCommentAsync(
        int commentId,
        int userId,
        CreateCommentDto request,
        CancellationToken cancellationToken = default)
    {
        var comment = await _unitOfWork.Comments.Query()
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.CommentId == commentId, cancellationToken);

        if (comment is null)
        {
            return ServiceResult<CommentDto>.Fail("Comment not found.", 404);
        }

        if (comment.UserId != userId)
        {
            return ServiceResult<CommentDto>.Fail("You can only edit your own comments.", 403);
        }

        if (string.IsNullOrWhiteSpace(request.CommentText) && string.IsNullOrWhiteSpace(request.ImagePath))
        {
            return ServiceResult<CommentDto>.Fail("Comment text or photo is required.", 400);
        }

        comment.CommentText = request.CommentText.Trim();
        comment.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Comments.Update(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<CommentDto>.Ok(new CommentDto
        {
            CommentId = comment.CommentId,
            PostId = comment.PostId,
            UserId = comment.UserId,
            AuthorName = comment.User.FullName,
            AuthorProfilePicture = comment.User.ProfilePicture,
            CommentText = comment.CommentText,
            CreatedAt = comment.CreatedAt,
            UpdatedAt = comment.UpdatedAt
        }, "Comment updated.");
    }

    public async Task<ServiceResult<bool>> DeleteCommentAsync(
        int commentId,
        int userId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var comment = await _unitOfWork.Comments.GetByIdAsync(commentId, cancellationToken);
        if (comment is null)
        {
            return ServiceResult<bool>.Fail("Comment not found.", 404);
        }

        if (comment.UserId != userId && !isAdmin)
        {
            return ServiceResult<bool>.Fail("You can only delete your own comments.", 403);
        }

        _unitOfWork.Comments.Remove(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Ok(true, "Comment deleted.");
    }

    public async Task<ServiceResult<bool>> SubmitReportAsync(
        int reporterId,
        CreateReportDto request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Reason))
        {
            return ServiceResult<bool>.Fail("Reason is required.", 400);
        }

        await _unitOfWork.Reports.AddAsync(new Report
        {
            ReporterId = reporterId,
            TargetType = request.TargetType,
            TargetId = request.TargetId,
            Reason = request.Reason.Trim(),
            Status = ReportStatus.Pending,
            CreatedAt = DateTime.UtcNow
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true, "Report submitted.", 201);
    }

    private static PostDto MapPost(Post post, int? currentUserId) => new()
    {
        PostId = post.PostId,
        UserId = post.UserId,
        AuthorName = post.User?.FullName ?? "Deleted User",
        AuthorProfilePicture = post.User?.ProfilePicture,
        AuthorRole = post.User?.Role ?? UserRole.Tourist,
        Caption = post.Caption,
        ImagePaths = post.Images.OrderBy(i => i.ImageId).Select(i => i.ImagePath).ToList(),
        LikesCount = post.Likes.Count,
        CommentsCount = post.Comments.Count,
        IsLikedByCurrentUser = currentUserId.HasValue && post.Likes.Any(l => l.UserId == currentUserId.Value),
        CurrentUserReaction = currentUserId.HasValue
            ? post.Likes.FirstOrDefault(l => l.UserId == currentUserId.Value)?.ReactionType
            : null,
        ReactionCounts = post.Likes
            .GroupBy(l => l.ReactionType.ToString())
            .ToDictionary(g => g.Key, g => g.Count()),
        CreatedAt = post.CreatedAt,
        UpdatedAt = post.UpdatedAt,
        Comments = post.Comments
            .Where(c => c.ParentCommentId == null)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new CommentDto
            {
                CommentId = c.CommentId,
                PostId = c.PostId,
                UserId = c.UserId,
                ParentCommentId = null,
                AuthorName = c.User?.FullName ?? "Deleted User",
                AuthorProfilePicture = c.User?.ProfilePicture,
                CommentText = c.CommentText,
                ImagePath = c.ImagePath,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
                Replies = post.Comments
                    .Where(r => r.ParentCommentId == c.CommentId)
                    .OrderBy(r => r.CreatedAt)
                    .Select(r => new CommentDto
                    {
                        CommentId = r.CommentId,
                        PostId = r.PostId,
                        UserId = r.UserId,
                        ParentCommentId = r.ParentCommentId,
                        AuthorName = r.User?.FullName ?? "Deleted User",
                        AuthorProfilePicture = r.User?.ProfilePicture,
                        CommentText = r.CommentText,
                        ImagePath = r.ImagePath,
                        CreatedAt = r.CreatedAt,
                        UpdatedAt = r.UpdatedAt
                    }).ToList()
            }).ToList()
    };

    private static string Shorten(string text) => text.Length <= 60 ? text : text[..57] + "...";
}
