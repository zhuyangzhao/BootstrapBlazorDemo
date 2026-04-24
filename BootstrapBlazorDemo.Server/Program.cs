using BootstrapBlazorDemo.Server.Components;
using BootstrapBlazorDemo.Server.Services;
using BootstrapBlazorDemo.Server.Services.Document;
using BootstrapBlazorDemo.Server.Services.FreeSql;
using BootstrapBlazorDemo.Server.Services.Tasks;
using BootstrapBlazorDemo.Server.Middleware;
using FreeSql;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = "BootstrapBlazorDemo.AntiForgery";
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.FormFieldName = "__RequestVerificationToken";
    options.HeaderName = "X-XSRF-TOKEN";
    options.SuppressXFrameOptionsHeader = false;
});

builder.Services.AddControllers();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddBootstrapBlazor();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/login";
        options.Cookie.Name = "BootstrapBlazorDemo.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddBootstrapBlazorTableExportService();

builder.Services.AddBootstrapBlazorHtml2PdfService();

builder.Services.AddHttpContextAccessor();

builder.Services.Configure<HubOptions>(option => option.MaximumReceiveMessageSize = null);

builder.Services.AddTaskServices();

var dbPath = Path.Combine(AppContext.BaseDirectory, "data", "demo.db");
var connectionString = $"Data Source={dbPath}";

var fsql = new FreeSqlBuilder()
    .UseConnectionString(FreeSql.DataType.Sqlite, connectionString)
    .UseAutoSyncStructure(true)
    .Build();

builder.Services.AddSingleton<IFreeSql>(fsql);

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ISysConfigRepository, SysConfigRepository>();
builder.Services.AddScoped<ISysUserRepository, SysUserRepository>();
builder.Services.AddScoped<ISysRoleRepository, SysRoleRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<ISysLogRepository, SysLogRepository>();
builder.Services.AddScoped<ISysEnumTypeRepository, SysEnumTypeRepository>();
builder.Services.AddScoped<ISysEnumItemRepository, SysEnumItemRepository>();
builder.Services.AddScoped<ISysMenuRepository, SysMenuRepository>();
builder.Services.AddScoped<ISysTaskRepository, SysTaskRepository>();
builder.Services.AddScoped<ISysTaskLogRepository, SysTaskLogRepository>();

builder.Services.AddSingleton<ISchedulerService, SchedulerService>();
builder.Services.AddSingleton<ITaskExecutorFactory, TaskExecutorFactory>();
builder.Services.AddSingleton<IPluginLoader, PluginLoader>();

builder.Services.AddSingleton<AuthService>();
builder.Services.AddSingleton<DbInitializer>();
builder.Services.AddSingleton<EnumCacheService>();
builder.Services.AddSingleton<SysConfigService>();
builder.Services.AddSingleton<LogService>();
builder.Services.AddHostedService<LogCleanupService>();
builder.Services.AddHostedService<SchedulerHostedService>();

var docRegistry = new DocumentConfigRegistry();
docRegistry.Register(SalesOrderConfig.Create());
builder.Services.AddSingleton(docRegistry);
builder.Services.AddSingleton<DocumentService>();

var app = builder.Build();

Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

var initializer = app.Services.GetRequiredService<DbInitializer>();
await initializer.InitializeAsync();

var enumCache = app.Services.GetRequiredService<EnumCacheService>();
await enumCache.LoadCacheAsync();

var configService = app.Services.GetRequiredService<SysConfigService>();
await configService.LoadCacheAsync();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<AuthenticationMiddleware>();

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.MapControllers();

app.Run();
