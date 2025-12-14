namespace LMSCanhan
{
    partial class Admin
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblTempLabel;
        private Label lblTemp;
        private Label lblStatus;

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblTempLabel = new Label();
            lblTemp = new Label();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(120, 69);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(462, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CẬP NHẬT NHIỆT ĐỘ HÀ NỘI (ADMIN)";
            // 
            // lblTempLabel
            // 
            lblTempLabel.AutoSize = true;
            lblTempLabel.Font = new Font("Segoe UI", 12F);
            lblTempLabel.ForeColor = Color.White;
            lblTempLabel.Location = new Point(100, 156);
            lblTempLabel.Name = "lblTempLabel";
            lblTempLabel.Size = new Size(162, 28);
            lblTempLabel.TabIndex = 1;
            lblTempLabel.Text = "Nhiệt độ hiện tại:";
            // 
            // lblTemp
            // 
            lblTemp.AutoSize = true;
            lblTemp.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblTemp.ForeColor = Color.DarkSlateGray;
            lblTemp.Location = new Point(403, 126);
            lblTemp.Name = "lblTemp";
            lblTemp.Size = new Size(96, 72);
            lblTemp.TabIndex = 2;
            lblTemp.Text = "---";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(100, 221);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(96, 23);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Khởi động...";
            // 
            // Admin
            // 
            BackColor = Color.CadetBlue;
            ClientSize = new Size(741, 301);
            Controls.Add(lblTitle);
            Controls.Add(lblTempLabel);
            Controls.Add(lblTemp);
            Controls.Add(lblStatus);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Admin";
            Text = "App Admin - Cập nhật Hà Nội";
            ResumeLayout(false);
            PerformLayout();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}