using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Classes;
using GymManagementDAL.Repositories.Interfaces;
using GymManagementSystemBLL.ViewModels.SessionViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classses
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public SessionService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public bool CreateSession(CreateSessionViewModel CreatedSession)
        {
            try
            {
                // Check if Trainer Valid
                if (!IsTrainerValid(CreatedSession.TrainerId)) return false;
                // Check if Category Valid
                if (!IsCategoryValid(CreatedSession.CategoryId)) return false;
                // Check if time Valid
                if (!IsDateTimeValid(CreatedSession.StartDate, CreatedSession.EndDate)) return false;

                var Session = mapper.Map<Session>(CreatedSession);
                unitOfWork.GetRepository<Session>().Add(Session);
                return unitOfWork.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Create Session Failed {ex}");
                return false;

            }
        }

        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var Sessions = unitOfWork.SessionRepository.GetAllSessionWithTrainerAndCategory();
            if (!Sessions.Any()) return [] ;

            var MappedSessions = mapper.Map<IEnumerable<Session> , IEnumerable<SessionViewModel>>(Sessions);
            foreach (var Session in MappedSessions)
            {
                Session.AvailableSlots = Session.Capacity - unitOfWork.SessionRepository.GetCountOfBookedSlots(Session.Id);
            }

            return MappedSessions;

        }

        public SessionViewModel? GetSessionById(int SessionId)
        {
            var Session = unitOfWork.SessionRepository.GetSessionWithTrainerAndCategory(SessionId);
            if (Session is null) return null;

            var MappedSession = mapper.Map<SessionViewModel>(Session);
             MappedSession.AvailableSlots = MappedSession.Capacity - unitOfWork.SessionRepository.GetCountOfBookedSlots(MappedSession.Id);

            return MappedSession;


        }

        public UpdateSessionViewModel? GetSessionToUbdate(int SessionId)
        {
            var Session = unitOfWork.SessionRepository.GetById(SessionId);
            if (!IsSessionValidToUpdate(Session!)) return null;
            return mapper.Map<UpdateSessionViewModel>(Session);
        }

        public bool UpdateSession(UpdateSessionViewModel UpdatedSession, int SessionId)
        {
            try
            {
                var Session = unitOfWork.SessionRepository.GetById(SessionId);

                if (!IsSessionValidToUpdate(Session!)) return false;

                if (!IsTrainerValid(UpdatedSession.TrainerId)) return false;

                if (!IsDateTimeValid(UpdatedSession.StartDate, UpdatedSession.EndDate)) return false;

                mapper.Map(UpdatedSession, Session);

                Session!.UpdatedAt = DateTime.Now;

                unitOfWork.SessionRepository.Update(Session);

                return unitOfWork.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Update Session Failed {ex}");
                return false;
            }

        }


        public bool RemoveSession(int SessionId)
        {
            try
            {
                var Session = unitOfWork.SessionRepository.GetById(SessionId);
                if(IsSessionValidToRemove(Session!)) return false;
                unitOfWork.SessionRepository.Delete(Session!);
                return unitOfWork.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Remove Session Failed {ex}");
                return false;
            }
        }


        public IEnumerable<TrainerSelectViewModel> GetTrainerForDropDown()
        {
            var Trainers = unitOfWork.GetRepository<Trainer>().GetAll();
            return mapper.Map<IEnumerable<TrainerSelectViewModel>>(Trainers);
        }

        public IEnumerable<CategorySelectViewModel> GetCategoryForDropDown()
        {
            var Categorys = unitOfWork.GetRepository<Category>().GetAll();
            return mapper.Map<IEnumerable<CategorySelectViewModel>>(Categorys);
        }






        private bool IsSessionValidToRemove(Session session)
        {
            if (session is null) return false;

            if (session.StartDate <= DateTime.Now && session.EndDate > DateTime.Now ) return false;
            if (session.StartDate > DateTime.Now) return false;

            var ActiveBooking = unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id) > 0;
            if (ActiveBooking) return false;
            return true;
        }
        private bool IsSessionValidToUpdate (Session session)
        {
            if (session is null) return false;

            if (session.EndDate < DateTime.Now) return false;
            if (session.StartDate <= DateTime.Now) return false;

            var ActiveBooking = unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id) > 0;
            if (ActiveBooking) return false;
            return true;
        }

        private bool IsTrainerValid(int TrainrId)
        {
            return unitOfWork.GetRepository<Trainer>().GetById(TrainrId) is not null;
        }

        private bool IsCategoryValid(int CategoryId)
        {
            return unitOfWork.GetRepository<Category>().GetById(CategoryId) is not null;
        }

        private bool IsDateTimeValid (DateTime StartDate , DateTime EndDate)
        {
            return StartDate < EndDate;
        }

       
    }
}
