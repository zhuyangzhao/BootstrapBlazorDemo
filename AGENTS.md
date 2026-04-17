# BootstrapBlazorDemo

## 开发命令

```bash
cd BootstrapBlazorDemo.Server
dotnet build    # 编译
dotnet run      # 运行（访问 http://localhost:5000）
```

## 项目结构

```
BootstrapBlazorDemo.Server/
├── Components/Pages/
│   ├── Sales/      # 订单管理
│   ├── Base/       # 产品、客户、供应商
│   └── Sys/        # 用户、角色、配置、日志、任务、枚举
├── Services/
│   ├── Repository/  # 数据仓储
│   ├── Document/   # 单据工作流服务
│   └── FreeSql/    # FreeSql 初始化
└── Models/         # 实体模型
```

## 技术栈

- .NET 10.0 + Blazor Server
- BootstrapBlazor 10.*
- FreeSql + SQLite（`data/demo.db`）

## 关键模式

- **Repository**：每个实体有 `IRepository<T>` 接口 + 实现
- **DocumentService**：通用单据工作流（状态流转、按钮配置）
- **DocumentDetailBase<T>**：单据详情页基类

## 权限系统

- 权限基于菜单系统，存储菜单 ID（逗号分隔）
- 菜单实体 `SysMenu` 包含：ParentId、Text、Icon、Url、Sort
- 菜单从数据库动态加载，支持无限层级
- 角色权限配置使用 Tree 组件展示

| 代码 | 模块 |
|------|------|
| users, roles, menus, enums, config, logs, tasks | 系统管理 |
| products, customers, suppliers | 基础档案 |
| orders | 销售管理 |

## 菜单管理

- 菜单数据持久化到 `SysMenu` 表
- 菜单维护页面：`/sys/menus`
- 种子数据在 `DbInitializer` 中定义
- 动态加载由 `MainLayout` 的 `LoadMenusAsync()` 实现

## 数据

- SQLite：`data/demo.db`（运行时创建于 AppContext.BaseDirectory）
- 启动时自动初始化表结构和种子数据

## 代码规范

- 4 字符缩进
- 大括号另起一行（Allman 风格）
- 使用 `bab` skill 进行 BootstrapBlazor 开发

## 常见问题

### 新增角色后用户选择不到

**问题**：添加角色后，在用户管理界面新增用户，选择不到新增的角色，刷新浏览器后正常。

**原因**：角色列表 `RoleList` 只在 `OnInitializedAsync()` 中加载一次，新增角色后未刷新。

**解决**：在 `OnQueryAsync` 中每次查询时重新加载角色列表，确保下拉框数据是最新的。
