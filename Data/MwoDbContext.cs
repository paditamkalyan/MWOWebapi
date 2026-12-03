
using Microsoft.EntityFrameworkCore;
using Mwo.Api.Models;
namespace Mwo.Api.Data;
public class MwoDbContext(DbContextOptions<MwoDbContext> options) : DbContext(options) {
 public DbSet<User> Users => Set<User>(); public DbSet<Role> Roles => Set<Role>(); public DbSet<UserRole> UserRoles => Set<UserRole>();
 public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>(); public DbSet<WorkOrderHistory> WorkOrderHistory => Set<WorkOrderHistory>();
 public DbSet<WorkOrderComment> WorkOrderComments => Set<WorkOrderComment>(); public DbSet<Attachment> Attachments => Set<Attachment>();
 public DbSet<NotificationOutbox> NotificationOutbox => Set<NotificationOutbox>();
 protected override void OnModelCreating(ModelBuilder b) {
  b.Entity<User>().ToTable("Users").HasKey(x=>x.Id); b.Entity<User>().HasIndex(x=>x.NormalizedUserName).IsUnique();
  b.Entity<Role>().ToTable("Roles").HasKey(x=>x.Id); b.Entity<Role>().HasIndex(x=>x.Name).IsUnique();
  b.Entity<UserRole>().ToTable("UserRoles").HasKey(x=>new{x.UserId,x.RoleId});
  b.Entity<UserRole>().HasOne(x=>x.User).WithMany(x=>x.UserRoles).HasForeignKey(x=>x.UserId);
  b.Entity<UserRole>().HasOne(x=>x.Role).WithMany(x=>x.UserRoles).HasForeignKey(x=>x.RoleId);
  b.Entity<WorkOrder>().ToTable("WorkOrders").HasKey(x=>x.Id);
  b.Entity<WorkOrder>().Property(x=>x.RowVersion).IsRowVersion();
  b.Entity<WorkOrder>().HasIndex(x=>x.Number).IsUnique();
  b.Entity<WorkOrder>().HasOne(x=>x.Requester).WithMany().HasForeignKey(x=>x.RequesterId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<WorkOrder>().HasOne(x=>x.Technician).WithMany().HasForeignKey(x=>x.TechnicianId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<WorkOrder>().HasOne(x=>x.Supervisor).WithMany().HasForeignKey(x=>x.SupervisorId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<WorkOrderHistory>().ToTable("WorkOrderHistory").HasKey(x=>x.Id);
  b.Entity<WorkOrderHistory>().HasOne(x=>x.WorkOrder).WithMany(x=>x.History).HasForeignKey(x=>x.WorkOrderId);
  b.Entity<WorkOrderHistory>().HasOne(x=>x.Actor).WithMany().HasForeignKey(x=>x.ActorUserId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<WorkOrderComment>().ToTable("WorkOrderComments").HasKey(x=>x.Id);
  b.Entity<Attachment>().ToTable("Attachments").HasKey(x=>x.Id);
  b.Entity<NotificationOutbox>().ToTable("NotificationOutbox").HasKey(x=>x.Id);
 }
}
