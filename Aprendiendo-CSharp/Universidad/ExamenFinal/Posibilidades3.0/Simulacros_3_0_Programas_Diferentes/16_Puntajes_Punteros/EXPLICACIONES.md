# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [16_Puntajes_Punteros.cs](16_Puntajes_Punteros.cs)

SIMULACRO 16 - ANALISIS DE PUNTAJES CON MEMORIA DINAMICA Pedir N notas, mostrarlas, calcular promedio, mayor, menor y ordenar. Practica: int*, new[], delete[], aritmetica de punteros, funciones, switch.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/16_Puntajes_Punteros/16_Puntajes_Punteros.cpp).

**Prueba:** comparación con C++. Entrada: `3 9 25 4 1 2 3 4 5 0`.

<a id="16-puntajes-punteros-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](16_Puntajes_Punteros.cs#L2) | Habilita los tipos de `System`. |
| [3](16_Puntajes_Punteros.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](16_Puntajes_Punteros.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="16-puntajes-punteros-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](16_Puntajes_Punteros.cs#L7) | Define `leerPuntajes` con los parámetros `int[] p, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [9](16_Puntajes_Punteros.cs#L9) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [11](16_Puntajes_Punteros.cs#L11) | Guarda `0` en `valor`. |
| [12](16_Puntajes_Punteros.cs#L12) | Muestra sin cambiar de línea `$"Puntaje {i + 1} (0-100): "`. |
| [13](16_Puntajes_Punteros.cs#L13) | Lee el siguiente dato y lo convierte a número para `valor`. |
| [14](16_Puntajes_Punteros.cs#L14) | Repite el bloque mientras `(valor < 0) \|\| (valor > 100)` se cumple. |
| [16](16_Puntajes_Punteros.cs#L16) | Muestra sin cambiar de línea `"Introduzca un valor entre 0 y 100: "`. |
| [17](16_Puntajes_Punteros.cs#L17) | Lee el siguiente dato y lo convierte a número para `valor`. |
| [19](16_Puntajes_Punteros.cs#L19) | Guarda `valor` en `p[i]`. |

<a id="16-puntajes-punteros-l24"></a>

| Línea | Qué hace |
|---:|---|
| [24](16_Puntajes_Punteros.cs#L24) | Define `mostrar` con los parámetros `int[] p, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [26](16_Puntajes_Punteros.cs#L26) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [28](16_Puntajes_Punteros.cs#L28) | Muestra sin cambiar de línea `$"{p[i]} "`. |
| [30](16_Puntajes_Punteros.cs#L30) | Termina la línea de salida. |

<a id="16-puntajes-punteros-l33"></a>

| Línea | Qué hace |
|---:|---|
| [33](16_Puntajes_Punteros.cs#L33) | Define `promedio` con los parámetros `int[] p, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [35](16_Puntajes_Punteros.cs#L35) | Guarda `0` en `suma`. |
| [36](16_Puntajes_Punteros.cs#L36) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [38](16_Puntajes_Punteros.cs#L38) | Añade al valor anterior de `suma` la expresión `p[i]`. |
| [40](16_Puntajes_Punteros.cs#L40) | Termina aquí la función y devuelve `(double)(suma) / cantidad`. |

<a id="16-puntajes-punteros-l43"></a>

| Línea | Qué hace |
|---:|---|
| [43](16_Puntajes_Punteros.cs#L43) | Define `extremos` con los parámetros `int[] p, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [45](16_Puntajes_Punteros.cs#L45) | Guarda `p[0]` en `mayor`. |
| [46](16_Puntajes_Punteros.cs#L46) | Guarda `p[0]` en `menor`. |
| [47](16_Puntajes_Punteros.cs#L47) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i < cantidad; i++`. |
| [49](16_Puntajes_Punteros.cs#L49) | Toma esta rama si `p[i] > mayor` se cumple. |
| [51](16_Puntajes_Punteros.cs#L51) | Guarda `p[i]` en `mayor`. |
| [53](16_Puntajes_Punteros.cs#L53) | Toma esta rama si `p[i] < menor` se cumple. |
| [55](16_Puntajes_Punteros.cs#L55) | Guarda `p[i]` en `menor`. |
| [58](16_Puntajes_Punteros.cs#L58) | Imprime `$"Mayor: {mayor} \| Menor: {menor}"`. |

<a id="16-puntajes-punteros-l61"></a>

| Línea | Qué hace |
|---:|---|
| [61](16_Puntajes_Punteros.cs#L61) | Define `ordenar` con los parámetros `int[] p, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [64](16_Puntajes_Punteros.cs#L64) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad - 1; i++`. |
| [66](16_Puntajes_Punteros.cs#L66) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < cantidad - 1 - i; j++`. |
| [68](16_Puntajes_Punteros.cs#L68) | Toma esta rama si `p[j] > p[j + 1]` se cumple. |
| [70](16_Puntajes_Punteros.cs#L70) | Guarda `p[j]` en `temporal`. |
| [71](16_Puntajes_Punteros.cs#L71) | Guarda `p[j + 1]` en `p[j]`. |
| [72](16_Puntajes_Punteros.cs#L72) | Guarda `temporal` en `1]`. |
| [76](16_Puntajes_Punteros.cs#L76) | Muestra sin cambiar de línea `"Arreglo ordenado.\n"`. |

<a id="16-puntajes-punteros-l79"></a>

| Línea | Qué hace |
|---:|---|
| [79](16_Puntajes_Punteros.cs#L79) | Define `guardar` con los parámetros `int[] p, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [81](16_Puntajes_Punteros.cs#L81) | Guarda `Abrir_w("puntajes.txt")` en `archivo`. |
| [82](16_Puntajes_Punteros.cs#L82) | Toma esta rama si `archivo == null` se cumple. |
| [84](16_Puntajes_Punteros.cs#L84) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [85](16_Puntajes_Punteros.cs#L85) | Termina aquí la función. |
| [87](16_Puntajes_Punteros.cs#L87) | Ejecuta `archivo!.Write($"Cantidad: {cantidad}\n")` con los valores disponibles en este punto. |
| [88](16_Puntajes_Punteros.cs#L88) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [90](16_Puntajes_Punteros.cs#L90) | Ejecuta `archivo!.Write($"{p[i]}\n")` con los valores disponibles en este punto. |
| [92](16_Puntajes_Punteros.cs#L92) | Ejecuta `archivo!.Write($"Promedio: {promedio(p, cantidad):F2}\n")` con los valores disponibles en este punto. |
| [93](16_Puntajes_Punteros.cs#L93) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [94](16_Puntajes_Punteros.cs#L94) | Muestra sin cambiar de línea `"Resultados guardados.\n"`. |

<a id="16-puntajes-punteros-l97"></a>

| Línea | Qué hace |
|---:|---|
| [97](16_Puntajes_Punteros.cs#L97) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [99](16_Puntajes_Punteros.cs#L99) | Fija el punto como separador decimal en la lectura y la impresión. |
| [100](16_Puntajes_Punteros.cs#L100) | Guarda `0` en `cantidad`. |
| [101](16_Puntajes_Punteros.cs#L101) | Muestra sin cambiar de línea `"¿Cuantos puntajes (1-100)? "`. |
| [102](16_Puntajes_Punteros.cs#L102) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [103](16_Puntajes_Punteros.cs#L103) | Repite el bloque mientras `(cantidad < 1) \|\| (cantidad > 100)` se cumple. |
| [105](16_Puntajes_Punteros.cs#L105) | Muestra sin cambiar de línea `"Introduzca una cantidad entre 1 y 100: "`. |
| [106](16_Puntajes_Punteros.cs#L106) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [108](16_Puntajes_Punteros.cs#L108) | Guarda `new int[cantidad]` en `puntajes`. |
| [110](16_Puntajes_Punteros.cs#L110) | Ejecuta `leerPuntajes(puntajes, cantidad)` con los valores disponibles en este punto. |
| [111](16_Puntajes_Punteros.cs#L111) | Guarda `0` en `opcion`. |
| [112](16_Puntajes_Punteros.cs#L112) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [114](16_Puntajes_Punteros.cs#L114) | Muestra sin cambiar de línea `"\n=== PUNTAJES ===\n1. Mostrar\n2. Promedio\n3. Mayor y menor\n4. Ordenar\n5. Guardar en archivo\n0. Sal…`. |
| [115](16_Puntajes_Punteros.cs#L115) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [116](16_Puntajes_Punteros.cs#L116) | Toma esta rama si `opcion == 1` se cumple. |
| [118](16_Puntajes_Punteros.cs#L118) | Ejecuta `mostrar(puntajes, cantidad)` con los valores disponibles en este punto. |
| [120](16_Puntajes_Punteros.cs#L120) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [122](16_Puntajes_Punteros.cs#L122) | Imprime `$"Promedio: {promedio(puntajes, cantidad):F2}"`. |
| [124](16_Puntajes_Punteros.cs#L124) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [126](16_Puntajes_Punteros.cs#L126) | Ejecuta `extremos(puntajes, cantidad)` con los valores disponibles en este punto. |
| [128](16_Puntajes_Punteros.cs#L128) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [130](16_Puntajes_Punteros.cs#L130) | Ejecuta `ordenar(puntajes, cantidad)` con los valores disponibles en este punto. |
| [132](16_Puntajes_Punteros.cs#L132) | Toma esta rama si `if (opcion == 5)` se cumple. |
| [134](16_Puntajes_Punteros.cs#L134) | Ejecuta `guardar(puntajes, cantidad)` con los valores disponibles en este punto. |
| [136](16_Puntajes_Punteros.cs#L136) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [139](16_Puntajes_Punteros.cs#L139) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [141](16_Puntajes_Punteros.cs#L141) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [144](16_Puntajes_Punteros.cs#L144) | Repite el bloque mientras `opcion != 0` se cumple. |
| [147](16_Puntajes_Punteros.cs#L147) | Guarda `Array.Empty<int>()` en `puntajes`. |
| [148](16_Puntajes_Punteros.cs#L148) | Termina aquí la función y devuelve `0`. |

Líneas [151–160](16_Puntajes_Punteros.cs#L151): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="16-puntajes-punteros-l161"></a>

| Línea | Qué hace |
|---:|---|
| [161](16_Puntajes_Punteros.cs#L161) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [163](16_Puntajes_Punteros.cs#L163) | Intenta la operación que puede fallar. |
| [164](16_Puntajes_Punteros.cs#L164) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
