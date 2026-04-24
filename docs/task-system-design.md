# 定时任务系统方案B - 技术设计文档

## 一、系统架构

```
┌──────────────────────────────────────────────────────────────────────────┐
│                            应用层 (UI)                                    │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐ │
│  │ 任务管理    │  │ 执行日志    │  │ 插件管理    │  │ 任务查看    │ │
│  │ /sys/tasks  │  │ /sys/tlogs   │  │ /sys/tplugins│ │ /sys/task/:id│ │
│  └──────────────┘  └──────────────┘  └──────────────┘  └──────────────┘ │
└──────────────────────────────────────────────────────────────────────────┘
                                    │
┌──────────────────────────────────────────────────────────────────────────┐
│                          服务层                                           │
│  ┌────────────────┐  ┌────────────────┐  ┌────────────────┐                │
│  │ TaskService    │  │ TaskManager   │  │ PluginLoader  │                │
│  │ 任务CRUD       │  │ 任务执行调度  │  │ 插件扫描加载  │                │
│  └────────────────┘  └────────────────┘  └────────────────┘                │
└──────────────────────────────────────────────────────────────────────────┘
                                    │
┌──────────────────────────────────────────────────────────────────────────┐
│                         任务执行器层                                       │
│  ┌───────────┐ ┌───────────┐ ┌───────────┐ ┌───────────┐ ┌───────────┐    │
│  │LogCleanup│ │DbBackup   │ │EmailSender│ │HttpClient │ │SqlExecutor│    │ Plugin   │
│  └───────────┘ └───────────┘ └───────────┘ └───────────┘ └───────────┘    │
└──────────────────────────────────────────────────────────────────────────┘
```

## 二、数据模型设计

### 2.1 SysTask 任务配置表

| 字段 | 类型 | 说明 |
|------|------|------|
| Id | int | 主键，自增 |
| Name | string | 任务名称（唯一） |
| Description | string | 任务描述 |
| TriggerType | enum | 触发方式：Cron/Interval/Once/Startup |
| Trigger | string | Cron表达式 或 间隔秒数 |
| TaskType | enum | 任务类型：BuiltIn/Plugin/Http/Sql/Email |
| TaskParams | string | JSON格式任务参数 |
| RetryCount | int | 重试次数，默认3 |
| RetryInterval | int | 重试间隔(秒)，默认300 |
| Timeout | int | 超时(秒)，默认1800 |
| EnableConcurrent | bool | 允许并发，默认false |
| IsEnabled | bool | 是否启用 |
| Status | enum | 运行状态 |
| LastRuntime | DateTime? | 上次运行时间 |
| NextRuntime | DateTime? | 下次运行时间 |
| LastResult | enum? | 上次执行结果 |
| CreateTime | DateTime | 创建时间 |
| UpdateTime | DateTime | 更新时间 |

### 2.2 SysTaskLog 任务执行日志表

| 字段 | 类型 | 说明 |
|------|------|------|
| Id | int | 主键，自增 |
| TaskId | int | 任务ID |
| StartTime | DateTime | 开始时间 |
| EndTime | DateTime? | 结束时间 |
| Result | string | 执行结果：Success/Error/Timeout |
| Message | string? | 执行消息 |
| RetryAttempt | int | 重试次数 |
| CreateTime | DateTime | 创建时间 |

### 2.3 枚举定义

```csharp
// 触发方式
public enum TriggerType { Cron, Interval, Once, Startup }

// 任务类型
public enum TaskType { BuiltIn, Plugin, Http, Sql, Email }

// 调度状态
public enum SchedulerStatus { Ready, Running, Disabled, Error }

// 执行结果
public enum TriggerResult { Success, Error, Timeout, Cancelled }
```

## 三、核心接口设计

### 3.1 ITaskExecutor 任务执行器接口

```csharp
public interface ITaskExecutor
{
    string Name { get; }
    string Description { get; }
    Task ExecuteAsync(IServiceProvider provider, SysTask task, CancellationToken cancellationToken);
}
```

### 3.2 ITaskFactory 任务工厂

```csharp
public interface ITaskFactory
{
    ITaskExecutor? GetExecutor(TaskType type, string name);
    IEnumerable<ITaskExecutor> GetAllExecutors();
    void RegisterExecutor(ITaskExecutor executor);
}
```

### 3.3 IPluginLoader 插件加载器

```csharp
public interface IPluginLoader
{
    IEnumerable<ITaskExecutor> LoadPlugins(string pluginPath);
    void ScanAndLoad(string pluginPath);
}
```

### 3.4 ISchedulerService 调度服务

```csharp
public interface ISchedulerService
{
    void Start();
    void Stop();
    void RegisterTask(SysTask task);
    void UnregisterTask(string taskName);
    void EnableTask(string taskName);
    void DisableTask(string taskName);
    Task RunTaskNow(string taskName);
}
```

## 四、任务执行器实现

### 4.1 内置任务执行器

| 类名 | 说明 | TaskType |
|------|------|----------|
| LogCleanupExecutor | 日志清理 | BuiltIn |
| DbBackupExecutor | 数据库备份 | BuiltIn |
| EmailSenderExecutor | 邮件发送 | Email |
| HttpRequestExecutor | HTTP请求 | Http |
| SqlExecutor | SQL执行 | Sql |

