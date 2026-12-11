
using Microsoft.AspNetCore.Mvc;
using StudentDirectoryApi.Models;

namespace StudentDirectoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        // Constructor injection
        public StudentsController(
            ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        // In-memory student storage
        private static List<Student> students = new List<Student>
        {
            new Student
            {
                Id = 1,
                Name = "Naveen",
                Department = "CSE"
            },

            new Student
            {
                Id = 2,
                Name = "Arun",
                Department = "ECE"
            },

            new Student
            {
                Id = 3,
                Name = "Priya",
                Department = "IT"
            }
        };

        // GET: api/students
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(students);
        }


        // GET: api/students/{id}
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            try
            {
                var student = students.FirstOrDefault(
                    s => s.Id == id
                );

                if (student == null)
                {
                    // Warning log
                    _logger.LogWarning(
                        "Student with ID {StudentId} was not found",
                        id
                    );

                    return NotFound("Student not found");
                }

                // Information log
                _logger.LogInformation(
                    "Student with ID {StudentId} retrieved successfully",
                    id
                );

                return Ok(student);
            }
            catch (Exception ex)
            {
                // Error log
                _logger.LogError(
                    ex,
                    "Unexpected error while retrieving student with ID {StudentId}",
                    id
                );

                return StatusCode(
                    500,
                    "An unexpected error occurred"
                );
            }
        }


        // POST: api/students
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            students.Add(student);

            _logger.LogInformation(
                "New student with ID {StudentId} was added",
                student.Id
            );

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                student
            );
        }


        // DELETE: api/students/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(
                s => s.Id == id
            );

            if (student == null)
            {
                _logger.LogWarning(
                    "Cannot delete student. ID {StudentId} was not found",
                    id
                );

                return NotFound("Student not found");
            }

            students.Remove(student);

            _logger.LogInformation(
                "Student with ID {StudentId} was deleted",
                id
            );

            return Ok("Student deleted successfully");
        }
    }
}
