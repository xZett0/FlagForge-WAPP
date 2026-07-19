using System;
using System.Web.UI;
using FlagForge.DAL;
using FlagForge.Helpers;
using FlagForge.Models;

namespace FlagForge.Account
{
    public partial class Register : BasePage
    {
        private readonly UserRepository _users = new UserRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (AuthHelper.IsLoggedIn)
                Response.Redirect("~/Dashboard/Dashboard.aspx");
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            // Client validators already ran, but never trust them. Re-check on the server.
            if (!Page.IsValid) return;

            string username = (txtUsername.Text ?? "").Trim();
            string email = (txtEmail.Text ?? "").Trim();
            string password = txtPassword.Text ?? "";

            if (!ValidationHelper.IsValidUsername(username)) { Fail("That username is not allowed."); return; }
            if (!ValidationHelper.IsValidEmail(email)) { Fail("That email is not valid."); return; }
            if (!ValidationHelper.IsStrongPassword(password)) { Fail("Password needs 8+ characters with a letter and a number."); return; }

            if (_users.UsernameExists(username)) { Fail("That username is taken."); return; }
            if (_users.EmailExists(email)) { Fail("That email is already registered."); return; }

            string hash, salt;
            AuthHelper.CreatePasswordHash(password, out hash, out salt);

            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = "Member",
                DisplayName = username,
                Theme = "dark"
            };

            _users.Insert(user);

            // Send them to login with a success flag.
            Response.Redirect("~/Account/Login.aspx?registered=1");
        }

        private void Fail(string msg)
        {
            lblMessage.Text = Server.HtmlEncode(msg);
            lblMessage.Visible = true;
        }
    }
}
