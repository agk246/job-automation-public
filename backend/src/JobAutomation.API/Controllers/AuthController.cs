using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace JobAutomation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    ITokenService tokenService,
    IAutomationService automation,
    IAppDbContext db) : ControllerBase
{
  private string UserId =>
      User.FindFirstValue(ClaimTypes.NameIdentifier)!;

  // DELETE /api/auth/linkedin-session  — clears saved session so a different account can log in
  [Authorize]
  [HttpDelete("linkedin-session")]
  public async Task<IActionResult> ClearLinkedInSession()
  {
    await automation.ClearLinkedInSessionAsync(UserId);
    return Ok(new { message = "LinkedIn session cleared." });
  }

  // POST /api/auth/linkedin-login
  [Authorize]
  [HttpPost("linkedin-login")]
  public async Task<IActionResult> LinkedInLogin(
      [FromBody] LinkedInLoginRequest req, CancellationToken ct)
  {
    var (success, cookie, error) = await automation.LoginWithCredentialsAsync(req.Email, req.Password, UserId, ct);

    if (success)
    {
      // Persist the li_at cookie so job search can use it
      if (!string.IsNullOrWhiteSpace(cookie))
      {
        var settings = await db.UserSettings
            .FirstOrDefaultAsync(s => s.UserId == UserId, ct);

        if (settings is null)
        {
          settings = new UserSettings { UserId = UserId };
          db.UserSettings.Add(settings);
        }

        settings.LinkedInCookie = cookie;
        settings.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
      }

      return Ok(new { success = true });
    }

    if (error == "needs-2fa")
      return Ok(new { success = false, error = "needs-2fa" });

    return Ok(new { success = false, error = error ?? "Login failed." });
  }

  // POST /api/auth/validate-cookie
  [HttpPost("validate-cookie")]
  public async Task<IActionResult> ValidateCookie(
      [FromBody] ValidateCookieRequest req, CancellationToken ct)
  {
    var valid = await automation.ValidateCookieAsync(req.Cookie, ct);
    return Ok(new { valid });
  }

  [HttpPost("register")]
  public async Task<IActionResult> Register([FromBody] RegisterRequest req)
  {
    var user = new AppUser
    {
      Email = req.Email,
      UserName = req.Email,
      FirstName = req.FirstName,
      LastName = req.LastName,
    };

    var result = await userManager.CreateAsync(user, req.Password);
    if (!result.Succeeded)
      return BadRequest(result.Errors);

    await userManager.AddToRoleAsync(user, "User");
    return Ok(new { message = "Registration successful." });
  }

  [HttpPost("login")]
  public async Task<IActionResult> Login([FromBody] LoginRequest req)
  {
    var user = await userManager.FindByEmailAsync(req.Email);
    if (user is null) return Unauthorized("Invalid credentials.");

    var result = await signInManager.CheckPasswordSignInAsync(user, req.Password, lockoutOnFailure: false);
    if (!result.Succeeded) return Unauthorized("Invalid credentials.");

    var roles = await userManager.GetRolesAsync(user);
    var token = tokenService.GenerateAccessToken(user, roles);
    var refresh = tokenService.GenerateRefreshToken();

    var settings = await db.UserSettings
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.UserId == user.Id, default);

    var hasLinkedInSetup = !string.IsNullOrWhiteSpace(settings?.LinkedInCookie);

    return Ok(new
    {
      accessToken = token,
      refreshToken = refresh,
      expiresIn = 3600,
      user = new { user.Id, user.Email, user.FirstName, user.LastName, roles, hasLinkedInSetup }
    });
  }

  [HttpGet("me")]
  [Microsoft.AspNetCore.Authorization.Authorize]
  public async Task<IActionResult> Me()
  {
    var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    var user = await userManager.FindByIdAsync(userId!);
    if (user is null) return Unauthorized();

    var roles = await userManager.GetRolesAsync(user);

    var settings = await db.UserSettings
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.UserId == userId, default);

    var hasLinkedInSetup = !string.IsNullOrWhiteSpace(settings?.LinkedInCookie);

    return Ok(new { user.Id, user.Email, user.FirstName, user.LastName, roles, hasLinkedInSetup });
  }
}

public record RegisterRequest(string Email, string Password, string FirstName, string LastName);
public record LoginRequest(string Email, string Password);
public record LinkedInLoginRequest(string Email, string Password);
public record ValidateCookieRequest(string Cookie);
