# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [17_Exportar_Ventas_CSV.cs](17_Exportar_Ventas_CSV.cs)

SIMULACRO 17 - EXPORTAR CSV. CAMBIO PRINCIPAL: El Dueno genera ventas.csv compatible con Excel conservando ventas.txt. Basado en Accesorios Mashiaj - Etapa 6.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/17_Exportar_Ventas_CSV/17_Exportar_Ventas_CSV.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2`.

Líneas [1–14](17_Exportar_Ventas_CSV.cs#L1): `// SIMULACRO 17 - EXPORTAR CSV. CAMBIO PRINCIPAL: El Dueno genera ventas.csv compatible con Excel conservando ventas.txt. Basado en Accesorios Mashiaj - Etapa 6.`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 1](../../../AccMashEtapa6.cs#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="17-exportar-ventas-csv-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](17_Exportar_Ventas_CSV.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](17_Exportar_Ventas_CSV.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](17_Exportar_Ventas_CSV.cs#L18) | Guarda `true` en `lecturaCorrecta`. |
| [19](17_Exportar_Ventas_CSV.cs#L19) | Guarda `0` en `opcion`. |
| [20](17_Exportar_Ventas_CSV.cs#L20) | Guarda `0` en `cantidad`. |
| [22](17_Exportar_Ventas_CSV.cs#L22) | Guarda `""` en `nombreCliente`. |
| [23](17_Exportar_Ventas_CSV.cs#L23) | Guarda `""` en `telefonoCliente`. |
| [25](17_Exportar_Ventas_CSV.cs#L25) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [27](17_Exportar_Ventas_CSV.cs#L27) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [29](17_Exportar_Ventas_CSV.cs#L29) | Termina aquí la función y devuelve `0`. |
| [32](17_Exportar_Ventas_CSV.cs#L32) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [34](17_Exportar_Ventas_CSV.cs#L34) | Termina aquí la función y devuelve `0`. |
| [36](17_Exportar_Ventas_CSV.cs#L36) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [38](17_Exportar_Ventas_CSV.cs#L38) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [40](17_Exportar_Ventas_CSV.cs#L40) | Guarda `0` en `inicial`. |
| [41](17_Exportar_Ventas_CSV.cs#L41) | Imprime `"\n1. Realizar venta"`. |
| [42](17_Exportar_Ventas_CSV.cs#L42) | Imprime `"2. Exportar historial a ventas.csv"`. |
| [43](17_Exportar_Ventas_CSV.cs#L43) | Muestra sin cambiar de línea `"Seleccione: "`. |
| [44](17_Exportar_Ventas_CSV.cs#L44) | Guarda `true` en `lecturaCorrecta`. |
| [45](17_Exportar_Ventas_CSV.cs#L45) | Intenta la operación que puede fallar. |
| [47](17_Exportar_Ventas_CSV.cs#L47) | Lee el siguiente dato y lo convierte a número para `inicial`. |
| [49](17_Exportar_Ventas_CSV.cs#L49) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [51](17_Exportar_Ventas_CSV.cs#L51) | Guarda `false` en `lecturaCorrecta`. |
| [53](17_Exportar_Ventas_CSV.cs#L53) | Repite el bloque mientras `((!lecturaCorrecta) \|\| (inicial < 1)) \|\| (inicial > 2)` se cumple. |
| [55](17_Exportar_Ventas_CSV.cs#L55) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [56](17_Exportar_Ventas_CSV.cs#L56) | Muestra sin cambiar de línea `"Seleccione 1 o 2: "`. |
| [57](17_Exportar_Ventas_CSV.cs#L57) | Guarda `true` en `lecturaCorrecta`. |
| [58](17_Exportar_Ventas_CSV.cs#L58) | Intenta la operación que puede fallar. |
| [60](17_Exportar_Ventas_CSV.cs#L60) | Lee el siguiente dato y lo convierte a número para `inicial`. |
| [62](17_Exportar_Ventas_CSV.cs#L62) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [64](17_Exportar_Ventas_CSV.cs#L64) | Guarda `false` en `lecturaCorrecta`. |
| [67](17_Exportar_Ventas_CSV.cs#L67) | Toma esta rama si `inicial == 2` se cumple. |
| [69](17_Exportar_Ventas_CSV.cs#L69) | Ejecuta `exportarVentasCSV()` con los valores disponibles en este punto. |
| [70](17_Exportar_Ventas_CSV.cs#L70) | Termina aquí la función y devuelve `0`. |
| [74](17_Exportar_Ventas_CSV.cs#L74) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [75](17_Exportar_Ventas_CSV.cs#L75) | Imprime `$"Perfil: {perfilActivo}"`. |
| [76](17_Exportar_Ventas_CSV.cs#L76) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [78](17_Exportar_Ventas_CSV.cs#L78) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [79](17_Exportar_Ventas_CSV.cs#L79) | Muestra sin cambiar de línea `$"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [80](17_Exportar_Ventas_CSV.cs#L80) | Guarda `true` en `lecturaCorrecta`. |
| [81](17_Exportar_Ventas_CSV.cs#L81) | Intenta la operación que puede fallar. |
| [83](17_Exportar_Ventas_CSV.cs#L83) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [85](17_Exportar_Ventas_CSV.cs#L85) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [87](17_Exportar_Ventas_CSV.cs#L87) | Guarda `false` en `lecturaCorrecta`. |
| [90](17_Exportar_Ventas_CSV.cs#L90) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > totalProductos)` se cumple. |
| [92](17_Exportar_Ventas_CSV.cs#L92) | Muestra sin cambiar de línea `$"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [93](17_Exportar_Ventas_CSV.cs#L93) | Guarda `true` en `lecturaCorrecta`. |
| [94](17_Exportar_Ventas_CSV.cs#L94) | Intenta la operación que puede fallar. |
| [96](17_Exportar_Ventas_CSV.cs#L96) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [98](17_Exportar_Ventas_CSV.cs#L98) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [100](17_Exportar_Ventas_CSV.cs#L100) | Guarda `false` en `lecturaCorrecta`. |
| [103](17_Exportar_Ventas_CSV.cs#L103) | Toma esta rama si `opcion != 0` se cumple. |
| [105](17_Exportar_Ventas_CSV.cs#L105) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [106](17_Exportar_Ventas_CSV.cs#L106) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [107](17_Exportar_Ventas_CSV.cs#L107) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [108](17_Exportar_Ventas_CSV.cs#L108) | Guarda `true` en `lecturaCorrecta`. |
| [109](17_Exportar_Ventas_CSV.cs#L109) | Intenta la operación que puede fallar. |
| [111](17_Exportar_Ventas_CSV.cs#L111) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [113](17_Exportar_Ventas_CSV.cs#L113) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [115](17_Exportar_Ventas_CSV.cs#L115) | Guarda `false` en `lecturaCorrecta`. |
| [118](17_Exportar_Ventas_CSV.cs#L118) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [120](17_Exportar_Ventas_CSV.cs#L120) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [121](17_Exportar_Ventas_CSV.cs#L121) | Guarda `true` en `lecturaCorrecta`. |
| [122](17_Exportar_Ventas_CSV.cs#L122) | Intenta la operación que puede fallar. |
| [124](17_Exportar_Ventas_CSV.cs#L124) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [126](17_Exportar_Ventas_CSV.cs#L126) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [128](17_Exportar_Ventas_CSV.cs#L128) | Guarda `false` en `lecturaCorrecta`. |
| [132](17_Exportar_Ventas_CSV.cs#L132) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [133](17_Exportar_Ventas_CSV.cs#L133) | Imprime `"\nProducto agregado a su pedido."`. |
| [134](17_Exportar_Ventas_CSV.cs#L134) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [137](17_Exportar_Ventas_CSV.cs#L137) | Repite el bloque mientras `opcion != 0` se cumple. |
| [139](17_Exportar_Ventas_CSV.cs#L139) | Guarda `0` en `totalUnidades`. |
| [140](17_Exportar_Ventas_CSV.cs#L140) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [142](17_Exportar_Ventas_CSV.cs#L142) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [144](17_Exportar_Ventas_CSV.cs#L144) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [146](17_Exportar_Ventas_CSV.cs#L146) | Imprime `"\nNo se realizo ninguna compra."`. |
| [147](17_Exportar_Ventas_CSV.cs#L147) | Termina aquí la función y devuelve `0`. |
| [150](17_Exportar_Ventas_CSV.cs#L150) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [151](17_Exportar_Ventas_CSV.cs#L151) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [152](17_Exportar_Ventas_CSV.cs#L152) | Lee una línea completa para `nombreCliente`. |
| [153](17_Exportar_Ventas_CSV.cs#L153) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [154](17_Exportar_Ventas_CSV.cs#L154) | Lee una línea completa para `telefonoCliente`. |
| [156](17_Exportar_Ventas_CSV.cs#L156) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [157](17_Exportar_Ventas_CSV.cs#L157) | Guarda `obtenerFecha()` en `fecha`. |
| [159](17_Exportar_Ventas_CSV.cs#L159) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [161](17_Exportar_Ventas_CSV.cs#L161) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [163](17_Exportar_Ventas_CSV.cs#L163) | Termina aquí la función y devuelve `0`. |
| [166](17_Exportar_Ventas_CSV.cs#L166) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [168](17_Exportar_Ventas_CSV.cs#L168) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [170](17_Exportar_Ventas_CSV.cs#L170) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [171](17_Exportar_Ventas_CSV.cs#L171) | Termina aquí la función y devuelve `0`. |

Líneas [174–245](17_Exportar_Ventas_CSV.cs#L174): `static bool validarUsuario()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 105](../../../AccMashEtapa6.cs#L105); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l105).

Líneas [246–326](17_Exportar_Ventas_CSV.cs#L246): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../../../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [327–334](17_Exportar_Ventas_CSV.cs#L327): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [335–348](17_Exportar_Ventas_CSV.cs#L335): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [349–357](17_Exportar_Ventas_CSV.cs#L349): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [358–366](17_Exportar_Ventas_CSV.cs#L358): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [367–373](17_Exportar_Ventas_CSV.cs#L367): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [374–383](17_Exportar_Ventas_CSV.cs#L374): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="17-exportar-ventas-csv-l384"></a>

| Línea | Qué hace |
|---:|---|
| [384](17_Exportar_Ventas_CSV.cs#L384) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [386](17_Exportar_Ventas_CSV.cs#L386) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [389–426](17_Exportar_Ventas_CSV.cs#L389): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [427–472](17_Exportar_Ventas_CSV.cs#L427): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l358).

Líneas [473–520](17_Exportar_Ventas_CSV.cs#L473): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [521–580](17_Exportar_Ventas_CSV.cs#L521): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [581–599](17_Exportar_Ventas_CSV.cs#L581): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

Líneas [600–612](17_Exportar_Ventas_CSV.cs#L600): `static string quitarEspacios(string texto)`. Las instrucciones se repiten en [12_Cierre_Caja_Diario.cs, desde la línea 600](../12_Cierre_Caja_Diario/12_Cierre_Caja_Diario.cs#L600); [leer la explicación línea por línea](../12_Cierre_Caja_Diario/EXPLICACIONES.md#12-cierre-caja-diario-l600).

<a id="17-exportar-ventas-csv-l613"></a>

| Línea | Qué hace |
|---:|---|
| [613](17_Exportar_Ventas_CSV.cs#L613) | Define `campoCSV` con los parámetros `string texto`. El cuerpo se ejecuta al invocarla. |
| [615](17_Exportar_Ventas_CSV.cs#L615) | Guarda `"\""` en `resultado`. |
| [616](17_Exportar_Ventas_CSV.cs#L616) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < (int)(texto.Length); i++`. |
| [618](17_Exportar_Ventas_CSV.cs#L618) | Toma esta rama si `texto[i] == '"'` se cumple. |
| [620](17_Exportar_Ventas_CSV.cs#L620) | Añade al valor anterior de `resultado` la expresión `"\"\""`. |
| [622](17_Exportar_Ventas_CSV.cs#L622) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [624](17_Exportar_Ventas_CSV.cs#L624) | Añade al valor anterior de `resultado` la expresión `texto[i]`. |
| [627](17_Exportar_Ventas_CSV.cs#L627) | Añade al valor anterior de `resultado` la expresión `"\""`. |
| [628](17_Exportar_Ventas_CSV.cs#L628) | Termina aquí la función y devuelve `resultado`. |

<a id="17-exportar-ventas-csv-l631"></a>

| Línea | Qué hace |
|---:|---|
| [631](17_Exportar_Ventas_CSV.cs#L631) | Define `exportarVentasCSV` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [633](17_Exportar_Ventas_CSV.cs#L633) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [635](17_Exportar_Ventas_CSV.cs#L635) | Imprime `"Acceso denegado."`. |
| [636](17_Exportar_Ventas_CSV.cs#L636) | Termina aquí la función. |
| [638](17_Exportar_Ventas_CSV.cs#L638) | Guarda `Abrir_r("ventas.txt")` en `entrada`. |
| [639](17_Exportar_Ventas_CSV.cs#L639) | Toma esta rama si `entrada == null` se cumple. |
| [641](17_Exportar_Ventas_CSV.cs#L641) | Imprime `"No existe ventas.txt. Primero registra alguna venta."`. |
| [642](17_Exportar_Ventas_CSV.cs#L642) | Termina aquí la función. |
| [644](17_Exportar_Ventas_CSV.cs#L644) | Guarda `Abrir_w("ventas.csv")` en `salida`. |
| [645](17_Exportar_Ventas_CSV.cs#L645) | Toma esta rama si `salida == null` se cumple. |
| [647](17_Exportar_Ventas_CSV.cs#L647) | Imprime `"No se pudo crear ventas.csv"`. |
| [648](17_Exportar_Ventas_CSV.cs#L648) | Ejecuta `entrada?.Dispose()` con los valores disponibles en este punto. |
| [649](17_Exportar_Ventas_CSV.cs#L649) | Termina aquí la función. |
| [651](17_Exportar_Ventas_CSV.cs#L651) | Ejecuta `salida!.Write("Recibo;Usuario (perfil);Nombre del cliente;Fecha;Total con ITBIS\n")` con los valores disponibles en este punto. |
| [652](17_Exportar_Ventas_CSV.cs#L652) | Guarda `""` en `linea`. |
| [653](17_Exportar_Ventas_CSV.cs#L653) | Guarda `(entrada?.ReadLine() ?? "")` en `linea`. |
| [655](17_Exportar_Ventas_CSV.cs#L655) | Guarda `(entrada?.ReadLine() ?? "")` en `linea`. |
| [657](17_Exportar_Ventas_CSV.cs#L657) | Guarda `0` en `filas`. |
| [658](17_Exportar_Ventas_CSV.cs#L658) | Repite el bloque mientras `true` se cumple. |
| [660](17_Exportar_Ventas_CSV.cs#L660) | Guarda `entrada?.ReadLine()` en `lineaLeida10`. |
| [661](17_Exportar_Ventas_CSV.cs#L661) | Toma esta rama si `lineaLeida10 != null` se cumple. |
| [663](17_Exportar_Ventas_CSV.cs#L663) | Guarda `lineaLeida10` en `linea`. |
| [665](17_Exportar_Ventas_CSV.cs#L665) | Toma esta rama si `lineaLeida10 == null` se cumple. |
| [667](17_Exportar_Ventas_CSV.cs#L667) | Sale del ciclo o de la alternativa actual. |
| [669](17_Exportar_Ventas_CSV.cs#L669) | Toma esta rama si `linea.Length < 84` se cumple. |
| [671](17_Exportar_Ventas_CSV.cs#L671) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [673](17_Exportar_Ventas_CSV.cs#L673) | Guarda `quitarEspacios(linea.Substring(0, 12))` en `recibo`. |
| [674](17_Exportar_Ventas_CSV.cs#L674) | Guarda `quitarEspacios(linea.Substring(12, 27))` en `usuario`. |
| [675](17_Exportar_Ventas_CSV.cs#L675) | Guarda `quitarEspacios(linea.Substring(39, 30))` en `cliente`. |
| [676](17_Exportar_Ventas_CSV.cs#L676) | Guarda `quitarEspacios(linea.Substring(69, 14))` en `fecha`. |
| [677](17_Exportar_Ventas_CSV.cs#L677) | Guarda `quitarEspacios(linea.Substring(83))` en `total`. |
| [678](17_Exportar_Ventas_CSV.cs#L678) | Ejecuta `salida!.Write($"{campoCSV(recibo)};{campoCSV(usuario)};{campoCSV(cliente)};{campoCSV(fecha)};{campoCSV(total)}\n")` con los valores disponibles en este punto. |
| [679](17_Exportar_Ventas_CSV.cs#L679) | Incrementa `filas` en una unidad. |
| [681](17_Exportar_Ventas_CSV.cs#L681) | Guarda `salida != null` en `correcto`. |
| [682](17_Exportar_Ventas_CSV.cs#L682) | Ejecuta `salida?.Dispose()` con los valores disponibles en este punto. |
| [683](17_Exportar_Ventas_CSV.cs#L683) | Ejecuta `entrada?.Dispose()` con los valores disponibles en este punto. |
| [684](17_Exportar_Ventas_CSV.cs#L684) | Toma esta rama si `correcto` se cumple. |
| [686](17_Exportar_Ventas_CSV.cs#L686) | Imprime `$"Archivo ventas.csv creado con {filas} ventas."`. |
| [688](17_Exportar_Ventas_CSV.cs#L688) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [690](17_Exportar_Ventas_CSV.cs#L690) | Imprime `"Error al exportar el archivo CSV."`. |

Líneas [694–703](17_Exportar_Ventas_CSV.cs#L694): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="17-exportar-ventas-csv-l704"></a>

| Línea | Qué hace |
|---:|---|
| [704](17_Exportar_Ventas_CSV.cs#L704) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [705–714](17_Exportar_Ventas_CSV.cs#L705): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="17-exportar-ventas-csv-l715"></a>

| Línea | Qué hace |
|---:|---|
| [715](17_Exportar_Ventas_CSV.cs#L715) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [717](17_Exportar_Ventas_CSV.cs#L717) | Intenta la operación que puede fallar. |
| [718](17_Exportar_Ventas_CSV.cs#L718) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="17-exportar-ventas-csv-l720"></a>

| Línea | Qué hace |
|---:|---|
| [720](17_Exportar_Ventas_CSV.cs#L720) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [722](17_Exportar_Ventas_CSV.cs#L722) | Intenta la operación que puede fallar. |
| [723](17_Exportar_Ventas_CSV.cs#L723) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="17-exportar-ventas-csv-l725"></a>

| Línea | Qué hace |
|---:|---|
| [725](17_Exportar_Ventas_CSV.cs#L725) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [727](17_Exportar_Ventas_CSV.cs#L727) | Intenta la operación que puede fallar. |
| [728](17_Exportar_Ventas_CSV.cs#L728) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
