using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CA.Application.DTOs
{
    public class StudentCreateDto
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
    }
}
