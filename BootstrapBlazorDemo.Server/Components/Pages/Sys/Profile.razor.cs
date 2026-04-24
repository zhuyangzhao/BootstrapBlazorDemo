using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sys;

public partial class Profile : ComponentBase
{
    [Inject]
    private AuthService? Auth { get; set; }

    [Inject]
    private ISysUserRepository? UserRepo { get; set; }

    [Inject]
    private ToastService? Toast { get; set; }

    [Inject]
    private SwalService? Swal { get; set; }

    public ProfileModel UserModel { get; set; } = new();

    public ChangePasswordModel PasswordModel { get; set; } = new();

    protected override void OnInitialized()
    {
        var user = Auth?.CurrentUser;
        if (user != null)
        {
            UserModel.UserName = user.UserName;
            UserModel.DisplayName = user.RealName ?? user.UserName;
            UserModel.RealName = user.RealName ?? string.Empty;
            UserModel.Email = user.Email ?? string.Empty;
            UserModel.Phone = user.Phone ?? string.Empty;
            UserModel.RoleName = user.RoleName ?? string.Empty;
            UserModel.CreateTime = user.CreateTime;
            UserModel.Status = user.Status;
        }
    }

    private async Task OnSaveDisplayName(EditContext context)
    {
        if (string.IsNullOrWhiteSpace(UserModel.DisplayName))
        {
            await ShowToast("显示名称不能为空", false);
            return;
        }

        var user = Auth?.CurrentUser;
        if (user != null)
        {
            user.RealName = UserModel.DisplayName;
            await UserRepo!.UpdateAsync(user);
            await ShowToast("显示名称", true);
        }
    }

    private async Task OnSavePassword(EditContext context)
    {
        var user = Auth?.CurrentUser;
        if (user == null)
        {
            await ShowToast("修改密码", false);
            return;
        }

        if (string.IsNullOrWhiteSpace(PasswordModel.OldPassword))
        {
            await ShowToast("请输入原密码", false);
            return;
        }

        if (user.Password != PasswordModel.OldPassword)
        {
            await ShowToast("原密码错误", false);
            return;
        }

        if (string.IsNullOrWhiteSpace(PasswordModel.NewPassword))
        {
            await ShowToast("请输入新密码", false);
            return;
        }

        if (PasswordModel.NewPassword != PasswordModel.ConfirmPassword)
        {
            await ShowToast("两次密码输入不一致", false);
            return;
        }

        user.Password = PasswordModel.NewPassword;
        await UserRepo!.UpdateAsync(user);
        PasswordModel = new();
        await ShowToast("密码修改成功", true);
    }

    private async Task ShowToast(string title, bool success)
    {
        if (success)
        {
            await Toast!.Success(title, $"{title}成功");
        }
        else
        {
            await Toast!.Error(title, title);
        }
    }

    public class ProfileModel
    {
        public string UserName { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string RealName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string RoleName { get; set; } = "";
        public DateTime CreateTime { get; set; }
        public string Status { get; set; } = "";
    }

    public class ChangePasswordModel
    {
        [Required]
        public string OldPassword { get; set; } = "";

        [Required]
        public string NewPassword { get; set; } = "";

        [Required]
        [Compare("NewPassword")]
        public string ConfirmPassword { get; set; } = "";
    }
}