# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [12_Encuesta_Votos.cs](12_Encuesta_Votos.cs)

SIMULACRO 12 - ENCUESTA DE PREFERENCIAS Registrar respuestas, mostrar porcentajes y la opcion mas elegida. Practica: arreglo contador, funciones, switch, ciclos y archivos. Encuesta ficticia sobre metodos de transporte, no un sistema electoral.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/12_Encuesta_Votos/12_Encuesta_Votos.cpp).

**Prueba:** comparación con C++. Entrada: `1 1 1 3 1 3 2 0`.

<a id="12-encuesta-votos-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](12_Encuesta_Votos.cs#L2) | Habilita los tipos de `System`. |
| [3](12_Encuesta_Votos.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](12_Encuesta_Votos.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](12_Encuesta_Votos.cs#L7) | Guarda `4` en `OPCIONES`. |
| [8](12_Encuesta_Votos.cs#L8) | Guarda `{ 0, 0, 0, 0 }` en `votos`. |
| [9](12_Encuesta_Votos.cs#L9) | Guarda `{ "Autobus", "Motor", "Carro", "Bicicleta" }` en `nombres`. |

<a id="12-encuesta-votos-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](12_Encuesta_Votos.cs#L11) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](12_Encuesta_Votos.cs#L13) | Guarda `Abrir_r("encuesta.txt")` en `archivo`. |
| [14](12_Encuesta_Votos.cs#L14) | Toma esta rama si `archivo == null` se cumple. |
| [16](12_Encuesta_Votos.cs#L16) | Termina aquí la función. |
| [18](12_Encuesta_Votos.cs#L18) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < OPCIONES; i++`. |
| [20](12_Encuesta_Votos.cs#L20) | Guarda `true` en `datoValido1`. |
| [21](12_Encuesta_Votos.cs#L21) | Intenta la operación que puede fallar. |
| [23](12_Encuesta_Votos.cs#L23) | Guarda `int.Parse(PalabraArchivo(archivo))` en `votos[i]`. |
| [25](12_Encuesta_Votos.cs#L25) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [27](12_Encuesta_Votos.cs#L27) | Guarda `false` en `datoValido1`. |
| [29](12_Encuesta_Votos.cs#L29) | Toma esta rama si `!(datoValido1)` se cumple. |
| [31](12_Encuesta_Votos.cs#L31) | Guarda `0` en `votos[i]`. |
| [34](12_Encuesta_Votos.cs#L34) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="12-encuesta-votos-l37"></a>

| Línea | Qué hace |
|---:|---|
| [37](12_Encuesta_Votos.cs#L37) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [39](12_Encuesta_Votos.cs#L39) | Guarda `Abrir_w("encuesta.txt")` en `archivo`. |
| [40](12_Encuesta_Votos.cs#L40) | Toma esta rama si `archivo == null` se cumple. |
| [42](12_Encuesta_Votos.cs#L42) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [43](12_Encuesta_Votos.cs#L43) | Termina aquí la función. |
| [45](12_Encuesta_Votos.cs#L45) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < OPCIONES; i++`. |
| [47](12_Encuesta_Votos.cs#L47) | Ejecuta `archivo!.Write($"{votos[i]}\n")` con los valores disponibles en este punto. |
| [49](12_Encuesta_Votos.cs#L49) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="12-encuesta-votos-l52"></a>

| Línea | Qué hace |
|---:|---|
| [52](12_Encuesta_Votos.cs#L52) | Define `registrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [54](12_Encuesta_Votos.cs#L54) | Guarda `0` en `opcion`. |
| [55](12_Encuesta_Votos.cs#L55) | Muestra sin cambiar de línea `"\n¿Que transporte utilizas mas?\n"`. |
| [56](12_Encuesta_Votos.cs#L56) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < OPCIONES; i++`. |
| [58](12_Encuesta_Votos.cs#L58) | Imprime `$"{i + 1}. {nombres[i]}"`. |
| [60](12_Encuesta_Votos.cs#L60) | Muestra sin cambiar de línea `"Respuesta (1-4): "`. |
| [61](12_Encuesta_Votos.cs#L61) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [62](12_Encuesta_Votos.cs#L62) | Toma esta rama si `(opcion < 1) \|\| (opcion > OPCIONES)` se cumple. |
| [64](12_Encuesta_Votos.cs#L64) | Muestra sin cambiar de línea `"Respuesta invalida.\n"`. |
| [65](12_Encuesta_Votos.cs#L65) | Termina aquí la función. |
| [67](12_Encuesta_Votos.cs#L67) | Incrementa `votos[opcion - 1]` en una unidad. |
| [68](12_Encuesta_Votos.cs#L68) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [69](12_Encuesta_Votos.cs#L69) | Muestra sin cambiar de línea `"Respuesta registrada.\n"`. |

<a id="12-encuesta-votos-l72"></a>

| Línea | Qué hace |
|---:|---|
| [72](12_Encuesta_Votos.cs#L72) | Define `reporte` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [74](12_Encuesta_Votos.cs#L74) | Guarda `0` en `total`. |
| [75](12_Encuesta_Votos.cs#L75) | Guarda `0` en `mayor`. |
| [76](12_Encuesta_Votos.cs#L76) | Guarda `0` en `ganador`. |
| [77](12_Encuesta_Votos.cs#L77) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < OPCIONES; i++`. |
| [79](12_Encuesta_Votos.cs#L79) | Añade al valor anterior de `total` la expresión `votos[i]`. |
| [81](12_Encuesta_Votos.cs#L81) | Toma esta rama si `total == 0` se cumple. |
| [83](12_Encuesta_Votos.cs#L83) | Muestra sin cambiar de línea `"Todavia no hay respuestas.\n"`. |
| [84](12_Encuesta_Votos.cs#L84) | Termina aquí la función. |
| [86](12_Encuesta_Votos.cs#L86) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < OPCIONES; i++`. |
| [88](12_Encuesta_Votos.cs#L88) | Guarda `votos[i] * 100.0 / total` en `porcentaje`. |
| [89](12_Encuesta_Votos.cs#L89) | Muestra sin cambiar de línea `$"{nombres[i]}: {votos[i]} respuestas ({porcentaje:F2}%)\n"`. |
| [90](12_Encuesta_Votos.cs#L90) | Toma esta rama si `votos[i] > mayor` se cumple. |
| [92](12_Encuesta_Votos.cs#L92) | Guarda `votos[i]` en `mayor`. |
| [93](12_Encuesta_Votos.cs#L93) | Guarda `i` en `ganador`. |
| [96](12_Encuesta_Votos.cs#L96) | Imprime `$"Total: {total} \| Mas elegido: {nombres[ganador]}"`. |

<a id="12-encuesta-votos-l99"></a>

| Línea | Qué hace |
|---:|---|
| [99](12_Encuesta_Votos.cs#L99) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [101](12_Encuesta_Votos.cs#L101) | Fija el punto como separador decimal en la lectura y la impresión. |
| [102](12_Encuesta_Votos.cs#L102) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [103](12_Encuesta_Votos.cs#L103) | Guarda `0` en `opcion`. |
| [104](12_Encuesta_Votos.cs#L104) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [106](12_Encuesta_Votos.cs#L106) | Muestra sin cambiar de línea `"\n=== ENCUESTA ===\n1. Registrar respuesta\n2. Ver resultados\n0. Salir\nOpcion: "`. |
| [107](12_Encuesta_Votos.cs#L107) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [108](12_Encuesta_Votos.cs#L108) | Toma esta rama si `opcion == 1` se cumple. |
| [110](12_Encuesta_Votos.cs#L110) | Ejecuta `registrar()` con los valores disponibles en este punto. |
| [112](12_Encuesta_Votos.cs#L112) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [114](12_Encuesta_Votos.cs#L114) | Ejecuta `reporte()` con los valores disponibles en este punto. |
| [116](12_Encuesta_Votos.cs#L116) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [119](12_Encuesta_Votos.cs#L119) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [121](12_Encuesta_Votos.cs#L121) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [124](12_Encuesta_Votos.cs#L124) | Repite el bloque mientras `opcion != 0` se cumple. |
| [125](12_Encuesta_Votos.cs#L125) | Termina aquí la función y devuelve `0`. |

Líneas [128–137](12_Encuesta_Votos.cs#L128): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

Líneas [138–147](12_Encuesta_Votos.cs#L138): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="12-encuesta-votos-l148"></a>

| Línea | Qué hace |
|---:|---|
| [148](12_Encuesta_Votos.cs#L148) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [150](12_Encuesta_Votos.cs#L150) | Intenta la operación que puede fallar. |
| [151](12_Encuesta_Votos.cs#L151) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="12-encuesta-votos-l153"></a>

| Línea | Qué hace |
|---:|---|
| [153](12_Encuesta_Votos.cs#L153) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [155](12_Encuesta_Votos.cs#L155) | Intenta la operación que puede fallar. |
| [156](12_Encuesta_Votos.cs#L156) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
