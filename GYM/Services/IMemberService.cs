using GYM.ViewModels;

namespace GYM.Services
{
    public interface IMemberService
    {
        IEnumerable<MemberViewModel> GetAllMembers(string? search);
        MemberDetailsViewModel? GetMemberDetails(int id);
        bool CreateMember(CreateMemberViewModel model, out string errorMessage);
        UpdateMemberViewModel? GetMemberForUpdate(int id);
        bool? UpdateMember(int id, UpdateMemberViewModel model, out string errorMessage);
        DeleteMemberViewModel? GetMemberForDelete(int id);
        bool? DeleteMember(int id, out string errorMessage);
    }
}
