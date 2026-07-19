using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using FlagForge.DAL;
using FlagForge.Helpers;
using FlagForge.Models;

namespace FlagForge.Challenges
{
    public partial class Edit : Page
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

            var c = new Challenge
            {
                ChallengeId = ChallengeId,
                Title = ValidationHelper.SafeTrim(txtTitle.Text, 120),
                Description = (txtDescription.Text ?? "").Trim(),
                CategoryId = categoryId,
                Difficulty = difficulty,
                BasePoints = ScoringHelper.BasePointsFor(difficulty),
                FilePath = existing.FilePath,
                CreatorUserId = AuthHelper.CurrentUserId
            };

            if (changeFlag)
            {
                string hash, salt;
                AuthHelper.CreateFlagHash(newFlag, out hash, out salt);
                c.FlagHash = hash;
                c.FlagSalt = salt;
            }

            // 0 rows means it stopped being editable (e.g. approved) since we loaded it.
            if (_challenges.Update(c, changeFlag) == 0)
            {
                pnlForm.Visible = false;
                pnlBlocked.Visible = true;
                return;
            }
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
