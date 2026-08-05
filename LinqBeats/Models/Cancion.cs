namespace LinqBeats.Models;

public class Cancion
{
    public Guid Id { get; init; }
    public string Titulo { get; set; }
    public string Artista { get; set; }
    public string Genero { get; set; }           // agrupar
    public int DuracionSegundos { get; set; }    // ordenar, Min/Max
    public int Reproducciones { get; set; }      // Sum, OrderByDescending
    public double Calificacion { get; set; }     // Average
    public DateTime FechaLanzamiento { get; set; }
    public bool EsExplicita { get; set; }        // Any, All
    public List<string> Etiquetas { get; set; }  // SelectMany (después)

    public Cancion(
        string titulo,
        string artista,
        string genero,
        int duracionSegundos,
        int reproducciones,
        double calificacion,
        DateTime fechaLanzamiento,
        bool esExplicita,
        List<string>? etiquetas = null)
    {
        Id = Guid.NewGuid();
        Titulo = titulo;
        Artista = artista;
        Genero = genero;
        DuracionSegundos = duracionSegundos;
        Reproducciones = reproducciones;
        Calificacion = calificacion;
        FechaLanzamiento = fechaLanzamiento;
        EsExplicita = esExplicita;
        Etiquetas = etiquetas ?? [];
    }
}
