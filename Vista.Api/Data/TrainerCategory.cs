using System.ComponentModel.DataAnnotations;

namespace Vista.Api.Data
{
    public class TrainerCategory
    {
        // Has a composite (compound) key that will be defined in TrainersDbContext

        [Required]
        public int TrainerId { get; set; }

        [MaxLength(15)]
        public required string CategoryCode { get; set; }

        // Placeholder for a navigation property to Trainer (one side of one-to-many)

        // See TrainersDbContext for Foreign Key (Fluent API) definition
        // Placeholder for a navigation property to Category (one side of one-to-many)
    }
}
