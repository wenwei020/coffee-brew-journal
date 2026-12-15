using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace CoffeeBrewDesk
{
    internal static class DatabaseBootstrapV2
    {
        private static readonly HashSet<string> StarterRecordIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "04df5c9e-b52b-4974-b195-4152c94a1435",
            "2f9a0b22-2220-4527-be98-9e14953d0ab3",
            "6675eb6d-4e02-45d0-94c6-9f2199df1548",
            "7e80c240-8dc7-403a-b943-5d7826758246",
            "9488d097-64b6-4530-a742-675b2f52c88c",
            "e0ecf29b-1d0f-43aa-b3ac-96b6e12cb44e"
        };

        public static void EnsureLocalizedDatabase(string folder)
        {
            string lang = Localization.LanguageCode;
            if (string.IsNullOrWhiteSpace(folder) || string.IsNullOrWhiteSpace(lang))
            {
                return;
            }

            string seedPath = ResolveSeedDatabasePath(folder, lang);
            if (string.IsNullOrEmpty(seedPath) || !File.Exists(seedPath))
            {
                return;
            }

            Directory.CreateDirectory(folder);
            string targetPath = Path.Combine(folder, "coffee-brew.db");
            if (string.Equals(Path.GetFullPath(seedPath), Path.GetFullPath(targetPath), StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (File.Exists(targetPath))
            {
                string currentLocale;
                bool hasCustomRecords;
                InspectDatabase(targetPath, out currentLocale, out hasCustomRecords);

                if (string.Equals(lang, "zh", StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrEmpty(currentLocale) || string.Equals(currentLocale, "zh", StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }
                }
                else if (string.Equals(currentLocale, lang, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                // Never overwrite a database where the user has created custom brew records.
                if (hasCustomRecords)
                {
                    return;
                }

                try
                {
                    string backupDir = Path.Combine(folder, "Backups");
                    Directory.CreateDirectory(backupDir);
                    string backupPath = Path.Combine(backupDir, "coffee-brew-before-" + lang + ".db");
                    if (!File.Exists(backupPath))
                    {
                        File.Copy(targetPath, backupPath, false);
                    }
                }
                catch
                {
                }
            }

            SQLiteConnection.ClearAllPools();
            File.Copy(seedPath, targetPath, true);
        }

        private static string ResolveSeedDatabasePath(string folder, string lang)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates;
            if (string.Equals(lang, "zh", StringComparison.OrdinalIgnoreCase))
            {
                candidates = new[]
                {
                    Path.Combine(baseDir, "Db", "coffee-brew-zh.db"),
                    Path.Combine(folder, "Db", "coffee-brew-zh.db"),
                    Path.Combine(baseDir, "coffee-brew.db")
                };
            }
            else if (string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase))
            {
                candidates = new[]
                {
                    Path.Combine(baseDir, "coffee-brew-en.db"),
                    Path.Combine(folder, "coffee-brew-en.db")
                };
            }
            else
            {
                string rel = Path.Combine("Db", "coffee-brew-" + lang + ".db");
                candidates = new[]
                {
                    Path.Combine(baseDir, rel),
                    Path.Combine(folder, rel),
                    Path.Combine(baseDir, "coffee-brew-en.db"),
                    Path.Combine(folder, "coffee-brew-en.db")
                };
            }

            foreach (string path in candidates)
            {
                if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                {
                    return path;
                }
            }
            return null;
        }

        private static void InspectDatabase(string dbPath, out string locale, out bool hasCustomRecords)
        {
            locale = "";
            hasCustomRecords = false;
            try
            {
                using (var con = new SQLiteConnection("Data Source=" + dbPath + ";Read Only=True;Pooling=False;"))
                {
                    con.Open();
                    using (var cmd = new SQLiteCommand("SELECT Value FROM Settings WHERE Key='Locale' LIMIT 1;", con))
                    {
                        object val = cmd.ExecuteScalar();
                        if (val != null && val != DBNull.Value)
                        {
                            locale = Convert.ToString(val) ?? "";
                        }
                    }

                    using (var cmd = new SQLiteCommand("SELECT Id FROM BrewRecords;", con))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string id = Convert.ToString(reader[0]) ?? "";
                            if (!StarterRecordIds.Contains(id))
                            {
                                hasCustomRecords = true;
                                break;
                            }
                        }
                    }
                }
            }
            catch
            {
                // If schema cannot be read safely (e.g. corrupt or unexpected user DB), avoid overwriting it.
                hasCustomRecords = true;
            }
        }
    }
}
