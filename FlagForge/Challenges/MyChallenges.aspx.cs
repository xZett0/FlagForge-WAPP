using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using FlagForge.DAL;
using FlagForge.Helpers;

namespace FlagForge.Challenges
{
    public partial class MyChallenges : BasePage
    {
        private readonly ChallengeRepository _challenges = new ChallengeRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin();
            if (!IsPostBack)
            {
                if (Request.QueryString["submitted"] == "1")
                    Show("Challenge submitted. It is now waiting for admin approval.", true);
                Bind();
            }
        }

        private void Bind()
        {
            var list = _challenges.GetByCreator(AuthHelper.CurrentUserId);
            if (list.Count == 0)
            {
                pnlEmpty.Visible = true;
                rpt.DataSource = null; rpt.DataBind();
            }
            else
            {
                pnlEmpty.Visible = false;
                rpt.DataSource = list; rpt.DataBind();
            }
        }

        protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "del")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                int affected = _challenges.Delete(id, AuthHelper.CurrentUserId);
                if (affected > 0)
                    Show("Challenge deleted.", true);
                else
                    Show("That challenge could not be deleted (it may already have solves).", false);
                Bind();
            }
        }

        // Exposed to the markup for the status pill (+ reason when rejected).
        protected string StatusCell(string status, string rejectReason)
        {
            switch (status)
            {
                case "Approved":
                    return "<span class='badge badge-easy'>Approved</span>";
                case "Rejected":
                    string badge = "<span class='badge badge-firstblood'>Rejected</span>";
                    if (!string.IsNullOrWhiteSpace(rejectReason))
                        badge += "<div class='muted' style='font-size:12px;margin-top:6px;'>Reason: "
                                 + Server.HtmlEncode(rejectReason) + "</div>";
                    return badge;
                default:
                    return "<span class='badge badge-medium'>Pending</span>";
            }
        }

        private void Show(string msg, bool ok)
        {
            lblMessage.Visible = true;
            lblMessage.CssClass = ok ? "notice notice-ok" : "notice notice-error";
            lblMessage.Text = Server.HtmlEncode(msg);
        }
    }
}
