using GymCore.DbContexts;
using GymManagment.DAL.Repositorities.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymCore.Controllers
{
    
    public class PlanController : Controller
    {
        //private readonly GymDbContext _DbContext;

        private readonly IPlanRepository planRepository;
        public PlanController(IPlanRepository planRepository)
        {
            this.planRepository = planRepository;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await planRepository.GetAllPlansAsync(ct:ct);
            return View(plans);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null)
                return RedirectToAction(nameof(Index));
            return View(plan);

        }

    }
}
