using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ScottPlot.WinForms;

namespace QuanLyThongTinBenhNhanCV19
{
    // Đọc dữ liệu
    public class ThongKeDAL
    {
        public List<BenhNhan> LayBenhNhan()
        {
            using var db = new Covid19Context();
            return db.BenhNhans.ToList();
        }

        public List<TinhTrang> LayTinhTrang()
        {
            using var db = new Covid19Context();
            return db.TinhTrangs.ToList();
        }
    }

    // Tính số liệu
    public class ThongKeBLL
    {
        private readonly ThongKeDAL dal = new ThongKeDAL();

        public Dictionary<string, int> DemTheoTinhTrang()
        {
            var ds = dal.LayBenhNhan();
            return dal.LayTinhTrang()
                .ToDictionary(t => t.TenTT, t => ds.Count(b => b.MaTT.Equals(t.MaTT)));
        }

        public Dictionary<string, int> DemTheoF()
        {
            var ds = dal.LayBenhNhan().ToDictionary(x => x.MaBN);

            return ds.Keys
                .Select(ma => TinhF(ma, ds, new HashSet<string>()))
                .Where(f => f.HasValue)
                .GroupBy(f => f!.Value)
                .OrderBy(g => g.Key)
                .ToDictionary(g => "F" + g.Key, g => g.Count());
        }

        private int? TinhF(string ma, Dictionary<string, BenhNhan> ds, HashSet<string> daXet)
        {
            if (!ds.TryGetValue(ma, out var bn) || !daXet.Add(ma)) return null;
            if (string.IsNullOrWhiteSpace(bn.BNTXG)) return 0;
            return TinhF(bn.BNTXG, ds, daXet) + 1;
        }
    }

    public class FrmBieuDo : Form
    {
        private readonly TabControl tab = new TabControl { Dock = DockStyle.Fill };
        private readonly FormsPlot bieuDoCot = new FormsPlot { Dock = DockStyle.Fill };
        private readonly FormsPlot bieuDoTron = new FormsPlot { Dock = DockStyle.Fill };

        public FrmBieuDo()
        {
            Text = "Biểu đồ thống kê";
            ClientSize = new Size(800, 550);
            StartPosition = FormStartPosition.CenterParent;

            var tabCot = new TabPage("Biểu đồ cột");
            var tabTron = new TabPage("Biểu đồ tròn");
            tabCot.Controls.Add(bieuDoCot);
            tabTron.Controls.Add(bieuDoTron);
            tab.TabPages.Add(tabCot);
            tab.TabPages.Add(tabTron);

            var btnLuu = new Button { Text = "Lưu ảnh", Dock = DockStyle.Bottom, Height = 40 };
            btnLuu.Click += LuuAnh;

            Controls.Add(tab);
            Controls.Add(btnLuu);

            Load += (s, e) =>
            {
                var bll = new ThongKeBLL();
                VeCot(bll.DemTheoTinhTrang());
                VeTron(bll.DemTheoF());
            };
        }

        private void VeCot(Dictionary<string, int> data)
        {
            var plot = bieuDoCot.Plot;
            double[] giaTri = data.Values.Select(v => (double)v).ToArray();
            double[] viTri = Enumerable.Range(0, data.Count).Select(i => (double)i).ToArray();

            plot.Add.Bars(giaTri);
            plot.Axes.Bottom.TickGenerator =
                new ScottPlot.TickGenerators.NumericManual(viTri, data.Keys.ToArray());
            plot.Title("Số bệnh nhân theo tình trạng");
            plot.XLabel("Tình trạng");
            plot.YLabel("Số bệnh nhân");
            plot.Axes.Margins(bottom: 0);
            bieuDoCot.Refresh();
        }

        private void VeTron(Dictionary<string, int> data)
        {
            if (data.Count == 0) return;

            var plot = bieuDoTron.Plot;
            var mau = new ScottPlot.Palettes.Category10();
            int tong = data.Values.Sum();

            var phan = data.Select((x, i) => new ScottPlot.PieSlice
            {
                Value = x.Value,
                Label = $"{x.Key}: {(double)x.Value / tong:P0}",
                LegendText = $"{x.Key} ({x.Value})",
                FillColor = mau.GetColor(i)
            }).ToList();

            var pie = plot.Add.Pie(phan);
            pie.SliceLabelDistance = 0.6;
            plot.Title("Tỉ lệ bệnh nhân theo F");
            plot.ShowLegend();
            plot.Axes.Frameless();
            plot.HideGrid();
            bieuDoTron.Refresh();
        }

        private void LuuAnh(object? sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog { Filter = "PNG (*.png)|*.png", FileName = "BieuDo.png" };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            var bieuDo = tab.SelectedIndex == 0 ? bieuDoCot : bieuDoTron;
            bieuDo.Plot.SavePng(dlg.FileName, bieuDo.Width, bieuDo.Height);
            MessageBox.Show("Lưu ảnh thành công!");
        }
    }
}