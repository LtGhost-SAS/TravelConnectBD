using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.BLL.Interfaces;

public interface ISocialService
{
    Task<ServiceResult<List<PostDto>>> GetFeedAsync(int? currentUserId, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<ServiceResult<List<PostDto>>> GetUserPostsAsync(int userId, int? currentUserId, CancellationToken cancellationToken = default);
    Task<ServiceResult<PostDto>> GetPostByIdAsync(int postId, int? currentUserId, CancellationToken cancellationToken = default);
    Task<ServiceResult<PostDto>> CreatePostAsync(int userId, CreatePostDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<PostDto>> UpdatePostAsync(int postId, int userId, UpdatePostDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> DeletePostAsync(int postId, int userId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<ServiceResult<LikeToggleResultDto>> ToggleLikeAsync(int postId, int userId, ReactionType reaction = ReactionType.Like, CancellationToken cancellationToken = default);
    Task<ServiceResult<CommentDto>> AddCommentAsync(int postId, int userId, CreateCommentDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<CommentDto>> UpdateCommentAsync(int commentId, int userId, CreateCommentDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> DeleteCommentAsync(int commentId, int userId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> SubmitReportAsync(int reporterId, CreateReportDto request, CancellationToken cancellationToken = default);
}
