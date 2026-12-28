using TravelConnectBD.DAL.Data;
using TravelConnectBD.DAL.Entities;
using TravelConnectBD.DAL.Interfaces;

namespace TravelConnectBD.DAL.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly TravelConnectDbContext _context;

    public UnitOfWork(TravelConnectDbContext context)
    {
        _context = context;
        Users = new Repository<User>(context);
        Tourists = new Repository<Tourist>(context);
        TourGuides = new Repository<TourGuide>(context);
        Managers = new Repository<Manager>(context);
        Admins = new Repository<Admin>(context);
        Notifications = new Repository<Notification>(context);
        Friendships = new Repository<Friendship>(context);
        ChatMessages = new Repository<ChatMessage>(context);
        GroupMessages = new Repository<GroupMessage>(context);
        Posts = new Repository<Post>(context);
        PostImages = new Repository<PostImage>(context);
        Likes = new Repository<Like>(context);
        Comments = new Repository<Comment>(context);
        Groups = new Repository<Group>(context);
        GroupMembers = new Repository<GroupMember>(context);
        Tours = new Repository<Tour>(context);
        TourParticipants = new Repository<TourParticipant>(context);
        Destinations = new Repository<Destination>(context);
        DestinationImages = new Repository<DestinationImage>(context);
        Reports = new Repository<Report>(context);
        AuditLogs = new Repository<AuditLog>(context);
    }

    public IRepository<User> Users { get; }
    public IRepository<Tourist> Tourists { get; }
    public IRepository<TourGuide> TourGuides { get; }
    public IRepository<Manager> Managers { get; }
    public IRepository<Admin> Admins { get; }
    public IRepository<Notification> Notifications { get; }
    public IRepository<Friendship> Friendships { get; }
    public IRepository<ChatMessage> ChatMessages { get; }
    public IRepository<GroupMessage> GroupMessages { get; }
    public IRepository<Post> Posts { get; }
    public IRepository<PostImage> PostImages { get; }
    public IRepository<Like> Likes { get; }
    public IRepository<Comment> Comments { get; }
    public IRepository<Group> Groups { get; }
    public IRepository<GroupMember> GroupMembers { get; }
    public IRepository<Tour> Tours { get; }
    public IRepository<TourParticipant> TourParticipants { get; }
    public IRepository<Destination> Destinations { get; }
    public IRepository<DestinationImage> DestinationImages { get; }
    public IRepository<Report> Reports { get; }
    public IRepository<AuditLog> AuditLogs { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);

    public void Dispose() => _context.Dispose();
}
