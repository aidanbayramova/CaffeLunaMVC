using FinalProjectMvc.Data;
using FinalProjectMvc.Models;
using FinalProjectMvc.ViewModels.Admin.Answer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectMvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AnswerController : Controller
    {
        private readonly AppDbContext _context;

        public AnswerController(AppDbContext context)
        {
            _context = context;
        }

        // 🔹 Answer List
        public async Task<IActionResult> Index()
        {
            var answers = await _context.Answers
                .Include(a => a.Question)
                .ToListAsync();

            return View(answers);
        }

        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> Create(int? questionId)
        {
            var vm = new AnswerCreateVM
            {
                QuestionId = questionId ?? 0,
                QuestionList = await _context.Questions.ToListAsync()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> Create(AnswerCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm.QuestionList = await _context.Questions.ToListAsync();
                return View(vm);
            }

            var answer = new Answer
            {
                Text = vm.Text,
                QuestionId = vm.QuestionId,
                CreateDate = DateTime.Now
            };

            _context.Answers.Add(answer);
            await _context.SaveChangesAsync();

            var question = await _context.Questions.FindAsync(vm.QuestionId);
            TempData["SuccessMessage"] = $"Answer created for: {question?.Text ?? "Unknown"}";

            return RedirectToAction(nameof(Index));
        }

        // 🔹 GET: Edit
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var answer = await _context.Answers.FindAsync(id);
            if (answer == null) return NotFound();

            var vm = new AnswerEditVM
            {
                Id = answer.Id,
                Text = answer.Text,
                QuestionId = answer.QuestionId,
                QuestionList = await _context.Questions.ToListAsync()
            };

            return View(vm);
        }

        // 🔹 POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> Edit(int id, AnswerEditVM vm)
        {
            if (id != vm.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                vm.QuestionList = await _context.Questions.ToListAsync();
                return View(vm);
            }

            var answer = await _context.Answers.FindAsync(id);
            if (answer == null) return NotFound();

            answer.Text = vm.Text;
            answer.QuestionId = vm.QuestionId;

            _context.Update(answer);
            await _context.SaveChangesAsync();

            var question = await _context.Questions.FindAsync(vm.QuestionId);
            TempData["SuccessMessage"] = $"Answer updated for: {question?.Text ?? "Unknown"}";

            return RedirectToAction(nameof(Index));
        }

        // 🔹 POST: Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var answer = await _context.Answers.FindAsync(id);
                if (answer == null)
                    return Json(new { error = "Answer not found." });

                _context.Answers.Remove(answer);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Answer deleted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { error = "An error occurred while deleting the answer: " + ex.Message });
            }
        }

        private bool AnswerExists(int id)
        {
            return _context.Answers.Any(e => e.Id == id);
        }
    }
}
