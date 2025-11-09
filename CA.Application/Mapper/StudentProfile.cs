using AutoMapper;
using CA.Application.DTOs;
using CA.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CA.Application.Mapper
{
    public class StudentProfile : Profile
    {
        public StudentProfile()
        {
            CreateMap<StudentCreateDto, Student>();
            CreateMap<Student, StudentDto>();
        }
    }
}
