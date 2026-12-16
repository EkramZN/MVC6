using GYM.ViewModels;

namespace GYM.Services
{
    public interface IPlanService
    {
        IEnumerable<PlanViewModel> GetAllPlans();
        bool? ToggleStatus(int id);
    }
}
