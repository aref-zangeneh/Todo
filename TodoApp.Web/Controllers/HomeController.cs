using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Data.UnitOfWork;
using TodoApp.Web.Models;

namespace TodoApp.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var todos = await _unitOfWork.TodoTasks.FindAsync(t => t.UserId == userId);
                var recentTodos = todos.OrderByDescending(t => t.CreatedAt).Take(5);
                ViewBag.RecentTodos = recentTodos;
                ViewBag.TotalTodos = todos.Count();
                ViewBag.CompletedTodos = todos.Count(t => t.IsComplete);
            }
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
