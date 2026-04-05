using BootstrapBlazorDemo.Server.Components;
using BootstrapBlazorDemo.Server.Services;
using BootstrapBlazorDemo.Server.Services.Document;
using Microsoft.AspNetCore.SignalR;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddBootstrapBlazor();

// 增加 Pdf 导出服务
builder.Services.AddBootstrapBlazorTableExportService();

// 增加 Html2Pdf 服务
builder.Services.AddBootstrapBlazorHtml2PdfService();

// 增加 SignalR 服务数据传输大小限制配置
builder.Services.Configure<HubOptions>(option => option.MaximumReceiveMessageSize = null);

// 注册认证服务
builder.Services.AddSingleton<AuthService>();

// 注册单据配置
var docRegistry = new DocumentConfigRegistry();
docRegistry.Register(SalesOrderConfig.Create());
builder.Services.AddSingleton(docRegistry);
builder.Services.AddSingleton<DocumentService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
