using System.ComponentModel.DataAnnotations;
using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.DAL.Entities;

public class Friendship
{
    [Key]
    public int FriendshipId { get; set; }

    public int RequesterId { get; set; }
    public User Requester { get; set; } = null!;

    public int AddresseeId { get; set; }
    public User Addressee { get; set; } = null!;

    public FriendshipStatus Status { get; set; } = FriendshipStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RespondedAt { get; set; }
}

public class ChatMessage
{
    [Key]
    public int MessageId { get; set; }

    public int SenderId { get; set; }
    public User Sender { get; set; } = null!;

    public int ReceiverId { get; set; }
    public User Receiver { get; set; } = null!;

    [Required, MaxLength(2000)]
    public string Content { get; set; } = string.Empty;

    public bool IsRead { get; set; } = false;

    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}

public class GroupMessage
{
    [Key]
    public int GroupMessageId { get; set; }

    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;

    public int SenderId { get; set; }
    public User Sender { get; set; } = null!;

    [Required, MaxLength(2000)]
    public string Content { get; set; } = string.Empty;

    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}
