using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Entities
{
    public class Member : GymUser
    {
        // JoinDate == CreatesAt Of BaseEntity
        public string? Photo { get; set; }

        #region RelationShips

        #region MemberHealthRecord
        public HealthRecord HealthRecord { get; set; } = null!;

        #endregion

        #region Member - MemberShips
        public ICollection<MemberShip> MemberShips { get; set; }= null!;
        #endregion

        #region Member - MemberSession
        public ICollection<MemberSession> MemberSessions { get; set; } = null!;
        #endregion
        #endregion
    }
}
