using GYM.Data;
using GYM.Models;
using Microsoft.EntityFrameworkCore;

namespace GYM.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Member> GetAll()
        {
            return _dbContext.Members
                .Include(m => m.MemberSubscriptions)
                .ThenInclude(s => s.Plan)
                .ToList();
        }

        public Member? GetById(int id)
        {
            return _dbContext.Members.Find(id);
        }

        public Member? GetByIdWithDetails(int id)
        {
            return _dbContext.Members
                .Include(m => m.MemberSubscriptions)
                .ThenInclude(s => s.Plan)
                .FirstOrDefault(m => m.Id == id);
        }

        public bool EmailExists(string email, int? ignoreId = null)
        {
            return _dbContext.Members.Any(m => m.Email == email && m.Id != ignoreId);
        }

        public bool PhoneExists(string phone, int? ignoreId = null)
        {
            return _dbContext.Members.Any(m => m.Phone == phone && m.Id != ignoreId);
        }

        public void Add(Member member)
        {
            _dbContext.Members.Add(member);
        }

        public void Delete(Member member)
        {
            _dbContext.Members.Remove(member);
        }

        public int SaveChanges()
        {
            return _dbContext.SaveChanges();
        }
    }
}
