# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [15_Gestion_Proveedores.cs](15_Gestion_Proveedores.cs)

SIMULACRO 15 - PROVEEDORES. CAMBIO PRINCIPAL: El Dueno registra, lista y busca proveedores en proveedores.txt. Basado en Accesorios Mashiaj - Etapa 6.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/15_Gestion_Proveedores/15_Gestion_Proveedores.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2 1 9 ↵ Norte ↵ 000 ↵ Frasco ↵ Centro ↵ 2 3 9 0`.

Líneas [1–14](15_Gestion_Proveedores.cs#L1): `// SIMULACRO 15 - PROVEEDORES. CAMBIO PRINCIPAL: El Dueno registra, lista y busca proveedores en proveedores.txt. Basado en Accesorios Mashiaj - Etapa 6.`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 1](../../../AccMashEtapa6.cs#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="15-gestion-proveedores-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](15_Gestion_Proveedores.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](15_Gestion_Proveedores.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](15_Gestion_Proveedores.cs#L18) | Guarda `true` en `lecturaCorrecta`. |
| [19](15_Gestion_Proveedores.cs#L19) | Guarda `0` en `opcion`. |
| [20](15_Gestion_Proveedores.cs#L20) | Guarda `0` en `cantidad`. |
| [22](15_Gestion_Proveedores.cs#L22) | Guarda `""` en `nombreCliente`. |
| [23](15_Gestion_Proveedores.cs#L23) | Guarda `""` en `telefonoCliente`. |
| [25](15_Gestion_Proveedores.cs#L25) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [27](15_Gestion_Proveedores.cs#L27) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [29](15_Gestion_Proveedores.cs#L29) | Termina aquí la función y devuelve `0`. |
| [32](15_Gestion_Proveedores.cs#L32) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [34](15_Gestion_Proveedores.cs#L34) | Termina aquí la función y devuelve `0`. |
| [36](15_Gestion_Proveedores.cs#L36) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [38](15_Gestion_Proveedores.cs#L38) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [40](15_Gestion_Proveedores.cs#L40) | Guarda `0` en `inicial`. |
| [41](15_Gestion_Proveedores.cs#L41) | Imprime `"\n1. Realizar venta"`. |
| [42](15_Gestion_Proveedores.cs#L42) | Imprime `"2. Administrar proveedores"`. |
| [43](15_Gestion_Proveedores.cs#L43) | Muestra sin cambiar de línea `"Seleccione: "`. |
| [44](15_Gestion_Proveedores.cs#L44) | Guarda `true` en `lecturaCorrecta`. |
| [45](15_Gestion_Proveedores.cs#L45) | Intenta la operación que puede fallar. |
| [47](15_Gestion_Proveedores.cs#L47) | Lee el siguiente dato y lo convierte a número para `inicial`. |
| [49](15_Gestion_Proveedores.cs#L49) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [51](15_Gestion_Proveedores.cs#L51) | Guarda `false` en `lecturaCorrecta`. |
| [53](15_Gestion_Proveedores.cs#L53) | Repite el bloque mientras `((!lecturaCorrecta) \|\| (inicial < 1)) \|\| (inicial > 2)` se cumple. |
| [55](15_Gestion_Proveedores.cs#L55) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [56](15_Gestion_Proveedores.cs#L56) | Muestra sin cambiar de línea `"Seleccione 1 o 2: "`. |
| [57](15_Gestion_Proveedores.cs#L57) | Guarda `true` en `lecturaCorrecta`. |
| [58](15_Gestion_Proveedores.cs#L58) | Intenta la operación que puede fallar. |
| [60](15_Gestion_Proveedores.cs#L60) | Lee el siguiente dato y lo convierte a número para `inicial`. |
| [62](15_Gestion_Proveedores.cs#L62) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [64](15_Gestion_Proveedores.cs#L64) | Guarda `false` en `lecturaCorrecta`. |
| [67](15_Gestion_Proveedores.cs#L67) | Toma esta rama si `inicial == 2` se cumple. |
| [69](15_Gestion_Proveedores.cs#L69) | Ejecuta `administrarProveedores()` con los valores disponibles en este punto. |
| [70](15_Gestion_Proveedores.cs#L70) | Termina aquí la función y devuelve `0`. |
| [74](15_Gestion_Proveedores.cs#L74) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [75](15_Gestion_Proveedores.cs#L75) | Imprime `$"Perfil: {perfilActivo}"`. |
| [76](15_Gestion_Proveedores.cs#L76) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [78](15_Gestion_Proveedores.cs#L78) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [79](15_Gestion_Proveedores.cs#L79) | Muestra sin cambiar de línea `$"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [80](15_Gestion_Proveedores.cs#L80) | Guarda `true` en `lecturaCorrecta`. |
| [81](15_Gestion_Proveedores.cs#L81) | Intenta la operación que puede fallar. |
| [83](15_Gestion_Proveedores.cs#L83) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [85](15_Gestion_Proveedores.cs#L85) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [87](15_Gestion_Proveedores.cs#L87) | Guarda `false` en `lecturaCorrecta`. |
| [90](15_Gestion_Proveedores.cs#L90) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > totalProductos)` se cumple. |
| [92](15_Gestion_Proveedores.cs#L92) | Muestra sin cambiar de línea `$"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [93](15_Gestion_Proveedores.cs#L93) | Guarda `true` en `lecturaCorrecta`. |
| [94](15_Gestion_Proveedores.cs#L94) | Intenta la operación que puede fallar. |
| [96](15_Gestion_Proveedores.cs#L96) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [98](15_Gestion_Proveedores.cs#L98) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [100](15_Gestion_Proveedores.cs#L100) | Guarda `false` en `lecturaCorrecta`. |
| [103](15_Gestion_Proveedores.cs#L103) | Toma esta rama si `opcion != 0` se cumple. |
| [105](15_Gestion_Proveedores.cs#L105) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [106](15_Gestion_Proveedores.cs#L106) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [107](15_Gestion_Proveedores.cs#L107) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [108](15_Gestion_Proveedores.cs#L108) | Guarda `true` en `lecturaCorrecta`. |
| [109](15_Gestion_Proveedores.cs#L109) | Intenta la operación que puede fallar. |
| [111](15_Gestion_Proveedores.cs#L111) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [113](15_Gestion_Proveedores.cs#L113) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [115](15_Gestion_Proveedores.cs#L115) | Guarda `false` en `lecturaCorrecta`. |
| [118](15_Gestion_Proveedores.cs#L118) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [120](15_Gestion_Proveedores.cs#L120) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [121](15_Gestion_Proveedores.cs#L121) | Guarda `true` en `lecturaCorrecta`. |
| [122](15_Gestion_Proveedores.cs#L122) | Intenta la operación que puede fallar. |
| [124](15_Gestion_Proveedores.cs#L124) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [126](15_Gestion_Proveedores.cs#L126) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [128](15_Gestion_Proveedores.cs#L128) | Guarda `false` en `lecturaCorrecta`. |
| [132](15_Gestion_Proveedores.cs#L132) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [133](15_Gestion_Proveedores.cs#L133) | Imprime `"\nProducto agregado a su pedido."`. |
| [134](15_Gestion_Proveedores.cs#L134) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [137](15_Gestion_Proveedores.cs#L137) | Repite el bloque mientras `opcion != 0` se cumple. |
| [139](15_Gestion_Proveedores.cs#L139) | Guarda `0` en `totalUnidades`. |
| [140](15_Gestion_Proveedores.cs#L140) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [142](15_Gestion_Proveedores.cs#L142) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [144](15_Gestion_Proveedores.cs#L144) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [146](15_Gestion_Proveedores.cs#L146) | Imprime `"\nNo se realizo ninguna compra."`. |
| [147](15_Gestion_Proveedores.cs#L147) | Termina aquí la función y devuelve `0`. |
| [150](15_Gestion_Proveedores.cs#L150) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [151](15_Gestion_Proveedores.cs#L151) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [152](15_Gestion_Proveedores.cs#L152) | Lee una línea completa para `nombreCliente`. |
| [153](15_Gestion_Proveedores.cs#L153) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [154](15_Gestion_Proveedores.cs#L154) | Lee una línea completa para `telefonoCliente`. |
| [156](15_Gestion_Proveedores.cs#L156) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [157](15_Gestion_Proveedores.cs#L157) | Guarda `obtenerFecha()` en `fecha`. |
| [159](15_Gestion_Proveedores.cs#L159) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [161](15_Gestion_Proveedores.cs#L161) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [163](15_Gestion_Proveedores.cs#L163) | Termina aquí la función y devuelve `0`. |
| [166](15_Gestion_Proveedores.cs#L166) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [168](15_Gestion_Proveedores.cs#L168) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [170](15_Gestion_Proveedores.cs#L170) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [171](15_Gestion_Proveedores.cs#L171) | Termina aquí la función y devuelve `0`. |

Líneas [174–245](15_Gestion_Proveedores.cs#L174): `static bool validarUsuario()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 105](../../../AccMashEtapa6.cs#L105); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l105).

Líneas [246–326](15_Gestion_Proveedores.cs#L246): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../../../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [327–334](15_Gestion_Proveedores.cs#L327): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [335–348](15_Gestion_Proveedores.cs#L335): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [349–357](15_Gestion_Proveedores.cs#L349): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [358–366](15_Gestion_Proveedores.cs#L358): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [367–373](15_Gestion_Proveedores.cs#L367): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [374–383](15_Gestion_Proveedores.cs#L374): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="15-gestion-proveedores-l384"></a>

| Línea | Qué hace |
|---:|---|
| [384](15_Gestion_Proveedores.cs#L384) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [386](15_Gestion_Proveedores.cs#L386) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [389–426](15_Gestion_Proveedores.cs#L389): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [427–472](15_Gestion_Proveedores.cs#L427): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l358).

Líneas [473–520](15_Gestion_Proveedores.cs#L473): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [521–580](15_Gestion_Proveedores.cs#L521): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [581–599](15_Gestion_Proveedores.cs#L581): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

<a id="15-gestion-proveedores-l600"></a>

| Línea | Qué hace |
|---:|---|
| [600](15_Gestion_Proveedores.cs#L600) | Define `existeCodigoProveedor` con los parámetros `int codigo`. El cuerpo se ejecuta al invocarla. |
| [602](15_Gestion_Proveedores.cs#L602) | Guarda `Abrir_r("proveedores.txt")` en `archivo`. |
| [603](15_Gestion_Proveedores.cs#L603) | Toma esta rama si `archivo == null` se cumple. |
| [605](15_Gestion_Proveedores.cs#L605) | Termina aquí la función y devuelve `false`. |
| [607](15_Gestion_Proveedores.cs#L607) | Guarda `0` en `codigoGuardado`. |
| [608](15_Gestion_Proveedores.cs#L608) | Guarda `""` en `nombre`. |
| [609](15_Gestion_Proveedores.cs#L609) | Guarda `""` en `telefono`. |
| [610](15_Gestion_Proveedores.cs#L610) | Guarda `""` en `producto`. |
| [611](15_Gestion_Proveedores.cs#L611) | Guarda `""` en `ciudad`. |
| [612](15_Gestion_Proveedores.cs#L612) | Guarda `""` en `separador`. |
| [613](15_Gestion_Proveedores.cs#L613) | Repite el bloque mientras `true` se cumple. |
| [615](15_Gestion_Proveedores.cs#L615) | Guarda `true` en `datoValido10`. |
| [616](15_Gestion_Proveedores.cs#L616) | Intenta la operación que puede fallar. |
| [618](15_Gestion_Proveedores.cs#L618) | Guarda `int.Parse(PalabraArchivo(archivo))` en `codigoGuardado`. |
| [620](15_Gestion_Proveedores.cs#L620) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [622](15_Gestion_Proveedores.cs#L622) | Guarda `false` en `datoValido10`. |
| [624](15_Gestion_Proveedores.cs#L624) | Toma esta rama si `!(datoValido10)` se cumple. |
| [626](15_Gestion_Proveedores.cs#L626) | Sale del ciclo o de la alternativa actual. |
| [628](15_Gestion_Proveedores.cs#L628) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [629](15_Gestion_Proveedores.cs#L629) | Guarda `archivo?.ReadLine()` en `lineaLeida11`. |
| [630](15_Gestion_Proveedores.cs#L630) | Toma esta rama si `lineaLeida11 != null` se cumple. |
| [632](15_Gestion_Proveedores.cs#L632) | Guarda `lineaLeida11` en `nombre`. |
| [634](15_Gestion_Proveedores.cs#L634) | Guarda `!(lineaLeida11 != null)` en `condicion13`. |
| [635](15_Gestion_Proveedores.cs#L635) | Toma esta rama si `!condicion13` se cumple. |
| [637](15_Gestion_Proveedores.cs#L637) | Guarda `archivo?.ReadLine()` en `lineaLeida12`. |
| [638](15_Gestion_Proveedores.cs#L638) | Toma esta rama si `lineaLeida12 != null` se cumple. |
| [640](15_Gestion_Proveedores.cs#L640) | Guarda `lineaLeida12` en `telefono`. |
| [642](15_Gestion_Proveedores.cs#L642) | Guarda `!(lineaLeida12 != null)` en `condicion13`. |
| [644](15_Gestion_Proveedores.cs#L644) | Guarda `condicion13` en `condicion15`. |
| [645](15_Gestion_Proveedores.cs#L645) | Toma esta rama si `!condicion15` se cumple. |
| [647](15_Gestion_Proveedores.cs#L647) | Guarda `archivo?.ReadLine()` en `lineaLeida14`. |
| [648](15_Gestion_Proveedores.cs#L648) | Toma esta rama si `lineaLeida14 != null` se cumple. |
| [650](15_Gestion_Proveedores.cs#L650) | Guarda `lineaLeida14` en `producto`. |
| [652](15_Gestion_Proveedores.cs#L652) | Guarda `!(lineaLeida14 != null)` en `condicion15`. |
| [654](15_Gestion_Proveedores.cs#L654) | Guarda `condicion15` en `condicion17`. |
| [655](15_Gestion_Proveedores.cs#L655) | Toma esta rama si `!condicion17` se cumple. |
| [657](15_Gestion_Proveedores.cs#L657) | Guarda `archivo?.ReadLine()` en `lineaLeida16`. |
| [658](15_Gestion_Proveedores.cs#L658) | Toma esta rama si `lineaLeida16 != null` se cumple. |
| [660](15_Gestion_Proveedores.cs#L660) | Guarda `lineaLeida16` en `ciudad`. |
| [662](15_Gestion_Proveedores.cs#L662) | Guarda `!(lineaLeida16 != null)` en `condicion17`. |
| [664](15_Gestion_Proveedores.cs#L664) | Toma esta rama si `condicion17` se cumple. |
| [666](15_Gestion_Proveedores.cs#L666) | Sale del ciclo o de la alternativa actual. |
| [668](15_Gestion_Proveedores.cs#L668) | Guarda `(archivo?.ReadLine() ?? "")` en `separador`. |
| [669](15_Gestion_Proveedores.cs#L669) | Toma esta rama si `codigo == codigoGuardado` se cumple. |
| [671](15_Gestion_Proveedores.cs#L671) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [672](15_Gestion_Proveedores.cs#L672) | Termina aquí la función y devuelve `true`. |
| [675](15_Gestion_Proveedores.cs#L675) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [676](15_Gestion_Proveedores.cs#L676) | Termina aquí la función y devuelve `false`. |

<a id="15-gestion-proveedores-l679"></a>

| Línea | Qué hace |
|---:|---|
| [679](15_Gestion_Proveedores.cs#L679) | Define `listarProveedores` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [681](15_Gestion_Proveedores.cs#L681) | Guarda `Abrir_r("proveedores.txt")` en `archivo`. |
| [682](15_Gestion_Proveedores.cs#L682) | Toma esta rama si `archivo == null` se cumple. |
| [684](15_Gestion_Proveedores.cs#L684) | Imprime `"No hay proveedores."`. |
| [685](15_Gestion_Proveedores.cs#L685) | Termina aquí la función. |
| [687](15_Gestion_Proveedores.cs#L687) | Guarda `0` en `codigo`. |
| [688](15_Gestion_Proveedores.cs#L688) | Guarda `""` en `nombre`. |
| [689](15_Gestion_Proveedores.cs#L689) | Guarda `""` en `telefono`. |
| [690](15_Gestion_Proveedores.cs#L690) | Guarda `""` en `producto`. |
| [691](15_Gestion_Proveedores.cs#L691) | Guarda `""` en `ciudad`. |
| [692](15_Gestion_Proveedores.cs#L692) | Guarda `""` en `separador`. |
| [693](15_Gestion_Proveedores.cs#L693) | Repite el bloque mientras `true` se cumple. |
| [695](15_Gestion_Proveedores.cs#L695) | Guarda `true` en `datoValido18`. |
| [696](15_Gestion_Proveedores.cs#L696) | Intenta la operación que puede fallar. |
| [698](15_Gestion_Proveedores.cs#L698) | Guarda `int.Parse(PalabraArchivo(archivo))` en `codigo`. |
| [700](15_Gestion_Proveedores.cs#L700) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [702](15_Gestion_Proveedores.cs#L702) | Guarda `false` en `datoValido18`. |
| [704](15_Gestion_Proveedores.cs#L704) | Toma esta rama si `!(datoValido18)` se cumple. |
| [706](15_Gestion_Proveedores.cs#L706) | Sale del ciclo o de la alternativa actual. |
| [708](15_Gestion_Proveedores.cs#L708) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [709](15_Gestion_Proveedores.cs#L709) | Guarda `archivo?.ReadLine()` en `lineaLeida19`. |
| [710](15_Gestion_Proveedores.cs#L710) | Toma esta rama si `lineaLeida19 != null` se cumple. |
| [712](15_Gestion_Proveedores.cs#L712) | Guarda `lineaLeida19` en `nombre`. |
| [714](15_Gestion_Proveedores.cs#L714) | Guarda `!(lineaLeida19 != null)` en `condicion21`. |
| [715](15_Gestion_Proveedores.cs#L715) | Toma esta rama si `!condicion21` se cumple. |
| [717](15_Gestion_Proveedores.cs#L717) | Guarda `archivo?.ReadLine()` en `lineaLeida20`. |
| [718](15_Gestion_Proveedores.cs#L718) | Toma esta rama si `lineaLeida20 != null` se cumple. |
| [720](15_Gestion_Proveedores.cs#L720) | Guarda `lineaLeida20` en `telefono`. |
| [722](15_Gestion_Proveedores.cs#L722) | Guarda `!(lineaLeida20 != null)` en `condicion21`. |
| [724](15_Gestion_Proveedores.cs#L724) | Guarda `condicion21` en `condicion23`. |
| [725](15_Gestion_Proveedores.cs#L725) | Toma esta rama si `!condicion23` se cumple. |
| [727](15_Gestion_Proveedores.cs#L727) | Guarda `archivo?.ReadLine()` en `lineaLeida22`. |
| [728](15_Gestion_Proveedores.cs#L728) | Toma esta rama si `lineaLeida22 != null` se cumple. |
| [730](15_Gestion_Proveedores.cs#L730) | Guarda `lineaLeida22` en `producto`. |
| [732](15_Gestion_Proveedores.cs#L732) | Guarda `!(lineaLeida22 != null)` en `condicion23`. |
| [734](15_Gestion_Proveedores.cs#L734) | Guarda `condicion23` en `condicion25`. |
| [735](15_Gestion_Proveedores.cs#L735) | Toma esta rama si `!condicion25` se cumple. |
| [737](15_Gestion_Proveedores.cs#L737) | Guarda `archivo?.ReadLine()` en `lineaLeida24`. |
| [738](15_Gestion_Proveedores.cs#L738) | Toma esta rama si `lineaLeida24 != null` se cumple. |
| [740](15_Gestion_Proveedores.cs#L740) | Guarda `lineaLeida24` en `ciudad`. |
| [742](15_Gestion_Proveedores.cs#L742) | Guarda `!(lineaLeida24 != null)` en `condicion25`. |
| [744](15_Gestion_Proveedores.cs#L744) | Toma esta rama si `condicion25` se cumple. |
| [746](15_Gestion_Proveedores.cs#L746) | Sale del ciclo o de la alternativa actual. |
| [748](15_Gestion_Proveedores.cs#L748) | Guarda `(archivo?.ReadLine() ?? "")` en `separador`. |
| [749](15_Gestion_Proveedores.cs#L749) | Imprime `$"Codigo: {codigo} \| Nombre: {nombre} \| Telefono: {telefono} \| Producto: {producto} \| Ciudad: {ciudad}"`. |
| [751](15_Gestion_Proveedores.cs#L751) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="15-gestion-proveedores-l754"></a>

| Línea | Qué hace |
|---:|---|
| [754](15_Gestion_Proveedores.cs#L754) | Define `buscarProveedor` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [756](15_Gestion_Proveedores.cs#L756) | Guarda `true` en `lecturaCorrecta`. |
| [757](15_Gestion_Proveedores.cs#L757) | Guarda `0` en `codigoBuscado`. |
| [758](15_Gestion_Proveedores.cs#L758) | Muestra sin cambiar de línea `"Codigo que desea buscar: "`. |
| [759](15_Gestion_Proveedores.cs#L759) | Guarda `true` en `lecturaCorrecta`. |
| [760](15_Gestion_Proveedores.cs#L760) | Intenta la operación que puede fallar. |
| [762](15_Gestion_Proveedores.cs#L762) | Lee el siguiente dato y lo convierte a número para `codigoBuscado`. |
| [764](15_Gestion_Proveedores.cs#L764) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [766](15_Gestion_Proveedores.cs#L766) | Guarda `false` en `lecturaCorrecta`. |
| [768](15_Gestion_Proveedores.cs#L768) | Repite el bloque mientras `(!lecturaCorrecta) \|\| (codigoBuscado <= 0)` se cumple. |
| [770](15_Gestion_Proveedores.cs#L770) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [771](15_Gestion_Proveedores.cs#L771) | Muestra sin cambiar de línea `"Introduzca un codigo positivo: "`. |
| [772](15_Gestion_Proveedores.cs#L772) | Guarda `true` en `lecturaCorrecta`. |
| [773](15_Gestion_Proveedores.cs#L773) | Intenta la operación que puede fallar. |
| [775](15_Gestion_Proveedores.cs#L775) | Lee el siguiente dato y lo convierte a número para `codigoBuscado`. |
| [777](15_Gestion_Proveedores.cs#L777) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [779](15_Gestion_Proveedores.cs#L779) | Guarda `false` en `lecturaCorrecta`. |
| [782](15_Gestion_Proveedores.cs#L782) | Guarda `Abrir_r("proveedores.txt")` en `archivo`. |
| [783](15_Gestion_Proveedores.cs#L783) | Toma esta rama si `archivo == null` se cumple. |
| [785](15_Gestion_Proveedores.cs#L785) | Imprime `"No hay proveedores."`. |
| [786](15_Gestion_Proveedores.cs#L786) | Termina aquí la función. |
| [788](15_Gestion_Proveedores.cs#L788) | Guarda `0` en `codigo`. |
| [789](15_Gestion_Proveedores.cs#L789) | Guarda `false` en `encontrado`. |
| [790](15_Gestion_Proveedores.cs#L790) | Guarda `""` en `nombre`. |
| [791](15_Gestion_Proveedores.cs#L791) | Guarda `""` en `telefono`. |
| [792](15_Gestion_Proveedores.cs#L792) | Guarda `""` en `producto`. |
| [793](15_Gestion_Proveedores.cs#L793) | Guarda `""` en `ciudad`. |
| [794](15_Gestion_Proveedores.cs#L794) | Guarda `""` en `separador`. |
| [795](15_Gestion_Proveedores.cs#L795) | Repite el bloque mientras `true` se cumple. |
| [797](15_Gestion_Proveedores.cs#L797) | Guarda `true` en `datoValido26`. |
| [798](15_Gestion_Proveedores.cs#L798) | Intenta la operación que puede fallar. |
| [800](15_Gestion_Proveedores.cs#L800) | Guarda `int.Parse(PalabraArchivo(archivo))` en `codigo`. |
| [802](15_Gestion_Proveedores.cs#L802) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [804](15_Gestion_Proveedores.cs#L804) | Guarda `false` en `datoValido26`. |
| [806](15_Gestion_Proveedores.cs#L806) | Toma esta rama si `!(datoValido26)` se cumple. |
| [808](15_Gestion_Proveedores.cs#L808) | Sale del ciclo o de la alternativa actual. |
| [810](15_Gestion_Proveedores.cs#L810) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [811](15_Gestion_Proveedores.cs#L811) | Guarda `archivo?.ReadLine()` en `lineaLeida27`. |
| [812](15_Gestion_Proveedores.cs#L812) | Toma esta rama si `lineaLeida27 != null` se cumple. |
| [814](15_Gestion_Proveedores.cs#L814) | Guarda `lineaLeida27` en `nombre`. |
| [816](15_Gestion_Proveedores.cs#L816) | Guarda `!(lineaLeida27 != null)` en `condicion29`. |
| [817](15_Gestion_Proveedores.cs#L817) | Toma esta rama si `!condicion29` se cumple. |
| [819](15_Gestion_Proveedores.cs#L819) | Guarda `archivo?.ReadLine()` en `lineaLeida28`. |
| [820](15_Gestion_Proveedores.cs#L820) | Toma esta rama si `lineaLeida28 != null` se cumple. |
| [822](15_Gestion_Proveedores.cs#L822) | Guarda `lineaLeida28` en `telefono`. |
| [824](15_Gestion_Proveedores.cs#L824) | Guarda `!(lineaLeida28 != null)` en `condicion29`. |
| [826](15_Gestion_Proveedores.cs#L826) | Guarda `condicion29` en `condicion31`. |
| [827](15_Gestion_Proveedores.cs#L827) | Toma esta rama si `!condicion31` se cumple. |
| [829](15_Gestion_Proveedores.cs#L829) | Guarda `archivo?.ReadLine()` en `lineaLeida30`. |
| [830](15_Gestion_Proveedores.cs#L830) | Toma esta rama si `lineaLeida30 != null` se cumple. |
| [832](15_Gestion_Proveedores.cs#L832) | Guarda `lineaLeida30` en `producto`. |
| [834](15_Gestion_Proveedores.cs#L834) | Guarda `!(lineaLeida30 != null)` en `condicion31`. |
| [836](15_Gestion_Proveedores.cs#L836) | Guarda `condicion31` en `condicion33`. |
| [837](15_Gestion_Proveedores.cs#L837) | Toma esta rama si `!condicion33` se cumple. |
| [839](15_Gestion_Proveedores.cs#L839) | Guarda `archivo?.ReadLine()` en `lineaLeida32`. |
| [840](15_Gestion_Proveedores.cs#L840) | Toma esta rama si `lineaLeida32 != null` se cumple. |
| [842](15_Gestion_Proveedores.cs#L842) | Guarda `lineaLeida32` en `ciudad`. |
| [844](15_Gestion_Proveedores.cs#L844) | Guarda `!(lineaLeida32 != null)` en `condicion33`. |
| [846](15_Gestion_Proveedores.cs#L846) | Toma esta rama si `condicion33` se cumple. |
| [848](15_Gestion_Proveedores.cs#L848) | Sale del ciclo o de la alternativa actual. |
| [850](15_Gestion_Proveedores.cs#L850) | Guarda `(archivo?.ReadLine() ?? "")` en `separador`. |
| [851](15_Gestion_Proveedores.cs#L851) | Toma esta rama si `codigo == codigoBuscado` se cumple. |
| [853](15_Gestion_Proveedores.cs#L853) | Imprime `$"Proveedor encontrado: {nombre}"`. |
| [854](15_Gestion_Proveedores.cs#L854) | Imprime `$"Telefono: {telefono}"`. |
| [855](15_Gestion_Proveedores.cs#L855) | Imprime `$"Producto: {producto}"`. |
| [856](15_Gestion_Proveedores.cs#L856) | Imprime `$"Ciudad: {ciudad}"`. |
| [857](15_Gestion_Proveedores.cs#L857) | Guarda `true` en `encontrado`. |
| [858](15_Gestion_Proveedores.cs#L858) | Sale del ciclo o de la alternativa actual. |
| [861](15_Gestion_Proveedores.cs#L861) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [862](15_Gestion_Proveedores.cs#L862) | Toma esta rama si `!(encontrado)` se cumple. |
| [864](15_Gestion_Proveedores.cs#L864) | Imprime `"No se encontro ese codigo."`. |

<a id="15-gestion-proveedores-l868"></a>

| Línea | Qué hace |
|---:|---|
| [868](15_Gestion_Proveedores.cs#L868) | Define `administrarProveedores` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [870](15_Gestion_Proveedores.cs#L870) | Guarda `true` en `lecturaCorrecta`. |
| [871](15_Gestion_Proveedores.cs#L871) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [873](15_Gestion_Proveedores.cs#L873) | Imprime `"Acceso denegado."`. |
| [874](15_Gestion_Proveedores.cs#L874) | Termina aquí la función. |
| [876](15_Gestion_Proveedores.cs#L876) | Guarda `0` en `opcion`. |
| [877](15_Gestion_Proveedores.cs#L877) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [879](15_Gestion_Proveedores.cs#L879) | Imprime `"\n===== PROVEEDORES ====="`. |
| [880](15_Gestion_Proveedores.cs#L880) | Imprime `"1. Registrar proveedor"`. |
| [881](15_Gestion_Proveedores.cs#L881) | Imprime `"2. Mostrar proveedores"`. |
| [882](15_Gestion_Proveedores.cs#L882) | Imprime `"3. Buscar proveedor"`. |
| [883](15_Gestion_Proveedores.cs#L883) | Imprime `"0. Salir"`. |
| [884](15_Gestion_Proveedores.cs#L884) | Muestra sin cambiar de línea `"Opcion: "`. |
| [885](15_Gestion_Proveedores.cs#L885) | Guarda `true` en `lecturaCorrecta`. |
| [886](15_Gestion_Proveedores.cs#L886) | Intenta la operación que puede fallar. |
| [888](15_Gestion_Proveedores.cs#L888) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [890](15_Gestion_Proveedores.cs#L890) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [892](15_Gestion_Proveedores.cs#L892) | Guarda `false` en `lecturaCorrecta`. |
| [894](15_Gestion_Proveedores.cs#L894) | Repite el bloque mientras `((!lecturaCorrecta) \|\| (opcion < 0)) \|\| (opcion > 3)` se cumple. |
| [896](15_Gestion_Proveedores.cs#L896) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [897](15_Gestion_Proveedores.cs#L897) | Muestra sin cambiar de línea `"Opcion invalida: "`. |
| [898](15_Gestion_Proveedores.cs#L898) | Guarda `true` en `lecturaCorrecta`. |
| [899](15_Gestion_Proveedores.cs#L899) | Intenta la operación que puede fallar. |
| [901](15_Gestion_Proveedores.cs#L901) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [903](15_Gestion_Proveedores.cs#L903) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [905](15_Gestion_Proveedores.cs#L905) | Guarda `false` en `lecturaCorrecta`. |
| [908](15_Gestion_Proveedores.cs#L908) | Toma esta rama si `opcion == 1` se cumple. |
| [910](15_Gestion_Proveedores.cs#L910) | Guarda `0` en `codigo`. |
| [911](15_Gestion_Proveedores.cs#L911) | Muestra sin cambiar de línea `"Codigo numerico: "`. |
| [912](15_Gestion_Proveedores.cs#L912) | Guarda `true` en `lecturaCorrecta`. |
| [913](15_Gestion_Proveedores.cs#L913) | Intenta la operación que puede fallar. |
| [915](15_Gestion_Proveedores.cs#L915) | Lee el siguiente dato y lo convierte a número para `codigo`. |
| [917](15_Gestion_Proveedores.cs#L917) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [919](15_Gestion_Proveedores.cs#L919) | Guarda `false` en `lecturaCorrecta`. |
| [921](15_Gestion_Proveedores.cs#L921) | Repite el bloque mientras `(!lecturaCorrecta) \|\| (codigo <= 0)` se cumple. |
| [923](15_Gestion_Proveedores.cs#L923) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [924](15_Gestion_Proveedores.cs#L924) | Muestra sin cambiar de línea `"Codigo positivo: "`. |
| [925](15_Gestion_Proveedores.cs#L925) | Guarda `true` en `lecturaCorrecta`. |
| [926](15_Gestion_Proveedores.cs#L926) | Intenta la operación que puede fallar. |
| [928](15_Gestion_Proveedores.cs#L928) | Lee el siguiente dato y lo convierte a número para `codigo`. |
| [930](15_Gestion_Proveedores.cs#L930) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [932](15_Gestion_Proveedores.cs#L932) | Guarda `false` en `lecturaCorrecta`. |
| [935](15_Gestion_Proveedores.cs#L935) | Toma esta rama si `existeCodigoProveedor(codigo)` se cumple. |
| [937](15_Gestion_Proveedores.cs#L937) | Imprime `"Ese codigo ya fue registrado."`. |
| [938](15_Gestion_Proveedores.cs#L938) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [940](15_Gestion_Proveedores.cs#L940) | Guarda `""` en `nombre`. |
| [941](15_Gestion_Proveedores.cs#L941) | Guarda `""` en `telefono`. |
| [942](15_Gestion_Proveedores.cs#L942) | Guarda `""` en `producto`. |
| [943](15_Gestion_Proveedores.cs#L943) | Guarda `""` en `ciudad`. |
| [944](15_Gestion_Proveedores.cs#L944) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [945](15_Gestion_Proveedores.cs#L945) | Muestra sin cambiar de línea `"Nombre: "`. |
| [946](15_Gestion_Proveedores.cs#L946) | Lee una línea completa para `nombre`. |
| [947](15_Gestion_Proveedores.cs#L947) | Muestra sin cambiar de línea `"Telefono: "`. |
| [948](15_Gestion_Proveedores.cs#L948) | Lee una línea completa para `telefono`. |
| [949](15_Gestion_Proveedores.cs#L949) | Muestra sin cambiar de línea `"Producto: "`. |
| [950](15_Gestion_Proveedores.cs#L950) | Lee una línea completa para `producto`. |
| [951](15_Gestion_Proveedores.cs#L951) | Muestra sin cambiar de línea `"Ciudad: "`. |
| [952](15_Gestion_Proveedores.cs#L952) | Lee una línea completa para `ciudad`. |
| [953](15_Gestion_Proveedores.cs#L953) | Toma esta rama si `(((nombre == "") \|\| (telefono == "")) \|\| (producto == "")) \|\| (ciudad == "")` se cumple. |
| [955](15_Gestion_Proveedores.cs#L955) | Imprime `"No se permiten campos vacios."`. |
| [956](15_Gestion_Proveedores.cs#L956) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [958](15_Gestion_Proveedores.cs#L958) | Guarda `Abrir_a("proveedores.txt")` en `archivo`. |
| [959](15_Gestion_Proveedores.cs#L959) | Toma esta rama si `archivo == null` se cumple. |
| [961](15_Gestion_Proveedores.cs#L961) | Imprime `"Error al guardar."`. |
| [962](15_Gestion_Proveedores.cs#L962) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [964](15_Gestion_Proveedores.cs#L964) | Ejecuta `archivo!.Write($"{codigo}\n{nombre}\n{telefono}\n{producto}\n{ciudad}\n\n")` con los valores disponibles en este punto. |
| [965](15_Gestion_Proveedores.cs#L965) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [966](15_Gestion_Proveedores.cs#L966) | Imprime `"Proveedor registrado."`. |
| [968](15_Gestion_Proveedores.cs#L968) | Toma esta rama si `opcion == 2` se cumple. |
| [970](15_Gestion_Proveedores.cs#L970) | Ejecuta `listarProveedores()` con los valores disponibles en este punto. |
| [972](15_Gestion_Proveedores.cs#L972) | Toma esta rama si `opcion == 3` se cumple. |
| [974](15_Gestion_Proveedores.cs#L974) | Ejecuta `buscarProveedor()` con los valores disponibles en este punto. |
| [977](15_Gestion_Proveedores.cs#L977) | Repite el bloque mientras `opcion != 0` se cumple. |

Líneas [980–989](15_Gestion_Proveedores.cs#L980): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="15-gestion-proveedores-l990"></a>

| Línea | Qué hace |
|---:|---|
| [990](15_Gestion_Proveedores.cs#L990) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [991–1000](15_Gestion_Proveedores.cs#L991): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="15-gestion-proveedores-l1001"></a>

| Línea | Qué hace |
|---:|---|
| [1001](15_Gestion_Proveedores.cs#L1001) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [1003](15_Gestion_Proveedores.cs#L1003) | Intenta la operación que puede fallar. |
| [1004](15_Gestion_Proveedores.cs#L1004) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="15-gestion-proveedores-l1006"></a>

| Línea | Qué hace |
|---:|---|
| [1006](15_Gestion_Proveedores.cs#L1006) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [1008](15_Gestion_Proveedores.cs#L1008) | Intenta la operación que puede fallar. |
| [1009](15_Gestion_Proveedores.cs#L1009) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="15-gestion-proveedores-l1011"></a>

| Línea | Qué hace |
|---:|---|
| [1011](15_Gestion_Proveedores.cs#L1011) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [1013](15_Gestion_Proveedores.cs#L1013) | Intenta la operación que puede fallar. |
| [1014](15_Gestion_Proveedores.cs#L1014) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
