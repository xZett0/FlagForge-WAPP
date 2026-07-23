using System;
using System.Web.UI.WebControls;
using FlagForge.DAL;
using FlagForge.Helpers;

namespace FlagForge.WriteUps
{
    // Public browse page: anyone (guest or member) can read write-ups.
    public partial class List : BasePage
    {
        private readonly WriteUpRepository _writeups = new WriteUpRepository();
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
            int catId = int.Parse(ddlCategory.SelectedValue);

            var list = _writeups.GetPublished(
                txtSearch.Text,
                catId,
                null,               // no single-challenge filter on the public list
                txtAuthor.Text);

            litCount.Text = list.Count == 0
                ? ""
                : (list.Count == 1 ? "1 write-up" : list.Count + " write-ups");

            if (list.Count == 0)
            {
                pnlEmpty.Visible = true;
                rptWriteUps.DataSource = null;
                rptWriteUps.DataBind();
            }
            else
            {
                pnlEmpty.Visible = false;
                rptWriteUps.DataSource = list;
                rptWriteUps.DataBind();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e) { Bind(); }

        protected void lnkClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            txtAuthor.Text = "";
            ddlCategory.SelectedValue = "0";
            Bind();
        }
    }
}
