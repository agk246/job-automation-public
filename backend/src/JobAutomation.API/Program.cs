using Hangfire;
using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Application.Jobs;
using JobAutomation.AI;
using JobAutomation.Application;
using JobAutomation.Automation;
using JobAutomation.Infrastructure;
using JobAutomation.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;
using System.Text;

// ── Serilog early init ────────────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
  var builder = WebApplication.CreateBuilder(args);

  // ── Serilog ───────────────────────────────────────────────────────────────
  builder.Host.UseSerilog((ctx, cfg) =>
      cfg.ReadFrom.Configuration(ctx.Configuration));

  // ── Layers ────────────────────────────────────────────────────────────────
  builder.Services
      .AddApplication()
      .AddInfrastructure(builder.Configuration)
      .AddAIServices(builder.Configuration)
      .AddAutomation();

  // ── Auth — JWT ────────────────────────────────────────────────────────────
  // Must override all three defaults because AddIdentity (called inside
  // AddInfrastructure) sets DefaultAuthenticateScheme/DefaultChallengeScheme
  // to the cookie scheme. Using AddAuthentication(string) only sets
  // DefaultScheme, which is not enough — cookies still win.
  builder.Services
      .AddAuthentication(options =>
      {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme             = JwtBearerDefaults.AuthenticationScheme;
      })
      .AddJwtBearer(opt =>
      {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
          ValidateIssuer = true,
          ValidateAudience = true,
          ValidateLifetime = true,
          ValidateIssuerSigningKey = true,
          ValidIssuer = builder.Configuration["Jwt:Issuer"],
          ValidAudience = builder.Configuration["Jwt:Audience"],
          IssuerSigningKey = new SymmetricSecurityKey(
                  Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
      });

  builder.Services.AddAuthorization();

  // ── CORS — Angular dev server ─────────────────────────────────────────────
  var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>()
      ?? ["http://localhost:4200"];

  builder.Services.AddCors(opt =>
      opt.AddPolicy("Angular", policy =>
          policy.WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()));

  // ── Controllers + OpenAPI ─────────────────────────────────────────────────
  builder.Services.AddControllers();
  builder.Services.AddOpenApi();

  // ── Rate Limiting (built-in .NET 8+) ─────────────────────────────────────
  builder.Services.AddRateLimiter(opt =>
  {
    opt.AddFixedWindowLimiter("api", limiter =>
      {
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.PermitLimit = 100;
        limiter.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        limiter.QueueLimit = 10;
      });
  });

  // ─────────────────────────────────────────────────────────────────────────
  var app = builder.Build();

  // ── DB migrate + seed roles ───────────────────────────────────────────────
  using (var scope = app.Services.CreateScope())
  {
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    await db.Database.MigrateAsync();

    foreach (var role in new[] { "Admin", "User" })
    {
      if (!await roleManager.RoleExistsAsync(role))
        await roleManager.CreateAsync(new IdentityRole(role));
    }
  }

  // ── Middleware pipeline ───────────────────────────────────────────────────
  app.UseSerilogRequestLogging();

  if (app.Environment.IsDevelopment())
  {
    app.MapOpenApi();
    app.MapScalarApiReference();   // http://localhost:PORT/scalar/v1
  }

  // CORS must come before HTTPS redirect so preflight OPTIONS requests
  // are not redirected before CORS headers are added
  app.UseCors("Angular");

  if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

  app.UseRateLimiter();
  app.UseAuthentication();
  app.UseAuthorization();

  // ── Hangfire dashboard (dev only) ─────────────────────────────────────────
  if (app.Environment.IsDevelopment())
    app.UseHangfireDashboard("/hangfire");

  // ── Recurring jobs ────────────────────────────────────────────────────────
  // Classifies uncategorized synonym variants every 6 hours and propagates
  // skill group back to all raw forms sharing the same canonical.
  RecurringJob.AddOrUpdate<SkillSynonymConsolidationJob>(
      "skill-synonym-consolidation",
      job => job.RunAsync(CancellationToken.None),
      "0 */6 * * *");

  // ── One-time startup: re-categorize stale "Other" / null DB rows ──────────
  // Re-applies the improved SkillCategoryGuesser to any row that was saved with
  // "Other" by an older version of the guesser. Fast — no AI call, runs in < 1s.
  using (var scope = app.Services.CreateScope())
  {
    var skillRepo = scope.ServiceProvider.GetRequiredService<ISkillLearningRepository>();
    _ = skillRepo.RecategorizeStaleSkillsAsync();
  }

  app.MapControllers().RequireRateLimiting("api");

  app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
  Log.Fatal(ex, "Application failed to start");
}
finally
{
  Log.CloseAndFlush();
}
