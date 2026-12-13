using Microsoft.EntityFrameworkCore;
using Ethmar.Data.Models;

namespace Ethmar.Data;

public partial class EthmarContext : DbContext
{
    public EthmarContext()
    {
    }

    public EthmarContext(DbContextOptions<EthmarContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Activity> Activities { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Token> Tokens { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UsersActivitiesLog> UsersActivitiesLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Activity>(entity =>
        {
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.Points).HasDefaultValue((byte)1);
            entity.Property(e => e.Title).HasMaxLength(100);
            entity.Property(e => e.Description)
            .HasMaxLength(200)
            .IsRequired(false);

            entity.HasOne(d => d.Category).WithMany(p => p.Activities)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK_Activities_Categories");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.Title).HasMaxLength(150);
        });

        modelBuilder.Entity<Token>(entity =>
        {
            entity.Property(e => e.TokenId).HasColumnName("TokenID");
            entity.Property(e => e.RefreshTokenHash)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Tokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Tokens_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.TelegramUsername, "UQ_Users_TelegramUsername").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TelegramUsername)
                .HasMaxLength(32)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UsersActivitiesLog>(entity =>
        {
            entity.HasKey(e => e.LogId);

            entity.Property(e => e.LogId)
                .HasColumnName("LogID");

            entity.Property(e => e.ActivityId)
                .HasColumnName("ActivityID");

            entity.Property(e => e.Date)
                .HasColumnType("date")
                .HasDefaultValueSql("CAST(GETDATE() AS DATE)");

            entity.Property(e => e.UserId)
                .HasColumnName("UserID");

            entity.HasOne(d => d.Activity)
                .WithMany(p => p.UsersActivitiesLogs)
                .HasForeignKey(d => d.ActivityId)
                .HasConstraintName("FK_UsersActivitiesLogs_Activities");

            entity.HasOne(d => d.User)
                .WithMany(p => p.UsersActivitiesLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UsersActivitiesLogs_Users");

            entity.HasIndex(e => new { e.UserId, e.ActivityId, e.Date })
                .IsUnique()
                .HasDatabaseName("UQ_UsersActivitiesLogs_UserID_ActivityID_Date");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
