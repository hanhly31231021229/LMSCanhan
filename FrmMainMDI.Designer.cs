namespace LMSCanhan
{
    partial class FrmMainMDI
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblUser;
        private System.Windows.Forms.ToolStripStatusLabel lblTime;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuBaiTap;
        private System.Windows.Forms.ToolStripMenuItem mnuTuan1;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.timer = new System.Windows.Forms.Timer(this.components);

            // ===== FORM =====
            this.IsMdiContainer = true;
            this.Text = "🎓 LMS Cá Nhân – Bài tập thực hành";
            this.WindowState = FormWindowState.Maximized;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.WhiteSmoke;

            // ===== MENU STRIP =====
            this.menuStrip.BackColor = System.Drawing.Color.FromArgb(33, 150, 243);
            this.menuStrip.ForeColor = System.Drawing.Color.White;
            this.menuStrip.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);

            var mnuHeThong = new ToolStripMenuItem("Hệ thống");
            mnuHeThong.ForeColor = System.Drawing.Color.White;
            mnuHeThong.DropDownItems.Add("🏠 Trang chủ", null, MoAboutForm);
            mnuHeThong.DropDownItems.Add("❌ Thoát", null, (s, e) => this.Close());

            var mnuBaiTap = new ToolStripMenuItem("Bài tập trên lớp");
            mnuBaiTap.ForeColor = System.Drawing.Color.White;
            mnuBaiTap.DropDownItems.Add("📁 Bài 1 – Xử lý cơ bản", null, MoTreeViewTuan1);
            mnuBaiTap.DropDownItems.Add("📊 Bài 2 – List / GridView", null, MoBaiTuan2);
            mnuBaiTap.DropDownItems.Add("🗂️ Bài 3 – Quản lý dữ liệu", null, MoBaiTuan3);
            mnuBaiTap.DropDownItems.Add("🔍 Bài 4 – Tìm kiếm & lọc", null, MoBaiTuan4);
            mnuBaiTap.DropDownItems.Add("🌐 Bài 5 – API", null, MoBaiTuan5);

            var mnuLMS = new ToolStripMenuItem("Tự học LMS");
            mnuLMS.ForeColor = System.Drawing.Color.White;
            mnuLMS.DropDownItems.Add("🗄️ CSDL nâng cao", null, MoBaiTuan4);
            mnuLMS.DropDownItems.Add("🔗 API nâng cao", null, MoBaiTuan5);

            this.menuStrip.Items.AddRange(new ToolStripItem[]
            {
        mnuHeThong,
        mnuBaiTap,
        mnuLMS
            });

            // ===== TOOL STRIP =====
            this.toolStrip.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            this.toolStrip.RenderMode = ToolStripRenderMode.System;

            this.toolStrip.Items.Add(new ToolStripButton("Trang chủ", null, MoAboutForm));
            this.toolStrip.Items.Add(new ToolStripSeparator());
            this.toolStrip.Items.Add(new ToolStripButton("Bài 1", null, MoTreeViewTuan1));
            this.toolStrip.Items.Add(new ToolStripButton("Bài 5", null, MoBaiTuan5));

            // ===== STATUS STRIP =====
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.statusStrip.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.lblUser.Text = "👤 User: Sinh viên";
            this.lblUser.ForeColor = System.Drawing.Color.White;

            this.lblTime.ForeColor = System.Drawing.Color.White;
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.statusStrip.Items.Add(this.lblUser);
            this.statusStrip.Items.Add(new ToolStripStatusLabel { Spring = true });
            this.statusStrip.Items.Add(this.lblTime);

            // ===== TIMER =====
            this.timer.Interval = 1000;
            this.timer.Tick += (s, e) =>
            {
                lblTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            };
            this.timer.Start();

            // ===== ADD CONTROLS =====
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.toolStrip);
            this.Controls.Add(this.statusStrip);
            this.MainMenuStrip = this.menuStrip;
            //this.components = new System.ComponentModel.Container();
            //this.menuStrip = new System.Windows.Forms.MenuStrip();
            //this.toolStrip = new System.Windows.Forms.ToolStrip();
            //this.statusStrip = new System.Windows.Forms.StatusStrip();
            //this.lblUser = new System.Windows.Forms.ToolStripStatusLabel();
            //this.lblTime = new System.Windows.Forms.ToolStripStatusLabel();
            //this.timer = new System.Windows.Forms.Timer(this.components);

            //// ===== Form =====
            //this.IsMdiContainer = true;
            //this.Text = "ỨNG DỤNG QUẢN LÝ – BÀI TẬP LMS";
            //this.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            //// ===== MenuStrip =====
            //var mnuHeThong = new System.Windows.Forms.ToolStripMenuItem("Hệ thống");
            //mnuHeThong.DropDownItems.Add("Trang chủ", null, MoAboutForm);
            //mnuHeThong.DropDownItems.Add("Thoát", null, (s, e) => this.Close());

            //var mnuBaiTap = new System.Windows.Forms.ToolStripMenuItem("Bài tập trên lớp");
            //mnuBaiTap.DropDownItems.Add("Bài 1 – Xử lý cơ bản", null, MoTreeViewTuan1);
            //mnuBaiTap.DropDownItems.Add("Bài 2 – List / GridView", null, MoBaiTuan2);
            //mnuBaiTap.DropDownItems.Add("Bài 3 – Quản lý dữ liệu", null, MoBaiTuan3);
            //mnuBaiTap.DropDownItems.Add("Bài 4 – Tìm kiếm & lọc", null, MoBaiTuan4);
            //mnuBaiTap.DropDownItems.Add("Bài 5 – API", null, MoBaiTuan5);

            //var mnuLMS = new System.Windows.Forms.ToolStripMenuItem("Tự học LMS");
            //mnuLMS.DropDownItems.Add("CSDL nâng cao", null, MoBaiTuan4);
            //mnuLMS.DropDownItems.Add("API nâng cao", null, MoBaiTuan5);

            //this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
            //{
            //    mnuHeThong, mnuBaiTap, mnuLMS, 
            //});


            //// ===== StatusStrip =====
            //this.lblUser.Text = "User: Sinh viên";
            //this.statusStrip.Items.Add(this.lblUser);
            //this.statusStrip.Items.Add(new System.Windows.Forms.ToolStripStatusLabel { Spring = true });
            //this.statusStrip.Items.Add(this.lblTime);

            //// ===== Timer =====
            //this.timer.Interval = 1000;
            //this.timer.Tick += (s, e) =>
            //{
            //    lblTime.Text = System.DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            //};
            //this.timer.Start();

            //// ===== Add controls =====
            //this.Controls.Add(this.menuStrip);
            //this.Controls.Add(this.toolStrip);
            //this.Controls.Add(this.statusStrip);
            //this.MainMenuStrip = this.menuStrip;


        }

        #endregion
    }
}
