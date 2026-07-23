using System;
using System.Text.RegularExpressions;

namespace FlagForge.Helpers
{
    // Write-ups may link an optional video. We never drop a user-supplied URL into
    // an <iframe src> (that would let anyone embed arbitrary content). Instead we
    // accept ONLY a YouTube link, verify the host, pull out the 11-char video id,
    // and build the embed URL ourselves. Anything else is rejected.
    public static class VideoHelper
    {
        // YouTube ids are exactly 11 chars of [A-Za-z0-9_-].
        private static readonly Regex IdRx = new Regex(@"^[A-Za-z0-9_-]{11}$", RegexOptions.Compiled);

        // Parses a YouTube watch/short/embed/youtu.be URL and returns the video id.
        public static bool TryGetVideoId(string url, out string videoId)
        {
            videoId = null;
            if (string.IsNullOrWhiteSpace(url)) return false;

            Uri uri;
            if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out uri)) return false;
            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) return false;

            string host = uri.Host.ToLowerInvariant();
            if (host.StartsWith("www.")) host = host.Substring(4);
            string path = uri.AbsolutePath.Trim('/');

            string candidate = null;
            if (host == "youtu.be")
            {
                // https://youtu.be/<id>
                candidate = path;
            }
            else if (host == "youtube.com" || host == "m.youtube.com")
            {
                if (path == "watch")
                {
                    // https://www.youtube.com/watch?v=<id>
                    var q = HttpUtilityParseV(uri.Query);
                    candidate = q;
                }
                else if (path.StartsWith("embed/") || path.StartsWith("shorts/") || path.StartsWith("v/"))
                {
                    // https://www.youtube.com/embed/<id> | /shorts/<id> | /v/<id>
                    candidate = path.Substring(path.IndexOf('/') + 1);
                }
            }

            if (candidate != null)
            {
                // Trim any trailing path/segment just in case.
                int slash = candidate.IndexOf('/');
                if (slash >= 0) candidate = candidate.Substring(0, slash);
            }

            if (candidate != null && IdRx.IsMatch(candidate))
            {
                videoId = candidate;
                return true;
            }
            return false;
        }

        // Canonical watch URL we store once the link is validated.
        public static string CanonicalWatchUrl(string videoId)
        {
            return "https://www.youtube.com/watch?v=" + videoId;
        }

        // Embed URL the Detail page puts in the iframe (built by us, never user text).
        public static string EmbedUrl(string videoId)
        {
            return "https://www.youtube.com/embed/" + videoId;
        }

        // Pull the "v" parameter out of a query string without taking a dependency
        // on System.Web here (keeps this helper unit-testable and tiny).
        private static string HttpUtilityParseV(string query)
        {
            if (string.IsNullOrEmpty(query)) return null;
            query = query.TrimStart('?');
            foreach (var pair in query.Split('&'))
            {
                var kv = pair.Split(new[] { '=' }, 2);
                if (kv.Length == 2 && kv[0] == "v")
                    return Uri.UnescapeDataString(kv[1]);
            }
            return null;
        }
    }
}
