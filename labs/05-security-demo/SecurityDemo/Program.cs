using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SecurityDemo.Authorization;
using SecurityDemo.Data;
using SecurityDemo.Models;

var builder = WebApplication.CreateBuilder(args);

// ---------- MVC + глобальная CSRF-защита для всех POST/PUT/DELETE ----------
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// Антифоргери: токен для AJAX читаем из заголовка X-CSRF-TOKEN
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
});

// ---------- База данных (SQLite) ----------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// ---------- ASP.NET Core Identity ----------
builder.Services
    .AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        // Остальные требования ослаблены, чтобы удобнее тестировать
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;

        // Блокировка после 5 неудачных попыток на 15 минут
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.HttpOnly = true;               // JS не может прочитать cookie (защита от кражи через XSS)
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// Для демо: смена роли админом применяется сразу (по умолчанию проверка раз в 30 минут)
builder.Services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.Zero);

// ---------- JWT (для API) ----------
// AddIdentity уже настроил cookie-схему по умолчанию; JWT добавляем как вторую схему
builder.Services.AddAuthentication()
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

// ---------- Авторизация: политики ----------
builder.Services.AddSingleton<IAuthorizationHandler, CanEditTaskHandler>();

builder.Services.AddAuthorization(options =>
{
    // Только админ
    options.AddPolicy("RequireAdmin", policy => policy.RequireRole("Admin"));

    // Возраст 18+ (claim "Age" добавляется при регистрации)
    options.AddPolicy("MinimumAge", policy =>
        policy.RequireAuthenticatedUser()
              .RequireAssertion(ctx =>
                  int.TryParse(ctx.User.FindFirst("Age")?.Value, out var age) && age >= 18));

    // Resource-based: редактировать можно только свои задачи (или админ)
    options.AddPolicy("CanEditTask", policy =>
        policy.Requirements.Add(new CanEditTaskRequirement()));
});

var app = builder.Build();

// ---------- Создание БД, ролей и тестовых пользователей ----------
using (var scope = app.Services.CreateScope())
{
    await DbSeeder.SeedAsync(scope.ServiceProvider);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Index");
    app.UseHsts();
}

app.UseHttpsRedirection();

// ---------- Security headers ----------
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;

    // CSP: скрипты, стили и картинки только со своего домена, инлайн-скрипты запрещены
    headers["Content-Security-Policy"] =
        "default-src 'self'; " +
        "script-src 'self'; " +
        "style-src 'self'; " +
        "img-src 'self' data:; " +
        "connect-src 'self'";
    headers["X-Content-Type-Options"] = "nosniff";
    headers["X-Frame-Options"] = "DENY";
    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";

    await next();
});

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();   // Кто ты?
app.UseAuthorization();    // Что тебе можно?

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
