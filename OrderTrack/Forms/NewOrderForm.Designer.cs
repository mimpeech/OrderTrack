namespace OrderTrack.Forms
{
    partial class NewOrderForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cbClient;
        private System.Windows.Forms.ComboBox cbPayment;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnCreate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cbClient = new System.Windows.Forms.ComboBox();
            cbPayment = new System.Windows.Forms.ComboBox();
            txtAddress = new System.Windows.Forms.TextBox();
            txtNotes = new System.Windows.Forms.TextBox();
            btnCreate = new System.Windows.Forms.Button();
            SuspendLayout();
            cbClient.Left = 20; cbClient.Top = 20; cbClient.Width = 430;
            cbPayment.Left = 20; cbPayment.Top = 60; cbPayment.Width = 430;
            txtAddress.Left = 20; txtAddress.Top = 100; txtAddress.Width = 430;
            txtNotes.Left = 20; txtNotes.Top = 140; txtNotes.Width = 430; txtNotes.Height = 80; txtNotes.Multiline = true;
            btnCreate.Text = "Создать заказ"; btnCreate.Left = 20; btnCreate.Top = 235; btnCreate.Width = 430; btnCreate.Height = 35; btnCreate.Click += new System.EventHandler(btnCreate_Click);
            ClientSize = new System.Drawing.Size(470, 290);
            Controls.AddRange(new System.Windows.Forms.Control[] { cbClient, cbPayment, txtAddress, txtNotes, btnCreate });
            Text = "Новый заказ"; StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ResumeLayout(false);
        }
    }
}
