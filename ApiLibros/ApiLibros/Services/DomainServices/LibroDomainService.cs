public class LibroDomainService
{
    public bool ValidarLibro(Libro libro)
    {
        if (string.IsNullOrEmpty(libro.Titulo))
            return false;

        if (string.IsNullOrEmpty(libro.Autor))
            return false;

        if (libro.Anio <= 0)
            return false;

        return true;
    }
}