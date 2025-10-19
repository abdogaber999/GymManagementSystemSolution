using GymManagementBLL.ViewModel.MemberViewModels;
using GymManagementBLL.ViewModels.MemberViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Interfaces
{
    internal interface IMemberService
    {
        IEnumerable<MemberViewModel> GetAllMembers();
        bool Createmember(CreateMemberViewModel createdMember);

        MemberViewModel GetMemberDetails(int Memberid);

        HealthRecordViewModel? GetMemberHealthRecordDetails(int Memberid);

        MemberToUpdateViewModel? GetMemberForUpdate(int Memberid);

        bool UpdateMemberDetails(int Id, MemberToUpdateViewModel UpdatedMember);
        bool RemoveMember(int Memberid);
    }
}
