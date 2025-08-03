using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public StudentController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/student
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetStudents()
    {
        var students = await _context.Students.ToListAsync();
        return students.Select(s => new
        {
            s.Id,
            NamaLengkap = $"{s.NamaDepan} {s.NamaBelakang}".Trim(),
            Usia = DateTime.Now.Year - s.TanggalLahir.Year
        }).ToList();
    }

    // POST: api/student
    [HttpPost]
    public async Task<ActionResult<Student>> CreateStudent(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetStudents), new { id = student.Id }, student);
    }

    // PUT: api/student/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStudent(string id, Student updatedStudent)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null) return NotFound();

        student.NamaDepan = updatedStudent.NamaDepan;
        student.NamaBelakang = updatedStudent.NamaBelakang;
        student.TanggalLahir = updatedStudent.TanggalLahir;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/student/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudent(string id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null) return NotFound();

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
