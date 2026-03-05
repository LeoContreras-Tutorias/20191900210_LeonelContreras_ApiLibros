using System.Collections.Generic;
using System.Linq;

public class LibroAppService
{
    private List<Libro> libros;

    private LibroDomainService domainService;

    public LibroAppService()
    {
        domainService = new LibroDomainService();

        libros = new List<Libro>
        {
            new Libro{ Id = 1, Titulo = "1984", Autor = "George Orwell", Anio = 1949 },
            new Libro{ Id = 2, Titulo = "El Hobbit", Autor = "J.R.R Tolkien", Anio = 1937 },
            new Libro{ Id = 3, Titulo = "Dune", Autor = "Frank Herbert", Anio = 1965 },
            new Libro{ Id = 4, Titulo = "Fahrenheit 451", Autor = "Ray Bradbury", Anio = 1953 },
            new Libro{ Id = 5, Titulo = "Dracula", Autor = "Bram Stoker", Anio = 1897 }
        };
    }

    public List<Libro> ObtenerTodos()
    {
        return libros;
    }

    public Libro ObtenerPorId(int id)
    {
        return libros.FirstOrDefault(x => x.Id == id);
    }

    public bool Agregar(Libro libro)
    {
        if (!domainService.ValidarLibro(libro))
            return false;

        libros.Add(libro);
        return true;
    }

    public bool Actualizar(int id, Libro libro)
    {
        var existente = libros.FirstOrDefault(x => x.Id == id);

        if (existente == null)
            return false;

        existente.Titulo = libro.Titulo;
        existente.Autor = libro.Autor;
        existente.Anio = libro.Anio;

        return true;
    }

    public bool Eliminar(int id)
    {
        var libro = libros.FirstOrDefault(x => x.Id == id);

        if (libro == null)
            return false;

        libros.Remove(libro);
        return true;
    }
}