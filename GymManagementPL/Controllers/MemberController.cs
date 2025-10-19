using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    public class MemberController : Controller
    {
        public ActionResult Index(int id)
        {
            return RedirectToRoute("Trainers" , new { action = "GetTrainers" });
        }

        public ActionResult GetMembers(string name)
        { 
            return View();
        }
        public ActionResult CreateMember()
        { 
            return View();
        }
    }
}
