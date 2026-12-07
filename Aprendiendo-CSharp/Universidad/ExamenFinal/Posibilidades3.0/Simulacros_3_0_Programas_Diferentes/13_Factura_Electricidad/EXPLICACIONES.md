# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [13_Factura_Electricidad.cs](13_Factura_Electricidad.cs)

SIMULACRO 13 - FACTURACION DE ENERGIA ELECTRICA Calcular factura segun consumo kWh, guardar y consultar historial. Practica: funciones con return, if/else, switch, fstream, setw. Tarifas ficticias para el ejercicio: NO son tarifas oficiales.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/13_Factura_Electricidad/13_Factura_Electricidad.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ C1 ↵ Ana Ruiz ↵ 100 380 0`.

<a id="13-factura-electricidad-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](13_Factura_Electricidad.cs#L2) | Habilita los tipos de `System`. |
| [3](13_Factura_Electricidad.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](13_Factura_Electricidad.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="13-factura-electricidad-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](13_Factura_Electricidad.cs#L7) | Define `calcularConsumo` con los parámetros `double kwh`. El cuerpo se ejecuta al invocarla. |
| [10](13_Factura_Electricidad.cs#L10) | Toma esta rama si `kwh <= 100` se cumple. |
| [12](13_Factura_Electricidad.cs#L12) | Termina aquí la función y devuelve `kwh * 6`. |
| [14](13_Factura_Electricidad.cs#L14) | Toma esta rama si `kwh <= 200` se cumple. |
| [16](13_Factura_Electricidad.cs#L16) | Termina aquí la función y devuelve `100 * 6 + (kwh - 100) * 8`. |
| [18](13_Factura_Electricidad.cs#L18) | Termina aquí la función y devuelve `100 * 6 + 100 * 8 + (kwh - 200) * 10`. |

<a id="13-factura-electricidad-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](13_Factura_Electricidad.cs#L21) | Define `calcularTotal` con los parámetros `double kwh`. El cuerpo se ejecuta al invocarla. |
| [23](13_Factura_Electricidad.cs#L23) | Termina aquí la función y devuelve `calcularConsumo(kwh) + 150`. |

<a id="13-factura-electricidad-l26"></a>

| Línea | Qué hace |
|---:|---|
| [26](13_Factura_Electricidad.cs#L26) | Define `generarFactura` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [28](13_Factura_Electricidad.cs#L28) | Guarda `""` en `cliente`. |
| [29](13_Factura_Electricidad.cs#L29) | Guarda `""` en `contrato`. |
| [30](13_Factura_Electricidad.cs#L30) | Guarda `0` en `anterior`. |
| [31](13_Factura_Electricidad.cs#L31) | Guarda `0` en `actual`. |
| [32](13_Factura_Electricidad.cs#L32) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [33](13_Factura_Electricidad.cs#L33) | Muestra sin cambiar de línea `"Numero de contrato: "`. |
| [34](13_Factura_Electricidad.cs#L34) | Lee una línea completa para `contrato`. |
| [35](13_Factura_Electricidad.cs#L35) | Muestra sin cambiar de línea `"Nombre del cliente: "`. |
| [36](13_Factura_Electricidad.cs#L36) | Lee una línea completa para `cliente`. |
| [37](13_Factura_Electricidad.cs#L37) | Muestra sin cambiar de línea `"Lectura anterior: "`. |
| [38](13_Factura_Electricidad.cs#L38) | Lee el siguiente dato y lo convierte a número para `anterior`. |
| [39](13_Factura_Electricidad.cs#L39) | Muestra sin cambiar de línea `"Lectura actual: "`. |
| [40](13_Factura_Electricidad.cs#L40) | Lee el siguiente dato y lo convierte a número para `actual`. |
| [41](13_Factura_Electricidad.cs#L41) | Toma esta rama si `(((contrato == "") \|\| (cliente == "")) \|\| (anterior < 0)) \|\| (actual < anterior)` se cumple. |
| [43](13_Factura_Electricidad.cs#L43) | Muestra sin cambiar de línea `"Lecturas o datos invalidos.\n"`. |
| [44](13_Factura_Electricidad.cs#L44) | Termina aquí la función. |
| [46](13_Factura_Electricidad.cs#L46) | Guarda `actual - anterior` en `kwh`. |
| [47](13_Factura_Electricidad.cs#L47) | Guarda `calcularConsumo(kwh)` en `baseNumero`. |
| [48](13_Factura_Electricidad.cs#L48) | Guarda `calcularTotal(kwh)` en `total`. |
| [49](13_Factura_Electricidad.cs#L49) | Imprime `"\n========== FACTURA ELECTRICA =========="`. |
| [50](13_Factura_Electricidad.cs#L50) | Imprime `$"Contrato: {contrato}\nCliente: {cliente}"`. |
| [51](13_Factura_Electricidad.cs#L51) | Imprime `$"Consumo: {kwh:F2} kWh"`. |
| [52](13_Factura_Electricidad.cs#L52) | Imprime `$"Energia: RD$ {baseNumero:F2}"`. |
| [53](13_Factura_Electricidad.cs#L53) | Imprime `"Cargo fijo: RD$ 150.00"`. |
| [54](13_Factura_Electricidad.cs#L54) | Imprime `$"TOTAL: RD$ {total:F2}"`. |
| [55](13_Factura_Electricidad.cs#L55) | Guarda `Abrir_a("facturas_electricas.txt")` en `archivo`. |
| [56](13_Factura_Electricidad.cs#L56) | Toma esta rama si `archivo == null` se cumple. |
| [58](13_Factura_Electricidad.cs#L58) | Muestra sin cambiar de línea `"Error al guardar la factura.\n"`. |
| [59](13_Factura_Electricidad.cs#L59) | Termina aquí la función. |
| [61](13_Factura_Electricidad.cs#L61) | Ejecuta `archivo!.Write($"{contrato}\n{cliente}\n{kwh:F2} {baseNumero:F2} {total:F2}\n")` con los valores disponibles en este punto. |
| [62](13_Factura_Electricidad.cs#L62) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [63](13_Factura_Electricidad.cs#L63) | Muestra sin cambiar de línea `"Factura agregada al historial.\n"`. |

<a id="13-factura-electricidad-l66"></a>

| Línea | Qué hace |
|---:|---|
| [66](13_Factura_Electricidad.cs#L66) | Define `consultarHistorial` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [68](13_Factura_Electricidad.cs#L68) | Guarda `Abrir_r("facturas_electricas.txt")` en `archivo`. |
| [69](13_Factura_Electricidad.cs#L69) | Toma esta rama si `archivo == null` se cumple. |
| [71](13_Factura_Electricidad.cs#L71) | Muestra sin cambiar de línea `"No hay facturas guardadas.\n"`. |
| [72](13_Factura_Electricidad.cs#L72) | Termina aquí la función. |
| [74](13_Factura_Electricidad.cs#L74) | Guarda `""` en `contrato`. |
| [75](13_Factura_Electricidad.cs#L75) | Guarda `""` en `cliente`. |
| [76](13_Factura_Electricidad.cs#L76) | Guarda `0` en `kwh`. |
| [77](13_Factura_Electricidad.cs#L77) | Guarda `0` en `baseNumero`. |
| [78](13_Factura_Electricidad.cs#L78) | Guarda `0` en `total`. |
| [79](13_Factura_Electricidad.cs#L79) | Muestra sin cambiar de línea `$"{"Contrato",-15}{"Cliente",-24}{"kWh",-12}Total\n"`. |
| [80](13_Factura_Electricidad.cs#L80) | Repite el bloque mientras `true` se cumple. |
| [82](13_Factura_Electricidad.cs#L82) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [83](13_Factura_Electricidad.cs#L83) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [85](13_Factura_Electricidad.cs#L85) | Guarda `lineaLeida1` en `contrato`. |
| [87](13_Factura_Electricidad.cs#L87) | Toma esta rama si `lineaLeida1 == null` se cumple. |
| [89](13_Factura_Electricidad.cs#L89) | Sale del ciclo o de la alternativa actual. |
| [91](13_Factura_Electricidad.cs#L91) | Toma esta rama si `contrato == ""` se cumple. |
| [93](13_Factura_Electricidad.cs#L93) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [95](13_Factura_Electricidad.cs#L95) | Guarda `archivo?.ReadLine()` en `lineaLeida2`. |
| [96](13_Factura_Electricidad.cs#L96) | Toma esta rama si `lineaLeida2 != null` se cumple. |
| [98](13_Factura_Electricidad.cs#L98) | Guarda `lineaLeida2` en `cliente`. |
| [100](13_Factura_Electricidad.cs#L100) | Toma esta rama si `lineaLeida2 == null` se cumple. |
| [102](13_Factura_Electricidad.cs#L102) | Sale del ciclo o de la alternativa actual. |
| [104](13_Factura_Electricidad.cs#L104) | Guarda `true` en `datoValido3`. |
| [105](13_Factura_Electricidad.cs#L105) | Intenta la operación que puede fallar. |
| [107](13_Factura_Electricidad.cs#L107) | Guarda `double.Parse(PalabraArchivo(archivo))` en `kwh`. |
| [108](13_Factura_Electricidad.cs#L108) | Guarda `double.Parse(PalabraArchivo(archivo))` en `baseNumero`. |
| [109](13_Factura_Electricidad.cs#L109) | Guarda `double.Parse(PalabraArchivo(archivo))` en `total`. |
| [111](13_Factura_Electricidad.cs#L111) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [113](13_Factura_Electricidad.cs#L113) | Guarda `false` en `datoValido3`. |
| [115](13_Factura_Electricidad.cs#L115) | Toma esta rama si `!(datoValido3)` se cumple. |
| [117](13_Factura_Electricidad.cs#L117) | Sale del ciclo o de la alternativa actual. |
| [119](13_Factura_Electricidad.cs#L119) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [120](13_Factura_Electricidad.cs#L120) | Imprime `$"{contrato,-15}{cliente,-24}{kwh,-12:F2}{total:F2}"`. |
| [122](13_Factura_Electricidad.cs#L122) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="13-factura-electricidad-l125"></a>

| Línea | Qué hace |
|---:|---|
| [125](13_Factura_Electricidad.cs#L125) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [127](13_Factura_Electricidad.cs#L127) | Fija el punto como separador decimal en la lectura y la impresión. |
| [128](13_Factura_Electricidad.cs#L128) | Guarda `0` en `opcion`. |
| [129](13_Factura_Electricidad.cs#L129) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [131](13_Factura_Electricidad.cs#L131) | Muestra sin cambiar de línea `"\n=== ENERGIA ELECTRICA ===\n1. Calcular y guardar factura\n2. Ver facturas anteriores\n0. Salir\nOpcion: "`. |
| [132](13_Factura_Electricidad.cs#L132) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [133](13_Factura_Electricidad.cs#L133) | Toma esta rama si `opcion == 1` se cumple. |
| [135](13_Factura_Electricidad.cs#L135) | Ejecuta `generarFactura()` con los valores disponibles en este punto. |
| [137](13_Factura_Electricidad.cs#L137) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [139](13_Factura_Electricidad.cs#L139) | Ejecuta `consultarHistorial()` con los valores disponibles en este punto. |
| [141](13_Factura_Electricidad.cs#L141) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [144](13_Factura_Electricidad.cs#L144) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [146](13_Factura_Electricidad.cs#L146) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [149](13_Factura_Electricidad.cs#L149) | Repite el bloque mientras `opcion != 0` se cumple. |
| [150](13_Factura_Electricidad.cs#L150) | Termina aquí la función y devuelve `0`. |

Líneas [153–162](13_Factura_Electricidad.cs#L153): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="13-factura-electricidad-l163"></a>

| Línea | Qué hace |
|---:|---|
| [163](13_Factura_Electricidad.cs#L163) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [164–173](13_Factura_Electricidad.cs#L164): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="13-factura-electricidad-l174"></a>

| Línea | Qué hace |
|---:|---|
| [174](13_Factura_Electricidad.cs#L174) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [176](13_Factura_Electricidad.cs#L176) | Intenta la operación que puede fallar. |
| [177](13_Factura_Electricidad.cs#L177) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="13-factura-electricidad-l179"></a>

| Línea | Qué hace |
|---:|---|
| [179](13_Factura_Electricidad.cs#L179) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [181](13_Factura_Electricidad.cs#L181) | Intenta la operación que puede fallar. |
| [182](13_Factura_Electricidad.cs#L182) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
