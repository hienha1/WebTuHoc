using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace deMo.Models

{
    [Table("Product")]
    public class Product
    {
        [Key]
        public int productId { get; set; }
        [Column(TypeName = "nvarchar(100)")]
        public string productName { get; set; }
        [Column(TypeName = "ntext")]
        public string productDescription { get; set; }
        public bool isActive { get; set; }
        public virtual ICollection<category>? Categories { get; set; }

    }
}
