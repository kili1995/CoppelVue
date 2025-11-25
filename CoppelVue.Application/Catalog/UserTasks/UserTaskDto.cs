using CoppelVue.Application.Catalog.Tasks;

namespace CoppelVue.Application.Catalog.UserTasks
{
    public class UserTaskDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TaskId { get; set; }
        public TaskDto Task { get; set; }
    }
}