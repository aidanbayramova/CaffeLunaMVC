using FinalProjectMvc.Data;
using FinalProjectMvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectMvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class QuestionController : Controller
    {
        private readonly AppDbContext _context;

        public QuestionController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var questions = await _context.Questions
                    .Include(q => q.Answers)
                    .OrderBy(q => q.Id)
                    .ToListAsync();
                return View(questions);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading questions: " + ex.Message;
                return View(new List<Question>());
            }
        }

        [Authorize(Roles = "Admin,SuperAdmin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Question question)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Questions.Add(question);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Question created successfully!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error creating question: " + ex.Message);
                }
            }

            return View(question);
        }
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Edit(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null)
            {
                TempData["ErrorMessage"] = "Question not found.";
                return RedirectToAction("Index");
            }
            return View(question);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Edit(int id, Question updated)
        {
            if (id != updated.Id)
            {
                TempData["ErrorMessage"] = "Invalid question ID.";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(updated);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Question updated successfully!";
                    return RedirectToAction("Index");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!QuestionExists(updated.Id))
                    {
                        TempData["ErrorMessage"] = "Question no longer exists.";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error updating question: " + ex.Message);
                }
            }
            return View(updated);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var question = await _context.Questions
                    .Include(q => q.Answers)
                    .FirstOrDefaultAsync(q => q.Id == id);

                if (question == null)
                {
                    return NotFound(new { error = "Question not found" });
                }

                if (question.Answers != null && question.Answers.Any())
                {
                    _context.Answers.RemoveRange(question.Answers);
                }

                _context.Questions.Remove(question);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Error deleting question: " + ex.Message });
            }
        }

        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Detail(int id)
        {
            var question = await _context.Questions
                .Include(q => q.Answers)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null)
            {
                TempData["ErrorMessage"] = "Question not found.";
                return RedirectToAction("Index");
            }

            return View(question);
        }

        private bool QuestionExists(int id)
        {
            return _context.Questions.Any(e => e.Id == id);
        }
    }
}