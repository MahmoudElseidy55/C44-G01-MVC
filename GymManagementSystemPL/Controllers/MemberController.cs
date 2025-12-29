using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace GymManegementPL.Controllers
{
    [Authorize (Roles = "SuperAdmin")]

    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }

        #region Get All Members
        public IActionResult Index()
        {
            var Members = memberService.GetAllMembers();
            return View(Members);
        }
        #endregion


        #region Member Data 
        public ActionResult MemberDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Not Valid";
                RedirectToAction(nameof(Index));
            }
            var Member = memberService.GetMemberDetails(id);
            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member not Found";
                RedirectToAction(nameof(Index));

            }
            return View(Member);
        } 


        public IActionResult HealthRecordDetails(int id)
        {
            if (id <= 0) RedirectToAction($"{nameof(Index)}");
            var HealthRecord = memberService.GetMemberHealthRecordDetails(id);
            if (HealthRecord is null) RedirectToAction("Index");
            return View(HealthRecord);
        }
        #endregion


        #region Create 

        public ActionResult Create ()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreatwMember (CreateMemberViewModel createdMember)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Ckeck Data And Missing Fields");
                return View(nameof(Create) , createdMember);
            }
            bool Result = memberService.CreateMember(createdMember);
            if (Result)
            {
                TempData["SuccessMessage"] = "Member Created Successfuly";
            }
            else
            {
                TempData["ErrorMesage"] = "Member Failed To Create";
            }
            return RedirectToAction(nameof(Index));

        }


        #endregion


        #region Edit Member 

        public ActionResult MemberEdit (int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Not Valid";
                RedirectToAction(nameof(Index));
            }
            var Member = memberService.GetMemberToUpdate(id);
            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member not Found";
                RedirectToAction(nameof(Index));
            }
            return View(Member);

        }

        [HttpPost]
        public ActionResult MemberEdit([FromRoute] int id , MemberToUpdateViewModel MemberToEdit)
        {
            if (!ModelState.IsValid)
                return View(MemberToEdit);
            bool Result = memberService.UpdateMemberDetails(id, MemberToEdit);
            if (Result)
            {
                TempData["SuccessMessage"] = "Member Updated Successfuly";
            }
            else
            {
                TempData["ErrorMesage"] = "Member Failed To Update";
            }
            return RedirectToAction(nameof (Index));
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

            var Member = memberService.GetMemberDetails(id);
            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member not Found";
                RedirectToAction(nameof(Index));

            }
            ViewBag.MemberId = id; 
            ViewBag.MemberName = Member?.Name; 
            return View();


        }

        [HttpPost]
        public ActionResult DeleteComfirmed ([FromForm] int id)
        {
           bool Result = memberService.RemoveMember(id);
            if (Result)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfuly";
            }
            else
            {
                TempData["ErrorMesage"] = "Member Can Not Deleted";
            }
            return RedirectToAction(nameof(Index));


        }


        #endregion














    }
}