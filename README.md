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
| Longbow.Tasks | 9.x | 任务调度 |

## 项目结构

```
BootstrapBlazorDemo/
├── BootstrapBlazorDemo.sln              # 解决方案文件
├── BootstrapBlazorDemo.Server/          # 主项目
│   ├── Components/
│   │   ├── _Imports.razor               # 命名空间导入
│   │   ├── App.razor                    # 根组件
│   │   ├── Routes.razor                  # 路由配置
│   │   ├── Layout/                       # 布局组件
│   │   │   ├── MainLayout.razor         # 主布局
│   │   │   ├── MainLayout.razor.cs      # 主布局逻辑（代码分离）
│   │   │   ├── LoginLayout.razor        # 登录布局
│   │   │   └── *.razor                  # 其他布局组件
│   │   └── Pages/                       # 页面组件
│   │       ├── Index.razor              # 工作台/首页
│   │       ├── Index.razor.cs
│   │       ├── Login.razor              # 登录页
│   │       ├── Login.razor.cs
│   │       ├── Error.razor              # 错误页
│   │       ├── Sys/                     # 系统管理
│   │       │   ├── Users.razor(.cs)    # 用户管理
│   │       │   ├── Roles.razor(.cs)     # 角色管理
│   │       │   ├── Menus.razor(.cs)     # 菜单管理
│   │       │   ├── Logs.razor(.cs)      # 日志管理
│   │       │   ├── Config.razor(.cs)     # 系统配置
│   │       │   ├── Enums.razor(.cs)     # 枚举档案
│   │       │   ├── EnumItemEdit.razor(.cs)  # 枚举项编辑
│   │       │   ├── Tasks.razor(.cs)    # 任务调度
│   │       │   ├── TaskPlugins.razor(.cs)  # 插件管理
│   │       │   ├── TaskLogs.razor(.cs)  # 任务日志
│   │       │   ├── TaskLogsDialog.razor(.cs)  # 任务日志弹窗
│   │       │   ├── Profile.razor(.cs)   # 个人中心
│   │       │   ├── Settings.razor(.cs)  # 系统设置
│   │       │   ├── Notifications.razor(.cs)  # 通知管理
│   │       │   └── PermissionTree.razor(.cs)  # 权限树
│   │       ├── Sales/                   # 销售管理
│   │       │   ├── Orders.razor(.cs)   # 订单管理
│   │       │   └── OrderDetailPage.razor(.cs)  # 订单详情
│   │       └── Base/                     # 基础数据
│   │           ├── Customers.razor(.cs)   # 客户管理
│   │           ├── Suppliers.razor(.cs)  # 供应商管理
│   │           └── Products.razor(.cs)   # 产品管理
│   ├── Models/                          # 数据模型
│   ├── Services/                        # 服务层
│   │   ├── AuthService.cs               # 认证服务
│   │   ├── LogService.cs               # 日志服务
│   │   ├── SysConfigService.cs         # 配置服务
│   │   ├── EnumCacheService.cs         # 枚举缓存
│   │   ├── LogCleanupService.cs        # 日志清理
│   │   ├── AuthService.cs             # 认证服务
│   │   ├── AppContext.cs              # 应用上下文
│   │   ├── LogCleanupService.cs       # 日志清理服务
│   │   ├── SysConfigService.cs        # 系统配置服务
│   │   ├── TaskFactory.cs              # 任务工厂
│   │   ├── SchedulerService.cs         # 任务调度服务
│   │   ├── SchedulerHostedService.cs  # 调度器后台服务
│   │   ├── BaseTaskExecutor.cs        # 任务执行器基类
│   │   ├── Tasks/                      # 任务执行器
│   │   │   ├── ITaskExecutor.cs       # 任务执行器接口
│   │   │   ├── PluginLoader.cs       # 插件加载器
│   │   │   ├── TaskFactory.cs        # 任务工厂
│   │   │   └── Executors.cs           # 内置执行器
│   │   ├── Repository/                 # 仓储层
│   │   │   ├── IRepository.cs        # 泛型仓储接口
│   │   │   ├── Repository.cs        # 泛型仓储实现
│   │   │   └── ISys*Repository.cs   # 系统仓储接口
│   │   ├── FreeSql/                    # 数据访问
│   │   │   ├── DbInitializer.cs      # 数据库初始化
│   │   │   └── BaseRepository.cs    # 基础仓储
│   │   └── Document/                  # 单据模块
│   │       ├── IDocument.cs          # 单据接口
│   │       ├── DocumentModels.cs   # 单据模型
│   │       ├── DocumentService.cs   # 单据服务
│   │       └── *.cs                 # 单据配置
│   ├── Middleware/                    # 中间件
│   │   ├── AuthenticationMiddleware.cs  # 认证中间件
│   │   └── RequestLoggingMiddleware.cs  # 请求日志中间件
│   └── Program.cs                     # 入口程序
├── TaskPluginDemo/                     # 插件示例项目
│   └── DemoTaskExecutor.cs           # 示例执行器
└── docs/                              # 文档
    └── task-system-design.md        # 任务系统设计文档
```
BootstrapBlazorDemo/
├── BootstrapBlazorDemo.sln              # 解决方案文件
├── BootstrapBlazorDemo.Server/          # 主项目
│   ├── Components/
│   │   ├── Pages/                       # 页面组件
│   │   │   ├── Sys/                     # 系统管理
│   │   │   │   ├── Users.razor          # 用户管理
│   │   │   │   ├── Roles.razor          # 角色管理
│   │   │   │   ├── Menus.razor          # 菜单管理
│   │   │   │   ├── Logs.razor           # 日志管理
│   │   │   │   ├── Config.razor         # 系统配置
│   │   │   │   ├── Enums.razor          # 枚举档案
│   │   │   │   ├── Tasks.razor          # 任务调度
│   │   │   │   ├── TaskPlugins.razor    # 插件管理
│   │   │   │   ├── TaskLogs.razor       # 任务日志
│   │   │   │   ├── Profile.razor        # 个人中心
│   │   │   │   ├── Settings.razor       # 系统设置
│   │   │   │   ├── Notifications.razor  # 通知管理
│   │   │   │   └── PermissionTree.razor # 权限树
│   │   │   ├── Sales/                   # 销售管理
│   │   │   │   ├── Orders.razor         # 订单管理
│   │   │   │   └── OrderDetailPage.razor# 订单详情
│   │   │   └── Base/                    # 基础数据
│   │   │       ├── Customers.razor      # 客户管理
│   │   │       ├── Suppliers.razor      # 供应商管理
│   │   │       └── Products.razor       # 产品管理
│   │   ├── Layout/                      # 布局组件
│   │   │   ├── MainLayout.razor         # 主布局
│   │   │   └── LoginLayout.razor        # 登录布局
│   │   ├── Pages/Index.razor            # 工作台/首页
│   │   └── Pages/Login.razor            # 登录页
│   ├── Models/                          # 数据模型
│   │   ├── SysUser.cs                   # 系统用户
│   │   ├── SysRole.cs                   # 系统角色
│   │   ├── SysMenu.cs                   # 系统菜单（含 IsVisible 是否显示）
│   │   ├── SysLog.cs                    # 系统日志
│   │   ├── SysConfig.cs                 # 系统配置
│   │   ├── SysEnum.cs                   # 枚举档案
│   │   ├── SysNotification.cs          # 系统通知
│   │   ├── SysTask.cs                   # 定时任务
│   │   ├── SysTaskLog.cs                # 任务日志
│   │   ├── Customer.cs                  # 客户
│   │   ├── Supplier.cs                  # 供应商
│   │   ├── Product.cs                   # 产品
│   │   └── Order.cs                     # 订单
│   ├── Services/                        # 服务层
│   │   ├── AuthService.cs               # 认证服务
│   │   ├── LogService.cs                # 日志服务
│   │   ├── SysConfigService.cs          # 配置服务
│   │   ├── EnumCacheService.cs          # 枚举缓存
│   │   ├── LogCleanupService.cs         # 日志清理
│   │   ├── SchedulerService.cs          # 任务调度服务
│   │   ├── SchedulerHostedService.cs    # 调度器后台服务
│   │   ├── Tasks/                       # 任务执行器
│   │   │   ├── ITaskExecutor.cs         # 任务执行器接口
│   │   │   ├── PluginLoader.cs          # 插件加载器
│   │   │   ├── TaskFactory.cs           # 任务工厂
│   │   │   ├── LogCleanupExecutor.cs    # 日志清理执行器
│   │   │   ├── DatabaseBackupExecutor.cs# 数据库备份执行器
│   │   │   ├── HttpRequestExecutor.cs   # HTTP请求执行器
│   │   │   ├── SqlExecutor.cs           # SQL执行器
│   │   │   └── EmailSenderExecutor.cs   # 邮件发送执行器
│   │   ├── FreeSql/                     # 数据访问
│   │   │   ├── DbInitializer.cs         # 数据库初始化
│   │   │   └── BaseRepository.cs        # 基础仓储
│   │   └── Repository/                  # 仓储层
│   │       ├── IRepository.cs           # 泛型仓储接口
│   │       ├── Repository.cs            # 泛型仓储实现
│   │       └── ISys*Repository.cs       # 系统仓储接口
│   ├── Data/                            # 初始化数据
│   ├── Middleware/                      # 中间件
│   │   └── RequestLoggingMiddleware.cs  # 请求日志中间件
│   └── Program.cs                       # 入口程序
├── TaskPluginDemo/                      # 插件示例项目
│   └── DemoTaskExecutor.cs              # 示例执行器
└── docs/                                # 文档
    └── task-system-design.md            # 任务系统设计文档
