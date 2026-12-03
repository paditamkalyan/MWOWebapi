using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Mwo.Api.Data; using Mwo.Api.Dtos; using Mwo.Api.Services;
namespace Mwo.Api.Controllers;
[ApiController,Route("api/auth")]
public class AuthController(MwoDbContext db,TokenService tokens) : ControllerBase {
 [HttpPost("login"),AllowAnonymous]
 public async Task<IActionResult> Login(LoginRequest request) {
  var user=await db.Users.Include(x=>x.UserRoles).ThenInclude(x=>x.Role).SingleOrDefaultAsync(x=>x.NormalizedUserName==request.UserName.ToUpper() && x.IsActive);
  if(user is null || new PasswordHasher<Mwo.Api.Models.User>().VerifyHashedPassword(user,user.PasswordHash,request.Password)==PasswordVerificationResult.Failed) 
            return Unauthorized(new{message="Invalid username or password."});
  var roles=user.UserRoles.Select(x=>x.Role.Name).ToArray();
  if(!roles.Any(x=>x.StartsWith("Mwo."))) 
    return StatusCode(403,new{message="No MWO role assigned."});
  return Ok(new{accessToken=tokens.Create(user,roles),user=new{id=user.Id,userName=user.UserName,displayName=user.DisplayName,roles}});
 }
 [HttpGet("me"),Authorize(Policy="MwoUser")]
 public async Task<IActionResult> Me() {
  var id=Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
  var u=await db.Users.Include(x=>x.UserRoles).ThenInclude(x=>x.Role).SingleAsync(x=>x.Id==id);
  return Ok(new{id=u.Id,userName=u.UserName,displayName=u.DisplayName,roles=u.UserRoles.Select(x=>x.Role.Name)});
 }
}
