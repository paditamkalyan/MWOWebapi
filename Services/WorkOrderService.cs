
using Microsoft.EntityFrameworkCore;
using Mwo.Api.Data;
using Mwo.Api.Models;
namespace Mwo.Api.Services;
public class WorkOrderService(MwoDbContext db) {
 public async Task<WorkOrder> Create(Guid actor, string title, string description, string category, string priority, string plant) {
  var year=DateTime.UtcNow.Year;
  var count=await db.WorkOrders.CountAsync(x=>x.Number.StartsWith($"MWO-{year}-"));
  var wo=new WorkOrder { Id=Guid.NewGuid(), Number=$"MWO-{year}-{count+1:0000}", Title=title, Description=description, Category=category, Priority=priority, Plant=plant, RequesterId=actor, Status="Draft", CreatedAtUtc=DateTime.UtcNow, UpdatedAtUtc=DateTime.UtcNow };
  db.WorkOrders.Add(wo); db.WorkOrderHistory.Add(new WorkOrderHistory{WorkOrderId=wo.Id,ActorUserId=actor,Action="Created",FieldName="Status",NewValue="Draft",OccurredAtUtc=DateTime.UtcNow});
  await db.SaveChangesAsync(); return wo;
 }
 public async Task Transition(Guid id, Guid actor, string action, string? comment, string? holdReason, string? workPerformed, int? downtime, string? completionNotes, bool isAssignedTech, bool isSupervisor) {
  var w=await db.WorkOrders.SingleOrDefaultAsync(x=>x.Id==id) ?? throw new KeyNotFoundException("Work order not found.");
  var from=w.Status; string to=action switch {
   "Start" when from=="Open" && isAssignedTech => "InProgress",
   "Hold" when from=="InProgress" && isAssignedTech && !string.IsNullOrWhiteSpace(holdReason) => "OnHold",
   "Resume" when from=="OnHold" && isAssignedTech => "InProgress",
   "SubmitForReview" when from=="InProgress" && isAssignedTech && !string.IsNullOrWhiteSpace(workPerformed) && downtime is >=0 and <=10000 => "ReadyForReview",
   "Complete" when from=="ReadyForReview" && isSupervisor && !string.IsNullOrWhiteSpace(completionNotes) => "Completed",
   "SendBack" when from=="ReadyForReview" && isSupervisor && !string.IsNullOrWhiteSpace(comment) => "InProgress",
   "Cancel" when from is not ("Completed" or "Cancelled") && isSupervisor && !string.IsNullOrWhiteSpace(comment) => "Cancelled",
   _ => throw new InvalidOperationException("Transition is not permitted for this user, status or input.")
  };
  if(action=="Hold") w.HoldReason=holdReason;
  if(action=="SubmitForReview"){w.WorkPerformed=workPerformed;w.DowntimeMinutes=downtime;}
  if(action=="Complete"){w.CompletionNotes=completionNotes;w.CompletedAtUtc=DateTime.UtcNow;}
  w.Status=to; w.UpdatedAtUtc=DateTime.UtcNow;
  db.WorkOrderHistory.Add(new WorkOrderHistory{WorkOrderId=id,ActorUserId=actor,Action=action,FieldName="Status",OldValue=from,NewValue=to,Comment=comment ?? holdReason,OccurredAtUtc=DateTime.UtcNow});
  await db.SaveChangesAsync();
 }
}
