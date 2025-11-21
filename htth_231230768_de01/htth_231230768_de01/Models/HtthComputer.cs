using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace htth_231230768_de01.Models
{
    [Table("HtthComputer")]
    public class HtthComputer
    {
        [Key]
        public int htthComId { get; set; }
        public string htthComName { get; set; }
        public decimal htthComPrice { get; set; }
        public string htthComImage { get; set; }
        public bool htthComStatus { get; set; }

    }
}
