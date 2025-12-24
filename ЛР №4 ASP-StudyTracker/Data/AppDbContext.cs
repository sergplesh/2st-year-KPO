using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using StudyTracker.Models;

namespace StudyTracker.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserAssignment> UserAssignments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Настройка Course
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Description).HasMaxLength(500);
                entity.Property(c => c.ProfessorName).IsRequired().HasMaxLength(100);

                // Связь с администратором
                entity.HasOne(c => c.Administrator)
                      .WithMany()
                      .HasForeignKey(c => c.AdministratorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Настройка Assignment
            modelBuilder.Entity<Assignment>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Title).IsRequired().HasMaxLength(100);
                entity.Property(a => a.Description).HasMaxLength(500);
                entity.Property(a => a.Deadline).IsRequired();
                entity.Property(a => a.Status).IsRequired();

                entity.HasOne(a => a.Course)
                      .WithMany(c => c.Assignments)
                      .HasForeignKey(a => a.CourseId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Настройка User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.Role).IsRequired();
            });

            // Настройка UserAssignment
            modelBuilder.Entity<UserAssignment>(entity =>
            {
                entity.HasKey(ua => ua.Id);

                entity.HasOne(ua => ua.User)
                      .WithMany(u => u.UserAssignments)
                      .HasForeignKey(ua => ua.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ua => ua.Assignment)
                      .WithMany(a => a.UserAssignments)
                      .HasForeignKey(ua => ua.AssignmentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Настройка связи многие-ко-многим между Course и User
            modelBuilder.Entity<Course>()
                .HasMany(c => c.Students)
                .WithMany(u => u.Courses)
                .UsingEntity(j => j.ToTable("CourseStudents"));

            modelBuilder.Entity<UserAssignment>()
                .HasKey(ua => ua.Id);

            modelBuilder.Entity<UserAssignment>()
                .HasOne(ua => ua.User)
                .WithMany(u => u.UserAssignments)
                .HasForeignKey(ua => ua.UserId);

            modelBuilder.Entity<UserAssignment>()
                .HasOne(ua => ua.Assignment)
                .WithMany(a => a.UserAssignments)
                .HasForeignKey(ua => ua.AssignmentId);
        }

    }
}