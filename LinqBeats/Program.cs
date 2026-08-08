using LinqBeats.Models;
using LinqBeats.Repositories;

var repositorio = new CancionRepository();
var canciones = repositorio.ObtenerTodas();

// ═════════════════════════════════════════════════════════════════════════════
//  LinqBeats · Práctica de métodos LINQ
// ═════════════════════════════════════════════════════════════════════════════
//
//  CÓMO TRABAJAR:
//  1. Resuelve un ejercicio a la vez, escribiendo tu código bajo el enunciado.
//  2. Ejecuta con:  dotnet run
//  3. Compara con el resultado esperado que aparece en cada enunciado.
//  4. Cuando funcione, comenta esa sección y pasa al siguiente ejercicio.
//
//  IMPORTANTE: todo el archivo comparte el mismo ámbito. Si no comentas el
//  ejercicio anterior y vuelves a declarar una variable con el mismo nombre,
//  no compilará. Usa nombres distintos (resultado01, resultado02, ...) o
//  comenta lo ya resuelto.
//
//  LA COLECCIÓN:
//  'canciones' es una List<Cancion> con 25 canciones.
//  Cada Cancion tiene: Id, Titulo, Artista, Genero, DuracionSegundos,
//  Reproducciones, Calificacion, FechaLanzamiento, EsExplicita, Etiquetas.
//
// ═════════════════════════════════════════════════════════════════════════════


// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║  PARTE 1 · LOS FUNDAMENTOS                                                ║
// ║  Un método a la vez. No los combines todavía.                             ║
// ╚═══════════════════════════════════════════════════════════════════════════╝


// ─────────────────────────────────────────────────────────────────────────────
//  FILTRADO
// ─────────────────────────────────────────────────────────────────────────────

// EJERCICIO 01 · Where
// Muestra el título de todas las canciones del género "Rock".
// Pista: Where recibe una condición y devuelve solo los elementos que la cumplen.
// ESPERADO: 5 canciones.

// var resultado = canciones.Where(c => c.Genero == "Rock");
//
// foreach ( var i in resultado)
// {
//     Console.WriteLine(i.Titulo);
// }
//     
    
    
// EJERCICIO 02 · Distinct
// Muestra la lista de géneros del catálogo, sin repetir ninguno.
// Pista: primero necesitas quedarte solo con el género de cada canción.
// ESPERADO: 7 géneros.

// var resultado = canciones.DistinctBy(c => c.Genero);
//
// foreach (var i in resultado)
// {
//     Console.WriteLine(i.Genero);
// }

 

// ─────────────────────────────────────────────────────────────────────────────
//  PROYECCIÓN
// ─────────────────────────────────────────────────────────────────────────────

// EJERCICIO 03 · Select
// Muestra cada canción con el formato:  Título — Artista
// Pista: Select transforma cada elemento en algo distinto. Aquí, en un string.
// ESPERADO: 25 líneas.

// var resultado = canciones.Select(c => new { c.Titulo, c.Artista });
//
// foreach (var i in resultado)
// {
//     Console.WriteLine($"{i.Titulo} - {i.Artista}");
// }


// ─────────────────────────────────────────────────────────────────────────────
//  ORDENAMIENTO
// ─────────────────────────────────────────────────────────────────────────────

// EJERCICIO 04 · OrderBy
// Muestra el catálogo completo ordenado alfabéticamente por título.
// ESPERADO: la primera es "Acordeón Herido".

// var resultado = canciones.OrderBy(c => c.Titulo);
// foreach (var i in resultado)
// {
//     Console.WriteLine(i.Titulo);
// }


// EJERCICIO 05 · OrderByDescending
// Muestra las canciones ordenadas de mayor a menor número de reproducciones.
// Imprime el título junto al número de reproducciones.
// ESPERADO: la primera es "Bloque Caliente" con 8.900.000.

// var resultado = canciones.OrderByDescending(c => c.Reproducciones);
// foreach (var i in resultado)
// {
//     Console.WriteLine(i.Reproducciones);
// }



