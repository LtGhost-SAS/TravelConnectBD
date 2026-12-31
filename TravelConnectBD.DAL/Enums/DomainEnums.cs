namespace TravelConnectBD.DAL.Enums;

public enum UserRole
{
    Tourist = 1,
    TourGuide = 2,
    Manager = 3,
    Admin = 4
}

public enum VerificationStatus
{
    Pending = 1,
    Verified = 2,
    Rejected = 3
}

public enum GroupPrivacyType
{
    Public = 1,
    Private = 2
}

public enum GroupMemberStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Left = 4
}

public enum TourStatus
{
    Upcoming = 1,
    Ongoing = 2,
    Completed = 3,
    Cancelled = 4
}

public enum TourParticipantStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Cancelled = 4
}

public enum ReportTargetType
{
    Post = 1,
    Comment = 2,
    User = 3,
    Group = 4,
    Tour = 5
}

public enum ReportStatus
{
    Pending = 1,
    Reviewed = 2,
    Resolved = 3,
    Dismissed = 4
}

public enum NotificationType
{
    System = 1,
    Booking = 2,
    Tour = 3,
    Group = 4,
    Social = 5,
    Report = 6
}

public enum FriendshipStatus
{
    Pending = 1,
    Accepted = 2,
    Rejected = 3
}

public enum ReactionType
{
    Like = 1,
    Love = 2,
    Haha = 3,
    Wow = 4,
    Sad = 5
}
