using GYM.Models;

namespace GYM.Repositories
{
    public interface ITrainerRepository
    {
        IEnumerable<Trainer> GetAll();
        Trainer? GetById(int id);
        Trainer? GetByIdWithSessions(int id);
        bool EmailExists(string email, int? ignoreId = null);
        bool PhoneExists(string phone, int? ignoreId = null);
        void Add(Trainer trainer);
        void Delete(Trainer trainer);
        int SaveChanges();
    }
}
