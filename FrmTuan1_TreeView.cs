using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LMSCanhan
{
    public partial class FrmTuan1_TreeView : Form
    {
        public FrmTuan1_TreeView()
        {
            InitializeComponent();
            LoadTree();
            treeView1.NodeMouseDoubleClick += TreeView1_NodeMouseDoubleClick;
        }
        private void LoadTree()
        {
            TreeNode root = new TreeNode("Tuần 1");

            root.Nodes.Add(new TreeNode("Bài 1 – Sự kiện") { Tag = 1 });
            root.Nodes.Add(new TreeNode("Bài 2 – Máy tính") { Tag = 2 });
            root.Nodes.Add(new TreeNode("Bài 3 – USCLN & BSCNN") { Tag = 3 });

            treeView1.Nodes.Add(root);
            treeView1.ExpandAll();
        }

        private void TreeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            Form f = e.Node.Tag switch
            {
                1 => new Bai1_EventForm(),
                2 => new Bai2_CalculatorForm(),
                3 => new Bai3_USCLN_BSCNNForm(),
                _ => null
            };

            if (f != null)
            {
                f.MdiParent = this.MdiParent;
                f.Show();
            }
        }
    }
}