// ─────────────────────────────────────────────────────────────────────────────
//  ELEMENTO INDIVIDUAL
// ─────────────────────────────────────────────────────────────────────────────

// EJERCICIO 06 · First
// Obtén la primera canción lanzada antes del año 2000 y muestra su título.
// Pista: la fecha está en FechaLanzamiento, y puedes comparar con .Year
// ESPERADO: "Timbal de Medianoche".

// var resultado = canciones.First(c => c.FechaLanzamiento.Year < 2000 );
// Console.WriteLine(resultado.Titulo);

// EJERCICIO 07 · FirstOrDefault
// Busca la primera canción del género "Tango" y muestra su título.
// Ese género NO existe en el catálogo: observa qué devuelve el método.
// ESPERADO: null (vas a necesitar preguntar si el resultado es null antes de usarlo).
//
// RETO: cambia FirstOrDefault por First y ejecuta. ¿Qué pasa?
//       Esa diferencia es la razón por la que casi siempre se usa la versión OrDefault.

// var resultado = canciones.FirstOrDefault(c => c.Genero == "Tango" );
// Console.WriteLine(resultado.Genero);


// ─────────────────────────────────────────────────────────────────────────────
//  CUANTIFICADORES
// ─────────────────────────────────────────────────────────────────────────────

// EJERCICIO 08 · Any
// Averigua si hay al menos una canción explícita en el catálogo.
// Muestra un mensaje según el resultado.
// Pista: Any devuelve un bool, no una colección.
// ESPERADO: true (hay 5).

// var resultado = canciones.Any(C => C.EsExplicita == true);
// Console.WriteLine(resultado);

// EJERCICIO 09 · All
// Averigua si todas las canciones tienen una calificación mayor o igual a 3.
// Muestra un mensaje según el resultado.
// ESPERADO: true.
//
// RETO: cambia el >= por un > (mayor estricto). ¿Cambia la respuesta?
//       Hay una canción con calificación exactamente 3.0. Ese detalle, que parece
//       mínimo, es una de las fuentes de error más comunes al filtrar.

// var resultado = canciones.All(c => c.Calificacion >= 3);
// Console.WriteLine(resultado);

// ─────────────────────────────────────────────────────────────────────────────
//  AGREGACIÓN
// ─────────────────────────────────────────────────────────────────────────────

// EJERCICIO 10 · Count
// Muestra cuántas canciones del catálogo son del género "Pop".
// ESPERADO: 5.


// var rezultado = canciones.Count(c => c.Genero == "Pop");
// Console.WriteLine(rezultado);

// EJERCICIO 11 · Sum
// Calcula la duración total del catálogo en segundos y muéstrala.
// ESPERADO: 7868 segundos.
//
// RETO: conviértela a horas, minutos y segundos con TimeSpan.FromSeconds(...)
//       ESPERADO: 2 horas, 11 minutos y 8 segundos.

// var resultado = canciones.Sum(c => c.DuracionSegundos );
// TimeSpan tiempo = TimeSpan.FromSeconds(resultado);
// Console.WriteLine($"{tiempo.Hours} horas, {tiempo.Minutes} minutos y  {tiempo.Seconds} segundos");

// EJERCICIO 12 · Average
// Calcula y muestra la calificación promedio de todo el catálogo.
// ESPERADO: 4,27 aproximadamente.

// var resultado = canciones.Average(c => c.Calificacion);
// Console.WriteLine(resultado);

// EJERCICIO 13 · Min
// Muestra la duración de la canción más corta del catálogo.
// ESPERADO: 45 segundos.
//
// RETO: ahora muestra el TÍTULO de esa canción más corta.
//       Descubrirás que Min te da el valor, no la canción completa.
//       Para obtener el objeto necesitas ordenar y tomar el primero.
//       ESPERADO: "Interludio en Gris".

// var resultado = canciones.Min(c => c.DuracionSegundos);
// Console.WriteLine(resultado);

// var resultado = canciones.OrderBy(c => c.DuracionSegundos).First();
// Console.WriteLine(resultado.Titulo);

// EJERCICIO 14 · Max
// Muestra el número de reproducciones más alto del catálogo.
// ESPERADO: 8.900.000.

