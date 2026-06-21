using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Build.Framework;
using Microsoft.EntityFrameworkCore;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Infrastructure.Data;
using ChaletBooking.Infrastructure.Repository;
using ChaletBooking.Web.Services;
using ChaletBooking.Web.Services.Interface;
using ChaletBooking.Web.Utilities;
using System.Globalization;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("liveConnection"))); // DefaultConnection , backupConnection

builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddDefaultUI()
    .AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = $"/Identity/Account/AccessDenied";
    options.LoginPath = $"/Identity/Account/Login";
    options.LogoutPath = $"/Identity/Account/Logout";
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddRazorPages().AddViewLocalization();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddHostedService<BookingCleanupService>();
builder.Services.AddTransient<IEmailSender, EmailSender>();

builder.Services.AddHttpClient<WebUtilities>();
builder.Services.AddHttpClient<WebUtilities.SmsalaSmsService>();
builder.Services.AddHttpClient<WhatsAppService>(); // Registers typed client
builder.Services.AddScoped<IWhatsAppService, WhatsAppService>();
builder.Services.AddScoped<IWhatsAppTemplateService, WhatsAppTemplateService>();
builder.Services.AddHttpClient();
builder.Services.AddMemoryCache(); // Required for SiteConfigurationService
builder.Services.AddScoped<ISiteConfigurationService, SiteConfigurationService>();
builder.Services.AddScoped<SipgService>();
builder.Services.AddScoped<IReportExportService, ReportExportService>();
builder.Services.AddSingleton<MessageQueueService>();
builder.Services.AddSingleton<IMessageQueueService>(sp => sp.GetRequiredService<MessageQueueService>());
builder.Services.AddHostedService<MessageBackgroundService>();
builder.Services.AddHostedService<BookingSyncService>();

// Reviews & Sentiment
builder.Services.AddSingleton<ISentimentAnalysisService, SentimentAnalysisService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddHostedService<ReviewSentimentBackgroundService>();
builder.Services.AddScoped<IRecommendationService, RecommendationService>();

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("ReviewSubmission", opt =>
    {
        opt.PermitLimit = 5;
        opt.Window = TimeSpan.FromHours(1);
        opt.QueueLimit = 0;
    });
    options.RejectionStatusCode = 429;
});

// Configure supported cultures
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { "en", "ar" }.Select(x => new CultureInfo(x)).ToList();
    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// for decimal handling in both cultures
var culture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

app.UseRateLimiter();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRequestLocalization();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.MapControllerRoute(
    name: "admin",
    pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}",
    defaults: new { area = "Admin" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
