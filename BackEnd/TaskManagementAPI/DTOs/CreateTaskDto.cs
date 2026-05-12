using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.DTOs
{
    public class CreateTaskDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [MaxLength(100, ErrorMessage = "Title cannot be more than 100 characters.")]
        public string Title { get; set; } = "";

        [MaxLength(500, ErrorMessage = "Description cannot be more than 500 characters.")]
        public string Description { get; set; } = "";

        [Required(ErrorMessage = "Status is required.")]
        [RegularExpression("^(Pending|In Progress|Done)$", ErrorMessage = "Status must be Pending, In Progress, or Done.")]
        public string Status { get; set; } = "Pending";

        [Required(ErrorMessage = "Priority is required.")]
        [RegularExpression("^(Low|Medium|High)$", ErrorMessage = "Priority must be Low, Medium, or High.")]
        public string Priority { get; set; } = "Medium";
    }
}