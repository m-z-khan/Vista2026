using System.ComponentModel.DataAnnotations;

namespace Vista.Api.Data
{
    public class Category
    {
        [Key]
        [MaxLength(15)]
        public required string CategoryCode { get; set; }

        [MaxLength(30)]
        public required string CategoryName { get; set; }

        public List<TrainerCategory>? TrainerCategories { get; set; }
    }
}
