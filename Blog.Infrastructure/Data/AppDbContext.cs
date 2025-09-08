using Blog.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
        // Database Tables
        public DbSet<Post> Posts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Comment> Comments { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //modelBuilder.Entity<Post>(entity =>
            //{
            //    // PK
            //    entity.HasKey(p => p.MyId);
            //    entity.HasIndex(p => p.Title).IsUnique();
            //});
            //modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

            //// relations
            //// 1 - M
            //modelBuilder.Entity<Post>().HasOne(p => p.Category)
            //    .WithMany(c => c.Posts)
            //    .HasForeignKey(p => p.CategoryId);
            //// Many to many
            //modelBuilder.Entity<Post>().HasMany(c => c.Comments)
            //    .WithMany(c => c.Post)
            //    .UseingEntity(e => e.ToTable("TableName"));

        }

    }
}
