using Microsoft.AspNetCore.Authorization;

using System.Security.Claims;
using Microsoft.AspNetCore.Mvc; 
using Microsoft.EntityFrameworkCore;
using Mwo.Api.Data; using Mwo.Api.Dtos; 
using Mwo.Api.Models; using Mwo.Api.Services;

namespace Mwo.Api.Controllers;

[ApiController,Route("api/workorders"),Authorize(Policy="MwoUser")]
public class WorkOrdersController(MwoDbContext db,WorkOrderService service) : ControllerBase {
 Guid ActorId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
 bool IsSupervisor => User.IsInRole("Mwo.Supervisor");
 bool IsTech => User.IsInRole("Mwo.Technician");

[HttpGet]
public async Task<IActionResult> List([FromQuery] string? status, [FromQuery] string? priority, [FromQuery] string? plant, [FromQuery] bool? overdue, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
{
    var q = db.WorkOrders.AsNoTracking().AsQueryable();
    if (!string.IsNullOrWhiteSpace(status)) q = q.Where(x => x.Status == status);
    if (!string.IsNullOrWhiteSpace(priority)) q = q.Where(x => x.Priority == priority);
    if (!string.IsNullOrWhiteSpace(plant)) q = q.Where(x => x.Plant == plant);
    if (overdue == true) q = q.Where(x => x.DueDate < DateTime.UtcNow.Date && x.Status != "Completed" && x.Status != "Cancelled");
    var total = await q.CountAsync(); var rows = await q.OrderBy(x => x.DueDate).Skip((Math.Max(1, page) - 1) * Math.Clamp(pageSize, 1, 100)).Take(Math.Clamp(pageSize, 1, 100))
        .Select(x => new { x.Id, x.Number, x.Title, x.Priority, x.Status, x.Plant, x.DueDate, x.TechnicianId, x.RequesterId }).ToListAsync();
    return Ok(new { total, page, pageSize, items = rows });

}
 [HttpGet("{id:guid}")]
 public async Task<IActionResult> Get(Guid id) {
  var w=await db.WorkOrders.AsNoTracking().Where(x=>x.Id==id).Select(x=>new{x.Id,x.Number,x.Title,x.Description,x.Category,x.Priority,x.Plant,x.Line,x.AssetTag,x.RequesterId,x.TechnicianId,x.SupervisorId,x.DueDate,x.HoldReason,x.WorkPerformed,x.DowntimeMinutes,x.CompletionNotes,x.Status,x.CreatedAtUtc,x.CompletedAtUtc,x.RowVersion}).SingleOrDefaultAsync();
  return w is null?NotFound():Ok(w);
 }
 [HttpPost]
 public async Task<IActionResult> Create(CreateWorkOrderRequest r) {
  if(!User.IsInRole("Mwo.Requester")&&!IsTech&&!IsSupervisor)return Forbid();
  if(string.IsNullOrWhiteSpace(r.Title)||r.Title.Length>200||string.IsNullOrWhiteSpace(r.Description)||r.Description.Length>4000||!new[]{"Mechanical","Electrical","Hydraulic","Facility"}.Contains(r.Category)||!new[]{"Low","Medium","High","Emergency"}.Contains(r.Priority)||string.IsNullOrWhiteSpace(r.Plant))return BadRequest(new{message="Please provide valid required work-order fields."});
  var w=await service.Create(ActorId,r.Title,r.Description,r.Category,r.Priority,r.Plant);
  return CreatedAtAction(nameof(Get),new{id=w.Id},new{id=w.Id,w.Number,w.Status});
 }
 [HttpPost("{id:guid}/transition")]
 public async Task<IActionResult> Transition(Guid id,TransitionRequest r) {
  try {
   var w=await db.WorkOrders.SingleOrDefaultAsync(x=>x.Id==id); if(w is null)return NotFound();
   var assigned=IsTech && w.TechnicianId==ActorId;
   await service.Transition(id,ActorId,r.Action,r.Comment,r.HoldReason,r.WorkPerformed,r.DowntimeMinutes, r.CompletionNotes,assigned,IsSupervisor);
   return NoContent();
  } catch(KeyNotFoundException e){return NotFound(new{message=e.Message});}
    catch(InvalidOperationException e){return BadRequest(new{message=e.Message});}
    catch(DbUpdateConcurrencyException){return Conflict(new{message="This work order changed. Reload and try again."});}
 }
 [HttpGet("{id:guid}/history")]
 public async Task<IActionResult> History(Guid id) {
  var rows=await db.WorkOrderHistory.AsNoTracking().Where(x=>x.WorkOrderId==id).OrderByDescending(x=>x.OccurredAtUtc).Select(x=>new{x.Id,x.Action,x.FieldName,x.OldValue,x.NewValue,x.Comment,x.OccurredAtUtc,Actor=x.Actor.DisplayName}).ToListAsync();
  return Ok(rows);
 }
}
