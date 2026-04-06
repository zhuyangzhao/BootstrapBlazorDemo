namespace BootstrapBlazorDemo.Server.Services.Document;

public class DocumentService
{
    private readonly DocumentConfigRegistry _registry;

    public DocumentService(DocumentConfigRegistry registry)
    {
        _registry = registry;
    }

    public List<StatusTransition> GetAvailableTransitions(IDocument doc)
    {
        var config = _registry.GetConfig(doc.DocumentType);
        return config.Transitions.Where(t => t.FromStatus == doc.Status).ToList();
    }

    public bool TryTransition(IDocument doc, string actionName)
    {
        var config = _registry.GetConfig(doc.DocumentType);
        var transition = config.Transitions
            .FirstOrDefault(t => t.FromStatus == doc.Status && t.ActionName == actionName);

        if (transition == null) return false;

        doc.Status = transition.ToStatus;
        return true;
    }

    public List<ButtonConfig> GetButtons(IDocument doc, bool isEditMode)
    {
        var config = _registry.GetConfig(doc.DocumentType);
        return config.Buttons
            .Where(b => b.VisibleCondition(doc) && (!isEditMode || b.Key == "Save"))
            .ToList();
    }

    public DocumentState? GetState(IDocument doc)
    {
        var config = _registry.GetConfig(doc.DocumentType);
        return config.States.FirstOrDefault(s => s.Name == doc.Status);
    }

    public bool IsButtonEnabled(ButtonConfig button, IDocument doc)
    {
        return button.EnabledCondition(doc);
    }

    public bool CanEdit(IDocument doc)
    {
        var config = _registry.GetConfig(doc.DocumentType);
        var btn = config.Buttons.FirstOrDefault(b => b.Key == "Edit");
        return btn?.VisibleCondition(doc) ?? false;
    }

    public bool CanDelete(IDocument doc)
    {
        var config = _registry.GetConfig(doc.DocumentType);
        var btn = config.Buttons.FirstOrDefault(b => b.Key == "Delete");
        return btn?.VisibleCondition(doc) ?? false;
    }
}
