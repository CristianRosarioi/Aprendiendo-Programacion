# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Ej1.cs](Ej1.cs)

Sigue los datos desde el mensaje «Total de argumentos» hasta «Primer argumento pasado».
[Fuente de referencia](../../Aprendiendo-Cplusplus/z_Pruebas%20provisionales/Ej1.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ej1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej1.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej1.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej1-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej1.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Ej1.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Ej1.cs#L9) | Imprime `$"Total de argumentos: {Environment.GetCommandLineArgs().Length}"`. |
| [10](Ej1.cs#L10) | Imprime `$"Nombre del programa: {Environment.GetCommandLineArgs()[0]}"`. |
| [11](Ej1.cs#L11) | Toma esta rama si `Environment.GetCommandLineArgs().Length > 1` se cumple. |
| [13](Ej1.cs#L13) | Imprime `$"Primer argumento pasado: {Environment.GetCommandLineArgs()[1]}"`. |
| [15](Ej1.cs#L15) | Termina aquí la función y devuelve `0`. |

## [ej2.cs](ej2.cs)

Sigue los datos desde el mensaje «Cantidad de comida del dia» hasta «Mayor cantidad de comida».
[Fuente de referencia](../../Aprendiendo-Cplusplus/z_Pruebas%20provisionales/ej2.cpp).

**Prueba:** comparación con C++. Entrada: `-1 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 21`.

<a id="ej2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej2.cs#L2) | Habilita los tipos de `System`. |
| [3](ej2.cs#L3) | Habilita los tipos de `System.Linq`. |
| [5](ej2.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej2-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](ej2.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](ej2.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](ej2.cs#L10) | Guarda `Enumerable.Range(0, 3).Select(_ => new double[7]).ToArray()` en `comida`. |
| [11](ej2.cs#L11) | Guarda `0` en `total`. |
| [12](ej2.cs#L12) | Guarda `0` en `menor`. |
| [13](ej2.cs#L13) | Guarda `0` en `mayor`. |
| [14](ej2.cs#L14) | Controla el índice con inicialización, condición de continuación y actualización: `int mono = 0; mono < 3; mono++`. |
| [16](ej2.cs#L16) | Imprime `$"\nMONO {mono + 1}"`. |
| [17](ej2.cs#L17) | Controla el índice con inicialización, condición de continuación y actualización: `int dia = 0; dia < 7; dia++`. |
| [19](ej2.cs#L19) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [21](ej2.cs#L21) | Muestra sin cambiar de línea `$"Cantidad de comida del dia {dia + 1}: "`. |
| [22](ej2.cs#L22) | Lee el siguiente dato y lo convierte a número para `comida[mono][dia]`. |
| [23](ej2.cs#L23) | Toma esta rama si `comida[mono][dia] < 0` se cumple. |
| [25](ej2.cs#L25) | Imprime `"La cantidad no puede ser negativa."`. |
| [28](ej2.cs#L28) | Repite el bloque mientras `comida[mono][dia] < 0` se cumple. |
| [29](ej2.cs#L29) | Guarda `total + comida[mono][dia]` en `total`. |
| [30](ej2.cs#L30) | Toma esta rama si `(mono == 0) && (dia == 0)` se cumple. |
| [32](ej2.cs#L32) | Guarda `comida[mono][dia]` en `menor`. |
| [33](ej2.cs#L33) | Guarda `comida[mono][dia]` en `mayor`. |
| [35](ej2.cs#L35) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [37](ej2.cs#L37) | Toma esta rama si `comida[mono][dia] < menor` se cumple. |
| [39](ej2.cs#L39) | Guarda `comida[mono][dia]` en `menor`. |
| [41](ej2.cs#L41) | Toma esta rama si `comida[mono][dia] > mayor` se cumple. |
| [43](ej2.cs#L43) | Guarda `comida[mono][dia]` en `mayor`. |
| [48](ej2.cs#L48) | Imprime `"\nREPORTE SEMANAL"`. |
| [49](ej2.cs#L49) | Imprime `$"Promedio diario de los tres monos: {total / 7:g6} libras"`. |
| [50](ej2.cs#L50) | Imprime `$"Menor cantidad de comida: {menor:g6} libras"`. |
| [51](ej2.cs#L51) | Imprime `$"Mayor cantidad de comida: {mayor:g6} libras"`. |
| [52](ej2.cs#L52) | Termina aquí la función y devuelve `0`. |

<a id="ej2-l55"></a>

| Línea | Qué hace |
|---:|---|
| [55](ej2.cs#L55) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [57](ej2.cs#L57) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [58](ej2.cs#L58) | Toma esta rama si `Console.In.Peek() < 0) throw new System.IO.EndOfStreamException(` se cumple. |
| [59](ej2.cs#L59) | Guarda `""` en `palabra`. |
| [60](ej2.cs#L60) | Repite el bloque mientras `Console.In.Peek() >= 0 && !char.IsWhiteSpace((char)Console.In.Peek())` se cumple. |
| [61](ej2.cs#L61) | Añade al valor anterior de `palabra` la expresión `(char)Console.Read()`. |
| [62](ej2.cs#L62) | Termina aquí la función y devuelve `palabra`. |
