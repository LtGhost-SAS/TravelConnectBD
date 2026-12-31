using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.BLL.DTOs;

public class PostDto
{
    public int PostId { get; set; }
    public int UserId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string? AuthorProfilePicture { get; set; }
    public UserRole AuthorRole { get; set; }
    public string Caption { get; set; } = string.Empty;
    public List<string> ImagePaths { get; set; } = new();
    public int LikesCount { get; set; }
    public int CommentsCount { get; set; }
    public bool IsLikedByCurrentUser { get; set; }
    public ReactionType? CurrentUserReaction { get; set; }
    public Dictionary<string, int> ReactionCounts { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<CommentDto> Comments { get; set; } = new();
}

public class CommentDto
{
    public int CommentId { get; set; }
    public int PostId { get; set; }
    public int UserId { get; set; }
    public int? ParentCommentId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string? AuthorProfilePicture { get; set; }
    public string CommentText { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<CommentDto> Replies { get; set; } = new();
}

public class CreatePostDto
{
    public string Caption { get; set; } = string.Empty;
    public List<string> ImagePaths { get; set; } = new();
}

public class UpdatePostDto
{
    public string Caption { get; set; } = string.Empty;
}

public class CreateCommentDto
{
    public string CommentText { get; set; } = string.Empty;
    public int? ParentCommentId { get; set; }
    public string? ImagePath { get; set; }
}

public class LikeToggleResultDto
{
    public bool IsLiked { get; set; }
    public ReactionType? ReactionType { get; set; }
    public int TotalLikes { get; set; }
}

public class CreateReportDto
{
    public ReportTargetType TargetType { get; set; }
    public int TargetId { get; set; }
    public string Reason { get; set; } = string.Empty;
}
