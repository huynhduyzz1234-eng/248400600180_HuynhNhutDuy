using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace QuanLyThongTinBenhNhanCV19
{
    public class FrmThongKe : Form
    {
        private readonly ComboBox cbo = new ComboBox();
        private readonly ReportViewer viewer = new ReportViewer();

        public FrmThongKe()
        {
            Text = "Thống kê";
            ClientSize = new Size(850, 600);
            StartPosition = FormStartPosition.CenterParent;

            var group = new GroupBox { Text = "Thống kê theo tình trạng", Bounds = new Rectangle(170, 5, 500, 110) };
            var label = new Label { Text = "Tình Trạng", Location = new Point(60, 33), AutoSize = true };
            cbo.Bounds = new Rectangle(180, 30, 250, 28);
            cbo.DropDownStyle = ComboBoxStyle.DropDownList;
            var button = new Button { Text = "Tìm kiếm", Bounds = new Rectangle(180, 70, 100, 30) };
            button.Click += TimKiem;
            group.Controls.AddRange(new Control[] { label, cbo, button });

            viewer.Bounds = new Rectangle(0, 120, 850, 480);
            viewer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            Controls.Add(group);
            Controls.Add(viewer);

            Load += (s, e) =>
            {
                using (var db = new Covid19Context())
                {
                    cbo.DisplayMember = "TenTT";
                    cbo.ValueMember = "MaTT";
                    cbo.DataSource = db.TinhTrangs.ToList();
                }
            };
        }

        private void TimKiem(object? sender, EventArgs e)
        {
            if (cbo.SelectedItem is not TinhTrang tt)
                return;

            using (var db = new Covid19Context())
            {
                var ds = db.BenhNhans
                    .Where(x => x.MaTT == tt.MaTT)
                    .Select(x => new { x.MaBN, x.TenBN, GhiChu = x.GhiChu ?? "" })
                    .ToList();

                viewer.LocalReport.ReportPath = Path.Combine(Application.StartupPath, "ReportThongKe.rdlc");
                viewer.LocalReport.DataSources.Clear();
                viewer.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", ds));
                viewer.RefreshReport();
            }
        }
    }
}