using System.Web;

namespace FlagForge.Helpers
{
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
                return "light";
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

        // Maps a theme name to its stylesheet path used in Site.Master.
        public static string GetThemeCss()
        {
            return "~/Content/theme-" + CurrentTheme + ".css";
        }

        private static string Normalize(string t)
        {
            switch ((t ?? "").ToLowerInvariant())
            {
                case "dark": return "dark";
                case "terminal": return "terminal";
                default: return "light";
            }
        }
    }
}
