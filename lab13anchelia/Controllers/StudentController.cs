using Microsoft.AspNetCore.Mvc;
using lab13anchelia.Data;
using lab13anchelia.Models;
using lab13anchelia.Requests;
using System.Linq;

namespace lab13anchelia.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Registrar estudiante
        [HttpPost]
        public IActionResult Post(StudentRequest request)
        {
            Student student = new Student();

            student.GradeId = request.GradeId;
            student.FirstName = request.FirstName;
            student.LastName = request.LastName;
            student.Phone = request.Phone;
            student.Email = request.Email;

            _context.Students.Add(student);
            _context.SaveChanges();

            return Ok("Estudiante registrado correctamente");
        }

        // PUNTO 8
        [HttpGet("Buscar")]
        public IActionResult Buscar(string texto)
        {
            var estudiantes = _context.Students
                .Where(s =>
                    s.FirstName.Contains(texto) ||
                    s.LastName.Contains(texto) ||
                    (s.Email != null && s.Email.Contains(texto))
                )
                .OrderByDescending(s => s.LastName)
                .Select(s => new
                {
                    s.IdStudent,
                    s.FirstName,
                    s.LastName,
                    s.Phone,
                    s.Email,
                    s.GradeId
                })
                .ToList();

            return Ok(estudiantes);
        }

        // PUNTO 9
        [HttpGet("BuscarPorNombreYGrado")]
        public IActionResult BuscarPorNombreYGrado(string nombre, int grado)
        {
            var estudiantes = _context.Students
                .Where(s =>
                    s.FirstName.Contains(nombre) &&
                    s.GradeId == grado
                )
                .OrderByDescending(s => s.FirstName)
                .Select(s => new
                {
                    s.IdStudent,
                    s.FirstName,
                    s.LastName,
                    s.Phone,
                    s.Email,
                    Grado = s.Grade.Name,
                    Descripcion = s.Grade.Description
                })
                .ToList();

            return Ok(estudiantes);
        }
    }
}