
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyThongTinBenhNhanCV19
{
    public class TinhTrang
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaTT { get; set; }

        [Required]
        [MaxLength(150)]
        public string TenTT { get; set; }

        public ICollection<BenhNhan> BenhNhans { get; set; }
    }
}
