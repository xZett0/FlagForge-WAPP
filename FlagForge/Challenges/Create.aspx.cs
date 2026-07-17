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

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin();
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

            string relPath = SaveAttachmentIfAny();

            string hash, salt;
            AuthHelper.CreateFlagHash(flag, out hash, out salt);

            var c = new Challenge
            {
                Title = title,
                Description = desc,
                CategoryId = int.Parse(ddlCategory.SelectedValue),
                Difficulty = difficulty,
                BasePoints = ScoringHelper.BasePointsFor(difficulty),
                FlagHash = hash,
                FlagSalt = salt,
                FilePath = relPath,
                CreatorUserId = AuthHelper.CurrentUserId
            };

            _challenges.Insert(c);
            Response.Redirect("~/Challenges/MyChallenges.aspx?submitted=1");
        }

        private string SaveAttachmentIfAny()
        {
            if (!fileUpload.HasFile) return null;

            // Store under /Uploads with a unique, safe name. Keep the original extension.
            string ext = Path.GetExtension(fileUpload.FileName);
            string safeName = Guid.NewGuid().ToString("N") + ext;
            string folder = Server.MapPath("~/Uploads");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            fileUpload.SaveAs(Path.Combine(folder, safeName));
            return "Uploads/" + safeName; // relative path stored in DB
        }

        private void Fail(string msg)
        {
            lblMessage.Visible = true;
            lblMessage.CssClass = "notice notice-error";
            lblMessage.Text = Server.HtmlEncode(msg);
        }
    }
}
