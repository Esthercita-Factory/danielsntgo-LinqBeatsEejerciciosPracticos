using LinqBeats.Models;
using LinqBeats.Repositories;

namespace LinqBeats.Tests;

/// <summary>
/// Protege la integridad del catálogo y los casos incómodos que se colocaron a propósito.
/// Si alguno de estos tests falla, un ejercicio de Program.cs perdió su gracia.
/// </summary>
public class CatalogoTests
{
    private readonly List<Cancion> _canciones = new CancionRepository().ObtenerTodas();

    // ─── Integridad general ──────────────────────────────────────────────────

    [Fact(DisplayName = "El catálogo tiene 25 canciones")]
    public void Catalogo_Tiene25Canciones()
    {
        Assert.Equal(25, _canciones.Count);
    }

    [Fact(DisplayName = "Todas las canciones tienen un Id único")]
    public void Canciones_TienenIdUnico()
    {
        var idsDistintos = _canciones.Select(c => c.Id).Distinct().Count();

        Assert.Equal(_canciones.Count, idsDistintos);
    }

    [Fact(DisplayName = "Ninguna canción tiene texto vacío en título, artista o género")]
    public void Canciones_NoTienenTextoVacio()
    {
        Assert.All(_canciones, cancion =>
        {
            Assert.False(string.IsNullOrWhiteSpace(cancion.Titulo));
            Assert.False(string.IsNullOrWhiteSpace(cancion.Artista));
            Assert.False(string.IsNullOrWhiteSpace(cancion.Genero));
        });
    }

    [Fact(DisplayName = "Etiquetas nunca es null, aunque esté vacía")]
    public void Etiquetas_NuncaEsNull()
    {
        Assert.All(_canciones, cancion => Assert.NotNull(cancion.Etiquetas));
    }

    // ─── Casos incómodos: cada uno sostiene un ejercicio concreto ────────────

    [Fact(DisplayName = "Caso incómodo · Existe una calificación de exactamente 3.0 (ejercicio 09)")]
    public void ExisteCalificacionExactamente3()
    {
        // Sostiene el reto de cambiar >= por >. Sin esta canción, ambas
        // comparaciones darían el mismo resultado y el reto no enseñaría nada.
        Assert.Contains(_canciones, c => c.Calificacion == 3.0);
    }

    [Fact(DisplayName = "Caso incómodo · La calificación mínima es exactamente 3.0 (ejercicio 09)")]
    public void CalificacionMinima_EsExactamente3()
    {
        // Si esta calificación subiera, comparar con > y con >= daría el mismo
        // resultado y el ejercicio 09 dejaría de enseñar la diferencia.
        var calificaciones = _canciones.Select(c => c.Calificacion).ToList();

        Assert.Equal(3.0, calificaciones.Min());
        Assert.Single(calificaciones, calificacion => calificacion == 3.0);
    }

    [Fact(DisplayName = "Caso incómodo · Hay un empate en reproducciones (ejercicio 26)")]
    public void ExisteEmpateEnReproducciones()
    {
        var empatadas = _canciones
            .GroupBy(c => c.Reproducciones)
            .Where(grupo => grupo.Count() > 1)
            .ToList();

        Assert.Single(empatadas);
        Assert.Equal(1_050_000, empatadas[0].Key);
        Assert.Equal(2, empatadas[0].Count());
    }

    [Fact(DisplayName = "Caso incómodo · Hay exactamente un título repetido (ejercicio 25)")]
    public void ExisteUnTituloRepetido()
    {
        var repetidos = _canciones
            .GroupBy(c => c.Titulo)
            .Where(grupo => grupo.Count() > 1)
            .ToList();

        Assert.Single(repetidos);
        Assert.Equal("Rueda de Fuego", repetidos[0].Key);

        // Deben ser canciones realmente distintas, no un dato duplicado por error.
        Assert.Equal(2, repetidos[0].Select(c => c.Artista).Distinct().Count());
    }

    [Fact(DisplayName = "Caso incómodo · Hay exactamente una canción sin etiquetas (ejercicio 27)")]
    public void ExisteUnaCancionSinEtiquetas()
    {
        Assert.Single(_canciones, c => c.Etiquetas.Count == 0);
    }

    [Fact(DisplayName = "Caso incómodo · Hay una canción con cero reproducciones")]
    public void ExisteCancionConCeroReproducciones()
    {
        Assert.Contains(_canciones, c => c.Reproducciones == 0);
    }

    [Fact(DisplayName = "Caso incómodo · Las duraciones extremas son 45 s y 642 s (ejercicio 13)")]
    public void DuracionesExtremas_SonUnicas()
    {
        var duraciones = _canciones.Select(c => c.DuracionSegundos).ToList();

        Assert.Equal(45, duraciones.Min());
        Assert.Equal(642, duraciones.Max());

        // Sin empate, para que "la más corta" y "la más larga" tengan una sola respuesta.
        Assert.Single(duraciones, duracion => duracion == 45);
        Assert.Single(duraciones, duracion => duracion == 642);
    }

    [Fact(DisplayName = "El género 'Tango' no existe, que es lo que hace fallar el ejercicio 07")]
    public void GeneroTango_NoExiste()
    {
        Assert.DoesNotContain(_canciones, c => c.Genero == "Tango");
    }
}
