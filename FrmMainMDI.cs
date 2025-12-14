using System;
using System.Windows.Forms;

namespace LMSCanhan
{
    public partial class FrmMainMDI : Form
    {
        public FrmMainMDI()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            TaoMenuBaiTap();
            SetMDIBackgroundImage(Properties.Resources.BgMain);
        }
        private void SetMDIBackgroundImage(Image img)
        {
            foreach (Control ctl in this.Controls)
            {
                if (ctl is MdiClient mdi)
                {
                    mdi.BackgroundImage = img;
                    mdi.BackgroundImageLayout = ImageLayout.Stretch;
                    mdi.BackColor = Color.WhiteSmoke;
                    break;
                }
            }
        }
        private void TaoMenuBaiTap()
        {
            var mnuBaiTap = new ToolStripMenuItem("Bài tập trên lớp");

            // ===== BÀI 1 → TREEVIEW TUẦN 1 =====
            mnuBaiTap.DropDownItems.Add(
                "Bài 1 – Xử lý cơ bản",
                null,
                MoTreeViewTuan1
            );

            // ===== CÁC BÀI KHÁC (GIỮ NGUYÊN) =====
            mnuBaiTap.DropDownItems.Add(
                "Bài 2 – List / GridView",
                null,
                MoBaiTuan2
            );
            mnuBaiTap.DropDownItems.Add(
                "Bài 3 – Quản lý dữ liệu",
                null,
                MoBaiTuan3
            );
            mnuBaiTap.DropDownItems.Add(
                "Bài 4 – Tìm kiếm & lọc",
                null,
                MoBaiTuan4
            );
            mnuBaiTap.DropDownItems.Add(
                "Bài 5 – API",
                null,
                MoBaiTuan5
            );

            //menuStrip1.Items.Add(mnuBaiTap);
        }

        // ===== MỞ TREEVIEW =====
        private void MoTreeViewTuan1(object sender, EventArgs e)
        {
            // Không mở trùng
            foreach (Form f in this.MdiChildren)
            {
                if (f is FrmTuan1_TreeView)
                {
                    f.Activate();
                    return;
                }
            }

            FrmTuan1_TreeView frm = new FrmTuan1_TreeView();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }
        private void MoBaiTuan2(object sender, EventArgs e)
        {
            // 1. Mở form login
            FormLogin login = new FormLogin();
            login.StartPosition = FormStartPosition.CenterScreen;
            login.ShowDialog();

            // 2. Nếu login không thành công → dừng
            if (!login.IsLoginSuccess)
                return;

            // 3. Mở Form Đăng ký sản phẩm
            FormDangKySanPham frmDK = new FormDangKySanPham();
            frmDK.MdiParent = this;
            frmDK.WindowState = FormWindowState.Maximized;
            frmDK.Show();

            // 4. Mở Form Quản lý sản phẩm
            FormQuanLySanPham frmQL = new FormQuanLySanPham();
            frmQL.MdiParent = this;
            frmQL.WindowState = FormWindowState.Maximized;
            frmQL.Show();
        }
        private string currentUser = "Guest";

        private void MoBaiTuan3(object sender, EventArgs e)
        {
            // 1. Login trước
            LoginForm login = new LoginForm();
            login.StartPosition = FormStartPosition.CenterScreen;
            login.ShowDialog();

            if (!login.IsLoginSuccess)
                return;

            currentUser = login.Username;

            // 2. Mở các form Tuần 3 trong MDI
            OpenTuan3Form(typeof(EmployeeForm));
            OpenTuan3Form(typeof(ProductForm));
            OpenTuan3Form(typeof(InvoiceForm));
        }
        private void OpenTuan3Form(Type formType)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.GetType() == formType)
                {
                    f.BringToFront();
                    return;
                }
            }

            Form child;
            try
            {
                // ưu tiên constructor (string username)
                child = (Form)Activator.CreateInstance(formType, currentUser);
            }
            catch
            {
                child = (Form)Activator.CreateInstance(formType);
            }

            child.MdiParent = this;
            child.WindowState = FormWindowState.Maximized;
            child.Show();
        }
        private void MoBaiTuan4(object sender, EventArgs e)
        {
            // KHÔNG MDI – giữ cấu trúc cũ
            foreach (Form f in Application.OpenForms)
            {
                if (f is FormMenu)
                {
                    f.Activate();
                    return;
                }
            }

            var menuT4 = new FormMenu();
            menuT4.StartPosition = FormStartPosition.CenterScreen;
            menuT4.Show();
        }
        private void MoBaiTuan5(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f is FrmTuan5_TreeView)
                {
                    f.Activate();
                    return;
                }
            }

            FrmTuan5_TreeView frm = new FrmTuan5_TreeView();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }
        private void MoAboutForm(object sender, EventArgs e)
        {
            // Không mở trùng
            foreach (Form f in this.MdiChildren)
            {
                if (f is AboutForm)
                {
                    f.Activate();
                    return;
                }
            }

            AboutForm about = new AboutForm();
            about.MdiParent = this;
            about.WindowState = FormWindowState.Maximized;
            about.Show();
        }
    }
}
