using GYM.Models;

namespace GYM.Repositories
{
    public interface IPlanRepository
    {
        IEnumerable<Plan> GetAll();
        Plan? GetById(int id);
        void Update(Plan plan);
        int SaveChanges();
    }
}
