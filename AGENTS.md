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
│   ├── Tasks/           # 任务管理
│   │   ├── Tasks.razor          # 任务列表
│   │   ├── TaskPlugins.razor    # 插件管理
│   │   ├── TaskLogs.razor       # 任务日志
│   │   └── TaskLogsDialog.razor # 日志弹窗
│   ├── Sales/      # 订单管理
│   ├── Base/       # 产品、客户、供应商
│   └── Sys/        # 用户、角色、配置、日志、枚举
├── Services/
│   ├── Tasks/              # 任务调度
│   │   ├── ITaskExecutor.cs     # 执行器接口
│   │   ├── PluginLoader.cs      # 插件加载器
│   │   ├── TaskFactory.cs       # 任务工厂
│   │   ├── SchedulerService.cs  # 调度服务
│   │   └── Executors/           # 内置执行器
│   ├── Repository/  # 数据仓储
│   ├── Document/   # 单据工作流服务
│   └── FreeSql/    # FreeSql 初始化
├── Models/         # 实体模型 (含 SysTask, SysTaskLog)
└── plugins/        # 插件目录 (运行时)
```

## 技术栈

- .NET 10.0 + Blazor Server
- BootstrapBlazor 10.*
- FreeSql + SQLite（`data/demo.db`）

## 关键模式

- **Repository**：每个实体有 `IRepository<T>` 接口 + 实现
- **DocumentService**：通用单据工作流（状态流转、按钮配置）
- **DocumentDetailBase<T>**：单据详情页基类
- **ITaskExecutor**：任务执行器接口，插件需实现此接口

## 任务调度系统

### 任务类型

| 类型 | TaskType 枚举值 |
|------|----------------|
| 日志清理 | LogCleanup |
| 数据库备份 | DatabaseBackup |
| HTTP请求 | Http |
| SQL执行 | Sql |
| 邮件发送 | Email |
| 插件任务 | Plugin |

### 插件开发

1. 创建类库项目，引用 BootstrapBlazorDemo.Server
2. 实现 `ITaskExecutor` 接口
3. 编译生成 DLL，复制到 plugins 目录
4. 在插件管理页面启用

```csharp
public class MyExecutor : ITaskExecutor
{
    public string Name => "MyExecutor";
    public string Description => "我的任务";
    
    public async Task ExecuteAsync(IServiceProvider provider, SysTask task, CancellationToken ct)
    {
        // 获取数据库服务
        using var scope = provider.CreateScope();
        var fsql = scope.ServiceProvider.GetService<IFreeSql>();
        
        // 业务逻辑
    }
}
```

### 任务模型关键字段

- `TaskType`: 任务类型
- `PluginName`: 插件文件名（插件任务用）
- `Method`: 执行器名称（插件任务用）
- `TaskParams`: JSON 参数

### 插件管理页面

- 路径: `/tasks/plugins`
- 功能: 上传、启用/禁用、删除插件
- 状态持久化: `plugins/plugins.json`
