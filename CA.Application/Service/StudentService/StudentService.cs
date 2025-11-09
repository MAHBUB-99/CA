using AutoMapper;
using CA.Application.DTOs;
using CA.Application.IRepository;
using CA.Application.IService;
using CA.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CA.Application.Service.StudentService
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IMapper _mapper;
        public StudentService(IStudentRepository studentRepository,IMapper mapper)
        {
            _studentRepository = studentRepository;
            _mapper = mapper;
        }

        public async Task<StudentDto> CreateStudentAsync(StudentCreateDto studentCreateDto)
        {
            var student = _mapper.Map<Student>(studentCreateDto);
            var createdStudent =await _studentRepository.AddAsync(student);
            var studentDto = _mapper.Map<StudentDto>(createdStudent);
            return studentDto;
        }
    }
}
