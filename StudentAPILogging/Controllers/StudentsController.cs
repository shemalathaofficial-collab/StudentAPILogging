
using Microsoft.AspNetCore.Mvc;
using StudentAPILogging.Models;

namespace StudentAPILogging.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Anbu", Department = "IT", Age = 21 },
            new Student { Id = 2, Name = "Babu", Department = "CSE", Age = 22 },
            new Student { Id = 3, Name = "Chitra", Department = "ECE", Age = 20 }
        };

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAllStudents()
        {
            try
            {
                _logger.LogInformation("Fetching all students");

                return Ok(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching students");

                return StatusCode(500, "Internal server error");
            }
        }
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                _logger.LogWarning("Student with ID {Id} not found", id);

                return NotFound("Student not found");
            }

            _logger.LogInformation("Student with ID {Id} retrieved successfully", id);

            return Ok(student);
        }
    }
}