// var resultado = canciones.Max(c => c.Reproducciones);
// Console.WriteLine(resultado);

// ─────────────────────────────────────────────────────────────────────────────
//  PARTICIONADO
// ─────────────────────────────────────────────────────────────────────────────

// EJERCICIO 15 · Take
// Muestra el top 5 de canciones más reproducidas.
// Pista: Take toma los primeros N elementos, así que primero hay que ordenar.
// ESPERADO: Bloque Caliente, Luces de Neón, Ritmo de Esquina,
//           Carta sin Sello, Papel Mojado.

// var resultado = canciones.OrderByDescending(c => c.Reproducciones).Take(5);
// foreach (var i in resultado)
// {
//     Console.WriteLine(i.Titulo);
// }


// EJERCICIO 16 · Skip
// Muestra el ranking de reproducciones desde el puesto 6 en adelante.
// ESPERADO: 20 canciones, empezando por "Circuito Cerrado".
//
// RETO: combina Skip y Take para mostrar solo los puestos 6 al 10.
//       Acabas de escribir la paginación de toda la vida.
//       ESPERADO: Circuito Cerrado, Sin Batería, Estática,
//                 Timbal de Medianoche, Clave de Sol y Sal.

// var resultado = canciones.Skip(5);
// foreach (var i in resultado)
// {
//     Console.WriteLine(i.Titulo);
// }

// var resultado = canciones.OrderBy(C => C.Reproducciones).Skip(15).Take(5);
// foreach (var i in resultado)
// {
//     Console.WriteLine(i.Titulo);
//
// }

// ─────────────────────────────────────────────────────────────────────────────
//  MATERIALIZACIÓN
// ─────────────────────────────────────────────────────────────────────────────

// EJERCICIO 17 · ToList
// Este ejercicio tiene cuatro pasos. Hazlos en orden y observa el resultado.
//
// a) Crea una consulta que filtre las canciones con más de 1.000.000 de
//    reproducciones. Guárdala en una variable, pero NO la recorras todavía.
//    (En este momento deberían ser 14.)
//
// b) Agrega una canción nueva al catálogo que también cumpla esa condición:
//    canciones.Add(new Cancion("Prueba", "Artista X", "Rock",
//        duracionSegundos: 200, reproducciones: 9_000_000, calificacion: 5.0,
//        fechaLanzamiento: DateTime.Now, esExplicita: false));
//
// c) Ahora sí recorre la consulta e imprime cuántas canciones hay.
//    ¿Aparece "Prueba"? ¿Por qué, si la consulta se creó ANTES de agregarla?
//    ESPERADO: 15.
//
// d) Repite todo, pero agregando .ToList() al final del paso (a).
//    ESPERADO: 14. La canción nueva ya no aparece.
//
//    Acabas de ver la diferencia entre ejecución diferida e inmediata:
//    sin ToList, la consulta es una receta que se ejecuta cada vez que la
//    recorres. Con ToList, es un resultado ya cocinado.
// var resultado = canciones.Where(c => c.Reproducciones > 1000000).ToList();
// canciones.Add(new Cancion("Prueba", "Artista X", "Rock",
//         duracionSegundos: 200, reproducciones: 9_000_000, calificacion: 5.0,
//         fechaLanzamiento: DateTime.Now, esExplicita: false));
// foreach (var i in resultado)
// {
//         Console.WriteLine(i.Titulo);
// }
// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║  PARTE 2 · REFUERZO                                                       ║
// ║  Los mismos métodos, exigidos de verdad.                                  ║
// ╚═══════════════════════════════════════════════════════════════════════════╝


// EJERCICIO 18 · Where con dos condiciones (Y)
// Muestra las canciones que sean de "Rock" Y duren más de 300 segundos.
// Pista: dentro del Where puedes unir condiciones con &&
// ESPERADO: 2 canciones.

// var resultado = canciones.Where(c => c.Genero == "Rock" && c.DuracionSegundos > 300);
// foreach (var i in resultado)
// {
//     Console.WriteLine(i.Titulo); 
// }




