using AutoMapper;
using GYM.Models;
using GYM.Repositories;
using GYM.ViewModels;

namespace GYM.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public IEnumerable<MemberViewModel> GetAllMembers(string? search)
        {
            var members = _memberRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(search))
            {
                members = members.Where(m =>
                    m.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    m.Phone.Contains(search));
            }

            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public MemberDetailsViewModel? GetMemberDetails(int id)
        {
            var member = _memberRepository.GetByIdWithDetails(id);
            if (member == null)
                return null;

            return _mapper.Map<MemberDetailsViewModel>(member);
        }

        public bool CreateMember(CreateMemberViewModel model, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (_memberRepository.EmailExists(model.Email))
            {
                errorMessage = "Email already exists.";
                return false;
            }

            if (_memberRepository.PhoneExists(model.Phone))
            {
                errorMessage = "Phone already exists.";
                return false;
            }

            var member = _mapper.Map<Member>(model);
            member.CreatedAt = DateTime.Now;

            _memberRepository.Add(member);
            _memberRepository.SaveChanges();
            return true;
        }

        public UpdateMemberViewModel? GetMemberForUpdate(int id)
        {
            var member = _memberRepository.GetById(id);
            if (member == null)
                return null;

            return _mapper.Map<UpdateMemberViewModel>(member);
        }

        public bool? UpdateMember(int id, UpdateMemberViewModel model, out string errorMessage)
        {
            errorMessage = string.Empty;

            var member = _memberRepository.GetById(id);
            if (member == null)
                return null;

            if (_memberRepository.EmailExists(model.Email, id))
            {
                errorMessage = "Email already exists.";
                return false;
            }

            if (_memberRepository.PhoneExists(model.Phone, id))
            {
                errorMessage = "Phone already exists.";
                return false;
            }

            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.Now;

            _memberRepository.SaveChanges();
            return true;
        }

        public DeleteMemberViewModel? GetMemberForDelete(int id)
        {
            var member = _memberRepository.GetByIdWithDetails(id);
            if (member == null)
                return null;

            return _mapper.Map<DeleteMemberViewModel>(member);
        }

        public bool? DeleteMember(int id, out string errorMessage)
        {
            errorMessage = string.Empty;

            var member = _memberRepository.GetByIdWithDetails(id);
            if (member == null)
                return null;

            var today = DateOnly.FromDateTime(DateTime.Today);
            bool hasActiveMembership = member.MemberSubscriptions
                .Any(s => !s.IsCancelled && s.StartDate <= today && s.EndDate >= today);

            if (hasActiveMembership)
            {
                errorMessage = "Cannot delete a member who has an active membership.";
                return false;
            }

            _memberRepository.Delete(member);
            _memberRepository.SaveChanges();
            return true;
        }
    }
}
