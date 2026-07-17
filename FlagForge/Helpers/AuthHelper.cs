using System;
using System.Security.Cryptography;
using System.Web;

namespace FlagForge.Helpers
{
    // Password hashing + session/role guards.
    public static class AuthHelper
    {
        private const int SaltSize = 16;      // 128-bit salt
        private const int HashSize = 32;      // 256-bit hash
        private const int Iterations = 100000;

        // ---- Password hashing (PBKDF2 / SHA256) ----
        public static void CreatePasswordHash(string password, out string hashBase64, out string saltBase64)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);
                hashBase64 = Convert.ToBase64String(hash);
                saltBase64 = Convert.ToBase64String(salt);
            }
        }

        public static bool VerifyPassword(string password, string hashBase64, string saltBase64)
        {
            byte[] salt = Convert.FromBase64String(saltBase64);
            byte[] expected = Convert.FromBase64String(hashBase64);
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] actual = pbkdf2.GetBytes(HashSize);
                return FixedTimeEquals(actual, expected);
            }
        }

        // Same PBKDF2 scheme reused to hash challenge flags 
        public static void CreateFlagHash(string flag, out string hashBase64, out string saltBase64)
        {
            CreatePasswordHash(flag.Trim(), out hashBase64, out saltBase64);
        }

        public static bool VerifyFlag(string submittedFlag, string flagHash, string flagSalt)
        {
            return VerifyPassword(submittedFlag.Trim(), flagHash, flagSalt);
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        // ---- Session / role helpers ----
        // Call after a verified login. Pass the user's saved theme so Site.Master
        // can apply it immediately this session.
        public static void SignIn(int userId, string username, string role, string theme)
        {
            var session = HttpContext.Current.Session;
            session["UserId"] = userId;
            session["Username"] = username;
            session["Role"] = role;
            session["Theme"] = string.IsNullOrEmpty(theme) ? "light" : theme;
        }

        public static bool IsLoggedIn { get { return HttpContext.Current.Session["UserId"] != null; } }

        public static int CurrentUserId
        {
            get
            {
                var v = HttpContext.Current.Session["UserId"];
                return v == null ? 0 : Convert.ToInt32(v);
            }
        }

        public static string CurrentUsername
        {
            get { return HttpContext.Current.Session["Username"] as string; }
        }

        public static string CurrentRole
        {
            get { return HttpContext.Current.Session["Role"] as string ?? "Guest"; }
        }

        public static bool IsAdmin { get { return CurrentRole == "Admin"; } }

        public static void SignOut()
        {
            HttpContext.Current.Session.Clear();
            HttpContext.Current.Session.Abandon();
        }

        // Call at top of Page_Load on protected pages.
        public static void RequireLogin()
        {
            if (!IsLoggedIn)
                HttpContext.Current.Response.Redirect("~/Account/Login.aspx?returnUrl="
                    + HttpContext.Current.Server.UrlEncode(HttpContext.Current.Request.RawUrl));
        }

        public static void RequireAdmin()
        {
            RequireLogin();
            if (!IsAdmin)
                HttpContext.Current.Response.Redirect("~/Default.aspx");
        }
    }
}