```

## 功能特性

### 系统管理

- **个人中心**: 修改显示名称、修改密码、查看个人信息
- **系统设置**: 系统名称、系统配置、日志设置、安全设置
- **菜单管理**: 动态菜单配置，支持是否显示控制
- **枚举档案**: 系统预制枚举（订单状态、信用等级、运输方式）和自定义枚举
- **系统配置**: 可配置系统参数（LogLevel、LogRetentionDays 等）
- **日志管理**: HTTP 请求日志、服务端分页、导出 Excel、清理功能
- **通知管理**: 系统通知查看、标记已读、一键已读
- **任务调度**: 后台定时任务（如日志自动清理）
- **插件管理**: 动态加载插件，支持启用/禁用
- **用户管理**: 系统用户 CRUD，支持角色分配
- **角色管理**: 角色 CRUD，权限配置

### 销售管理

- **订单列表**: 销售订单管理，支持分页、搜索
- **订单详情**: 订单明细查看

### 基础数据

- **客户管理**: 客户信息维护
- **供应商管理**: 供应商信息维护
- **产品管理**: 产品信息维护

### 核心功能

- **认证授权**: Cookie 认证 + 权限控制
- **日志记录**: 请求日志自动记录，支持日志级别过滤
- **数据初始化**: 种子数据自动初始化
- **Excel 导出**: Table 组件支持导出 Excel
- **任务调度系统**: 支持多种任务类型
- **插件系统**: 动态加载和执行插件任务

## 任务调度系统

### 任务类型

| 类型 | 说明 | 参数示例 |
|------|------|----------|
| 日志清理 | 清理历史日志 | `{"LogRetentionDays": 30}` |
| 数据库备份 | 备份数据库 | `{"BackupPath": "Backup", "RetentionCount": 7}` |
| HTTP请求 | 发送HTTP请求 | `{"Url": "https://api.example.com", "Method": "GET"}` |
| SQL执行 | 执行SQL语句 | `{"Sql": "UPDATE users SET status=1"` |
| 邮件发送 | 发送邮件 | `{"To": "user@example.com", "Subject": "Title"}` |
| 插件任务 | 执行插件 | 选择插件名称和方法名 |

### 触发方式

- **Cron表达式**: 标准Cron格式（如 `0 2 * * *` 每天凌晨2点）
- **间隔执行**: 每隔N秒/分/时执行
- **单次执行**: 指定时间执行一次
- **启动时执行**: 应用启动时立即执行

### 插件系统

#### 插件开发

创建实现 `ITaskExecutor` 接口的类：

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
        Console.WriteLine($"执行任务: {task.Name}");
    }
}
```

#### 插件配置

1. 编译插件项目生成 DLL
2. 将 DLL 上传到插件管理页面或复制到 `plugins/` 目录
3. 在插件管理中启用插件
4. 创建任务时选择"插件任务"类型

## 快速开始

### 环境要求

- .NET 10.0 SDK
- Visual Studio 2022+ 或 Rider

### 运行项目

```bash
# 克隆项目
git clone https://github.com/zhuyangzhao/BootstrapBlazorDemo.git

# 进入目录
cd BootstrapBlazorDemo

# 还原依赖
dotnet restore

# 运行项目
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

1. **现代化架构**: 采用最新的 Blazor Server 技术栈
2. **组件化开发**: 基于 BootstrapBlazor 丰富的企业级组件
3. **完整权限系统**: 用户-角色-菜单-权限完整链路
4. **日志管理**: 可配置日志级别、分类、导出
5. **服务端分页**: 大数据量场景优化
6. **FreeSQL ORM**: 简洁高效的数据库访问
7. **任务调度**: 支持多种任务类型和触发方式
8. **插件系统**: 动态加载扩展任务功能

## 数据库

项目使用 SQLite 数据库，默认创建在项目目录下。首次启动时自动创建数据库并初始化种子数据。

## 代码审查报告

### 高优先级问题 🔴

| 问题 | 文件 | 说明 | 优化方案 |
|------|------|------|----------|
| 同步调用异步 | SchedulerService.cs:189,196 | 使用 `.GetAwaiter().GetResult()` 存在死锁风险 | 改为异步方法或重构调用链 |
| Timer 回调 async | SchedulerService.cs:90 | Timer 回调中使用 async lambda 无等待 | 使用 AsyncTimer 或 TaskCompletionSource |
| BootstrapBlazorRoot | App.razor | 未配置根组件 | 添加 `<BootstrapBlazorRoot>` 包裹 Router |

### 中优先级问题 🟡

| 问题 | 文件 | 说明 | 优化方案 |
|------|------|------|----------|
| Console.WriteLine | MainLayout.razor.cs:54 | 调试代码未移除 | 改用 ILogger |
| 公共属性可写 | MainLayout.razor.cs:31-32 | 违反封装原则 | 改为 private set |
| 注入属性可空 | 各组件 | [Inject] 属性使用可空+!断言 | 使用 primary constructor |
| DateTime.Now | SysTask.cs:73-77 | 非线程安全 | 数据库层处理默认值 |

### 低优先级问题 🟢

| 问题 | 文件 | 优化方案 |
|------|------|----------|
| Repository.cs 重复代码 | 泛型基类已有，可简化各仓储 |
| 缺少 XML 注释 | 补充公开类/方法文档注释 |
| 缺少单元测试 | 添加 xUnit 测试项目 |

## 许可证

MIT License

## 交流群

- QQ群: 952063915, 675147445

## 参考资源

- [BootstrapBlazor 官网](https://blazor.zone)
- [BootstrapBlazor 示例](https://www.blazor.zone/demo/)
- [BootstrapAdmin 后台管理系统](https://gitee.com/LongbowEnterprise/BootstrapAdmin)

---

<p align="center">
  <img src="https://blazor.zone/images/logo.png" alt="BootstrapBlazor" width="200">
</p>