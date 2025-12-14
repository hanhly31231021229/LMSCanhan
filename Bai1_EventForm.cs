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
    public partial class Bai1_EventForm : Form
    {
        public Bai1_EventForm()
        {
            InitializeComponent();
            btnHienThi.Click += BtnHienThi_Click;
            btnThoat.Click += BtnThoat_Click;
            this.KeyPreview = true;
            this.KeyDown += Bai1_EventForm_KeyDown;
            this.MouseClick += Bai1_EventForm_MouseClick;
            this.Load += Bai1_EventForm_Load;
        }
        private void Bai1_EventForm_Load(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Bạn có muốn mở ứng dụng không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
            {
                Close();
            }
        }

        private void BtnHienThi_Click(object sender, EventArgs e)
        {
            MessageBox.Show(txtNoiDung.Text, "Nội dung TextBox");
        }

        private void Bai1_EventForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode == Keys.H)
                txtNoiDung.Text = "Xin chào Khoa CNTTKD";
        }

        private void Bai1_EventForm_MouseClick(object sender, MouseEventArgs e)
        {
            MessageBox.Show($"Bạn vừa nhấp chuột {e.Button}!");
        }

        private void BtnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void txtNoiDung_TextChanged(object sender, EventArgs e)
        {

        }
    
    }
}
