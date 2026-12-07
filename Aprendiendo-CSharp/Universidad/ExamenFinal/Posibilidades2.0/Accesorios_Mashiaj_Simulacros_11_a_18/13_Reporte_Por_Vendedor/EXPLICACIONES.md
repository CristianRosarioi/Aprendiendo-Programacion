# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [13_Reporte_Por_Vendedor.cs](13_Reporte_Por_Vendedor.cs)

SIMULACRO 13 - REPORTE POR VENDEDOR. CAMBIO PRINCIPAL: El Dueno consulta ventas totales y recibos de un usuario especifico. Basado en Accesorios Mashiaj - Etapa 6.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/13_Reporte_Por_Vendedor/13_Reporte_Por_Vendedor.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2 ↵ demo`.

Líneas [1–14](13_Reporte_Por_Vendedor.cs#L1): `// SIMULACRO 13 - REPORTE POR VENDEDOR. CAMBIO PRINCIPAL: El Dueno consulta ventas totales y recibos de un usuario especifico. Basado en Accesorios Mashiaj - Etapa 6.`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 1](../../../AccMashEtapa6.cs#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="13-reporte-por-vendedor-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](13_Reporte_Por_Vendedor.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](13_Reporte_Por_Vendedor.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](13_Reporte_Por_Vendedor.cs#L18) | Guarda `true` en `lecturaCorrecta`. |
| [19](13_Reporte_Por_Vendedor.cs#L19) | Guarda `0` en `opcion`. |
| [20](13_Reporte_Por_Vendedor.cs#L20) | Guarda `0` en `cantidad`. |
| [22](13_Reporte_Por_Vendedor.cs#L22) | Guarda `""` en `nombreCliente`. |
| [23](13_Reporte_Por_Vendedor.cs#L23) | Guarda `""` en `telefonoCliente`. |
| [25](13_Reporte_Por_Vendedor.cs#L25) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [27](13_Reporte_Por_Vendedor.cs#L27) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [29](13_Reporte_Por_Vendedor.cs#L29) | Termina aquí la función y devuelve `0`. |
| [32](13_Reporte_Por_Vendedor.cs#L32) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [34](13_Reporte_Por_Vendedor.cs#L34) | Termina aquí la función y devuelve `0`. |
| [36](13_Reporte_Por_Vendedor.cs#L36) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [38](13_Reporte_Por_Vendedor.cs#L38) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [40](13_Reporte_Por_Vendedor.cs#L40) | Guarda `0` en `opcionInicial`. |
| [41](13_Reporte_Por_Vendedor.cs#L41) | Imprime `"\n1. Realizar venta"`. |
| [42](13_Reporte_Por_Vendedor.cs#L42) | Imprime `"2. Reporte por vendedor"`. |
| [43](13_Reporte_Por_Vendedor.cs#L43) | Muestra sin cambiar de línea `"Seleccione: "`. |
| [44](13_Reporte_Por_Vendedor.cs#L44) | Guarda `true` en `lecturaCorrecta`. |
| [45](13_Reporte_Por_Vendedor.cs#L45) | Intenta la operación que puede fallar. |
| [47](13_Reporte_Por_Vendedor.cs#L47) | Lee el siguiente dato y lo convierte a número para `opcionInicial`. |
| [49](13_Reporte_Por_Vendedor.cs#L49) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [51](13_Reporte_Por_Vendedor.cs#L51) | Guarda `false` en `lecturaCorrecta`. |
| [53](13_Reporte_Por_Vendedor.cs#L53) | Repite el bloque mientras `((!lecturaCorrecta) \|\| (opcionInicial < 1)) \|\| (opcionInicial > 2)` se cumple. |
| [55](13_Reporte_Por_Vendedor.cs#L55) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [56](13_Reporte_Por_Vendedor.cs#L56) | Muestra sin cambiar de línea `"Seleccione 1 o 2: "`. |
| [57](13_Reporte_Por_Vendedor.cs#L57) | Guarda `true` en `lecturaCorrecta`. |
| [58](13_Reporte_Por_Vendedor.cs#L58) | Intenta la operación que puede fallar. |
| [60](13_Reporte_Por_Vendedor.cs#L60) | Lee el siguiente dato y lo convierte a número para `opcionInicial`. |
| [62](13_Reporte_Por_Vendedor.cs#L62) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [64](13_Reporte_Por_Vendedor.cs#L64) | Guarda `false` en `lecturaCorrecta`. |
| [67](13_Reporte_Por_Vendedor.cs#L67) | Toma esta rama si `opcionInicial == 2` se cumple. |
| [69](13_Reporte_Por_Vendedor.cs#L69) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [70](13_Reporte_Por_Vendedor.cs#L70) | Ejecuta `reportePorVendedor()` con los valores disponibles en este punto. |
| [71](13_Reporte_Por_Vendedor.cs#L71) | Termina aquí la función y devuelve `0`. |
| [75](13_Reporte_Por_Vendedor.cs#L75) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [76](13_Reporte_Por_Vendedor.cs#L76) | Imprime `$"Perfil: {perfilActivo}"`. |
| [77](13_Reporte_Por_Vendedor.cs#L77) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [79](13_Reporte_Por_Vendedor.cs#L79) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [80](13_Reporte_Por_Vendedor.cs#L80) | Muestra sin cambiar de línea `$"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [81](13_Reporte_Por_Vendedor.cs#L81) | Guarda `true` en `lecturaCorrecta`. |
| [82](13_Reporte_Por_Vendedor.cs#L82) | Intenta la operación que puede fallar. |
| [84](13_Reporte_Por_Vendedor.cs#L84) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [86](13_Reporte_Por_Vendedor.cs#L86) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [88](13_Reporte_Por_Vendedor.cs#L88) | Guarda `false` en `lecturaCorrecta`. |
| [91](13_Reporte_Por_Vendedor.cs#L91) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > totalProductos)` se cumple. |
| [93](13_Reporte_Por_Vendedor.cs#L93) | Muestra sin cambiar de línea `$"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [94](13_Reporte_Por_Vendedor.cs#L94) | Guarda `true` en `lecturaCorrecta`. |
| [95](13_Reporte_Por_Vendedor.cs#L95) | Intenta la operación que puede fallar. |
| [97](13_Reporte_Por_Vendedor.cs#L97) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [99](13_Reporte_Por_Vendedor.cs#L99) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [101](13_Reporte_Por_Vendedor.cs#L101) | Guarda `false` en `lecturaCorrecta`. |
| [104](13_Reporte_Por_Vendedor.cs#L104) | Toma esta rama si `opcion != 0` se cumple. |
| [106](13_Reporte_Por_Vendedor.cs#L106) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [107](13_Reporte_Por_Vendedor.cs#L107) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [108](13_Reporte_Por_Vendedor.cs#L108) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [109](13_Reporte_Por_Vendedor.cs#L109) | Guarda `true` en `lecturaCorrecta`. |
| [110](13_Reporte_Por_Vendedor.cs#L110) | Intenta la operación que puede fallar. |
| [112](13_Reporte_Por_Vendedor.cs#L112) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [114](13_Reporte_Por_Vendedor.cs#L114) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [116](13_Reporte_Por_Vendedor.cs#L116) | Guarda `false` en `lecturaCorrecta`. |
| [119](13_Reporte_Por_Vendedor.cs#L119) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [121](13_Reporte_Por_Vendedor.cs#L121) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [122](13_Reporte_Por_Vendedor.cs#L122) | Guarda `true` en `lecturaCorrecta`. |
| [123](13_Reporte_Por_Vendedor.cs#L123) | Intenta la operación que puede fallar. |
| [125](13_Reporte_Por_Vendedor.cs#L125) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [127](13_Reporte_Por_Vendedor.cs#L127) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [129](13_Reporte_Por_Vendedor.cs#L129) | Guarda `false` en `lecturaCorrecta`. |
| [133](13_Reporte_Por_Vendedor.cs#L133) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [134](13_Reporte_Por_Vendedor.cs#L134) | Imprime `"\nProducto agregado a su pedido."`. |
| [135](13_Reporte_Por_Vendedor.cs#L135) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [138](13_Reporte_Por_Vendedor.cs#L138) | Repite el bloque mientras `opcion != 0` se cumple. |
| [140](13_Reporte_Por_Vendedor.cs#L140) | Guarda `0` en `totalUnidades`. |
| [141](13_Reporte_Por_Vendedor.cs#L141) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [143](13_Reporte_Por_Vendedor.cs#L143) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [145](13_Reporte_Por_Vendedor.cs#L145) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [147](13_Reporte_Por_Vendedor.cs#L147) | Imprime `"\nNo se realizo ninguna compra."`. |
| [148](13_Reporte_Por_Vendedor.cs#L148) | Termina aquí la función y devuelve `0`. |
| [151](13_Reporte_Por_Vendedor.cs#L151) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [152](13_Reporte_Por_Vendedor.cs#L152) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [153](13_Reporte_Por_Vendedor.cs#L153) | Lee una línea completa para `nombreCliente`. |
| [154](13_Reporte_Por_Vendedor.cs#L154) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [155](13_Reporte_Por_Vendedor.cs#L155) | Lee una línea completa para `telefonoCliente`. |
| [157](13_Reporte_Por_Vendedor.cs#L157) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [158](13_Reporte_Por_Vendedor.cs#L158) | Guarda `obtenerFecha()` en `fecha`. |
| [160](13_Reporte_Por_Vendedor.cs#L160) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [162](13_Reporte_Por_Vendedor.cs#L162) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [164](13_Reporte_Por_Vendedor.cs#L164) | Termina aquí la función y devuelve `0`. |
| [167](13_Reporte_Por_Vendedor.cs#L167) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [169](13_Reporte_Por_Vendedor.cs#L169) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [171](13_Reporte_Por_Vendedor.cs#L171) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [172](13_Reporte_Por_Vendedor.cs#L172) | Termina aquí la función y devuelve `0`. |

Líneas [175–246](13_Reporte_Por_Vendedor.cs#L175): `static bool validarUsuario()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 105](../../../AccMashEtapa6.cs#L105); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l105).

Líneas [247–327](13_Reporte_Por_Vendedor.cs#L247): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../../../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [328–335](13_Reporte_Por_Vendedor.cs#L328): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [336–349](13_Reporte_Por_Vendedor.cs#L336): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [350–358](13_Reporte_Por_Vendedor.cs#L350): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [359–367](13_Reporte_Por_Vendedor.cs#L359): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [368–374](13_Reporte_Por_Vendedor.cs#L368): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [375–384](13_Reporte_Por_Vendedor.cs#L375): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="13-reporte-por-vendedor-l385"></a>

| Línea | Qué hace |
|---:|---|
| [385](13_Reporte_Por_Vendedor.cs#L385) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [387](13_Reporte_Por_Vendedor.cs#L387) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [390–427](13_Reporte_Por_Vendedor.cs#L390): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [428–473](13_Reporte_Por_Vendedor.cs#L428): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l358).

Líneas [474–521](13_Reporte_Por_Vendedor.cs#L474): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [522–581](13_Reporte_Por_Vendedor.cs#L522): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [582–600](13_Reporte_Por_Vendedor.cs#L582): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

Líneas [601–613](13_Reporte_Por_Vendedor.cs#L601): `static string quitarEspacios(string texto)`. Las instrucciones se repiten en [12_Cierre_Caja_Diario.cs, desde la línea 600](../12_Cierre_Caja_Diario/12_Cierre_Caja_Diario.cs#L600); [leer la explicación línea por línea](../12_Cierre_Caja_Diario/EXPLICACIONES.md#12-cierre-caja-diario-l600).

<a id="13-reporte-por-vendedor-l614"></a>

| Línea | Qué hace |
|---:|---|
| [614](13_Reporte_Por_Vendedor.cs#L614) | Define `reportePorVendedor` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [616](13_Reporte_Por_Vendedor.cs#L616) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [618](13_Reporte_Por_Vendedor.cs#L618) | Imprime `"Acceso denegado."`. |
| [619](13_Reporte_Por_Vendedor.cs#L619) | Termina aquí la función. |
| [621](13_Reporte_Por_Vendedor.cs#L621) | Guarda `""` en `buscado`. |
| [622](13_Reporte_Por_Vendedor.cs#L622) | Muestra sin cambiar de línea `"\nUsuario del vendedor a consultar: "`. |
| [623](13_Reporte_Por_Vendedor.cs#L623) | Lee una línea completa para `buscado`. |
| [624](13_Reporte_Por_Vendedor.cs#L624) | Guarda `Abrir_r("ventas.txt")` en `archivo`. |
| [625](13_Reporte_Por_Vendedor.cs#L625) | Toma esta rama si `archivo == null` se cumple. |
| [627](13_Reporte_Por_Vendedor.cs#L627) | Imprime `"No existe ventas.txt todavia."`. |
| [628](13_Reporte_Por_Vendedor.cs#L628) | Termina aquí la función. |
| [630](13_Reporte_Por_Vendedor.cs#L630) | Guarda `""` en `linea`. |
| [631](13_Reporte_Por_Vendedor.cs#L631) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [633](13_Reporte_Por_Vendedor.cs#L633) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [635](13_Reporte_Por_Vendedor.cs#L635) | Guarda `0` en `cantidad`. |
| [636](13_Reporte_Por_Vendedor.cs#L636) | Guarda `0` en `total`. |
| [637](13_Reporte_Por_Vendedor.cs#L637) | Imprime `"\nRECIBOS ENCONTRADOS:"`. |
| [638](13_Reporte_Por_Vendedor.cs#L638) | Repite el bloque mientras `true` se cumple. |
| [640](13_Reporte_Por_Vendedor.cs#L640) | Guarda `archivo?.ReadLine()` en `lineaLeida10`. |
| [641](13_Reporte_Por_Vendedor.cs#L641) | Toma esta rama si `lineaLeida10 != null` se cumple. |
| [643](13_Reporte_Por_Vendedor.cs#L643) | Guarda `lineaLeida10` en `linea`. |
| [645](13_Reporte_Por_Vendedor.cs#L645) | Toma esta rama si `lineaLeida10 == null` se cumple. |
| [647](13_Reporte_Por_Vendedor.cs#L647) | Sale del ciclo o de la alternativa actual. |
| [649](13_Reporte_Por_Vendedor.cs#L649) | Toma esta rama si `linea.Length < 84` se cumple. |
| [651](13_Reporte_Por_Vendedor.cs#L651) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [653](13_Reporte_Por_Vendedor.cs#L653) | Guarda `quitarEspacios(linea.Substring(12, 27))` en `usuarioPerfil`. |
| [655](13_Reporte_Por_Vendedor.cs#L655) | Guarda `usuarioPerfil.IndexOf(" (")` en `posicion`. |
| [656](13_Reporte_Por_Vendedor.cs#L656) | Guarda `usuarioPerfil` en `usuario`. |
| [657](13_Reporte_Por_Vendedor.cs#L657) | Toma esta rama si `posicion != -1` se cumple. |
| [659](13_Reporte_Por_Vendedor.cs#L659) | Guarda `usuarioPerfil.Substring(0, posicion)` en `usuario`. |
| [661](13_Reporte_Por_Vendedor.cs#L661) | Toma esta rama si `usuario == buscado` se cumple. |
| [663](13_Reporte_Por_Vendedor.cs#L663) | Imprime `$"Recibo {quitarEspacios(linea.Substring(0, 12))}"`. |
| [664](13_Reporte_Por_Vendedor.cs#L664) | Incrementa `cantidad` en una unidad. |
| [665](13_Reporte_Por_Vendedor.cs#L665) | Añade al valor anterior de `total` la expresión `double.Parse(linea.Substring(83))`. |
| [668](13_Reporte_Por_Vendedor.cs#L668) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [669](13_Reporte_Por_Vendedor.cs#L669) | Imprime `$"Usuario: {buscado}"`. |
| [670](13_Reporte_Por_Vendedor.cs#L670) | Imprime `$"Cantidad de ventas: {cantidad}"`. |
| [671](13_Reporte_Por_Vendedor.cs#L671) | Imprime `$"Total vendido con ITBIS: RD$ {total:F2}"`. |

Líneas [674–683](13_Reporte_Por_Vendedor.cs#L674): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="13-reporte-por-vendedor-l684"></a>

| Línea | Qué hace |
|---:|---|
| [684](13_Reporte_Por_Vendedor.cs#L684) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [685–694](13_Reporte_Por_Vendedor.cs#L685): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="13-reporte-por-vendedor-l695"></a>

| Línea | Qué hace |
|---:|---|
| [695](13_Reporte_Por_Vendedor.cs#L695) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [697](13_Reporte_Por_Vendedor.cs#L697) | Intenta la operación que puede fallar. |
| [698](13_Reporte_Por_Vendedor.cs#L698) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="13-reporte-por-vendedor-l700"></a>

| Línea | Qué hace |
|---:|---|
| [700](13_Reporte_Por_Vendedor.cs#L700) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [702](13_Reporte_Por_Vendedor.cs#L702) | Intenta la operación que puede fallar. |
| [703](13_Reporte_Por_Vendedor.cs#L703) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="13-reporte-por-vendedor-l705"></a>

| Línea | Qué hace |
|---:|---|
| [705](13_Reporte_Por_Vendedor.cs#L705) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [707](13_Reporte_Por_Vendedor.cs#L707) | Intenta la operación que puede fallar. |
| [708](13_Reporte_Por_Vendedor.cs#L708) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
