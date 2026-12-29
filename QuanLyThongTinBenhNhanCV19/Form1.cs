using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyThongTinBenhNhanCV19
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Load -= Form1_Load;
            Load += Form1_Load;
            dgvBenhNhan.CellClick -= dgvBenhNhan_CellClick;
            dgvBenhNhan.CellClick += dgvBenhNhan_CellClick;
            btnCapNhat.Click -= btnCapNhat_Click;
            btnCapNhat.Click += btnCapNhat_Click;
            TaoMenu();
        }


        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadTinhTrang();
            LoadLayNhiemTu();
            LoadDanhSachBenhNhan();
        }

        // Hiển thị tình trạng
        private void LoadTinhTrang()
        {
            using (var db = new Covid19Context())
            {
                cboTinhTrang.DisplayMember = "TenTT";
                cboTinhTrang.ValueMember = "MaTT";
                cboTinhTrang.DataSource = db.TinhTrangs.ToList();
            }
        }

        // Hiển thị danh sách bệnh nhân lây nhiễm
        private void LoadLayNhiemTu()
        {
            using (var db = new Covid19Context())
            {
                var ds = db.BenhNhans.Select(x => x.MaBN).ToList();
                ds.Insert(0, "");

                cboLayNhiemTu.DataSource = ds;
                cboLayNhiemTu.SelectedIndex = 0;
            }
        }

        // Tính F0, F1, F2...
        private int? TinhF(
            string maBN,
            Dictionary<string, BenhNhan> ds,
            Dictionary<string, int?> ketQua,
            HashSet<string> dangTinh)
        {
            if (!ds.ContainsKey(maBN))
                return null;

            if (ketQua.ContainsKey(maBN))
                return ketQua[maBN];

            if (!dangTinh.Add(maBN))
                return null;

            var bn = ds[maBN];
            int? f = 0;

            if (!string.IsNullOrWhiteSpace(bn.BNTXG))
            {
                f = TinhF(bn.BNTXG, ds, ketQua, dangTinh) + 1;
            }

            dangTinh.Remove(maBN);
            ketQua[maBN] = f;
            return f;
        }

        private void LoadDanhSachBenhNhan()
        {
            using (var db = new Covid19Context())
            {
                var ds = db.BenhNhans.ToList();
                var tinhTrang = db.TinhTrangs.ToDictionary(x => x.MaTT, x => x.TenTT);
                var dictionary = ds.ToDictionary(x => x.MaBN);
                var ketQua = new Dictionary<string, int?>();

                var bang = ds.Select(bn =>
                {
                    int? f = TinhF(bn.MaBN, dictionary, ketQua, new HashSet<string>());

                    return new
                    {
                        bn.MaBN,
                        bn.TenBN,
                        TinhTrang = tinhTrang.ContainsKey(bn.MaTT) ? tinhTrang[bn.MaTT] : "",
                        F = f.HasValue ? "F" + f.Value : ""
                    };
                }).ToList();

                dgvBenhNhan.DataSource = bang;
                dgvBenhNhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvBenhNhan.ReadOnly = true;
                dgvBenhNhan.AllowUserToAddRows = false;
                dgvBenhNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
        }

        private void dgvBenhNhan_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                string? maBN = Convert.ToString(
                    dgvBenhNhan.Rows[e.RowIndex].Cells["MaBN"].Value);

                using (var db = new Covid19Context())
                {
                    var bn = db.BenhNhans.FirstOrDefault(x => x.MaBN == maBN);

                    if (bn == null)
                        return;

                    textBox1.Text = bn.MaBN;            
                    textBox2.Text = bn.TenBN;          
                    textBox3.Text = bn.GhiChu ?? "";    
                    cboTinhTrang.SelectedValue = bn.MaTT;

                    if (string.IsNullOrWhiteSpace(bn.BNTXG))
                        cboLayNhiemTu.SelectedIndex = 0;
                    else
                        cboLayNhiemTu.SelectedItem = bn.BNTXG;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị thông tin: " + ex.Message);
            }
        }

 
        private void btnCapNhat_Click(object? sender, EventArgs e)
        {
            string maBN = textBox1.Text.Trim();
            string tenBN = textBox2.Text.Trim();

            if (maBN == "" || tenBN == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bệnh nhân!");
                return;
            }

            if (maBN.Length != 6)
            {
                MessageBox.Show("Mã bệnh nhân phải có 6 kí tự!");
                return;
            }

            try
            {
                using (var db = new Covid19Context())
                {
                    var bn = db.BenhNhans.FirstOrDefault(x => x.MaBN == maBN);

                    if (bn == null)
                    {
                        bn = new BenhNhan { MaBN = maBN };
                        db.BenhNhans.Add(bn);
                    }

                    bn.TenBN = tenBN;
                    bn.MaTT = ((TinhTrang)cboTinhTrang.SelectedItem!).MaTT;
                    bn.GhiChu = textBox3.Text.Trim();

                    string? nguon = cboLayNhiemTu.SelectedItem?.ToString();
                    bn.BNTXG = string.IsNullOrWhiteSpace(nguon) ? null : nguon;

                    db.SaveChanges();
                }

                MessageBox.Show("Cập nhật dữ liệu thành công!");

                LoadDanhSachBenhNhan();
                LoadLayNhiemTu();
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                cboTinhTrang.SelectedIndex = 0;
                textBox1.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }
        private void TaoMenu()
        {
            var menu = new MenuStrip();
            var chucNang = new ToolStripMenuItem("Chức năng");

            var thongKe = new ToolStripMenuItem("Thống Kê");
            thongKe.ShortcutKeys = Keys.Control | Keys.R;
            thongKe.Click += (s, e) =>
            {
                using (var f = new FrmThongKe())
                    f.ShowDialog();
            };

            var thoat = new ToolStripMenuItem("Thoát");
            thoat.Click += (s, e) => Close();

            var bieuDo = new ToolStripMenuItem("Biểu đồ thống kê");
            bieuDo.ShortcutKeys = Keys.Control | Keys.T;
            bieuDo.Click += (s, e) =>
            {
                using (var f = new FrmBieuDo())
                    f.ShowDialog();
            };

            chucNang.DropDownItems.Add(thongKe);
            chucNang.DropDownItems.Add(bieuDo);
            chucNang.DropDownItems.Add(thoat);
            menu.Items.Add(chucNang);

            foreach (Control c in Controls)
                c.Top += 30;
            Height += 30;

            Controls.Add(menu);
            MainMenuStrip = menu;
        }
        
        private void label1_Click(object? sender, EventArgs e)
        {
        }

        private void textBox3_TextChanged(object? sender, EventArgs e)
        {
        }
    }
}