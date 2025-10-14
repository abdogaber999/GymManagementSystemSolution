using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Entities
{
    //1-1 Relationship with Member [Shared PK]
    public class HealthRecord : BaseEntity
    {
        public Decimal Height { get; set; }
        public Decimal Weight { get; set; }
        public string BloodType { get; set; }=null!;
        public string? Note { get; set; }
    }
}
