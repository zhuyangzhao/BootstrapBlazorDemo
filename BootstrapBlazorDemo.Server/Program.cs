using BootstrapBlazorDemo.Server.Components;
using BootstrapBlazorDemo.Server.Services;
using BootstrapBlazorDemo.Server.Services.Document;
using BootstrapBlazorDemo.Server.Services.FreeSql;
using BootstrapBlazorDemo.Server.Middleware;
using FreeSql;
using Microsoft.AspNetCore.SignalR;
using System.Text;
using Longbow.Tasks;

var builder = WebApplication.CreateBuilder(args);

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddBootstrapBlazor();

builder.Services.AddBootstrapBlazorTableExportService();

builder.Services.AddBootstrapBlazorHtml2PdfService();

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

builder.Services.AddSingleton<AuthService>();
builder.Services.AddSingleton<DbInitializer>();
builder.Services.AddSingleton<EnumCacheService>();
builder.Services.AddSingleton<SysConfigService>();
builder.Services.AddHostedService<LogCleanupService>();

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

app.UseMiddleware<RequestLoggingMiddleware>();

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
