# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Tarea1.cs](Tarea1.cs)

Sigue mostrarArchivo en el programa y observa la salida «Introduzca el nombre del archivo».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Tarea1.cpp).

**Prueba:** comparación con C++. Entrada: `ejemplo.txt`.

<a id="tarea1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea1.cs#L2) | Habilita los tipos de `System`. |
| [3](Tarea1.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](Tarea1.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="tarea1-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](Tarea1.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](Tarea1.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](Tarea1.cs#L10) | Guarda `""` en `nombreArchivo`. |
| [12](Tarea1.cs#L12) | Muestra sin cambiar de línea `"Introduzca el nombre del archivo: "`. |
| [13](Tarea1.cs#L13) | Lee una línea completa para `nombreArchivo`. |
| [15](Tarea1.cs#L15) | Ejecuta `mostrarArchivo(nombreArchivo)` con los valores disponibles en este punto. |
| [16](Tarea1.cs#L16) | Termina aquí la función y devuelve `0`. |

<a id="tarea1-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](Tarea1.cs#L19) | Define `mostrarArchivo` con los parámetros `string nombreArchivo`. El cuerpo se ejecuta al invocarla. |
| [22](Tarea1.cs#L22) | Guarda `Abrir_r(nombreArchivo)` en `archivo`. |
| [24](Tarea1.cs#L24) | Toma esta rama si `archivo == null` se cumple. |
| [26](Tarea1.cs#L26) | Imprime `"No se pudo abrir el archivo."`. |
| [27](Tarea1.cs#L27) | Termina aquí la función. |
| [29](Tarea1.cs#L29) | Guarda `""` en `linea`. |
| [30](Tarea1.cs#L30) | Guarda `1` en `numeroLinea`. |
| [31](Tarea1.cs#L31) | Guarda `0` en `lineasPantalla`. |
| [33](Tarea1.cs#L33) | Repite el bloque mientras `true` se cumple. |
| [35](Tarea1.cs#L35) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [36](Tarea1.cs#L36) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [38](Tarea1.cs#L38) | Guarda `lineaLeida1` en `linea`. |
| [40](Tarea1.cs#L40) | Toma esta rama si `lineaLeida1 == null` se cumple. |
| [42](Tarea1.cs#L42) | Sale del ciclo o de la alternativa actual. |
| [45](Tarea1.cs#L45) | Toma esta rama si `lineasPantalla == 24` se cumple. |
| [47](Tarea1.cs#L47) | Muestra sin cambiar de línea `"\nPresione Enter para continuar..."`. |
| [48](Tarea1.cs#L48) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [49](Tarea1.cs#L49) | Guarda `0` en `lineasPantalla`. |
| [52](Tarea1.cs#L52) | Imprime `$"{numeroLinea}: {linea}"`. |
| [54](Tarea1.cs#L54) | Incrementa `numeroLinea` en una unidad. |
| [55](Tarea1.cs#L55) | Incrementa `lineasPantalla` en una unidad. |
| [58](Tarea1.cs#L58) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="tarea1-l61"></a>

| Línea | Qué hace |
|---:|---|
| [61](Tarea1.cs#L61) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [63](Tarea1.cs#L63) | Intenta la operación que puede fallar. |
| [64](Tarea1.cs#L64) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
