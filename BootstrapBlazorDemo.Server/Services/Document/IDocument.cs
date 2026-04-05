namespace BootstrapBlazorDemo.Server.Services.Document;

public interface IDocument
{
    string DocumentType { get; }
    string Status { get; set; }
    bool IsNew { get; }
}
