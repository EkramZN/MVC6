using AutoMapper;
using GYM.Models;
using GYM.Repositories;
using GYM.ViewModels;

namespace GYM.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public IEnumerable<TrainerViewModel> GetAllTrainers(string? search)
        {
            var trainers = _trainerRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(search))
            {
                trainers = trainers.Where(t =>
                    t.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    t.Email.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    t.Specialty.ToString().Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public TrainerDetailsViewModel? GetTrainerDetails(int id)
        {
            var trainer = _trainerRepository.GetByIdWithSessions(id);
            if (trainer == null)
                return null;

            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public bool CreateTrainer(CreateTrainerViewModel model, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (_trainerRepository.EmailExists(model.Email))
            {
                errorMessage = "Email already exists.";
                return false;
            }

            if (_trainerRepository.PhoneExists(model.Phone))
            {
                errorMessage = "Phone already exists.";
                return false;
            }

            var trainer = _mapper.Map<Trainer>(model);
            trainer.HireDate = DateOnly.FromDateTime(DateTime.Today);
            trainer.CreatedAt = DateTime.Now;

            _trainerRepository.Add(trainer);
            _trainerRepository.SaveChanges();
            return true;
        }

        public UpdateTrainerViewModel? GetTrainerForUpdate(int id)
        {
            var trainer = _trainerRepository.GetById(id);
            if (trainer == null)
                return null;

            return _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public bool? UpdateTrainer(int id, UpdateTrainerViewModel model, out string errorMessage)
        {
            errorMessage = string.Empty;

            var trainer = _trainerRepository.GetById(id);
            if (trainer == null)
                return null;

            if (_trainerRepository.EmailExists(model.Email, id))
            {
                errorMessage = "Email already exists.";
                return false;
            }

            if (_trainerRepository.PhoneExists(model.Phone, id))
            {
                errorMessage = "Phone already exists.";
                return false;
            }

            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.Now;

            _trainerRepository.SaveChanges();
            return true;
        }

        public DeleteTrainerViewModel? GetTrainerForDelete(int id)
        {
            var trainer = _trainerRepository.GetByIdWithSessions(id);
            if (trainer == null)
                return null;

            return _mapper.Map<DeleteTrainerViewModel>(trainer);
        }

        public bool? DeleteTrainer(int id, out string errorMessage)
        {
            errorMessage = string.Empty;

            var trainer = _trainerRepository.GetByIdWithSessions(id);
            if (trainer == null)
                return null;

            if (trainer.Sessions.Any())
            {
                errorMessage = "Cannot delete a trainer who has sessions on record.";
                return false;
            }

            _trainerRepository.Delete(trainer);
            _trainerRepository.SaveChanges();
            return true;
        }
    }
}
