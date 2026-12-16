
using Microsoft.EntityFrameworkCore;

namespace NeOynasak.Models
{
    public class NeOynasakContext : DbContext
    {
        public NeOynasakContext(DbContextOptions<NeOynasakContext> options)
            : base(options)
        {
        }

        public DbSet<Game> Games { get; set; }
        public DbSet<GameImage> GameImages { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Platform> Platforms { get; set; }
        public DbSet<GameGenre> GameGenres { get; set; }
        public DbSet<GamePlatform> GamePlatforms { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<UserGameStatus> UserGameStatuses { get; set; }

        // Oyun etiketleri
        public DbSet<Tag> Tags { get; set; }
        public DbSet<GameTag> GameTags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<GameImage>()
                .HasKey(gi => gi.ImageID);

            modelBuilder.Entity<GameImage>()
                .HasOne(gi => gi.Game)
                .WithMany(g => g.GameImages)
                .HasForeignKey(gi => gi.GameID);

            modelBuilder.Entity<GameGenre>()
                .HasKey(gg => new { gg.GameID, gg.GenreID });

            modelBuilder.Entity<GamePlatform>()
                .HasKey(gp => new { gp.GameID, gp.PlatformID });

            modelBuilder.Entity<GameGenre>()
                .HasOne<Game>()
                .WithMany()
                .HasForeignKey(gg => gg.GameID);

            modelBuilder.Entity<GamePlatform>()
                .HasOne<Game>()
                .WithMany()
                .HasForeignKey(gp => gp.GameID);

            modelBuilder.Entity<User>()
                .HasKey(u => u.UserID);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Favorite>()
                .HasKey(f => new { f.UserID, f.GameID });

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.User)
                .WithMany()
                .HasForeignKey(f => f.UserID);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Game)
                .WithMany()
                .HasForeignKey(f => f.GameID);

            modelBuilder.Entity<Review>()
                .HasKey(r => r.ReviewID);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserID);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Game)
                .WithMany()
                .HasForeignKey(r => r.GameID);

            modelBuilder.Entity<Game>()
                .HasIndex(g => g.RawgId)
                .IsUnique()
                .HasFilter("[RawgId] IS NOT NULL");

            // Kullanıcı oyun durumları
            modelBuilder.Entity<UserGameStatus>()
                .ToTable("UserGameStatus");

            modelBuilder.Entity<UserGameStatus>()
                .HasKey(s => new { s.UserID, s.GameID });

            modelBuilder.Entity<UserGameStatus>()
                .HasOne(s => s.User)
                .WithMany(u => u.GameStatuses)
                .HasForeignKey(s => s.UserID);

            modelBuilder.Entity<UserGameStatus>()
                .HasOne(s => s.Game)
                .WithMany()
                .HasForeignKey(s => s.GameID);

            // Etiket tablosu
            modelBuilder.Entity<Tag>()
                .HasKey(t => t.TagID);

            modelBuilder.Entity<Tag>()
                .Property(t => t.TagName)
                .IsRequired()
                .HasMaxLength(50);

            // Oyun - etiket çoktan çoğa ilişkisi
            modelBuilder.Entity<GameTag>()
                .HasKey(gt => new { gt.GameID, gt.TagID });

            modelBuilder.Entity<GameTag>()
                .HasOne<Game>()
                .WithMany()
                .HasForeignKey(gt => gt.GameID);

            modelBuilder.Entity<GameTag>()
                .HasOne<Tag>()
                .WithMany()
                .HasForeignKey(gt => gt.TagID);
        }
    }
}
