using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        #region GetAllPlans
        // Index

        public ActionResult Index()
        {
            var Plans = _planService.GetAllPlans();
            return View(Plans);
        }
        #endregion

        // Details
        public ActionResult Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Plan Id ";
                return RedirectToAction(nameof (Index));
            }

            var plan = _planService.GetPlanById(id);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan Not Found ";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        #region Edit Plan
        // GET : Edit
        public ActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Plan Id ";
                return RedirectToAction(nameof(Index));
            }

            var plan = _planService.GetPlanToUpdate(id);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan Can Not Be Updated ";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        // Post : Edit
        [HttpPost]
        public ActionResult Edit([FromRoute] int id, UpdatePlanViewModel UpdatedPlan)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("WrongData", "Check Data validation");
                return View(UpdatedPlan);
            }

            var result = _planService.UpdatePlan(id, UpdatedPlan);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan Failed To Update";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion

        // Activate

        [HttpPost]
        public ActionResult Activate(int id)
        { 
            var result = _planService.ToggleStatus(id);
            if (result)
            {
                TempData["SucssessMessage"] = "Plan Status Changed";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Change Plan Status";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
