using System;
using System.Web;
using System.Web.UI;

namespace FlagForge.Helpers
{
    // Binds each page's ViewState to a per-browser anti-CSRF token so a postback
    // captured from one user can't be replayed against another. The token lives in
    // an HttpOnly cookie issued on first request, so (unlike Session.SessionID) it
    // is stable across the GET->POST cycle even for anonymous users. Pages in this
    // project inherit from BasePage instead of Page to get this for free.
    public class BasePage : Page
    {
        private const string AntiXsrfTokenKey = "__AntiXsrfToken";

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            var requestCookie = Request.Cookies[AntiXsrfTokenKey];
            Guid parsed;
            if (requestCookie != null && Guid.TryParse(requestCookie.Value, out parsed))
            {
                // Reuse the token the browser already holds.
                ViewStateUserKey = requestCookie.Value;
            }
            else
            {
                // First visit: mint a token, bind ViewState to it, and hand it to the browser.
                string token = Guid.NewGuid().ToString("N");
                ViewStateUserKey = token;
                Response.Cookies.Set(new HttpCookie(AntiXsrfTokenKey, token)
                {
                    HttpOnly = true,
                    Secure = Request.IsSecureConnection
                });
            }
        }
    }
}
