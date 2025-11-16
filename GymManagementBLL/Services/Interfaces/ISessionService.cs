using GymManagementBLL.ViewModels.SessionViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Interfaces
{
    public interface ISessionService
    {
        IEnumerable<SessionViewModel> GetAllSessions();
        
        SessionViewModel? GetSessionById(int sessionId);

        bool CreateSession(CreateSessionViewModel CreatedSession);

        UpdateSessionViewModel? GetSessionToUpdate(int sessionId);
        bool UpdateSession(int SessionId, UpdateSessionViewModel UpdatedSession);

        bool RemoveSession(int sessionId);

        IEnumerable<TrainerSelectViewModel> GetTrainerForDropDown();

        IEnumerable<CategorySelectViewModel> GetCategoryForDropDown();
    }
}
