using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SecureTodo.Models;
using SecureTodo.Security;
using SecureTodo.Services;

namespace SecureTodo.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthApiController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly TokenService _tokens;

    public AuthApiController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, TokenService tokens)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokens = tokens;
    }

    /// <summary>Логин: e-mail + пароль -> access JWT + refresh-токен.</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            return Unauthorized(new { error = "Неверный e-mail или пароль" });

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);

        if (result.IsLockedOut)
            return StatusCode(StatusCodes.Status423Locked, new { error = "Аккаунт временно заблокирован" });

        if (!result.Succeeded)
            return Unauthorized(new { error = "Неверный e-mail или пароль" });

        // Если включена 2FA — без кода токен не выдаём
        if (await _userManager.GetTwoFactorEnabledAsync(user))
        {
            if (string.IsNullOrWhiteSpace(request.TwoFactorCode))
                return Unauthorized(new { error = "Требуется код 2FA", requiresTwoFactor = true });

            var code = request.TwoFactorCode.Replace(" ", "").Replace("-", "");
            var valid = await _userManager.VerifyTwoFactorTokenAsync(
                user, TokenOptions.DefaultAuthenticatorProvider, code);

            if (!valid)
                return Unauthorized(new { error = "Неверный код 2FA", requiresTwoFactor = true });
        }

        return Ok(await _tokens.IssueTokensAsync(user));
    }

    /// <summary>Обмен refresh-токена на новую пару (ротация).</summary>
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        var response = await _tokens.RefreshAsync(request.RefreshToken);
        if (response == null)
            return Unauthorized(new { error = "Refresh-токен недействителен. Войдите заново." });

        return Ok(response);
    }

    /// <summary>Выход: отзывает переданный refresh-токен.</summary>
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshRequest request)
    {
        await _tokens.RevokeAsync(request.RefreshToken);
        return NoContent();
    }

    /// <summary>Выйти на всех устройствах: отзывает ВСЕ refresh-токены пользователя.</summary>
    [HttpPost("logout-all")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> LogoutAll()
    {
        var userId = User.GetUserId();
        if (userId == null)
            return Unauthorized();

        await _tokens.RevokeAllAsync(userId);
        return NoContent();
    }
}
