using BootstrapBlazorDemo.Server.Models;
using Microsoft.Extensions.Logging;

namespace BootstrapBlazorDemo.Server.Services.Tasks;

public abstract class BaseTaskExecutor : ITaskExecutor
{
    public abstract string Name { get; }
    public abstract string Description { get; }
    
    protected ILogger? Logger { get; set; }
    
    public virtual Task ExecuteAsync(IServiceProvider provider, SysTask task, CancellationToken cancellationToken)
    {
        return ExecuteCoreAsync(provider, task, cancellationToken);
    }
    
    protected abstract Task ExecuteCoreAsync(IServiceProvider provider, SysTask task, CancellationToken cancellationToken);
    
    protected Task LogInfo(string message)
    {
        if (Logger != null)
        {
            Logger.LogInformation("[{TaskName}] {Message}", Name, message);
        }
        return Task.CompletedTask;
    }
    
    protected Task LogError(string message, Exception? ex = null)
    {
        if (Logger != null)
        {
            if (ex != null)
                Logger.LogError(ex, "[{TaskName}] {Message}", Name, message);
            else
                Logger.LogError("[{TaskName}] {Message}", Name, message);
        }
        return Task.CompletedTask;
    }
}