using GYM.Models;

namespace GYM.Repositories
{
    public interface IMemberRepository
    {
        IEnumerable<Member> GetAll();
        Member? GetById(int id);
        Member? GetByIdWithDetails(int id);
        bool EmailExists(string email, int? ignoreId = null);
        bool PhoneExists(string phone, int? ignoreId = null);
        void Add(Member member);
        void Delete(Member member);
        int SaveChanges();
    }
}
