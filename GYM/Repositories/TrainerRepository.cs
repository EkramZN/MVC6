using GYM.Data;
using GYM.Models;
using Microsoft.EntityFrameworkCore;

namespace GYM.Repositories
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Trainer> GetAll()
        {
            return _dbContext.Trainers.ToList();
        }

        public Trainer? GetById(int id)
        {
            return _dbContext.Trainers.Find(id);
        }

        public Trainer? GetByIdWithSessions(int id)
        {
            return _dbContext.Trainers
                .Include(t => t.Sessions)
                .FirstOrDefault(t => t.Id == id);
        }

        public bool EmailExists(string email, int? ignoreId = null)
        {
            return _dbContext.Trainers.Any(t => t.Email == email && t.Id != ignoreId);
        }

        public bool PhoneExists(string phone, int? ignoreId = null)
        {
            return _dbContext.Trainers.Any(t => t.Phone == phone && t.Id != ignoreId);
        }

        public void Add(Trainer trainer)
        {
            _dbContext.Trainers.Add(trainer);
        }

        public void Delete(Trainer trainer)
        {
            _dbContext.Trainers.Remove(trainer);
        }

        public int SaveChanges()
        {
            return _dbContext.SaveChanges();
        }
    }
}
