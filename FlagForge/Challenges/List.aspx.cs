using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using FlagForge.DAL;
using FlagForge.Helpers;

namespace FlagForge.Challenges
{
    public partial class List : BasePage
    {
        private readonly ChallengeRepository _challenges = new ChallengeRepository();
        private readonly CategoryRepository _categories = new CategoryRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
                Bind();
            }
        }

        private void LoadCategories()
        {
            ddlCategory.Items.Clear();
            ddlCategory.Items.Add(new ListItem("All", "0"));
            foreach (var cat in _categories.GetAll())
                ddlCategory.Items.Add(new ListItem(cat.Name, cat.CategoryId.ToString()));
        }

        private void Bind()
        {
            int uid = AuthHelper.CurrentUserId; // 0 for guests, which is fine
            int catId = int.Parse(ddlCategory.SelectedValue);

            var list = _challenges.GetApproved(
                txtSearch.Text,
                catId,
                ddlDifficulty.SelectedValue,
                txtCreator.Text,
                ddlSort.SelectedValue,
                uid);

            litCount.Text = list.Count == 0
                ? ""
                : (list.Count == 1 ? "1 challenge" : list.Count + " challenges");

            if (list.Count == 0)
            {
                pnlEmpty.Visible = true;
                rptChallenges.DataSource = null;
                rptChallenges.DataBind();
            }
            else
            {
                pnlEmpty.Visible = false;
                rptChallenges.DataSource = list;
                rptChallenges.DataBind();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e) { Bind(); }
        protected void ddlSort_Changed(object sender, EventArgs e) { Bind(); }

        protected void lnkClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            txtCreator.Text = "";
            ddlCategory.SelectedValue = "0";
            ddlDifficulty.SelectedValue = "All";
            ddlSort.SelectedValue = "newest";
            Bind();
        }
    }
}
