# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [15_Asistencia_Matriz.cs](15_Asistencia_Matriz.cs)

SIMULACRO 15 - CONTROL SEMANAL DE ASISTENCIA Cinco alumnos, cinco dias, asistencia en matriz [5][5]. Practica: matrices, for anidados, funciones, switch y archivos.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/15_Asistencia_Matriz/15_Asistencia_Matriz.cpp).

**Prueba:** comparación con C++. Entrada: `1 2 1 0 1 0 1 2 0`.

<a id="15-asistencia-matriz-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](15_Asistencia_Matriz.cs#L2) | Habilita los tipos de `System`. |
| [3](15_Asistencia_Matriz.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](15_Asistencia_Matriz.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](15_Asistencia_Matriz.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](15_Asistencia_Matriz.cs#L8) | Guarda `5` en `ALUMNOS`. |
| [9](15_Asistencia_Matriz.cs#L9) | Guarda `5` en `DIAS`. |
| [10](15_Asistencia_Matriz.cs#L10) | Guarda `{ "Ana", "Luis", "Rosa", "Pedro", "Maria" }` en `alumnos`. |
| [11](15_Asistencia_Matriz.cs#L11) | Guarda `Enumerable.Range(0, ALUMNOS).Select(_ => new int[DIAS]).ToArray()` en `asistencia`. |

<a id="15-asistencia-matriz-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](15_Asistencia_Matriz.cs#L13) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](15_Asistencia_Matriz.cs#L15) | Guarda `Abrir_r("asistencia.txt")` en `archivo`. |
| [16](15_Asistencia_Matriz.cs#L16) | Toma esta rama si `archivo == null` se cumple. |
| [18](15_Asistencia_Matriz.cs#L18) | Termina aquí la función. |
| [20](15_Asistencia_Matriz.cs#L20) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < ALUMNOS; i++`. |
| [22](15_Asistencia_Matriz.cs#L22) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < DIAS; j++`. |
| [24](15_Asistencia_Matriz.cs#L24) | Guarda `true` en `datoValido1`. |
| [25](15_Asistencia_Matriz.cs#L25) | Intenta la operación que puede fallar. |
| [27](15_Asistencia_Matriz.cs#L27) | Guarda `int.Parse(PalabraArchivo(archivo))` en `asistencia[i][j]`. |
| [29](15_Asistencia_Matriz.cs#L29) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [31](15_Asistencia_Matriz.cs#L31) | Guarda `false` en `datoValido1`. |
| [33](15_Asistencia_Matriz.cs#L33) | Toma esta rama si `!(datoValido1)` se cumple. |
| [35](15_Asistencia_Matriz.cs#L35) | Guarda `0` en `asistencia[i][j]`. |
| [39](15_Asistencia_Matriz.cs#L39) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="15-asistencia-matriz-l42"></a>

| Línea | Qué hace |
|---:|---|
| [42](15_Asistencia_Matriz.cs#L42) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [44](15_Asistencia_Matriz.cs#L44) | Guarda `Abrir_w("asistencia.txt")` en `archivo`. |
| [45](15_Asistencia_Matriz.cs#L45) | Toma esta rama si `archivo == null` se cumple. |
| [47](15_Asistencia_Matriz.cs#L47) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [48](15_Asistencia_Matriz.cs#L48) | Termina aquí la función. |
| [50](15_Asistencia_Matriz.cs#L50) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < ALUMNOS; i++`. |
| [52](15_Asistencia_Matriz.cs#L52) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < DIAS; j++`. |
| [54](15_Asistencia_Matriz.cs#L54) | Ejecuta `archivo!.Write($"{asistencia[i][j]} ")` con los valores disponibles en este punto. |
| [56](15_Asistencia_Matriz.cs#L56) | Ejecuta `archivo!.Write("\n")` con los valores disponibles en este punto. |
| [58](15_Asistencia_Matriz.cs#L58) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="15-asistencia-matriz-l61"></a>

| Línea | Qué hace |
|---:|---|
| [61](15_Asistencia_Matriz.cs#L61) | Define `mostrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [63](15_Asistencia_Matriz.cs#L63) | Muestra sin cambiar de línea `$"{"Alumno",-13}L M X J V \| Total\n"`. |
| [64](15_Asistencia_Matriz.cs#L64) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < ALUMNOS; i++`. |
| [66](15_Asistencia_Matriz.cs#L66) | Guarda `0` en `total`. |
| [67](15_Asistencia_Matriz.cs#L67) | Muestra sin cambiar de línea `$"{alumnos[i],-13}"`. |
| [68](15_Asistencia_Matriz.cs#L68) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < DIAS; j++`. |
| [70](15_Asistencia_Matriz.cs#L70) | Muestra sin cambiar de línea `$"{asistencia[i][j]} "`. |
| [71](15_Asistencia_Matriz.cs#L71) | Añade al valor anterior de `total` la expresión `asistencia[i][j]`. |
| [73](15_Asistencia_Matriz.cs#L73) | Muestra sin cambiar de línea `$"\| {total}/5\n"`. |

<a id="15-asistencia-matriz-l77"></a>

| Línea | Qué hace |
|---:|---|
| [77](15_Asistencia_Matriz.cs#L77) | Define `registrarDia` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [79](15_Asistencia_Matriz.cs#L79) | Guarda `0` en `dia`. |
| [80](15_Asistencia_Matriz.cs#L80) | Muestra sin cambiar de línea `"Dia (1=Lunes ... 5=Viernes): "`. |
| [81](15_Asistencia_Matriz.cs#L81) | Lee el siguiente dato y lo convierte a número para `dia`. |
| [82](15_Asistencia_Matriz.cs#L82) | Toma esta rama si `(dia < 1) \|\| (dia > DIAS)` se cumple. |
| [84](15_Asistencia_Matriz.cs#L84) | Muestra sin cambiar de línea `"Dia invalido.\n"`. |
| [85](15_Asistencia_Matriz.cs#L85) | Termina aquí la función. |
| [87](15_Asistencia_Matriz.cs#L87) | Decrementa `dia` en una unidad. |
| [88](15_Asistencia_Matriz.cs#L88) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < ALUMNOS; i++`. |
| [90](15_Asistencia_Matriz.cs#L90) | Guarda `0` en `valor`. |
| [91](15_Asistencia_Matriz.cs#L91) | Muestra sin cambiar de línea `$"{alumnos[i]} asistio? (1=Si, 0=No): "`. |
| [92](15_Asistencia_Matriz.cs#L92) | Lee el siguiente dato y lo convierte a número para `valor`. |
| [93](15_Asistencia_Matriz.cs#L93) | Repite el bloque mientras `(valor != 0) && (valor != 1)` se cumple. |
| [95](15_Asistencia_Matriz.cs#L95) | Muestra sin cambiar de línea `"Introduzca 1 o 0: "`. |
| [96](15_Asistencia_Matriz.cs#L96) | Lee el siguiente dato y lo convierte a número para `valor`. |
| [98](15_Asistencia_Matriz.cs#L98) | Guarda `valor` en `asistencia[i][dia]`. |
| [100](15_Asistencia_Matriz.cs#L100) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [101](15_Asistencia_Matriz.cs#L101) | Muestra sin cambiar de línea `"Asistencia del dia guardada.\n"`. |

<a id="15-asistencia-matriz-l104"></a>

| Línea | Qué hace |
|---:|---|
| [104](15_Asistencia_Matriz.cs#L104) | Define `reporteDia` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [106](15_Asistencia_Matriz.cs#L106) | Guarda `0` en `dia`. |
| [107](15_Asistencia_Matriz.cs#L107) | Guarda `0` en `presentes`. |
| [108](15_Asistencia_Matriz.cs#L108) | Muestra sin cambiar de línea `"Dia (1-5): "`. |
| [109](15_Asistencia_Matriz.cs#L109) | Lee el siguiente dato y lo convierte a número para `dia`. |
| [110](15_Asistencia_Matriz.cs#L110) | Toma esta rama si `(dia < 1) \|\| (dia > DIAS)` se cumple. |
| [112](15_Asistencia_Matriz.cs#L112) | Muestra sin cambiar de línea `"Dia invalido.\n"`. |
| [113](15_Asistencia_Matriz.cs#L113) | Termina aquí la función. |
| [115](15_Asistencia_Matriz.cs#L115) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < ALUMNOS; i++`. |
| [117](15_Asistencia_Matriz.cs#L117) | Añade al valor anterior de `presentes` la expresión `asistencia[i][dia - 1]`. |
| [119](15_Asistencia_Matriz.cs#L119) | Imprime `$"Presentes: {presentes} \| Ausentes: {ALUMNOS - presentes}"`. |

<a id="15-asistencia-matriz-l122"></a>

| Línea | Qué hace |
|---:|---|
| [122](15_Asistencia_Matriz.cs#L122) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [124](15_Asistencia_Matriz.cs#L124) | Fija el punto como separador decimal en la lectura y la impresión. |
| [125](15_Asistencia_Matriz.cs#L125) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [126](15_Asistencia_Matriz.cs#L126) | Guarda `0` en `opcion`. |
| [127](15_Asistencia_Matriz.cs#L127) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [129](15_Asistencia_Matriz.cs#L129) | Muestra sin cambiar de línea `"\n=== ASISTENCIA ===\n1. Registrar dia\n2. Ver tabla semanal\n3. Resumen de dia\n0. Salir\nOpcion: "`. |
| [130](15_Asistencia_Matriz.cs#L130) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [131](15_Asistencia_Matriz.cs#L131) | Toma esta rama si `opcion == 1` se cumple. |
| [133](15_Asistencia_Matriz.cs#L133) | Ejecuta `registrarDia()` con los valores disponibles en este punto. |
| [135](15_Asistencia_Matriz.cs#L135) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [137](15_Asistencia_Matriz.cs#L137) | Ejecuta `mostrar()` con los valores disponibles en este punto. |
| [139](15_Asistencia_Matriz.cs#L139) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [141](15_Asistencia_Matriz.cs#L141) | Ejecuta `reporteDia()` con los valores disponibles en este punto. |
| [143](15_Asistencia_Matriz.cs#L143) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [146](15_Asistencia_Matriz.cs#L146) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [148](15_Asistencia_Matriz.cs#L148) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [151](15_Asistencia_Matriz.cs#L151) | Repite el bloque mientras `opcion != 0` se cumple. |
| [152](15_Asistencia_Matriz.cs#L152) | Termina aquí la función y devuelve `0`. |

Líneas [155–164](15_Asistencia_Matriz.cs#L155): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

Líneas [165–174](15_Asistencia_Matriz.cs#L165): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="15-asistencia-matriz-l175"></a>

| Línea | Qué hace |
|---:|---|
| [175](15_Asistencia_Matriz.cs#L175) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [177](15_Asistencia_Matriz.cs#L177) | Intenta la operación que puede fallar. |
| [178](15_Asistencia_Matriz.cs#L178) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="15-asistencia-matriz-l180"></a>

| Línea | Qué hace |
|---:|---|
| [180](15_Asistencia_Matriz.cs#L180) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [182](15_Asistencia_Matriz.cs#L182) | Intenta la operación que puede fallar. |
| [183](15_Asistencia_Matriz.cs#L183) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
