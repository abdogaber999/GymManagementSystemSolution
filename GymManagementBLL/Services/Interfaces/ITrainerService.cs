using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementBLL.ViewModels.TrainerViewModels;

namespace GymManagementBLL.Services.Interfaces
{
    public interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAllTrainers();
        bool CreateTrainer(CreateTrainerViewModel createdTrainer);
        TrainerViewModel? GetTrainerDetails(int trainerId);

        UpdateTrainerViewModel? GetTrainerToUpdate(int trainerId);
        bool UpdateTrainerDetails(UpdateTrainerViewModel  updatedTrainer , int trainerId);
        bool RemoveTrainer(int trainerId);         
    }
}
