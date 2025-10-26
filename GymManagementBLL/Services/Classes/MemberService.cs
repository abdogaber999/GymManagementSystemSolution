using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModel.MemberViewModels;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        // ASK CLR For Creating Object From Service
        // CLR Will Inject Address Of Object In Constructor
        public MemberService(IUnitOfWork unitOfWork , IMapper mapper )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public bool Createmember(CreateMemberViewModel createdMember)
        {
            try 
            {
               
                // If One Of Them Exists Return False
                if (IsEmailExists(createdMember.Email) || IsPhoneExists(createdMember.Phone)) return false;
                // If Not Add Member And Return True If Added
                var MemberEmtity = _mapper.Map< Member>(createdMember);
                _unitOfWork.GetRepository<Member>().Add(MemberEmtity);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            var members = _unitOfWork.GetRepository<Member>().GetAll();
            if (members is null || !members.Any()) return [];
            var memberviewmodel = _mapper.Map<IEnumerable<MemberViewModel>>(members);

            return memberviewmodel;
        }

        public MemberViewModel GetMemberDetails(int MemberId)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
            if (member is null) return null!;

            var ViewModel = _mapper.Map<MemberViewModel>(member);
            // Active Membership
            var ActiveMembership = _unitOfWork.GetRepository<MemberShip>().GetAll(X => X.MemberId == MemberId && X.Status == "Active")
                                                  .FirstOrDefault();
            if (ActiveMembership is not null)
            {
                var plan = _unitOfWork.GetRepository<Plan>().GetById(ActiveMembership.PlanId);

                ViewModel.MembershipStartDate = ActiveMembership.CreatedAt.ToShortDateString();
                ViewModel.MembershipEndDate = ActiveMembership.EndDate.ToShortDateString();  
                ViewModel.PlanName = plan?.Name;
            }

            return ViewModel;
        }
        public HealthRecordViewModel? GetMemberHealthRecordDetails(int Memberid)
        {
            var memberHealthRecord = _unitOfWork.GetRepository<HealthRecord>().GetById(Memberid);
            if (memberHealthRecord is null) return null;

            return _mapper.Map<HealthRecordViewModel>(memberHealthRecord);
        }

        public MemberToUpdateViewModel? GetMemberForUpdate(int Memberid)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(Memberid);
            if (member is null) return null;
            return _mapper.Map<MemberToUpdateViewModel>(member);
        }

        public bool RemoveMember(int Memberid)
        {
            var MemberRepo = _unitOfWork.GetRepository<Member>();
            

            var Member = MemberRepo.GetById(Memberid);
            if (Member is null) return false;

            var SessionIds = _unitOfWork.GetRepository<MemberSession>().GetAll(
                X => X.MemberId == Memberid).Select(x => x.SessionId);

            var HasFutureSessions = _unitOfWork.GetRepository<Session>().GetAll(
                X => SessionIds.Contains(X.Id) && X.StartDate > DateTime.Now).Any();

            if (HasFutureSessions) return false;

            var MembershipRepo = _unitOfWork.GetRepository<MemberShip>();
            var MemberShips = MembershipRepo.GetAll(X => X.MemberId == Memberid);
            try
            { 
                if (MemberShips.Any())
                {
                    foreach (var membership in MemberShips)
                    {
                        MembershipRepo.Delete(membership);  
                    }
                }
               MemberRepo.Delete(Member);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }

        }

        public bool UpdateMemberDetails(int Id, MemberToUpdateViewModel UpdatedMember)
        {
            try
            {
               var EmailExist = _unitOfWork.GetRepository<Member>()
                    .GetAll(X => X.Email == UpdatedMember.Email && X.Id != X.Id);

               var PhoneExist = _unitOfWork.GetRepository<Member>()
                    .GetAll(X => X.Phone == UpdatedMember.Phone && X.Id != X.Id);

                if (EmailExist.Any() && PhoneExist.Any()) return false;
                var repo = _unitOfWork.GetRepository<Member>();

                var Member = repo.GetById(Id);
                if (Member is null) return false;

                _mapper.Map(UpdatedMember, Member);
                repo.Update(Member);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        #region Helper Method
        private bool IsEmailExists(string email)
        {
           return _unitOfWork.GetRepository<Member>().GetAll(X => X.Email == email).Any();
        }

        private bool IsPhoneExists(string phone)
        {
            return _unitOfWork.GetRepository<Member>().GetAll(X => X.Phone == phone).Any();
        }
        #endregion
    }
}
