# BootstrapBlazorDemo

基于 BootstrapBlazor + Blazor Server 的企业管理后台系统

## 项目简介

BootstrapBlazorDemo 是一个现代化的企业管理后台系统，采用 Blazor Server 架构，结合 BootstrapBlazor 优秀的企业级 UI 组件库，提供完整的系统管理、销售管理、基础数据管理功能。

## 技术栈

| 技术 | 版本 | 说明 |
|------|------|------|
| .NET | 10.0 | 运行时 |
| ASP.NET Core | 10.0 | Web 框架 |
| Blazor Server | 8.0 | UI 框架 |
| BootstrapBlazor | 10.x | 组件库 |
| FreeSQL | 3.5.x | ORM 框架 |
| SQLite | - | 数据库 |

## 项目结构

```
BootstrapBlazorDemo/
├── BootstrapBlazorDemo.sln
├── BootstrapBlazorDemo.Server/
│   ├── Components/
│   │   ├── _Imports.razor
│   │   ├── App.razor
│   │   ├── Routes.razor
│   │   ├── Layout/
│   │   │   ├── MainLayout.razor
│   │   │   ├── MainLayout.razor.cs
│   │   │   ├── LoginLayout.razor
│   │   │   ├── Widget.razor
│   │   │   ├── SurveyPrompt.razor
│   │   │   ├── LayoutThumbnail.razor
│   │   │   └── LayoutPreview.razor
│   │       └── Pages/
│   │           ├── Index.razor(.cs)
│   │           ├── Login.razor(.cs)
│   │           ├── Error.razor
│   │           ├── AuthController.cs
│   │           ├── Sys/
│   │           │   ├── Users.razor(.cs)
│   │           │   ├── Roles.razor(.cs)
│   │           │   ├── Menus.razor(.cs)
│   │           │   ├── Logs.razor(.cs)
│   │           │   ├── Config.razor(.cs)
│   │           │   ├── Enums.razor(.cs)
│   │           │   ├── EnumItemEdit.razor(.cs)
│   │           │   ├── Profile.razor(.cs)
│   │           │   ├── Settings.razor(.cs)
│   │           │   ├── Notifications.razor(.cs)
│   │           │   └── PermissionTree.razor(.cs)
│   │           ├── Tasks/
│   │           │   ├── Tasks.razor(.cs)
│   │           │   ├── TaskPlugins.razor(.cs)
│   │           │   ├── TaskLogs.razor(.cs)
│   │           │   └── TaskLogsDialog.razor(.cs)
│   │           ├── Sales/
│   │           │   ├── Orders.razor(.cs)
│   │           │   └── OrderDetailPage.razor(.cs)
│   │           └── Base/
│   │               ├── Customers.razor(.cs)
│   │               ├── Suppliers.razor(.cs)
│   │               └── Products.razor(.cs)
│   ├── Models/
│   │   ├── SysUser.cs
│   │   ├── SysRole.cs
│   │   ├── SysRoleMenu.cs
│   │   ├── SysMenu.cs
│   │   ├── SysLog.cs
│   │   ├── SysConfig.cs
│   │   ├── SysEnum.cs
│   │   ├── SysNotification.cs
│   │   ├── SysTask.cs
│   │   ├── SysTaskLog.cs
│   │   ├── PluginInfo.cs
│   │   ├── Customer.cs
│   │   ├── Supplier.cs
│   │   ├── Product.cs
│   │   └── Order.cs
│   ├── Services/
│   │   ├── AuthService.cs
│   │   ├── AppContext.cs
│   │   ├── LogService.cs
│   │   ├── SysConfigService.cs
│   │   ├── EnumCacheService.cs
│   │   ├── LogCleanupService.cs
│   │   ├── PermissionDefinitions.cs
│   │   ├── ISysMenuRepository.cs
│   │   ├── Tasks/
│   │   │   ├── ITaskExecutor.cs
│   │   │   ├── BaseTaskExecutor.cs
│   │   │   ├── SchedulerService.cs
│   │   │   ├── SchedulerHostedService.cs
│   │   │   ├── PluginLoader.cs
│   │   │   ���── TaskFactory.cs
│   │   │   └── Executors.cs
│   │   ├── Repository/
│   │   │   ├── IRepository.cs
│   │   │   ├── Repository.cs
│   │   │   ├── ISysUserRepository.cs
│   │   │   ├── ISysRoleRepository.cs
│   │   │   ├── ISysLogRepository.cs
│   │   │   ├── ISysConfigRepository.cs
│   │   │   ├── ISysEnumTypeRepository.cs
│   │   │   ├── ISysEnumItemRepository.cs
│   │   │   ├── ISysMenuRepository.cs
│   │   │   ├── ISysTaskRepository.cs
│   │   │   ├── ISysTaskLogRepository.cs
│   │   │   ├── IOrderRepository.cs
│   │   │   ├── ICustomerRepository.cs
│   │   │   ├── ISupplierRepository.cs
│   │   │   ├── IProductRepository.cs
│   │   │   └── SysTaskRepository.cs
│   │   ├── FreeSql/
│   │   │   ├── DbInitializer.cs
│   │   │   └── BaseRepository.cs
│   │   └── Document/
│   │       ├── IDocument.cs
│   │       ├── DocumentModels.cs
│   │       ├── DocumentDetailBase.cs
│   │       ├── DocumentService.cs
│   │       ├── DocumentConfigRegistry.cs
│   │       └── SalesOrderConfig.cs
│   ├── Middleware/
│   │   ├── AuthenticationMiddleware.cs
│   │   └── RequestLoggingMiddleware.cs
│   └── Program.cs
├── TaskPluginDemo/
│   └── DemoTaskExecutor.cs
└── docs/
    └── task-system-design.md
```

