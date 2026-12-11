using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using QRCoder;
using SecureTodo.Models;

namespace SecureTodo.Pages;

[Authorize]
public class ProfileModel : PageModel
{
    private const string Issuer = "SecureTodo";

    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;

    public ProfileModel(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public string Email { get; private set; } = string.Empty;
    public bool Is2faEnabled { get; private set; }
    public bool ShowSetup { get; private set; }
    public string SharedKey { get; private set; } = string.Empty;
    public string QrCodeDataUri { get; private set; } = string.Empty;

    [TempData]
    public string? Message { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        await LoadStateAsync(user);
        return Page();
    }

    // Кнопка «Включить 2FA»: генерируем ключ и показываем QR-код
    public async Task<IActionResult> OnPostEnableAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        if (await _userManager.GetTwoFactorEnabledAsync(user))
            return RedirectToPage();

        await _userManager.ResetAuthenticatorKeyAsync(user);
        await _signInManager.RefreshSignInAsync(user);   // security stamp изменился — обновляем cookie

        await LoadStateAsync(user);
        await BuildSetupAsync(user);
        return Page();
    }

    // Проверяем код из приложения и включаем 2FA
    public async Task<IActionResult> OnPostVerifyAsync(string? code)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        var key = await _userManager.GetAuthenticatorKeyAsync(user);
        if (string.IsNullOrEmpty(key))
            return RedirectToPage();

        var cleanCode = (code ?? string.Empty).Replace(" ", string.Empty).Replace("-", string.Empty);

        var isValid = await _userManager.VerifyTwoFactorTokenAsync(
            user, _userManager.Options.Tokens.AuthenticatorTokenProvider, cleanCode);

        if (!isValid)
        {
            ModelState.AddModelError(string.Empty, "Неверный код. Проверьте код в приложении и попробуйте снова.");
            await LoadStateAsync(user);
            await BuildSetupAsync(user);
            return Page();
        }

        await _userManager.SetTwoFactorEnabledAsync(user, true);
        await _signInManager.RefreshSignInAsync(user);

        Message = "Двухфакторная аутентификация включена.";
        return RedirectToPage();
    }

    // Кнопка «Отключить 2FA»
    public async Task<IActionResult> OnPostDisableAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        await _userManager.SetTwoFactorEnabledAsync(user, false);
        await _userManager.ResetAuthenticatorKeyAsync(user);
        await _signInManager.RefreshSignInAsync(user);

        Message = "Двухфакторная аутентификация отключена.";
        return RedirectToPage();
    }

    private async Task LoadStateAsync(AppUser user)
    {
        Email = user.Email ?? string.Empty;
        Is2faEnabled = await _userManager.GetTwoFactorEnabledAsync(user);
    }

    private async Task BuildSetupAsync(AppUser user)
    {
        var key = await _userManager.GetAuthenticatorKeyAsync(user);
        if (string.IsNullOrEmpty(key))
        {
            await _userManager.ResetAuthenticatorKeyAsync(user);
            await _signInManager.RefreshSignInAsync(user);
            key = await _userManager.GetAuthenticatorKeyAsync(user);
        }

        SharedKey = FormatKey(key!);

        var uri = $"otpauth://totp/{Uri.EscapeDataString(Issuer)}:{Uri.EscapeDataString(user.Email ?? user.UserName ?? "user")}" +
                  $"?secret={key}&issuer={Uri.EscapeDataString(Issuer)}&digits=6";

        using var generator = new QRCodeGenerator();
        using var qrData = generator.CreateQrCode(uri, QRCodeGenerator.ECCLevel.Q);
        var svg = new SvgQRCode(qrData).GetGraphic(5);

        // data:-URI в <img> — совместимо с CSP (img-src 'self' data:)
        QrCodeDataUri = "data:image/svg+xml;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes(svg));
        ShowSetup = true;
    }

    private static string FormatKey(string key)
    {
        var sb = new StringBuilder();
        for (var i = 0; i < key.Length; i += 4)
        {
            sb.Append(key.AsSpan(i, Math.Min(4, key.Length - i))).Append(' ');
        }
        return sb.ToString().Trim().ToLowerInvariant();
    }
}
