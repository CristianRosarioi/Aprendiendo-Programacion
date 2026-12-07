# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [08_Buscar_Clientes.cs](08_Buscar_Clientes.cs)

POSIBILIDAD 08: Consultar datos de un cliente por nombre Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Busca coincidencia exacta de nombre en cliente.txt y muestra el telefono; no cambia registros.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/08_Buscar_Clientes/08_Buscar_Clientes.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2 ↵ Ana Ruiz ↵ 0`.

Líneas [1–14](08_Buscar_Clientes.cs#L1): `// POSIBILIDAD 08: Consultar datos de un cliente por nombre Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Busca coincidencia exacta de nombre en cliente.txt y muestra el telefono; no cambia registros.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 1](../../../AccMashEtapa6.cs#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="08-buscar-clientes-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](08_Buscar_Clientes.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](08_Buscar_Clientes.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](08_Buscar_Clientes.cs#L18) | Guarda `0` en `opcion`. |
| [19](08_Buscar_Clientes.cs#L19) | Guarda `0` en `cantidad`. |
| [21](08_Buscar_Clientes.cs#L21) | Guarda `""` en `nombreCliente`. |
| [22](08_Buscar_Clientes.cs#L22) | Guarda `""` en `telefonoCliente`. |
| [24](08_Buscar_Clientes.cs#L24) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [26](08_Buscar_Clientes.cs#L26) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [28](08_Buscar_Clientes.cs#L28) | Termina aquí la función y devuelve `0`. |
| [31](08_Buscar_Clientes.cs#L31) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [33](08_Buscar_Clientes.cs#L33) | Termina aquí la función y devuelve `0`. |
| [35](08_Buscar_Clientes.cs#L35) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [37](08_Buscar_Clientes.cs#L37) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [38](08_Buscar_Clientes.cs#L38) | Imprime `$"Perfil: {perfilActivo}"`. |
| [40](08_Buscar_Clientes.cs#L40) | Guarda `0` en `accionInicio`. |
| [41](08_Buscar_Clientes.cs#L41) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [43](08_Buscar_Clientes.cs#L43) | Imprime `"\n1. Realizar una venta"`. |
| [44](08_Buscar_Clientes.cs#L44) | Imprime `"2. Buscar un cliente por nombre"`. |
| [45](08_Buscar_Clientes.cs#L45) | Imprime `"0. Salir"`. |
| [46](08_Buscar_Clientes.cs#L46) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [47](08_Buscar_Clientes.cs#L47) | Lee el siguiente dato y lo convierte a número para `accionInicio`. |
| [48](08_Buscar_Clientes.cs#L48) | Toma esta rama si `accionInicio == 0` se cumple. |
| [50](08_Buscar_Clientes.cs#L50) | Termina aquí la función y devuelve `0`. |
| [52](08_Buscar_Clientes.cs#L52) | Toma esta rama si `accionInicio == 2` se cumple. |
| [54](08_Buscar_Clientes.cs#L54) | Ejecuta `buscarCliente()` con los valores disponibles en este punto. |
| [56](08_Buscar_Clientes.cs#L56) | Toma esta rama si `if (accionInicio != 1)` se cumple. |
| [58](08_Buscar_Clientes.cs#L58) | Imprime `"Opcion invalida."`. |
| [61](08_Buscar_Clientes.cs#L61) | Repite el bloque mientras `accionInicio != 1` se cumple. |
| [62](08_Buscar_Clientes.cs#L62) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [64](08_Buscar_Clientes.cs#L64) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [65](08_Buscar_Clientes.cs#L65) | Muestra sin cambiar de línea `$"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [66](08_Buscar_Clientes.cs#L66) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [68](08_Buscar_Clientes.cs#L68) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > totalProductos)` se cumple. |
| [70](08_Buscar_Clientes.cs#L70) | Muestra sin cambiar de línea `$"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [71](08_Buscar_Clientes.cs#L71) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [73](08_Buscar_Clientes.cs#L73) | Toma esta rama si `opcion != 0` se cumple. |
| [75](08_Buscar_Clientes.cs#L75) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [76](08_Buscar_Clientes.cs#L76) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [77](08_Buscar_Clientes.cs#L77) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [78](08_Buscar_Clientes.cs#L78) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [80](08_Buscar_Clientes.cs#L80) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [82](08_Buscar_Clientes.cs#L82) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [83](08_Buscar_Clientes.cs#L83) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [86](08_Buscar_Clientes.cs#L86) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [87](08_Buscar_Clientes.cs#L87) | Imprime `"\nProducto agregado a su pedido."`. |
| [88](08_Buscar_Clientes.cs#L88) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [91](08_Buscar_Clientes.cs#L91) | Repite el bloque mientras `opcion != 0` se cumple. |
| [93](08_Buscar_Clientes.cs#L93) | Guarda `0` en `totalUnidades`. |
| [94](08_Buscar_Clientes.cs#L94) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [96](08_Buscar_Clientes.cs#L96) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [98](08_Buscar_Clientes.cs#L98) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [100](08_Buscar_Clientes.cs#L100) | Imprime `"\nNo se realizo ninguna compra."`. |
| [101](08_Buscar_Clientes.cs#L101) | Termina aquí la función y devuelve `0`. |
| [104](08_Buscar_Clientes.cs#L104) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [105](08_Buscar_Clientes.cs#L105) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [106](08_Buscar_Clientes.cs#L106) | Lee una línea completa para `nombreCliente`. |
| [107](08_Buscar_Clientes.cs#L107) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [108](08_Buscar_Clientes.cs#L108) | Lee una línea completa para `telefonoCliente`. |
| [110](08_Buscar_Clientes.cs#L110) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [111](08_Buscar_Clientes.cs#L111) | Guarda `obtenerFecha()` en `fecha`. |
| [113](08_Buscar_Clientes.cs#L113) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [115](08_Buscar_Clientes.cs#L115) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [117](08_Buscar_Clientes.cs#L117) | Termina aquí la función y devuelve `0`. |
| [120](08_Buscar_Clientes.cs#L120) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [122](08_Buscar_Clientes.cs#L122) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [124](08_Buscar_Clientes.cs#L124) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [125](08_Buscar_Clientes.cs#L125) | Termina aquí la función y devuelve `0`. |

Líneas [128–199](08_Buscar_Clientes.cs#L128): `static bool validarUsuario()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 105](../../../AccMashEtapa6.cs#L105); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l105).

Líneas [200–280](08_Buscar_Clientes.cs#L200): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../../../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [281–288](08_Buscar_Clientes.cs#L281): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [289–302](08_Buscar_Clientes.cs#L289): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [303–311](08_Buscar_Clientes.cs#L303): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [312–320](08_Buscar_Clientes.cs#L312): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [321–327](08_Buscar_Clientes.cs#L321): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [328–337](08_Buscar_Clientes.cs#L328): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="08-buscar-clientes-l338"></a>

| Línea | Qué hace |
|---:|---|
| [338](08_Buscar_Clientes.cs#L338) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [340](08_Buscar_Clientes.cs#L340) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [343–380](08_Buscar_Clientes.cs#L343): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [381–426](08_Buscar_Clientes.cs#L381): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l358).

Líneas [427–474](08_Buscar_Clientes.cs#L427): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [475–534](08_Buscar_Clientes.cs#L475): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [535–553](08_Buscar_Clientes.cs#L535): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

<a id="08-buscar-clientes-l554"></a>

| Línea | Qué hace |
|---:|---|
| [554](08_Buscar_Clientes.cs#L554) | Define `buscarCliente` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [556](08_Buscar_Clientes.cs#L556) | Guarda `""` en `buscado`. |
| [557](08_Buscar_Clientes.cs#L557) | Guarda `""` en `linea`. |
| [558](08_Buscar_Clientes.cs#L558) | Guarda `""` en `nombre`. |
| [559](08_Buscar_Clientes.cs#L559) | Guarda `""` en `telefono`. |
| [560](08_Buscar_Clientes.cs#L560) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [561](08_Buscar_Clientes.cs#L561) | Muestra sin cambiar de línea `"Nombre exacto del cliente: "`. |
| [562](08_Buscar_Clientes.cs#L562) | Lee una línea completa para `buscado`. |
| [563](08_Buscar_Clientes.cs#L563) | Guarda `Abrir_r("cliente.txt")` en `archivo`. |
| [564](08_Buscar_Clientes.cs#L564) | Toma esta rama si `archivo == null` se cumple. |
| [566](08_Buscar_Clientes.cs#L566) | Imprime `"No hay clientes registrados."`. |
| [567](08_Buscar_Clientes.cs#L567) | Termina aquí la función. |
| [569](08_Buscar_Clientes.cs#L569) | Guarda `false` en `encontrado`. |
| [570](08_Buscar_Clientes.cs#L570) | Repite el bloque mientras `true` se cumple. |
| [572](08_Buscar_Clientes.cs#L572) | Guarda `archivo?.ReadLine()` en `lineaLeida10`. |
| [573](08_Buscar_Clientes.cs#L573) | Toma esta rama si `lineaLeida10 != null` se cumple. |
| [575](08_Buscar_Clientes.cs#L575) | Guarda `lineaLeida10` en `linea`. |
| [577](08_Buscar_Clientes.cs#L577) | Toma esta rama si `lineaLeida10 == null` se cumple. |
| [579](08_Buscar_Clientes.cs#L579) | Sale del ciclo o de la alternativa actual. |
| [581](08_Buscar_Clientes.cs#L581) | Toma esta rama si `linea == "DATOS DEL CLIENTE"` se cumple. |
| [583](08_Buscar_Clientes.cs#L583) | Guarda `(archivo?.ReadLine() ?? "")` en `nombre`. |
| [584](08_Buscar_Clientes.cs#L584) | Guarda `(archivo?.ReadLine() ?? "")` en `telefono`. |
| [585](08_Buscar_Clientes.cs#L585) | Toma esta rama si `nombre == "Nombre: " + buscado` se cumple. |
| [587](08_Buscar_Clientes.cs#L587) | Imprime `"\nCLIENTE ENCONTRADO"`. |
| [588](08_Buscar_Clientes.cs#L588) | Imprime `$"{nombre}\n{telefono}"`. |
| [589](08_Buscar_Clientes.cs#L589) | Guarda `true` en `encontrado`. |
| [593](08_Buscar_Clientes.cs#L593) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [594](08_Buscar_Clientes.cs#L594) | Toma esta rama si `!(encontrado)` se cumple. |
| [596](08_Buscar_Clientes.cs#L596) | Imprime `"Cliente no encontrado."`. |

Líneas [600–609](08_Buscar_Clientes.cs#L600): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="08-buscar-clientes-l610"></a>

| Línea | Qué hace |
|---:|---|
| [610](08_Buscar_Clientes.cs#L610) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [611–620](08_Buscar_Clientes.cs#L611): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="08-buscar-clientes-l621"></a>

| Línea | Qué hace |
|---:|---|
| [621](08_Buscar_Clientes.cs#L621) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [623](08_Buscar_Clientes.cs#L623) | Intenta la operación que puede fallar. |
| [624](08_Buscar_Clientes.cs#L624) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="08-buscar-clientes-l626"></a>

| Línea | Qué hace |
|---:|---|
| [626](08_Buscar_Clientes.cs#L626) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [628](08_Buscar_Clientes.cs#L628) | Intenta la operación que puede fallar. |
| [629](08_Buscar_Clientes.cs#L629) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="08-buscar-clientes-l631"></a>

| Línea | Qué hace |
|---:|---|
| [631](08_Buscar_Clientes.cs#L631) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [633](08_Buscar_Clientes.cs#L633) | Intenta la operación que puede fallar. |
| [634](08_Buscar_Clientes.cs#L634) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
