using System;
using System.Web.UI;
using FlagForge.DAL;
using FlagForge.Helpers;
using FlagForge.Models;

namespace FlagForge.Challenges
{
    public partial class Detail : BasePage
    {
        private readonly ChallengeRepository _challenges = new ChallengeRepository();
        private readonly SubmissionRepository _subs = new SubmissionRepository();

        private int ChallengeId
        {
            get { int id; return int.TryParse(Request.QueryString["id"], out id) ? id : 0; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadChallenge();
        }

        private Challenge LoadChallenge()
        {
            var c = _challenges.GetById(ChallengeId, AuthHelper.CurrentUserId);

            // Guests and members can view approved challenges only. Owner/admin could
            // see pending ones, but keep it simple: only approved are public here.
            if (c == null || c.Status != "Approved")
            {
                pnlChallenge.Visible = false;
                pnlNotFound.Visible = true;
                return null;
            }

            litTitle.Text = Server.HtmlEncode(c.Title);
            litPoints.Text = c.BasePoints.ToString();
            litCreator.Text = Server.HtmlEncode(c.CreatorName);
            litSolves.Text = c.SolveCount.ToString();
            litDescription.Text = Server.HtmlEncode(c.Description);
            litBadges.Text =
                "<span class='badge badge-" + c.Difficulty.ToLower() + "'>" + c.Difficulty + "</span>" +
                "<span class='badge badge-cat'>" + Server.HtmlEncode(c.CategoryName) + "</span>";

            if (!string.IsNullOrEmpty(c.FilePath))
            {
                pnlFile.Visible = true;
                lnkFile.HRef = ResolveUrl("~/" + c.FilePath.TrimStart('~', '/'));
            }

            // Submission area depends on auth + ownership + solved state.
            if (!AuthHelper.IsLoggedIn)
            {
                pnlSubmit.Visible = false;
                pnlLoginPrompt.Visible = true;
            }
            else if (c.CreatorUserId == AuthHelper.CurrentUserId)
            {
                pnlSubmit.Visible = false;
                pnlOwner.Visible = true;
            }
            else if (c.SolvedByCurrentUser)
            {
                pnlSubmit.Visible = false;
                pnlSolved.Visible = true;
            }
            else
            {
                int tries = _subs.WrongAttempts(AuthHelper.CurrentUserId, ChallengeId);
                litAttempts.Text = tries > 0
                    ? "<p class='muted' style='font-size:12px;margin-top:8px;'>You've made "
                        + tries + " attempt" + (tries == 1 ? "" : "s") + " on this challenge.</p>"
                    : "";
            }
            return c;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            AuthHelper.RequireLogin();

            var c = _challenges.GetById(ChallengeId, AuthHelper.CurrentUserId);
            if (c == null || c.Status != "Approved")
            {
                pnlChallenge.Visible = false;
                pnlNotFound.Visible = true;
                return;
            }

            int uid = AuthHelper.CurrentUserId;

            // The creator can't score their own challenge (also enforced in the UI).
            if (c.CreatorUserId == uid)
            {
                LoadChallenge();
                return;
            }

            // Already solved? Do not double-award.
            if (_subs.HasSolved(uid, ChallengeId))
            {
                ShowResult(true, "You already solved this one.");
                LoadChallenge();
                return;
            }

            bool correct = AuthHelper.VerifyFlag(txtFlag.Text ?? "", c.FlagHash, c.FlagSalt);

            if (!correct)
            {
                _subs.InsertAttempt(ChallengeId, uid, false, null, false);
                ShowResult(false, "That flag is not right. Keep digging.");
                LoadChallenge();
                return;
            }

            // Correct. First blood = nobody has solved it yet.
            bool firstBlood = _subs.SolverCount(ChallengeId) == 0;
            int award = ScoringHelper.ComputeAward(c.BasePoints, firstBlood);

            if (_subs.InsertSolveIfFirst(ChallengeId, uid, award, firstBlood) == 0)
            {
                ShowResult(true, "You already solved this one.");
                LoadChallenge();
                return;
            }

            string msg = firstBlood
                ? "Correct, and you got first blood. +" + award + " points."
                : "Correct. +" + award + " points.";
            ShowResult(true, msg);

            // Refresh the view so it now shows the solved state.
            LoadChallenge();
        }

        private void ShowResult(bool ok, string message)
        {
            lblResult.Visible = true;
            lblResult.CssClass = ok ? "notice notice-ok" : "notice notice-error";
            lblResult.Text = Server.HtmlEncode(message);
            if (ok) txtFlag.Text = "";
        }
    }
}
