using BootstrapBlazorDemo.Server.Models;

namespace BootstrapBlazorDemo.Server.Services;

public class OrderButtonService
{
    public bool CanEdit(OrderMain order) => order.Status == "待审核";

    public bool CanDelete(OrderMain order) => order.Status == "待审核";

    public bool CanAudit(OrderMain order) => order.Status == "待审核";

    public bool CanUnaudit(OrderMain order) => order.Status == "已审核";

    public bool CanShip(OrderMain order) => order.Status == "已审核";

    public bool CanReceivePayment(OrderMain order) => order.Status == "已发货";

    public bool ShowAuditButton(OrderMain order) => true;

    public bool ShowUnauditButton(OrderMain order) => order.Status == "已审核";

    public bool ShowShipButton(OrderMain order) => order.Status == "已审核";

    public bool ShowReceivePaymentButton(OrderMain order) => order.Status == "已发货";
}
