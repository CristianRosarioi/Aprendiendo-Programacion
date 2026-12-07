# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [11_Torneo_Con_Vectores.cs](11_Torneo_Con_Vectores.cs)

SIMULACRO 11 - TORNEO DE JUGADORES CON VECTOR Registrar jugadores, sumar puntos, ordenar resultados y guardar torneo. Practica: vector, struct, funciones, ciclos, bubble sort, fstream.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/11_Torneo_Con_Vectores/11_Torneo_Con_Vectores.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ Ana Ruiz ↵ 1 ↵ Sol Paz ↵ 2 ↵ Sol Paz ↵ 7 0`.

<a id="11-torneo-con-vectores-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](11_Torneo_Con_Vectores.cs#L2) | Habilita los tipos de `System`. |
| [3](11_Torneo_Con_Vectores.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](11_Torneo_Con_Vectores.cs#L4) | Habilita los tipos de `System.IO`. |
| [6](11_Torneo_Con_Vectores.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](11_Torneo_Con_Vectores.cs#L8) | Define `class Jugador`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](11_Torneo_Con_Vectores.cs#L10) | Guarda `""` en `nombre`. |
| [11](11_Torneo_Con_Vectores.cs#L11) | Guarda `0` en `puntos`. |
| [12](11_Torneo_Con_Vectores.cs#L12) | Al llamar a `Copiar`, evalúa `(Jugador)MemberwiseClone()`. |
| [15](11_Torneo_Con_Vectores.cs#L15) | Guarda `new()` en `jugadores`. |

<a id="11-torneo-con-vectores-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](11_Torneo_Con_Vectores.cs#L17) | Define `buscar` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [19](11_Torneo_Con_Vectores.cs#L19) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < (int)(jugadores.Count); i++`. |
| [21](11_Torneo_Con_Vectores.cs#L21) | Toma esta rama si `jugadores[i].nombre == nombre` se cumple. |
| [23](11_Torneo_Con_Vectores.cs#L23) | Termina aquí la función y devuelve `i`. |
| [26](11_Torneo_Con_Vectores.cs#L26) | Termina aquí la función y devuelve `-1`. |

<a id="11-torneo-con-vectores-l29"></a>

| Línea | Qué hace |
|---:|---|
| [29](11_Torneo_Con_Vectores.cs#L29) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [31](11_Torneo_Con_Vectores.cs#L31) | Guarda `Abrir_r("torneo.txt")` en `archivo`. |
| [32](11_Torneo_Con_Vectores.cs#L32) | Toma esta rama si `archivo == null` se cumple. |
| [34](11_Torneo_Con_Vectores.cs#L34) | Termina aquí la función. |
| [36](11_Torneo_Con_Vectores.cs#L36) | Guarda `new()` en `j`. |
| [37](11_Torneo_Con_Vectores.cs#L37) | Repite el bloque mientras `true` se cumple. |
| [39](11_Torneo_Con_Vectores.cs#L39) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [40](11_Torneo_Con_Vectores.cs#L40) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [42](11_Torneo_Con_Vectores.cs#L42) | Guarda `lineaLeida1` en `j.nombre`. |
| [44](11_Torneo_Con_Vectores.cs#L44) | Toma esta rama si `lineaLeida1 == null` se cumple. |
| [46](11_Torneo_Con_Vectores.cs#L46) | Sale del ciclo o de la alternativa actual. |
| [48](11_Torneo_Con_Vectores.cs#L48) | Toma esta rama si `j.nombre == ""` se cumple. |
| [50](11_Torneo_Con_Vectores.cs#L50) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [52](11_Torneo_Con_Vectores.cs#L52) | Guarda `true` en `datoValido2`. |
| [53](11_Torneo_Con_Vectores.cs#L53) | Intenta la operación que puede fallar. |
| [55](11_Torneo_Con_Vectores.cs#L55) | Guarda `int.Parse(PalabraArchivo(archivo))` en `j.puntos`. |
| [57](11_Torneo_Con_Vectores.cs#L57) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [59](11_Torneo_Con_Vectores.cs#L59) | Guarda `false` en `datoValido2`. |
| [61](11_Torneo_Con_Vectores.cs#L61) | Toma esta rama si `!(datoValido2)` se cumple. |
| [63](11_Torneo_Con_Vectores.cs#L63) | Sale del ciclo o de la alternativa actual. |
| [65](11_Torneo_Con_Vectores.cs#L65) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [66](11_Torneo_Con_Vectores.cs#L66) | Ejecuta `jugadores.Add(j.Copiar())` con los valores disponibles en este punto. |
| [68](11_Torneo_Con_Vectores.cs#L68) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="11-torneo-con-vectores-l71"></a>

| Línea | Qué hace |
|---:|---|
| [71](11_Torneo_Con_Vectores.cs#L71) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [73](11_Torneo_Con_Vectores.cs#L73) | Guarda `Abrir_w("torneo.txt")` en `archivo`. |
| [74](11_Torneo_Con_Vectores.cs#L74) | Toma esta rama si `archivo == null` se cumple. |
| [76](11_Torneo_Con_Vectores.cs#L76) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [77](11_Torneo_Con_Vectores.cs#L77) | Termina aquí la función. |
| [79](11_Torneo_Con_Vectores.cs#L79) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < (int)(jugadores.Count); i++`. |
| [81](11_Torneo_Con_Vectores.cs#L81) | Ejecuta `archivo!.Write($"{jugadores[i].nombre}\n{jugadores[i].puntos}\n")` con los valores disponibles en este punto. |
| [83](11_Torneo_Con_Vectores.cs#L83) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="11-torneo-con-vectores-l86"></a>

| Línea | Qué hace |
|---:|---|
| [86](11_Torneo_Con_Vectores.cs#L86) | Define `registrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [88](11_Torneo_Con_Vectores.cs#L88) | Guarda `new()` en `j`. |
| [89](11_Torneo_Con_Vectores.cs#L89) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [90](11_Torneo_Con_Vectores.cs#L90) | Muestra sin cambiar de línea `"Nombre del jugador: "`. |
| [91](11_Torneo_Con_Vectores.cs#L91) | Lee una línea completa para `j.nombre`. |
| [92](11_Torneo_Con_Vectores.cs#L92) | Toma esta rama si `(j.nombre == "") \|\| (buscar(j.nombre) != -1)` se cumple. |
| [94](11_Torneo_Con_Vectores.cs#L94) | Muestra sin cambiar de línea `"Nombre vacio o repetido.\n"`. |
| [95](11_Torneo_Con_Vectores.cs#L95) | Termina aquí la función. |
| [97](11_Torneo_Con_Vectores.cs#L97) | Guarda `0` en `j.puntos`. |
| [98](11_Torneo_Con_Vectores.cs#L98) | Ejecuta `jugadores.Add(j.Copiar())` con los valores disponibles en este punto. |
| [99](11_Torneo_Con_Vectores.cs#L99) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [100](11_Torneo_Con_Vectores.cs#L100) | Muestra sin cambiar de línea `"Jugador registrado.\n"`. |

<a id="11-torneo-con-vectores-l103"></a>

| Línea | Qué hace |
|---:|---|
| [103](11_Torneo_Con_Vectores.cs#L103) | Define `sumarPuntos` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [105](11_Torneo_Con_Vectores.cs#L105) | Guarda `""` en `nombre`. |
| [106](11_Torneo_Con_Vectores.cs#L106) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [107](11_Torneo_Con_Vectores.cs#L107) | Muestra sin cambiar de línea `"Nombre: "`. |
| [108](11_Torneo_Con_Vectores.cs#L108) | Lee una línea completa para `nombre`. |
| [109](11_Torneo_Con_Vectores.cs#L109) | Guarda `buscar(nombre)` en `i`. |
| [110](11_Torneo_Con_Vectores.cs#L110) | Toma esta rama si `i == -1` se cumple. |
| [112](11_Torneo_Con_Vectores.cs#L112) | Muestra sin cambiar de línea `"No existe.\n"`. |
| [113](11_Torneo_Con_Vectores.cs#L113) | Termina aquí la función. |
| [115](11_Torneo_Con_Vectores.cs#L115) | Guarda `0` en `puntos`. |
| [116](11_Torneo_Con_Vectores.cs#L116) | Muestra sin cambiar de línea `"Puntos ganados (positivos): "`. |
| [117](11_Torneo_Con_Vectores.cs#L117) | Lee el siguiente dato y lo convierte a número para `puntos`. |
| [118](11_Torneo_Con_Vectores.cs#L118) | Toma esta rama si `puntos <= 0` se cumple. |
| [120](11_Torneo_Con_Vectores.cs#L120) | Muestra sin cambiar de línea `"Puntos invalidos.\n"`. |
| [121](11_Torneo_Con_Vectores.cs#L121) | Termina aquí la función. |
| [123](11_Torneo_Con_Vectores.cs#L123) | Añade al valor anterior de `jugadores[i].puntos` la expresión `puntos`. |
| [124](11_Torneo_Con_Vectores.cs#L124) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [125](11_Torneo_Con_Vectores.cs#L125) | Muestra sin cambiar de línea `"Puntuacion actualizada.\n"`. |

<a id="11-torneo-con-vectores-l128"></a>

| Línea | Qué hace |
|---:|---|
| [128](11_Torneo_Con_Vectores.cs#L128) | Define `clasificacion` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [131](11_Torneo_Con_Vectores.cs#L131) | Guarda `jugadores` en `ordenados`. |
| [132](11_Torneo_Con_Vectores.cs#L132) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < (int)(ordenados.Count); i++`. |
| [134](11_Torneo_Con_Vectores.cs#L134) | Guarda `0` en `j`. |
| [135](11_Torneo_Con_Vectores.cs#L135) | Repite el bloque mientras `j + 1 < (int)(ordenados.Count) - i` se cumple. |
| [137](11_Torneo_Con_Vectores.cs#L137) | Toma esta rama si `ordenados[j].puntos < ordenados[j + 1].puntos` se cumple. |
| [139](11_Torneo_Con_Vectores.cs#L139) | Guarda `ordenados[j]` en `temp`. |
| [140](11_Torneo_Con_Vectores.cs#L140) | Guarda `ordenados[j + 1]` en `ordenados[j]`. |
| [141](11_Torneo_Con_Vectores.cs#L141) | Guarda `temp` en `1]`. |
| [143](11_Torneo_Con_Vectores.cs#L143) | Incrementa `j` en una unidad. |
| [146](11_Torneo_Con_Vectores.cs#L146) | Toma esta rama si `ordenados.Count == 0` se cumple. |
| [148](11_Torneo_Con_Vectores.cs#L148) | Muestra sin cambiar de línea `"Sin jugadores.\n"`. |
| [150](11_Torneo_Con_Vectores.cs#L150) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < (int)(ordenados.Count); i++`. |
| [152](11_Torneo_Con_Vectores.cs#L152) | Muestra sin cambiar de línea `$"{i + 1}. {ordenados[i].nombre} - {ordenados[i].puntos} puntos\n"`. |

<a id="11-torneo-con-vectores-l156"></a>

| Línea | Qué hace |
|---:|---|
| [156](11_Torneo_Con_Vectores.cs#L156) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [158](11_Torneo_Con_Vectores.cs#L158) | Fija el punto como separador decimal en la lectura y la impresión. |
| [159](11_Torneo_Con_Vectores.cs#L159) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [160](11_Torneo_Con_Vectores.cs#L160) | Guarda `0` en `opcion`. |
| [161](11_Torneo_Con_Vectores.cs#L161) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [163](11_Torneo_Con_Vectores.cs#L163) | Muestra sin cambiar de línea `"\n=== TORNEO ===\n1. Registrar jugador\n2. Sumar puntos\n3. Clasificacion\n0. Salir\nOpcion: "`. |
| [164](11_Torneo_Con_Vectores.cs#L164) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [165](11_Torneo_Con_Vectores.cs#L165) | Toma esta rama si `opcion == 1` se cumple. |
| [167](11_Torneo_Con_Vectores.cs#L167) | Ejecuta `registrar()` con los valores disponibles en este punto. |
| [169](11_Torneo_Con_Vectores.cs#L169) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [171](11_Torneo_Con_Vectores.cs#L171) | Ejecuta `sumarPuntos()` con los valores disponibles en este punto. |
| [173](11_Torneo_Con_Vectores.cs#L173) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [175](11_Torneo_Con_Vectores.cs#L175) | Ejecuta `clasificacion()` con los valores disponibles en este punto. |
| [177](11_Torneo_Con_Vectores.cs#L177) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [180](11_Torneo_Con_Vectores.cs#L180) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [182](11_Torneo_Con_Vectores.cs#L182) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [185](11_Torneo_Con_Vectores.cs#L185) | Repite el bloque mientras `opcion != 0` se cumple. |
| [186](11_Torneo_Con_Vectores.cs#L186) | Termina aquí la función y devuelve `0`. |

Líneas [189–198](11_Torneo_Con_Vectores.cs#L189): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="11-torneo-con-vectores-l199"></a>

| Línea | Qué hace |
|---:|---|
| [199](11_Torneo_Con_Vectores.cs#L199) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [200–209](11_Torneo_Con_Vectores.cs#L200): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="11-torneo-con-vectores-l210"></a>

| Línea | Qué hace |
|---:|---|
| [210](11_Torneo_Con_Vectores.cs#L210) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [212](11_Torneo_Con_Vectores.cs#L212) | Intenta la operación que puede fallar. |
| [213](11_Torneo_Con_Vectores.cs#L213) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="11-torneo-con-vectores-l215"></a>

| Línea | Qué hace |
|---:|---|
| [215](11_Torneo_Con_Vectores.cs#L215) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [217](11_Torneo_Con_Vectores.cs#L217) | Intenta la operación que puede fallar. |
| [218](11_Torneo_Con_Vectores.cs#L218) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
