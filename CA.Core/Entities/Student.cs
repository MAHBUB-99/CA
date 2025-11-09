using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CA.Core.Entities
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Student Name is required")]
        public required string Name { get; set; } 

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Format")]
        public required string Email { get; set; }
    }
}
