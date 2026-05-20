using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using DevExpress.XtraEditors;
using Hakim.GestionBouteille.Auth;
using Hakim.GestionBouteille.Services;
using Hakim.GestionBouteille.Utils;

namespace Hakim.GestionBouteille.Forms
{
	/// <summary>
	/// DB-backed statistics charts form.
	/// Tab 1 — bar chart: scan count per operation type for a user-selected date range.
	/// Tab 2 — line chart: daily scan totals for the last N days.
	/// </summary>
	public partial class StatisticsChartForm : XtraForm
	{
		// ── Palette ───────────────────────────────────────────────────────────

		private static readonly Color[] _barColors = new[]
		{
			Color.FromArgb(30, 136, 229),   // blue
			Color.FromArgb(46, 125, 50),    // green
			Color.FromArgb(198, 40, 40),    // red
			Color.FromArgb(245, 124, 0),    // orange
			Color.FromArgb(106, 27, 154),   // purple
			Color.FromArgb(0, 131, 143),    // teal
			Color.FromArgb(233, 30, 99),    // pink
			Color.FromArgb(55, 71, 79),     // dark
			Color.FromArgb(104, 159, 56),   // lime
			Color.FromArgb(21, 101, 192),   // indigo
			Color.FromArgb(0, 150, 136),    // mint
			Color.FromArgb(239, 108, 0),    // deep-orange
		};

		// ── Constructor ───────────────────────────────────────────────────────

		public StatisticsChartForm()
		{
			InitializeComponent();
			ApplyLanguage();
			LocalizeDatePicker(deFrom);
			LocalizeDatePicker(deTo);
			SetDefaults();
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
			this.Text        = Properties.Resources.Nav_StatisticsChart;
			lblTitle.Text    = Properties.Resources.Nav_StatisticsChart;
			tabByOp.Text     = Properties.Resources.Chart_TabByOperation;
			tabByDay.Text    = Properties.Resources.Chart_TabByDay;
			lblFromOp.Text   = Properties.Resources.Chart_From;
			lblToOp.Text     = Properties.Resources.Chart_To;
			btnRefreshOp.Text= Properties.Resources.Chart_Refresh;
			lblDays.Text     = Properties.Resources.Chart_Days;
			btnRefreshDay.Text = Properties.Resources.Chart_Refresh;
		}

		private void SetDefaults()
		{
			deFrom.EditValue = DateTime.Today.AddDays(-30);
			deTo.EditValue   = DateTime.Today;
			cbDays.SelectedIndex = 1; // 14 days
		}

		// ── Load ──────────────────────────────────────────────────────────────

		private void StatisticsChartForm_Load(object sender, EventArgs e)
		{
			AuditService.Log("VIEW", "Statistics", "Opened Statistics Charts");
			RefreshByOperation();
			RefreshByDay();
		}

		// ── Tab 1 — By Operation ──────────────────────────────────────────────

		private void RefreshByOperation()
		{
			DateTime from = deFrom.DateTime.Date;
			DateTime to   = deTo.DateTime.Date;

			DataTable dt = StatisticsService.GetOperationsByType(from, to);

			chartOp.Series.Clear();
			chartOp.ChartAreas[0].AxisX.MajorGrid.LineColor  = Color.FromArgb(230, 232, 236);
			chartOp.ChartAreas[0].AxisY.MajorGrid.LineColor  = Color.FromArgb(230, 232, 236);
			chartOp.ChartAreas[0].BackColor                   = Color.White;
			chartOp.ChartAreas[0].AxisX.LabelStyle.Angle      = -35;
			chartOp.ChartAreas[0].AxisX.LabelStyle.Font       = new Font("Segoe UI", 8f);
			chartOp.ChartAreas[0].AxisY.LabelStyle.Font       = new Font("Segoe UI", 8f);
			chartOp.ChartAreas[0].AxisY.Title                 = Properties.Resources.Chart_AxisCount;
			chartOp.ChartAreas[0].AxisY.TitleFont             = new Font("Segoe UI", 9f, FontStyle.Bold);

			if (dt == null || dt.Rows.Count == 0)
			{
				AddNoDataLabel(chartOp);
				return;
			}

			// Build command → label map
			var opMap = BuildOperationMap();

			var series = new Series("Scans") { ChartType = SeriesChartType.Column };
			series.Font = new Font("Segoe UI", 7.5f);
			series.IsValueShownAsLabel = true;

			int colorIdx = 0;
			foreach (DataRow row in dt.Rows)
			{
				int    cmdId = Convert.ToInt32(row["Command"]);
				int    count = Convert.ToInt32(row["Count"]);
				string label = opMap.ContainsKey((ushort)cmdId) ? opMap[(ushort)cmdId] : cmdId.ToString();

				var point = new DataPoint();
				point.SetValueXY(label, count);
				point.Color = _barColors[colorIdx % _barColors.Length];
				series.Points.Add(point);
				colorIdx++;
			}

			chartOp.Series.Add(series);
		}

