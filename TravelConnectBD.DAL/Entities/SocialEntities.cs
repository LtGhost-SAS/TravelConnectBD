using System.ComponentModel.DataAnnotations;
using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.DAL.Entities;

public class Post
{
    [Key]
    public int PostId { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Required, MaxLength(4000)]
    public string Caption { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<PostImage> Images { get; set; } = new List<PostImage>();
    public ICollection<Like> Likes { get; set; } = new List<Like>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}

public class PostImage
{
    [Key]
    public int ImageId { get; set; }

    public int PostId { get; set; }
    public Post Post { get; set; } = null!;

    [Required, MaxLength(500)]
    public string ImagePath { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}

public class Like
{
    [Key]
    public int LikeId { get; set; }

    public int PostId { get; set; }
    public Post Post { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public ReactionType ReactionType { get; set; } = ReactionType.Like;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Comment
{
    [Key]
    public int CommentId { get; set; }

    public int PostId { get; set; }
    public Post Post { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int? ParentCommentId { get; set; }
    public Comment? ParentComment { get; set; }
    public ICollection<Comment> Replies { get; set; } = new List<Comment>();

    [Required, MaxLength(2000)]
    public string CommentText { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ImagePath { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
