
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Mwo.Api.Models;
namespace Mwo.Api.Services;
public class TokenService(IConfiguration config) {
 public string Create(User user) {
  var claims = new List<Claim> { new(ClaimTypes.NameIdentifier,user.Id.ToString()), new(ClaimTypes.Name,user.UserName), new("displayName",user.DisplayName) };
  // Roles are loaded by AuthController and passed through the overload below.
  return Build(claims);
 }
 public string Create(User user, IEnumerable<string> roles) {
  var claims = new List<Claim> { new(ClaimTypes.NameIdentifier,user.Id.ToString()), new(ClaimTypes.Name,user.UserName), new("displayName",user.DisplayName) };
  claims.AddRange(roles.Select(r=>new Claim(ClaimTypes.Role,r))); return Build(claims);
 }
 private string Build(IEnumerable<Claim> claims) {
  var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"] ?? Environment.GetEnvironmentVariable("MWO_JWT_KEY")!));
  var token = new JwtSecurityToken(config["Jwt:Issuer"],config["Jwt:Audience"],claims,DateTime.UtcNow,DateTime.UtcNow.AddMinutes(int.TryParse(config["Jwt:ExpiresMinutes"],out var m)?m:60),new SigningCredentials(key,SecurityAlgorithms.HmacSha256));
  return new JwtSecurityTokenHandler().WriteToken(token);
 }
}
