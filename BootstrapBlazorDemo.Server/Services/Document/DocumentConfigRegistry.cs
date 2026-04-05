namespace BootstrapBlazorDemo.Server.Services.Document;

public class DocumentConfigRegistry
{
    private readonly Dictionary<string, DocumentTypeConfig> _configs = new();

    public void Register(DocumentTypeConfig config)
    {
        _configs[config.DocumentType] = config;
    }

    public DocumentTypeConfig GetConfig(string documentType)
    {
        return _configs.TryGetValue(documentType, out var config)
            ? config
            : throw new InvalidOperationException($"未注册的单据类型: {documentType}");
    }

    public bool HasConfig(string documentType) => _configs.ContainsKey(documentType);
}
