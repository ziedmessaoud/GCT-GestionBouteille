using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Hakim.GestionBouteille.Auth;
using Hakim.GestionBouteille.Data;

namespace Hakim.GestionBouteille.Forms
{
	/// <summary>
	/// Admin-only form that displays the full audit trail.
	/// Accessible only when SessionManager.IsAdmin == true.
	/// </summary>
	public partial class AuditLogsForm : XtraForm
	{
		// ── Fields ────────────────────────────────────────────────────────────

		private DataTable _data;

		// ── Constructor ───────────────────────────────────────────────────────

		public AuditLogsForm()
		{
			InitializeComponent();
			ApplyLanguage();
			LocalizeDatePicker(deFrom);
			LocalizeDatePicker(deTo);
		}

		/// <summary>
		/// Applies the current thread culture to a DateEdit:
		/// format string, first day of week, and RTL direction for Arabic.
		/// </summary>
		private static void LocalizeDatePicker(DateEdit de)
		{
			var dtf = CultureInfo.CurrentCulture.DateTimeFormat;
			string fmt = dtf.ShortDatePattern;

			de.Properties.DisplayFormat.FormatString = fmt;
			de.Properties.DisplayFormat.FormatType   = DevExpress.Utils.FormatType.DateTime;
			de.Properties.EditFormat.FormatString    = fmt;
			de.Properties.EditFormat.FormatType      = DevExpress.Utils.FormatType.DateTime;
			de.Properties.FirstDayOfWeek             = dtf.FirstDayOfWeek;

			// Arabic: right-to-left calendar layout
			if (CultureInfo.CurrentCulture.TextInfo.IsRightToLeft)
				de.RightToLeft = RightToLeft.Yes;
		}

		private void ApplyLanguage()
		{
			this.Text                             = Properties.Resources.Admin_AuditLogs;
			lblTitle.Text                         = Properties.Resources.Admin_AuditLogs;
			grpFilter.Text                        = Properties.Resources.Admin_Filter;
			lblUser.Text                          = Properties.Resources.Admin_Username;
			txtFilterUsername.Properties.NullText = Properties.Resources.Admin_AllUsers;
			lblFrom.Text                          = Properties.Resources.Admin_From;
			lblTo.Text                            = Properties.Resources.Admin_To;
			btnFilter.Text                        = Properties.Resources.Admin_Filter;
			btnClear.Text                         = Properties.Resources.Admin_Clear;
			btnRefresh.Text                       = Properties.Resources.Admin_Refresh;
			btnExportCsv.Text                     = Properties.Resources.Admin_ExportCsv;
			btnPrint.Text                         = Properties.Resources.Btn_Print;
		}

		// ── Form load ─────────────────────────────────────────────────────────

		private void AuditLogsForm_Load(object sender, EventArgs e)
		{
			AuditService.Log("VIEW", "AuditLogs", "Desc_Opened_AuditLogs");
			ConfigureGrid();
			LoadData();
		}

		// ── Grid ──────────────────────────────────────────────────────────────

		private void ConfigureGrid()
		{
			gridAudit.ReadOnly              = true;
			gridAudit.MultiSelect           = false;
			gridAudit.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
			gridAudit.AllowUserToAddRows    = false;
			gridAudit.AllowUserToDeleteRows = false;
			gridAudit.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
			gridAudit.RowHeadersVisible     = false;
		}

		private void LoadData()
		{
			_data = AuditLogs.LoadAll();
			BindGrid(_data.DefaultView);
		}

		private void BindGrid(DataView view)
		{
			gridAudit.DataSource = view;

			HideColumn("Id");
			HideColumn("UserId");
			HideColumn("EntityId");
			HideColumn("MachineName");
			HideColumn("IPAddress");

			SetCaption("Username",    Properties.Resources.Audit_ColUser);
			SetCaption("ActionType",  Properties.Resources.Audit_ColAction);
			SetCaption("Module",      Properties.Resources.Audit_ColModule);
			SetCaption("Description", Properties.Resources.Audit_ColDescription);
			SetCaption("CreatedAt",   Properties.Resources.Audit_ColDateTime);

			SetFillWeight("Username",    12);
			SetFillWeight("ActionType",   8);
			SetFillWeight("Module",      12);
			SetFillWeight("Description", 45);
			SetFillWeight("CreatedAt",   15);
		}

