using System.ComponentModel.DataAnnotations.Schema;

namespace CoppelVue.Data.Models
{
    public class UserTask
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TaskId { get; set; }
        public Task Task { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime? DeletedOn { get; set; }
    }
}
