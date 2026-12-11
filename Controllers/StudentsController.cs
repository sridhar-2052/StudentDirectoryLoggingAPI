
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using StudentDirectoryLoggingAPI.Models;

namespace StudentDirectoryLoggingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        private static readonly List<Student> students = new()
        {
            new Student
            {
                Id = 1,
                Name = "Arun",
                Department = "Computer Science"
            },
            new Student
            {
                Id = 2,
                Name = "Priya",
                Department = "Information Technology"
            },
            new Student
            {
                Id = 3,
                Name = "Karthik",
                Department = "Mechanical"
            }
        };

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(students);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetStudentById(int id)
        {
            try
            {
                var student = students.FirstOrDefault(s => s.Id == id);

                if (student == null)
                {
                    _logger.LogWarning(
                        "Student with ID {StudentId} was not found.",
                        id);

                    return NotFound("Student not found.");
                }

                _logger.LogInformation(
                    "Successfully retrieved student with ID {StudentId}.",
                    id);

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error while retrieving student with ID {StudentId}.",
                    id);

                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpGet("test-error")]
        public IActionResult TestError()
        {
            try
            {
                throw new InvalidOperationException(
                    "This is a simulated error for logging demonstration.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error occurred during the error test.");

                return StatusCode(
                    500,
                    "An unexpected error occurred.");
            }
        }
    }
}
