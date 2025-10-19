using GymManagementDAL.Entities.Enums;

namespace GymManagementBLL.ViewModels.TrainerViewModels
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Photo { get; set; }
        public Gender Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string City { get; set; } = null!;
        public string Street { get; set; } = null!;
        public int BuildingNumber { get; set; }
        public string Specialties { get; set; }
    }
}
