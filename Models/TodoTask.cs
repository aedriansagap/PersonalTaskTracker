using System.ComponentModel.DataAnnotations;
namespace PersonalTaskTracker.Models
{
    public class TodoTask
    {
        public int Id { get; set; }


        [Required]
        [MaxLength(100)]
        public string Title { get; set; }

        public string Description { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }

}