using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Moq;
using StudentManagement.Core.DTOs;
using StudentManagement.Core.Entities;
using StudentManagement.Core.Exceptions;
using StudentManagement.Core.Interfaces;
using StudentManagement.Core.Services;
using Xunit;

namespace StudentManagement.Tests.Services
{
    public class StudentServiceTests
    {
        private readonly Mock<IStudentRepository> _mockRepo;
        private readonly StudentService _studentService;

        public StudentServiceTests()
        {
            _mockRepo = new Mock<IStudentRepository>();
            _studentService = new StudentService(_mockRepo.Object);
        }

        [Fact]
        public async Task GetAllStudentsAsync_ShouldReturnAllStudents_WhenStudentsExist()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "Alice", Email = "alice@example.com", Age = 20, Course = "CS" },
                new Student { Id = 2, Name = "Bob", Email = "bob@example.com", Age = 22, Course = "IT" }
            };

            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(students);

            // Act
            var result = await _studentService.GetAllStudentsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Equal("alice@example.com", result.First().Email);
            _mockRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetStudentByIdAsync_ShouldReturnStudent_WhenStudentExists()
        {
            // Arrange
            var student = new Student { Id = 1, Name = "Alice", Email = "alice@example.com", Age = 20, Course = "CS" };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(student);

            // Act
            var result = await _studentService.GetStudentByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Alice", result.Name);
            _mockRepo.Verify(r => r.GetByIdAsync(1), Times.Once);
        }

        [Fact]
        public async Task GetStudentByIdAsync_ShouldThrowNotFoundException_WhenStudentDoesNotExist()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Student?)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _studentService.GetStudentByIdAsync(1));
        }

        [Fact]
        public async Task CreateStudentAsync_ShouldCreateStudent_WhenEmailIsUnique()
        {
            // Arrange
            var createDto = new CreateStudentDto { Name = "Charlie", Email = "charlie@example.com", Age = 21, Course = "IT" };
            var savedStudent = new Student { Id = 3, Name = "Charlie", Email = "charlie@example.com", Age = 21, Course = "IT" };

            _mockRepo.Setup(r => r.EmailExistsAsync("charlie@example.com", null)).ReturnsAsync(false);
            _mockRepo.Setup(r => r.AddAsync(It.IsAny<Student>())).ReturnsAsync(savedStudent);

            // Act
            var result = await _studentService.CreateStudentAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Id);
            Assert.Equal("Charlie", result.Name);
            _mockRepo.Verify(r => r.EmailExistsAsync("charlie@example.com", null), Times.Once);
            _mockRepo.Verify(r => r.AddAsync(It.IsAny<Student>()), Times.Once);
        }

        [Fact]
        public async Task CreateStudentAsync_ShouldThrowBadRequestException_WhenEmailAlreadyExists()
        {
            // Arrange
            var createDto = new CreateStudentDto { Name = "Charlie", Email = "charlie@example.com", Age = 21, Course = "IT" };
            _mockRepo.Setup(r => r.EmailExistsAsync("charlie@example.com", null)).ReturnsAsync(true);

            // Act & Assert
            await Assert.ThrowsAsync<BadRequestException>(() => _studentService.CreateStudentAsync(createDto));
            _mockRepo.Verify(r => r.AddAsync(It.IsAny<Student>()), Times.Never);
        }

        [Fact]
        public async Task UpdateStudentAsync_ShouldUpdate_WhenStudentExistsAndEmailIsUnique()
        {
            // Arrange
            var existing = new Student { Id = 1, Name = "Alice", Email = "alice@example.com", Age = 20, Course = "CS" };
            var updateDto = new UpdateStudentDto { Name = "Alice New", Email = "alice.new@example.com", Age = 21, Course = "CS" };

            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
            _mockRepo.Setup(r => r.EmailExistsAsync("alice.new@example.com", 1)).ReturnsAsync(false);
            _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Student>())).Returns(Task.CompletedTask);

            // Act
            await _studentService.UpdateStudentAsync(1, updateDto);

            // Assert
            _mockRepo.Verify(r => r.UpdateAsync(It.Is<Student>(s => s.Name == "Alice New" && s.Email == "alice.new@example.com" && s.Age == 21)), Times.Once);
        }

        [Fact]
        public async Task DeleteStudentAsync_ShouldDelete_WhenStudentExists()
        {
            // Arrange
            _mockRepo.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
            _mockRepo.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);

            // Act
            await _studentService.DeleteStudentAsync(1);

            // Assert
            _mockRepo.Verify(r => r.DeleteAsync(1), Times.Once);
        }

        [Fact]
        public async Task DeleteStudentAsync_ShouldThrowNotFoundException_WhenStudentDoesNotExist()
        {
            // Arrange
            _mockRepo.Setup(r => r.ExistsAsync(1)).ReturnsAsync(false);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _studentService.DeleteStudentAsync(1));
            _mockRepo.Verify(r => r.DeleteAsync(1), Times.Never);
        }
    }
}
