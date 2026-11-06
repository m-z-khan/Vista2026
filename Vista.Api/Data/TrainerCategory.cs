using System.ComponentModel.DataAnnotations;

namespace Vista.Api.Data
{
    public class TrainerCategory
    {
        // Composite key is defined in TrainersDbContext.
        [Required]
        public int TrainerId { get; set; }

        [MaxLength(15)]
        public required string CategoryCode { get; set; }

        public Trainer? Trainer { get; set; }

        public Category? Category { get; set; }
    }
}
