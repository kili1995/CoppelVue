using System.ComponentModel.DataAnnotations;
using CoppelVue.Application.Catalog.UserTasks;

namespace CoppelVue.Application.Catalog.Users
{
    public class UserDto
    {
        public int Id { get; set; }
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public List<UserTaskDto> AssignedTasks { get; set; }
    }
}