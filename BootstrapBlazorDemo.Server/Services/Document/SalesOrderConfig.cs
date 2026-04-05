using BootstrapBlazor.Components;

namespace BootstrapBlazorDemo.Server.Services.Document;

public static class SalesOrderConfig
{
    public static DocumentTypeConfig Create()
    {
        return new DocumentTypeConfig(
            DocumentType: "SalesOrder",
            States: new List<DocumentState>
            {
                new("待审核", "待审核", "bg-warning text-dark"),
                new("已审核", "已审核", "bg-info"),
                new("已发货", "已发货", "bg-primary"),
                new("已完成", "已完成", "bg-success")
            },
            Transitions: new List<StatusTransition>
            {
                new("待审核", "已审核", "审核", "fa fa-check", Color.Success),
                new("已审核", "待审核", "弃审", "fa fa-undo", Color.Warning),
                new("已审核", "已发货", "发货", "fa fa-truck", Color.Primary),
                new("已发货", "已完成", "收款", "fa fa-money-bill", Color.Success)
            },
            Buttons: new List<ButtonConfig>
            {
                new("Edit", "编辑", "fa fa-edit", Color.Primary,
                    doc => doc.Status == "待审核",
                    doc => doc.Status == "待审核"),
                new("Delete", "删除", "fa fa-trash", Color.Danger,
                    doc => doc.Status == "待审核",
                    doc => doc.Status == "待审核"),
                new("Print", "打印", "fa fa-print", Color.Info,
                    _ => true,
                    _ => true)
            }
        );
    }
}
