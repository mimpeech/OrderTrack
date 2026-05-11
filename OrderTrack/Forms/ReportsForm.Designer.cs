namespace OrderTrack.Forms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewReports;
        private System.Windows.Forms.Button btnRefresh;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            dataGridViewReports = new System.Windows.Forms.DataGridView();
            btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(dataGridViewReports)).BeginInit();
            SuspendLayout();
            btnRefresh.Text = "Обновить"; btnRefresh.Left = 12; btnRefresh.Top = 12; btnRefresh.Click += new System.EventHandler(btnRefresh_Click);
            dataGridViewReports.Left = 12; dataGridViewReports.Top = 48; dataGridViewReports.Width = 1140; dataGridViewReports.Height = 530;
            ClientSize = new System.Drawing.Size(1164, 590);
            Text = "Отчеты (v_manager_stats)"; StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Controls.AddRange(new System.Windows.Forms.Control[] { btnRefresh, dataGridViewReports });
            ((System.ComponentModel.ISupportInitialize)(dataGridViewReports)).EndInit();
            ResumeLayout(false);
        }
    }
}
