namespace LMSCanhan
{
    partial class B1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlMain = new Panel();
            lblTitle = new Label();
            cmbCity = new ComboBox();
            lblLat = new Label();
            txtLat = new TextBox();
            lblLon = new Label();
            txtLon = new TextBox();
            btnUpdate = new Button();
            picWeather = new PictureBox();
            lblTemp = new Label();
            lblWind = new Label();
            lblTime = new Label();
            fadeTimer = new System.Windows.Forms.Timer(components);
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picWeather).BeginInit();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.White;
            pnlMain.BorderStyle = BorderStyle.FixedSingle;
            pnlMain.Controls.Add(lblTitle);
            pnlMain.Controls.Add(cmbCity);
            pnlMain.Controls.Add(lblLat);
            pnlMain.Controls.Add(txtLat);
            pnlMain.Controls.Add(lblLon);
            pnlMain.Controls.Add(txtLon);
            pnlMain.Controls.Add(btnUpdate);
            pnlMain.Controls.Add(picWeather);
            pnlMain.Controls.Add(lblTemp);
            pnlMain.Controls.Add(lblWind);
            pnlMain.Controls.Add(lblTime);
            pnlMain.Location = new Point(40, 20);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(440, 500);
            pnlMain.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(50, 80, 180);
            lblTitle.Location = new Point(72, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(301, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Dự báo thời tiết hôm nay";
            // 
            // cmbCity
            // 
            cmbCity.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCity.Font = new Font("Segoe UI", 11F);
            cmbCity.FormattingEnabled = true;
            cmbCity.Items.AddRange(new object[] { "TP. Hồ Chí Minh", "Hà Nội", "Đà Nẵng", "Khác" });
            cmbCity.Location = new Point(40, 65);
            cmbCity.Name = "cmbCity";
            cmbCity.Size = new Size(360, 33);
            cmbCity.TabIndex = 1;
            cmbCity.SelectedIndexChanged += cmbCity_SelectedIndexChanged;
            // 
            // lblLat
            // 
            lblLat.AutoSize = true;
            lblLat.Location = new Point(40, 115);
            lblLat.Name = "lblLat";
            lblLat.Size = new Size(54, 23);
            lblLat.TabIndex = 2;
            lblLat.Text = "Vĩ độ:";
            // 
            // txtLat
            // 
            txtLat.Enabled = false;
            txtLat.Font = new Font("Segoe UI", 10F);
            txtLat.Location = new Point(95, 111);
            txtLat.Name = "txtLat";
            txtLat.Size = new Size(102, 30);
            txtLat.TabIndex = 3;
            // 
            // lblLon
            // 
            lblLon.AutoSize = true;
            lblLon.Location = new Point(219, 114);
            lblLon.Name = "lblLon";
            lblLon.Size = new Size(73, 23);
            lblLon.TabIndex = 4;
            lblLon.Text = "Kinh độ:";
            // 
            // txtLon
            // 
            txtLon.Enabled = false;
            txtLon.Font = new Font("Segoe UI", 10F);
            txtLon.Location = new Point(298, 111);
            txtLon.Name = "txtLon";
            txtLon.Size = new Size(102, 30);
            txtLon.TabIndex = 5;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(60, 120, 230);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(40, 155);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(360, 42);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "🔄 Cập nhật lại dữ liệu";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // picWeather
            // 
            picWeather.Location = new Point(155, 219);
            picWeather.Name = "picWeather";
            picWeather.Size = new Size(120, 120);
            picWeather.SizeMode = PictureBoxSizeMode.Zoom;
            picWeather.TabIndex = 7;
            picWeather.TabStop = false;
            // 
            // lblTemp
            // 
            lblTemp.AutoSize = true;
            lblTemp.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTemp.ForeColor = Color.FromArgb(30, 30, 30);
            lblTemp.Location = new Point(120, 360);
            lblTemp.Name = "lblTemp";
            lblTemp.Size = new Size(199, 37);
            lblTemp.TabIndex = 8;
            lblTemp.Text = "Nhiệt độ: -- °C";
            // 
            // lblWind
            // 
            lblWind.AutoSize = true;
            lblWind.Font = new Font("Segoe UI", 11F);
            lblWind.ForeColor = Color.FromArgb(70, 70, 70);
            lblWind.Location = new Point(95, 411);
            lblWind.Name = "lblWind";
            lblWind.Size = new Size(66, 25);
            lblWind.TabIndex = 9;
            lblWind.Text = "Gió: --";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 11F);
            lblTime.ForeColor = Color.FromArgb(70, 70, 70);
            lblTime.Location = new Point(95, 451);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(143, 25);
            lblTime.TabIndex = 10;
            lblTime.Text = "Cập nhật lúc: --";
            // 
            // fadeTimer
            // 
            fadeTimer.Interval = 20;
            fadeTimer.Tick += fadeTimer_Tick;
            // 
            // B1
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(240, 245, 255);
            ClientSize = new Size(520, 540);
            Controls.Add(pnlMain);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "B1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "API Thời tiết Việt Nam";
            Load += B1_Load;
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picWeather).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cmbCity;
        private System.Windows.Forms.Label lblLat;
        private System.Windows.Forms.TextBox txtLat;
        private System.Windows.Forms.Label lblLon;
        private System.Windows.Forms.TextBox txtLon;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.PictureBox picWeather;
        private System.Windows.Forms.Label lblTemp;
        private System.Windows.Forms.Label lblWind;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Timer fadeTimer;
    }
}