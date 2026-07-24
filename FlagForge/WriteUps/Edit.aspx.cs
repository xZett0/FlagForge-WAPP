using System;
using FlagForge.DAL;
using FlagForge.Helpers;
using FlagForge.Models;

namespace FlagForge.WriteUps
{
    // Edit or delete your OWN write-up. Ownership is enforced on load (code-behind)
    // and again in the Update/Delete SQL (WHERE UserId = current user).
    public partial class Edit : BasePage
    {
        private readonly WriteUpRepository _writeups = new WriteUpRepository();

        private int WriteUpId
        {
            get { int id; return int.TryParse(Request.QueryString["id"], out id) ? id : 0; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin();
            if (!IsPostBack) LoadForEdit();
        }

        private void LoadForEdit()
        {
            WriteUp w = _writeups.GetById(WriteUpId);

            // Don't reveal whether it exists: missing and not-yours look identical.
            if (w == null || w.UserId != AuthHelper.CurrentUserId)
            {
                pnlDenied.Visible = true;
                pnlForm.Visible = false;
                return;
            }

            pnlForm.Visible = true;
            litChallenge.Text = Server.HtmlEncode(w.ChallengeTitle);
            txtTitle.Text = w.Title;   // TextBox.Text is HTML-encoded when rendered as the value attribute
            txtBody.Text = w.ContentHtml;
            txtVideo.Text = w.VideoUrl;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            AuthHelper.RequireLogin();

            string title = ValidationHelper.SafeTrim(txtTitle.Text, 160);
            string body = (txtBody.Text ?? "").Trim();
            if (!ValidationHelper.IsRequired(title) || !ValidationHelper.IsRequired(body))
            {
                Fail("Fill in the title and the write-up.");
                return;
            }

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
                WriteUpId = WriteUpId,
                UserId = AuthHelper.CurrentUserId,   // owner check lives in the WHERE clause
                Title = title,
                ContentHtml = body,
                VideoUrl = videoUrl
            };

            // 0 rows => not the owner (or gone). Fail closed rather than silently no-op.
            if (_writeups.Update(w) == 0)
            {
                Fail("That write-up couldn't be updated.");
                return;
            }

            Response.Redirect("~/WriteUps/Detail.aspx?id=" + WriteUpId);
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin();
            _writeups.Delete(WriteUpId, AuthHelper.CurrentUserId); // owner-checked in SQL
            Response.Redirect("~/WriteUps/List.aspx");
        }

        private void Fail(string msg)
        {
            lblMessage.Visible = true;
            lblMessage.CssClass = "notice notice-error";
            lblMessage.Text = Server.HtmlEncode(msg);
        }
    }
}
