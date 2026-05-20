using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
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
			AuditService.Log("VIEW", "AuditLogs", "Opened Audit Logs viewer");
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
					$"Export CSV de {view.Count} entrees -> {Path.GetFileName(dlg.FileName)}");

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

			AuditService.Log("PRINT", "AuditLogs", $"Print preview opened ({view.Count} entries)");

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
