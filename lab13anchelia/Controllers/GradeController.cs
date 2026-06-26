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
    public class GradeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GradeController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var grades = _context.Grades
                .Where(g => g.Active)
                .Select(g => new GradeResponse
                {
                    IdGrade = g.IdGrade,
                    Name = g.Name,
                    Description = g.Description
                })
                .ToList();

            return Ok(grades);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var grade = _context.Grades
                .Where(g => g.IdGrade == id && g.Active)
                .Select(g => new GradeResponse
                {
                    IdGrade = g.IdGrade,
                    Name = g.Name,
                    Description = g.Description
                })
                .FirstOrDefault();

            if (grade == null)
            {
                return NotFound("Grado no encontrado");
            }

            return Ok(grade);
        }

        [HttpPost]
        public IActionResult Post(GradeRequest request)
        {
            Grade grade = new Grade();

            grade.Name = request.Name;
            grade.Description = request.Description;
            grade.Active = true;

            _context.Grades.Add(grade);
            _context.SaveChanges();

            return Ok("Grado registrado correctamente");
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, GradeRequest request)
        {
            var grade = _context.Grades.FirstOrDefault(g => g.IdGrade == id && g.Active);

            if (grade == null)
            {
                return NotFound("Grado no encontrado");
            }

            grade.Name = request.Name;
            grade.Description = request.Description;

            _context.SaveChanges();

            return Ok("Grado actualizado correctamente");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var grade = _context.Grades.FirstOrDefault(g => g.IdGrade == id && g.Active);

            if (grade == null)
            {
                return NotFound("Grado no encontrado");
            }

            grade.Active = false;

            _context.SaveChanges();

            return Ok("Grado eliminado correctamente");
        }
    }
}