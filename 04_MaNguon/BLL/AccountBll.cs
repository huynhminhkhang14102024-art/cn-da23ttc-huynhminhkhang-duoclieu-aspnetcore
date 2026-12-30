using System.Security.Claims;
using DuocLieuMVC.DAL;
using DuocLieuMVC.Models;
using DuocLieuMVC.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace DuocLieuMVC.BLL;

public sealed class AccountBll(UserManager<AppUser> users, SignInManager<AppUser> signIn, IdentityAccountDal accounts)
{
    public Task<IdentityResult> RegisterAsync(RegisterVm model)
    {
        var email = model.Email.Trim();
        var user = new AppUser { UserName = email, Email = email, FullName = model.FullName.Trim() };
        return accounts.CreateWithRoleAsync(user, model.Password, "User");
    }

    public async Task<(SignInResult Result, bool Admin)> LoginAsync(LoginVm model)
    {
        var user = await users.FindByEmailAsync(model.Email.Trim());
        if (user is null) return (SignInResult.Failed, false);
        var result = await signIn.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
        return (result, result.Succeeded && await users.IsInRoleAsync(user, "Admin"));
    }

    public Task LogoutAsync() => signIn.SignOutAsync();

    public async Task<(string UserId, string Address, string Token)?> CreatePasswordResetActionAsync(string email)
    {
        var user = await users.FindByEmailAsync(email.Trim());
        if (user?.Email is not { } address) return null;

        var token = await users.GeneratePasswordResetTokenAsync(user);
        return (user.Id, address, token);
    }

    public async Task<IdentityResult?> ResetPasswordAsync(string userId, string token, string password)
    {
        var user = await users.FindByIdAsync(userId);
        return user is not null ? await users.ResetPasswordAsync(user, token, password) : null;
    }

    public async Task<IdentityResult?> ChangePasswordAsync(ClaimsPrincipal principal, ChangePasswordVm model)
    {
        var user = await users.GetUserAsync(principal);
        if (user is null) return null;
        var result = await users.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (result.Succeeded) await signIn.RefreshSignInAsync(user);
        return result;
    }
}
