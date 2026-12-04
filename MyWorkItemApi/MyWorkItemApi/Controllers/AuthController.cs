using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyWorkItemApi.Models.Dtos;
using MyWorkItemApi.Models.ViewModels;
using MyWorkItemApi.Services;

namespace MyWorkItemApi.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(LoginService loginService, IAuthorizationService authorization) : ControllerBase
{
    [Authorize]
    [HttpGet("session")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<ActionResult<SessionViewModel>> GetSession()
    {
        var access = await authorization.AuthorizeAsync(User, WorkItemsController.ManagementPolicy);
        return Ok(new SessionViewModel
        {
            LoginName = User.Identity?.Name ?? "",
            CanManage = access.Succeeded
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await loginService.AuthenticateAsync(request.LoginName, request.Password, cancellationToken);
        if (user is null)
        {
            return Problem(title: "Invalid account or password", statusCode: StatusCodes.Status401Unauthorized);
        }

        var identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString(CultureInfo.InvariantCulture)),
                new Claim(ClaimTypes.Name, user.LoginName),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            ],
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return NoContent();
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }
}
