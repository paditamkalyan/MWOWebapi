
namespace Mwo.Api.Models;

public class User
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = ""; 
    public string NormalizedUserName { get; set; } = "";
    public string Email { get; set; } = ""; 
    public string DisplayName { get; set; } = ""; 
    public string PasswordHash { get; set; } = "";
    public bool IsActive { get; set; } = true; 
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = ""; public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
public class UserRole
{
    public Guid UserId { get; set; }
    public int RoleId { get; set; }
    public User User { get; set; } = null!; 
    public Role Role { get; set; } = null!;
}
public class WorkOrder
{
    public Guid Id { get; set; }
    public string Number { get; set; } = ""; public string Title { get; set; } = ""; public string Description { get; set; } = "";
    public string Category { get; set; } = ""; public string Priority { get; set; } = ""; public string Plant { get; set; } = "";
    public string? Line { get; set; }
    public string? AssetTag { get; set; }
    public Guid RequesterId { get; set; }
    public Guid? TechnicianId { get; set; }
    public Guid? SupervisorId { get; set; }
    public DateTime? DueDate { get; set; }
    public string? HoldReason { get; set; }
    public string? WorkPerformed { get; set; }
    public int? DowntimeMinutes { get; set; }
    public string? CompletionNotes { get; set; }
    public string Status { get; set; } = "Draft";
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public User Requester { get; set; } = null!; public User? Technician { get; set; }
    public User? Supervisor { get; set; }
    public ICollection<WorkOrderHistory> History { get; set; } = new List<WorkOrderHistory>();
}
public class WorkOrderHistory {
 public long Id {get;set;} public Guid WorkOrderId {get;set;} public Guid ActorUserId {get;set;} public string Action {get;set;} = "";
 public string? FieldName {get;set;} public string? OldValue {get;set;} public string? NewValue {get;set;} public string? Comment {get;set;}
 public DateTime OccurredAtUtc {get;set;} public WorkOrder WorkOrder {get;set;} = null!; public User Actor {get;set;} = null!;
}
public class WorkOrderComment { public long Id {get;set;} public Guid WorkOrderId {get;set;} public Guid UserId {get;set;} public string Body {get;set;} = ""; public DateTime CreatedAtUtc {get;set;} }
public class Attachment { public Guid Id {get;set;} public Guid WorkOrderId {get;set;} public Guid UploadedByUserId {get;set;} public string FileName {get;set;} = ""; public string ContentType {get;set;} = ""; public long FileSizeBytes {get;set;} public string StorageKey {get;set;} = ""; public string ScanStatus {get;set;} = "Scanning"; public DateTime UploadedAtUtc {get;set;} public bool IsDeleted {get;set;} }
public class NotificationOutbox { public long Id {get;set;} public string EventKey {get;set;} = ""; public string Recipient {get;set;} = ""; public string Channel {get;set;} = ""; public string PayloadJson {get;set;} = ""; public string Status {get;set;} = "Pending"; public int Attempts {get;set;} public DateTime NextAttemptAtUtc {get;set;} public DateTime CreatedAtUtc {get;set;} }
