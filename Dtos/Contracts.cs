
namespace Mwo.Api.Dtos;
public record LoginRequest(string UserName,string Password);
public record CreateWorkOrderRequest(string Title,string Description,string Category,string Priority,string Plant);
public record TransitionRequest(string Action,string? Comment,string? HoldReason,string? WorkPerformed,int? DowntimeMinutes,string? CompletionNotes);
