# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [07_Reservas_Hotel.cs](07_Reservas_Hotel.cs)

SIMULACRO 07 - RECEPCION DE HOTEL Reservar habitaciones, calcular estadia y liberar habitaciones. Practica: arreglos, struct, switch, funciones, validacion, archivos. Modelo sencillo: no se gestionan fechas reales ni reservas futuras.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/07_Reservas_Hotel/07_Reservas_Hotel.cpp).

**Prueba:** comparación con C++. Entrada: `2 101 ↵ Ana Ruiz ↵ 3 0`.

<a id="07-reservas-hotel-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](07_Reservas_Hotel.cs#L2) | Habilita los tipos de `System`. |
| [3](07_Reservas_Hotel.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](07_Reservas_Hotel.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](07_Reservas_Hotel.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](07_Reservas_Hotel.cs#L8) | Define `class Habitacion`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](07_Reservas_Hotel.cs#L10) | Guarda `""` en `cliente`. |
| [11](07_Reservas_Hotel.cs#L11) | Guarda `0` en `noches`. |
| [12](07_Reservas_Hotel.cs#L12) | Guarda `false` en `ocupada`. |
| [13](07_Reservas_Hotel.cs#L13) | Guarda `0` en `tarifa`. |
| [16](07_Reservas_Hotel.cs#L16) | Guarda `8` en `HAB`. |
| [17](07_Reservas_Hotel.cs#L17) | Guarda `Enumerable.Range(0, HAB).Select(_ => new Habitacion()).ToArray()` en `habitaciones`. |

<a id="07-reservas-hotel-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](07_Reservas_Hotel.cs#L19) | Define `iniciarTarifas` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [21](07_Reservas_Hotel.cs#L21) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < HAB; i++`. |
| [23](07_Reservas_Hotel.cs#L23) | Guarda `""` en `habitaciones[i].cliente`. |
| [24](07_Reservas_Hotel.cs#L24) | Guarda `0` en `habitaciones[i].noches`. |
| [25](07_Reservas_Hotel.cs#L25) | Guarda `false` en `habitaciones[i].ocupada`. |
| [26](07_Reservas_Hotel.cs#L26) | Guarda `(i < 4 ? 1800.0 : 2700.0)` en `habitaciones[i].tarifa`. |

<a id="07-reservas-hotel-l30"></a>

| Línea | Qué hace |
|---:|---|
| [30](07_Reservas_Hotel.cs#L30) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [32](07_Reservas_Hotel.cs#L32) | Guarda `Abrir_r("habitaciones.txt")` en `archivo`. |
| [33](07_Reservas_Hotel.cs#L33) | Toma esta rama si `archivo == null` se cumple. |
| [35](07_Reservas_Hotel.cs#L35) | Termina aquí la función. |
| [37](07_Reservas_Hotel.cs#L37) | Guarda `0` en `ocupada`. |
| [38](07_Reservas_Hotel.cs#L38) | Guarda `0` en `noches`. |
| [39](07_Reservas_Hotel.cs#L39) | Guarda `""` en `nombre`. |
| [40](07_Reservas_Hotel.cs#L40) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < HAB; i++`. |
| [42](07_Reservas_Hotel.cs#L42) | Guarda `true` en `datoValido1`. |
| [43](07_Reservas_Hotel.cs#L43) | Intenta la operación que puede fallar. |
| [45](07_Reservas_Hotel.cs#L45) | Guarda `int.Parse(PalabraArchivo(archivo))` en `ocupada`. |
| [46](07_Reservas_Hotel.cs#L46) | Guarda `int.Parse(PalabraArchivo(archivo))` en `noches`. |
| [48](07_Reservas_Hotel.cs#L48) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [50](07_Reservas_Hotel.cs#L50) | Guarda `false` en `datoValido1`. |
| [52](07_Reservas_Hotel.cs#L52) | Toma esta rama si `!(datoValido1)` se cumple. |
| [54](07_Reservas_Hotel.cs#L54) | Sale del ciclo o de la alternativa actual. |
| [56](07_Reservas_Hotel.cs#L56) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [57](07_Reservas_Hotel.cs#L57) | Guarda `archivo?.ReadLine()` en `lineaLeida2`. |
| [58](07_Reservas_Hotel.cs#L58) | Toma esta rama si `lineaLeida2 != null` se cumple. |
| [60](07_Reservas_Hotel.cs#L60) | Guarda `lineaLeida2` en `nombre`. |
| [62](07_Reservas_Hotel.cs#L62) | Toma esta rama si `lineaLeida2 == null` se cumple. |
| [64](07_Reservas_Hotel.cs#L64) | Sale del ciclo o de la alternativa actual. |
| [66](07_Reservas_Hotel.cs#L66) | Guarda `ocupada == 1` en `habitaciones[i].ocupada`. |
| [67](07_Reservas_Hotel.cs#L67) | Guarda `noches` en `habitaciones[i].noches`. |
| [68](07_Reservas_Hotel.cs#L68) | Guarda `nombre` en `habitaciones[i].cliente`. |
| [70](07_Reservas_Hotel.cs#L70) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="07-reservas-hotel-l73"></a>

| Línea | Qué hace |
|---:|---|
| [73](07_Reservas_Hotel.cs#L73) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [75](07_Reservas_Hotel.cs#L75) | Guarda `Abrir_w("habitaciones.txt")` en `archivo`. |
| [76](07_Reservas_Hotel.cs#L76) | Toma esta rama si `archivo == null` se cumple. |
| [78](07_Reservas_Hotel.cs#L78) | Muestra sin cambiar de línea `"No se guardaron los datos.\n"`. |
| [79](07_Reservas_Hotel.cs#L79) | Termina aquí la función. |
| [81](07_Reservas_Hotel.cs#L81) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < HAB; i++`. |
| [83](07_Reservas_Hotel.cs#L83) | Ejecuta `archivo!.Write($"{(((habitaciones[i].ocupada) ? 1 : 0))} {habitaciones[i].noches}\n{habitaciones[i].cliente}\n")` con los valores disponibles en este punto. |
| [85](07_Reservas_Hotel.cs#L85) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="07-reservas-hotel-l88"></a>

| Línea | Qué hace |
|---:|---|
| [88](07_Reservas_Hotel.cs#L88) | Define `listar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [90](07_Reservas_Hotel.cs#L90) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < HAB; i++`. |
| [92](07_Reservas_Hotel.cs#L92) | Muestra sin cambiar de línea `$"Habitacion {i + 101} \| RD$ {habitaciones[i].tarifa:F2} \| "`. |
| [93](07_Reservas_Hotel.cs#L93) | Toma esta rama si `habitaciones[i].ocupada` se cumple. |
| [95](07_Reservas_Hotel.cs#L95) | Imprime `$"Ocupada: {habitaciones[i].cliente}"`. |
| [97](07_Reservas_Hotel.cs#L97) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [99](07_Reservas_Hotel.cs#L99) | Muestra sin cambiar de línea `"Disponible\n"`. |

<a id="07-reservas-hotel-l104"></a>

| Línea | Qué hace |
|---:|---|
| [104](07_Reservas_Hotel.cs#L104) | Define `reservar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [106](07_Reservas_Hotel.cs#L106) | Guarda `0` en `numero`. |
| [107](07_Reservas_Hotel.cs#L107) | Guarda `0` en `noches`. |
| [108](07_Reservas_Hotel.cs#L108) | Muestra sin cambiar de línea `"Habitacion (101-108): "`. |
| [109](07_Reservas_Hotel.cs#L109) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [110](07_Reservas_Hotel.cs#L110) | Guarda `numero - 101` en `i`. |
| [111](07_Reservas_Hotel.cs#L111) | Toma esta rama si `((i < 0) \|\| (i >= HAB)) \|\| (habitaciones[i].ocupada)` se cumple. |
| [113](07_Reservas_Hotel.cs#L113) | Muestra sin cambiar de línea `"Habitacion invalida u ocupada.\n"`. |
| [114](07_Reservas_Hotel.cs#L114) | Termina aquí la función. |
| [116](07_Reservas_Hotel.cs#L116) | Guarda `""` en `nombre`. |
| [117](07_Reservas_Hotel.cs#L117) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [118](07_Reservas_Hotel.cs#L118) | Muestra sin cambiar de línea `"Nombre del huesped: "`. |
| [119](07_Reservas_Hotel.cs#L119) | Lee una línea completa para `nombre`. |
| [120](07_Reservas_Hotel.cs#L120) | Muestra sin cambiar de línea `"Noches: "`. |
| [121](07_Reservas_Hotel.cs#L121) | Lee el siguiente dato y lo convierte a número para `noches`. |
| [122](07_Reservas_Hotel.cs#L122) | Toma esta rama si `(nombre == "") \|\| (noches <= 0)` se cumple. |
| [124](07_Reservas_Hotel.cs#L124) | Muestra sin cambiar de línea `"Datos invalidos.\n"`. |
| [125](07_Reservas_Hotel.cs#L125) | Termina aquí la función. |
| [127](07_Reservas_Hotel.cs#L127) | Guarda `nombre` en `habitaciones[i].cliente`. |
| [128](07_Reservas_Hotel.cs#L128) | Guarda `noches` en `habitaciones[i].noches`. |
| [129](07_Reservas_Hotel.cs#L129) | Guarda `true` en `habitaciones[i].ocupada`. |
| [130](07_Reservas_Hotel.cs#L130) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [131](07_Reservas_Hotel.cs#L131) | Imprime `$"Reserva registrada. Total RD$ {noches * habitaciones[i].tarifa:F2}"`. |

<a id="07-reservas-hotel-l134"></a>

| Línea | Qué hace |
|---:|---|
| [134](07_Reservas_Hotel.cs#L134) | Define `salida` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [136](07_Reservas_Hotel.cs#L136) | Guarda `0` en `numero`. |
| [137](07_Reservas_Hotel.cs#L137) | Muestra sin cambiar de línea `"Habitacion para salida: "`. |
| [138](07_Reservas_Hotel.cs#L138) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [139](07_Reservas_Hotel.cs#L139) | Guarda `numero - 101` en `i`. |
| [140](07_Reservas_Hotel.cs#L140) | Toma esta rama si `((i < 0) \|\| (i >= HAB)) \|\| (!(habitaciones[i].ocupada))` se cumple. |
| [142](07_Reservas_Hotel.cs#L142) | Muestra sin cambiar de línea `"No hay huesped en esa habitacion.\n"`. |
| [143](07_Reservas_Hotel.cs#L143) | Termina aquí la función. |
| [145](07_Reservas_Hotel.cs#L145) | Imprime `$"Salida de {habitaciones[i].cliente}. Total RD$ {habitaciones[i].noches * habitaciones[i].tarifa:F2}"`. |
| [146](07_Reservas_Hotel.cs#L146) | Guarda `""` en `habitaciones[i].cliente`. |
| [147](07_Reservas_Hotel.cs#L147) | Guarda `0` en `habitaciones[i].noches`. |
| [148](07_Reservas_Hotel.cs#L148) | Guarda `false` en `habitaciones[i].ocupada`. |
| [149](07_Reservas_Hotel.cs#L149) | Ejecuta `guardar()` con los valores disponibles en este punto. |

<a id="07-reservas-hotel-l152"></a>

| Línea | Qué hace |
|---:|---|
| [152](07_Reservas_Hotel.cs#L152) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [154](07_Reservas_Hotel.cs#L154) | Fija el punto como separador decimal en la lectura y la impresión. |
| [155](07_Reservas_Hotel.cs#L155) | Ejecuta `iniciarTarifas()` con los valores disponibles en este punto. |
| [156](07_Reservas_Hotel.cs#L156) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [157](07_Reservas_Hotel.cs#L157) | Guarda `0` en `opcion`. |
| [158](07_Reservas_Hotel.cs#L158) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [160](07_Reservas_Hotel.cs#L160) | Muestra sin cambiar de línea `"\n=== HOTEL ===\n1. Ver habitaciones\n2. Registrar entrada\n3. Registrar salida\n0. Salir\nOpcion: "`. |
| [161](07_Reservas_Hotel.cs#L161) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [162](07_Reservas_Hotel.cs#L162) | Toma esta rama si `opcion == 1` se cumple. |
| [164](07_Reservas_Hotel.cs#L164) | Ejecuta `listar()` con los valores disponibles en este punto. |
| [166](07_Reservas_Hotel.cs#L166) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [168](07_Reservas_Hotel.cs#L168) | Ejecuta `reservar()` con los valores disponibles en este punto. |
| [170](07_Reservas_Hotel.cs#L170) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [172](07_Reservas_Hotel.cs#L172) | Ejecuta `salida()` con los valores disponibles en este punto. |
| [174](07_Reservas_Hotel.cs#L174) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [177](07_Reservas_Hotel.cs#L177) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [179](07_Reservas_Hotel.cs#L179) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [182](07_Reservas_Hotel.cs#L182) | Repite el bloque mientras `opcion != 0` se cumple. |
| [183](07_Reservas_Hotel.cs#L183) | Termina aquí la función y devuelve `0`. |

Líneas [186–195](07_Reservas_Hotel.cs#L186): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="07-reservas-hotel-l196"></a>

| Línea | Qué hace |
|---:|---|
| [196](07_Reservas_Hotel.cs#L196) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [197–206](07_Reservas_Hotel.cs#L197): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="07-reservas-hotel-l207"></a>

| Línea | Qué hace |
|---:|---|
| [207](07_Reservas_Hotel.cs#L207) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [209](07_Reservas_Hotel.cs#L209) | Intenta la operación que puede fallar. |
| [210](07_Reservas_Hotel.cs#L210) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="07-reservas-hotel-l212"></a>

| Línea | Qué hace |
|---:|---|
| [212](07_Reservas_Hotel.cs#L212) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [214](07_Reservas_Hotel.cs#L214) | Intenta la operación que puede fallar. |
| [215](07_Reservas_Hotel.cs#L215) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
