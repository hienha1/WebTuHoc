using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Day09.Models
{
    [Table("TvcSan_Pham")]
    public class TvcSan_Pham
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public long TvcId { get; set; }
        public string TvcMa_San_Pham { get; set; }
        public string TvcTen_San_Pham { get; set; }
        public string TvcHinh_Anh { get; set; }
        public int TvcSo_Luong { get; set; }
        public decimal TvcDon_Gia { get; set; }
        public long TvcMa_Loai { get; set; }
        public bool tvcTrang_Thai { get; set; }
        public ICollection<TvcLoa_san_Pham> TvcLoa_san_Phams { get; set; }

    }
}
