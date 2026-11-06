using System.ComponentModel.DataAnnotations;

namespace Vista.Api.Data
{
    public class Category
    {
        [Key]  // Since the key name (CategoryCode) does not include
               // "Id", we have to use an annotation (could also
               // specify this using Fluent API)
        [MaxLength(15)]
        public required string CategoryCode { get; set; }

        [MaxLength(30)]
        public required string CategoryName { get; set; }

        // Placeholder for List of Trainer Categories (many side of one-to-many)
    }
}
