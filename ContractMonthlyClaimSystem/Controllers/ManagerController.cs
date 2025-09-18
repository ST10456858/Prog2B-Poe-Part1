using Microsoft.AspNetCore.Mvc;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class ManagerController : Controller
    {
        public IActionResult VerifyClaim()
        {
            return View();
        }

        public IActionResult ApproveClaim()
        {
            return View();
        }
    }
}