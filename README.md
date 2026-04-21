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
│   │   ├── Pages/                       # 页面组件
│   │   │   ├── Sys/                     # 系统管理
│   │   │   │   ├── Users.razor          # 用户管理
│   │   │   │   ├── Roles.razor          # 角色管理
│   │   │   │   ├── Menus.razor          # 菜单管理
│   │   │   │   ├── Logs.razor           # 日志管理
│   │   │   │   ├── Config.razor         # 系统配置
│   │   │   │   ├── Enums.razor          # 枚举档案
│   │   │   │   ├── Tasks.razor          # 任务调度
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

## 数据库

项目使用 SQLite 数据库，默认创建在项目目录下。首次启动时自动创建数据库并初始化种子数据。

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