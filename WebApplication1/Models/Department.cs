using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Department
    {
        [Key]
        public int DeptID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public List<Employee>? Employees { get; set; }
    }
}
