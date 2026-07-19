using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using FlagForge.DAL;
using FlagForge.Helpers;
using FlagForge.Models;

namespace FlagForge.Challenges
{
    public partial class Edit : BasePage
    {
        private readonly ChallengeRepository _challenges = new ChallengeRepository();
        private readonly CategoryRepository _categories = new CategoryRepository();

        private int ChallengeId
        {
            get { int id; return int.TryParse(Request.QueryString["id"], out id) ? id : 0; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin();
            Form.Enctype = "multipart/form-data"; // needed for the attachment upload
            if (!IsPostBack)
            {
                LoadCategories();
                LoadForEdit();
            }
        }

        private void LoadCategories()
        {
            ddlCategory.Items.Clear();
            foreach (var cat in _categories.GetAll())
                ddlCategory.Items.Add(new ListItem(cat.Name, cat.CategoryId.ToString()));
        }

        private void LoadForEdit()
        {
            var c = _challenges.GetById(ChallengeId, AuthHelper.CurrentUserId);

            // Only the owner, and only while pending.
            if (c == null || c.CreatorUserId != AuthHelper.CurrentUserId || c.Status != "Pending")
            {
                pnlForm.Visible = false;
                pnlBlocked.Visible = true;
                return;
            }

            txtTitle.Text = c.Title;
            txtDescription.Text = c.Description;
            ddlCategory.SelectedValue = c.CategoryId.ToString();
            ddlDifficulty.SelectedValue = c.Difficulty;

            ShowCurrentFile(c.FilePath);
        }

        private void ShowCurrentFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return;
            pnlCurrentFile.Visible = true;
            lnkCurrentFile.HRef = ResolveUrl("~/" + filePath.TrimStart('~', '/'));
            lnkCurrentFile.InnerText = System.IO.Path.GetFileName(filePath);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            AuthHelper.RequireLogin();

            // Re-check ownership + pending state on the server before writing.
            var existing = _challenges.GetById(ChallengeId, AuthHelper.CurrentUserId);
            if (existing == null || existing.CreatorUserId != AuthHelper.CurrentUserId || existing.Status != "Pending")
            {
                pnlForm.Visible = false;
                pnlBlocked.Visible = true;
                return;
            }

            // Keep the current-file panel visible if we re-render after a validation error.
            ShowCurrentFile(existing.FilePath);

            string difficulty = ddlDifficulty.SelectedValue;
            string newFlag = (txtFlag.Text ?? "").Trim();
            bool changeFlag = newFlag.Length > 0;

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

            // Attachment: a new upload replaces the old one; otherwise honour "remove".
            string newFilePath = existing.FilePath;
            string savedNew = null;
            if (fileUpload.HasFile)
            {
                string uploadError;
                if (!UploadHelper.TrySave(fileUpload, out savedNew, out uploadError))
                {
                    Fail(uploadError);
                    return;
                }
                newFilePath = savedNew;
            }
            else if (chkRemoveFile.Checked)
            {
                newFilePath = null;
            }

            var c = new Challenge
            {
                ChallengeId = ChallengeId,
                Title = ValidationHelper.SafeTrim(txtTitle.Text, 120),
                Description = (txtDescription.Text ?? "").Trim(),
                CategoryId = categoryId,
                Difficulty = difficulty,
                BasePoints = ScoringHelper.BasePointsFor(difficulty),
                FilePath = newFilePath,
                CreatorUserId = AuthHelper.CurrentUserId
            };

            if (changeFlag)
            {
                string hash, salt;
                AuthHelper.CreateFlagHash(newFlag, out hash, out salt);
                c.FlagHash = hash;
                c.FlagSalt = salt;
            }

            int affected;
            try
            {
                affected = _challenges.Update(c, changeFlag);
            }
            catch
            {
                UploadHelper.Delete(savedNew);
                throw;
            }

            // 0 rows means it stopped being editable (e.g. approved) since we loaded it.
            if (affected == 0)
            {
                UploadHelper.Delete(savedNew);
                pnlForm.Visible = false;
                pnlBlocked.Visible = true;
                return;
            }

            // Drop the old file only once the row is safely updated to point elsewhere.
            if (!string.IsNullOrEmpty(existing.FilePath) && existing.FilePath != newFilePath)
                UploadHelper.Delete(existing.FilePath);

            Response.Redirect("~/Challenges/MyChallenges.aspx");
        }

        private void Fail(string msg)
        {
            lblMessage.Visible = true;
            lblMessage.CssClass = "notice notice-error";
            lblMessage.Text = Server.HtmlEncode(msg);
        }
    }
}
