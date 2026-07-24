using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using FlagForge.DAL;
using FlagForge.Helpers;
using FlagForge.Models;

namespace FlagForge.Admin
{
    // Admin-only user management: change roles, delete accounts.
    // Self-protection and FK-safety are enforced here in code-behind.
    public partial class Users : BasePage
    {
        private readonly UserRepository _users = new UserRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireAdmin();
            if (!IsPostBack) Bind();
        }

        private void Bind()
        {
            rptUsers.DataSource = _users.GetAll();
            rptUsers.DataBind();
        }

        // Hide destructive actions on the current admin's own row.
        protected void rptUsers_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            var user = (User)e.Item.DataItem;
            if (user.UserId == AuthHelper.CurrentUserId)
            {
                var litYou = e.Item.FindControl("litYou") as Literal;
                if (litYou != null) litYou.Visible = true;
                var actions = e.Item.FindControl("pnlActions") as Panel;
                if (actions != null) actions.Visible = false;
            }
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            AuthHelper.RequireAdmin();

            int userId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out userId))
                return;

            // Never let an admin act on their own account here.
            if (userId == AuthHelper.CurrentUserId)
            {
                ShowResult(false, "You can't change your own account here.");
                return;
            }

            if (e.CommandName == "ToggleRole")
            {
                var target = _users.GetById(userId);
                if (target == null) { ShowResult(false, "That user no longer exists."); Bind(); return; }

                string newRole = target.Role == "Admin" ? "Member" : "Admin";
                _users.SetRole(userId, newRole);
                ShowResult(true, Server.HtmlEncode(target.Username) + " is now " + newRole + ".");
            }
            else if (e.CommandName == "DeleteUser")
            {
                var target = _users.GetById(userId);
                if (target == null) { ShowResult(false, "That user no longer exists."); Bind(); return; }

                if (_users.HasDependentRecords(userId))
                {
                    ShowResult(false, "Can't delete " + Server.HtmlEncode(target.Username)
                        + " - they own challenges, submissions or write-ups.");
                    return;
                }
                _users.Delete(userId);
                ShowResult(true, "User " + Server.HtmlEncode(target.Username) + " deleted.");
            }

            Bind();
        }

        private void ShowResult(bool ok, string messageHtmlSafe)
        {
            lblResult.Visible = true;
            lblResult.CssClass = ok ? "notice notice-ok" : "notice notice-error";
            // messageHtmlSafe already has usernames HtmlEncoded by callers.
            lblResult.Text = messageHtmlSafe;
        }
    }
}
