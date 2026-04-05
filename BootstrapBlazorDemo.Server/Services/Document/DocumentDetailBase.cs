using BootstrapBlazor.Components;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Services.Document;

public abstract class DocumentDetailBase<TDocument> : ComponentBase where TDocument : class, IDocument
{
    [Inject]
    protected DocumentService? DocService { get; set; }

    [Inject]
    protected NavigationManager? NavManager { get; set; }

    protected TDocument? Document { get; set; }

    protected bool IsEditMode { get; set; }

    protected string? DocumentTitle { get; set; }

    protected void OnEdit()
    {
        if (Document != null)
        {
            IsEditMode = true;
        }
    }

    protected void OnSave()
    {
        IsEditMode = false;
    }

    protected void OnDelete()
    {
        NavManager?.NavigateTo(GetListUrl(), true);
    }

    protected void OnTransition(string actionName)
    {
        if (Document != null && DocService != null)
        {
            if (DocService.TryTransition(Document, actionName))
            {
                StateHasChanged();
            }
        }
    }

    protected void OnPrint()
    {
    }

    protected void GoBack()
    {
        NavManager?.NavigateTo(GetListUrl());
    }

    protected List<ButtonConfig> GetToolbarButtons()
    {
        if (Document == null || DocService == null) return new();
        return DocService.GetButtons(Document, IsEditMode);
    }

    protected List<StatusTransition> GetAvailableTransitions()
    {
        if (Document == null || DocService == null) return new();
        return DocService.GetAvailableTransitions(Document);
    }

    protected DocumentState? GetCurrentState()
    {
        if (Document == null || DocService == null) return null;
        return DocService.GetState(Document);
    }

    protected abstract string GetListUrl();
}
