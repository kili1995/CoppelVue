using CoppelVue.Application.Catalog.TaskStatuses;
using System.ComponentModel.DataAnnotations;

namespace CoppelVue.Application.Catalog.Tasks
{
    public class TaskDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public string Title { get; set; } = string.Empty;
        public int TaskStatusId { get; set; }
        public TaskStatusDto? TaskStatus { get; set; }
    }
}
