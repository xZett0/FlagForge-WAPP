using System;
using FlagForge.DAL;
using FlagForge.Helpers;
using FlagForge.Models;

namespace FlagForge.WriteUps
{
    // Public read page for a single write-up. Body is rendered HTML-encoded with
    // line breaks preserved (never as raw HTML); the video is an embed URL we build
    // ourselves from a validated YouTube id.
    public partial class Detail : BasePage
    {
        private readonly WriteUpRepository _writeups = new WriteUpRepository();

        private int WriteUpId
        {
            get { int id; return int.TryParse(Request.QueryString["id"], out id) ? id : 0; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Load();
        }

        private void Load()
        {
            WriteUp w = _writeups.GetById(WriteUpId);
            if (w == null)
            {
                pnlNotFound.Visible = true;
                return;
            }

            pnlWriteUp.Visible = true;

            litTitle.Text = Server.HtmlEncode(w.Title);
            litAuthor.Text = Server.HtmlEncode(w.AuthorName);
            litChallenge.Text =
                "<a href=\"" + ResolveUrl("~/Challenges/Detail.aspx?id=" + w.ChallengeId) + "\">"
                + Server.HtmlEncode(w.ChallengeTitle) + "</a>";

            string meta = w.CreatedAt.ToString("MMM d, yyyy");
            if (w.UpdatedAt.HasValue)
                meta += " (edited " + w.UpdatedAt.Value.ToString("MMM d, yyyy") + ")";
            litMeta.Text = meta;

            // Plain-text body, HTML-encoded; the container keeps line breaks (pre-wrap).
            litBody.Text = Server.HtmlEncode(w.ContentHtml);

            // Optional video: re-derive the id from the stored (already validated)
            // URL and set an embed URL we construct. Never emit the raw stored value.
            string videoId;
            if (!string.IsNullOrEmpty(w.VideoUrl) && VideoHelper.TryGetVideoId(w.VideoUrl, out videoId))
            {
                videoFrame.Attributes["src"] = VideoHelper.EmbedUrl(videoId);
                pnlVideo.Visible = true;
            }

            // Owner-only edit affordance (shown only to the author).
            if (AuthHelper.IsLoggedIn && AuthHelper.CurrentUserId == w.UserId)
            {
                lnkEdit.NavigateUrl = ResolveUrl("~/WriteUps/Edit.aspx?id=" + w.WriteUpId);
                pnlOwner.Visible = true;
            }
        }
    }
}
