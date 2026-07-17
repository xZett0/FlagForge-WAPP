using System;
using System.Web.UI;
using FlagForge.Helpers;

namespace FlagForge
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string set = Request.QueryString["settheme"];
            if (!string.IsNullOrEmpty(set))
            {
                ThemeHelper.SetTheme(set);
                Response.Redirect(Request.Path);
            }
        }
    }
}
