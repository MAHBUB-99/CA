using CA.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CA.Application.IService
{
    public interface IStudentService
    {
        Task<StudentDto> CreateStudentAsync(StudentCreateDto studentCreateDto);
    }
}