### 4.2 内置任务参数示例

```json
// 日志清理任务参数
{
    "RetentionDays": 30,
    "Categories": ["Request", "Business"]
}

// 数据库备份任务参数
{
    "BackupPath": "D:/Backup",
    "FileName": "app_{date}.db",
    "Compress": true,
    "RetentionCount": 7
}

// HTTP请求任务参数
{
    "Url": "https://api.example.com/data",
    "Method": "POST",
    "Headers": {
        "Authorization": "Bearer {token}"
    },
    "Body": "{\"key\": \"value\"}",
    "Timeout": 30
}

// 邮件发送任务参数
{
    "To": ["admin@example.com"],
    "Subject": "定时任务报告",
    "Body": "任务 {taskName} 执行 {result}",
    "IsHtml": true
}

// SQL执行任务参数
{
    "Sql": "UPDATE orders SET status='completed' WHERE status='pending' AND createdate < @cutoff",
    "Parameters": {
        "cutoff": "2024-01-01"
    }
}
```

## 五、页面功能设计

### 5.1 任务管理页面 (/sys/tasks)

- 任务列表 Table，支持搜索/分页/排序
- 新增任务按钮
- 编辑任务按钮
- 删除任务按钮
- 启/停 Switch
- 立即执行按钮
- 查看日志按钮

### 5.2 任务编辑弹窗

- 任务名称（必填）
- 任务描述
- 触发方式选择（Cron/Interval/Once/Startup）
- Cron表达式 或 间隔配置
- 任务类型选择（BuiltIn/Plugin/Http/Sql/Email）
- 任务参数（JSON编辑器）
- 重试次数配置
- 重试间隔配置
- 超时时间配置
- 允许并发开关

### 5.3 插件管理页面 (/sys/tplugins)

- 插件列表
- 上传插件按钮
- 删除插件按钮
- 插件详情

### 5.4 执行日志页面 (/sys/tlogs)

- 日志列表 Table
- 任务名称筛选
- 时间范围筛选
- 结果筛选
- 导出Excel按钮

### 5.5 任务详情页面 (/sys/task/:id)

- 任务基本信息
- 执行历史（最近20条）
- 手动执行按钮

## 六、关键文件清单

| 序号 | 文件路径 | 说明 |
|------|----------|------|
| 1 | Models/SysTask.cs | 任务实体 |
| 2 | Models/SysTaskLog.cs | 任务日志实体 |
| 3 | Services/Tasks/ITaskExecutor.cs | 执行器接口 |
| 4 | Services/Tasks/ITaskFactory.cs | 任务工厂接口 |
| 5 | Services/Tasks/IPluginLoader.cs | 插件加载器接口 |
| 6 | Services/Tasks/ISchedulerService.cs | 调度服务接口 |
| 7 | Services/Tasks/TaskService.cs | 任务CRUD服务 |
| 8 | Services/Tasks/SchedulerService.cs | 调度服务实现 |
| 9 | Services/Tasks/Executors/LogCleanupExecutor.cs | 日志清理 |
| 10 | Services/Tasks/Executors/DbBackupExecutor.cs | 数据库备份 |
| 11 | Services/Tasks/Executors/EmailSenderExecutor.cs | 邮件发送 |
| 12 | Services/Tasks/Executors/HttpRequestExecutor.cs | HTTP请求 |
| 13 | Services/Tasks/Executors/SqlExecutor.cs | SQL执行 |
| 14 | Services/Repository/ISysTaskRepository.cs | 仓储接口 |
| 15 | Services/Repository/SysTaskRepository.cs | 仓储实现 |
| 16 | Components/Pages/Sys/Tasks.razor | 任务管理页 |
| 17 | Components/Pages/Sys/Tasks.razor.cs | 任务管理逻辑 |
| 18 | Components/Pages/Sys/TaskLogs.razor | 执行日志页 |
| 19 | Components/Pages/Sys/TaskLogs.razor.cs | 执行日志逻辑 |
| 20 | Components/Pages/Sys/TaskPlugins.razor | 插件管理页 |

## 七、实现步骤

| 步骤 | 内容 | 工作量 |
|------|------|--------|
| 1 | 创建数据模型 SysTask、SysTaskLog | 0.5h |
| 2 | 创建任务仓储层 | 1h |
| 3 | 创建任务执行器接口和基础类 | 1h |
| 4 | 实现内置执行器（日志清理、数据库备份） | 2h |
| 5 | 实现调度服务 | 2h |
| 6 | 实现任务管理页面 | 2h |
| 7 | 实现执行日志页面 | 1h |
| 8 | 实现插件加载器 | 1h |
| 9 | 实现插件管理页面 | 1h |
| 10 | 注册服务和数据库初始化 | 1h |
| 11 | 测试和调优 | 2h |

## 八、注意事项

1. 插件上传需要安全检查，防止恶意代码
2. HTTP请求需要超时保护
3. SQL执行需要参数化防止注入
4. 并发控制需要分布式锁支持后续扩展
5. 备份文件建议压缩和加密

---

*文档版本: 1.0*
*创建时间: 2026-04-23*