		private void HideColumn(string name)
		{
			if (gridAudit.Columns.Contains(name))
				gridAudit.Columns[name].Visible = false;
		}

		private void SetCaption(string name, string caption)
		{
			if (gridAudit.Columns.Contains(name))
				gridAudit.Columns[name].HeaderText = caption;
		}

		private void SetFillWeight(string name, int weight)
		{
			if (gridAudit.Columns.Contains(name))
				gridAudit.Columns[name].FillWeight = weight;
		}

		// ── Cell formatting — translate ActionType and Module ─────────────────

		private static readonly Dictionary<string, Func<string>> _actionMap =
			new Dictionary<string, Func<string>>
			{
				{ "VIEW",         () => Properties.Resources.Action_VIEW         },
				{ "CREATE",       () => Properties.Resources.Action_CREATE       },
				{ "UPDATE",       () => Properties.Resources.Action_UPDATE       },
				{ "DELETE",       () => Properties.Resources.Action_DELETE       },
				{ "LOGIN",        () => Properties.Resources.Action_LOGIN        },
				{ "LOGOUT",       () => Properties.Resources.Action_LOGOUT       },
				{ "FORCE_LOGOUT", () => Properties.Resources.Action_FORCE_LOGOUT },
				{ "EXPORT",       () => Properties.Resources.Action_EXPORT       },
				{ "PRINT",        () => Properties.Resources.Action_PRINT        },
				{ "UNLOCK",       () => Properties.Resources.Action_UNLOCK       },
			};

		private static readonly Dictionary<string, Func<string>> _moduleMap =
			new Dictionary<string, Func<string>>
			{
				{ "Fillers",       () => Properties.Resources.Module_Fillers       },
				{ "Manufacturers", () => Properties.Resources.Module_Manufacturers },
				{ "Options",       () => Properties.Resources.Module_Options       },
				{ "Sites",         () => Properties.Resources.Module_Sites         },
				{ "Terminals",     () => Properties.Resources.Module_Terminals     },
				{ "BottleTypes",   () => Properties.Resources.Module_BottleTypes   },
				{ "AuditLogs",     () => Properties.Resources.Module_AuditLogs     },
				{ "Auth",          () => Properties.Resources.Module_Auth          },
				{ "Sessions",      () => Properties.Resources.Module_Sessions      },
				{ "Statistics",    () => Properties.Resources.Module_Statistics    },
				{ "Reading",       () => Properties.Resources.Module_Reading       },
				{ "Reports",       () => Properties.Resources.Module_Reports       },
				{ "Program",       () => Properties.Resources.Module_Program       },
				{ "Security",      () => Properties.Resources.Module_Security      },
			};

		private void gridAudit_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.Value == null || e.Value is DBNull) return;
			string colName = gridAudit.Columns[e.ColumnIndex].Name;
			string raw     = e.Value.ToString();

