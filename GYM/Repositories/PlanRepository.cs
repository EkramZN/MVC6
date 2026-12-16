using GYM.Data;
using GYM.Models;

namespace GYM.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Plan> GetAll()
        {
            return _dbContext.Plans.ToList();
        }

        public Plan? GetById(int id)
        {
            return _dbContext.Plans.Find(id);
        }

        public void Update(Plan plan)
        {
            _dbContext.Plans.Update(plan);
        }

        public int SaveChanges()
        {
            return _dbContext.SaveChanges();
        }
    }
}
