using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.TrainerViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        #region Get All Trainers
        // Get: Trainer/Index
        public IActionResult Index()
        {
            var trainers = _trainerService.GetAllTrainers();
            return View(trainers);
        }
        #endregion

        #region Create Trainer
        // GET : Trainer/Create
        public IActionResult Create()
        {
            return View();
        }
        //Post: Trainer/Create
       [HttpPost]
        public IActionResult CreateTrainer(CreateTrainerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataMissed", "Check Missing Field");
                return View(nameof(Create), model);
            }

            var result = _trainerService.CreateTrainer(model);

            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Created Successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Trainer Failed To Create , Phone Number Or Email Already Exists";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Trainer Details
        //GET: Trainer/Details/5
        public IActionResult Details(int id)
        {
            if (id <=0)
            {
                TempData["ErrorMessage"] = "Invalid Trainer Id";
                return RedirectToAction(nameof(Index));
            }
            var trainer =_trainerService.GetTrainerDetails(id);

            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found.";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }
        #endregion

        #region Edit Trainer

        public IActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Trainer Id";
                return RedirectToAction(nameof(Index));
            }
            var trainer = _trainerService.GetTrainerToUpdate(id);

            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        // POST: Trainer/Edit/5
        [HttpPost]

        public IActionResult Edit([FromRoute] int id, UpdateTrainerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataMissed", "Check Missing Field");
                return View(model);
            }
            var result = _trainerService.UpdateTrainerDetails(model, id);

            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Updated Successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Trainer Failed To Update";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete Trainer
        // GET: Trainer/Delete/5
        public IActionResult Delete(int id)
        {

            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Trainer Id";
                return RedirectToAction(nameof(Index));
            }

            var trainer = _trainerService.GetTrainerDetails(id);

            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.TrainerId = trainer.Id;
            return View();
        }

        // Post: Trainer/DeleteConfirmed
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var result = _trainerService.RemoveTrainer(id);

            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Delete Trainer";
            }

            return RedirectToAction(nameof(Index));
        }



        #endregion
    }
}
