using CA.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CA.Application.IRepository
{
    public interface IStudentRepository
    {
        Task<Student> AddAsync(Student student);
    }
}
