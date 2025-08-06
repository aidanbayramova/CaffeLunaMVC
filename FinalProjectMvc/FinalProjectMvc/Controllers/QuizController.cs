using FinalProjectMvc.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace FinalProjectMvc.Controllers
{
    public class QuizController : Controller
    {
        private readonly AppDbContext _context;

        public QuizController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Suallar və cavabları DB-dən çəkirik
            var questions = _context.Questions
                .Select(q => new
                {
                    Text = q.Text,
                    Options = q.Answers.Select(a => new
                    {
                        Text = a.Text,
                    }).ToList()
                }).ToList();

            // Coffee növlərini productlardan, hot və iced coffee kateqoriyalarından seçirik
            var coffeeTypes = _context.Products
                .Where(p => p.Category.Name == "Hot Coffee" || p.Category.Name == "Iced Coffee")
                .Select(p => new
                {
                    Title = p.Name,
                   
                })
                .ToList();

            var quizData = new
            {
                Questions = questions,
                CoffeeTypes = coffeeTypes
            };

            // JSON-a serialize edib ViewData-da göndəririk
            ViewData["QuizData"] = JsonConvert.SerializeObject(quizData);

            return View();
        }
    }
}

