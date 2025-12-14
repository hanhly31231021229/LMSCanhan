using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LMSCanhan
{
    public partial class Bai3_USCLN_BSCNNForm : Form
    {
        public Bai3_USCLN_BSCNNForm()
        {
            InitializeComponent();
            btnTim.Click += BtnTim_Click;
            btnBoQua.Click += BtnBoQua_Click;
            btnThoat.Click += (s, e) => Close();

            txtA.KeyPress += Txt_KeyPress;
            txtB.KeyPress += Txt_KeyPress;
        }
        private void Txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số hoặc phím điều khiển (Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void BtnTim_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtA.Text, out int a) || !int.TryParse(txtB.Text, out int b))
            {
                MessageBox.Show("Vui lòng nhập hai số nguyên hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rdbUSCLN.Checked)
            {
                txtKetQua.Text = TinhUSCLN(a, b).ToString();
            }
            else if (rdbBSCNN.Checked)
            {
                txtKetQua.Text = TinhBSCNN(a, b).ToString();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn kiểu tính USCLN hoặc BSCNN!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnBoQua_Click(object sender, EventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtKetQua.Clear();
            rdbUSCLN.Checked = false;
            rdbBSCNN.Checked = false;
        }

        private void BtnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private int TinhUSCLN(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        private int TinhBSCNN(int a, int b)
        {
            int uscln = TinhUSCLN(a, b);
            return Math.Abs(a * b) / uscln;
        }
    }
}