// EJERCICIO 19 · Where con dos condiciones (O)
// Muestra las canciones que sean de "Rock" O de "Salsa".
// Pista: para "o" se usa ||
// ESPERADO: 11 canciones.

  
// var resultado = canciones.Where(c => c.Genero == "Rock" && c.Genero == "Salsa");
// foreach (var i in resultado)
// {
//     Console.WriteLine(i.Titulo); 
// }



// EJERCICIO 20 · Where con negación
// Muestra las canciones que NO sean explícitas y tengan calificación mayor a 4.5.
// Pista: el operador ! niega una condición. Para un bool no necesitas escribir == false.
// ESPERADO: 7 canciones.

// var resultado = canciones.Where(c => c.EsExplicita! && c.Calificacion > 4.5);
// foreach (var i in resultado)
// {
//     Console.WriteLine(i.Titulo); 
// }

// EJERCICIO 21 · Where sobre una lista interna
// Muestra las canciones que tengan la etiqueta "baile".
// Pista: Etiquetas es una List<string>, y las listas tienen el método Contains.
// ESPERADO: 7 canciones.

// var genero = canciones.Where(c => c.Etiquetas.Contains("baile"));
// foreach (var i in genero)
// {
//     Console.WriteLine($"{i.Titulo}-{string.Join(", ", i.Etiquetas)}");
// }

// EJERCICIO 22 · Select a un objeto nuevo
// Muestra el título y los minutos de cada canción, pero sin construir el string
// a mano: proyecta cada canción a un objeto con dos propiedades, Titulo y Minutos.
// Pista: se llama tipo anónimo y se escribe así:  new { c.Titulo, Minutos = ... }
// ESPERADO: 25 líneas. Fíjate cómo se imprime un tipo anónimo.

// var resultado = canciones.Select(c => new { c.Titulo, minutos = TimeSpan.FromMinutes(c.DuracionSegundos) });
//
// foreach (var i in resultado)
// {
//     Console.WriteLine($"{i.Titulo} - {i.minutos}");
// }


// EJERCICIO 23 · Select con transformación
// Muestra el título de cada canción junto a su duración en formato minutos:segundos.
// Pista: TimeSpan.FromSeconds(...) y el formato "m\\:ss"
// ESPERADO: por ejemplo, "Interludio en Gris — 0:45".

// var resultado = canciones.Select(c => new { c.Titulo, minutos = TimeSpan.FromSeconds(c.DuracionSegundos) });
//
// foreach (var i in resultado)
// {
//     Console.WriteLine($"{i.Titulo} - {i.minutos:mm\\:ss}");
// }



// EJERCICIO 24 · Distinct sobre otra propiedad
// Muestra cuántos artistas distintos hay en el catálogo.
// ESPERADO: 10.

// var resultado = canciones.Select(c => c.Artista).Distinct();
// foreach (var i in resultado)
// {
//     Console.WriteLine(i);
// }
// EJERCICIO 25 · Distinct revelador
// Cuenta cuántos títulos distintos hay y compáralo con el total de canciones.
// ESPERADO: 24 títulos distintos, pero 25 canciones.
//
// RETO: encuentra el título repetido y muestra las dos canciones que lo comparten.
//       No es un error del catálogo: son dos canciones diferentes, de artistas
//       y géneros distintos, que se llaman igual.

// var resultado = canciones.Select(c => c.Titulo).Distinct().Count();
// Console.WriteLine($"{resultado} titulos distintos, pero {canciones.Count} canciones");

// var resultado = canciones.GroupBy(c => c.Titulo).Where(g => g.Count() > 1).SelectMany(g => g);
// foreach (var i in resultado)
// {
//     Console.WriteLine($"{i.Titulo}-{i.Artista }");
// }
// EJERCICIO 26 · OrderByDescending con empate
// Ordena las canciones por reproducciones de mayor a menor y muestra
// únicamente las que tengan exactamente 1.050.000 reproducciones.
// ESPERADO: 2 canciones empatadas, "Ventana al Norte" y "Silencio Roto".
//
// RETO: ¿en qué orden aparecen? Ejecuta varias veces. Cuando dos elementos
//       empatan, el criterio no alcanza para decidir. Investiga el método
//       ThenBy y úsalo para desempatar por título.

