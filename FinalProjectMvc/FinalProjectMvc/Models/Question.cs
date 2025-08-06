using System.ComponentModel.DataAnnotations;

namespace FinalProjectMvc.Models
{
    public class Question : BaseEntity
    {
        [Required(ErrorMessage = "Enter the question text.")]
        public string Text { get; set; }
        public List<Answer>? Answers { get; set; } 
    }
}
