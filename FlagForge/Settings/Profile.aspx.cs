using System;
using FlagForge.DAL;
using FlagForge.Helpers;
using FlagForge.Models;

namespace FlagForge.Settings
{
    // Login-required account settings: profile (name/bio/theme) and password change.
    public partial class Profile : BasePage
    {
        private readonly UserRepository _users = new UserRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin();
            if (!IsPostBack) LoadProfile();
        }

        private void LoadProfile()
        {
            var u = _users.GetById(AuthHelper.CurrentUserId);
            if (u == null) return;

            txtDisplayName.Text = string.IsNullOrEmpty(u.DisplayName) ? u.Username : u.DisplayName;
            txtBio.Text = u.Bio;
            SetThemeSelection(u.Theme);
        }

        private void SetThemeSelection(string theme)
        {
            string t = (theme ?? "").ToLowerInvariant();
            if (t != "light" && t != "dark" && t != "terminal") t = "dark";
            ddlTheme.SelectedValue = t;
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string displayName = ValidationHelper.SafeTrim(txtDisplayName.Text, 80);
            string bio = ValidationHelper.SafeTrim(txtBio.Text, 500);
            string theme = ddlTheme.SelectedValue;

            if (!ValidationHelper.IsRequired(displayName))
            {
                Fail("Enter a display name.");
                return;
            }
            if (theme != "light" && theme != "dark" && theme != "terminal")
            {
                Fail("Pick a valid theme.");
                return;
            }

            var u = new User
            {
                UserId = AuthHelper.CurrentUserId,
                DisplayName = displayName,
                Bio = string.IsNullOrEmpty(bio) ? null : bio,
                Theme = theme
            };
            _users.UpdateProfile(u);

            // Persist to the account (done above) and apply immediately this session.
            ThemeHelper.SetTheme(theme);

            Succeed("Profile saved.");
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            var u = _users.GetById(AuthHelper.CurrentUserId);
            if (u == null) { Fail("Something went wrong. Please sign in again."); return; }

            string current = txtCurrent.Text ?? "";
            string newPwd = txtNew.Text ?? "";

            if (!AuthHelper.VerifyPassword(current, u.PasswordHash, u.PasswordSalt))
            {
                Fail("Your current password is incorrect.");
                return;
            }
            if (!ValidationHelper.IsStrongPassword(newPwd))
            {
                Fail("New password must be at least 8 characters and include a letter and a number.");
                return;
            }

            string hash, salt;
            AuthHelper.CreatePasswordHash(newPwd, out hash, out salt);
            _users.UpdatePassword(u.UserId, hash, salt);

            txtCurrent.Text = txtNew.Text = txtConfirm.Text = "";
            Succeed("Password changed.");
        }

        private void Succeed(string msg)
        {
            lblMessage.Visible = true;
            lblMessage.CssClass = "notice notice-ok";
            lblMessage.Text = Server.HtmlEncode(msg);
        }

        private void Fail(string msg)
        {
            lblMessage.Visible = true;
            lblMessage.CssClass = "notice notice-error";
            lblMessage.Text = Server.HtmlEncode(msg);
        }
    }
}
