
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyThongTinBenhNhanCV19
{
    public class BenhNhan
    {
        [Key]
        [MaxLength(6)]
        public string MaBN { get; set; }

        [Required]
        [MaxLength(150)]
        public string TenBN { get; set; }

        [Required]
        public int MaTT { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? GhiChu { get; set; }

        [MaxLength(6)]
        public string? BNTXG { get; set; }

        [ForeignKey("MaTT")]
        public TinhTrang TinhTrang { get; set; }
    }
}
