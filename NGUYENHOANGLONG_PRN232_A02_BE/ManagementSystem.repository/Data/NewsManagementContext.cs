using ManagementSystem.repository.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystem.repository.Data
{
    public class NewsManagementContext : DbContext
    {
        public NewsManagementContext(DbContextOptions<NewsManagementContext> options)
            : base(options)
        {
        }

        public DbSet<SystemAccount> SystemAccounts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<NewsArticle> NewsArticles { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<NewsTag> NewsTags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SystemAccount>(entity =>
            {
                entity.HasKey(e => e.AccountId);
                entity.Property(e => e.AccountId).ValueGeneratedOnAdd();

                entity.Property(e => e.AccountName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.AccountEmail).IsRequired().HasMaxLength(100);
                entity.Property(e => e.AccountPassword).IsRequired();
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.CategoryId);
                entity.Property(e => e.CategoryId).ValueGeneratedOnAdd();

                entity.Property(e => e.CategoryName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CategoryDescription).HasMaxLength(500);
            });

            modelBuilder.Entity<Tag>(entity =>
            {
                entity.HasKey(e => e.TagID);
                entity.Property(e => e.TagID).ValueGeneratedOnAdd();

                entity.Property(e => e.TagName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Note).HasMaxLength(255);
            });

            modelBuilder.Entity<NewsArticle>(entity =>
            {
                entity.HasKey(e => e.NewsArticleId);
                entity.Property(e => e.NewsArticleId).ValueGeneratedOnAdd();

                entity.Property(e => e.NewsTitle).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Headline).HasMaxLength(500);
                entity.Property(e => e.NewsSource).HasMaxLength(255);

                entity.HasOne(na => na.Category)
                      .WithMany(c => c.NewsArticles)
                      .HasForeignKey(na => na.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(na => na.Author)
                      .WithMany(sa => sa.CreatedNewsArticles)
                      .HasForeignKey(na => na.CreatedById)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(na => na.Updater)
                      .WithMany(sa => sa.UpdatedNewsArticles)
                      .HasForeignKey(na => na.UpdatedById)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<NewsTag>(entity =>
            {
                entity.HasKey(nt => new { nt.NewsArticleId, nt.TagId });

                entity.HasOne(nt => nt.NewsArticle)
                      .WithMany(na => na.NewsTags)
                      .HasForeignKey(nt => nt.NewsArticleId);

                entity.HasOne(nt => nt.Tag)
                      .WithMany(t => t.NewsTags)
                      .HasForeignKey(nt => nt.TagId);
            });
        }
    }
}
