using LinqBeats.Models;

namespace LinqBeats.Repositories;

/// <summary>
/// Capa de acceso a datos del catálogo musical.
/// </summary>
/// <remarks>
/// Los artistas, canciones y métricas son ficticios: están diseñados para que los ejercicios
/// tengan resultados variados y estables (empates, valores extremos, grupos de distinto tamaño).
/// </remarks>
public class CancionRepository
{
    private readonly List<Cancion> _canciones =
    [
        new Cancion("Amanecer en Bocagrande", "Los Cardenales del Río", "Vallenato",
            duracionSegundos: 245, reproducciones: 1_250_000, calificacion: 4.5,
            fechaLanzamiento: new DateTime(2019, 3, 15), esExplicita: false,
            etiquetas: ["acordeón", "clásico", "verano"]),

        new Cancion("Rueda de Fuego", "Marea Nocturna", "Rock",
            duracionSegundos: 312, reproducciones: 890_000, calificacion: 4.8,
            fechaLanzamiento: new DateTime(2021, 9, 2), esExplicita: true,
            etiquetas: ["guitarra", "en vivo", "noventero"]),

        new Cancion("Timbal de Medianoche", "Sonora Kilométrica", "Salsa",
            duracionSegundos: 428, reproducciones: 2_100_000, calificacion: 4.9,
            fechaLanzamiento: new DateTime(1998, 6, 20), esExplicita: false,
            etiquetas: ["percusión", "clásico", "baile"]),

        new Cancion("Circuito Cerrado", "DJ Ferrocarril", "Electrónica",
            duracionSegundos: 385, reproducciones: 3_400_000, calificacion: 4.2,
            fechaLanzamiento: new DateTime(2023, 1, 10), esExplicita: false,
            etiquetas: ["sintetizador", "baile", "remix"]),

        new Cancion("Carta sin Sello", "Camila Restrepo", "Pop",
            duracionSegundos: 198, reproducciones: 5_600_000, calificacion: 4.1,
            fechaLanzamiento: new DateTime(2022, 5, 8), esExplicita: false,
            etiquetas: ["balada", "radio"]),

        new Cancion("Bloque Caliente", "El Bloque 7", "Reggaetón",
            duracionSegundos: 176, reproducciones: 8_900_000, calificacion: 3.7,
            fechaLanzamiento: new DateTime(2024, 2, 14), esExplicita: true,
            etiquetas: ["urbano", "baile", "viral"]),

        new Cancion("Humo de Contrabajo", "Trío Membrillo", "Jazz",
            duracionSegundos: 467, reproducciones: 145_000, calificacion: 4.9,
            fechaLanzamiento: new DateTime(1987, 11, 3), esExplicita: false,
            etiquetas: ["improvisación", "clásico", "instrumental"]),

        new Cancion("Terremoto de Bolsillo", "Volcán Eléctrico", "Rock",
            duracionSegundos: 289, reproducciones: 620_000, calificacion: 4.3,
            fechaLanzamiento: new DateTime(2020, 8, 21), esExplicita: true,
            etiquetas: ["guitarra", "distorsión"]),

        new Cancion("Papel Mojado", "Nubes de Papel", "Pop",
            duracionSegundos: 214, reproducciones: 4_300_000, calificacion: 3.9,
            fechaLanzamiento: new DateTime(2023, 7, 30), esExplicita: false,
            etiquetas: ["balada", "acústico"]),

        new Cancion("Clave de Sol y Sal", "Clave Sur", "Salsa",
            duracionSegundos: 356, reproducciones: 1_780_000, calificacion: 4.6,
            fechaLanzamiento: new DateTime(2005, 4, 12), esExplicita: false,
            etiquetas: ["percusión", "baile", "trombón"]),

        new Cancion("Acordeón Herido", "Los Cardenales del Río", "Vallenato",
            duracionSegundos: 267, reproducciones: 950_000, calificacion: 4.4,
            fechaLanzamiento: new DateTime(2016, 10, 5), esExplicita: false,
            etiquetas: ["acordeón", "despecho"]),

        new Cancion("Estática", "DJ Ferrocarril", "Electrónica",
            duracionSegundos: 421, reproducciones: 2_750_000, calificacion: 4.0,
            fechaLanzamiento: new DateTime(2021, 12, 1), esExplicita: false,
            etiquetas: ["sintetizador", "remix", "instrumental"]),

        new Cancion("Ritmo de Esquina", "El Bloque 7", "Reggaetón",
            duracionSegundos: 189, reproducciones: 6_200_000, calificacion: 3.5,
            fechaLanzamiento: new DateTime(2022, 11, 18), esExplicita: true,
            etiquetas: ["urbano", "viral"]),

        new Cancion("Ventana al Norte", "Marea Nocturna", "Rock",
            duracionSegundos: 334, reproducciones: 1_050_000, calificacion: 4.7,
            fechaLanzamiento: new DateTime(2018, 3, 22), esExplicita: false,
            etiquetas: ["guitarra", "melancolía", "en vivo"]),

        new Cancion("Café a las Tres", "Trío Membrillo", "Jazz",
            duracionSegundos: 512, reproducciones: 98_000, calificacion: 4.8,
            fechaLanzamiento: new DateTime(1992, 2, 28), esExplicita: false,
            etiquetas: ["improvisación", "instrumental", "piano"]),

        new Cancion("Luces de Neón", "Camila Restrepo", "Pop",
            duracionSegundos: 203, reproducciones: 7_100_000, calificacion: 4.2,
            fechaLanzamiento: new DateTime(2024, 6, 7), esExplicita: false,
            etiquetas: ["radio", "viral", "baile"]),

        new Cancion("Descarga en La Menor", "Sonora Kilométrica", "Salsa",
            duracionSegundos: 478, reproducciones: 1_320_000, calificacion: 4.9,
            fechaLanzamiento: new DateTime(2001, 9, 14), esExplicita: false,
            etiquetas: ["percusión", "improvisación", "clásico"]),

        new Cancion("Sin Batería", "Nubes de Papel", "Pop",
            duracionSegundos: 167, reproducciones: 2_900_000, calificacion: 3.8,
            fechaLanzamiento: new DateTime(2020, 1, 25), esExplicita: false,
            etiquetas: ["acústico", "balada"]),

        new Cancion("Cable Pelado", "Volcán Eléctrico", "Rock",
            duracionSegundos: 256, reproducciones: 430_000, calificacion: 4.0,
            fechaLanzamiento: new DateTime(2023, 4, 3), esExplicita: true,
            etiquetas: ["distorsión", "en vivo"]),

        new Cancion("Madrugada Larga", "Clave Sur", "Salsa",
            duracionSegundos: 398, reproducciones: 870_000, calificacion: 4.5,
            fechaLanzamiento: new DateTime(2012, 8, 9), esExplicita: false,
            etiquetas: ["trombón", "baile", "despecho"]),

        // ── Casos incómodos: presentes a propósito para que los ejercicios no sean triviales ──

        // Sin etiquetas: la lista queda vacía, no null. Y es la canción más corta del catálogo.
        new Cancion("Interludio en Gris", "Trío Membrillo", "Jazz",
            duracionSegundos: 45, reproducciones: 12_000, calificacion: 4.1,
            fechaLanzamiento: new DateTime(2015, 5, 19), esExplicita: false),

        // La más larga del catálogo, por bastante margen.
        new Cancion("Suite del Río Grande", "Sonora Kilométrica", "Salsa",
            duracionSegundos: 642, reproducciones: 340_000, calificacion: 4.7,
            fechaLanzamiento: new DateTime(1995, 7, 11), esExplicita: false,
            etiquetas: ["percusión", "improvisación", "instrumental"]),

        // Empata en reproducciones con "Ventana al Norte" (1.050.000) y su calificación
        // es exactamente 3.0, justo en la frontera de las comparaciones > y >=.
        new Cancion("Silencio Roto", "Marea Nocturna", "Rock",
            duracionSegundos: 298, reproducciones: 1_050_000, calificacion: 3.0,
            fechaLanzamiento: new DateTime(2022, 3, 30), esExplicita: false,
            etiquetas: ["guitarra", "melancolía"]),

        // Mismo título que la canción de Marea Nocturna, pero es otro artista y otro género.
        new Cancion("Rueda de Fuego", "Clave Sur", "Salsa",
            duracionSegundos: 367, reproducciones: 520_000, calificacion: 4.3,
            fechaLanzamiento: new DateTime(2010, 2, 8), esExplicita: false,
            etiquetas: ["trombón", "versión", "baile"]),

        // Recién lanzada: todavía no tiene ninguna reproducción.
        new Cancion("Estreno Silencioso", "Camila Restrepo", "Pop",
            duracionSegundos: 221, reproducciones: 0, calificacion: 4.0,
            fechaLanzamiento: new DateTime(2025, 11, 21), esExplicita: false,
            etiquetas: ["balada", "inédito"])
    ];

    /// <summary>Devuelve todas las canciones del catálogo.</summary>
    public List<Cancion> ObtenerTodas()
    {
        return _canciones;
    } 
}
