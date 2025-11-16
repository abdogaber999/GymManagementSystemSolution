using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbcontexts ;
        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbcontexts = dbContext;
        }
        public IEnumerable<Session> GetAllSessionsWithTrainerAndCategory()
        {
            return _dbcontexts.Sessions
                .Include(X => X.Trainer)
                .Include(X => X.Category)
                .ToList();
        }

        public int GetCountOfBookedSlots(int sessionId)
        {
            return _dbcontexts.MemberSessions
                .Count(X => X.SessionId == sessionId);
        }

        public Session? GetSessionWithTrainerAndCategory(int sessionId)
        {
            return _dbcontexts.Sessions
                .Include(X => X.Trainer)
                .Include(X => X.Category)
                .FirstOrDefault(X => X.Id == sessionId);
        }
    }
}
