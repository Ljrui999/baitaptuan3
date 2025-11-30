using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace baitaptuan3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e) { }
        private void txtLastName_TextChanged(object sender, EventArgs e) { }
        private void txtFirstName_TextChanged(object sender, EventArgs e) { }
        private void txtPhone_TextChanged(object sender, EventArgs e) { }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtLastName.Text) || string.IsNullOrEmpty(txtFirstName.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ và Tên!", "Thông báo");
                return;
            }

            ListViewItem item = new ListViewItem(txtLastName.Text);

            item.SubItems.Add(txtFirstName.Text);
            item.SubItems.Add(txtPhone.Text);

            lsvNhanVien.Items.Add(item);

            txtLastName.Text = "";
            txtFirstName.Text = "";
            txtPhone.Text = "";

            txtLastName.Focus();
        }

        private void lsvNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvNhanVien.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lsvNhanVien.SelectedItems[0];

                txtLastName.Text = selectedItem.Text;            
                txtFirstName.Text = selectedItem.SubItems[1].Text; 
                txtPhone.Text = selectedItem.SubItems[2].Text; 
            }
        }
    }
}