			if (colName == "ActionType" && _actionMap.TryGetValue(raw, out var action))
			{
				e.Value           = action();
				e.FormattingApplied = true;
			}
			else if (colName == "Module" && _moduleMap.TryGetValue(raw, out var module))
			{
				e.Value           = module();
				e.FormattingApplied = true;
			}
			else if (colName == "Description")
			{
				e.Value             = TranslateDescription(raw);
				e.FormattingApplied = true;
			}
		}

		// ── Inline translations: [0]=EN  [1]=FR  [2]=AR ─────────────────────────
		// Fully self-contained — does NOT rely on .resx satellite assemblies.

		private static readonly Dictionary<string, string[]> _translations =
			new Dictionary<string, string[]>(StringComparer.Ordinal)
			{
				{ "Desc_Login",                 new[] { "User logged in",                     "Connexion",                                    "تسجيل دخول" } },
				{ "Desc_Login_User",            new[] { "User '{0}' logged in",               "Connexion de l'utilisateur '{0}'",             "تسجيل دخول المستخدم '{0}'" } },
				{ "Desc_Logout",                new[] { "User logged out",                    "Déconnexion",                                  "تسجيل خروج" } },
				{ "Desc_AutoLogout",            new[] { "Automatic logout (inactivity)",      "Déconnexion automatique (inactivité)",         "تسجيل خروج تلقائي (عدم النشاط)" } },
				{ "Desc_Created",               new[] { "Created '{0}'",                      "Création de '{0}'",                            "تم إنشاء '{0}'" } },
				{ "Desc_Modified",              new[] { "Modified '{0}'",                     "Modification de '{0}'",                        "تم تعديل '{0}'" } },
				{ "Desc_Deleted",               new[] { "Deleted '{0}'",                      "Suppression de '{0}'",                         "تم حذف '{0}'" } },
				{ "Desc_Search",                new[] { "Search performed",                   "Recherche effectuée",                          "تم إجراء بحث" } },
				{ "Desc_ForceLogout",           new[] { "Forcefully disconnected '{0}'",      "Déconnexion forcée de '{0}'",                  "فصل قسري لـ '{0}'" } },
				{ "Desc_Unlock_Account",        new[] { "Unlocked account '{0}'",             "Compte déverrouillé '{0}'",                    "تم إلغاء قفل الحساب '{0}'" } },
				{ "Desc_Print_Preview",         new[] { "Print preview ({0} entries)",        "Aperçu impression ({0} entrées)",              "معاينة الطباعة ({0} سجل)" } },
				{ "Desc_Export_CSV",            new[] { "Exported {0} entries to '{1}'",      "Export de {0} entrées vers '{1}'",             "تصدير {0} سجل إلى '{1}'" } },
				{ "Desc_Options_Updated",       new[] { "Updated application options",        "Options de l'application mises à jour",        "تم تحديث خيارات التطبيق" } },
				{ "Desc_Opened_Manufacturers",  new[] { "Opened Manufacturers",               "Fabricants ouverts",                           "فتح الصانعون" } },
				{ "Desc_Opened_Fillers",        new[] { "Opened Fillers",                     "Emplisseurs ouverts",                          "فتح الحاشيات" } },
				{ "Desc_Opened_Sites",          new[] { "Opened Sites",                       "Sites ouverts",                                "فتح المواقع" } },
				{ "Desc_Opened_Terminals",      new[] { "Opened Terminals",                   "Terminaux ouverts",                            "فتح الأجهزة" } },
				{ "Desc_Opened_BottleTypes",    new[] { "Opened Bottle Types",                "Types de bouteilles ouverts",                  "فتح أنواع القوارير" } },
				{ "Desc_Opened_Options",        new[] { "Opened Options",                     "Options ouvertes",                             "فتح الخيارات" } },
				{ "Desc_Opened_AuditLogs",      new[] { "Opened Audit Logs viewer",           "Journal d'audit ouvert",                       "فتح سجل التدقيق" } },
				{ "Desc_Opened_Stats_Charts",   new[] { "Opened Statistics Charts",           "Graphiques statistiques ouverts",              "فتح الرسوم البيانية الإحصائية" } },
				{ "Desc_Program_ViewProgrammed",new[] { "Viewed Programmed Bottles",          "Bouteilles programmées consultées",            "عرض القوارير المبرمجة" } },
				{ "Desc_Program_OpenChip",      new[] { "Opened Program Bottle",              "Programmation bouteille ouverte",              "فتح برمجة القارورة" } },
				{ "Desc_Report_BottleHistory",  new[] { "Opened Bottle History report",       "Rapport historique des bouteilles ouvert",     "فتح تقرير سجل القوارير" } },
				{ "Desc_Report_SingleBottle",   new[] { "Opened Single Bottle report",        "Rapport bouteille individuelle ouvert",        "فتح تقرير قارورة واحدة" } },
				{ "Desc_Report_TodaysOps",      new[] { "Opened Today's Operations report",   "Rapport opérations du jour ouvert",            "فتح تقرير عمليات اليوم" } },
				{ "Desc_Report_Traceability",   new[] { "Opened Traceability Graphic",        "Graphique de traçabilité ouvert",              "فتح رسم تتبع المسار" } },
				{ "Desc_Terminals_DateTime",    new[] { "Opened Terminal Date/Time",          "Date/Heure des terminaux ouverte",             "فتح تاريخ/وقت الأجهزة" } },
				{ "Desc_Terminals_ViewAll",     new[] { "Viewed All Terminals",               "Tous les terminaux consultés",                 "عرض جميع الأجهزة" } },
				{ "Desc_Terminals_ViewConnected",new[]{ "Viewed Connected Terminals",         "Terminaux connectés consultés",                "عرض الأجهزة المتصلة" } },
				{ "Desc_Reading_AllData",       new[] { "Viewed All Data",                    "Toutes les données consultées",                "عرض جميع البيانات" } },
				{ "Desc_Reading_Incoming",      new[] { "Viewed Incoming",                    "Entrées consultées",                           "عرض الواردة" } },
				{ "Desc_Reading_Outcoming",     new[] { "Viewed Outcoming",                   "Sorties consultées",                           "عرض الصادرة" } },
				{ "Desc_Reading_RejectingIn",   new[] { "Viewed Rejecting In",                "Rebuts entrants consultés",                    "عرض الرفض الوارد" } },
				{ "Desc_Reading_RejectingOut",  new[] { "Viewed Rejecting Out",               "Rebuts sortants consultés",                    "عرض الرفض الصادر" } },
				{ "Desc_Reading_PaintingIn",    new[] { "Viewed Painting In",                 "Peinture entrante consultée",                  "عرض الطلاء الوارد" } },
				{ "Desc_Reading_PaintingOut",   new[] { "Viewed Painting Out",                "Peinture sortante consultée",                  "عرض الطلاء الصادر" } },
				{ "Desc_Reading_MaintenanceIn", new[] { "Viewed Maintenance In",              "Maintenance entrante consultée",               "عرض الصيانة الواردة" } },
				{ "Desc_Reading_MaintenanceOut",new[] { "Viewed Maintenance Out",             "Maintenance sortante consultée",               "عرض الصيانة الصادرة" } },
				{ "Desc_Reading_ReplacementIn", new[] { "Viewed Replacement In",              "Remplacement entrant consulté",                "عرض الاستبدال الوارد" } },
				{ "Desc_Reading_ReplacementOut",new[] { "Viewed Replacement Out",             "Remplacement sortant consulté",                "عرض الاستبدال الصادر" } },
				{ "Desc_Reading_PressureTest",  new[] { "Viewed Pressure Test",               "Test de pression consulté",                    "عرض اختبار الضغط" } },
				{ "Desc_Reading_Filling",       new[] { "Viewed Filling",                     "Remplissage consulté",                         "عرض التعبئة" } },
				{ "Desc_Stats_All",             new[] { "Opened Statistics — All",            "Statistiques — Tout",                          "إحصائيات — الكل" } },
				{ "Desc_Stats_Incoming",        new[] { "Opened Statistics — Incoming",       "Statistiques — Entrées",                       "إحصائيات — الواردة" } },
				{ "Desc_Stats_Outcoming",       new[] { "Opened Statistics — Outcoming",      "Statistiques — Sorties",                       "إحصائيات — الصادرة" } },
				{ "Desc_Stats_RejectingIn",     new[] { "Opened Statistics — Rejecting In",   "Statistiques — Rebuts entrants",               "إحصائيات — الرفض الوارد" } },
				{ "Desc_Stats_RejectingOut",    new[] { "Opened Statistics — Rejecting Out",  "Statistiques — Rebuts sortants",               "إحصائيات — الرفض الصادر" } },
				{ "Desc_Stats_PaintingIn",      new[] { "Opened Statistics — Painting In",    "Statistiques — Peinture entrante",             "إحصائيات — الطلاء الوارد" } },
				{ "Desc_Stats_PaintingOut",     new[] { "Opened Statistics — Painting Out",   "Statistiques — Peinture sortante",             "إحصائيات — الطلاء الصادر" } },
				{ "Desc_Stats_MaintenanceIn",   new[] { "Opened Statistics — Maintenance In", "Statistiques — Maintenance entrante",          "إحصائيات — الصيانة الواردة" } },
				{ "Desc_Stats_MaintenanceOut",  new[] { "Opened Statistics — Maintenance Out","Statistiques — Maintenance sortante",          "إحصائيات — الصيانة الصادرة" } },
				{ "Desc_Stats_ReplacementIn",   new[] { "Opened Statistics — Replacement In", "Statistiques — Remplacement entrant",          "إحصائيات — الاستبدال الوارد" } },
				{ "Desc_Stats_ReplacementOut",  new[] { "Opened Statistics — Replacement Out","Statistiques — Remplacement sortant",          "إحصائيات — الاستبدال الصادر" } },
				{ "Desc_Stats_PressureTest",    new[] { "Opened Statistics — Pressure Test",  "Statistiques — Test de pression",              "إحصائيات — اختبار الضغط" } },
			};

		// ── Legacy exact-match: old plain-English (or French) strings → Desc_ key

		private static readonly Dictionary<string, string> _legacyMap =
			new Dictionary<string, string>(StringComparer.Ordinal)
			{
				{ "Opened Fillers list",                                "Desc_Opened_Fillers"          },
				{ "Opened Fillers",                                     "Desc_Opened_Fillers"          },
				{ "Opened Manufacturers list",                          "Desc_Opened_Manufacturers"    },
				{ "Opened Manufacturers",                               "Desc_Opened_Manufacturers"    },
				{ "Opened Sites list",                                  "Desc_Opened_Sites"            },
				{ "Opened Sites",                                       "Desc_Opened_Sites"            },
				{ "Opened Terminals list",                              "Desc_Opened_Terminals"        },
				{ "Opened Terminals",                                   "Desc_Opened_Terminals"        },
				{ "Opened Bottle Types list",                           "Desc_Opened_BottleTypes"      },
				{ "Opened Bottle Types",                                "Desc_Opened_BottleTypes"      },
				{ "Opened Options",                                     "Desc_Opened_Options"          },
				{ "Opened Audit Logs viewer",                           "Desc_Opened_AuditLogs"        },
				{ "Opened Statistics Charts",                           "Desc_Opened_Stats_Charts"     },
				{ "Search performed",                                   "Desc_Search"                  },
				{ "User logged out",                                    "Desc_Logout"                  },
				{ "Updated application options",                        "Desc_Options_Updated"         },
				{ "Viewed Programmed Bottles",                          "Desc_Program_ViewProgrammed"  },
				{ "Opened Program Bottle",                              "Desc_Program_OpenChip"        },
				{ "Opened Bottle History report",                       "Desc_Report_BottleHistory"    },
				{ "Opened Single Bottle report",                        "Desc_Report_SingleBottle"     },
				{ "Opened Today's Operations report",                   "Desc_Report_TodaysOps"        },
				{ "Opened Traceability Graphic",                        "Desc_Report_Traceability"     },
				{ "Opened Terminal Date/Time",                          "Desc_Terminals_DateTime"      },
				{ "Viewed All Terminals",                               "Desc_Terminals_ViewAll"       },
				{ "Viewed Connected Terminals",                         "Desc_Terminals_ViewConnected" },
				{ "Viewed All Data",                                    "Desc_Reading_AllData"         },
				{ "Viewed Incoming",                                    "Desc_Reading_Incoming"        },
				{ "Viewed Outcoming",                                   "Desc_Reading_Outcoming"       },
				{ "Viewed Rejecting In",                                "Desc_Reading_RejectingIn"     },
				{ "Viewed Rejecting Out",                               "Desc_Reading_RejectingOut"    },
				{ "Viewed Painting In",                                 "Desc_Reading_PaintingIn"      },
				{ "Viewed Painting Out",                                "Desc_Reading_PaintingOut"     },
				{ "Viewed Maintenance In",                              "Desc_Reading_MaintenanceIn"   },
				{ "Viewed Maintenance Out",                             "Desc_Reading_MaintenanceOut"  },
				{ "Viewed Replacement In",                              "Desc_Reading_ReplacementIn"   },
				{ "Viewed Replacement Out",                             "Desc_Reading_ReplacementOut"  },
				{ "Viewed Pressure Test",                               "Desc_Reading_PressureTest"    },
				{ "Viewed Filling",                                     "Desc_Reading_Filling"         },
				{ "Opened Statistics - All",                            "Desc_Stats_All"               },
				{ "Opened Statistics - Incoming",                       "Desc_Stats_Incoming"          },
				{ "Opened Statistics - Outcoming",                      "Desc_Stats_Outcoming"         },
				{ "Opened Statistics - Rejecting In",                   "Desc_Stats_RejectingIn"       },
				{ "Opened Statistics - Rejecting Out",                  "Desc_Stats_RejectingOut"      },
				{ "Opened Statistics - Painting In",                    "Desc_Stats_PaintingIn"        },
				{ "Opened Statistics - Painting Out",                   "Desc_Stats_PaintingOut"       },
				{ "Opened Statistics - Maintenance In",                 "Desc_Stats_MaintenanceIn"     },
				{ "Opened Statistics - Maintenance Out",                "Desc_Stats_MaintenanceOut"    },
				{ "Opened Statistics - Replacement In",                 "Desc_Stats_ReplacementIn"     },
				{ "Opened Statistics - Replacement Out",                "Desc_Stats_ReplacementOut"    },
				{ "Opened Statistics - Pressure Test",                  "Desc_Stats_PressureTest"      },
				{ "Déconnexion automatique pour inactivité (15 min).",  "Desc_AutoLogout"              },
			};

		// ── Legacy regex patterns: old parameterised descriptions ─────────────

		private static readonly (Regex Pattern, string KeyTemplate)[] _legacyPatterns =
		{
			(new Regex(@"^Created [^']+'(.+)'$",   RegexOptions.Compiled), "Desc_Created|{0}"),
			(new Regex(@"^Modified [^']+'(.+)'$",  RegexOptions.Compiled), "Desc_Modified|{0}"),
			(new Regex(@"^Deleted [^']+'(.+)'$",   RegexOptions.Compiled), "Desc_Deleted|{0}"),
			(new Regex(@"^User '(.+)' logged in$", RegexOptions.Compiled), "Desc_Login_User|{0}"),
			(new Regex(@"^Admin a forcé la déconnexion de '(.+)'$",             RegexOptions.Compiled), "Desc_ForceLogout|{0}"),
			(new Regex(@"^Admin a déverrouillé manuellement le compte '(.+)'$", RegexOptions.Compiled), "Desc_Unlock_Account|{0}"),
			(new Regex(@"^Export CSV de (\d+) entrees -> (.+)$",                RegexOptions.Compiled), "Desc_Export_CSV|{0}|{1}"),
			(new Regex(@"^Print preview opened \((\d+) entries\)$",             RegexOptions.Compiled), "Desc_Print_Preview|{0}"),
		};

		/// <summary>
		/// Translates a stored audit description into the active UI language (EN/FR/AR).
		/// All translations are embedded inline — no dependency on .resx satellite assemblies.
		/// </summary>
		private static string TranslateDescription(string raw)
		{
			if (string.IsNullOrEmpty(raw))
				return raw;

			string   key    = null;
			string[] parms  = null;

			// ── 1. New format: "Desc_KEY" or "Desc_KEY|p1|p2" ───────────────────
			if (raw.StartsWith("Desc_"))
			{
				string[] parts = raw.Split('|');
				key = parts[0];
				if (parts.Length > 1)
				{
					parms = new string[parts.Length - 1];
					for (int i = 1; i < parts.Length; i++) parms[i - 1] = parts[i];
				}
			}
			// ── 2. Legacy exact match ────────────────────────────────────────────
			else if (_legacyMap.TryGetValue(raw, out string mapped))
			{
				key = mapped;
			}
			// ── 3. Legacy parameterised patterns ────────────────────────────────
			else
			{
				foreach (var (pattern, tmpl) in _legacyPatterns)
				{
					Match m = pattern.Match(raw);
					if (!m.Success) continue;
					var sb = new StringBuilder(tmpl);
					for (int i = 1; i < m.Groups.Count; i++)
						sb.Replace("{" + (i - 1) + "}", m.Groups[i].Value);
					return TranslateDescription(sb.ToString());
				}
				return raw;   // no match — display as-is
			}

			// ── 4. Look up translation from inline dictionary ─────────────────────
			if (!_translations.TryGetValue(key, out string[] t))
				return raw;

			string lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
			int idx = lang == "fr" ? 1 : lang == "ar" ? 2 : 0;
			string translated = t[idx];

			if (parms == null || parms.Length == 0)
				return translated;

			try   { return string.Format(translated, parms); }
			catch { return raw; }
		}

		// ── Filter ────────────────────────────────────────────────────────────

		private void BtnFilter_Click(object sender, EventArgs e)
		{
			try
			{
				bool hasFrom = deFrom.EditValue != null && !(deFrom.EditValue is DBNull);
				bool hasTo   = deTo.EditValue   != null && !(deTo.EditValue   is DBNull);

				// Use EditValue (not Text) — Text returns NullText placeholder when empty
				string username = (txtFilterUsername.EditValue == null || txtFilterUsername.EditValue is DBNull)
					? string.Empty
					: txtFilterUsername.EditValue.ToString().Trim();

				DateTime? from = hasFrom ? deFrom.DateTime.Date          : (DateTime?)null;
				DateTime? to   = hasTo   ? deTo.DateTime.Date.AddDays(1) : (DateTime?)null;

				_data = AuditLogs.LoadByFilter(username, from, to);
				BindGrid(_data.DefaultView);
			}
			catch (Exception ex)
			{
				XtraMessageBox.Show("Filter error:\n" + ex.Message, "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void BtnClear_Click(object sender, EventArgs e)
		{
			txtFilterUsername.Text = string.Empty;
			deFrom.EditValue       = null;
			deTo.EditValue         = null;
			LoadData();
		}

		private void BtnRefresh_Click(object sender, EventArgs e)
		{
			txtFilterUsername.Text = string.Empty;
			deFrom.EditValue       = null;
			deTo.EditValue         = null;
			LoadData();
		}

		// ── Export CSV ────────────────────────────────────────────────────────

		private void BtnExportCsv_Click(object sender, EventArgs e)
		{
			var view = _data?.DefaultView;
			if (view == null || view.Count == 0)
			{
				XtraMessageBox.Show(Properties.Resources.Audit_NoDataExport, "Export",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			using (var dlg = new SaveFileDialog())
			{
				dlg.Filter     = "CSV files (*.csv)|*.csv";
				dlg.FileName   = $"AuditLogs_{DateTime.Now:yyyyMMdd_HHmm}.csv";
				dlg.DefaultExt = "csv";
				dlg.Title      = Properties.Resources.Audit_SaveExportTitle;

				if (dlg.ShowDialog() != DialogResult.OK) return;

				var sb = new StringBuilder();
				sb.AppendLine(Properties.Resources.Audit_CsvHeader);
				foreach (DataRowView row in view)
				{
					string date = row["CreatedAt"]?.ToString() ?? "";
					string user = row["Username"]?.ToString() ?? "";
					string act  = row["ActionType"]?.ToString() ?? "";
					string mod  = row["Module"]?.ToString() ?? "";
					string desc = row["Description"]?.ToString() ?? "";
					sb.AppendLine($"\"{date}\",\"{Csv(user)}\",\"{Csv(act)}\",\"{Csv(mod)}\",\"{Csv(desc)}\"");
				}

				File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
				AuditService.Log("EXPORT", "AuditLogs",
					$"Desc_Export_CSV|{view.Count}|{Path.GetFileName(dlg.FileName)}");

				var open = XtraMessageBox.Show(
					string.Format(Properties.Resources.Audit_ExportDone, view.Count),
					Properties.Resources.Audit_ExportDoneTitle,
					MessageBoxButtons.YesNo, MessageBoxIcon.Information);
				if (open == DialogResult.Yes)
					try { System.Diagnostics.Process.Start(dlg.FileName); } catch { }
			}
		}

		private static string Csv(string s) => s.Replace("\"", "\"\"");

		// ── Print / PDF ───────────────────────────────────────────────────────

		private void BtnPrint_Click(object sender, EventArgs e)
		{
			var view = _data?.DefaultView;
			if (view == null || view.Count == 0)
			{
				XtraMessageBox.Show(Properties.Resources.Audit_NoDataPrint,
					Properties.Resources.Audit_PrintTitle,
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			AuditService.Log("PRINT", "AuditLogs", $"Desc_Print_Preview|{view.Count}");

			var ps = new DevExpress.XtraPrinting.PrintingSystem();

			// Landscape A4 — must be set BEFORE CreateDocument so the link
			// picks up the correct page dimensions when building bricks.
			ps.PageSettings.Landscape = true;
			ps.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;

			var link = new DevExpress.XtraPrinting.Link(ps);
			SetupAuditLink(link, view);
			link.CreateDocument(false);
			link.ShowPreviewDialog();   // modal; blocks until user closes preview
			ps.Dispose();
		}

		private static void SetupAuditLink(DevExpress.XtraPrinting.Link link, DataView view)
		{
			string[] headers =
			{
				Properties.Resources.Audit_ColUser,
				Properties.Resources.Audit_ColAction,
				Properties.Resources.Audit_ColModule,
				Properties.Resources.Audit_ColDescription,
				Properties.Resources.Audit_ColDateTime,
			};
			string[] fields  = { "Username", "ActionType", "Module", "Description", "CreatedAt" };
			float[]  weights = { 12f, 8f, 12f, 45f, 15f };
			link.CreateDetailArea += (s, ev) =>
				DrawAuditTable(ev.Graph, view, headers, fields, weights);
		}

		private static void DrawAuditTable(
			DevExpress.XtraPrinting.BrickGraphics g,
			DataView view,
			string[] headers,
			string[] fields,
			float[] weights)
		{
			float totalW = 0f;
			foreach (var w in weights) totalW += w;

			// Use the actual usable width reported by the graph for this page.
			// A4 landscape with default margins is ~969 document-units wide.
			// ClientPageSize is available on BrickGraphics in DevExpress v20.
			float pageW = g.ClientPageSize.Width;
			if (pageW <= 0f) pageW = 969f;   // safe fallback

			const float rowH = 20f;
			float y = 0f;

			var headerFont = new Font("Segoe UI", 9f, FontStyle.Bold);
			var cellFont   = new Font("Segoe UI", 8f);
			var headerBg   = Color.FromArgb(30, 42, 58);
			var altBg      = Color.FromArgb(245, 245, 245);

			// ── Header row ────────────────────────────────────────────────────
			float x = 0f;
			for (int i = 0; i < headers.Length; i++)
			{
				float w   = pageW * weights[i] / totalW;
				var brick = new DevExpress.XtraPrinting.TextBrick();
				brick.Text          = headers[i];
				brick.Font          = headerFont;
				brick.ForeColor     = Color.White;
				brick.BackColor     = headerBg;
				brick.BorderColor   = Color.FromArgb(10, 22, 38);
				brick.Sides         = DevExpress.XtraPrinting.BorderSide.All;
				brick.HorzAlignment = DevExpress.Utils.HorzAlignment.Center;
				brick.VertAlignment = DevExpress.Utils.VertAlignment.Center;
				g.DrawBrick(brick, new RectangleF(x, y, w, rowH));
				x += w;
			}
			y += rowH;

			// ── Data rows ─────────────────────────────────────────────────────
			bool alt = false;
			foreach (DataRowView row in view)
			{
				x = 0f;
				var bg = alt ? altBg : Color.White;
				for (int i = 0; i < fields.Length; i++)
				{
					float w   = pageW * weights[i] / totalW;
					var brick = new DevExpress.XtraPrinting.TextBrick();
					brick.Text          = row[fields[i]]?.ToString() ?? "";
					brick.Font          = cellFont;
					brick.ForeColor     = Color.Black;
					brick.BackColor     = bg;
					brick.BorderColor   = Color.LightGray;
					brick.Sides         = DevExpress.XtraPrinting.BorderSide.All;
					brick.HorzAlignment = DevExpress.Utils.HorzAlignment.Near;
					brick.VertAlignment = DevExpress.Utils.VertAlignment.Center;
					g.DrawBrick(brick, new RectangleF(x, y, w, rowH));
					x += w;
				}
				y += rowH;
				alt = !alt;
			}
		}
	}
}
