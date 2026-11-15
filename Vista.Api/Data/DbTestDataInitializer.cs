namespace Vista.Api.Data

{
    public class DbTestDataInitializer
    {
        private readonly TrainersDbContext _context;

        public DbTestDataInitializer(TrainersDbContext context)
        {
            _context = context;
        }

        public void Initialize()
        {
            // Ensures the database structure is created before we try to seed data 
            // _context.Database.EnsureCreated() is typically called in program.cs 
            // Look for any existing data. 
            if (_context.Trainers.Any())
            {
                return; // DB is already seeded 
            }

            var trainerList = new List<Trainer>() {
                 new Trainer { TrainerId = 1, Name = "Palmer Patel", Location = "Middlesbrough" },
                 new Trainer { TrainerId = 2, Name = "Cater Moon", Location = "Stockton-on-Tees" },
                 new Trainer { TrainerId = 3, Name = "Alex Dickerson", Location = "Middlesbrough" },
                 new Trainer { TrainerId = 4, Name = "Sally Johnson", Location = "Stockton-on-Tees" }
            };
            _context.AddRange(trainerList);
            _context.SaveChanges();

            var trainerCatList = new List<TrainerCategory>() {
                new TrainerCategory { TrainerId = 1, CategoryCode = "IT" },
                new TrainerCategory { TrainerId = 1, CategoryCode = "ED" },
                new TrainerCategory { TrainerId = 2, CategoryCode = "LM" },
                new TrainerCategory { TrainerId = 2, CategoryCode = "HS" },
                new TrainerCategory { TrainerId = 2, CategoryCode = "ED" },
                new TrainerCategory { TrainerId = 3, CategoryCode = "IT" },
                new TrainerCategory { TrainerId = 3, CategoryCode = "LM" }
            };

            _context.AddRange(trainerCatList);
            _context.SaveChanges();

            var sessionList = new List<Session>() {
                new() { SessionId = 1, TrainerId = 1, SessionDate = new DateTime(2026, 1, 13) },
                new() { SessionId = 2, TrainerId = 1, SessionDate = new DateTime(2026, 1, 14) },
                new() { SessionId = 3, TrainerId = 1, SessionDate = new DateTime(2026, 1, 15) },
                new() { SessionId = 4, TrainerId = 1, SessionDate = new DateTime(2026, 1, 16) },
                new Session
                {
                    SessionId = 5,
                    TrainerId = 1,
                    SessionDate = new DateTime(2026, 1, 17),
                    BookingReference = "TST-99"
                },

                new() { SessionId = 6, TrainerId = 1, SessionDate = new DateTime(2026, 1, 20) },
                new() { SessionId = 7, TrainerId = 1, SessionDate = new DateTime(2026, 1, 21) },
                new() { SessionId = 8, TrainerId = 1, SessionDate = new DateTime(2026, 1, 22) },
                new() { SessionId = 9, TrainerId = 1, SessionDate = new DateTime(2026, 1, 23) },
                new() { SessionId = 10, TrainerId = 1, SessionDate = new DateTime(2026, 1, 24) },
                new() { SessionId = 11, TrainerId = 2, SessionDate = new DateTime(2026, 1, 13) },
                new() { SessionId = 12, TrainerId = 2, SessionDate = new DateTime(2026, 1, 14) },
                new() { SessionId = 13, TrainerId = 2, SessionDate = new DateTime(2026, 1, 15) },
                new() { SessionId = 14, TrainerId = 2, SessionDate = new DateTime(2026, 1, 16) },
                new() { SessionId = 15, TrainerId = 2, SessionDate = new DateTime(2026, 1, 17) },
                new Session
                {
                    SessionId = 16,
                    TrainerId = 2,
                    SessionDate = new DateTime(2026, 1, 20),
                    BookingReference = "TST-98"
                },
                new Session
                {
                    SessionId = 17,
                    TrainerId = 2,
                    SessionDate = new DateTime(2026, 1, 21),
                    BookingReference = "TST-97"
                },
                new() { SessionId = 18, TrainerId = 2, SessionDate = new DateTime(2026, 1, 22) },
                new() { SessionId = 19, TrainerId = 2, SessionDate = new DateTime(2026, 1, 23) },
                new() { SessionId = 20, TrainerId = 2, SessionDate = new DateTime(2026, 1, 24) },
                new() { SessionId = 21, TrainerId = 3, SessionDate = new DateTime(2026, 1, 13) },
                new() { SessionId = 22, TrainerId = 3, SessionDate = new DateTime(2026, 1, 14) },
                new() { SessionId = 23, TrainerId = 3, SessionDate = new DateTime(2026, 1, 15) },
                new Session
                {
                    SessionId = 24,
                    TrainerId = 3,
                    SessionDate = new DateTime(2026, 1, 16),
                    BookingReference = "TST-96"
                },
                new() { SessionId = 25, TrainerId = 3, SessionDate = new DateTime(2026, 1, 17) },
                new() { SessionId = 26, TrainerId = 3, SessionDate = new DateTime(2026, 1, 20) },
                new() { SessionId = 27, TrainerId = 3, SessionDate = new DateTime(2026, 1, 21) },
                new() { SessionId = 28, TrainerId = 3, SessionDate = new DateTime(2026, 1, 22) },
                new() { SessionId = 29, TrainerId = 3, SessionDate = new DateTime(2026, 1, 23) },
                new Session
                {
                    SessionId = 30,
                    TrainerId = 3,
                    SessionDate = new DateTime(2026, 1, 24),
                    BookingReference = "TST-94"
                },
                new() { SessionId = 31, TrainerId = 4, SessionDate = new DateTime(2026, 1, 14) },
                new() { SessionId = 32, TrainerId = 4, SessionDate = new DateTime(2026, 1, 15) },
                new() { SessionId = 33, TrainerId = 4, SessionDate = new DateTime(2026, 1, 16),
                             BookingReference = "TST-95" },

                new() { SessionId = 34, TrainerId = 4, SessionDate = new DateTime(2026, 1, 21) },
                new() { SessionId = 35, TrainerId = 4, SessionDate = new DateTime(2026, 1, 22) },
                new() { SessionId = 36, TrainerId = 4, SessionDate = new DateTime(2026, 1, 23) }
            };

            _context.AddRange(sessionList);
            _context.SaveChanges();

            // January 2027: additional session test data 
            sessionList = new List<Session>() {
                new() { TrainerId = 1, SessionDate = new DateTime(2027, 1, 13) },
                new() { TrainerId = 1, SessionDate = new DateTime(2027, 1, 14) },
                new() { TrainerId = 1, SessionDate = new DateTime(2027, 1, 15) },
                new() { TrainerId = 1, SessionDate = new DateTime(2027, 1, 18) },
                new() { TrainerId = 1, SessionDate = new DateTime(2027, 1, 19), BookingReference = "TST-2027-99" },
                new() { TrainerId = 1, SessionDate = new DateTime(2027, 1, 20) },
                new() { TrainerId = 1, SessionDate = new DateTime(2027, 1, 21) },
                new() { TrainerId = 1, SessionDate = new DateTime(2027, 1, 22) },
                new() { TrainerId = 1, SessionDate = new DateTime(2027, 1, 25) },
                new() { TrainerId = 1, SessionDate = new DateTime(2027, 1, 26) },
                new() { TrainerId = 2, SessionDate = new DateTime(2027, 1, 13) },
                new() { TrainerId = 2, SessionDate = new DateTime(2027, 1, 14) },
                new() { TrainerId = 2, SessionDate = new DateTime(2027, 1, 15) },
                new() { TrainerId = 2, SessionDate = new DateTime(2027, 1, 18) },
                new() { TrainerId = 2, SessionDate = new DateTime(2027, 1, 19) },
                new() { TrainerId = 2, SessionDate = new DateTime(2027, 1, 20), BookingReference = "TST-2027-98" },
                new() { TrainerId = 2, SessionDate = new DateTime(2027, 1, 21), BookingReference = "TST-2027-97" },
                new() { TrainerId = 2, SessionDate = new DateTime(2027, 1, 22) },
                new() { TrainerId = 2, SessionDate = new DateTime(2027, 1, 25) },
                new() { TrainerId = 2, SessionDate = new DateTime(2027, 1, 26) },
                new() { TrainerId = 3, SessionDate = new DateTime(2027, 1, 13) },
                new() { TrainerId = 3, SessionDate = new DateTime(2027, 1, 14) },
                new() { TrainerId = 3, SessionDate = new DateTime(2027, 1, 15) },
                new() { TrainerId = 3, SessionDate = new DateTime(2027, 1, 18), BookingReference = "TST-2027-96" },
                new() { TrainerId = 3, SessionDate = new DateTime(2027, 1, 19) },
                new() { TrainerId = 3, SessionDate = new DateTime(2027, 1, 20) },
                new() { TrainerId = 3, SessionDate = new DateTime(2027, 1, 21) },
                new() { TrainerId = 3, SessionDate = new DateTime(2027, 1, 22) },
                new() { TrainerId = 3, SessionDate = new DateTime(2027, 1, 25) },
                new() { TrainerId = 3, SessionDate = new DateTime(2027, 1, 26), BookingReference = "TST-2027-94" },
                new() { TrainerId = 4, SessionDate = new DateTime(2027, 1, 14) },
                new() { TrainerId = 4, SessionDate = new DateTime(2027, 1, 15) },
                new() { TrainerId = 4, SessionDate = new DateTime(2027, 1, 18), BookingReference = "TST-2027-95" },
                new() { TrainerId = 4, SessionDate = new DateTime(2027, 1, 21) },
                new() { TrainerId = 4, SessionDate = new DateTime(2027, 1, 22) },
                new() { TrainerId = 4, SessionDate = new DateTime(2027, 1, 25) }
            };

            _context.AddRange(sessionList);
            _context.SaveChanges();

        }
    }
}