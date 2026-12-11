using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SecureTodo.Data;
using SecureTodo.Models;
using SecureTodo.Security;
using SecureTodo.Services;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// ───────────── База данных (SQLite) ─────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(config.GetConnectionString("DefaultConnection")));

// ───────────── Задание 1: Identity ─────────────
builder.Services
    .AddIdentity<AppUser, IdentityRole>(options =>
    {
        // пароль: минимум 6 символов, обязательна цифра
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;

        // блокировка: 5 неудачных попыток -> 15 минут
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();   // нужны для 2FA (Authenticator)

// Cookie-схема для Razor Pages
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Login";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;

    // Нужен настоящий 403 Forbidden (а не редирект на AccessDenied)
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        context.Response.ContentType = "text/html; charset=utf-8";
        return context.Response.WriteAsync(
            "<h1>403 Forbidden</h1><p>У вас нет прав для просмотра этой страницы. <a href=\"/\">На главную</a></p>");
    };
});

// Доп. задание (лёгкое): claims в cookie обновляются при КАЖДОМ запросе,
// поэтому смена роли применяется без перелогина (SecurityStampValidator).
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    options.ValidationInterval = TimeSpan.Zero);

// ───────────── Задание 4: JWT ─────────────
var jwt = config.GetSection("Jwt").Get<JwtSettings>()
          ?? throw new InvalidOperationException("В appsettings.json нет секции Jwt");
if (jwt.Key.Length < 32)
    throw new InvalidOperationException("Jwt:Key должен быть не короче 32 символов");

builder.Services.Configure<JwtSettings>(config.GetSection("Jwt"));
builder.Services.AddScoped<TokenService>();

// AddIdentity уже зарегистрировал cookie-схемы (по умолчанию для Razor Pages).
// Добавляем JWT-схему; API-контроллеры явно используют её через [Authorize(AuthenticationSchemes = "Bearer")].
builder.Services.AddAuthentication()
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.MapInboundClaims = false;   // claims остаются "sub", "email", "role"
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateLifetime = true,        // просроченный токен отклоняется
            ClockSkew = TimeSpan.Zero,
            NameClaimType = "email",
            RoleClaimType = "role"
        };
    });

// ───────────── Задание 3: политика и handler ─────────────
builder.Services.AddSingleton<IAuthorizationHandler, CanEditTaskHandler>();
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanEditTask", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.AddRequirements(new CanEditTaskRequirement());
    });
});

// ───────────── Задание 5: CSRF ─────────────
builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");

builder.Services.AddRazorPages(options =>
{
    // глобальная проверка antiforgery-токена для всех POST-запросов
    options.Conventions.ConfigureFilter(new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddControllers();

// ───────────── Swagger с кнопкой Authorize (JWT) ─────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Secure Todo API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Вставьте JWT-токен (слово Bearer писать не нужно)"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ───────────── Seed: роли + админ ─────────────
using (var scope = app.Services.CreateScope())
{
    await DbSeeder.SeedAsync(scope.ServiceProvider);
}

// ───────────── Security headers ─────────────
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers["X-Content-Type-Options"] = "nosniff";
    headers["X-Frame-Options"] = "DENY";
    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

    if (context.Request.IsHttps)
        headers["Strict-Transport-Security"] = "max-age=31536000";

    // Swagger UI использует инлайн-скрипты, поэтому для /swagger CSP не ставим
    if (!context.Request.Path.StartsWithSegments("/swagger"))
    {
        headers["Content-Security-Policy"] =
            "default-src 'self'; " +
            "script-src 'self'; " +
            "style-src 'self'; " +
            "img-src 'self' data:; " +
            "object-src 'none'; " +
            "base-uri 'self'; " +
            "form-action 'self'; " +
            "frame-ancestors 'none'";
    }

    await next();
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();

app.Run();
