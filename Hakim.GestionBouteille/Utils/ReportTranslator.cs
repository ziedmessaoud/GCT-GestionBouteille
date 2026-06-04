using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using CrystalDecisions.CrystalReports.Engine;

namespace Hakim.GestionBouteille.Utils
{
    /// <summary>
    /// Safe Crystal Reports translation helper.
    ///
    /// Why not modify TextObjects on new Reports.Foo() directly?
    /// The strongly-typed ReportClass loads the embedded .rpt into a SHARED in-memory template.
    /// All instances of the same class share that template; modifying a TextObject on one
    /// corrupts the layout for every subsequent open (rotation, stacking, stretching).
    ///
    /// The safe path: extract the embedded .rpt to a temp file, load it with
    /// ReportDocument.Load() — this creates a fully INDEPENDENT in-memory document.
    /// TranslateTextObjects() then mutates that isolated copy safely.
    /// </summary>
    internal static class ReportTranslator
    {
        /// <summary>
        /// Legacy no-op — kept so existing call-sites compile without changes.
        /// </summary>
        public static void Translate(ReportDocument report) { }

        /// <summary>
        /// Extracts the named embedded .rpt resource to a temp file, loads it with
        /// ReportDocument.Load() and returns the independent document.
        /// The temp file is deleted immediately after loading.
        /// Each call produces a completely fresh document — safe for TextObject mutation.
        /// </summary>
        /// <summary>
        /// Extracts the named embedded .rpt resource to a temp file, loads it with
        /// ReportDocument.Load() and returns the independent document.
        ///
        /// IMPORTANT: the temp file is NOT deleted here because Crystal Reports keeps
        /// a reference to the file path and re-reads it during viewer rendering.
        /// The caller must delete it after report.Dispose():
        ///   string tmp = report.FileName;
        ///   report.Close(); report.Dispose();
        ///   try { File.Delete(tmp); } catch { }
        /// </summary>
        public static ReportDocument LoadFresh(Assembly assembly, string resourceName)
        {
            string tmp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".rpt");
            using (var src = assembly.GetManifestResourceStream(resourceName))
            using (var dst = File.Create(tmp))
                src.CopyTo(dst);

            var doc = new ReportDocument();
            doc.Load(tmp);
            // Do NOT delete tmp — Crystal Reports needs it during rendering.
            return doc;
        }

        /// <summary>
        /// Sets the report's SummaryInfo title (shown in the viewer title bar).
        /// Call in addition to TranslateTextObjects for full coverage.
        /// </summary>
        public static void SetTitle(ReportDocument report, string title)
        {
            report.SummaryInfo.ReportTitle = title;
        }

        /// <summary>
        /// Forcefully replaces the first non-empty TextObject found in the Report Header
        /// section (Section[0]) with <paramref name="title"/>, regardless of its current text.
        /// Use this when the title is stored with unexpected content (formula result, RTF, etc.)
        /// that prevents exact-match translation.
        /// </summary>
        public static void ForceHeaderTitle(ReportDocument report, string title)
        {
            if (report.ReportDefinition.Sections.Count == 0) return;
            foreach (ReportObject obj in report.ReportDefinition.Sections[0].ReportObjects)
            {
                if (obj is TextObject txt && txt.Text.Trim().Length > 0)
                {
                    txt.Text = title;
                    return;
                }
            }
        }

        /// <summary>
        /// Replaces the Text of every TextObject in all sections of the report
        /// whose trimmed text matches a key in <paramref name="translations"/>.
        /// Applies a modern colour palette to all sections and objects of the report.
        /// Call after LoadFresh() — section backgrounds, text colours, and field colours
        /// are set programmatically so the 2008-era .rpt template renders with a contemporary look.
        /// All mutations are wrapped in try-catch so a single unsupported property never aborts the whole pass.
        /// </summary>
        public static void ApplyModernStyle(ReportDocument report)
        {
            // ── Palette ───────────────────────────────────────────────────────
            var navyBg    = Color.FromArgb(30,  42,  58);   // report header
            var blueBg    = Color.FromArgb(30, 136, 229);   // page header (column labels)
            var lightBg   = Color.FromArgb(228, 234, 242);  // group headers / footers
            var whiteBg   = Color.White;                     // detail rows
            var veryLight = Color.FromArgb(245, 247, 250);  // page / report footers
            var darkText  = Color.FromArgb(30,  42,  58);
            var whiteText = Color.White;
            var grayText  = Color.FromArgb(100, 110, 120);

            try
            {
                foreach (Section section in report.ReportDefinition.Sections)
                {
                    Color bg, fg;
                    switch (section.Kind)
                    {
                        case AreaSectionKind.ReportHeader:
                            bg = navyBg;    fg = whiteText; break;
                        case AreaSectionKind.PageHeader:
                            bg = blueBg;    fg = whiteText; break;
                        case AreaSectionKind.GroupHeader:
                            bg = lightBg;   fg = darkText;  break;
                        case AreaSectionKind.Detail:
                            bg = whiteBg;   fg = darkText;  break;
                        case AreaSectionKind.GroupFooter:
                            bg = lightBg;   fg = darkText;  break;
                        case AreaSectionKind.ReportFooter:
                        case AreaSectionKind.PageFooter:
                            bg = veryLight; fg = grayText;  break;
                        default:
                            continue;
                    }

                    try { section.SectionFormat.BackColor = bg; } catch { }

                    foreach (ReportObject obj in section.ReportObjects)
                    {
                        try
                        {
                            if (obj is TextObject txt)
                            {
                                txt.Color             = fg;
                                txt.Border.BackColor  = bg;
                            }
                            else if (obj is FieldObject fld)
                            {
                                fld.Color             = fg;
                                fld.Border.BackColor  = bg;
                            }
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }

        /// Must be called on a document returned by LoadFresh(), not on a shared ReportClass instance.
        /// </summary>
        public static void TranslateTextObjects(ReportDocument report, Dictionary<string, string> translations)
        {
            // Build a case-insensitive lookup so the match works regardless of how the
            // title was typed in Crystal Reports Designer (e.g. "Bottles by type and site"
            // vs "bottles by type and site").
            var map = new Dictionary<string, string>(translations, StringComparer.OrdinalIgnoreCase);
            foreach (Section section in report.ReportDefinition.Sections)
            {
                foreach (ReportObject obj in section.ReportObjects)
                {
                    if (obj is TextObject txt)
                    {
                        string trimmed = txt.Text.Trim();
                        if (map.TryGetValue(trimmed, out string translated))
                            txt.Text = translated;
                    }
                }
            }
        }
    }
}
