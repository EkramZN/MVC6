using GYM.Models;

namespace GYM.Data
{
    public static class DbSeeder
    {
        public static void Seed(GymDbContext db)
        {
            if (!db.Plans.Any())
            {
                var p1 = new Plan
                {
                    Name = "Standard Plan",
                    Price = 500m,
                    DurationDays = 60,
                    Description = "Includes gym equipment and 2 group classes per week",
                    IsActive = false
                };
                var p2 = new Plan
                {
                    Name = "Premium Plan",
                    Price = 900m,
                    DurationDays = 90,
                    Description = "Unlimited access to equipment, classes, and sauna",
                    IsActive = true
                };
                db.Plans.AddRange(p1, p2);
                db.SaveChanges();
            }

            if (!db.Members.Any())
            {
                var plan = db.Plans.First();
                var today = DateOnly.FromDateTime(DateTime.Today);

                var m1 = new Member
                {
                    Name = "Mohamed Ahmed",
                    Email = "Mohamed@gmail.com",
                    Phone = "01512345678",
                    Gender = Gender.Male,
                    DateOfBirth = new DateOnly(1998, 12, 31),
                    Address = new Address { BuildingNumber = "15", Street = "El Thahrir", City = "Giza" }
                };
                var m2 = new Member
                {
                    Name = "Omar Osama",
                    Email = "Omar@gmail.com",
                    Phone = "01512345456",
                    Gender = Gender.Male,
                    DateOfBirth = new DateOnly(1996, 5, 14),
                    Address = new Address { BuildingNumber = "12", Street = "Tahrir St", City = "Cairo" }
                };
                var m3 = new Member
                {
                    Name = "Salma Yasser",
                    Email = "Salma@gmail.com",
                    Phone = "01212344446",
                    Gender = Gender.Female,
                    DateOfBirth = new DateOnly(2000, 8, 22),
                    Address = new Address { BuildingNumber = "8", Street = "Nasr Rd", City = "Cairo" }
                };

                db.Members.AddRange(m1, m2, m3);
                db.SaveChanges();

                db.MemberSubscriptions.Add(new MemberSubscription
                {
                    MemberId = m1.Id,
                    PlanId = plan.Id,
                    StartDate = today,
                    EndDate = today.AddDays(60),
                    IsCancelled = false
                });
                db.SaveChanges();
            }

            if (!db.Trainers.Any())
            {
                var t1 = new Trainer
                {
                    Name = "Mohamed Ahmed",
                    Email = "Mohamed@gmail.com",
                    Phone = "01512345677",
                    Gender = Gender.Male,
                    DateOfBirth = new DateOnly(1995, 10, 11),
                    Specialty = TrainerSpecialty.Yoga,
                    Address = new Address { BuildingNumber = "15", Street = "El Thahrir", City = "Giza" },
                    HireDate = DateOnly.FromDateTime(DateTime.Today)
                };
                var t2 = new Trainer
                {
                    Name = "Mona Ahmed",
                    Email = "MonaAhmed@gmail.com",
                    Phone = "01512345671",
                    Gender = Gender.Female,
                    DateOfBirth = new DateOnly(1997, 3, 19),
                    Specialty = TrainerSpecialty.Boxing,
                    Address = new Address { BuildingNumber = "15", Street = "El Thahrir", City = "Giza" },
                    HireDate = DateOnly.FromDateTime(DateTime.Today).AddDays(-5)
                };

                db.Trainers.AddRange(t1, t2);
                db.SaveChanges();

                db.TrainingSessions.Add(new TrainingSession
                {
                    TrainerId = t1.Id,
                    Title = "Morning Yoga",
                    SessionDateTime = DateTime.Now.AddDays(2)
                });
                db.SaveChanges();
            }
        }
    }
}
