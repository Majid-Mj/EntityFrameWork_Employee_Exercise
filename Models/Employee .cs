using System.ComponentModel.DataAnnotations;

namespace EmployeeExercise_EF.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public DateTime JoiningDate { get; set; }

    }
}
