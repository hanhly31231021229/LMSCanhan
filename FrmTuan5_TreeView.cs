using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LMSCanhan
{
    public partial class FrmTuan5_TreeView : Form
    {
        public FrmTuan5_TreeView()
        {
            InitializeComponent();
            TaoTree();
        }

        private void TaoTree()
        {
            treeView1.Nodes.Clear();

            TreeNode root = new TreeNode("Bài 5 – LMS Cá nhân");

            root.Nodes.Add(new TreeNode("Bài 5.1 – API Thời tiết") { Name = "B51" });
            root.Nodes.Add(new TreeNode("Bài 5.2 – YouTube + SQLite") { Name = "B52" });
            root.Nodes.Add(new TreeNode("Bài 5.3 – Admin / User (Realtime)") { Name = "B53" });

            treeView1.Nodes.Add(root);
            root.Expand();

            treeView1.NodeMouseDoubleClick += TreeView1_NodeMouseDoubleClick;
        }

        private void TreeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            Form mdi = this.MdiParent;
            if (mdi == null) return;

            switch (e.Node.Name)
            {
                case "B51":
                    OpenForm(mdi, new B1());
                    break;

                case "B52":
                    OpenForm(mdi, new MainForm());
                    break;

                case "B53":
                    OpenAdminUser(mdi);
                    break;
            }
        }

        private void OpenForm(Form mdi, Form f)
        {
            f.MdiParent = mdi;
            f.WindowState = FormWindowState.Maximized;
            f.Show();
        }

        private void OpenAdminUser(Form mdi)
        {
            Admin admin = new Admin();
            FormUser user = new FormUser();

            admin.MdiParent = mdi;
            user.MdiParent = mdi;

            admin.WindowState = FormWindowState.Normal;
            user.WindowState = FormWindowState.Normal;

            admin.Show();
            user.Show();
        }
    }
}