## 功能特性

### 系统管理

- **用户管理**: 系统用户 CRUD，支持角色分配
- **角色管理**: 角色 CRUD，权限配置
- **菜单管理**: 动态菜单配置，支持是否显示控制
- **权限树**: 可视化权限配置
- **日志管理**: HTTP 请求日志、服务端分页、导出 Excel、清理功能
- **枚举档案**: 系统预制枚举（订单状态、信用等级、运输方式）和自定义枚举
- **系统配置**: 可配置系统参数（LogLevel、LogRetentionDays 等）
- **通知管理**: 系统通知查看、标记已读、一键已读
- **个人中心**: 修改显示名称、修改密码、查看个人信息
- **系统设置**: 系统名称、系统配置、日志设置、安全设置

### 销售管理

- **订单列表**: 销售订单管理，支持分页、搜索、卡片视图
- **订单详情**: 订单明细查看

### 基础数据

- **客户管理**: 客户信息维护
- **供应商管理**: 供应商信息维护
- **产品管理**: 产品信息维护

### 核心功能

- **认证授权**: Cookie 认证 + 权限控制
- **请求日志**: 请求日志中间件自动记录
- **数据初始化**: 种子数据自动初始化
- **Excel 导出**: Table 组件支持导出 Excel
- **任务调度系统**: 支持多种任务类型
- **插件系统**: 动态加载和执行插件任务（支持上传验证）
- **单据模块**: Document 接口设计，支持扩展

### 任务调度系统

#### 任务类型

| 类型 | 说明 |
|------|------|
| 日志清理 | 清理历史日志 |
| 数据库备份 | 备份 SQLite 数据库 |
| HTTP请求 | 发送 HTTP 请求 |
| SQL执行 | 执行 SQL 语句 |
| 邮件发送 | 发送邮件 |
| 插件任务 | 执行自定义插件 |

#### 触发方式

- **Cron表达式**: 标准 Cron 格式（如 `0 2 * * *` 每天凌晨2点）
- **间隔执行**: 每隔 N 秒/分/时执行
- **单次执行**: 指定时间执行一次
- **启动时执行**: 应用启动时立即执行

#### 插件系统

##### 功能特性

- **动态加载**: 程序启动时自动加载已启用的插件
- **上传验证**: 上传时验证 DLL 是否实现 ITaskExecutor 接口
- **启用/禁用**: 支持随时启用或禁用插件
- **状态持久化**: 插件状态保存到 plugins.json

##### 插件开发

```csharp
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services.Tasks;

public class MyExecutor : ITaskExecutor
{
    public string Name => "MyExecutor";
    
    public string Description => "我的自定义任务";
    
    public async Task ExecuteAsync(IServiceProvider provider, SysTask task, CancellationToken cancellationToken)
    {
        // 业务逻辑
    }
}
```

