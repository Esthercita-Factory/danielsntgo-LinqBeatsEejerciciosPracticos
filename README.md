# LinqBeats

Hoja de ejercicios para practicar los **métodos LINQ** de C# sobre un catálogo musical.

No es una aplicación: es un espacio de práctica. El proyecto entrega una colección de
canciones ya construida y una lista de ejercicios en comentarios, para que cada estudiante
escriba sus consultas, las ejecute y compare el resultado.

---

## Cómo se trabaja

1. Abre `LinqBeats/Program.cs`. La colección está lista en la línea 4:

   ```csharp
   var canciones = repositorio.ObtenerTodas();   // List<Cancion> con 25 canciones
   ```

2. Ubica el siguiente ejercicio sin resolver y escribe tu código bajo el enunciado.

3. Ejecuta:

   ```bash
   dotnet run --project LinqBeats
   ```

4. Compara con la línea `ESPERADO:` del enunciado.

5. Cuando el resultado coincida, **comenta esa sección** y pasa al siguiente ejercicio.

> **Cuidado con los nombres de variables.** Todo `Program.cs` comparte un mismo ámbito. Si no
> comentas el ejercicio anterior y vuelves a declarar una variable con el mismo nombre, el
> proyecto no compila. Usa nombres distintos (`resultado01`, `resultado02`, …) o comenta lo
> que ya resolviste.

---

## Los ejercicios

Son **30**, organizados en tres partes de dificultad creciente.

### Parte 1 · Los fundamentos (01–17)

Un ejercicio por método, **sin encadenar**. El objetivo es entender qué hace cada uno por
separado, antes de combinarlos.

| Familia | Métodos |
|---|---|
| Filtrado | `Where`, `Distinct` |
| Proyección | `Select` |
| Ordenamiento | `OrderBy`, `OrderByDescending` |
| Elemento individual | `First`, `FirstOrDefault` |
| Cuantificadores | `Any`, `All` |
| Agregación | `Count`, `Sum`, `Average`, `Min`, `Max` |
| Particionado | `Take`, `Skip` |
| Materialización | `ToList` |

### Parte 2 · Refuerzo (18–27)

Los mismos métodos, exigidos de verdad: condiciones compuestas con `&&`, `||` y `!`,
proyección a tipos anónimos, filtrado sobre listas internas y manejo de empates.

### Parte 3 · Integradores (28–30)

Consultas encadenadas: filtrar, ordenar, recortar y proyectar en una sola expresión.
Incluye paginación real (`Skip` + `Take`) y un reporte que exige casi todos los métodos.

Varios ejercicios traen un **RETO** al final. Ahí está lo que de verdad enseña: que `Min`
devuelve el valor y no el objeto, que `First` lanza excepción donde `FirstOrDefault` devuelve
`null`, o que `>` y `>=` dan respuestas distintas cuando un dato cae justo en la frontera.

---

## Estructura del proyecto

```
LinqBeats/
├── LinqBeats.slnx
├── README.md
└── LinqBeats/
    ├── Models/
    │   └── Cancion.cs               → la entidad
    ├── Repositories/
    │   └── CancionRepository.cs     → el catálogo de 25 canciones
    └── Program.cs                   → LA HOJA DE EJERCICIOS
```

Separar el modelo y el repositorio en carpetas no busca demostrar una arquitectura: busca que
`Program.cs` quede libre de ruido y contenga solo los ejercicios.

### La entidad

```csharp
public class Cancion
{
    public Guid Id { get; init; }
    public string Titulo { get; set; }
    public string Artista { get; set; }
    public string Genero { get; set; }
    public int DuracionSegundos { get; set; }
    public int Reproducciones { get; set; }
    public double Calificacion { get; set; }
    public DateTime FechaLanzamiento { get; set; }
    public bool EsExplicita { get; set; }
    public List<string> Etiquetas { get; set; }
}
```

Cada propiedad tiene un tipo distinto a propósito, y cada tipo habilita operadores diferentes:
`Average` necesita el `double`, `Any` y `All` se lucen con el `bool`, `First` cobra sentido con
el `DateTime`, y `Etiquetas` permite filtrar sobre una colección dentro de otra colección.

---

## El catálogo

25 canciones ficticias, 10 artistas y 7 géneros. Los datos están diseñados para que ningún
ejercicio dé un resultado trivial, e incluyen casos incómodos a propósito:

| Caso | Dónde | Para qué |
|---|---|---|
| Calificación exactamente `3.0` | *Silencio Roto* | Distinguir `>` de `>=` |
| Empate en reproducciones | *Ventana al Norte* y *Silencio Roto* | Descubrir la necesidad de `ThenBy` |
| Título repetido | *Rueda de Fuego*, de dos artistas | Ver que `Distinct` cuenta menos de lo esperado |
| Lista de etiquetas vacía | *Interludio en Gris* | Que `All` sobre colecciones internas dé `false` |
| Cero reproducciones | *Estreno Silencioso* | Un extremo que no es `null` ni error |
| Duraciones extremas | 45 s y 642 s | Que `Min` y `Max` tengan ganadores claros |

---

## Requisitos

- .NET SDK 10.0 o superior

```bash
dotnet run --project LinqBeats
```

---

## Nota para el instructor

El proyecto `LinqBeats.Tests` viene en la solución pero **no se usa**: la verificación es
visual, comparando la salida en la terminal con la línea `ESPERADO:` de cada enunciado. Está
disponible por si se quiere convertir la práctica en ejercicios validados con xUnit.
