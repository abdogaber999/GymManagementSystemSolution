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
    internal class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;

        // ASK CLR For Creating Object From Service
        // CLR Will Inject Address Of Object In Constructor
        public MemberService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public bool Createmember(CreateMemberViewModel createdMember)
        {
            try 
            {
               
                // If One Of Them Exists Return False
                if (IsEmailExists(createdMember.Email) || IsPhoneExists(createdMember.Phone)) return false;
                // If Not Add Member And Return True If Added

                var member = new Member
                {
                    Name = createdMember.Name,
                    Email = createdMember.Email,
                    Phone = createdMember.Phone,
                    Gender = createdMember.Gender,
                    DateOfBirth = createdMember.DateOfBirth,
                    Address = new Address()
                    {
                        BuildingNumber = createdMember.BuildingNumber,
                        City = createdMember.City,
                        Street = createdMember.Street
                    },
                    HealthRecord = new HealthRecord
                    {
                        Height = createdMember.HealthRecordViewModel.Height,
                        Weight = createdMember.HealthRecordViewModel.Weight,
                        BloodType = createdMember.HealthRecordViewModel.BloodType,
                        Note = createdMember.HealthRecordViewModel.Note
                    }
                };
                _unitOfWork.GetRepository<Member>().Add(member);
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
            var MemberViewModels = members.Select(X => new MemberViewModel
            {
                Id = X.Id,
                Name = X.Name,
                Email = X.Email,
                Phone = X.Phone,
                Photo = X.Photo,
                Gender = X.Gender.ToString()

            });
           
            return MemberViewModels;
        }

        public MemberViewModel GetMemberDetails(int MemberId)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
            if (member is null) return null!;

            var ViewModel = new MemberViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.Address.BuildingNumber} -{member.Address.Street} -{member.Address.City}",
                Photo = member.Photo,

            };
            // Active Membership
            var ActiveMembership = _unitOfWork.GetRepository<MemberShip>().GetAll(X => X.MemberId == MemberId && X.Status == "Active")
                                                  .FirstOrDefault();
            if (ActiveMembership is not null)
            {
                ViewModel.MembershipStartDate = ActiveMembership.CreatedAt.ToShortDateString();
                ViewModel.MembershipEndDate = ActiveMembership.EndDate.ToShortDateString();  
                var plan = _unitOfWork.GetRepository<Plan>().GetById(ActiveMembership.PlanId);
                ViewModel.PlanName = plan?.Name;
            }

            return ViewModel;
        }
        public HealthRecordViewModel? GetMemberHealthRecordDetails(int Memberid)
        {
            var memberHealthRecord = _unitOfWork.GetRepository<HealthRecord>().GetById(Memberid);

            if (memberHealthRecord is null) return null;

            return new HealthRecordViewModel()
            {
                BloodType = memberHealthRecord.BloodType,
                Height = memberHealthRecord.Height,
                Weight = memberHealthRecord.Weight,
                Note = memberHealthRecord.Note
            };
        }

        public MemberToUpdateViewModel? GetMemberForUpdate(int Memberid)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(Memberid);
            if (member is null) return null;
            return new MemberToUpdateViewModel()
            {
                Email = member.Email,
                Name = member.Name,
                Phone = member.Phone,
                photo = member.Photo,
                BuildingNumber = member.Address.BuildingNumber,
                City = member.Address.City,
                Street = member.Address.Street
                
            };
        }

        public bool UpdateMemberDetails(int Id, MemberToUpdateViewModel UpdatedMember)
        {
            try
            {
                if (IsEmailExists(UpdatedMember.Email) | IsPhoneExists(UpdatedMember.Phone)) return false;
                var repo = _unitOfWork.GetRepository<Member>();
                var Member = repo.GetById(Id);
                if (Member is null) return false;
                Member.Email = UpdatedMember.Email;
                Member.Phone = UpdatedMember.Phone;
                Member.Address.BuildingNumber = UpdatedMember.BuildingNumber;
                Member.Address.City = UpdatedMember.City;
                Member.Address.Street = UpdatedMember.Street;
                Member.UpdatedAt = DateTime.Now;
                 repo.Update(Member);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool RemoveMember(int Memberid)
        {
            var MemberRepo = _unitOfWork.GetRepository<Member>();
            

            var Member = MemberRepo.GetById(Memberid);
            if (Member is null) return false;
            var HasActiveMemberSessions = _unitOfWork.GetRepository<MemberSession>()
                .GetAll(X => X.MemberId == Memberid && X.Session.StartDate > DateTime.Now).Any();
            if (HasActiveMemberSessions) return false;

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
