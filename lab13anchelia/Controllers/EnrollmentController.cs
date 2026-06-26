using Microsoft.AspNetCore.Mvc;
using lab13anchelia.Data;
using lab13anchelia.Models;
using lab13anchelia.Requests;
using lab13anchelia.Responses;
using System.Linq;

namespace lab13anchelia.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LISTAR
        [HttpGet]
        public IActionResult Get()
        {
            var enrollments = _context.Enrollments
                .Select(e => new EnrollmentResponse
                {
                    IdEnrollment = e.IdEnrollment,
                    Student = e.Student.FirstName + " " + e.Student.LastName,
                    Course = e.Course.Name
                })
                .ToList();

            return Ok(enrollments);
        }

        // BUSCAR POR ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var enrollment = _context.Enrollments
                .Where(e => e.IdEnrollment == id)
                .Select(e => new EnrollmentResponse
                {
                    IdEnrollment = e.IdEnrollment,
                    Student = e.Student.FirstName + " " + e.Student.LastName,
                    Course = e.Course.Name
                })
                .FirstOrDefault();

            if (enrollment == null)
            {
                return NotFound("Matrícula no encontrada");
            }

            return Ok(enrollment);
        }

        // REGISTRAR
        [HttpPost]
        public IActionResult Post(EnrollmentRequest request)
        {
            Enrollment enrollment = new Enrollment();

            enrollment.StudentId = request.StudentId;
            enrollment.CourseId = request.CourseId;

            _context.Enrollments.Add(enrollment);
            _context.SaveChanges();

            return Ok("Matrícula registrada correctamente");
        }

        // ACTUALIZAR
        [HttpPut("{id}")]
        public IActionResult Put(int id, EnrollmentRequest request)
        {
            var enrollment = _context.Enrollments.FirstOrDefault(e => e.IdEnrollment == id);

            if (enrollment == null)
            {
                return NotFound("Matrícula no encontrada");
            }

            enrollment.StudentId = request.StudentId;
            enrollment.CourseId = request.CourseId;

            _context.SaveChanges();

            return Ok("Matrícula actualizada correctamente");
        }

        // ELIMINAR
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var enrollment = _context.Enrollments.FirstOrDefault(e => e.IdEnrollment == id);

            if (enrollment == null)
            {
                return NotFound("Matrícula no encontrada");
            }

            _context.Enrollments.Remove(enrollment);

            _context.SaveChanges();

            return Ok("Matrícula eliminada correctamente");
        }
    }
}