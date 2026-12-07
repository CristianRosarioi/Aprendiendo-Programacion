# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [05_Buscar_Venta_Recibo.cs](05_Buscar_Venta_Recibo.cs)

POSIBILIDAD 05: Buscar una venta por su recibo Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Consulta una fila de ventas.txt utilizando su numero. No busca el detalle de perfumes.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/05_Buscar_Venta_Recibo/05_Buscar_Venta_Recibo.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2 1 0`.

Líneas [1–14](05_Buscar_Venta_Recibo.cs#L1): `// POSIBILIDAD 05: Buscar una venta por su recibo Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Consulta una fila de ventas.txt utilizando su numero. No busca el detalle de perfumes.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 1](../../../AccMashEtapa6.cs#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="05-buscar-venta-recibo-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](05_Buscar_Venta_Recibo.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](05_Buscar_Venta_Recibo.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](05_Buscar_Venta_Recibo.cs#L18) | Guarda `0` en `opcion`. |
| [19](05_Buscar_Venta_Recibo.cs#L19) | Guarda `0` en `cantidad`. |
| [21](05_Buscar_Venta_Recibo.cs#L21) | Guarda `""` en `nombreCliente`. |
| [22](05_Buscar_Venta_Recibo.cs#L22) | Guarda `""` en `telefonoCliente`. |
| [24](05_Buscar_Venta_Recibo.cs#L24) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [26](05_Buscar_Venta_Recibo.cs#L26) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [28](05_Buscar_Venta_Recibo.cs#L28) | Termina aquí la función y devuelve `0`. |
| [31](05_Buscar_Venta_Recibo.cs#L31) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [33](05_Buscar_Venta_Recibo.cs#L33) | Termina aquí la función y devuelve `0`. |
| [35](05_Buscar_Venta_Recibo.cs#L35) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [37](05_Buscar_Venta_Recibo.cs#L37) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [38](05_Buscar_Venta_Recibo.cs#L38) | Imprime `$"Perfil: {perfilActivo}"`. |
| [40](05_Buscar_Venta_Recibo.cs#L40) | Guarda `0` en `accionInicio`. |
| [41](05_Buscar_Venta_Recibo.cs#L41) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [43](05_Buscar_Venta_Recibo.cs#L43) | Imprime `"\n1. Realizar una venta"`. |
| [44](05_Buscar_Venta_Recibo.cs#L44) | Imprime `"2. Buscar venta por numero de recibo"`. |
| [45](05_Buscar_Venta_Recibo.cs#L45) | Imprime `"0. Salir"`. |
| [46](05_Buscar_Venta_Recibo.cs#L46) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [47](05_Buscar_Venta_Recibo.cs#L47) | Lee el siguiente dato y lo convierte a número para `accionInicio`. |
| [48](05_Buscar_Venta_Recibo.cs#L48) | Toma esta rama si `accionInicio == 0` se cumple. |
| [50](05_Buscar_Venta_Recibo.cs#L50) | Termina aquí la función y devuelve `0`. |
| [52](05_Buscar_Venta_Recibo.cs#L52) | Toma esta rama si `accionInicio == 2` se cumple. |
| [54](05_Buscar_Venta_Recibo.cs#L54) | Ejecuta `buscarVentaPorRecibo()` con los valores disponibles en este punto. |
| [56](05_Buscar_Venta_Recibo.cs#L56) | Toma esta rama si `if (accionInicio != 1)` se cumple. |
| [58](05_Buscar_Venta_Recibo.cs#L58) | Imprime `"Opcion invalida."`. |
| [61](05_Buscar_Venta_Recibo.cs#L61) | Repite el bloque mientras `accionInicio != 1` se cumple. |
| [62](05_Buscar_Venta_Recibo.cs#L62) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [64](05_Buscar_Venta_Recibo.cs#L64) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [65](05_Buscar_Venta_Recibo.cs#L65) | Muestra sin cambiar de línea `$"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [66](05_Buscar_Venta_Recibo.cs#L66) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [68](05_Buscar_Venta_Recibo.cs#L68) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > totalProductos)` se cumple. |
| [70](05_Buscar_Venta_Recibo.cs#L70) | Muestra sin cambiar de línea `$"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [71](05_Buscar_Venta_Recibo.cs#L71) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [73](05_Buscar_Venta_Recibo.cs#L73) | Toma esta rama si `opcion != 0` se cumple. |
| [75](05_Buscar_Venta_Recibo.cs#L75) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [76](05_Buscar_Venta_Recibo.cs#L76) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [77](05_Buscar_Venta_Recibo.cs#L77) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [78](05_Buscar_Venta_Recibo.cs#L78) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [80](05_Buscar_Venta_Recibo.cs#L80) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [82](05_Buscar_Venta_Recibo.cs#L82) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [83](05_Buscar_Venta_Recibo.cs#L83) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [86](05_Buscar_Venta_Recibo.cs#L86) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [87](05_Buscar_Venta_Recibo.cs#L87) | Imprime `"\nProducto agregado a su pedido."`. |
| [88](05_Buscar_Venta_Recibo.cs#L88) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [91](05_Buscar_Venta_Recibo.cs#L91) | Repite el bloque mientras `opcion != 0` se cumple. |
| [93](05_Buscar_Venta_Recibo.cs#L93) | Guarda `0` en `totalUnidades`. |
| [94](05_Buscar_Venta_Recibo.cs#L94) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [96](05_Buscar_Venta_Recibo.cs#L96) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [98](05_Buscar_Venta_Recibo.cs#L98) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [100](05_Buscar_Venta_Recibo.cs#L100) | Imprime `"\nNo se realizo ninguna compra."`. |
| [101](05_Buscar_Venta_Recibo.cs#L101) | Termina aquí la función y devuelve `0`. |
| [104](05_Buscar_Venta_Recibo.cs#L104) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [105](05_Buscar_Venta_Recibo.cs#L105) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [106](05_Buscar_Venta_Recibo.cs#L106) | Lee una línea completa para `nombreCliente`. |
| [107](05_Buscar_Venta_Recibo.cs#L107) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [108](05_Buscar_Venta_Recibo.cs#L108) | Lee una línea completa para `telefonoCliente`. |
| [110](05_Buscar_Venta_Recibo.cs#L110) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [111](05_Buscar_Venta_Recibo.cs#L111) | Guarda `obtenerFecha()` en `fecha`. |
| [113](05_Buscar_Venta_Recibo.cs#L113) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [115](05_Buscar_Venta_Recibo.cs#L115) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [117](05_Buscar_Venta_Recibo.cs#L117) | Termina aquí la función y devuelve `0`. |
| [120](05_Buscar_Venta_Recibo.cs#L120) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [122](05_Buscar_Venta_Recibo.cs#L122) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [124](05_Buscar_Venta_Recibo.cs#L124) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [125](05_Buscar_Venta_Recibo.cs#L125) | Termina aquí la función y devuelve `0`. |

Líneas [128–199](05_Buscar_Venta_Recibo.cs#L128): `static bool validarUsuario()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 105](../../../AccMashEtapa6.cs#L105); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l105).

Líneas [200–280](05_Buscar_Venta_Recibo.cs#L200): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../../../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [281–288](05_Buscar_Venta_Recibo.cs#L281): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [289–302](05_Buscar_Venta_Recibo.cs#L289): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [303–311](05_Buscar_Venta_Recibo.cs#L303): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [312–320](05_Buscar_Venta_Recibo.cs#L312): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [321–327](05_Buscar_Venta_Recibo.cs#L321): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [328–337](05_Buscar_Venta_Recibo.cs#L328): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="05-buscar-venta-recibo-l338"></a>

| Línea | Qué hace |
|---:|---|
| [338](05_Buscar_Venta_Recibo.cs#L338) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [340](05_Buscar_Venta_Recibo.cs#L340) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [343–380](05_Buscar_Venta_Recibo.cs#L343): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [381–426](05_Buscar_Venta_Recibo.cs#L381): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l358).

Líneas [427–474](05_Buscar_Venta_Recibo.cs#L427): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [475–534](05_Buscar_Venta_Recibo.cs#L475): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [535–553](05_Buscar_Venta_Recibo.cs#L535): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

<a id="05-buscar-venta-recibo-l554"></a>

| Línea | Qué hace |
|---:|---|
| [554](05_Buscar_Venta_Recibo.cs#L554) | Define `buscarVentaPorRecibo` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [556](05_Buscar_Venta_Recibo.cs#L556) | Guarda `0` en `buscado`. |
| [557](05_Buscar_Venta_Recibo.cs#L557) | Guarda `0` en `numero`. |
| [558](05_Buscar_Venta_Recibo.cs#L558) | Guarda `""` en `titulo`. |
| [559](05_Buscar_Venta_Recibo.cs#L559) | Guarda `""` en `separador`. |
| [560](05_Buscar_Venta_Recibo.cs#L560) | Guarda `""` en `resto`. |
| [561](05_Buscar_Venta_Recibo.cs#L561) | Muestra sin cambiar de línea `"Numero de recibo que desea buscar: "`. |
| [562](05_Buscar_Venta_Recibo.cs#L562) | Lee el siguiente dato y lo convierte a número para `buscado`. |
| [563](05_Buscar_Venta_Recibo.cs#L563) | Guarda `Abrir_r("ventas.txt")` en `archivo`. |
| [564](05_Buscar_Venta_Recibo.cs#L564) | Toma esta rama si `archivo == null` se cumple. |
| [566](05_Buscar_Venta_Recibo.cs#L566) | Imprime `"No hay ventas registradas."`. |
| [567](05_Buscar_Venta_Recibo.cs#L567) | Termina aquí la función. |
| [569](05_Buscar_Venta_Recibo.cs#L569) | Guarda `(archivo?.ReadLine() ?? "")` en `titulo`. |
| [570](05_Buscar_Venta_Recibo.cs#L570) | Guarda `(archivo?.ReadLine() ?? "")` en `separador`. |
| [571](05_Buscar_Venta_Recibo.cs#L571) | Repite el bloque mientras `true` se cumple. |
| [573](05_Buscar_Venta_Recibo.cs#L573) | Guarda `true` en `datoValido10`. |
| [574](05_Buscar_Venta_Recibo.cs#L574) | Intenta la operación que puede fallar. |
| [576](05_Buscar_Venta_Recibo.cs#L576) | Guarda `int.Parse(PalabraArchivo(archivo))` en `numero`. |
| [578](05_Buscar_Venta_Recibo.cs#L578) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [580](05_Buscar_Venta_Recibo.cs#L580) | Guarda `false` en `datoValido10`. |
| [582](05_Buscar_Venta_Recibo.cs#L582) | Toma esta rama si `!(datoValido10)` se cumple. |
| [584](05_Buscar_Venta_Recibo.cs#L584) | Sale del ciclo o de la alternativa actual. |
| [586](05_Buscar_Venta_Recibo.cs#L586) | Guarda `(archivo?.ReadLine() ?? "")` en `resto`. |
| [587](05_Buscar_Venta_Recibo.cs#L587) | Toma esta rama si `numero == buscado` se cumple. |
| [589](05_Buscar_Venta_Recibo.cs#L589) | Imprime `"\nVENTA ENCONTRADA"`. |
| [590](05_Buscar_Venta_Recibo.cs#L590) | Imprime `$"{titulo}\n{separador}"`. |
| [591](05_Buscar_Venta_Recibo.cs#L591) | Imprime `$"{numero,-12}{resto}"`. |
| [592](05_Buscar_Venta_Recibo.cs#L592) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [593](05_Buscar_Venta_Recibo.cs#L593) | Termina aquí la función. |
| [596](05_Buscar_Venta_Recibo.cs#L596) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [597](05_Buscar_Venta_Recibo.cs#L597) | Imprime `$"No se encontro el recibo No. {buscado}"`. |

Líneas [600–609](05_Buscar_Venta_Recibo.cs#L600): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="05-buscar-venta-recibo-l610"></a>

| Línea | Qué hace |
|---:|---|
| [610](05_Buscar_Venta_Recibo.cs#L610) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [611–620](05_Buscar_Venta_Recibo.cs#L611): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="05-buscar-venta-recibo-l621"></a>

| Línea | Qué hace |
|---:|---|
| [621](05_Buscar_Venta_Recibo.cs#L621) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [623](05_Buscar_Venta_Recibo.cs#L623) | Intenta la operación que puede fallar. |
| [624](05_Buscar_Venta_Recibo.cs#L624) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="05-buscar-venta-recibo-l626"></a>

| Línea | Qué hace |
|---:|---|
| [626](05_Buscar_Venta_Recibo.cs#L626) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [628](05_Buscar_Venta_Recibo.cs#L628) | Intenta la operación que puede fallar. |
| [629](05_Buscar_Venta_Recibo.cs#L629) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="05-buscar-venta-recibo-l631"></a>

| Línea | Qué hace |
|---:|---|
| [631](05_Buscar_Venta_Recibo.cs#L631) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [633](05_Buscar_Venta_Recibo.cs#L633) | Intenta la operación que puede fallar. |
| [634](05_Buscar_Venta_Recibo.cs#L634) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
