using GymManagementBLL.Services.Classses;
using GymManagementBLL.ViewModels.TrainerViewModels;
using GymManagementSystemBLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace GymManegementPL.Controllers
{
    [Authorize(Roles="SuperAdmin")]

    public class TrainerController : Controller
    {
        private readonly ITrainerService trainerService;

        public TrainerController( ITrainerService trainerService )
        {
            this.trainerService = trainerService;
        }

        #region GetAll Trainers 
        public ActionResult Index ()
        {
            var Trainers = trainerService.GetAllTrainers();

            return View( Trainers);
        }
        #endregion


        #region Trainer Data 
        public ActionResult TrainerDetails(int id)
        {
            if ( id <= 0 )
            {
                TempData["ErrorMessage"] = "Id not Valid";
                return RedirectToAction(nameof(Index));
            }
            var trainer = trainerService.GetTrainerDetails(id);
            if (trainer is null )
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View( trainer );
        }



        #endregion


        #region Create Trainer

        public ActionResult Create ()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateTrainer(CreateTrainerViewModel createdTrainer)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Ckeck Data And Missing Fields");
                return View(nameof(Create), createdTrainer);

            }
            bool Result = trainerService.CreateTrainer(createdTrainer);
            if (Result)
            {
                TempData["SuccessMessage"] = "Member Created Successfuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Failed To Create";
            }
            return RedirectToAction(nameof(Index));

        }


        #endregion


        #region Edit 

        public ActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Not Valid";
                RedirectToAction(nameof(Index));
            }
            var Trainer = trainerService.GetTrainerToUpdate(id);
            if (Trainer is null)
            {
                TempData["ErrorMessage"] = "Member not Found";
                RedirectToAction(nameof(Index));
            }
            return View(Trainer);
        }

        [HttpPost]
        public ActionResult Edit(int id , TrainerToUpdateViewModel ubdatedTrainer)
        {
            if (!ModelState.IsValid)
            {
                return View(ubdatedTrainer);
            }
            bool result = trainerService.UpdateTrainerDetails(ubdatedTrainer , id);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Updated Successfuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Failed To Update";
            }
            return RedirectToAction(nameof(Index));

        }

        #endregion


        #region Delete 

        public ActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Not Valid";
                RedirectToAction(nameof(Index));
            }

            var Trainer = trainerService.GetTrainerDetails(id);
            if (Trainer is null)
            {
                TempData["ErrorMessage"] = "Member not Found";
                RedirectToAction(nameof(Index));

            }
            ViewBag.TrainerId = id;
            ViewBag.TrainerName = Trainer?.Name;
            return View();
        }

        [HttpPost]
        public ActionResult DeleteConfirmed ([FromForm] int id)
        {
            var Result = trainerService.RemoveTrainer(id);
            if (Result)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Can Not Deleted";
            }
            return RedirectToAction(nameof(Index));
        }


        #endregion







    }
}
