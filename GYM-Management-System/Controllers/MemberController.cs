using GYM_Management_System.Services.Interfaces;
using GYM_Management_System.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;

namespace GYM_Management_System.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberService.GetAllAsync(ct);
            return View(members);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var memberDetails = await _memberService.GetMemberDetailsAsync(id, ct);
            if (memberDetails is null)
            {
                TempData["ErrorMessage"] = "Member not found!";
                return RedirectToAction(nameof(Index));
            }
            return View(memberDetails);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel createMember , CancellationToken ct = default)
        {
            if(!ModelState.IsValid) return View(createMember);

            var isCreated = await _memberService.CreateMemberAsync(createMember, ct);
            if(!isCreated)
            {
                ModelState.AddModelError(string.Empty, "Email or Phone already exists!");
                return View(createMember);
            }

            TempData["SuccessMessage"] = "Member created successfully!";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var memberToUpdate = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (memberToUpdate is null)
            {
                TempData["ErrorMessage"] = "Member not found!";
                return RedirectToAction(nameof(Index));
            }
            return View(memberToUpdate);
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id, EditMemberViewModel editMember, CancellationToken ct = default)
        {
            if(!ModelState.IsValid) return View(editMember);

            var isUpdated = await _memberService.UpdateMemberAsync(id, editMember, ct);
            
            if(!isUpdated)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member!\n(Email or Phone already exists)");
                return View(editMember);
            }

            TempData["SuccessMessage"] = "Member updated successfully!";
            return RedirectToAction(nameof(Details), new { id = id });
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberToDelete = await _memberService.GetMemberToDeleteAsync(id, ct);
            if (memberToDelete is null)
            {
                TempData["ErrorMessage"] = "Member not found!";
                return RedirectToAction(nameof(Index));
            }
            return View(memberToDelete);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        { 
            var isDeleted = await _memberService.DeleteMemberAsync(id, ct);
            if (!isDeleted)
            {
                TempData["ErrorMessage"] = "Failed to delete member!";
                return RedirectToAction(nameof(Delete), new { id = id });
            }

            TempData["SuccessMessage"] = "Member deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
