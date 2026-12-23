using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MiniBank.Controllers;

// Every controller that inherits from this one requires a valid JWT token
[ApiController]
[Authorize]
[Route("api/[controller]")]
public abstract class BankControllerBase : ControllerBase
{
    // The user id comes from the token, never from the request,
    // so one user cannot act on behalf of another
    protected Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
