using Crudestudiante.Data;
using Crudestudiante.DTOs;
using Crudestudiante.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Crudestudiante.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstudiantesController : ControllerBase
{
    private readonly AppDbContext _context;

    public EstudiantesController(AppDbContext context)
    {
        _context = context;
    }

    // Helper para convertir Entity -> DTO
    private static EstudianteReadDto ToReadDto(Estudiante e) => new()
    {
        Id = e.Id,
        Nombre = e.Nombre,
        Apellido = e.Apellido,
        FechaNacimiento = e.FechaNacimiento,
        Direccion = e.Direccion,
        Curso = e.Curso
    };

    // GET: api/estudiantes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EstudianteReadDto>>> GetAll()
    {
        var estudiantes = await _context.Estudiantes
            .Select(e => ToReadDto(e))
            .ToListAsync();

        return Ok(estudiantes);
    }

    // GET: api/estudiantes/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EstudianteReadDto>> GetById(int id)
    {
        var e = await _context.Estudiantes.FindAsync(id);
        if (e == null) return NotFound();

        return Ok(ToReadDto(e));
    }

    // POST: api/estudiantes
    [HttpPost]
    public async Task<ActionResult<EstudianteReadDto>> Create([FromBody] EstudianteCreateDto dto)
    {
        var e = new Estudiante
        {
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            FechaNacimiento = dto.FechaNacimiento,
            Direccion = dto.Direccion,
            Curso = dto.Curso
        };

        _context.Estudiantes.Add(e);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = e.Id }, ToReadDto(e));
    }

    // PUT: api/estudiantes/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] EstudianteUpdateDto dto)
    {
        var e = await _context.Estudiantes.FindAsync(id);
        if (e == null) return NotFound();

        e.Nombre = dto.Nombre;
        e.Apellido = dto.Apellido;
        e.FechaNacimiento = dto.FechaNacimiento;
        e.Direccion = dto.Direccion;
        e.Curso = dto.Curso;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/estudiantes/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var e = await _context.Estudiantes.FindAsync(id);
        if (e == null) return NotFound();

        _context.Estudiantes.Remove(e);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
