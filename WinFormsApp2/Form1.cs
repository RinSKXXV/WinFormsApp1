namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LVsp.FullRowSelect = true;
            LVsp.MultiSelect = false;
            LVsp.SelectedIndexChanged += LVsp_SelectedIndexChanged;
        }

        private void LVsp_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LVsp.SelectedItems.Count > 0)
            {
                ListViewItem item = LVsp.SelectedItems[0];
                txtHo.Text = item.SubItems[0].Text;
                txtTen.Text = item.SubItems[1].Text;
                txtSDT.Text = item.SubItems[2].Text;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (LVsp.SelectedItems.Count > 0)
            {
                ListViewItem item = LVsp.SelectedItems[0];
                item.SubItems[0].Text = txtHo.Text;
                item.SubItems[1].Text = txtTen.Text;
                item.SubItems[2].Text = txtSDT.Text;
                MessageBox.Show("Sửa thông tin thành công!");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn thông tin cần sửa!");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (LVsp.SelectedItems.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );
                if (result == DialogResult.Yes)
                {
                    LVsp.Items.Remove(LVsp.SelectedItems[0]);
                    txtHo.Clear();
                    txtTen.Clear();
                    txtSDT.Clear();
                    MessageBox.Show("Xóa thông tin thành công!");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn thông tin cần xóa!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ListViewItem item = new ListViewItem(txtHo.Text);
            item.SubItems.Add(txtTen.Text);
            item.SubItems.Add(txtSDT.Text);
            LVsp.Items.Add(item);
        }
    }
}
