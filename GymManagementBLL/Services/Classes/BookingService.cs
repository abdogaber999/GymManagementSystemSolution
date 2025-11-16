using AutoMapper;
using GymManagementBLL.ViewModels.BookingViewModels;
using GymManagementBLL.ViewModels.MembershipViewModels;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;


namespace GymManagementBLL.Services.Classes
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BookingService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public IEnumerable<SessionViewModel> GetAllSessionsWithTrainerAndCategory()
        {
            var sessionRepo = _unitOfWork.SessionRepository;
            var sessions = sessionRepo.GetAllSessionsWithTrainerAndCategory();


            var sessionsViewModel = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);

            // Calculate Booked Slots for each session
            foreach (var session in sessionsViewModel)
                session.AvailableSlots = session.Capacity - sessionRepo.GetCountOfBookedSlots(session.Id);

            return sessionsViewModel;


        }

        public IEnumerable<MemberForSessionViewModel> GetAllMembersSession(int id)
        {
            var BookingRepo = _unitOfWork.BookingRepository;
            var MembersForSessions = BookingRepo.GetSessionById(id);

            var memberForSessionViewModel = _mapper.Map<IEnumerable<MemberForSessionViewModel>>(MembersForSessions);

            return memberForSessionViewModel;

        }

        public bool CreateBooking(CreateBookingViewModel model)
        {
            try
            {
                var session = _unitOfWork.SessionRepository.GetById(model.SessionId);
                if (session is null || session.StartDate <= DateTime.UtcNow)
                    return false;


                var membershipRepo = _unitOfWork.MembershipRepository;
                var activeMembershipForMember = membershipRepo.GetFirstOrDefault(m => m.MemberId == model.MemberId && m.Status == "Active");

                if (activeMembershipForMember is null)
                    return false;

                var sessionRepo = _unitOfWork.SessionRepository;
                var bookedSlots = sessionRepo.GetCountOfBookedSlots(model.SessionId);

                var availableSlots = session.Capacity - bookedSlots;
                if (availableSlots == 0)
                    return false;

                var booking = _mapper.Map<MemberSession>(model);
                booking.IsAttended = false;

                _unitOfWork.BookingRepository.Add(booking);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }

        }

        public bool MemberAttended(MemberAttendOrCancelViewModel model)
        {
            try
            {
                var memberSession = _unitOfWork.GetRepository<MemberSession>()
                                           .GetAll(X => X.MemberId == model.MemberId && X.SessionId == model.SessionId)
                                           .FirstOrDefault();
                if (memberSession is null) return false;

                memberSession.IsAttended = true;
                memberSession.UpdatedAt = DateTime.Now;
                _unitOfWork.GetRepository<MemberSession>().Update(memberSession);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool CancelBooking(MemberAttendOrCancelViewModel model)
        {
            try
            {
                var session = _unitOfWork.SessionRepository.GetById(model.SessionId);
                if (session is null || session.StartDate <= DateTime.Now) return false;

                // BUSINESS RULE #5: A booking can only be cancelled for future sessions. Once the session has started, cancellation is not allowed.
                var Booking = _unitOfWork.BookingRepository.GetAll(X => X.MemberId == model.MemberId && X.SessionId == model.SessionId)
                                                           .FirstOrDefault();
                if (Booking is null) return false;
                _unitOfWork.BookingRepository.Delete(Booking);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        #region Helper Methods

        public IEnumerable<MemberSelectListViewModel> GetMembersForDropdown(int id)
        {
            var bokkingRepo = _unitOfWork.BookingRepository;
            var bookedMemberIds = bokkingRepo.GetAll(s => s.Id == id)
                                             .Select(ms => ms.MemberId)
                                             .ToList();
            var membersAvaliableToBook = _unitOfWork.GetRepository<Member>().GetAll(m => !bookedMemberIds.Contains(m.Id));

            var membersSelectList = _mapper.Map<IEnumerable<MemberSelectListViewModel>>(membersAvaliableToBook);

            return membersSelectList;
        }

        #endregion
    }
}
