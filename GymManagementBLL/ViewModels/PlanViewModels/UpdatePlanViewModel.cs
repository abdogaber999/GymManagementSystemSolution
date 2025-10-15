using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels.PlanViewModels
{
    internal class UpdatePlanViewModel
    {
        public String PlanName { get; set; } = null!;

        [Required(ErrorMessage = "Description Is Required ")]
        [StringLength(200,MinimumLength = 5, ErrorMessage = "Description Must Be Between 5 And 200 Char")]
        public String Description { get; set; } = null!;

        [Required(ErrorMessage = "Duration Days Is Required ")]
        [Range(1,365,ErrorMessage ="Duration Days Must Be Between 1 And 365")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price Is Required ")]
        [Range(0.11,10000,ErrorMessage ="Price Must Be Between 0.1 And 10000")]
        public decimal Price { get; set; }
    }
}
