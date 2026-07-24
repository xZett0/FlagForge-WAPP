using System;
using System.Web.UI.WebControls;
using FlagForge.DAL;
using FlagForge.Helpers;
using FlagForge.Models;

namespace FlagForge.WriteUps
{
    // Publish a write-up. Login required, and the chosen challenge must be one the
    // user has actually solved (enforced again on submit, not just in the dropdown).
    public partial class Create : BasePage
    {
        private readonly WriteUpRepository _writeups = new WriteUpRepository();
        private readonly SubmissionRepository _subs = new SubmissionRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin();
            if (!IsPostBack) LoadSolvedChallenges();
        }

        private void LoadSolvedChallenges()
        {
            var solved = _writeups.GetSolvedChallengesForUser(AuthHelper.CurrentUserId);
            if (solved.Count == 0)
            {
                pnlForm.Visible = false;
                pnlNoSolved.Visible = true;
                return;
            }

            ddlChallenge.Items.Clear();
            foreach (var c in solved)
                ddlChallenge.Items.Add(new ListItem(c.Title, c.ChallengeId.ToString()));
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            AuthHelper.RequireLogin();

            int uid = AuthHelper.CurrentUserId;

            int challengeId;
            if (!int.TryParse(ddlChallenge.SelectedValue, out challengeId))
            {
                Fail("Pick a challenge.");
                return;
            }

            // Re-check the solve server-side: the dropdown can be tampered with.
            if (!_subs.HasSolved(uid, challengeId))
            {
                Fail("You can only write up a challenge you've solved.");
                return;
            }

            string title = ValidationHelper.SafeTrim(txtTitle.Text, 160);
            string body = (txtBody.Text ?? "").Trim();
            if (!ValidationHelper.IsRequired(title) || !ValidationHelper.IsRequired(body))
            {
                Fail("Fill in the title and the write-up.");
                return;
            }

            // Video is optional; if present it must be a valid YouTube link. We store
            // the canonical watch URL, never the raw user string.
            string videoUrl = null;
            string rawVideo = (txtVideo.Text ?? "").Trim();
            if (rawVideo.Length > 0)
            {
                string videoId;
                if (!VideoHelper.TryGetVideoId(rawVideo, out videoId))
                {
                    Fail("That doesn't look like a YouTube link. Enter a YouTube URL or leave it blank.");
                    return;
                }
                videoUrl = VideoHelper.CanonicalWatchUrl(videoId);
            }

            var w = new WriteUp
            {
                ChallengeId = challengeId,
                UserId = uid,
                Title = title,
                ContentHtml = body,   // stored as plain text; rendered HTML-encoded
                VideoUrl = videoUrl
            };

            int newId = _writeups.Insert(w);
            Response.Redirect("~/WriteUps/Detail.aspx?id=" + newId);
        }

        private void Fail(string msg)
        {
            lblMessage.Visible = true;
            lblMessage.CssClass = "notice notice-error";
            lblMessage.Text = Server.HtmlEncode(msg);
        }
    }
}
