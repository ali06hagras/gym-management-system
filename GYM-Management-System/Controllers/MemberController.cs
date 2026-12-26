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
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberService.GetAllAsync(ct);
            return View(members);
        }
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
    }
}
