using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Employee
    {
        [Key]
        public int EmpID { get; set; }

        public string Name { get; set; }

        public string Password { get; set; }

        public decimal Salary { get; set; }

        public DateTime JoinDate { get; set; }

        public string Email { get; set; }

        public string PhoneNum { get; set; }

        [ForeignKey("Dept")]
        public int DeptID { get; set; }

        public Department? Dept { get; set; }
    }
}
