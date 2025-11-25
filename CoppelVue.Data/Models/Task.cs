using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoppelVue.Data.Models
{
    public class Task
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public DateTime Date { get; set; }
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public string Title { get; set; } = string.Empty;
        public int TaskStatusId { get; set; }
        public TaskStatus? TaskStatus { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime? DeletedOn { get; set; }

        public void Update(DateTime date, string title, string description, int statusId)
        {
            Date = date;
            Description = description;
            Title = title;
            TaskStatusId = statusId;
        }
    }
}
