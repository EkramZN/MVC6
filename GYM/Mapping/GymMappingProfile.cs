using AutoMapper;
using GYM.Models;
using GYM.ViewModels;

namespace GYM.Mapping
{
    public class GymMappingProfile : Profile
    {
        public GymMappingProfile()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            CreateMap<Plan, PlanViewModel>();

            CreateMap<Member, MemberViewModel>()
                .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
                .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToShortDateString()))
                .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNumber} - {s.Address.Street} - {s.Address.City}"))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.MemberSubscriptions.FirstOrDefault() != null ? s.MemberSubscriptions.FirstOrDefault()!.Plan.Name : null))
                .ForMember(d => d.MembershipStartDate, o => o.MapFrom(s => s.MemberSubscriptions.FirstOrDefault() != null ? s.MemberSubscriptions.FirstOrDefault()!.StartDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipEndDate, o => o.MapFrom(s => s.MemberSubscriptions.FirstOrDefault() != null ? s.MemberSubscriptions.FirstOrDefault()!.EndDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipStatus, o => o.MapFrom(s =>
                    s.MemberSubscriptions.FirstOrDefault() == null
                        ? "Inactive"
                        : (s.MemberSubscriptions.FirstOrDefault()!.StartDate <= today && s.MemberSubscriptions.FirstOrDefault()!.EndDate >= today ? "Active" : "Upcoming")));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Name, o => o.Ignore())
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }));

            CreateMap<Member, DeleteMemberViewModel>()
                .ForMember(d => d.ActivePlanName, o => o.MapFrom(s =>
                    s.MemberSubscriptions
                        .Where(sub => !sub.IsCancelled && sub.StartDate <= today && sub.EndDate >= today)
                        .Select(sub => sub.Plan.Name)
                        .FirstOrDefault()));

            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(d => d.Specialty, o => o.MapFrom(s => s.Specialty.ToString()))
                .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNumber} - {s.Address.Street} - {s.Address.City}"));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
                .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToShortDateString()))
                .ForMember(d => d.Specialty, o => o.MapFrom(s => s.Specialty.ToString()))
                .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNumber} - {s.Address.Street} - {s.Address.City}"))
                .ForMember(d => d.HireDate, o => o.MapFrom(s => s.HireDate.ToString("dd MMM yyyy")))
                .ForMember(d => d.SessionsCount, o => o.MapFrom(s => s.Sessions.Count));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }));

            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Name, o => o.Ignore())
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }));

            CreateMap<Trainer, DeleteTrainerViewModel>()
                .ForMember(d => d.Specialty, o => o.MapFrom(s => s.Specialty.ToString()))
                .ForMember(d => d.HasSessions, o => o.MapFrom(s => s.Sessions.Any()));
        }
    }
}
