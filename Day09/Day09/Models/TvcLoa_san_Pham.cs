using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Day09.Models
{
    [Table("TvcLoai_San_Pham")]
    public class TvcLoa_san_Pham
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int TvcId { get; set; }

        [Display(Name = "Mã loại")]
        [StringLength(10)]

        public string TvcMa_Loai { get; set; }
        [Display(Name = "Tên loại")]
        [StringLength(100)]

        public string TvcTen_Loai { get; set; }

        public string tvcTrang_Thai { get; set; }
        public ICollection<TvcSan_Pham> TvcSan_Phams { get; set; }
    }
}
