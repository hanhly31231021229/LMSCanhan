namespace LMSCanhan
{
    partial class FormUser
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblAlert;
        private Label lblLastCheck;
        private Label lblAlertTime;

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblAlert = new Label();
            lblLastCheck = new Label();
            lblAlertTime = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(128, 255, 255);
            lblTitle.Location = new Point(68, 56);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(746, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HỆ THỐNG CẢNH BÁO NHIỆT ĐỘ HÀ NỘI";
            // 
            // lblAlert
            // 
            lblAlert.BackColor = Color.Teal;
            lblAlert.BorderStyle = BorderStyle.Fixed3D;
            lblAlert.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblAlert.ForeColor = Color.White;
            lblAlert.Location = new Point(128, 148);
            lblAlert.Name = "lblAlert";
            lblAlert.Padding = new Padding(10);
            lblAlert.Size = new Size(606, 270);
            lblAlert.TabIndex = 1;
            lblAlert.Text = "Đang chờ dữ liệu ";
            lblAlert.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLastCheck
            // 
            lblLastCheck.AutoSize = true;
            lblLastCheck.Font = new Font("Segoe UI", 9F);
            lblLastCheck.ForeColor = Color.FromArgb(100, 100, 130);
            lblLastCheck.Location = new Point(68, 516);
            lblLastCheck.Name = "lblLastCheck";
            lblLastCheck.Size = new Size(147, 20);
            lblLastCheck.TabIndex = 3;
            lblLastCheck.Text = "Lần kiểm tra cuối: ---";
            // 
            // lblAlertTime
            // 
            lblAlertTime.AutoSize = true;
            lblAlertTime.Font = new Font("Segoe UI", 10F);
            lblAlertTime.ForeColor = Color.White;
            lblAlertTime.Location = new Point(68, 467);
            lblAlertTime.Name = "lblAlertTime";
            lblAlertTime.Size = new Size(187, 23);
            lblAlertTime.TabIndex = 2;
            lblAlertTime.Text = "Thời gian cảnh báo: ---";
            // 
            // FormUser
            // 
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(872, 619);
            Controls.Add(lblTitle);
            Controls.Add(lblAlert);
            Controls.Add(lblAlertTime);
            Controls.Add(lblLastCheck);
            ForeColor = SystemColors.GrayText;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormUser";
            Text = "App User - Cảnh báo Thời tiết";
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