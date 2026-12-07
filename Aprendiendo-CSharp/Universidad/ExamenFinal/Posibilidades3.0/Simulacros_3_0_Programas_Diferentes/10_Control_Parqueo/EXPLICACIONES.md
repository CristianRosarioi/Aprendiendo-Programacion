# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [10_Control_Parqueo.cs](10_Control_Parqueo.cs)

SIMULACRO 10 - CONTROL DE PARQUEO Registrar entradas por placa, salidas con cobro y espacios disponibles. Practica: struct, arreglos, funciones, while, switch y fstream. Las horas se introducen manualmente para practicar calculos.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/10_Control_Parqueo/10_Control_Parqueo.cpp).

**Prueba:** comparación con C++. Entrada: `2 ↵ ABC000 ↵ 8 1 0`.

<a id="10-control-parqueo-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](10_Control_Parqueo.cs#L2) | Habilita los tipos de `System`. |
| [3](10_Control_Parqueo.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](10_Control_Parqueo.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](10_Control_Parqueo.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](10_Control_Parqueo.cs#L8) | Define `class Vehiculo`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](10_Control_Parqueo.cs#L10) | Guarda `""` en `placa`. |
| [11](10_Control_Parqueo.cs#L11) | Guarda `0` en `horaEntrada`. |
| [12](10_Control_Parqueo.cs#L12) | Guarda `false` en `ocupado`. |
| [15](10_Control_Parqueo.cs#L15) | Guarda `12` en `ESPACIOS`. |
| [16](10_Control_Parqueo.cs#L16) | Guarda `80` en `TARIFA_HORA`. |
| [17](10_Control_Parqueo.cs#L17) | Guarda `Enumerable.Range(0, ESPACIOS).Select(_ => new Vehiculo()).ToArray()` en `espacios`. |
| [18](10_Control_Parqueo.cs#L18) | Guarda `0` en `totalCobrado`. |

<a id="10-control-parqueo-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](10_Control_Parqueo.cs#L20) | Define `inicializar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [22](10_Control_Parqueo.cs#L22) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < ESPACIOS; i++`. |
| [24](10_Control_Parqueo.cs#L24) | Guarda `""` en `espacios[i].placa`. |
| [25](10_Control_Parqueo.cs#L25) | Guarda `0` en `espacios[i].horaEntrada`. |
| [26](10_Control_Parqueo.cs#L26) | Guarda `false` en `espacios[i].ocupado`. |

<a id="10-control-parqueo-l30"></a>

| Línea | Qué hace |
|---:|---|
| [30](10_Control_Parqueo.cs#L30) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [32](10_Control_Parqueo.cs#L32) | Guarda `Abrir_r("parqueo.txt")` en `archivo`. |
| [33](10_Control_Parqueo.cs#L33) | Toma esta rama si `archivo == null` se cumple. |
| [35](10_Control_Parqueo.cs#L35) | Termina aquí la función. |
| [37](10_Control_Parqueo.cs#L37) | Guarda `true` en `datoValido1`. |
| [38](10_Control_Parqueo.cs#L38) | Intenta la operación que puede fallar. |
| [40](10_Control_Parqueo.cs#L40) | Guarda `double.Parse(PalabraArchivo(archivo))` en `totalCobrado`. |
| [42](10_Control_Parqueo.cs#L42) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [44](10_Control_Parqueo.cs#L44) | Guarda `false` en `datoValido1`. |
| [46](10_Control_Parqueo.cs#L46) | Toma esta rama si `!(datoValido1)` se cumple. |
| [48](10_Control_Parqueo.cs#L48) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [49](10_Control_Parqueo.cs#L49) | Termina aquí la función. |
| [51](10_Control_Parqueo.cs#L51) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < ESPACIOS; i++`. |
| [53](10_Control_Parqueo.cs#L53) | Guarda `0` en `ocupado`. |
| [54](10_Control_Parqueo.cs#L54) | Guarda `true` en `datoValido2`. |
| [55](10_Control_Parqueo.cs#L55) | Intenta la operación que puede fallar. |
| [57](10_Control_Parqueo.cs#L57) | Guarda `int.Parse(PalabraArchivo(archivo))` en `ocupado`. |
| [58](10_Control_Parqueo.cs#L58) | Guarda `int.Parse(PalabraArchivo(archivo))` en `espacios[i].horaEntrada`. |
| [60](10_Control_Parqueo.cs#L60) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [62](10_Control_Parqueo.cs#L62) | Guarda `false` en `datoValido2`. |
| [64](10_Control_Parqueo.cs#L64) | Toma esta rama si `!(datoValido2)` se cumple. |
| [66](10_Control_Parqueo.cs#L66) | Sale del ciclo o de la alternativa actual. |
| [68](10_Control_Parqueo.cs#L68) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [69](10_Control_Parqueo.cs#L69) | Guarda `archivo?.ReadLine()` en `lineaLeida3`. |
| [70](10_Control_Parqueo.cs#L70) | Toma esta rama si `lineaLeida3 != null` se cumple. |
| [72](10_Control_Parqueo.cs#L72) | Guarda `lineaLeida3` en `espacios[i].placa`. |
| [74](10_Control_Parqueo.cs#L74) | Toma esta rama si `lineaLeida3 == null` se cumple. |
| [76](10_Control_Parqueo.cs#L76) | Sale del ciclo o de la alternativa actual. |
| [78](10_Control_Parqueo.cs#L78) | Guarda `ocupado == 1` en `espacios[i].ocupado`. |
| [80](10_Control_Parqueo.cs#L80) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="10-control-parqueo-l83"></a>

| Línea | Qué hace |
|---:|---|
| [83](10_Control_Parqueo.cs#L83) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [85](10_Control_Parqueo.cs#L85) | Guarda `Abrir_w("parqueo.txt")` en `archivo`. |
| [86](10_Control_Parqueo.cs#L86) | Toma esta rama si `archivo == null` se cumple. |
| [88](10_Control_Parqueo.cs#L88) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [89](10_Control_Parqueo.cs#L89) | Termina aquí la función. |
| [91](10_Control_Parqueo.cs#L91) | Ejecuta `archivo!.Write($"{totalCobrado:g6}\n")` con los valores disponibles en este punto. |
| [92](10_Control_Parqueo.cs#L92) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < ESPACIOS; i++`. |
| [94](10_Control_Parqueo.cs#L94) | Ejecuta `archivo!.Write($"{(((espacios[i].ocupado) ? 1 : 0))} {espacios[i].horaEntrada}\n{espacios[i].placa}\n")` con los valores disponibles en este punto. |
| [96](10_Control_Parqueo.cs#L96) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="10-control-parqueo-l99"></a>

| Línea | Qué hace |
|---:|---|
| [99](10_Control_Parqueo.cs#L99) | Define `buscarPlaca` con los parámetros `string placa`. El cuerpo se ejecuta al invocarla. |
| [101](10_Control_Parqueo.cs#L101) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < ESPACIOS; i++`. |
| [103](10_Control_Parqueo.cs#L103) | Toma esta rama si `(espacios[i].ocupado) && (espacios[i].placa == placa)` se cumple. |
| [105](10_Control_Parqueo.cs#L105) | Termina aquí la función y devuelve `i`. |
| [108](10_Control_Parqueo.cs#L108) | Termina aquí la función y devuelve `-1`. |

<a id="10-control-parqueo-l111"></a>

| Línea | Qué hace |
|---:|---|
| [111](10_Control_Parqueo.cs#L111) | Define `mostrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [113](10_Control_Parqueo.cs#L113) | Guarda `0` en `libres`. |
| [114](10_Control_Parqueo.cs#L114) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < ESPACIOS; i++`. |
| [116](10_Control_Parqueo.cs#L116) | Muestra sin cambiar de línea `$"Espacio {i + 1}: "`. |
| [117](10_Control_Parqueo.cs#L117) | Toma esta rama si `espacios[i].ocupado` se cumple. |
| [119](10_Control_Parqueo.cs#L119) | Muestra sin cambiar de línea `$"{espacios[i].placa} (hora {espacios[i].horaEntrada})\n"`. |
| [121](10_Control_Parqueo.cs#L121) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [123](10_Control_Parqueo.cs#L123) | Muestra sin cambiar de línea `"Libre\n"`. |
| [124](10_Control_Parqueo.cs#L124) | Incrementa `libres` en una unidad. |
| [127](10_Control_Parqueo.cs#L127) | Imprime `$"Espacios disponibles: {libres}"`. |

<a id="10-control-parqueo-l130"></a>

| Línea | Qué hace |
|---:|---|
| [130](10_Control_Parqueo.cs#L130) | Define `entrada` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [132](10_Control_Parqueo.cs#L132) | Guarda `""` en `placa`. |
| [133](10_Control_Parqueo.cs#L133) | Guarda `0` en `hora`. |
| [134](10_Control_Parqueo.cs#L134) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [135](10_Control_Parqueo.cs#L135) | Muestra sin cambiar de línea `"Placa: "`. |
| [136](10_Control_Parqueo.cs#L136) | Lee una línea completa para `placa`. |
| [137](10_Control_Parqueo.cs#L137) | Toma esta rama si `(placa == "") \|\| (buscarPlaca(placa) != -1)` se cumple. |
| [139](10_Control_Parqueo.cs#L139) | Muestra sin cambiar de línea `"Placa invalida o ya estacionada.\n"`. |
| [140](10_Control_Parqueo.cs#L140) | Termina aquí la función. |
| [142](10_Control_Parqueo.cs#L142) | Muestra sin cambiar de línea `"Hora de entrada (0-23): "`. |
| [143](10_Control_Parqueo.cs#L143) | Lee el siguiente dato y lo convierte a número para `hora`. |
| [144](10_Control_Parqueo.cs#L144) | Toma esta rama si `(hora < 0) \|\| (hora > 23)` se cumple. |
| [146](10_Control_Parqueo.cs#L146) | Muestra sin cambiar de línea `"Hora invalida.\n"`. |
| [147](10_Control_Parqueo.cs#L147) | Termina aquí la función. |
| [149](10_Control_Parqueo.cs#L149) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < ESPACIOS; i++`. |
| [151](10_Control_Parqueo.cs#L151) | Toma esta rama si `!(espacios[i].ocupado)` se cumple. |
| [153](10_Control_Parqueo.cs#L153) | Guarda `placa` en `espacios[i].placa`. |
| [154](10_Control_Parqueo.cs#L154) | Guarda `hora` en `espacios[i].horaEntrada`. |
| [155](10_Control_Parqueo.cs#L155) | Guarda `true` en `espacios[i].ocupado`. |
| [156](10_Control_Parqueo.cs#L156) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [157](10_Control_Parqueo.cs#L157) | Imprime `$"Entrada registrada en espacio {i + 1}"`. |
| [158](10_Control_Parqueo.cs#L158) | Termina aquí la función. |
| [161](10_Control_Parqueo.cs#L161) | Muestra sin cambiar de línea `"Parqueo lleno.\n"`. |

<a id="10-control-parqueo-l164"></a>

| Línea | Qué hace |
|---:|---|
| [164](10_Control_Parqueo.cs#L164) | Define `salida` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [166](10_Control_Parqueo.cs#L166) | Guarda `""` en `placa`. |
| [167](10_Control_Parqueo.cs#L167) | Guarda `0` en `horaSalida`. |
| [168](10_Control_Parqueo.cs#L168) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [169](10_Control_Parqueo.cs#L169) | Muestra sin cambiar de línea `"Placa: "`. |
| [170](10_Control_Parqueo.cs#L170) | Lee una línea completa para `placa`. |
| [171](10_Control_Parqueo.cs#L171) | Guarda `buscarPlaca(placa)` en `i`. |
| [172](10_Control_Parqueo.cs#L172) | Toma esta rama si `i == -1` se cumple. |
| [174](10_Control_Parqueo.cs#L174) | Muestra sin cambiar de línea `"Vehiculo no encontrado.\n"`. |
| [175](10_Control_Parqueo.cs#L175) | Termina aquí la función. |
| [177](10_Control_Parqueo.cs#L177) | Muestra sin cambiar de línea `"Hora de salida (0-23): "`. |
| [178](10_Control_Parqueo.cs#L178) | Lee el siguiente dato y lo convierte a número para `horaSalida`. |
| [179](10_Control_Parqueo.cs#L179) | Toma esta rama si `(horaSalida < 0) \|\| (horaSalida > 23)` se cumple. |
| [181](10_Control_Parqueo.cs#L181) | Muestra sin cambiar de línea `"Hora invalida.\n"`. |
| [182](10_Control_Parqueo.cs#L182) | Termina aquí la función. |
| [184](10_Control_Parqueo.cs#L184) | Guarda `horaSalida - espacios[i].horaEntrada` en `horas`. |
| [185](10_Control_Parqueo.cs#L185) | Toma esta rama si `horas < 0` se cumple. |
| [187](10_Control_Parqueo.cs#L187) | Añade al valor anterior de `horas` la expresión `24`. |
| [190](10_Control_Parqueo.cs#L190) | Toma esta rama si `horas == 0` se cumple. |
| [192](10_Control_Parqueo.cs#L192) | Guarda `1` en `horas`. |
| [195](10_Control_Parqueo.cs#L195) | Guarda `horas * TARIFA_HORA` en `cobro`. |
| [196](10_Control_Parqueo.cs#L196) | Imprime `$"Horas: {horas} \| Total RD$ {cobro:F2}"`. |
| [197](10_Control_Parqueo.cs#L197) | Añade al valor anterior de `totalCobrado` la expresión `cobro`. |
| [198](10_Control_Parqueo.cs#L198) | Guarda `""` en `espacios[i].placa`. |
| [199](10_Control_Parqueo.cs#L199) | Guarda `0` en `espacios[i].horaEntrada`. |
| [200](10_Control_Parqueo.cs#L200) | Guarda `false` en `espacios[i].ocupado`. |
| [201](10_Control_Parqueo.cs#L201) | Ejecuta `guardar()` con los valores disponibles en este punto. |

<a id="10-control-parqueo-l204"></a>

| Línea | Qué hace |
|---:|---|
| [204](10_Control_Parqueo.cs#L204) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [206](10_Control_Parqueo.cs#L206) | Fija el punto como separador decimal en la lectura y la impresión. |
| [207](10_Control_Parqueo.cs#L207) | Ejecuta `inicializar()` con los valores disponibles en este punto. |
| [208](10_Control_Parqueo.cs#L208) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [209](10_Control_Parqueo.cs#L209) | Guarda `0` en `opcion`. |
| [210](10_Control_Parqueo.cs#L210) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [212](10_Control_Parqueo.cs#L212) | Muestra sin cambiar de línea `"\n=== PARQUEO ===\n1. Ver espacios\n2. Registrar entrada\n3. Registrar salida\n4. Total cobrado\n0. Sali…`. |
| [213](10_Control_Parqueo.cs#L213) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [214](10_Control_Parqueo.cs#L214) | Toma esta rama si `opcion == 1` se cumple. |
| [216](10_Control_Parqueo.cs#L216) | Ejecuta `mostrar()` con los valores disponibles en este punto. |
| [218](10_Control_Parqueo.cs#L218) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [220](10_Control_Parqueo.cs#L220) | Ejecuta `entrada()` con los valores disponibles en este punto. |
| [222](10_Control_Parqueo.cs#L222) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [224](10_Control_Parqueo.cs#L224) | Ejecuta `salida()` con los valores disponibles en este punto. |
| [226](10_Control_Parqueo.cs#L226) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [228](10_Control_Parqueo.cs#L228) | Imprime `$"RD$ {totalCobrado:F2}"`. |
| [230](10_Control_Parqueo.cs#L230) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [233](10_Control_Parqueo.cs#L233) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [235](10_Control_Parqueo.cs#L235) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [238](10_Control_Parqueo.cs#L238) | Repite el bloque mientras `opcion != 0` se cumple. |
| [239](10_Control_Parqueo.cs#L239) | Termina aquí la función y devuelve `0`. |

Líneas [242–251](10_Control_Parqueo.cs#L242): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="10-control-parqueo-l252"></a>

| Línea | Qué hace |
|---:|---|
| [252](10_Control_Parqueo.cs#L252) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [253–262](10_Control_Parqueo.cs#L253): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="10-control-parqueo-l263"></a>

| Línea | Qué hace |
|---:|---|
| [263](10_Control_Parqueo.cs#L263) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [265](10_Control_Parqueo.cs#L265) | Intenta la operación que puede fallar. |
| [266](10_Control_Parqueo.cs#L266) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="10-control-parqueo-l268"></a>

| Línea | Qué hace |
|---:|---|
| [268](10_Control_Parqueo.cs#L268) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [270](10_Control_Parqueo.cs#L270) | Intenta la operación que puede fallar. |
| [271](10_Control_Parqueo.cs#L271) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
