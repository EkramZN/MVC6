using GYM.ViewModels;

namespace GYM.Services
{
    public interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAllTrainers(string? search);
        TrainerDetailsViewModel? GetTrainerDetails(int id);
        bool CreateTrainer(CreateTrainerViewModel model, out string errorMessage);
        UpdateTrainerViewModel? GetTrainerForUpdate(int id);
        bool? UpdateTrainer(int id, UpdateTrainerViewModel model, out string errorMessage);
        DeleteTrainerViewModel? GetTrainerForDelete(int id);
        bool? DeleteTrainer(int id, out string errorMessage);
    }
}
