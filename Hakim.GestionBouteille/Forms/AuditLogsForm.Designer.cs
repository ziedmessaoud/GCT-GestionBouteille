namespace Hakim.GestionBouteille.Forms
{
	partial class AuditLogsForm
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
			this.lblTitle          = new DevExpress.XtraEditors.LabelControl();
			this.pnlSeparator      = new System.Windows.Forms.Panel();
			this.pnlExport         = new System.Windows.Forms.Panel();
			this.btnExportCsv      = new DevExpress.XtraEditors.SimpleButton();
			this.btnPrint          = new DevExpress.XtraEditors.SimpleButton();
			this.grpFilter         = new DevExpress.XtraEditors.GroupControl();
			this.lblUser           = new DevExpress.XtraEditors.LabelControl();
			this.txtFilterUsername = new DevExpress.XtraEditors.TextEdit();
			this.lblFrom           = new DevExpress.XtraEditors.LabelControl();
			this.deFrom            = new DevExpress.XtraEditors.DateEdit();
			this.lblTo             = new DevExpress.XtraEditors.LabelControl();
			this.deTo              = new DevExpress.XtraEditors.DateEdit();
			this.btnFilter         = new DevExpress.XtraEditors.SimpleButton();
			this.btnClear          = new DevExpress.XtraEditors.SimpleButton();
			this.btnRefresh        = new DevExpress.XtraEditors.SimpleButton();
			this.gridAudit         = new System.Windows.Forms.DataGridView();

			((System.ComponentModel.ISupportInitialize)(this.grpFilter)).BeginInit();
			this.grpFilter.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.txtFilterUsername.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.deFrom.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.deTo.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.gridAudit)).BeginInit();
			this.SuspendLayout();

			// ── Title ─────────────────────────────────────────────────────────
			this.lblTitle.Appearance.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
			this.lblTitle.Appearance.ForeColor = System.Drawing.Color.FromArgb(30, 42, 58);
			this.lblTitle.Location             = new System.Drawing.Point(20, 16);
			this.lblTitle.Name                 = "lblTitle";
			this.lblTitle.Text                 = "Audit Logs";

			// ── Separator ─────────────────────────────────────────────────────
			this.pnlSeparator.BackColor = System.Drawing.Color.FromArgb(220, 225, 232);
			this.pnlSeparator.Location  = new System.Drawing.Point(20, 44);
			this.pnlSeparator.Name      = "pnlSeparator";
			this.pnlSeparator.Size      = new System.Drawing.Size(880, 1);

			// ── Filter Group ──────────────────────────────────────────────────
			this.grpFilter.Text     = "Filter";
			this.grpFilter.Location = new System.Drawing.Point(20, 55);
			this.grpFilter.Name     = "grpFilter";
			this.grpFilter.Size     = new System.Drawing.Size(880, 80);

			this.grpFilter.Anchor   = System.Windows.Forms.AnchorStyles.Top
			                        | System.Windows.Forms.AnchorStyles.Left
			                        | System.Windows.Forms.AnchorStyles.Right;
			this.grpFilter.Controls.Add(this.lblUser);
			this.grpFilter.Controls.Add(this.txtFilterUsername);
			this.grpFilter.Controls.Add(this.lblFrom);
			this.grpFilter.Controls.Add(this.deFrom);
			this.grpFilter.Controls.Add(this.lblTo);
			this.grpFilter.Controls.Add(this.deTo);
			this.grpFilter.Controls.Add(this.btnFilter);
			this.grpFilter.Controls.Add(this.btnClear);
			this.grpFilter.Controls.Add(this.btnRefresh);

			// lblUser
			this.lblUser.Location = new System.Drawing.Point(10, 30);
			this.lblUser.Text     = "Username";
			this.lblUser.Name     = "lblUser";

			// txtFilterUsername
			this.txtFilterUsername.Location = new System.Drawing.Point(10, 48);
			this.txtFilterUsername.Name     = "txtFilterUsername";
			this.txtFilterUsername.Size     = new System.Drawing.Size(160, 22);
			this.txtFilterUsername.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.txtFilterUsername.Properties.Appearance.Options.UseFont = true;
			this.txtFilterUsername.Properties.NullText = "All users\u2026";

			// lblFrom
			this.lblFrom.Location = new System.Drawing.Point(186, 30);
			this.lblFrom.Text     = "From";
			this.lblFrom.Name     = "lblFrom";

			// deFrom
			this.deFrom.Location = new System.Drawing.Point(186, 48);
			this.deFrom.Name     = "deFrom";
			this.deFrom.Size     = new System.Drawing.Size(130, 22);
			this.deFrom.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.deFrom.Properties.Appearance.Options.UseFont = true;
			this.deFrom.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
			this.deFrom.Properties.DisplayFormat.FormatType   = DevExpress.Utils.FormatType.DateTime;
			this.deFrom.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
			this.deFrom.Properties.CalendarView  = DevExpress.XtraEditors.Repository.CalendarView.Classic;
			this.deFrom.Properties.NullText = "dd/mm/yyyy";

			// lblTo
			this.lblTo.Location = new System.Drawing.Point(330, 30);
			this.lblTo.Text     = "To";
			this.lblTo.Name     = "lblTo";

			// deTo
			this.deTo.Location = new System.Drawing.Point(330, 48);
			this.deTo.Name     = "deTo";
			this.deTo.Size     = new System.Drawing.Size(130, 22);
			this.deTo.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.deTo.Properties.Appearance.Options.UseFont = true;
			this.deTo.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
			this.deTo.Properties.DisplayFormat.FormatType   = DevExpress.Utils.FormatType.DateTime;
			this.deTo.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
			this.deTo.Properties.CalendarView  = DevExpress.XtraEditors.Repository.CalendarView.Classic;
			this.deTo.Properties.NullText = "dd/mm/yyyy";

			// btnFilter
			this.btnFilter.Appearance.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
			this.btnFilter.Appearance.Options.UseBackColor = true;
			this.btnFilter.Appearance.ForeColor = System.Drawing.Color.White;
			this.btnFilter.Appearance.Options.UseForeColor = true;
			this.btnFilter.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			this.btnFilter.Appearance.Options.UseFont = true;
			this.btnFilter.LookAndFeel.UseDefaultLookAndFeel = false;
			this.btnFilter.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
			this.btnFilter.Location = new System.Drawing.Point(478, 44);
			this.btnFilter.Name     = "btnFilter";
			this.btnFilter.Size     = new System.Drawing.Size(90, 28);
			this.btnFilter.Text     = "Filter";
			this.btnFilter.Click   += new System.EventHandler(this.BtnFilter_Click);

			// btnClear
			this.btnClear.Location = new System.Drawing.Point(576, 44);
			this.btnClear.Name     = "btnClear";
			this.btnClear.Size     = new System.Drawing.Size(80, 28);
			this.btnClear.Text     = "Clear";
			this.btnClear.Click   += new System.EventHandler(this.BtnClear_Click);

			// btnRefresh
			this.btnRefresh.Location = new System.Drawing.Point(664, 44);
			this.btnRefresh.Name     = "btnRefresh";
			this.btnRefresh.Size     = new System.Drawing.Size(90, 28);
			this.btnRefresh.Text     = "Refresh";
			this.btnRefresh.Click   += new System.EventHandler(this.BtnRefresh_Click);

			// ── Export panel ──────────────────────────────────────────────────
			this.pnlExport.Location = new System.Drawing.Point(20, 140);
			this.pnlExport.Size     = new System.Drawing.Size(880, 40);
			this.pnlExport.Name     = "pnlExport";
			this.pnlExport.Anchor   = System.Windows.Forms.AnchorStyles.Top
			                        | System.Windows.Forms.AnchorStyles.Left
			                        | System.Windows.Forms.AnchorStyles.Right;
			this.pnlExport.Controls.Add(this.btnExportCsv);
			this.pnlExport.Controls.Add(this.btnPrint);

			// btnExportCsv
			this.btnExportCsv.Appearance.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
			this.btnExportCsv.Appearance.Options.UseBackColor = true;
			this.btnExportCsv.Appearance.ForeColor = System.Drawing.Color.White;
			this.btnExportCsv.Appearance.Options.UseForeColor = true;
			this.btnExportCsv.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			this.btnExportCsv.Appearance.Options.UseFont = true;
			this.btnExportCsv.LookAndFeel.UseDefaultLookAndFeel = false;
			this.btnExportCsv.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
			this.btnExportCsv.Location = new System.Drawing.Point(0, 5);
			this.btnExportCsv.Name     = "btnExportCsv";
			this.btnExportCsv.Size     = new System.Drawing.Size(130, 30);
			this.btnExportCsv.Text     = "Export Excel (CSV)";
			this.btnExportCsv.Click   += new System.EventHandler(this.BtnExportCsv_Click);

			// btnPrint
			this.btnPrint.Appearance.BackColor = System.Drawing.Color.FromArgb(25, 118, 210);
			this.btnPrint.Appearance.Options.UseBackColor = true;
			this.btnPrint.Appearance.ForeColor = System.Drawing.Color.White;
			this.btnPrint.Appearance.Options.UseForeColor = true;
			this.btnPrint.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			this.btnPrint.Appearance.Options.UseFont = true;
			this.btnPrint.LookAndFeel.UseDefaultLookAndFeel = false;
			this.btnPrint.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
			this.btnPrint.Location = new System.Drawing.Point(138, 5);
			this.btnPrint.Name     = "btnPrint";
			this.btnPrint.Size     = new System.Drawing.Size(100, 30);
			this.btnPrint.Text     = "Imprimer / PDF";
			this.btnPrint.Click   += new System.EventHandler(this.BtnPrint_Click);

			// ── DataGridView ───────────────────────────────────────────────────
			this.gridAudit.CellFormatting       += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.gridAudit_CellFormatting);
			this.gridAudit.AllowUserToAddRows    = false;
			this.gridAudit.AllowUserToDeleteRows = false;
			this.gridAudit.ReadOnly              = true;
			this.gridAudit.MultiSelect           = false;
			this.gridAudit.AutoSizeColumnsMode   = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.gridAudit.SelectionMode         = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.gridAudit.RowHeadersVisible     = false;
			this.gridAudit.Location = new System.Drawing.Point(20, 188);
			this.gridAudit.Name     = "gridAudit";
			this.gridAudit.Size     = new System.Drawing.Size(880, 330);
			this.gridAudit.Anchor   = System.Windows.Forms.AnchorStyles.Top
			                        | System.Windows.Forms.AnchorStyles.Bottom
			                        | System.Windows.Forms.AnchorStyles.Left
			                        | System.Windows.Forms.AnchorStyles.Right;

			// ── Form ──────────────────────────────────────────────────────────
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize          = new System.Drawing.Size(920, 540);
			this.MinimumSize         = new System.Drawing.Size(920, 540);
			this.Name                = "AuditLogsForm";
			this.Text                = "Audit Logs";
			this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Load               += new System.EventHandler(this.AuditLogsForm_Load);

			this.Controls.Add(this.lblTitle);
			this.Controls.Add(this.pnlSeparator);
			this.Controls.Add(this.grpFilter);
			this.Controls.Add(this.pnlExport);
			this.Controls.Add(this.gridAudit);

			((System.ComponentModel.ISupportInitialize)(this.grpFilter)).EndInit();
			this.grpFilter.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.txtFilterUsername.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.deFrom.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.deTo.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.gridAudit)).EndInit();
			this.ResumeLayout(false);
		}

		#endregion

		private DevExpress.XtraEditors.LabelControl    lblTitle;
		private System.Windows.Forms.Panel             pnlSeparator;
		private DevExpress.XtraEditors.GroupControl    grpFilter;
		private DevExpress.XtraEditors.LabelControl    lblUser;
		private DevExpress.XtraEditors.TextEdit        txtFilterUsername;
		private DevExpress.XtraEditors.LabelControl    lblFrom;
		private DevExpress.XtraEditors.DateEdit        deFrom;
		private DevExpress.XtraEditors.LabelControl    lblTo;
		private DevExpress.XtraEditors.DateEdit        deTo;
		private DevExpress.XtraEditors.SimpleButton    btnFilter;
		private DevExpress.XtraEditors.SimpleButton    btnClear;
		private DevExpress.XtraEditors.SimpleButton    btnRefresh;
		private System.Windows.Forms.DataGridView      gridAudit;
		private System.Windows.Forms.Panel             pnlExport;
		private DevExpress.XtraEditors.SimpleButton    btnExportCsv;
		private DevExpress.XtraEditors.SimpleButton    btnPrint;
	}
}
