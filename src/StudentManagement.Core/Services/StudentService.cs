using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StudentManagement.Core.DTOs;
using StudentManagement.Core.Entities;
using StudentManagement.Core.Exceptions;
using StudentManagement.Core.Interfaces;

namespace StudentManagement.Core.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
        {
            var students = await _studentRepository.GetAllAsync();
            return students.Select(MapToDto).ToList();
        }

        public async Task<StudentDto?> GetStudentByIdAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id) 
                ?? throw new NotFoundException($"Student with ID {id} was not found.");
            return MapToDto(student);
        }

        public async Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto)
        {
            if (await _studentRepository.EmailExistsAsync(createStudentDto.Email))
            {
                throw new BadRequestException($"A student with the email '{createStudentDto.Email}' already exists.");
            }

            var student = new Student
            {
                Name = createStudentDto.Name.Trim(),
                Email = createStudentDto.Email.Trim().ToLower(),
                Age = createStudentDto.Age,
                Course = createStudentDto.Course.Trim()
            };

            var createdStudent = await _studentRepository.AddAsync(student);
            return MapToDto(createdStudent);
        }

        public async Task UpdateStudentAsync(int id, UpdateStudentDto updateStudentDto)
        {
            var existingStudent = await _studentRepository.GetByIdAsync(id) 
                ?? throw new NotFoundException($"Student with ID {id} was not found.");

            if (await _studentRepository.EmailExistsAsync(updateStudentDto.Email, id))
            {
                throw new BadRequestException($"A student with the email '{updateStudentDto.Email}' already exists.");
            }

            existingStudent.Name = updateStudentDto.Name.Trim();
            existingStudent.Email = updateStudentDto.Email.Trim().ToLower();
            existingStudent.Age = updateStudentDto.Age;
            existingStudent.Course = updateStudentDto.Course.Trim();

            await _studentRepository.UpdateAsync(existingStudent);
        }

        public async Task DeleteStudentAsync(int id)
        {
            if (!await _studentRepository.ExistsAsync(id))
            {
                throw new NotFoundException($"Student with ID {id} was not found.");
            }

            await _studentRepository.DeleteAsync(id);
        }

        private static StudentDto MapToDto(Student student)
        {
            return new StudentDto
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Age = student.Age,
                Course = student.Course,
                CreatedDate = student.CreatedDate
            };
        }
    }
}