// var resultado = canciones.OrderByDescending(c => c.Reproducciones == 1_050_000).ThenBy(c => c.Titulo);
// foreach (var i in resultado)
// {
//     Console.WriteLine(i.Titulo);
// }

// EJERCICIO 27 · Any y All sobre listas internas
// Responde estas dos preguntas e imprime ambas:
//   a) ¿Hay alguna canción que no tenga ninguna etiqueta?
//   b) ¿Todas las canciones tienen al menos una etiqueta?
// ESPERADO: a) true — hay exactamente una.  b) false.
//
// Fíjate en que las dos preguntas son la misma vista desde lados opuestos.

// var resultado = canciones.Any(c => !c.Etiquetas.Any());
// var resultadoDos = canciones.All(c => c.Etiquetas.Any());
// Console.WriteLine(resultado);
// Console.WriteLine(resultadoDos);

// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║  PARTE 3 · INTEGRADORES                                                   ║
// ║  Aquí sí se encadenan. Así es como LINQ aparece en el trabajo real.       ║
// ╚═══════════════════════════════════════════════════════════════════════════╝


// EJERCICIO 28 · Filtrar, ordenar y recortar
// Muestra el título y la calificación de las 3 canciones de "Salsa"
// mejor calificadas.
// Pista: son tres métodos encadenados, en el orden en que lo dice el enunciado.
// ESPERADO: Timbal de Medianoche (4,9), Descarga en La Menor (4,9),
//           Suite del Río Grande (4,7).

// var resultado = canciones.Where(c => c.Genero == "Salsa").OrderByDescending(c => c.Calificacion).Take(3);
// foreach (var i in resultado)
// {
//    Console.WriteLine($"{i.Titulo}-{i.Calificacion}"); 
// }

// EJERCICIO 29 · Paginación
// Imagina que muestras el catálogo en páginas de 5 canciones, ordenado
// alfabéticamente por título. Muestra la PÁGINA 3.
// Pista: la fórmula es Skip(tamañoPagina * (numeroPagina - 1)).Take(tamañoPagina)
// ESPERADO: 5 canciones, empezando por "Estreno Silencioso"
//           y terminando en "Madrugada Larga".
// int tamañoPagina = 5;
// int numeroPagina = 3;
// var resultado = canciones.OrderBy(c => c.Titulo).Skip(tamañoPagina * (numeroPagina - 1)).Take(tamañoPagina).ToList();
// foreach (var i in resultado)
// {
//     Console.WriteLine(i.Titulo);
// }

// EJERCICIO 30 · Reporte final
// Construye un resumen del catálogo que muestre, en una sola ejecución:
//   · Cuántas canciones hay en total
//   · Cuántos géneros distintos
//   · La duración total en horas y minutos
//   · La calificación promedio
//   · El título de la canción más reproducida
//   · El título de la canción más corta
//   · Cuántas canciones son explícitas
//
// Vas a necesitar casi todos los métodos que practicaste.
// ESPERADO: 25 · 7 · 2h 11m · 4,27 · Bloque Caliente · Interludio en Gris · 5

// var totalCanciones = canciones.Count();
// var totalGeneros = canciones.DistinctBy(c => c.Genero).Count();
// var duracionTotal = canciones.Sum(c=> c.DuracionSegundos);
// var calificacionPromedio  = canciones.Average(c=> c.Calificacion);
// var cancionMasReproducida = canciones.MaxBy(c => c.Reproducciones)?.Titulo;
// var cancionMasCorta = canciones.MinBy(c=> c.DuracionSegundos)?.Titulo;
// var cuantasExplicitas = canciones.Count(c=> c.EsExplicita);
// TimeSpan tiempo = TimeSpan.FromSeconds(duracionTotal);
// Console.WriteLine($"{totalCanciones},{totalGeneros},{tiempo},{calificacionPromedio},{cancionMasReproducida},{cancionMasCorta}, {cuantasExplicitas}");