using System;
using System.Web.UI.WebControls;
using FlagForge.DAL;
using FlagForge.Helpers;
using FlagForge.Models;

namespace FlagForge.Challenges
{
    public partial class Create : BasePage
    {
        private readonly ChallengeRepository _challenges = new ChallengeRepository();
        private readonly CategoryRepository _categories = new CategoryRepository();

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
            if (!UploadHelper.TrySave(fileUpload, out relPath, out uploadError))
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
                UploadHelper.Delete(relPath);
                throw;
            }
            Response.Redirect("~/Challenges/MyChallenges.aspx?submitted=1");
        }

        private void Fail(string msg)
        {
            lblMessage.Visible = true;
            lblMessage.CssClass = "notice notice-error";
            lblMessage.Text = Server.HtmlEncode(msg);
        }
    }
}
