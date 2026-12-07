# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [01_Permisos_Dueno_Vendedor.cs](01_Permisos_Dueno_Vendedor.cs)

POSIBILIDAD 01: Permisos por perfil Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Solo Dueno puede consultar ventas; Vendedor puede realizar ventas. No se modifica el registro de usuarios.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/01_Permisos_Dueno_Vendedor/01_Permisos_Dueno_Vendedor.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2 0`.

Líneas [1–14](01_Permisos_Dueno_Vendedor.cs#L1): `// POSIBILIDAD 01: Permisos por perfil Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Solo Dueno puede consultar ventas; Vendedor puede realizar ventas. No se modifica el registro de usuarios.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 1](../../../AccMashEtapa6.cs#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="01-permisos-dueno-vendedor-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](01_Permisos_Dueno_Vendedor.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](01_Permisos_Dueno_Vendedor.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](01_Permisos_Dueno_Vendedor.cs#L18) | Guarda `0` en `opcion`. |
| [19](01_Permisos_Dueno_Vendedor.cs#L19) | Guarda `0` en `cantidad`. |
| [21](01_Permisos_Dueno_Vendedor.cs#L21) | Guarda `""` en `nombreCliente`. |
| [22](01_Permisos_Dueno_Vendedor.cs#L22) | Guarda `""` en `telefonoCliente`. |
| [24](01_Permisos_Dueno_Vendedor.cs#L24) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [26](01_Permisos_Dueno_Vendedor.cs#L26) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [28](01_Permisos_Dueno_Vendedor.cs#L28) | Termina aquí la función y devuelve `0`. |
| [31](01_Permisos_Dueno_Vendedor.cs#L31) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [33](01_Permisos_Dueno_Vendedor.cs#L33) | Termina aquí la función y devuelve `0`. |
| [35](01_Permisos_Dueno_Vendedor.cs#L35) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [37](01_Permisos_Dueno_Vendedor.cs#L37) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [38](01_Permisos_Dueno_Vendedor.cs#L38) | Imprime `$"Perfil: {perfilActivo}"`. |
| [40](01_Permisos_Dueno_Vendedor.cs#L40) | Guarda `0` en `accionInicio`. |
| [41](01_Permisos_Dueno_Vendedor.cs#L41) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [43](01_Permisos_Dueno_Vendedor.cs#L43) | Imprime `"\n1. Realizar una venta"`. |
| [44](01_Permisos_Dueno_Vendedor.cs#L44) | Imprime `"2. Consultar historial de ventas (solo Dueno)"`. |
| [45](01_Permisos_Dueno_Vendedor.cs#L45) | Imprime `"0. Salir"`. |
| [46](01_Permisos_Dueno_Vendedor.cs#L46) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [47](01_Permisos_Dueno_Vendedor.cs#L47) | Lee el siguiente dato y lo convierte a número para `accionInicio`. |
| [48](01_Permisos_Dueno_Vendedor.cs#L48) | Toma esta rama si `accionInicio == 0` se cumple. |
| [50](01_Permisos_Dueno_Vendedor.cs#L50) | Termina aquí la función y devuelve `0`. |
| [52](01_Permisos_Dueno_Vendedor.cs#L52) | Toma esta rama si `accionInicio == 2` se cumple. |
| [54](01_Permisos_Dueno_Vendedor.cs#L54) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [56](01_Permisos_Dueno_Vendedor.cs#L56) | Ejecuta `consultarVentas()` con los valores disponibles en este punto. |
| [58](01_Permisos_Dueno_Vendedor.cs#L58) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [60](01_Permisos_Dueno_Vendedor.cs#L60) | Imprime `"Acceso denegado: solo el Dueno puede consultar ventas."`. |
| [63](01_Permisos_Dueno_Vendedor.cs#L63) | Toma esta rama si `if (accionInicio != 1)` se cumple. |
| [65](01_Permisos_Dueno_Vendedor.cs#L65) | Imprime `"Opcion invalida."`. |
| [68](01_Permisos_Dueno_Vendedor.cs#L68) | Repite el bloque mientras `accionInicio != 1` se cumple. |
| [69](01_Permisos_Dueno_Vendedor.cs#L69) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [71](01_Permisos_Dueno_Vendedor.cs#L71) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [72](01_Permisos_Dueno_Vendedor.cs#L72) | Muestra sin cambiar de línea `$"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [73](01_Permisos_Dueno_Vendedor.cs#L73) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [75](01_Permisos_Dueno_Vendedor.cs#L75) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > totalProductos)` se cumple. |
| [77](01_Permisos_Dueno_Vendedor.cs#L77) | Muestra sin cambiar de línea `$"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [78](01_Permisos_Dueno_Vendedor.cs#L78) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [80](01_Permisos_Dueno_Vendedor.cs#L80) | Toma esta rama si `opcion != 0` se cumple. |
| [82](01_Permisos_Dueno_Vendedor.cs#L82) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [83](01_Permisos_Dueno_Vendedor.cs#L83) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [84](01_Permisos_Dueno_Vendedor.cs#L84) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [85](01_Permisos_Dueno_Vendedor.cs#L85) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [87](01_Permisos_Dueno_Vendedor.cs#L87) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [89](01_Permisos_Dueno_Vendedor.cs#L89) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [90](01_Permisos_Dueno_Vendedor.cs#L90) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [93](01_Permisos_Dueno_Vendedor.cs#L93) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [94](01_Permisos_Dueno_Vendedor.cs#L94) | Imprime `"\nProducto agregado a su pedido."`. |
| [95](01_Permisos_Dueno_Vendedor.cs#L95) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [98](01_Permisos_Dueno_Vendedor.cs#L98) | Repite el bloque mientras `opcion != 0` se cumple. |
| [100](01_Permisos_Dueno_Vendedor.cs#L100) | Guarda `0` en `totalUnidades`. |
| [101](01_Permisos_Dueno_Vendedor.cs#L101) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [103](01_Permisos_Dueno_Vendedor.cs#L103) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [105](01_Permisos_Dueno_Vendedor.cs#L105) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [107](01_Permisos_Dueno_Vendedor.cs#L107) | Imprime `"\nNo se realizo ninguna compra."`. |
| [108](01_Permisos_Dueno_Vendedor.cs#L108) | Termina aquí la función y devuelve `0`. |
| [111](01_Permisos_Dueno_Vendedor.cs#L111) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [112](01_Permisos_Dueno_Vendedor.cs#L112) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [113](01_Permisos_Dueno_Vendedor.cs#L113) | Lee una línea completa para `nombreCliente`. |
| [114](01_Permisos_Dueno_Vendedor.cs#L114) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [115](01_Permisos_Dueno_Vendedor.cs#L115) | Lee una línea completa para `telefonoCliente`. |
| [117](01_Permisos_Dueno_Vendedor.cs#L117) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [118](01_Permisos_Dueno_Vendedor.cs#L118) | Guarda `obtenerFecha()` en `fecha`. |
| [120](01_Permisos_Dueno_Vendedor.cs#L120) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [122](01_Permisos_Dueno_Vendedor.cs#L122) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [124](01_Permisos_Dueno_Vendedor.cs#L124) | Termina aquí la función y devuelve `0`. |
| [127](01_Permisos_Dueno_Vendedor.cs#L127) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [129](01_Permisos_Dueno_Vendedor.cs#L129) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [131](01_Permisos_Dueno_Vendedor.cs#L131) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [132](01_Permisos_Dueno_Vendedor.cs#L132) | Termina aquí la función y devuelve `0`. |

Líneas [135–206](01_Permisos_Dueno_Vendedor.cs#L135): `static bool validarUsuario()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 105](../../../AccMashEtapa6.cs#L105); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l105).

Líneas [207–287](01_Permisos_Dueno_Vendedor.cs#L207): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../../../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [288–295](01_Permisos_Dueno_Vendedor.cs#L288): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [296–309](01_Permisos_Dueno_Vendedor.cs#L296): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [310–318](01_Permisos_Dueno_Vendedor.cs#L310): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [319–327](01_Permisos_Dueno_Vendedor.cs#L319): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [328–334](01_Permisos_Dueno_Vendedor.cs#L328): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [335–344](01_Permisos_Dueno_Vendedor.cs#L335): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="01-permisos-dueno-vendedor-l345"></a>

| Línea | Qué hace |
|---:|---|
| [345](01_Permisos_Dueno_Vendedor.cs#L345) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [347](01_Permisos_Dueno_Vendedor.cs#L347) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [350–387](01_Permisos_Dueno_Vendedor.cs#L350): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [388–433](01_Permisos_Dueno_Vendedor.cs#L388): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l358).

Líneas [434–481](01_Permisos_Dueno_Vendedor.cs#L434): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [482–541](01_Permisos_Dueno_Vendedor.cs#L482): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [542–560](01_Permisos_Dueno_Vendedor.cs#L542): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

<a id="01-permisos-dueno-vendedor-l561"></a>

| Línea | Qué hace |
|---:|---|
| [561](01_Permisos_Dueno_Vendedor.cs#L561) | Define `consultarVentas` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [563](01_Permisos_Dueno_Vendedor.cs#L563) | Guarda `Abrir_r("ventas.txt")` en `archivo`. |
| [564](01_Permisos_Dueno_Vendedor.cs#L564) | Toma esta rama si `archivo == null` se cumple. |
| [566](01_Permisos_Dueno_Vendedor.cs#L566) | Imprime `"Todavia no hay ventas registradas."`. |
| [567](01_Permisos_Dueno_Vendedor.cs#L567) | Termina aquí la función. |
| [569](01_Permisos_Dueno_Vendedor.cs#L569) | Guarda `""` en `linea`. |
| [570](01_Permisos_Dueno_Vendedor.cs#L570) | Imprime `"\n========== HISTORIAL DE VENTAS =========="`. |
| [571](01_Permisos_Dueno_Vendedor.cs#L571) | Repite el bloque mientras `true` se cumple. |
| [573](01_Permisos_Dueno_Vendedor.cs#L573) | Guarda `archivo?.ReadLine()` en `lineaLeida10`. |
| [574](01_Permisos_Dueno_Vendedor.cs#L574) | Toma esta rama si `lineaLeida10 != null` se cumple. |
| [576](01_Permisos_Dueno_Vendedor.cs#L576) | Guarda `lineaLeida10` en `linea`. |
| [578](01_Permisos_Dueno_Vendedor.cs#L578) | Toma esta rama si `lineaLeida10 == null` se cumple. |
| [580](01_Permisos_Dueno_Vendedor.cs#L580) | Sale del ciclo o de la alternativa actual. |
| [582](01_Permisos_Dueno_Vendedor.cs#L582) | Imprime `$"{linea}"`. |
| [584](01_Permisos_Dueno_Vendedor.cs#L584) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

Líneas [587–596](01_Permisos_Dueno_Vendedor.cs#L587): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="01-permisos-dueno-vendedor-l597"></a>

| Línea | Qué hace |
|---:|---|
| [597](01_Permisos_Dueno_Vendedor.cs#L597) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [598–607](01_Permisos_Dueno_Vendedor.cs#L598): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="01-permisos-dueno-vendedor-l608"></a>

| Línea | Qué hace |
|---:|---|
| [608](01_Permisos_Dueno_Vendedor.cs#L608) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [610](01_Permisos_Dueno_Vendedor.cs#L610) | Intenta la operación que puede fallar. |
| [611](01_Permisos_Dueno_Vendedor.cs#L611) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="01-permisos-dueno-vendedor-l613"></a>

| Línea | Qué hace |
|---:|---|
| [613](01_Permisos_Dueno_Vendedor.cs#L613) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [615](01_Permisos_Dueno_Vendedor.cs#L615) | Intenta la operación que puede fallar. |
| [616](01_Permisos_Dueno_Vendedor.cs#L616) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="01-permisos-dueno-vendedor-l618"></a>

| Línea | Qué hace |
|---:|---|
| [618](01_Permisos_Dueno_Vendedor.cs#L618) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [620](01_Permisos_Dueno_Vendedor.cs#L620) | Intenta la operación que puede fallar. |
| [621](01_Permisos_Dueno_Vendedor.cs#L621) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
