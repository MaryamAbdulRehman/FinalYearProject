using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.StaticFiles;
using FYPProject.Data;
using FYPProject.Models;
using FYPProject.Services;
using WebOptimizer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// ✅ Database Context
var dbType = builder.Configuration["DatabaseType"] ?? "SQLite";
if (dbType == "SQLServer")
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
}
else
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
}

// ✅ Identity Services
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// ✅ External Authentication (Google OAuth2)
var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"] ?? string.Empty;

var authBuilder = builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultChallengeScheme = "Google";
});

if (!string.IsNullOrEmpty(googleClientId) && !googleClientId.Contains("YOUR_GOOGLE"))
{
    authBuilder.AddGoogle(options =>
    {
        options.ClientId = googleClientId;
        options.ClientSecret = googleClientSecret;
        options.SaveTokens = true;
        options.Scope.Add("email");
        options.Scope.Add("profile");
        options.CallbackPath = "/signin-google";
        options.CorrelationCookie.SameSite = SameSiteMode.Lax;
    });
}

// ✅ Custom Services
builder.Services.AddScoped<IPptGenerationService, PptGenerationService>();
builder.Services.AddScoped<ITextGenerationService, HuggingFaceTextGenerationService>();
builder.Services.AddScoped<IImageGenerationService, LocalImageGenerationService>();
builder.Services.AddSingleton<PythonScriptRunner>();
builder.Services.AddScoped<IExportService, ExportService>();
builder.Services.AddScoped<AdminSeederService>();

// ✅ Chatbot Service
builder.Services.AddScoped<IChatbotService, ChatbotService>();

// ✅ Storage Service
if (!string.IsNullOrEmpty(builder.Configuration["Azure:Blob:ConnectionString"]))
{
    builder.Services.AddScoped<IStorageService, AzureBlobStorageService>();
}
else
{
    builder.Services.AddScoped<IStorageService, LocalStorageService>();
}

// ✅ HttpClient
builder.Services.AddHttpClient();

// ✅ WebOptimizer
builder.Services.AddWebOptimizer(pipeline =>
{
    pipeline.MinifyCssFiles("css/site.css");
});

// ✅ Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ✅ Logging Filters
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Warning);
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);

var app = builder.Build();

// ✅ Database Migration & Seeding
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate();

        var seeder = services.GetRequiredService<AdminSeederService>();
        seeder.SeedAdminUser().GetAwaiter().GetResult();

        Console.WriteLine("✅ Database ready");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Seeding error: {ex.Message}");
    }
}

// ✅ Configure Middleware Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseWebOptimizer();

// ✅ Configure Static Files with proper MIME types
var staticFileOptions = new StaticFileOptions();
var contentTypeProvider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
contentTypeProvider.Mappings[".mp4"] = "video/mp4";
contentTypeProvider.Mappings[".webm"] = "video/webm";
contentTypeProvider.Mappings[".ogg"] = "video/ogg";
staticFileOptions.ContentTypeProvider = contentTypeProvider;

app.UseStaticFiles(staticFileOptions);
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

// ✅ Map Routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// ✅ Create Required Folders
var webRoot = app.Environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
Directory.CreateDirectory(Path.Combine(webRoot, "Presentations"));
Directory.CreateDirectory(Path.Combine(webRoot, "GeneratedImages"));
Directory.CreateDirectory(Path.Combine(webRoot, "GeneratedVideos"));

app.Run();