# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [06_Reporte_Ventas_Dueno.cs](06_Reporte_Ventas_Dueno.cs)

POSIBILIDAD 06: Contar ventas y calcular recaudacion Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Solo Dueno puede ver cantidad de ventas y suma del importe final de cada fila en ventas.txt.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/06_Reporte_Ventas_Dueno/06_Reporte_Ventas_Dueno.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2 0`.

Líneas [1–14](06_Reporte_Ventas_Dueno.cs#L1): `// POSIBILIDAD 06: Contar ventas y calcular recaudacion Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Solo Dueno puede ver cantidad de ventas y suma del importe final de cada fila en ventas.txt.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 1](../../../AccMashEtapa6.cs#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="06-reporte-ventas-dueno-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](06_Reporte_Ventas_Dueno.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](06_Reporte_Ventas_Dueno.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](06_Reporte_Ventas_Dueno.cs#L18) | Guarda `0` en `opcion`. |
| [19](06_Reporte_Ventas_Dueno.cs#L19) | Guarda `0` en `cantidad`. |
| [21](06_Reporte_Ventas_Dueno.cs#L21) | Guarda `""` en `nombreCliente`. |
| [22](06_Reporte_Ventas_Dueno.cs#L22) | Guarda `""` en `telefonoCliente`. |
| [24](06_Reporte_Ventas_Dueno.cs#L24) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [26](06_Reporte_Ventas_Dueno.cs#L26) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [28](06_Reporte_Ventas_Dueno.cs#L28) | Termina aquí la función y devuelve `0`. |
| [31](06_Reporte_Ventas_Dueno.cs#L31) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [33](06_Reporte_Ventas_Dueno.cs#L33) | Termina aquí la función y devuelve `0`. |
| [35](06_Reporte_Ventas_Dueno.cs#L35) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [37](06_Reporte_Ventas_Dueno.cs#L37) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [38](06_Reporte_Ventas_Dueno.cs#L38) | Imprime `$"Perfil: {perfilActivo}"`. |
| [40](06_Reporte_Ventas_Dueno.cs#L40) | Guarda `0` en `accionInicio`. |
| [41](06_Reporte_Ventas_Dueno.cs#L41) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [43](06_Reporte_Ventas_Dueno.cs#L43) | Imprime `"\n1. Realizar una venta"`. |
| [44](06_Reporte_Ventas_Dueno.cs#L44) | Imprime `"2. Mostrar reporte de ventas (solo Dueno)"`. |
| [45](06_Reporte_Ventas_Dueno.cs#L45) | Imprime `"0. Salir"`. |
| [46](06_Reporte_Ventas_Dueno.cs#L46) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [47](06_Reporte_Ventas_Dueno.cs#L47) | Lee el siguiente dato y lo convierte a número para `accionInicio`. |
| [48](06_Reporte_Ventas_Dueno.cs#L48) | Toma esta rama si `accionInicio == 0` se cumple. |
| [50](06_Reporte_Ventas_Dueno.cs#L50) | Termina aquí la función y devuelve `0`. |
| [52](06_Reporte_Ventas_Dueno.cs#L52) | Toma esta rama si `accionInicio == 2` se cumple. |
| [54](06_Reporte_Ventas_Dueno.cs#L54) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [56](06_Reporte_Ventas_Dueno.cs#L56) | Ejecuta `reporteVentas()` con los valores disponibles en este punto. |
| [58](06_Reporte_Ventas_Dueno.cs#L58) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [60](06_Reporte_Ventas_Dueno.cs#L60) | Imprime `"Acceso denegado: solo el Dueno ve reportes."`. |
| [63](06_Reporte_Ventas_Dueno.cs#L63) | Toma esta rama si `if (accionInicio != 1)` se cumple. |
| [65](06_Reporte_Ventas_Dueno.cs#L65) | Imprime `"Opcion invalida."`. |
| [68](06_Reporte_Ventas_Dueno.cs#L68) | Repite el bloque mientras `accionInicio != 1` se cumple. |
| [69](06_Reporte_Ventas_Dueno.cs#L69) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [71](06_Reporte_Ventas_Dueno.cs#L71) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [72](06_Reporte_Ventas_Dueno.cs#L72) | Muestra sin cambiar de línea `$"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [73](06_Reporte_Ventas_Dueno.cs#L73) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [75](06_Reporte_Ventas_Dueno.cs#L75) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > totalProductos)` se cumple. |
| [77](06_Reporte_Ventas_Dueno.cs#L77) | Muestra sin cambiar de línea `$"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [78](06_Reporte_Ventas_Dueno.cs#L78) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [80](06_Reporte_Ventas_Dueno.cs#L80) | Toma esta rama si `opcion != 0` se cumple. |
| [82](06_Reporte_Ventas_Dueno.cs#L82) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [83](06_Reporte_Ventas_Dueno.cs#L83) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [84](06_Reporte_Ventas_Dueno.cs#L84) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [85](06_Reporte_Ventas_Dueno.cs#L85) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [87](06_Reporte_Ventas_Dueno.cs#L87) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [89](06_Reporte_Ventas_Dueno.cs#L89) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [90](06_Reporte_Ventas_Dueno.cs#L90) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [93](06_Reporte_Ventas_Dueno.cs#L93) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [94](06_Reporte_Ventas_Dueno.cs#L94) | Imprime `"\nProducto agregado a su pedido."`. |
| [95](06_Reporte_Ventas_Dueno.cs#L95) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [98](06_Reporte_Ventas_Dueno.cs#L98) | Repite el bloque mientras `opcion != 0` se cumple. |
| [100](06_Reporte_Ventas_Dueno.cs#L100) | Guarda `0` en `totalUnidades`. |
| [101](06_Reporte_Ventas_Dueno.cs#L101) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [103](06_Reporte_Ventas_Dueno.cs#L103) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [105](06_Reporte_Ventas_Dueno.cs#L105) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [107](06_Reporte_Ventas_Dueno.cs#L107) | Imprime `"\nNo se realizo ninguna compra."`. |
| [108](06_Reporte_Ventas_Dueno.cs#L108) | Termina aquí la función y devuelve `0`. |
| [111](06_Reporte_Ventas_Dueno.cs#L111) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [112](06_Reporte_Ventas_Dueno.cs#L112) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [113](06_Reporte_Ventas_Dueno.cs#L113) | Lee una línea completa para `nombreCliente`. |
| [114](06_Reporte_Ventas_Dueno.cs#L114) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [115](06_Reporte_Ventas_Dueno.cs#L115) | Lee una línea completa para `telefonoCliente`. |
| [117](06_Reporte_Ventas_Dueno.cs#L117) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [118](06_Reporte_Ventas_Dueno.cs#L118) | Guarda `obtenerFecha()` en `fecha`. |
| [120](06_Reporte_Ventas_Dueno.cs#L120) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [122](06_Reporte_Ventas_Dueno.cs#L122) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [124](06_Reporte_Ventas_Dueno.cs#L124) | Termina aquí la función y devuelve `0`. |
| [127](06_Reporte_Ventas_Dueno.cs#L127) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [129](06_Reporte_Ventas_Dueno.cs#L129) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [131](06_Reporte_Ventas_Dueno.cs#L131) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [132](06_Reporte_Ventas_Dueno.cs#L132) | Termina aquí la función y devuelve `0`. |

Líneas [135–206](06_Reporte_Ventas_Dueno.cs#L135): `static bool validarUsuario()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 105](../../../AccMashEtapa6.cs#L105); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l105).

Líneas [207–287](06_Reporte_Ventas_Dueno.cs#L207): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../../../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [288–295](06_Reporte_Ventas_Dueno.cs#L288): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [296–309](06_Reporte_Ventas_Dueno.cs#L296): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [310–318](06_Reporte_Ventas_Dueno.cs#L310): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [319–327](06_Reporte_Ventas_Dueno.cs#L319): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [328–334](06_Reporte_Ventas_Dueno.cs#L328): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [335–344](06_Reporte_Ventas_Dueno.cs#L335): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="06-reporte-ventas-dueno-l345"></a>

| Línea | Qué hace |
|---:|---|
| [345](06_Reporte_Ventas_Dueno.cs#L345) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [347](06_Reporte_Ventas_Dueno.cs#L347) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [350–387](06_Reporte_Ventas_Dueno.cs#L350): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [388–433](06_Reporte_Ventas_Dueno.cs#L388): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l358).

Líneas [434–481](06_Reporte_Ventas_Dueno.cs#L434): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [482–541](06_Reporte_Ventas_Dueno.cs#L482): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [542–560](06_Reporte_Ventas_Dueno.cs#L542): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

<a id="06-reporte-ventas-dueno-l561"></a>

| Línea | Qué hace |
|---:|---|
| [561](06_Reporte_Ventas_Dueno.cs#L561) | Define `reporteVentas` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [563](06_Reporte_Ventas_Dueno.cs#L563) | Guarda `Abrir_r("ventas.txt")` en `archivo`. |
| [564](06_Reporte_Ventas_Dueno.cs#L564) | Toma esta rama si `archivo == null` se cumple. |
| [566](06_Reporte_Ventas_Dueno.cs#L566) | Imprime `"Todavia no hay ventas registradas."`. |
| [567](06_Reporte_Ventas_Dueno.cs#L567) | Termina aquí la función. |
| [569](06_Reporte_Ventas_Dueno.cs#L569) | Guarda `""` en `linea`. |
| [570](06_Reporte_Ventas_Dueno.cs#L570) | Guarda `0` en `cantidadVentas`. |
| [571](06_Reporte_Ventas_Dueno.cs#L571) | Guarda `0` en `totalRecaudado`. |
| [572](06_Reporte_Ventas_Dueno.cs#L572) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [574](06_Reporte_Ventas_Dueno.cs#L574) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [576](06_Reporte_Ventas_Dueno.cs#L576) | Repite el bloque mientras `true` se cumple. |
| [578](06_Reporte_Ventas_Dueno.cs#L578) | Guarda `archivo?.ReadLine()` en `lineaLeida10`. |
| [579](06_Reporte_Ventas_Dueno.cs#L579) | Toma esta rama si `lineaLeida10 != null` se cumple. |
| [581](06_Reporte_Ventas_Dueno.cs#L581) | Guarda `lineaLeida10` en `linea`. |
| [583](06_Reporte_Ventas_Dueno.cs#L583) | Toma esta rama si `lineaLeida10 == null` se cumple. |
| [585](06_Reporte_Ventas_Dueno.cs#L585) | Sale del ciclo o de la alternativa actual. |
| [588](06_Reporte_Ventas_Dueno.cs#L588) | Toma esta rama si `linea.Length > 83` se cumple. |
| [590](06_Reporte_Ventas_Dueno.cs#L590) | Guarda `linea.Substring(83)` en `cantidad`. |
| [591](06_Reporte_Ventas_Dueno.cs#L591) | Guarda `double.Parse(cantidad)` en `total`. |
| [592](06_Reporte_Ventas_Dueno.cs#L592) | Añade al valor anterior de `totalRecaudado` la expresión `total`. |
| [593](06_Reporte_Ventas_Dueno.cs#L593) | Incrementa `cantidadVentas` en una unidad. |
| [596](06_Reporte_Ventas_Dueno.cs#L596) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [597](06_Reporte_Ventas_Dueno.cs#L597) | Imprime `"\n========== REPORTE GENERAL ==========="`. |
| [598](06_Reporte_Ventas_Dueno.cs#L598) | Imprime `$"Cantidad de ventas: {cantidadVentas}"`. |
| [599](06_Reporte_Ventas_Dueno.cs#L599) | Imprime `$"Total vendido (ITBIS incluido): RD$ {totalRecaudado:F2}"`. |

Líneas [602–611](06_Reporte_Ventas_Dueno.cs#L602): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="06-reporte-ventas-dueno-l612"></a>

| Línea | Qué hace |
|---:|---|
| [612](06_Reporte_Ventas_Dueno.cs#L612) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [613–622](06_Reporte_Ventas_Dueno.cs#L613): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="06-reporte-ventas-dueno-l623"></a>

| Línea | Qué hace |
|---:|---|
| [623](06_Reporte_Ventas_Dueno.cs#L623) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [625](06_Reporte_Ventas_Dueno.cs#L625) | Intenta la operación que puede fallar. |
| [626](06_Reporte_Ventas_Dueno.cs#L626) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="06-reporte-ventas-dueno-l628"></a>

| Línea | Qué hace |
|---:|---|
| [628](06_Reporte_Ventas_Dueno.cs#L628) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [630](06_Reporte_Ventas_Dueno.cs#L630) | Intenta la operación que puede fallar. |
| [631](06_Reporte_Ventas_Dueno.cs#L631) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="06-reporte-ventas-dueno-l633"></a>

| Línea | Qué hace |
|---:|---|
| [633](06_Reporte_Ventas_Dueno.cs#L633) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [635](06_Reporte_Ventas_Dueno.cs#L635) | Intenta la operación que puede fallar. |
| [636](06_Reporte_Ventas_Dueno.cs#L636) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
