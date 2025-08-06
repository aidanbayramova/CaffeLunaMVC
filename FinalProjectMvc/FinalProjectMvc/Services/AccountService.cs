using FinalProjectMvc.Helpers.Enums;
using FinalProjectMvc.Models;
using FinalProjectMvc.Services.Interfaces;
using FinalProjectMvc.ViewModels.UI.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace FinalProjectMvc.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IEmailService _emailService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUrlHelper _urlHelper;

        public AccountService(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IEmailService emailService,
            IHttpContextAccessor httpContextAccessor,
            IUrlHelperFactory urlHelperFactory,
            IActionContextAccessor actionContextAccessor)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _httpContextAccessor = httpContextAccessor;
            _urlHelper = urlHelperFactory.GetUrlHelper(actionContextAccessor.ActionContext);
        }

        public async Task<IdentityResult> RegisterAsync(RegisterVM request)
        {
            AppUser user = new()
            {
                FullName = request.FullName,
                Email = request.Email,
                UserName = request.UserName
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded) return result;

            await _userManager.AddToRoleAsync(user, Roles.Member.ToString());

            string token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            string url = _urlHelper.Action("ConfirmEmail", "Account", new
            {
                userId = user.Id,
                token
            }, _httpContextAccessor.HttpContext.Request.Scheme);

            string subject = "Welcome to Luna";
            string emailHtml = File.ReadAllText("wwwroot/sends/register.html")
                                   .Replace("{{link}}", url)
                                   .Replace("{{fullName}}", user.FullName);

            _emailService.SendAsync(user.Email, subject, emailHtml);

            return result;
        }

        public async Task ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null) throw new ArgumentException("User not found");

            await _userManager.ConfirmEmailAsync(user, token);
            await _signInManager.SignInAsync(user, false);
        }

        public async Task<SignInResult> LoginAsync(LoginVM request)
        {
            AppUser dbUser = await _userManager.FindByEmailAsync(request.EmailOrUsername);

            if (dbUser is null)
            {
                dbUser = await _userManager.FindByNameAsync(request.EmailOrUsername);
            }

            if (dbUser is null)
            {
                return SignInResult.Failed;
            }

            var result = await _signInManager.PasswordSignInAsync(dbUser, request.Password, request.IsRememberMe, false);

            return result;
        }

        public async Task<bool> ForgotPasswordAsync(ForgotPasswordVM model)
        {
            var existUser = await _userManager.FindByEmailAsync(model.Email);

            if (existUser is null || !existUser.EmailConfirmed)
            {
                return false;
            }

            string token = await _userManager.GeneratePasswordResetTokenAsync(existUser);

            string link = _urlHelper.Action("ResetPassword", "Account", new
            {
                userId = existUser.Id,
                token
            }, _httpContextAccessor.HttpContext.Request.Scheme);

            string subject = "Reset Password";
            string html = File.ReadAllText("wwwroot/sends/reset.html");

            html = html.Replace("{{fullName}}", existUser.FullName)
                       .Replace("{{link}}", link);

            _emailService.SendAsync(existUser.Email, subject, html);

            return true;
        }

        public async Task<IdentityResult> ResetPasswordAsync(ResetPasswordVM model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user is null)
                return IdentityResult.Failed(new IdentityError { Description = "User not found" });

            if (await _userManager.CheckPasswordAsync(user, model.Password))
            {
                return IdentityResult.Failed(new IdentityError { Description = "New password can't be same as old password" });
            }

            return await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
        }


        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }


        public async Task<string> EditEmailAsync(string userId, string email)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return "User not found";

            if (string.IsNullOrWhiteSpace(email)) return "Email cannot be empty";

            if (user.Email == email)
                return "New email cannot be the same as the current one.";

            var emailExists = await _userManager.FindByEmailAsync(email);
            if (emailExists != null)
                return "This email is already taken.";

            user.Email = email;
            user.NormalizedEmail = email.ToUpper();

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return string.Join(", ", result.Errors.Select(e => e.Description));

            _emailService.SendAsync(
      to: email,
      subject: "Email Updated",
      html: $@"
        <!DOCTYPE html>
        <html lang='en'>
        <head>
            <meta charset='UTF-8'>
            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
            <title>Email Updated</title>
            <style>
                body {{
                    background-color: #121D23;
                    color: #f8f8f8;
                    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                    padding: 40px;
                    text-align: center;
                }}

                .container {{
                    background: rgba(255, 255, 255, 0.05);
                    border: 1px solid rgba(201, 165, 129, 0.2);
                    border-radius: 20px;
                    max-width: 600px;
                    margin: 0 auto;
                    padding: 40px 30px;
                    box-shadow: 0 6px 24px rgba(0,0,0,0.3);
                    backdrop-filter: blur(10px);
                }}

                h2 {{
                    color: #e6c08f;
                    font-size: 24px;
                    margin-bottom: 20px;
                }}

                p {{
                    font-size: 16px;
                    line-height: 1.6;
                    margin-bottom: 30px;
                }}

                .btn {{
                    background-color: #e6c08f;
                    color: #121D23;
                    padding: 12px 25px;
                    text-decoration: none;
                    border-radius: 30px;
                    font-weight: 600;
                    transition: all 0.3s ease;
                    display: inline-block;
                }}

                .btn:hover {{
                    background-color: #d4b896;
                }}

                .footer {{
                    margin-top: 40px;
                    font-size: 14px;
                    color: #888;
                }}
            </style>
        </head>
        <body>
            <div class='container'>
                <h2>Email Address Updated</h2>
                <p>Your email has been successfully updated in your Caffe Luna account.</p>
                <a href='https://caffeluna.az' class='btn'>Return to Caffe Luna</a>
                <div class='footer'>
                    &copy; {(DateTime.UtcNow.Year)} Caffe Luna. All rights reserved.
                </div>
            </div>
        </body>
        </html>"
  );


            return "Email successfully updated.";
        }

        public async Task<string> EditUsernameAsync(string userId, string username)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return "User not found";

            if (string.IsNullOrWhiteSpace(username)) return "Username cannot be empty";

            if (user.UserName == username)
                return "New username cannot be the same as the current one.";

            var usernameExists = await _userManager.FindByNameAsync(username);
            if (usernameExists != null)
                return "This username is already taken.";

            user.UserName = username;
            user.NormalizedUserName = username.ToUpper();

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return string.Join(", ", result.Errors.Select(e => e.Description));

            _emailService.SendAsync(
                to: user.Email,
                subject: "Username Updated",
                html: $"<p>Your username has been successfully updated to <strong>{username}</strong>.</p>"
            );

            return "Username successfully updated.";
        }


    }
}
