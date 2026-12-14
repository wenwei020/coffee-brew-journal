using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace CoffeeBrewDesk
{
    internal static class LocalizationV2
    {
        private static readonly HashSet<string> Supported = new HashSet<string>(StringComparer.Ordinal)
        {
            "zh", "en", "ru", "de", "fr", "pt", "es", "ja",
            "ko", "el", "hi", "vi", "th", "ar", "tr", "nl"
        };

        public static void Init(out string languageCode, out bool isEnglish, out bool isRtl, Dictionary<string, string> map)
        {
            languageCode = DetectLanguageCode();
            isRtl = string.Equals(languageCode, "ar", StringComparison.Ordinal);
            isEnglish = !string.Equals(languageCode, "zh", StringComparison.Ordinal);
            if (isEnglish && map != null)
            {
                LoadMap(languageCode, map);
            }
        }

        public static string DetectLanguageCode()
        {
            string env = Environment.GetEnvironmentVariable("COFFEE_LANG");
            if (!string.IsNullOrWhiteSpace(env))
            {
                return Normalize(env);
            }

            CultureInfo ui = CultureInfo.CurrentUICulture;
            if (ui != null)
            {
                return Normalize(ui.Name);
            }
            return "en";
        }

        public static string ResolveHelpFolder(string languageCode)
        {
            if (string.Equals(languageCode, "zh", StringComparison.Ordinal)) return "Help";
            if (string.Equals(languageCode, "en", StringComparison.Ordinal)) return "Help-EN";
            string rel = Path.Combine("Help-I18N", languageCode ?? "en");
            string full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rel);
            return Directory.Exists(full) ? rel : "Help-EN";
        }

        private static string Normalize(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "en";
            string s = raw.Trim().Replace('_', '-').ToLowerInvariant();
            if (s.StartsWith("zh")) return "zh";
            int dash = s.IndexOf('-');
            string two = dash > 0 ? s.Substring(0, dash) : s;
            if (two == "iw") return "en"; // unsupported Hebrew falls back to English
            return Supported.Contains(two) ? two : "en";
        }

        private static void LoadMap(string languageCode, Dictionary<string, string> map)
        {
            string langDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Lang");
            LoadFile(Path.Combine(langDir, "en.tsv"), map);
            if (!string.Equals(languageCode, "en", StringComparison.Ordinal))
            {
                LoadFile(Path.Combine(langDir, languageCode + ".tsv"), map);
            }
        }

        private static void LoadFile(string path, Dictionary<string, string> map)
        {
            if (!File.Exists(path)) return;
            try
            {
                foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
                {
                    if (string.IsNullOrEmpty(line)) continue;
                    int tab = line.IndexOf('\t');
                    if (tab <= 0) continue;
                    string key = Unescape(line.Substring(0, tab));
                    string val = Unescape(line.Substring(tab + 1));
                    if (!string.IsNullOrEmpty(val))
                    {
                        map[key] = val;
                    }
                }
            }
            catch
            {
            }
        }

        private static string Unescape(string s)
        {
            if (string.IsNullOrEmpty(s) || s.IndexOf('\\') < 0) return s;
            var sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '\\' && i + 1 < s.Length)
                {
                    char c = s[++i];
                    if (c == 'n') sb.Append('\n');
                    else if (c == 'r') sb.Append('\r');
                    else if (c == 't') sb.Append('\t');
                    else if (c == '\\') sb.Append('\\');
                    else { sb.Append('\\'); sb.Append(c); }
                }
                else
                {
                    sb.Append(s[i]);
                }
            }
            return sb.ToString();
        }
    }
}
