using FinalProjectMvc.Models;
using System.ComponentModel.DataAnnotations;

namespace FinalProjectMvc.ViewModels.Admin.Answer
{
    public class AnswerVM
    {
        public int? Id { get; set; } 

        [Required(ErrorMessage = "Answer text is required.")]
        public string Text { get; set; }

        [Required(ErrorMessage = "You must select a related question.")]
        [Display(Name = "Select Question")]
        public int QuestionId { get; set; }

        public List<Question> QuestionList { get; set; } = new();
    }
}
