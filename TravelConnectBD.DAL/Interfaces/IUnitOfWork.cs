using TravelConnectBD.DAL.Entities;

namespace TravelConnectBD.DAL.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Tourist> Tourists { get; }
    IRepository<TourGuide> TourGuides { get; }
    IRepository<Manager> Managers { get; }
    IRepository<Admin> Admins { get; }
    IRepository<Notification> Notifications { get; }
    IRepository<Friendship> Friendships { get; }
    IRepository<ChatMessage> ChatMessages { get; }
    IRepository<GroupMessage> GroupMessages { get; }
    IRepository<Post> Posts { get; }
    IRepository<PostImage> PostImages { get; }
    IRepository<Like> Likes { get; }
    IRepository<Comment> Comments { get; }
    IRepository<Group> Groups { get; }
    IRepository<GroupMember> GroupMembers { get; }
    IRepository<Tour> Tours { get; }
    IRepository<TourParticipant> TourParticipants { get; }
    IRepository<Destination> Destinations { get; }
    IRepository<DestinationImage> DestinationImages { get; }
    IRepository<Report> Reports { get; }
    IRepository<AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
