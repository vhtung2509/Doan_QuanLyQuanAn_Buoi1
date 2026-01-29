using QLQA.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLQA.Forms
{
    public partial class frmDanhMucMon : Form
    {
        QLQADbContext context = new QLQADbContext();
        bool xulyThem = false;
        int id;

        //Hàm bật tắt các nút
        private void BatTatChucNangTool(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenDanhMucMon.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        public frmDanhMucMon()
        {
            InitializeComponent();
        }

        private void frmDanhMucMon_Load(object sender, EventArgs e)
        {
            List<DanhMucMon> ldm = new List<DanhMucMon>();
            ldm = context.DanhMucMon.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = ldm;

            txtTenDanhMucMon.DataBindings.Clear();
            txtTenDanhMucMon.DataBindings.Add("Text", bindingSource, "TenDanhMuc", false, DataSourceUpdateMode.Never);

            dataGridView.DataSource = bindingSource;

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xulyThem = true;
            BatTatChucNangTool(true);
            txtTenDanhMucMon.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xulyThem = false;
            BatTatChucNangTool(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa danh mục món này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                DanhMucMon ldm = context.DanhMucMon.Find(id);
                if(ldm != null)
                {
                    context.DanhMucMon.Remove(ldm);
                }
                context.SaveChanges();

                frmDanhMucMon_Load(sender, e);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtTenDanhMucMon.Text))
                MessageBox.Show("Vui lòng nhập danh mục món!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if(xulyThem)
                {
                    DanhMucMon ldm = new DanhMucMon();
                    ldm.TenDanhMuc = txtTenDanhMucMon.Text;
                    context.DanhMucMon.Add(ldm);
                    context.SaveChanges();
                }
                else
                {
                    DanhMucMon ldm = context.DanhMucMon.Find(id);
                    if(ldm != null)
                    {
                        ldm.TenDanhMuc = txtTenDanhMucMon.Text;
                        context.DanhMucMon.Update(ldm);
                    }
                    context.SaveChanges();
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmDanhMucMon_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}