using AutoMapper;
using GYM.Repositories;
using GYM.ViewModels;

namespace GYM.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMapper _mapper;

        public PlanService(IPlanRepository planRepository, IMapper mapper)
        {
            _planRepository = planRepository;
            _mapper = mapper;
        }

        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var plans = _planRepository.GetAll();
            return _mapper.Map<IEnumerable<PlanViewModel>>(plans);
        }

        public bool? ToggleStatus(int id)
        {
            var plan = _planRepository.GetById(id);
            if (plan == null)
                return null;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            _planRepository.Update(plan);
            _planRepository.SaveChanges();
            return true;
        }
    }
}
