using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sys;

public partial class EnumItemEdit
{
    [Parameter]
    public SysEnumItem Model { get; set; } = new();

    [Parameter]
    public string EnumTypeName { get; set; } = "";

    [Parameter]
    public Func<SysEnumItem, Task<bool>>? OnSave { get; set; }

    [CascadingParameter]
    private Func<Task>? CloseDialogAsync { get; set; }

    private async Task Save()
    {
        if (OnSave != null && Model != null)
        {
            var result = await OnSave(Model);
            if (result && CloseDialogAsync != null)
            {
                await CloseDialogAsync();
            }
        }
    }

    private async Task Cancel()
    {
        if (CloseDialogAsync != null)
        {
            await CloseDialogAsync();
        }
    }
}