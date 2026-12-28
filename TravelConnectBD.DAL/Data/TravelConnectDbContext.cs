using Microsoft.EntityFrameworkCore;
using TravelConnectBD.DAL.Entities;

namespace TravelConnectBD.DAL.Data;

public class TravelConnectDbContext : DbContext
{
    public TravelConnectDbContext(DbContextOptions<TravelConnectDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Tourist> Tourists => Set<Tourist>();
    public DbSet<TourGuide> TourGuides => Set<TourGuide>();
    public DbSet<Manager> Managers => Set<Manager>();
    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Friendship> Friendships => Set<Friendship>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<GroupMessage> GroupMessages => Set<GroupMessage>();

    public DbSet<Post> Posts => Set<Post>();
    public DbSet<PostImage> PostImages => Set<PostImage>();
    public DbSet<Like> Likes => Set<Like>();
    public DbSet<Comment> Comments => Set<Comment>();

    public DbSet<Group> Groups => Set<Group>();
    public DbSet<GroupMember> GroupMembers => Set<GroupMember>();

    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<TourParticipant> TourParticipants => Set<TourParticipant>();

    public DbSet<Destination> Destinations => Set<Destination>();
    public DbSet<DestinationImage> DestinationImages => Set<DestinationImage>();

    public DbSet<Report> Reports => Set<Report>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User & soft-delete filter
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasQueryFilter(u => !u.IsDeleted);
        });

        // One-to-one role profiles
        modelBuilder.Entity<Tourist>(entity =>
        {
            entity.HasIndex(t => t.UserId).IsUnique();
            entity.HasQueryFilter(t => !t.User.IsDeleted);
            entity.HasOne(t => t.User)
                  .WithOne(u => u.TouristProfile)
                  .HasForeignKey<Tourist>(t => t.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TourGuide>(entity =>
        {
            entity.HasIndex(tg => tg.UserId).IsUnique();
            entity.HasQueryFilter(tg => !tg.User.IsDeleted);
            entity.HasOne(tg => tg.User)
                  .WithOne(u => u.TourGuideProfile)
                  .HasForeignKey<TourGuide>(tg => tg.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Manager>(entity =>
        {
            entity.HasIndex(m => m.UserId).IsUnique();
            entity.HasQueryFilter(m => !m.User.IsDeleted);
            entity.HasOne(m => m.User)
                  .WithOne(u => u.ManagerProfile)
                  .HasForeignKey<Manager>(m => m.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasIndex(a => a.UserId).IsUnique();
            entity.HasQueryFilter(a => !a.User.IsDeleted);
            entity.HasOne(a => a.User)
                  .WithOne(u => u.AdminProfile)
                  .HasForeignKey<Admin>(a => a.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasQueryFilter(n => !n.User.IsDeleted);
            entity.HasOne(n => n.User)
                  .WithMany(u => u.Notifications)
                  .HasForeignKey(n => n.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Friendship>(entity =>
        {
            entity.HasIndex(f => new { f.RequesterId, f.AddresseeId }).IsUnique();
            entity.HasQueryFilter(f => !f.Requester.IsDeleted && !f.Addressee.IsDeleted);

            entity.HasOne(f => f.Requester)
                  .WithMany(u => u.FriendRequestsSent)
                  .HasForeignKey(f => f.RequesterId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.Addressee)
                  .WithMany(u => u.FriendRequestsReceived)
                  .HasForeignKey(f => f.AddresseeId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ChatMessage>(entity =>
        {
            entity.HasQueryFilter(m => !m.Sender.IsDeleted && !m.Receiver.IsDeleted);

            entity.HasOne(m => m.Sender)
                  .WithMany(u => u.MessagesSent)
                  .HasForeignKey(m => m.SenderId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.Receiver)
                  .WithMany(u => u.MessagesReceived)
                  .HasForeignKey(m => m.ReceiverId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GroupMessage>(entity =>
        {
            entity.HasQueryFilter(m => !m.Sender.IsDeleted && !m.Group.Creator.IsDeleted);

            entity.HasOne(m => m.Group)
                  .WithMany()
                  .HasForeignKey(m => m.GroupId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(m => m.Sender)
                  .WithMany()
                  .HasForeignKey(m => m.SenderId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Social feed
        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasQueryFilter(p => !p.User.IsDeleted);
            entity.HasOne(p => p.User)
                  .WithMany(u => u.Posts)
                  .HasForeignKey(p => p.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PostImage>(entity =>
        {
            entity.HasQueryFilter(pi => !pi.Post.User.IsDeleted);
            entity.HasOne(pi => pi.Post)
                  .WithMany(p => p.Images)
                  .HasForeignKey(pi => pi.PostId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Like>(entity =>
        {
            entity.HasIndex(l => new { l.PostId, l.UserId }).IsUnique();
            entity.HasQueryFilter(l => !l.User.IsDeleted && !l.Post.User.IsDeleted);

            entity.HasOne(l => l.Post)
                  .WithMany(p => p.Likes)
                  .HasForeignKey(l => l.PostId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(l => l.User)
                  .WithMany(u => u.Likes)
                  .HasForeignKey(l => l.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasQueryFilter(c => !c.User.IsDeleted && !c.Post.User.IsDeleted);
            entity.HasOne(c => c.Post)
                  .WithMany(p => p.Comments)
                  .HasForeignKey(c => c.PostId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.User)
                  .WithMany(u => u.Comments)
                  .HasForeignKey(c => c.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.ParentComment)
                  .WithMany(c => c.Replies)
                  .HasForeignKey(c => c.ParentCommentId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Travel Groups
        modelBuilder.Entity<Group>(entity =>
        {
            entity.HasQueryFilter(g => !g.Creator.IsDeleted);
            entity.HasOne(g => g.Creator)
                  .WithMany(u => u.CreatedGroups)
                  .HasForeignKey(g => g.CreatorId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(g => g.Destination)
                  .WithMany(d => d.Groups)
                  .HasForeignKey(g => g.DestinationId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<GroupMember>(entity =>
        {
            entity.HasIndex(gm => new { gm.GroupId, gm.UserId }).IsUnique();
            entity.HasQueryFilter(gm => !gm.User.IsDeleted && !gm.Group.Creator.IsDeleted);

            entity.HasOne(gm => gm.Group)
                  .WithMany(g => g.Members)
                  .HasForeignKey(gm => gm.GroupId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(gm => gm.User)
                  .WithMany(u => u.GroupMemberships)
                  .HasForeignKey(gm => gm.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Tours & Participation
        modelBuilder.Entity<Tour>(entity =>
        {
            entity.HasQueryFilter(t => !t.TourGuide.User.IsDeleted);
            entity.HasOne(t => t.TourGuide)
                  .WithMany(tg => tg.Tours)
                  .HasForeignKey(t => t.TourGuideId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.Destination)
                  .WithMany(d => d.Tours)
                  .HasForeignKey(t => t.DestinationId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TourParticipant>(entity =>
        {
            entity.HasIndex(tp => new { tp.TourId, tp.UserId }).IsUnique();
            entity.HasQueryFilter(tp => !tp.User.IsDeleted && !tp.Tour.TourGuide.User.IsDeleted);

            entity.HasOne(tp => tp.Tour)
                  .WithMany(t => t.Participants)
                  .HasForeignKey(tp => tp.TourId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(tp => tp.User)
                  .WithMany(u => u.TourParticipations)
                  .HasForeignKey(tp => tp.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Destinations
        modelBuilder.Entity<DestinationImage>(entity =>
        {
            entity.HasOne(di => di.Destination)
                  .WithMany(d => d.Images)
                  .HasForeignKey(di => di.DestinationId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Reports & AuditLogs
        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasQueryFilter(r => !r.Reporter.IsDeleted);
            entity.HasOne(r => r.Reporter)
                  .WithMany(u => u.ReportsSubmitted)
                  .HasForeignKey(r => r.ReporterId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasQueryFilter(al => !al.PerformedByUser.IsDeleted);
            entity.HasOne(al => al.PerformedByUser)
                  .WithMany(u => u.AuditLogsPerformed)
                  .HasForeignKey(al => al.PerformedByUserId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(al => al.TargetUser)
                  .WithMany(u => u.AuditLogsTargeted)
                  .HasForeignKey(al => al.TargetUserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        SeedDestinations(modelBuilder);
    }

    private static void SeedDestinations(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Destination>().HasData(
            new Destination
            {
                DestinationId = 1,
                Name = "Cox's Bazar",
                Description = "The longest natural sea beach in the world, stretching 120 km along the Bay of Bengal.",
                District = "Cox's Bazar",
                Division = "Chattogram",
                Category = "Beach",
                Latitude = 21.4272,
                Longitude = 92.0058,
                BestTimeToVisit = "November to March",
                EstimatedCost = 6000m,
                Attractions = "Laboni Beach, Inani Beach, Himchari National Park, Marine Drive"
            },
            new Destination
            {
                DestinationId = 2,
                Name = "Sajek Valley",
                Description = "Known as the Queen of Hills & Roof of Rangamati, famous for clouds and lush green hills.",
                District = "Rangamati",
                Division = "Chattogram",
                Category = "Hill Station",
                Latitude = 23.3817,
                Longitude = 92.2938,
                BestTimeToVisit = "October to March",
                EstimatedCost = 5500m,
                Attractions = "Ruilui Para, Konglak Para, Helipad Sunset Point"
            },
            new Destination
            {
                DestinationId = 3,
                Name = "Saint Martin's Island",
                Description = "Bangladesh's only coral island, offering crystal-clear blue water and serene beaches.",
                District = "Cox's Bazar",
                Division = "Chattogram",
                Category = "Island",
                Latitude = 20.6277,
                Longitude = 92.3233,
                BestTimeToVisit = "November to February",
                EstimatedCost = 8000m,
                Attractions = "Chera Dwip, Coral Reefs, Coconut Groves"
            },
            new Destination
            {
                DestinationId = 4,
                Name = "Sundarbans",
                Description = "The largest mangrove forest in the world and a UNESCO World Heritage Site, home to the Royal Bengal Tiger.",
                District = "Khulna",
                Division = "Khulna",
                Category = "Forest & Wildlife",
                Latitude = 21.9497,
                Longitude = 89.1833,
                BestTimeToVisit = "November to February",
                EstimatedCost = 9500m,
                Attractions = "Karamjal, Kotka, Hiron Point, Jamtola Beach"
            },
            new Destination
            {
                DestinationId = 5,
                Name = "Bandarban",
                Description = "A scenic hill district featuring Bangladesh's highest peaks, waterfalls, and indigenous culture.",
                District = "Bandarban",
                Division = "Chattogram",
                Category = "Adventure & Hills",
                Latitude = 22.1953,
                Longitude = 92.2184,
                BestTimeToVisit = "October to March",
                EstimatedCost = 5000m,
                Attractions = "Nilgiri, Boga Lake, Nafakhum Waterfall, Golden Temple"
            },
            new Destination
            {
                DestinationId = 6,
                Name = "Sreemangal",
                Description = "The tea capital of Bangladesh, surrounded by rolling tea gardens, rainforests, and haors.",
                District = "Moulvibazar",
                Division = "Sylhet",
                Category = "Nature & Tea Gardens",
                Latitude = 24.3065,
                Longitude = 91.7296,
                BestTimeToVisit = "October to April",
                EstimatedCost = 4000m,
                Attractions = "Lawachara National Park, Baikka Beel, Seven Layer Tea, Madhabpur Lake"
            }
        );

        var seedDate = new DateTime(2026, 12, 28, 0, 0, 0, DateTimeKind.Utc);
        modelBuilder.Entity<DestinationImage>().HasData(
            new DestinationImage { ImageId = 1, DestinationId = 1, ImagePath = "/uploads/destinations/coxs-bazar.jpg", UploadedAt = seedDate },
            new DestinationImage { ImageId = 2, DestinationId = 2, ImagePath = "/uploads/destinations/sajek-valley.jpg", UploadedAt = seedDate },
            new DestinationImage { ImageId = 3, DestinationId = 3, ImagePath = "/uploads/destinations/saint-martins-island.jpg", UploadedAt = seedDate },
            new DestinationImage { ImageId = 4, DestinationId = 4, ImagePath = "/uploads/destinations/sundarbans.jpg", UploadedAt = seedDate },
            new DestinationImage { ImageId = 5, DestinationId = 5, ImagePath = "/uploads/destinations/bandarban.jpg", UploadedAt = seedDate },
            new DestinationImage { ImageId = 6, DestinationId = 6, ImagePath = "/uploads/destinations/sreemangal.jpg", UploadedAt = seedDate }
        );
    }
}
