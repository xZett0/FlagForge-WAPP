using System;
using System.Web.UI;

namespace FlagForge.Helpers
{
    // Ties each page's ViewState to the current session so a postback captured from
    // one user can't be replayed against another (CSRF hardening). Pages in this
    // project inherit from BasePage instead of Page to get this for free.
    public class BasePage : Page
    {
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (Session != null && !string.IsNullOrEmpty(Session.SessionID))
                ViewStateUserKey = Session.SessionID;
        }
    }
}
