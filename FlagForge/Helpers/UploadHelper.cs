using System;
using System.IO;
using System.Web;
using System.Web.UI.WebControls;

namespace FlagForge.Helpers
{
    // Upload rules for challenge attachments, shared by Create and Edit.
    // /Uploads is web-servable, so only known-safe types are allowed and the size is capped.
    public static class UploadHelper
    {
        public static readonly string[] AllowedExtensions =
            { ".zip", ".txt", ".pdf", ".png", ".jpg", ".jpeg", ".gif", ".pcap", ".bin" };

        public const int MaxBytes = 4 * 1024 * 1024; // 4 MB (matches ASP.NET's default request cap)

        // Stores an optional attachment. Returns false with a message when a supplied
        // file is rejected; returns true (relPath may be null when no file was posted).
        public static bool TrySave(FileUpload upload, out string relPath, out string error)
        {
            relPath = null;
            error = null;

            if (upload == null || !upload.HasFile) return true;

            string ext = (Path.GetExtension(upload.FileName) ?? "").ToLowerInvariant();
            if (Array.IndexOf(AllowedExtensions, ext) < 0)
            {
                error = "That file type is not allowed. Accepted types: "
                        + string.Join(", ", AllowedExtensions) + ".";
                return false;
            }
            if (upload.PostedFile.ContentLength > MaxBytes)
            {
                error = "That file is too large. The maximum size is 4 MB.";
                return false;
            }

            string safeName = Guid.NewGuid().ToString("N") + ext;
            string folder = HttpContext.Current.Server.MapPath("~/Uploads");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            upload.SaveAs(Path.Combine(folder, safeName));
            relPath = "Uploads/" + safeName;
            return true;
        }

        public static void Delete(string relPath)
        {
            if (string.IsNullOrEmpty(relPath)) return;
            try
            {
                string full = HttpContext.Current.Server.MapPath("~/" + relPath.TrimStart('~', '/'));
                if (File.Exists(full)) File.Delete(full);
            }
            catch { /* best effort */ }
        }
    }
}
