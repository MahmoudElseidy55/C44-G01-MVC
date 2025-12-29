using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManegementPL.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }

        #region Get All Plans
        public ActionResult Index()
        {
            var Plans = planService.GetAllPlans();
            return View(Plans);
        }
        #endregion

        #region Plan Details
        public ActionResult Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessagr"] = "Invalid Id";
                return RedirectToAction(nameof(Index));
            }
            var Plan = planService.GetPlanById(id);
            if (Plan is null)
            {
                TempData["ErrorMessagr"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(Plan);
        }
        #endregion

        #region Edit
        public ActionResult Edit (int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Id";
                return RedirectToAction(nameof(Index));
            }
            var Plan = planService.GetPlanToUpdate(id);
            if (Plan is null)
            {
                TempData["ErrorMessage"] = "Plan Can Not Be Updated";
                return RedirectToAction(nameof(Index));
            }
            return View(Plan);
        }

        [HttpPost]
        public ActionResult Edit([FromRoute]int id , UpdatePlanViewModel updatedPlan)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("WrongData", "Check Data Validation");
                return View(updatedPlan);
            }
            var Result = planService.UpdatePlan(id, updatedPlan);
            if (Result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";

            }
            else
            {
                TempData["ErrorMessage"] = "Plan Can Not Be Updated";
            }
            return RedirectToAction(nameof(Index));

        }



        #endregion

        #region Activate 
        [HttpPost]
        public ActionResult Activate(int id)
        {
            var Result = planService.ToggleStatus(id);
            if (Result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Changed Plan Status";
            }
            return RedirectToAction(nameof(Index));

        }



        #endregion






    }
}