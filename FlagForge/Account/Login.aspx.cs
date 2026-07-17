using System;
using System.Web.UI;
using FlagForge.DAL;
using FlagForge.Helpers;
using FlagForge.Models;

namespace FlagForge.Account
{
    public partial class Login : Page
    {
        private readonly UserRepository _users = new UserRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (AuthHelper.IsLoggedIn) { Response.Redirect("~/Dashboard/Dashboard.aspx"); return; }
                if (Request.QueryString["registered"] == "1")
                {
                    lblOk.Text = "Account created. Log in to get started.";
                    lblOk.Visible = true;
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string login = (txtUsername.Text ?? "").Trim();
            string password = txtPassword.Text ?? "";

            // Allow login by username OR email.
            User user = login.Contains("@") ? FindByEmail(login) : _users.GetByUsername(login);

            if (user == null || !AuthHelper.VerifyPassword(password, user.PasswordHash, user.PasswordSalt))
            {
                lblMessage.Text = "Wrong username or password.";
                lblMessage.Visible = true;
                return;
            }

            AuthHelper.SignIn(user.UserId, user.Username, user.Role, user.Theme);

            string returnUrl = Request.QueryString["returnUrl"];
            if (!string.IsNullOrEmpty(returnUrl) && returnUrl.StartsWith("/"))
                Response.Redirect(returnUrl);
            else
                Response.Redirect("~/Dashboard/Dashboard.aspx");
        }

        private User FindByEmail(string email)
        {
            // Small helper query kept local; could move to UserRepository if reused.
            var dt = FlagForge.Data.DbHelper.ExecuteQuery(
                "SELECT * FROM Users WHERE Email = @e",
                new System.Data.SqlClient.SqlParameter("@e", email));
            if (dt.Rows.Count == 0) return null;
            return _users.GetById((int)dt.Rows[0]["UserId"]);
        }
    }
}
