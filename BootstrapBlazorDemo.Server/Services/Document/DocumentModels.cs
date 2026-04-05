using BootstrapBlazor.Components;

namespace BootstrapBlazorDemo.Server.Services.Document;

public record DocumentState(string Name, string DisplayName, string BadgeClass);

public record StatusTransition(
    string FromStatus,
    string ToStatus,
    string ActionName,
    string ButtonIcon,
    Color ButtonColor);

public record ButtonConfig(
    string Key,
    string Text,
    string Icon,
    Color Color,
    Func<IDocument, bool> VisibleCondition,
    Func<IDocument, bool> EnabledCondition);

public record DocumentTypeConfig(
    string DocumentType,
    List<DocumentState> States,
    List<StatusTransition> Transitions,
    List<ButtonConfig> Buttons);
