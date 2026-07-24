using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using FlagForge.DAL;
using FlagForge.Helpers;

namespace FlagForge.Admin
{
    // Admin-only queue for reviewing pending challenge submissions.
    public partial class Approvals : BasePage
    {
        private readonly ChallengeRepository _challenges = new ChallengeRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireAdmin();
            if (!IsPostBack) Bind();
        }

        private void Bind()
        {
            var pending = _challenges.GetByStatus("Pending");

            litCount.Text = pending.Count == 0
                ? ""
                : (pending.Count == 1 ? "1 challenge awaiting review" : pending.Count + " challenges awaiting review");

            pnlEmpty.Visible = pending.Count == 0;
            rptPending.DataSource = pending;
            rptPending.DataBind();
        }

        // Builds a safe attachment link. FilePath is a server-generated relative path
        // (Guid + known extension), never raw user text.
        protected string BuildFileLink(object filePath)
        {
            string rel = filePath as string;
            if (string.IsNullOrEmpty(rel)) return "";
            string url = ResolveUrl("~/" + rel.TrimStart('~', '/'));
            return "<a class=\"muted\" style=\"font-size:13px;\" href=\"" + url + "\">Download attachment</a>";
        }

        protected void rptPending_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            AuthHelper.RequireAdmin();

            int challengeId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out challengeId))
                return;

            int adminId = AuthHelper.CurrentUserId;

            if (e.CommandName == "Approve")
            {
                int n = _challenges.Approve(challengeId, adminId);
                ShowResult(n > 0, n > 0
                    ? "Challenge approved and published."
                    : "That challenge was no longer pending.");
            }
            else if (e.CommandName == "Reject")
            {
                var txt = e.Item.FindControl("txtReason") as TextBox;
                string reason = txt == null ? "" : (txt.Text ?? "").Trim();
                if (!ValidationHelper.IsRequired(reason))
                {
                    ShowResult(false, "Enter a reason before rejecting.");
                    return;   // keep the queue as-is so the admin can type a reason
                }
                int n = _challenges.Reject(challengeId, adminId, ValidationHelper.SafeTrim(reason, 300));
                ShowResult(n > 0, n > 0
                    ? "Challenge rejected."
                    : "That challenge was no longer pending.");
            }

            Bind();
        }

        private void ShowResult(bool ok, string message)
        {
            lblResult.Visible = true;
            lblResult.CssClass = ok ? "notice notice-ok" : "notice notice-error";
            lblResult.Text = Server.HtmlEncode(message);
        }
    }
}
