using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectDb.Models
{
    public class ProjectEmployee
    {
        public int ProjectId { get; set; }

        public int EmployeeId { get; set; }

        // Navigation properties
        [ForeignKey("ProjectId")]
        public Project Project { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee Employee { get; set; }
    }
}
