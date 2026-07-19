using System;
using System.Web.UI;
using FlagForge.Helpers;

namespace FlagForge.Account
{
    public partial class Logout : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.SignOut();
            Response.Redirect("~/Default.aspx");
        }
    }
}
