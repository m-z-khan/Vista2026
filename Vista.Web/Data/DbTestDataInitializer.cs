using Vista.Web.Data.Vista.Web.Data;

namespace Vista.Web.Data
{
    public class DbTestDataInitializer
    {
        private readonly WorkshopsContext _context;

        public DbTestDataInitializer(WorkshopsContext context)
        {
            _context = context;

        }

        public void Initialize()
        {
            // Ensures the database structure is created before we try to seed data
            // _context.Database.EnsureCreated() is typically called in program.cs
            // Look for any existing data.
            if (_context.Staff.Any())
            {
                return; // DB is already seeded
            }

            var staffList = new List<Staff>() {
                new Staff(1, "MacGrory", "Shripati"),
                new Staff(2, "Martinsson", "Nani"),
                new Staff(3, "Presley", "Harrison"),
                new Staff(4, "Orr", "Theo"),
                new Staff(5, "Metcalfe", "Drew")
            };
            _context.AddRange(staffList);
            _context.SaveChanges();


            var workshopList = new List<Workshop>() {
                new Workshop(1, "Excel (Beginner)", new DateTime(2027, 01, 14, 10, 0, 0),
                                   "IT"),
                new Workshop(2, "Excel (Intermediate)", new DateTime(2027, 01, 20, 10,
                             0, 0) , "IT"),
                new Workshop(3, "Word (Beginner)", new DateTime(2027, 01, 21, 12, 0, 0),
                                    "IT")
            };


            _context.AddRange(workshopList);
            _context.SaveChanges();

            var workshopStaffList = new List<WorkshopStaff>() {
                new WorkshopStaff(1, 1),
                new WorkshopStaff(1, 2),
                new WorkshopStaff(2, 1),
                new WorkshopStaff(2, 2),
                new WorkshopStaff(2, 4),
                new WorkshopStaff(3, 4)
         };
            _context.AddRange(workshopStaffList);
            _context.SaveChanges();

        }
    }
}
