
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;

namespace QuanLyThongTinBenhNhanCV19
{
    public class Covid19Context : DbContext
    {
        public DbSet<TinhTrang> TinhTrangs { get; set; }
        public DbSet<BenhNhan> BenhNhans { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                 @"Server=(localdb)\MSSQLLocalDB;Database=Covid19;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TinhTrang>()
                .Property(x => x.MaTT)
                .ValueGeneratedNever();

            modelBuilder.Entity<TinhTrang>().HasData(
                new TinhTrang { MaTT = 1, TenTT = "Âm Tính" },
                new TinhTrang { MaTT = 2, TenTT = "Dương Tính" },
                new TinhTrang { MaTT = 3, TenTT = "Tái Nhiễm" }
            );

            modelBuilder.Entity<BenhNhan>().HasData(
                new BenhNhan
                {
                    MaBN = "BN1342",
                    TenBN = "Nguyễn Văn A",
                    MaTT = 2,
                    GhiChu = "Sau khi trở về từ khu cách ly tập trung để cách ly tại nhà, bệnh nhân 1342 - nam tiếp viên Vietnam Airlines đã không tuân thủ quy định, dẫn đến việc lây nhiễm cho người khác.",
                    BNTXG = null
                },
                new BenhNhan
                {
                    MaBN = "BN1347",
                    TenBN = "Nguyễn Văn B",
                    MaTT = 2,
                    GhiChu = "Nhập cảnh trên chuyến bay VN5301 từ Nhật – Cần Thơ – Sài Gòn. Cách ly tại khu cách ly của hãng hàng không Vietnam Airlines. Thành viên tổ bay được lấy mẫu xét nghiệm SARS-COV-2 lần 1 ngày 15/11/2020, lần 2 ngày 18/11/2020 và có kết quả xét nghiệm âm tính.",
                    BNTXG = "BN1342"
                },
                new BenhNhan
                {
                    MaBN = "BN1515",
                    TenBN = "Nguyễn Văn C",
                    MaTT = 2,
                    GhiChu = "Từ Qatar nhập cảnh Sân bay Tân Sơn Nhất trên chuyến bay QR970 ngày 9/1/2021. Cách ly ngay sau khi nhập cảnh tại TP. Hồ Chí Minh.",
                    BNTXG = null
                },
                new BenhNhan
                {
                    MaBN = "BN2222",
                    TenBN = "Nguyễn Văn D",
                    MaTT = 3,
                    GhiChu = "Tiếp xúc gần với bệnh nhân 1347",
                    BNTXG = "BN1347"
                }
            );
        }
    }
}
