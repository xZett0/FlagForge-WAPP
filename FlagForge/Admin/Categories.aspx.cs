using System;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using FlagForge.DAL;
using FlagForge.Helpers;
using FlagForge.Models;

namespace FlagForge.Admin
{
    // Admin-only category CRUD. One form does both add and edit (hfEditId = 0 for new).
    public partial class Categories : BasePage
    {
        private readonly CategoryRepository _categories = new CategoryRepository();
        private static readonly Regex SlugRx = new Regex(@"^[a-z0-9-]+$", RegexOptions.Compiled);

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireAdmin();
            if (!IsPostBack) Bind();
        }

        private void Bind()
        {
            rptCategories.DataSource = _categories.GetAll();
            rptCategories.DataBind();
        }

        protected void rptCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            var cat = (Category)e.Item.DataItem;
            var lit = e.Item.FindControl("litCount") as Literal;
            if (lit != null)
            {
                int n = _categories.CountChallenges(cat.CategoryId);
                lit.Text = n + (n == 1 ? " challenge" : " challenges");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string name = ValidationHelper.SafeTrim(txtName.Text, 60);
            string slug = (txtSlug.Text ?? "").Trim().ToLowerInvariant();

            if (!ValidationHelper.IsRequired(name) || !ValidationHelper.IsRequired(slug))
            {
                ShowResult(false, "Enter both a name and a slug.");
                return;
            }
            if (!SlugRx.IsMatch(slug))
            {
                ShowResult(false, "Slug can only contain lowercase letters, numbers and hyphens.");
                return;
            }

            int editId;
            int.TryParse(hfEditId.Value, out editId);

            if (_categories.NameOrSlugExists(name, slug, editId))
            {
                ShowResult(false, "Another category already uses that name or slug.");
                return;
            }

            if (editId > 0)
            {
                _categories.Update(new Category { CategoryId = editId, Name = name, Slug = slug });
                ShowResult(true, "Category updated.");
            }
            else
            {
                _categories.Insert(new Category { Name = name, Slug = slug });
                ShowResult(true, "Category added.");
            }

            ResetForm();
            Bind();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        protected void rptCategories_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            AuthHelper.RequireAdmin();

            int categoryId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out categoryId))
                return;

            if (e.CommandName == "EditCat")
            {
                var cat = _categories.GetById(categoryId);
                if (cat == null) { ShowResult(false, "That category no longer exists."); Bind(); return; }

                hfEditId.Value = cat.CategoryId.ToString();
                txtName.Text = cat.Name;
                txtSlug.Text = cat.Slug;
                litFormTitle.Text = "Edit category";
                btnSave.Text = "Save changes";
                btnCancel.Visible = true;
            }
            else if (e.CommandName == "DeleteCat")
            {
                var cat = _categories.GetById(categoryId);
                if (cat == null) { ShowResult(false, "That category no longer exists."); Bind(); return; }

                if (_categories.CountChallenges(categoryId) > 0)
                {
                    ShowResult(false, "Can't delete " + Server.HtmlEncode(cat.Name)
                        + " - challenges still use it. Move or remove those first.");
                    return;
                }
                _categories.Delete(categoryId);
                ShowResult(true, "Category deleted.");
                if (hfEditId.Value == categoryId.ToString()) ResetForm();
            }

            Bind();
        }

        private void ResetForm()
        {
            hfEditId.Value = "0";
            txtName.Text = "";
            txtSlug.Text = "";
            litFormTitle.Text = "New category";
            btnSave.Text = "Add category";
            btnCancel.Visible = false;
        }

        private void ShowResult(bool ok, string messageHtmlSafe)
        {
            lblResult.Visible = true;
            lblResult.CssClass = ok ? "notice notice-ok" : "notice notice-error";
            lblResult.Text = messageHtmlSafe; // any user text is HtmlEncoded by callers
        }
    }
}
