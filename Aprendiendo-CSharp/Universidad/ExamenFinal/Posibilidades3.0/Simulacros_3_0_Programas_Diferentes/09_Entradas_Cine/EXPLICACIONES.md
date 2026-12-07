# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [09_Entradas_Cine.cs](09_Entradas_Cine.cs)

SIMULACRO 09 - VENTA DE ENTRADAS DE CINE Seleccionar asientos, mostrar sala, cancelar entradas y total recaudado. Practica: matriz int[5][6], for anidados, funciones, switch y fstream.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/09_Entradas_Cine/09_Entradas_Cine.cpp).

**Prueba:** comparación con C++. Entrada: `2 2 4 4 0`.

<a id="09-entradas-cine-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](09_Entradas_Cine.cs#L2) | Habilita los tipos de `System`. |
| [3](09_Entradas_Cine.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](09_Entradas_Cine.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](09_Entradas_Cine.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](09_Entradas_Cine.cs#L8) | Guarda `5` en `FILAS`. |
| [9](09_Entradas_Cine.cs#L9) | Guarda `6` en `COLUMNAS`. |
| [10](09_Entradas_Cine.cs#L10) | Guarda `350.00` en `PRECIO`. |
| [11](09_Entradas_Cine.cs#L11) | Guarda `Enumerable.Range(0, FILAS).Select(_ => new int[COLUMNAS]).ToArray()` en `asientos`. |

<a id="09-entradas-cine-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](09_Entradas_Cine.cs#L13) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](09_Entradas_Cine.cs#L15) | Guarda `Abrir_r("asientos.txt")` en `archivo`. |
| [16](09_Entradas_Cine.cs#L16) | Toma esta rama si `archivo == null` se cumple. |
| [18](09_Entradas_Cine.cs#L18) | Termina aquí la función. |
| [20](09_Entradas_Cine.cs#L20) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < FILAS; i++`. |
| [22](09_Entradas_Cine.cs#L22) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < COLUMNAS; j++`. |
| [24](09_Entradas_Cine.cs#L24) | Guarda `true` en `datoValido1`. |
| [25](09_Entradas_Cine.cs#L25) | Intenta la operación que puede fallar. |
| [27](09_Entradas_Cine.cs#L27) | Guarda `int.Parse(PalabraArchivo(archivo))` en `asientos[i][j]`. |
| [29](09_Entradas_Cine.cs#L29) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [31](09_Entradas_Cine.cs#L31) | Guarda `false` en `datoValido1`. |
| [33](09_Entradas_Cine.cs#L33) | Toma esta rama si `!(datoValido1)` se cumple. |
| [35](09_Entradas_Cine.cs#L35) | Guarda `0` en `asientos[i][j]`. |
| [39](09_Entradas_Cine.cs#L39) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="09-entradas-cine-l42"></a>

| Línea | Qué hace |
|---:|---|
| [42](09_Entradas_Cine.cs#L42) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [44](09_Entradas_Cine.cs#L44) | Guarda `Abrir_w("asientos.txt")` en `archivo`. |
| [45](09_Entradas_Cine.cs#L45) | Toma esta rama si `archivo == null` se cumple. |
| [47](09_Entradas_Cine.cs#L47) | Muestra sin cambiar de línea `"No se pudo guardar la sala.\n"`. |
| [48](09_Entradas_Cine.cs#L48) | Termina aquí la función. |
| [50](09_Entradas_Cine.cs#L50) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < FILAS; i++`. |
| [52](09_Entradas_Cine.cs#L52) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < COLUMNAS; j++`. |
| [54](09_Entradas_Cine.cs#L54) | Ejecuta `archivo!.Write($"{asientos[i][j]} ")` con los valores disponibles en este punto. |
| [56](09_Entradas_Cine.cs#L56) | Ejecuta `archivo!.Write("\n")` con los valores disponibles en este punto. |
| [58](09_Entradas_Cine.cs#L58) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="09-entradas-cine-l61"></a>

| Línea | Qué hace |
|---:|---|
| [61](09_Entradas_Cine.cs#L61) | Define `mostrarSala` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [63](09_Entradas_Cine.cs#L63) | Muestra sin cambiar de línea `"\n=== PANTALLA ===\n    1 2 3 4 5 6\n"`. |
| [64](09_Entradas_Cine.cs#L64) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < FILAS; i++`. |
| [66](09_Entradas_Cine.cs#L66) | Muestra sin cambiar de línea `$"F{i + 1}  "`. |
| [67](09_Entradas_Cine.cs#L67) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < COLUMNAS; j++`. |
| [69](09_Entradas_Cine.cs#L69) | Muestra sin cambiar de línea `$"{(((asientos[i][j] == 0 ? 'L' : 'X')))} "`. |
| [71](09_Entradas_Cine.cs#L71) | Termina la línea de salida. |
| [73](09_Entradas_Cine.cs#L73) | Muestra sin cambiar de línea `$"L = libre, X = ocupado \| RD$ {PRECIO:F2} por entrada\n"`. |

<a id="09-entradas-cine-l76"></a>

| Línea | Qué hace |
|---:|---|
| [76](09_Entradas_Cine.cs#L76) | Define `cambiarAsiento` con los parámetros `bool comprar`. El cuerpo se ejecuta al invocarla. |
| [78](09_Entradas_Cine.cs#L78) | Guarda `0` en `fila`. |
| [79](09_Entradas_Cine.cs#L79) | Guarda `0` en `columna`. |
| [80](09_Entradas_Cine.cs#L80) | Ejecuta `mostrarSala()` con los valores disponibles en este punto. |
| [81](09_Entradas_Cine.cs#L81) | Muestra sin cambiar de línea `"Fila (1-5): "`. |
| [82](09_Entradas_Cine.cs#L82) | Lee el siguiente dato y lo convierte a número para `fila`. |
| [83](09_Entradas_Cine.cs#L83) | Muestra sin cambiar de línea `"Asiento (1-6): "`. |
| [84](09_Entradas_Cine.cs#L84) | Lee el siguiente dato y lo convierte a número para `columna`. |
| [85](09_Entradas_Cine.cs#L85) | Toma esta rama si `(((fila < 1) \|\| (fila > FILAS)) \|\| (columna < 1)) \|\| (columna > COLUMNAS)` se cumple. |
| [87](09_Entradas_Cine.cs#L87) | Muestra sin cambiar de línea `"Asiento invalido.\n"`. |
| [88](09_Entradas_Cine.cs#L88) | Termina aquí la función. |
| [90](09_Entradas_Cine.cs#L90) | Decrementa `fila` en una unidad. |
| [91](09_Entradas_Cine.cs#L91) | Decrementa `columna` en una unidad. |
| [92](09_Entradas_Cine.cs#L92) | Toma esta rama si `comprar` se cumple. |
| [94](09_Entradas_Cine.cs#L94) | Toma esta rama si `asientos[fila][columna] == 1` se cumple. |
| [96](09_Entradas_Cine.cs#L96) | Muestra sin cambiar de línea `"Asiento ocupado.\n"`. |
| [97](09_Entradas_Cine.cs#L97) | Termina aquí la función. |
| [99](09_Entradas_Cine.cs#L99) | Guarda `1` en `asientos[fila][columna]`. |
| [100](09_Entradas_Cine.cs#L100) | Imprime `$"Entrada vendida: RD$ {PRECIO:F2}"`. |
| [102](09_Entradas_Cine.cs#L102) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [104](09_Entradas_Cine.cs#L104) | Toma esta rama si `asientos[fila][columna] == 0` se cumple. |
| [106](09_Entradas_Cine.cs#L106) | Muestra sin cambiar de línea `"Ese asiento ya esta libre.\n"`. |
| [107](09_Entradas_Cine.cs#L107) | Termina aquí la función. |
| [109](09_Entradas_Cine.cs#L109) | Guarda `0` en `asientos[fila][columna]`. |
| [110](09_Entradas_Cine.cs#L110) | Muestra sin cambiar de línea `"Entrada cancelada.\n"`. |
| [112](09_Entradas_Cine.cs#L112) | Ejecuta `guardar()` con los valores disponibles en este punto. |

<a id="09-entradas-cine-l115"></a>

| Línea | Qué hace |
|---:|---|
| [115](09_Entradas_Cine.cs#L115) | Define `reporte` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [117](09_Entradas_Cine.cs#L117) | Guarda `0` en `ocupados`. |
| [118](09_Entradas_Cine.cs#L118) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < FILAS; i++`. |
| [120](09_Entradas_Cine.cs#L120) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < COLUMNAS; j++`. |
| [122](09_Entradas_Cine.cs#L122) | Toma esta rama si `asientos[i][j] == 1` se cumple. |
| [124](09_Entradas_Cine.cs#L124) | Incrementa `ocupados` en una unidad. |
| [128](09_Entradas_Cine.cs#L128) | Imprime `$"Ocupados: {ocupados} \| Libres: {FILAS * COLUMNAS - ocupados}"`. |
| [129](09_Entradas_Cine.cs#L129) | Imprime `$"Valor de los boletos ocupados: RD$ {ocupados * PRECIO:F2}"`. |

<a id="09-entradas-cine-l132"></a>

| Línea | Qué hace |
|---:|---|
| [132](09_Entradas_Cine.cs#L132) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [134](09_Entradas_Cine.cs#L134) | Fija el punto como separador decimal en la lectura y la impresión. |
| [135](09_Entradas_Cine.cs#L135) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [136](09_Entradas_Cine.cs#L136) | Guarda `0` en `opcion`. |
| [137](09_Entradas_Cine.cs#L137) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [139](09_Entradas_Cine.cs#L139) | Muestra sin cambiar de línea `"\n=== CINE ===\n1. Mostrar asientos\n2. Comprar entrada\n3. Cancelar entrada\n4. Reporte de sala\n0. Sal…`. |
| [140](09_Entradas_Cine.cs#L140) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [141](09_Entradas_Cine.cs#L141) | Toma esta rama si `opcion == 1` se cumple. |
| [143](09_Entradas_Cine.cs#L143) | Ejecuta `mostrarSala()` con los valores disponibles en este punto. |
| [145](09_Entradas_Cine.cs#L145) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [147](09_Entradas_Cine.cs#L147) | Ejecuta `cambiarAsiento(true)` con los valores disponibles en este punto. |
| [149](09_Entradas_Cine.cs#L149) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [151](09_Entradas_Cine.cs#L151) | Ejecuta `cambiarAsiento(false)` con los valores disponibles en este punto. |
| [153](09_Entradas_Cine.cs#L153) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [155](09_Entradas_Cine.cs#L155) | Ejecuta `reporte()` con los valores disponibles en este punto. |
| [157](09_Entradas_Cine.cs#L157) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [160](09_Entradas_Cine.cs#L160) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [162](09_Entradas_Cine.cs#L162) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [165](09_Entradas_Cine.cs#L165) | Repite el bloque mientras `opcion != 0` se cumple. |
| [166](09_Entradas_Cine.cs#L166) | Termina aquí la función y devuelve `0`. |

Líneas [169–178](09_Entradas_Cine.cs#L169): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

Líneas [179–188](09_Entradas_Cine.cs#L179): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="09-entradas-cine-l189"></a>

| Línea | Qué hace |
|---:|---|
| [189](09_Entradas_Cine.cs#L189) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [191](09_Entradas_Cine.cs#L191) | Intenta la operación que puede fallar. |
| [192](09_Entradas_Cine.cs#L192) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="09-entradas-cine-l194"></a>

| Línea | Qué hace |
|---:|---|
| [194](09_Entradas_Cine.cs#L194) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [196](09_Entradas_Cine.cs#L196) | Intenta la operación que puede fallar. |
| [197](09_Entradas_Cine.cs#L197) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
