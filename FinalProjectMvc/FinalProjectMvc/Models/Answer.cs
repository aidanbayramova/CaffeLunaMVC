using System.ComponentModel.DataAnnotations;

namespace FinalProjectMvc.Models
{
    public class Answer : BaseEntity
    {

        [Required(ErrorMessage = "Answer text is required.")]
        public string Text { get; set; }

        [Required(ErrorMessage = "You must select a related question.")]
        [Display(Name = "Select Question")]
        public int QuestionId { get; set; }

        public Question Question { get; set; }
    }
}
