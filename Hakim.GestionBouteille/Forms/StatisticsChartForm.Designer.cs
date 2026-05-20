using System.Windows.Forms.DataVisualization.Charting;

namespace Hakim.GestionBouteille.Forms
{
	partial class StatisticsChartForm
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null) components.Dispose();
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();

			// ── Controls ──────────────────────────────────────────────────────
			this.lblTitle      = new DevExpress.XtraEditors.LabelControl();
			this.pnlSeparator  = new System.Windows.Forms.Panel();
			this.tabControl    = new System.Windows.Forms.TabControl();
			this.tabByOp       = new System.Windows.Forms.TabPage();
			this.tabByDay      = new System.Windows.Forms.TabPage();

			// Tab 1 controls
			this.pnlFilterOp   = new System.Windows.Forms.Panel();
			this.lblFromOp     = new DevExpress.XtraEditors.LabelControl();
			this.deFrom        = new DevExpress.XtraEditors.DateEdit();
			this.lblToOp       = new DevExpress.XtraEditors.LabelControl();
			this.deTo          = new DevExpress.XtraEditors.DateEdit();
			this.btnRefreshOp  = new DevExpress.XtraEditors.SimpleButton();
			this.chartOp       = new Chart();

			// Tab 2 controls
			this.pnlFilterDay  = new System.Windows.Forms.Panel();
			this.lblDays       = new DevExpress.XtraEditors.LabelControl();
			this.cbDays        = new System.Windows.Forms.ComboBox();
			this.btnRefreshDay = new DevExpress.XtraEditors.SimpleButton();
			this.chartDay      = new Chart();

			// ── Begin init ────────────────────────────────────────────────────
			((System.ComponentModel.ISupportInitialize)(this.deFrom.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.deTo.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.chartOp)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.chartDay)).BeginInit();
			this.tabControl.SuspendLayout();
			this.tabByOp.SuspendLayout();
			this.tabByDay.SuspendLayout();
			this.SuspendLayout();

			// ── Title ─────────────────────────────────────────────────────────
			this.lblTitle.Appearance.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
			this.lblTitle.Appearance.ForeColor = System.Drawing.Color.FromArgb(30, 42, 58);
			this.lblTitle.Location             = new System.Drawing.Point(20, 16);
			this.lblTitle.Name                 = "lblTitle";
			this.lblTitle.Text                 = "Statistics Charts";

			// ── Separator ─────────────────────────────────────────────────────
			this.pnlSeparator.BackColor = System.Drawing.Color.FromArgb(220, 225, 232);
			this.pnlSeparator.Location  = new System.Drawing.Point(20, 44);
			this.pnlSeparator.Name      = "pnlSeparator";
			this.pnlSeparator.Size      = new System.Drawing.Size(900, 1);

			// ── TabControl ────────────────────────────────────────────────────
			this.tabControl.Location  = new System.Drawing.Point(20, 55);
			this.tabControl.Name      = "tabControl";
			this.tabControl.Size      = new System.Drawing.Size(900, 490);
			this.tabControl.Anchor    = System.Windows.Forms.AnchorStyles.Top
			                          | System.Windows.Forms.AnchorStyles.Bottom
			                          | System.Windows.Forms.AnchorStyles.Left
			                          | System.Windows.Forms.AnchorStyles.Right;
			this.tabControl.Font      = new System.Drawing.Font("Segoe UI", 9.5F);
			this.tabControl.Controls.Add(this.tabByOp);
			this.tabControl.Controls.Add(this.tabByDay);

			// ── Tab 1 — By Operation ──────────────────────────────────────────
			this.tabByOp.Text = "By Operation";
			this.tabByOp.Name = "tabByOp";
			this.tabByOp.UseVisualStyleBackColor = true;
			this.tabByOp.Controls.Add(this.pnlFilterOp);
			this.tabByOp.Controls.Add(this.chartOp);

			// Filter panel Op
			this.pnlFilterOp.Location = new System.Drawing.Point(0, 0);
			this.pnlFilterOp.Name     = "pnlFilterOp";
			this.pnlFilterOp.Size     = new System.Drawing.Size(896, 46);
			this.pnlFilterOp.Anchor   = System.Windows.Forms.AnchorStyles.Top
			                          | System.Windows.Forms.AnchorStyles.Left
			                          | System.Windows.Forms.AnchorStyles.Right;
			this.pnlFilterOp.BackColor = System.Drawing.Color.FromArgb(247, 248, 250);
			this.pnlFilterOp.Controls.Add(this.lblFromOp);
			this.pnlFilterOp.Controls.Add(this.deFrom);
			this.pnlFilterOp.Controls.Add(this.lblToOp);
			this.pnlFilterOp.Controls.Add(this.deTo);
			this.pnlFilterOp.Controls.Add(this.btnRefreshOp);

			this.lblFromOp.Location = new System.Drawing.Point(10, 15);
			this.lblFromOp.Text     = "From";
			this.lblFromOp.Name     = "lblFromOp";

			// deFrom — calendar-only date picker, no keyboard input
			this.deFrom.Location = new System.Drawing.Point(50, 11);
			this.deFrom.Name     = "deFrom";
			this.deFrom.Size     = new System.Drawing.Size(140, 22);
			this.deFrom.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.deFrom.Properties.Appearance.Options.UseFont = true;
			this.deFrom.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
			this.deFrom.Properties.DisplayFormat.FormatType   = DevExpress.Utils.FormatType.DateTime;
			this.deFrom.Properties.EditFormat.FormatString    = "dd/MM/yyyy";
			this.deFrom.Properties.EditFormat.FormatType      = DevExpress.Utils.FormatType.DateTime;
			this.deFrom.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
			this.deFrom.Properties.CalendarView  = DevExpress.XtraEditors.Repository.CalendarView.Classic;

			this.lblToOp.Location   = new System.Drawing.Point(206, 15);
			this.lblToOp.Text       = "To";
			this.lblToOp.Name       = "lblToOp";

			// deTo — calendar-only date picker, no keyboard input
			this.deTo.Location = new System.Drawing.Point(226, 11);
			this.deTo.Name     = "deTo";
			this.deTo.Size     = new System.Drawing.Size(140, 22);
			this.deTo.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.deTo.Properties.Appearance.Options.UseFont = true;
			this.deTo.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
			this.deTo.Properties.DisplayFormat.FormatType   = DevExpress.Utils.FormatType.DateTime;
			this.deTo.Properties.EditFormat.FormatString    = "dd/MM/yyyy";
			this.deTo.Properties.EditFormat.FormatType      = DevExpress.Utils.FormatType.DateTime;
			this.deTo.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
			this.deTo.Properties.CalendarView  = DevExpress.XtraEditors.Repository.CalendarView.Classic;

			this.btnRefreshOp.Appearance.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
			this.btnRefreshOp.Appearance.Options.UseBackColor = true;
			this.btnRefreshOp.Appearance.ForeColor = System.Drawing.Color.White;
			this.btnRefreshOp.Appearance.Options.UseForeColor = true;
			this.btnRefreshOp.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			this.btnRefreshOp.Appearance.Options.UseFont = true;
			this.btnRefreshOp.LookAndFeel.UseDefaultLookAndFeel = false;
			this.btnRefreshOp.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
			this.btnRefreshOp.Location = new System.Drawing.Point(382, 10);
			this.btnRefreshOp.Name     = "btnRefreshOp";
			this.btnRefreshOp.Size     = new System.Drawing.Size(90, 26);
			this.btnRefreshOp.Text     = "Refresh";
			this.btnRefreshOp.Click   += new System.EventHandler(this.btnRefreshOp_Click);

			// Chart Op
			this.chartOp.Location = new System.Drawing.Point(0, 46);
			this.chartOp.Name     = "chartOp";
			this.chartOp.Size     = new System.Drawing.Size(896, 412);
			this.chartOp.Anchor   = System.Windows.Forms.AnchorStyles.Top
			                      | System.Windows.Forms.AnchorStyles.Bottom
			                      | System.Windows.Forms.AnchorStyles.Left
			                      | System.Windows.Forms.AnchorStyles.Right;
			this.chartOp.BackColor             = System.Drawing.Color.White;
			this.chartOp.BorderlineColor       = System.Drawing.Color.FromArgb(220, 225, 232);
			this.chartOp.BorderlineDashStyle   = ChartDashStyle.Solid;
			this.chartOp.BorderlineWidth       = 1;
			var caOp = new ChartArea("Default");
			caOp.BackColor             = System.Drawing.Color.White;
			caOp.AxisX.MajorGrid.LineColor = System.Drawing.Color.FromArgb(230, 232, 236);
			caOp.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(230, 232, 236);
			this.chartOp.ChartAreas.Add(caOp);

			// ── Tab 2 — By Day ────────────────────────────────────────────────
			this.tabByDay.Text = "Over Time";
			this.tabByDay.Name = "tabByDay";
			this.tabByDay.UseVisualStyleBackColor = true;
			this.tabByDay.Controls.Add(this.pnlFilterDay);
			this.tabByDay.Controls.Add(this.chartDay);

			// Filter panel Day
			this.pnlFilterDay.Location = new System.Drawing.Point(0, 0);
			this.pnlFilterDay.Name     = "pnlFilterDay";
			this.pnlFilterDay.Size     = new System.Drawing.Size(896, 46);
			this.pnlFilterDay.Anchor   = System.Windows.Forms.AnchorStyles.Top
			                           | System.Windows.Forms.AnchorStyles.Left
			                           | System.Windows.Forms.AnchorStyles.Right;
			this.pnlFilterDay.BackColor = System.Drawing.Color.FromArgb(247, 248, 250);
			this.pnlFilterDay.Controls.Add(this.lblDays);
			this.pnlFilterDay.Controls.Add(this.cbDays);
			this.pnlFilterDay.Controls.Add(this.btnRefreshDay);

			this.lblDays.Location = new System.Drawing.Point(10, 15);
			this.lblDays.Text     = "Last N days:";
			this.lblDays.Name     = "lblDays";

			this.cbDays.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbDays.Items.AddRange(new object[] { "7", "14", "30" });
			this.cbDays.Location = new System.Drawing.Point(110, 11);
			this.cbDays.Name     = "cbDays";
			this.cbDays.Size     = new System.Drawing.Size(70, 24);
			this.cbDays.Font     = new System.Drawing.Font("Segoe UI", 9.5F);

			this.btnRefreshDay.Appearance.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
			this.btnRefreshDay.Appearance.Options.UseBackColor = true;
			this.btnRefreshDay.Appearance.ForeColor = System.Drawing.Color.White;
			this.btnRefreshDay.Appearance.Options.UseForeColor = true;
			this.btnRefreshDay.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			this.btnRefreshDay.Appearance.Options.UseFont = true;
			this.btnRefreshDay.LookAndFeel.UseDefaultLookAndFeel = false;
			this.btnRefreshDay.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
			this.btnRefreshDay.Location = new System.Drawing.Point(194, 10);
			this.btnRefreshDay.Name     = "btnRefreshDay";
			this.btnRefreshDay.Size     = new System.Drawing.Size(90, 26);
			this.btnRefreshDay.Text     = "Refresh";
			this.btnRefreshDay.Click   += new System.EventHandler(this.btnRefreshDay_Click);

			// Chart Day
			this.chartDay.Location = new System.Drawing.Point(0, 46);
			this.chartDay.Name     = "chartDay";
			this.chartDay.Size     = new System.Drawing.Size(896, 412);
			this.chartDay.Anchor   = System.Windows.Forms.AnchorStyles.Top
			                       | System.Windows.Forms.AnchorStyles.Bottom
			                       | System.Windows.Forms.AnchorStyles.Left
			                       | System.Windows.Forms.AnchorStyles.Right;
			this.chartDay.BackColor           = System.Drawing.Color.White;
			this.chartDay.BorderlineColor     = System.Drawing.Color.FromArgb(220, 225, 232);
			this.chartDay.BorderlineDashStyle = ChartDashStyle.Solid;
			this.chartDay.BorderlineWidth     = 1;
			var caDay = new ChartArea("Default");
			caDay.BackColor             = System.Drawing.Color.White;
			caDay.AxisX.MajorGrid.LineColor = System.Drawing.Color.FromArgb(230, 232, 236);
			caDay.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(230, 232, 236);
			this.chartDay.ChartAreas.Add(caDay);

			// ── Form ──────────────────────────────────────────────────────────
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize          = new System.Drawing.Size(940, 570);
			this.MinimumSize         = new System.Drawing.Size(800, 500);
			this.Name                = "StatisticsChartForm";
			this.Text                = "Statistics Charts";
			this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Load               += new System.EventHandler(this.StatisticsChartForm_Load);

			this.Controls.Add(this.lblTitle);
			this.Controls.Add(this.pnlSeparator);
			this.Controls.Add(this.tabControl);

			((System.ComponentModel.ISupportInitialize)(this.deFrom.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.deTo.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.chartOp)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.chartDay)).EndInit();
			this.tabControl.ResumeLayout(false);
			this.tabByOp.ResumeLayout(false);
			this.tabByDay.ResumeLayout(false);
			this.ResumeLayout(false);
		}

		#endregion

		private DevExpress.XtraEditors.LabelControl    lblTitle;
		private System.Windows.Forms.Panel             pnlSeparator;
		private System.Windows.Forms.TabControl        tabControl;
		private System.Windows.Forms.TabPage           tabByOp;
		private System.Windows.Forms.TabPage           tabByDay;

		// Tab 1
		private System.Windows.Forms.Panel             pnlFilterOp;
		private DevExpress.XtraEditors.LabelControl    lblFromOp;
		private DevExpress.XtraEditors.DateEdit        deFrom;
		private DevExpress.XtraEditors.LabelControl    lblToOp;
		private DevExpress.XtraEditors.DateEdit        deTo;
		private DevExpress.XtraEditors.SimpleButton    btnRefreshOp;
		private Chart                                  chartOp;

		// Tab 2
		private System.Windows.Forms.Panel             pnlFilterDay;
		private DevExpress.XtraEditors.LabelControl    lblDays;
		private System.Windows.Forms.ComboBox          cbDays;
		private DevExpress.XtraEditors.SimpleButton    btnRefreshDay;
		private Chart                                  chartDay;
	}
}
