using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Data.Entities;
using TodoApp.Data.UnitOfWork;
using TodoApp.Web.Services;

namespace TodoApp.Web.Controllers
{
    [Authorize]
    public class TodoController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITimeTrackingService _timeTrackingService;

        public TodoController(IUnitOfWork unitOfWork, ITimeTrackingService timeTrackingService)
        {
            _unitOfWork = unitOfWork;
            _timeTrackingService = timeTrackingService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var todos = await _unitOfWork.TodoTasks.FindAsync(t => t.UserId == userId);
            var categories = await _unitOfWork.TodoTaskCategories.FindAsync(c => c.IsActive);
            var statuses = await _unitOfWork.TaskStatuses.FindAsync(s => s.IsActive);

            ViewBag.Categories = categories;
            ViewBag.Statuses = statuses;
            return View(todos);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string title, string? description, int? categoryId, DateTime? dueDate, int priority = 1)
        {
            if (string.IsNullOrEmpty(title))
            {
                TempData["Error"] = "Title is required.";
                return RedirectToAction("Index");
            }

            var userId = GetCurrentUserId();
            var todo = new TodoTask
            {
                Title = title,
                Description = description,
                CategoryId = categoryId,
                DueDate = dueDate,
                Priority = priority,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.TodoTasks.AddAsync(todo);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "وظیفه با موفقیت ایجاد شد.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, string title, string? description, int? categoryId, DateTime? dueDate, int priority = 1)
        {
            var userId = GetCurrentUserId();
            var todo = await _unitOfWork.TodoTasks.GetByIdAsync(id);

            if (todo == null || todo.UserId != userId)
            {
                TempData["Error"] = "وظیفه پیدا نشد";
                return RedirectToAction("Index");
            }

            todo.Title = title;
            todo.Description = description;
            todo.CategoryId = categoryId;
            todo.DueDate = dueDate;
            todo.Priority = priority;
            todo.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.TodoTasks.UpdateAsync(todo);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "وظیفه با موفقیت ویرایش شد";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int id, int statusId, string? notes = null)
        {
            var userId = GetCurrentUserId();
            var todo = await _unitOfWork.TodoTasks.GetByIdAsync(id);

            if (todo == null || todo.UserId != userId)
            {
                return Json(new { success = false, message = "وظیفه پیدا نشد" });
            }

            var success = await _timeTrackingService.ChangeTaskStatusAsync(id, statusId, notes);
            if (success)
            {
                var updatedTodo = await _unitOfWork.TodoTasks.GetByIdAsync(id);
                var status = await _unitOfWork.TaskStatuses.GetByIdAsync(statusId);

                return Json(new
                {
                    success = true,
                    statusId = statusId,
                    statusName = status?.Name,
                    statusColor = status?.Color,
                    totalWorkTime = updatedTodo?.TotalWorkTime?.ToString(@"hh\:mm")
                });
            }

            return Json(new { success = false, message = "خطا در تغییر وضعیت" });
        }

        [HttpPost]
        public async Task<IActionResult> ToggleComplete(int id)
        {
            var userId = GetCurrentUserId();
            var todo = await _unitOfWork.TodoTasks.GetByIdAsync(id);

            if (todo == null || todo.UserId != userId)
            {
                return Json(new { success = false, message = "وظیفه پیدا نشد" });
            }

            if (!todo.IsComplete)
            {
                var success = await _timeTrackingService.ChangeTaskStatusAsync(id, 3); // Done
                if (success)
                {
                    return Json(new { success = true, isComplete = true });
                }
            }
            else
            {
                var success = await _timeTrackingService.ChangeTaskStatusAsync(id, 1);
                if (success)
                {
                    return Json(new { success = true, isComplete = false });
                }
            }

            return Json(new { success = false, message = "خطا در تغییر وضعیت" });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();
            var todo = await _unitOfWork.TodoTasks.GetByIdAsync(id);

            if (todo == null || todo.UserId != userId)
            {
                TempData["Error"] = "وظیفه پیدا نشد";
                return RedirectToAction("Index");
            }

            await _unitOfWork.TodoTasks.DeleteAsync(todo);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "وظیفه با موفقیت حذف شد";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> GetTodo(int id)
        {
            var userId = GetCurrentUserId();
            var todo = await _unitOfWork.TodoTasks.GetByIdAsync(id);

            if (todo == null || todo.UserId != userId)
            {
                return Json(new { success = false, message = "وظیفه پیدا نشد" });
            }

            return Json(new
            {
                success = true,
                todo = new
                {
                    id = todo.Id,
                    title = todo.Title,
                    description = todo.Description,
                    categoryId = todo.CategoryId,
                    dueDate = todo.DueDate?.ToString("yyyy-MM-dd"),
                    priority = todo.Priority,
                    isComplete = todo.IsComplete,
                    statusId = todo.StatusId,
                    statusName = todo.Status?.Name,
                    statusColor = todo.Status?.Color,
                    totalWorkTime = todo.TotalWorkTime?.ToString(@"hh\:mm"),
                    startedAt = todo.StartedAt?.ToString("yyyy-MM-dd HH:mm"),
                    completedAt = todo.CompletedAt?.ToString("yyyy-MM-dd HH:mm")
                }
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetTaskTimeTrackings(int id)
        {
            var userId = GetCurrentUserId();
            var todo = await _unitOfWork.TodoTasks.GetByIdAsync(id);

            if (todo == null || todo.UserId != userId)
            {
                return Json(new { success = false, message = "وظیفه پیدا نشد" });
            }

            var trackings = await _timeTrackingService.GetTaskTimeTrackingsAsync(id);
            var trackingData = trackings.Select(t => new
            {
                id = t.Id,
                statusName = t.Status?.Name,
                statusColor = t.Status?.Color,
                startTime = t.StartTime.ToString("yyyy-MM-dd HH:mm"),
                endTime = t.EndTime?.ToString("yyyy-MM-dd HH:mm"),
                duration = t.Duration?.ToString(@"hh\:mm"),
                notes = t.Notes
            }).ToList();

            return Json(new { success = true, trackings = trackingData });
        }

        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        }
    }
}
