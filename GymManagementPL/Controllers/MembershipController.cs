using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MembershipViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementPL.Controllers
{
    public class MembershipController(IMembershipService membershipService) : Controller
    {
        public IActionResult Index()
        {
            var memberships = membershipService.GetAllMemberships();
            return View(memberships);
        }

        public IActionResult Create()
        {
            LoadDropDowns();
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateMembershipViewModel model)
        {
            if (ModelState.IsValid)
            {

                var result = membershipService.CreateMembership(model);

                if (result)
                {
                    TempData["SuccessMessage"] = "Membership Created Successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ErrorMessage"] = "Membership Can Not Be Created";
                    return RedirectToAction("Index");

                }

            }

            TempData["ErrorMessage"] = "Creation Failed, Check The Data";
            LoadDropDowns();
            return View(model);
        }

        public IActionResult Cancel(int id)
        {
            var result = membershipService.DeleteMembership(id);

            if (result)
            {
                TempData["SuccessMessage"] = "Membership Deleted Successfully";
                return RedirectToAction("Index");
            }

            TempData["ErrorMessage"] = "Membership Can Not Be Deleted";
            return RedirectToAction("Index");

        }


        #region Helper Method

        public void LoadDropDowns()
        {
            var members = membershipService.GetMembersForDropDown();
            var plans = membershipService.GetPlansForDropDown();

            ViewBag.Members = new SelectList(members, "Id", "Name");
            ViewBag.Plans = new SelectList(plans, "Id", "Name");

        }

        #endregion
    }
}
