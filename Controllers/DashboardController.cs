using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using Mwo.Api.Data;
namespace Mwo.Api.Controllers;
[ApiController,Route("api/dashboard"),Authorize(Policy="MwoUser")]
public class DashboardController(MwoDbContext db):ControllerBase {
 [HttpGet("summary")]
 public async Task<IActionResult> Summary() {
  var statuses=await db.WorkOrders.AsNoTracking().GroupBy(x=>x.Status).Select(g=>new{status=g.Key,count=g.Count()}).ToListAsync();
  var priorities=await db.WorkOrders.AsNoTracking().GroupBy(x=>x.Priority).Select(g=>new{priority=g.Key,count=g.Count()}).ToListAsync();
  var overdue=await db.WorkOrders.CountAsync(x=>x.DueDate<DateTime.UtcNow.Date&&x.Status!="Completed"&&x.Status!="Cancelled");
  return Ok(new{statuses,priorities,overdue});
 }
}
