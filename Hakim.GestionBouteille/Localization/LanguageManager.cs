using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace Hakim.GestionBouteille.Localization
{
    /// <summary>
    /// Manages the application language preference.
    /// Supported cultures: "en" (English), "fr" (French), "ar" (Arabic / RTL).
    /// </summary>
    public static class LanguageManager
    {
        private static readonly string LangFilePath =
            Path.Combine(Application.StartupPath, "lang.cfg");

        /// <summary>Current language code: "en", "fr", or "ar".</summary>
        public static string Current { get; private set; } = "en";

        /// <summary>True when Arabic is active (RTL layout required).</summary>
        public static bool IsRTL => Current == "ar";

        /// <summary>
        /// Reads the saved language from disk and applies it to the current thread.
        /// Call once at application startup, before any form is created.
        /// </summary>
        public static void LoadSaved()
        {
            try
            {
                if (File.Exists(LangFilePath))
                {
                    string saved = File.ReadAllText(LangFilePath).Trim().ToLower();
                    if (saved == "fr" || saved == "ar" || saved == "en")
                        Apply(saved);
                }
            }
            catch { /* non-critical — fall back to English */ }
        }

        /// <summary>
        /// Sets the active language, updates the thread culture, and saves the preference.
        /// </summary>
        public static void SetLanguage(string culture)
        {
            Apply(culture);
            try { File.WriteAllText(LangFilePath, culture); }
            catch { /* non-critical */ }
        }

        private static void Apply(string culture)
        {
            Current = culture;
            // Arabic → ar-SA so Arabic numerals / RTL text render correctly
            string tag = culture == "ar" ? "ar-SA" : culture;
            var ci = new CultureInfo(tag);
            Thread.CurrentThread.CurrentUICulture = ci;
            Thread.CurrentThread.CurrentCulture   = ci;
        }
    }
}
