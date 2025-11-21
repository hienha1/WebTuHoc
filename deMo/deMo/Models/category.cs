using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace deMo.Models
{
    [Table("Category")]
    public class category
    {
        [Key]
        public int categoryId { get; set; }
        public string categoryName { get; set; }
        public string categoryDescription { get; set; }
        public virtual ICollection<Product>? Products { get; set; }

    }
}