##### 上传验证示例

上传有效的插件 DLL 时：
- 验证通过，发现 X 个任务执行器
- 显示执行器名称

上传无效的 DLL 时：
- 拒绝上传并提示错误原因
- 如 "该 DLL 未实现 ITaskExecutor 接口"

## 快速开始

### 环境要求

- .NET 10.0 SDK
- Visual Studio 2022+ 或 Rider

### 运行项目

```bash
git clone https://github.com/zhuyangzhao/BootstrapBlazorDemo.git
cd BootstrapBlazorDemo
dotnet restore
dotnet run
```

### 访问地址

- 主页: http://localhost:5000
- 登录页: http://localhost:5000/login

### 默认账号

| 用户名 | 密码 |
|--------|------|
| admin | 123456 |

## 项目亮点

1. **现代化架构**: Blazor Server 技术栈
2. **组件化开发**: BootstrapBlazor 企业级组件
3. **完整权限系统**: 用户-角色-菜单-权限链路
4. **日志管理**: 可配置日志级别、导出
5. **服务端分页**: 大数据量优化
6. **FreeSQL ORM**: 简洁高效的数据库访问
7. **任务调度**: 多种任务类型和触发方式
8. **插件系统**: 动态加载扩展，支持上传验证

## 技术要点

### Table 工具栏

- **TableToolbarTemplate**: 工具栏左侧，用于新增、批量操作等
- **TableExtensionToolbarTemplate**: 工具栏右侧，用于上传、导出等扩展功能

```razor
<Table ShowToolbar="true" ShowDefaultButtons="true"
       ShowAddButton="false" ShowEditButton="false">
    <TableExtensionToolbarTemplate>
        <ButtonUpload Accept=".dll" OnChange="@OnUploadChange" />
    </TableExtensionToolbarTemplate>
</Table>
```

### 插件验证

使用 `AssemblyLoadContext` + `MemoryStream` 加载程序集，避免文件锁定：

```csharp
using var memoryStream = new MemoryStream();
await fileStream.CopyToAsync(memoryStream);
memoryStream.Position = 0;
var loadContext = new PluginValidationLoadContext();
var assembly = loadContext.LoadFromStream(memoryStream);
loadContext.Unload();
```

## 数据库

SQLite 数据库，默认创建在 `data/demo.db`。首次启动时自动创建并初始化种子数据。

## 代码审查报告

### 高优先级 🔴（已修复）

| 问题 | 文件 | 说明 | 状态 |
|------|------|------|------|
| 同步调用异步 | SchedulerService.cs | `.GetAwaiter().GetResult()` 死锁风险 | ✅ 已修复 |
| Timer 回调 async | SchedulerService.cs | async lambda 无等待 | ✅ 已修复 |
| BootstrapBlazorRoot | App.razor | 未配置根组件 | ✅ 已修复 |

### 中优先级 🟡（已修复）

| 问题 | 文件 | 说明 | 状态 |
|------|------|------|------|
| Console.WriteLine | MainLayout.razor.cs | 调试代码 | ✅ 已修复 |
| 公共属性可写 | MainLayout.razor.cs | 违反封装 | ✅ 已修复 |
| 注入属性可空 | 各组件 | [Inject] 可空+! | ✅ 已修复 |
| DateTime.Now | SysTask.cs | 非线程安全 | ✅ 已修复 |

### 低优先级 🟢

| 问题 | 优化方案 |
|------|----------|
| Repository 重复代码 | 简化各仓储 |
| 缺少 XML 注释 | 补充文档注释 |
| 缺少单元测试 | 添加 xUnit 测试 |

## 许可证

MIT License

## 交流群

- QQ群: 952063915, 675147445

## 参考资源

- [BootstrapBlazor 官网](https://blazor.zone)
- [BootstrapBlazor 示例](https://www.blazor.zone/demo/)
- [BootstrapAdmin](https://gitee.com/LongbowEnterprise/BootstrapAdmin)

---

<p align="center">
  <img src="https://blazor.zone/images/logo.png" alt="BootstrapBlazor" width="200">
</p>