using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Data.Entities;
using TodoApp.Data.UnitOfWork;

namespace TodoApp.Web.Controllers
{
    [Authorize]
    public class CategoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _unitOfWork.TodoTaskCategories.FindAsync(c => c.IsActive);
            return View(categories);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string title, string? description, string color)
        {
            if (string.IsNullOrEmpty(title))
            {
                TempData["Error"] = "Title is required.";
                return RedirectToAction("Index");
            }

            var category = new TodoTaskCategory
            {
                Title = title,
                Description = description,
                Color = string.IsNullOrEmpty(color) ? "#007bff" : color,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _unitOfWork.TodoTaskCategories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "دسته‌بندی با موفقیت ایجاد شد.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, string title, string? description, string color)
        {
            var category = await _unitOfWork.TodoTaskCategories.GetByIdAsync(id);

            if (category == null)
            {
                TempData["Error"] = "Category not found.";
                return RedirectToAction("Index");
            }

            category.Title = title;
            category.Description = description;
            category.Color = string.IsNullOrEmpty(color) ? "#007bff" : color;

            await _unitOfWork.TodoTaskCategories.UpdateAsync(category);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "Category updated successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _unitOfWork.TodoTaskCategories.GetByIdAsync(id);

            if (category == null)
            {
                TempData["Error"] = "Category not found.";
                return RedirectToAction("Index");
            }

            // Check if category is being used by any todos
            var todosUsingCategory = await _unitOfWork.TodoTasks.FindAsync(t => t.CategoryId == id);
            if (todosUsingCategory.Any())
            {
                TempData["Error"] = "Cannot delete category that is being used by todos.";
                return RedirectToAction("Index");
            }

            category.IsActive = false;
            await _unitOfWork.TodoTaskCategories.UpdateAsync(category);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "Category deleted successfully.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> GetCategory(int id)
        {
            var category = await _unitOfWork.TodoTaskCategories.GetByIdAsync(id);

            if (category == null)
            {
                return Json(new { success = false, message = "Category not found." });
            }

            return Json(new
            {
                success = true,
                category = new
                {
                    id = category.Id,
                    title = category.Title,
                    description = category.Description,
                    color = category.Color
                }
            });
        }
    }
}

