namespace GYM.ViewModels
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string DateOfBirth { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? PlanName { get; set; }
        public string MembershipStatus { get; set; } = "Inactive";
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }
    }
}
