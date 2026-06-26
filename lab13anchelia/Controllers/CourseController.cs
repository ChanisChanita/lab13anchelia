using Microsoft.AspNetCore.Mvc;
using lab13anchelia.Data;
using lab13anchelia.Models;
using lab13anchelia.Requests;
using lab13anchelia.Responses;
using System.Linq;

namespace lab13anchelia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CourseController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var courses = _context.Courses
                .Where(c => c.Active)
                .Select(c => new CourseResponse
                {
                    IdCourse = c.IdCourse,
                    Name = c.Name,
                    Credit = c.Credit
                })
                .ToList();

            return Ok(courses);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var course = _context.Courses
                .Where(c => c.IdCourse == id && c.Active)
                .Select(c => new CourseResponse
                {
                    IdCourse = c.IdCourse,
                    Name = c.Name,
                    Credit = c.Credit
                })
                .FirstOrDefault();

            if (course == null)
            {
                return NotFound("Curso no encontrado");
            }

            return Ok(course);
        }

        [HttpPost]
        public IActionResult Post(CourseRequest request)
        {
            Course course = new Course();

            course.Name = request.Name;
            course.Credit = request.Credit;
            course.Active = true;

            _context.Courses.Add(course);
            _context.SaveChanges();

            return Ok("Curso registrado correctamente");
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, CourseRequest request)
        {
            var course = _context.Courses.FirstOrDefault(c => c.IdCourse == id && c.Active);

            if (course == null)
            {
                return NotFound("Curso no encontrado");
            }

            course.Name = request.Name;
            course.Credit = request.Credit;

            _context.SaveChanges();

            return Ok("Curso actualizado correctamente");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var course = _context.Courses.FirstOrDefault(c => c.IdCourse == id && c.Active);

            if (course == null)
            {
                return NotFound("Curso no encontrado");
            }

            course.Active = false;

            _context.SaveChanges();

            return Ok("Curso eliminado correctamente");
        }
    }
}