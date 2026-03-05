using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

[ApiController]
[Route("api/[controller]")]
public class LibrosController : ControllerBase
{
    private LibroAppService service = new LibroAppService();

    [HttpGet]
    public List<Libro> Get()
    {
        return service.ObtenerTodos();
    }

    [HttpGet("{id}")]
    public ActionResult<Libro> Get(int id)
    {
        var libro = service.ObtenerPorId(id);

        if (libro == null)
            return NotFound();

        return libro;
    }

    [HttpPost]
    public IActionResult Post([FromBody] Libro libro)
    {
        if (service.Agregar(libro))
            return Ok();

        return BadRequest();
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] Libro libro)
    {
        if (service.Actualizar(id, libro))
            return Ok();

        return NotFound();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (service.Eliminar(id))
            return Ok();

        return NotFound();
    }
}