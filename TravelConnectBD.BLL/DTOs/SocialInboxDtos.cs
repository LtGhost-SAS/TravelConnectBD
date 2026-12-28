using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.BLL.DTOs;

public class TouristDirectoryDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? ProfilePicture { get; set; }
    public string? CurrentLocation { get; set; }
    public string RelationshipStatus { get; set; } = "None"; // None, PendingSent, PendingReceived, Friends
    public int? FriendshipId { get; set; }
}

public class FriendRequestDto
{
    public int FriendshipId { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? ProfilePicture { get; set; }
    public FriendshipStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ConversationSummaryDto
{
    public int FriendUserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? ProfilePicture { get; set; }
    public string? LastMessage { get; set; }
    public DateTime? LastMessageAt { get; set; }
    public int UnreadCount { get; set; }
}

public class ChatMessageDto
{
    public int MessageId { get; set; }
    public int SenderId { get; set; }
    public int ReceiverId { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime SentAt { get; set; }
}

public class SendMessageDto
{
    public int ReceiverId { get; set; }
    public string Content { get; set; } = string.Empty;
}

public class GroupMessageDto
{
    public int GroupMessageId { get; set; }
    public int GroupId { get; set; }
    public int SenderId { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
}

public class SendGroupMessageDto
{
    public string Content { get; set; } = string.Empty;
}
