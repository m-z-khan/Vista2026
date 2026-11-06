using Microsoft.EntityFrameworkCore;

namespace Vista.Api.Data
{
    public class TrainersDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }

        public DbSet<Trainer> Trainers { get; set; }

        public DbSet<TrainerCategory> TrainerCategories { get; set; }

        public DbSet<Session> Sessions { get; set; }

        private string DbPath { get; set; } = string.Empty;

        // Constructor to set up the database path and name.
        public TrainersDbContext()
        {
            var folder = Environment.SpecialFolder.MyDocuments;
            var path = Environment.GetFolderPath(folder);
            DbPath = Path.Join(path, "vista.trainers.db");
        }

        // Specify that the SQLite database engine will be used.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlite($"Data Source={DbPath}");
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Composite (compound) key.
            builder.Entity<TrainerCategory>()
                .HasKey(tc => new { tc.TrainerId, tc.CategoryCode });

            // Category to TrainerCategories uses CategoryCode rather than CategoryId.
            builder.Entity<Category>()
                .HasMany(c => c.TrainerCategories)
                .WithOne(tc => tc.Category)
                .HasForeignKey(tc => tc.CategoryCode)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent deleting trainers that still have category links.
            builder.Entity<Trainer>()
                .HasMany(t => t.TrainerCategories)
                .WithOne(tc => tc.Trainer)
                .OnDelete(DeleteBehavior.Restrict);

            // Insert seed/test data.
            builder.Entity<Category>().HasData(
                new Category { CategoryCode = "IT", CategoryName = "Information Technology" },
                new Category { CategoryCode = "HS", CategoryName = "Health and Safety" },
                new Category { CategoryCode = "LM", CategoryName = "Leadership and Management" },
                new Category { CategoryCode = "ED", CategoryName = "Equality and Diversity" },
                new Category { CategoryCode = "MAR", CategoryName = "Marketing" }
            );
        }
    }
}
