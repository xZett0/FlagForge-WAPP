using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using FlagForge.DAL;
using FlagForge.Helpers;
using FlagForge.Models;

namespace FlagForge.Challenges
{
    public partial class Create : Page
    {
        private readonly ChallengeRepository _challenges = new ChallengeRepository();
        private readonly CategoryRepository _categories = new CategoryRepository();

        // Upload safety: /Uploads is web-servable, so only accept known-safe
        // challenge attachment types and cap the size.
        private static readonly string[] AllowedExtensions =
            { ".zip", ".txt", ".pdf", ".png", ".jpg", ".jpeg", ".gif", ".pcap", ".bin" };
        private const int MaxUploadBytes = 4 * 1024 * 1024; // 4 MB (matches ASP.NET's default request cap)

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin();
            // Site.Master owns the single server form; a FileUpload needs it posted
            // as multipart/form-data or the file never reaches the server.
            Form.Enctype = "multipart/form-data";
            if (!IsPostBack) LoadCategories();
        }

        private void LoadCategories()
        {
            ddlCategory.Items.Clear();
            foreach (var cat in _categories.GetAll())
                ddlCategory.Items.Add(new ListItem(cat.Name, cat.CategoryId.ToString()));
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string title = ValidationHelper.SafeTrim(txtTitle.Text, 120);
            string desc = (txtDescription.Text ?? "").Trim();
            string flag = (txtFlag.Text ?? "").Trim();
            string difficulty = ddlDifficulty.SelectedValue;

            if (!ValidationHelper.IsRequired(title) || !ValidationHelper.IsRequired(desc) || !ValidationHelper.IsRequired(flag))
            {
                Fail("Please fill in the title, description and flag.");
                return;
            }

            int categoryId;
            if (!int.TryParse(ddlCategory.SelectedValue, out categoryId) || !_categories.Exists(categoryId))
            {
                Fail("Pick a valid category.");
                return;
            }
            if (!ScoringHelper.IsValidDifficulty(difficulty))
            {
                Fail("Pick a valid difficulty.");
                return;
            }

            string relPath, uploadError;
            if (!TrySaveAttachment(out relPath, out uploadError))
            {
                Fail(uploadError);
                return;
            }

            string hash, salt;
            AuthHelper.CreateFlagHash(flag, out hash, out salt);

            var c = new Challenge
            {
                Title = title,
                Description = desc,
                CategoryId = categoryId,
                Difficulty = difficulty,
                BasePoints = ScoringHelper.BasePointsFor(difficulty),
                FlagHash = hash,
                FlagSalt = salt,
                FilePath = relPath,
                CreatorUserId = AuthHelper.CurrentUserId
            };

            try
            {
                _challenges.Insert(c);
            }
            catch
            {
                DeleteUpload(relPath);
                throw;
            }
            Response.Redirect("~/Challenges/MyChallenges.aspx?submitted=1");
        }

        // Validates then stores an optional attachment. Returns false with a message
        // when the file is rejected; returns true (relPath may be null) otherwise.
        private bool TrySaveAttachment(out string relPath, out string error)
        {
            relPath = null;
            error = null;

            if (!fileUpload.HasFile) return true; // attachment is optional

            string ext = (Path.GetExtension(fileUpload.FileName) ?? "").ToLowerInvariant();
            if (Array.IndexOf(AllowedExtensions, ext) < 0)
            {
                error = "That file type is not allowed. Accepted types: "
                        + string.Join(", ", AllowedExtensions) + ".";
                return false;
            }
            if (fileUpload.PostedFile.ContentLength > MaxUploadBytes)
            {
                error = "That file is too large. The maximum size is 4 MB.";
                return false;
            }

            // Store under /Uploads with a unique, safe name. Keep the (validated) extension.
            string safeName = Guid.NewGuid().ToString("N") + ext;
            string folder = Server.MapPath("~/Uploads");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            fileUpload.SaveAs(Path.Combine(folder, safeName));
            relPath = "Uploads/" + safeName; // relative path stored in DB
            return true;
        }

        private void DeleteUpload(string relPath)
        {
            if (string.IsNullOrEmpty(relPath)) return;
            try
            {
                string full = Server.MapPath("~/" + relPath.TrimStart('~', '/'));
                if (File.Exists(full)) File.Delete(full);
            }
            catch { /* best effort cleanup */ }
        }

        private void Fail(string msg)
        {
            lblMessage.Visible = true;
            lblMessage.CssClass = "notice notice-error";
            lblMessage.Text = Server.HtmlEncode(msg);
        }
    }
}
