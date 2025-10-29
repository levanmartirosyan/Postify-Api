using Microsoft.EntityFrameworkCore;
using Postify_Api.Domain.Entities;
using Postify_Api.Models;

namespace Postify_Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Post> posts {  get; set; }
        public DbSet<Comment> comments { get; set; }
        public DbSet<User> users { get; set; }  
        public DbSet<PostLike> postsLikes { get; set; }
        public DbSet<EmailVerification> EmailVerifications { get; set; }

        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Post>()
                .HasKey(p => p.PostId);

            builder.Entity<Post>()
                .HasOne(p => p.User)
                .WithMany(u => u.Posts)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict); 

            builder.Entity<Post>()
                .HasMany(p => p.Comments)
                .WithOne(c => c.Post)
                .HasForeignKey(c => c.PostId)
                .OnDelete(DeleteBehavior.Cascade); 

            builder.Entity<Post>()
                .HasMany(p => p.Likes)
                .WithOne(pl => pl.Post)
                .HasForeignKey(pl => pl.PostId)
                .OnDelete(DeleteBehavior.Cascade); 

            builder.Entity<Comment>()
                .HasKey(c => c.CommentId);

            builder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict); 

            builder.Entity<PostLike>()
                .HasKey(pl => new { pl.PostId, pl.UserId });

            builder.Entity<PostLike>()
                .HasOne(pl => pl.Post)
                .WithMany(p => p.Likes)
                .HasForeignKey(pl => pl.PostId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PostLike>()
                .HasOne(pl => pl.User)
                .WithMany(u => u.LikedPosts)
                .HasForeignKey(pl => pl.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<EmailVerification>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Email).IsRequired().HasMaxLength(256);
                e.Property(x => x.CodeHash).IsRequired().HasMaxLength(128);

                e.HasIndex(x => new { x.Email, x.IsUsed, x.ExpiresAt });
                e.HasIndex(x => x.CreatedAt);
            });
        }
    }
}