		private void btnRefreshOp_Click(object sender, EventArgs e)
		{
			RefreshByOperation();
		}

		// ── Tab 2 — By Day ────────────────────────────────────────────────────

		private void RefreshByDay()
		{
			int days = int.Parse(cbDays.SelectedItem.ToString());
			DataTable dt = StatisticsService.GetScansByDay(days);

			chartDay.Series.Clear();
			chartDay.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.FromArgb(230, 232, 236);
			chartDay.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(230, 232, 236);
			chartDay.ChartAreas[0].BackColor                  = Color.White;
			chartDay.ChartAreas[0].AxisX.LabelStyle.Angle     = -35;
			chartDay.ChartAreas[0].AxisX.LabelStyle.Font      = new Font("Segoe UI", 8f);
			chartDay.ChartAreas[0].AxisY.LabelStyle.Font      = new Font("Segoe UI", 8f);
			chartDay.ChartAreas[0].AxisY.Title                = Properties.Resources.Chart_AxisCount;
			chartDay.ChartAreas[0].AxisY.TitleFont            = new Font("Segoe UI", 9f, FontStyle.Bold);

			if (dt == null || dt.Rows.Count == 0)
			{
				AddNoDataLabel(chartDay);
				return;
			}

			var series = new Series("Daily Scans")
			{
				ChartType              = SeriesChartType.Line,
				BorderWidth            = 3,
				Color                  = Color.FromArgb(30, 136, 229),
				MarkerStyle            = MarkerStyle.Circle,
				MarkerSize             = 6,
				MarkerColor            = Color.FromArgb(30, 136, 229),
				IsValueShownAsLabel    = true,
			};
			series.Font = new Font("Segoe UI", 7.5f);

			foreach (DataRow row in dt.Rows)
			{
				DateTime date  = Convert.ToDateTime(row["ScanDate"]);
				int      count = Convert.ToInt32(row["Count"]);
				series.Points.AddXY(date.ToString("dd/MM"), count);
			}

			chartDay.Series.Add(series);
		}

		private void btnRefreshDay_Click(object sender, EventArgs e)
		{
			RefreshByDay();
		}

		// ── Helpers ───────────────────────────────────────────────────────────

		private static Dictionary<ushort, string> BuildOperationMap()
		{
			var map = new Dictionary<ushort, string>();
			foreach (var kvp in App.OperationList(false))
			{
				if (!string.IsNullOrEmpty(kvp.Value))
					map[kvp.Key] = kvp.Value;
			}
			return map;
		}

		private static void AddNoDataLabel(Chart chart)
		{
			var title = new Title(Properties.Resources.Chart_NoData)
			{
				Font      = new Font("Segoe UI", 10f, FontStyle.Italic),
				ForeColor = Color.FromArgb(140, 150, 165),
				Docking   = Docking.Top,
			};
			chart.Titles.Clear();
			chart.Titles.Add(title);
		}
	}
}
