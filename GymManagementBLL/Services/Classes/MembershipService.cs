using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MembershipViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using GymManagementDAL.Repositories.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
   public class MembershipService : IMembershipService
   {   
       private readonly IUnitOfWork _unitOfWork;
       private readonly IMapper _mapper;

       public MembershipService(IUnitOfWork unitOfWork, IMapper mapper)
            {
                _unitOfWork = unitOfWork;
                _mapper = mapper;
            }
       public IEnumerable<MembershipViewModel> GetAllMemberships()
            {
                var memberships = _unitOfWork.MembershipRepository.GetAllMembershipsWithMembersAndPlans(m => m.Status == "Active");
                var membershipViewModels = _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);

                return membershipViewModels;

            }

       public bool CreateMembership(CreateMembershipViewModel model)
            {
                if (!IsMemberExists(model.MemberId) || !IsPlanExists(model.PlanId) || HasActiveMembership(model.MemberId))
                    return false;

                var membershipRepo = _unitOfWork.GetRepository<MemberShip>();

                var membershipToCreate = _mapper.Map<MemberShip>(model);

                var plan = _unitOfWork.GetRepository<Plan>().GetById(model.PlanId);


                membershipToCreate.EndDate = DateTime.UtcNow.AddDays(plan!.DurationDays);

                membershipRepo.Add(membershipToCreate);

                return _unitOfWork.SaveChanges() > 0;
            }


       public bool DeleteMembership(int MemberId)
       {
           var membershipRepo = _unitOfWork.MembershipRepository;
           var membershipToDelete = membershipRepo.GetFirstOrDefault(m => m.MemberId == MemberId && m.Status == "Active");

           if (membershipToDelete is null)
               return false;

           membershipRepo.Delete(membershipToDelete);
           return _unitOfWork.SaveChanges() > 0;
       }

       public IEnumerable<PlanSelectListViewModel> GetPlansForDropDown()
            {
                var Plans = _unitOfWork.GetRepository<Plan>().GetAll(X => X.IsActive == true);
                return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(Plans);
            }
       public IEnumerable<MemberSelectListViewModel> GetMembersForDropDown()
            {
                var Members = _unitOfWork.GetRepository<Member>().GetAll();
                return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(Members);
            }


       #region Helper methods

            private bool IsMemberExists(int memberId)
                => _unitOfWork.GetRepository<Member>().GetById(memberId) is not null;

            private bool IsPlanExists(int planId)
                => _unitOfWork.GetRepository<Plan>().GetById(planId) is not null;
       
            private bool HasActiveMembership(int memberId)
            => _unitOfWork.MembershipRepository.GetAllMembershipsWithMembersAndPlans(m => m.Status == "Active" && m.MemberId == memberId).Any();

            #endregion

   }
}

