using System.Web;

namespace FlagForge.Helpers
{
    // Resolves which theme CSS file to load. Preference order:
    // logged-in user's saved Theme (session) -> cookie -> default "light".
    // Site.Master reads GetThemeCss() to build the <link href>.
    public static class ThemeHelper
    {
        public const string CookieName = "ff_theme";

        public static string CurrentTheme
        {
            get
            {
                var ctx = HttpContext.Current;
                // 1) session (set at login from Users.Theme)
                var s = ctx.Session != null ? ctx.Session["Theme"] as string : null;
                if (!string.IsNullOrEmpty(s)) return Normalize(s);
                // 2) cookie (guest choice)
                var c = ctx.Request.Cookies[CookieName];
                if (c != null && !string.IsNullOrEmpty(c.Value)) return Normalize(c.Value);
                // 3) default
                return "dark";
            }
        }

        public static void SetTheme(string theme)
        {
            theme = Normalize(theme);
            var ctx = HttpContext.Current;
            if (ctx.Session != null) ctx.Session["Theme"] = theme;
            var cookie = new HttpCookie(CookieName, theme)
            {
                Expires = System.DateTime.Now.AddYears(1),
                HttpOnly = true
            };
            ctx.Response.Cookies.Add(cookie);
        }

        private static string Normalize(string t)
        {
            switch ((t ?? "").ToLowerInvariant())
            {
                case "light": return "light";
                case "terminal": return "terminal";
                default: return "dark";
            }
        }
    }
}
