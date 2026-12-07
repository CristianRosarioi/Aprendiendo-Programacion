# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [12_Cierre_Caja_Diario.cs](12_Cierre_Caja_Diario.cs)

SIMULACRO 12 - CIERRE DE CAJA. CAMBIO PRINCIPAL: El Dueno consulta los recibos de hoy, suma sus totales y guarda cierre_caja.txt. Basado en Accesorios Mashiaj - Etapa 6.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/12_Cierre_Caja_Diario/12_Cierre_Caja_Diario.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2`.

Líneas [1–14](12_Cierre_Caja_Diario.cs#L1): `// SIMULACRO 12 - CIERRE DE CAJA. CAMBIO PRINCIPAL: El Dueno consulta los recibos de hoy, suma sus totales y guarda cierre_caja.txt. Basado en Accesorios Mashiaj - Etapa 6.`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 1](../../../AccMashEtapa6.cs#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="12-cierre-caja-diario-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](12_Cierre_Caja_Diario.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](12_Cierre_Caja_Diario.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](12_Cierre_Caja_Diario.cs#L18) | Guarda `true` en `lecturaCorrecta`. |
| [19](12_Cierre_Caja_Diario.cs#L19) | Guarda `0` en `opcion`. |
| [20](12_Cierre_Caja_Diario.cs#L20) | Guarda `0` en `cantidad`. |
| [22](12_Cierre_Caja_Diario.cs#L22) | Guarda `""` en `nombreCliente`. |
| [23](12_Cierre_Caja_Diario.cs#L23) | Guarda `""` en `telefonoCliente`. |
| [25](12_Cierre_Caja_Diario.cs#L25) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [27](12_Cierre_Caja_Diario.cs#L27) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [29](12_Cierre_Caja_Diario.cs#L29) | Termina aquí la función y devuelve `0`. |
| [32](12_Cierre_Caja_Diario.cs#L32) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [34](12_Cierre_Caja_Diario.cs#L34) | Termina aquí la función y devuelve `0`. |
| [36](12_Cierre_Caja_Diario.cs#L36) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [38](12_Cierre_Caja_Diario.cs#L38) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [40](12_Cierre_Caja_Diario.cs#L40) | Guarda `0` en `opcionInicial`. |
| [41](12_Cierre_Caja_Diario.cs#L41) | Imprime `"\n1. Realizar una venta"`. |
| [42](12_Cierre_Caja_Diario.cs#L42) | Imprime `"2. Consultar cierre de caja de hoy"`. |
| [43](12_Cierre_Caja_Diario.cs#L43) | Muestra sin cambiar de línea `"Seleccione: "`. |
| [44](12_Cierre_Caja_Diario.cs#L44) | Guarda `true` en `lecturaCorrecta`. |
| [45](12_Cierre_Caja_Diario.cs#L45) | Intenta la operación que puede fallar. |
| [47](12_Cierre_Caja_Diario.cs#L47) | Lee el siguiente dato y lo convierte a número para `opcionInicial`. |
| [49](12_Cierre_Caja_Diario.cs#L49) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [51](12_Cierre_Caja_Diario.cs#L51) | Guarda `false` en `lecturaCorrecta`. |
| [53](12_Cierre_Caja_Diario.cs#L53) | Repite el bloque mientras `((!lecturaCorrecta) \|\| (opcionInicial < 1)) \|\| (opcionInicial > 2)` se cumple. |
| [55](12_Cierre_Caja_Diario.cs#L55) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [56](12_Cierre_Caja_Diario.cs#L56) | Muestra sin cambiar de línea `"Seleccione 1 o 2: "`. |
| [57](12_Cierre_Caja_Diario.cs#L57) | Guarda `true` en `lecturaCorrecta`. |
| [58](12_Cierre_Caja_Diario.cs#L58) | Intenta la operación que puede fallar. |
| [60](12_Cierre_Caja_Diario.cs#L60) | Lee el siguiente dato y lo convierte a número para `opcionInicial`. |
| [62](12_Cierre_Caja_Diario.cs#L62) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [64](12_Cierre_Caja_Diario.cs#L64) | Guarda `false` en `lecturaCorrecta`. |
| [67](12_Cierre_Caja_Diario.cs#L67) | Toma esta rama si `opcionInicial == 2` se cumple. |
| [69](12_Cierre_Caja_Diario.cs#L69) | Ejecuta `cierreCaja()` con los valores disponibles en este punto. |
| [70](12_Cierre_Caja_Diario.cs#L70) | Termina aquí la función y devuelve `0`. |
| [74](12_Cierre_Caja_Diario.cs#L74) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [75](12_Cierre_Caja_Diario.cs#L75) | Imprime `$"Perfil: {perfilActivo}"`. |
| [76](12_Cierre_Caja_Diario.cs#L76) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [78](12_Cierre_Caja_Diario.cs#L78) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [79](12_Cierre_Caja_Diario.cs#L79) | Muestra sin cambiar de línea `$"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [80](12_Cierre_Caja_Diario.cs#L80) | Guarda `true` en `lecturaCorrecta`. |
| [81](12_Cierre_Caja_Diario.cs#L81) | Intenta la operación que puede fallar. |
| [83](12_Cierre_Caja_Diario.cs#L83) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [85](12_Cierre_Caja_Diario.cs#L85) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [87](12_Cierre_Caja_Diario.cs#L87) | Guarda `false` en `lecturaCorrecta`. |
| [90](12_Cierre_Caja_Diario.cs#L90) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > totalProductos)` se cumple. |
| [92](12_Cierre_Caja_Diario.cs#L92) | Muestra sin cambiar de línea `$"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [93](12_Cierre_Caja_Diario.cs#L93) | Guarda `true` en `lecturaCorrecta`. |
| [94](12_Cierre_Caja_Diario.cs#L94) | Intenta la operación que puede fallar. |
| [96](12_Cierre_Caja_Diario.cs#L96) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [98](12_Cierre_Caja_Diario.cs#L98) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [100](12_Cierre_Caja_Diario.cs#L100) | Guarda `false` en `lecturaCorrecta`. |
| [103](12_Cierre_Caja_Diario.cs#L103) | Toma esta rama si `opcion != 0` se cumple. |
| [105](12_Cierre_Caja_Diario.cs#L105) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [106](12_Cierre_Caja_Diario.cs#L106) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [107](12_Cierre_Caja_Diario.cs#L107) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [108](12_Cierre_Caja_Diario.cs#L108) | Guarda `true` en `lecturaCorrecta`. |
| [109](12_Cierre_Caja_Diario.cs#L109) | Intenta la operación que puede fallar. |
| [111](12_Cierre_Caja_Diario.cs#L111) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [113](12_Cierre_Caja_Diario.cs#L113) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [115](12_Cierre_Caja_Diario.cs#L115) | Guarda `false` en `lecturaCorrecta`. |
| [118](12_Cierre_Caja_Diario.cs#L118) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [120](12_Cierre_Caja_Diario.cs#L120) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [121](12_Cierre_Caja_Diario.cs#L121) | Guarda `true` en `lecturaCorrecta`. |
| [122](12_Cierre_Caja_Diario.cs#L122) | Intenta la operación que puede fallar. |
| [124](12_Cierre_Caja_Diario.cs#L124) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [126](12_Cierre_Caja_Diario.cs#L126) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [128](12_Cierre_Caja_Diario.cs#L128) | Guarda `false` en `lecturaCorrecta`. |
| [132](12_Cierre_Caja_Diario.cs#L132) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [133](12_Cierre_Caja_Diario.cs#L133) | Imprime `"\nProducto agregado a su pedido."`. |
| [134](12_Cierre_Caja_Diario.cs#L134) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [137](12_Cierre_Caja_Diario.cs#L137) | Repite el bloque mientras `opcion != 0` se cumple. |
| [139](12_Cierre_Caja_Diario.cs#L139) | Guarda `0` en `totalUnidades`. |
| [140](12_Cierre_Caja_Diario.cs#L140) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [142](12_Cierre_Caja_Diario.cs#L142) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [144](12_Cierre_Caja_Diario.cs#L144) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [146](12_Cierre_Caja_Diario.cs#L146) | Imprime `"\nNo se realizo ninguna compra."`. |
| [147](12_Cierre_Caja_Diario.cs#L147) | Termina aquí la función y devuelve `0`. |
| [150](12_Cierre_Caja_Diario.cs#L150) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [151](12_Cierre_Caja_Diario.cs#L151) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [152](12_Cierre_Caja_Diario.cs#L152) | Lee una línea completa para `nombreCliente`. |
| [153](12_Cierre_Caja_Diario.cs#L153) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [154](12_Cierre_Caja_Diario.cs#L154) | Lee una línea completa para `telefonoCliente`. |
| [156](12_Cierre_Caja_Diario.cs#L156) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [157](12_Cierre_Caja_Diario.cs#L157) | Guarda `obtenerFecha()` en `fecha`. |
| [159](12_Cierre_Caja_Diario.cs#L159) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [161](12_Cierre_Caja_Diario.cs#L161) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [163](12_Cierre_Caja_Diario.cs#L163) | Termina aquí la función y devuelve `0`. |
| [166](12_Cierre_Caja_Diario.cs#L166) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [168](12_Cierre_Caja_Diario.cs#L168) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [170](12_Cierre_Caja_Diario.cs#L170) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [171](12_Cierre_Caja_Diario.cs#L171) | Termina aquí la función y devuelve `0`. |

Líneas [174–245](12_Cierre_Caja_Diario.cs#L174): `static bool validarUsuario()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 105](../../../AccMashEtapa6.cs#L105); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l105).

Líneas [246–326](12_Cierre_Caja_Diario.cs#L246): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../../../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [327–334](12_Cierre_Caja_Diario.cs#L327): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [335–348](12_Cierre_Caja_Diario.cs#L335): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [349–357](12_Cierre_Caja_Diario.cs#L349): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [358–366](12_Cierre_Caja_Diario.cs#L358): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [367–373](12_Cierre_Caja_Diario.cs#L367): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [374–383](12_Cierre_Caja_Diario.cs#L374): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="12-cierre-caja-diario-l384"></a>

| Línea | Qué hace |
|---:|---|
| [384](12_Cierre_Caja_Diario.cs#L384) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [386](12_Cierre_Caja_Diario.cs#L386) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [389–426](12_Cierre_Caja_Diario.cs#L389): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [427–472](12_Cierre_Caja_Diario.cs#L427): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l358).

Líneas [473–520](12_Cierre_Caja_Diario.cs#L473): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [521–580](12_Cierre_Caja_Diario.cs#L521): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [581–599](12_Cierre_Caja_Diario.cs#L581): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

<a id="12-cierre-caja-diario-l600"></a>

| Línea | Qué hace |
|---:|---|
| [600](12_Cierre_Caja_Diario.cs#L600) | Define `quitarEspacios` con los parámetros `string texto`. El cuerpo se ejecuta al invocarla. |
| [602](12_Cierre_Caja_Diario.cs#L602) | Repite el bloque mientras `(texto.Length > 0) && (texto[0] == ' ')` se cumple. |
| [604](12_Cierre_Caja_Diario.cs#L604) | Guarda `texto.Substring(1)` en `texto`. |
| [606](12_Cierre_Caja_Diario.cs#L606) | Repite el bloque mientras `(texto.Length > 0) && (texto[texto.Length - 1] == ' ')` se cumple. |
| [608](12_Cierre_Caja_Diario.cs#L608) | Guarda `texto.Substring(0, texto.Length - 1)` en `texto`. |
| [610](12_Cierre_Caja_Diario.cs#L610) | Termina aquí la función y devuelve `texto`. |

<a id="12-cierre-caja-diario-l613"></a>

| Línea | Qué hace |
|---:|---|
| [613](12_Cierre_Caja_Diario.cs#L613) | Define `cierreCaja` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [615](12_Cierre_Caja_Diario.cs#L615) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [617](12_Cierre_Caja_Diario.cs#L617) | Imprime `"Acceso denegado: solo el Dueno puede cerrar la caja."`. |
| [618](12_Cierre_Caja_Diario.cs#L618) | Termina aquí la función. |
| [620](12_Cierre_Caja_Diario.cs#L620) | Guarda `Abrir_r("ventas.txt")` en `archivo`. |
| [621](12_Cierre_Caja_Diario.cs#L621) | Toma esta rama si `archivo == null` se cumple. |
| [623](12_Cierre_Caja_Diario.cs#L623) | Imprime `"Todavia no existe ventas.txt. No hay ventas para revisar."`. |
| [624](12_Cierre_Caja_Diario.cs#L624) | Termina aquí la función. |
| [626](12_Cierre_Caja_Diario.cs#L626) | Guarda `""` en `linea`. |
| [627](12_Cierre_Caja_Diario.cs#L627) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [629](12_Cierre_Caja_Diario.cs#L629) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [631](12_Cierre_Caja_Diario.cs#L631) | Guarda `obtenerFecha()` en `hoy`. |
| [632](12_Cierre_Caja_Diario.cs#L632) | Guarda `0` en `cantidadVentas`. |
| [633](12_Cierre_Caja_Diario.cs#L633) | Guarda `0` en `totalDia`. |
| [634](12_Cierre_Caja_Diario.cs#L634) | Repite el bloque mientras `true` se cumple. |
| [636](12_Cierre_Caja_Diario.cs#L636) | Guarda `archivo?.ReadLine()` en `lineaLeida10`. |
| [637](12_Cierre_Caja_Diario.cs#L637) | Toma esta rama si `lineaLeida10 != null` se cumple. |
| [639](12_Cierre_Caja_Diario.cs#L639) | Guarda `lineaLeida10` en `linea`. |
| [641](12_Cierre_Caja_Diario.cs#L641) | Toma esta rama si `lineaLeida10 == null` se cumple. |
| [643](12_Cierre_Caja_Diario.cs#L643) | Sale del ciclo o de la alternativa actual. |
| [645](12_Cierre_Caja_Diario.cs#L645) | Toma esta rama si `linea.Length < 84` se cumple. |
| [647](12_Cierre_Caja_Diario.cs#L647) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [649](12_Cierre_Caja_Diario.cs#L649) | Guarda `quitarEspacios(linea.Substring(69, 14))` en `fechaVenta`. |
| [650](12_Cierre_Caja_Diario.cs#L650) | Guarda `double.Parse(linea.Substring(83))` en `importe`. |
| [651](12_Cierre_Caja_Diario.cs#L651) | Toma esta rama si `fechaVenta == hoy` se cumple. |
| [653](12_Cierre_Caja_Diario.cs#L653) | Incrementa `cantidadVentas` en una unidad. |
| [654](12_Cierre_Caja_Diario.cs#L654) | Añade al valor anterior de `totalDia` la expresión `importe`. |
| [657](12_Cierre_Caja_Diario.cs#L657) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [658](12_Cierre_Caja_Diario.cs#L658) | Imprime `"\n===== CIERRE DE CAJA ====="`. |
| [659](12_Cierre_Caja_Diario.cs#L659) | Imprime `$"Fecha: {hoy}"`. |
| [660](12_Cierre_Caja_Diario.cs#L660) | Imprime `$"Ventas del dia: {cantidadVentas}"`. |
| [661](12_Cierre_Caja_Diario.cs#L661) | Imprime `$"Total del dia (ITBIS incluido): RD$ {totalDia:F2}"`. |
| [663](12_Cierre_Caja_Diario.cs#L663) | Guarda `Abrir_w("cierre_caja.txt")` en `salida`. |
| [664](12_Cierre_Caja_Diario.cs#L664) | Toma esta rama si `salida != null` se cumple. |
| [666](12_Cierre_Caja_Diario.cs#L666) | Ejecuta `salida!.Write($"Fecha: {hoy}\n")` con los valores disponibles en este punto. |
| [667](12_Cierre_Caja_Diario.cs#L667) | Ejecuta `salida!.Write($"Cantidad de ventas: {cantidadVentas}\n")` con los valores disponibles en este punto. |
| [668](12_Cierre_Caja_Diario.cs#L668) | Ejecuta `salida!.Write($"Total RD$: {totalDia:F2}\n")` con los valores disponibles en este punto. |
| [669](12_Cierre_Caja_Diario.cs#L669) | Ejecuta `salida?.Dispose()` con los valores disponibles en este punto. |
| [670](12_Cierre_Caja_Diario.cs#L670) | Imprime `"Reporte guardado en cierre_caja.txt"`. |

Líneas [674–683](12_Cierre_Caja_Diario.cs#L674): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="12-cierre-caja-diario-l684"></a>

| Línea | Qué hace |
|---:|---|
| [684](12_Cierre_Caja_Diario.cs#L684) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [685–694](12_Cierre_Caja_Diario.cs#L685): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="12-cierre-caja-diario-l695"></a>

| Línea | Qué hace |
|---:|---|
| [695](12_Cierre_Caja_Diario.cs#L695) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [697](12_Cierre_Caja_Diario.cs#L697) | Intenta la operación que puede fallar. |
| [698](12_Cierre_Caja_Diario.cs#L698) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="12-cierre-caja-diario-l700"></a>

| Línea | Qué hace |
|---:|---|
| [700](12_Cierre_Caja_Diario.cs#L700) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [702](12_Cierre_Caja_Diario.cs#L702) | Intenta la operación que puede fallar. |
| [703](12_Cierre_Caja_Diario.cs#L703) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="12-cierre-caja-diario-l705"></a>

| Línea | Qué hace |
|---:|---|
| [705](12_Cierre_Caja_Diario.cs#L705) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [707](12_Cierre_Caja_Diario.cs#L707) | Intenta la operación que puede fallar. |
| [708](12_Cierre_Caja_Diario.cs#L708) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
