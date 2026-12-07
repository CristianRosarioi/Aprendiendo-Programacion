# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [04_Editar_Productos_Dueno.cs](04_Editar_Productos_Dueno.cs)

POSIBILIDAD 04: Administrar catalogo: agregar, cambiar precio, eliminar Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Solo el Dueno puede cambiar menu.txt. No controla unidades de stock, solo nombres y precios.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/04_Editar_Productos_Dueno/04_Editar_Productos_Dueno.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2 2 1 90 0 0`.

Líneas [1–14](04_Editar_Productos_Dueno.cs#L1): `// POSIBILIDAD 04: Administrar catalogo: agregar, cambiar precio, eliminar Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Solo el Dueno puede cambiar menu.txt. No controla unidades de stock, solo nombres y precios.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 1](../../../AccMashEtapa6.cs#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="04-editar-productos-dueno-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](04_Editar_Productos_Dueno.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](04_Editar_Productos_Dueno.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](04_Editar_Productos_Dueno.cs#L18) | Guarda `0` en `opcion`. |
| [19](04_Editar_Productos_Dueno.cs#L19) | Guarda `0` en `cantidad`. |
| [21](04_Editar_Productos_Dueno.cs#L21) | Guarda `""` en `nombreCliente`. |
| [22](04_Editar_Productos_Dueno.cs#L22) | Guarda `""` en `telefonoCliente`. |
| [24](04_Editar_Productos_Dueno.cs#L24) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [26](04_Editar_Productos_Dueno.cs#L26) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [28](04_Editar_Productos_Dueno.cs#L28) | Termina aquí la función y devuelve `0`. |
| [31](04_Editar_Productos_Dueno.cs#L31) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [33](04_Editar_Productos_Dueno.cs#L33) | Termina aquí la función y devuelve `0`. |
| [35](04_Editar_Productos_Dueno.cs#L35) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [37](04_Editar_Productos_Dueno.cs#L37) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [38](04_Editar_Productos_Dueno.cs#L38) | Imprime `$"Perfil: {perfilActivo}"`. |
| [40](04_Editar_Productos_Dueno.cs#L40) | Guarda `0` en `accionInicio`. |
| [41](04_Editar_Productos_Dueno.cs#L41) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [43](04_Editar_Productos_Dueno.cs#L43) | Imprime `"\n1. Realizar una venta"`. |
| [44](04_Editar_Productos_Dueno.cs#L44) | Imprime `"2. Agregar, cambiar o eliminar productos (solo Dueno)"`. |
| [45](04_Editar_Productos_Dueno.cs#L45) | Imprime `"0. Salir"`. |
| [46](04_Editar_Productos_Dueno.cs#L46) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [47](04_Editar_Productos_Dueno.cs#L47) | Lee el siguiente dato y lo convierte a número para `accionInicio`. |
| [48](04_Editar_Productos_Dueno.cs#L48) | Toma esta rama si `accionInicio == 0` se cumple. |
| [50](04_Editar_Productos_Dueno.cs#L50) | Termina aquí la función y devuelve `0`. |
| [52](04_Editar_Productos_Dueno.cs#L52) | Toma esta rama si `accionInicio == 2` se cumple. |
| [54](04_Editar_Productos_Dueno.cs#L54) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [56](04_Editar_Productos_Dueno.cs#L56) | Ejecuta `administrarProductos()` con los valores disponibles en este punto. |
| [58](04_Editar_Productos_Dueno.cs#L58) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [60](04_Editar_Productos_Dueno.cs#L60) | Imprime `"Acceso denegado: solo el Dueno modifica productos."`. |
| [63](04_Editar_Productos_Dueno.cs#L63) | Toma esta rama si `if (accionInicio != 1)` se cumple. |
| [65](04_Editar_Productos_Dueno.cs#L65) | Imprime `"Opcion invalida."`. |
| [68](04_Editar_Productos_Dueno.cs#L68) | Repite el bloque mientras `accionInicio != 1` se cumple. |
| [69](04_Editar_Productos_Dueno.cs#L69) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [71](04_Editar_Productos_Dueno.cs#L71) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [72](04_Editar_Productos_Dueno.cs#L72) | Muestra sin cambiar de línea `$"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [73](04_Editar_Productos_Dueno.cs#L73) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [75](04_Editar_Productos_Dueno.cs#L75) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > totalProductos)` se cumple. |
| [77](04_Editar_Productos_Dueno.cs#L77) | Muestra sin cambiar de línea `$"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [78](04_Editar_Productos_Dueno.cs#L78) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [80](04_Editar_Productos_Dueno.cs#L80) | Toma esta rama si `opcion != 0` se cumple. |
| [82](04_Editar_Productos_Dueno.cs#L82) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [83](04_Editar_Productos_Dueno.cs#L83) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [84](04_Editar_Productos_Dueno.cs#L84) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [85](04_Editar_Productos_Dueno.cs#L85) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [87](04_Editar_Productos_Dueno.cs#L87) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [89](04_Editar_Productos_Dueno.cs#L89) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [90](04_Editar_Productos_Dueno.cs#L90) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [93](04_Editar_Productos_Dueno.cs#L93) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [94](04_Editar_Productos_Dueno.cs#L94) | Imprime `"\nProducto agregado a su pedido."`. |
| [95](04_Editar_Productos_Dueno.cs#L95) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [98](04_Editar_Productos_Dueno.cs#L98) | Repite el bloque mientras `opcion != 0` se cumple. |
| [100](04_Editar_Productos_Dueno.cs#L100) | Guarda `0` en `totalUnidades`. |
| [101](04_Editar_Productos_Dueno.cs#L101) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [103](04_Editar_Productos_Dueno.cs#L103) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [105](04_Editar_Productos_Dueno.cs#L105) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [107](04_Editar_Productos_Dueno.cs#L107) | Imprime `"\nNo se realizo ninguna compra."`. |
| [108](04_Editar_Productos_Dueno.cs#L108) | Termina aquí la función y devuelve `0`. |
| [111](04_Editar_Productos_Dueno.cs#L111) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [112](04_Editar_Productos_Dueno.cs#L112) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [113](04_Editar_Productos_Dueno.cs#L113) | Lee una línea completa para `nombreCliente`. |
| [114](04_Editar_Productos_Dueno.cs#L114) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [115](04_Editar_Productos_Dueno.cs#L115) | Lee una línea completa para `telefonoCliente`. |
| [117](04_Editar_Productos_Dueno.cs#L117) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [118](04_Editar_Productos_Dueno.cs#L118) | Guarda `obtenerFecha()` en `fecha`. |
| [120](04_Editar_Productos_Dueno.cs#L120) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [122](04_Editar_Productos_Dueno.cs#L122) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [124](04_Editar_Productos_Dueno.cs#L124) | Termina aquí la función y devuelve `0`. |
| [127](04_Editar_Productos_Dueno.cs#L127) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [129](04_Editar_Productos_Dueno.cs#L129) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [131](04_Editar_Productos_Dueno.cs#L131) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [132](04_Editar_Productos_Dueno.cs#L132) | Termina aquí la función y devuelve `0`. |

Líneas [135–206](04_Editar_Productos_Dueno.cs#L135): `static bool validarUsuario()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 105](../../../AccMashEtapa6.cs#L105); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l105).

Líneas [207–287](04_Editar_Productos_Dueno.cs#L207): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../../../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [288–295](04_Editar_Productos_Dueno.cs#L288): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [296–309](04_Editar_Productos_Dueno.cs#L296): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [310–318](04_Editar_Productos_Dueno.cs#L310): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [319–327](04_Editar_Productos_Dueno.cs#L319): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [328–334](04_Editar_Productos_Dueno.cs#L328): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [335–344](04_Editar_Productos_Dueno.cs#L335): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="04-editar-productos-dueno-l345"></a>

| Línea | Qué hace |
|---:|---|
| [345](04_Editar_Productos_Dueno.cs#L345) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [347](04_Editar_Productos_Dueno.cs#L347) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [350–387](04_Editar_Productos_Dueno.cs#L350): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [388–433](04_Editar_Productos_Dueno.cs#L388): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l358).

Líneas [434–481](04_Editar_Productos_Dueno.cs#L434): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [482–541](04_Editar_Productos_Dueno.cs#L482): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [542–560](04_Editar_Productos_Dueno.cs#L542): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

<a id="04-editar-productos-dueno-l561"></a>

| Línea | Qué hace |
|---:|---|
| [561](04_Editar_Productos_Dueno.cs#L561) | Define `guardarMenuArchivo` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [563](04_Editar_Productos_Dueno.cs#L563) | Guarda `Abrir_w("menu.txt")` en `archivo`. |
| [564](04_Editar_Productos_Dueno.cs#L564) | Toma esta rama si `archivo == null` se cumple. |
| [566](04_Editar_Productos_Dueno.cs#L566) | Imprime `"Error al abrir menu.txt"`. |
| [567](04_Editar_Productos_Dueno.cs#L567) | Termina aquí la función y devuelve `false`. |
| [569](04_Editar_Productos_Dueno.cs#L569) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [571](04_Editar_Productos_Dueno.cs#L571) | Ejecuta `archivo!.Write($"{nombresPerfumes[i]}\n")` con los valores disponibles en este punto. |
| [572](04_Editar_Productos_Dueno.cs#L572) | Ejecuta `archivo!.Write($"{preciosPerfumes[i]:g6}\n")` con los valores disponibles en este punto. |
| [574](04_Editar_Productos_Dueno.cs#L574) | Guarda `archivo != null` en `guardado`. |
| [575](04_Editar_Productos_Dueno.cs#L575) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [576](04_Editar_Productos_Dueno.cs#L576) | Toma esta rama si `!(guardado)` se cumple. |
| [578](04_Editar_Productos_Dueno.cs#L578) | Imprime `"Error al guardar los productos."`. |
| [579](04_Editar_Productos_Dueno.cs#L579) | Termina aquí la función y devuelve `false`. |
| [581](04_Editar_Productos_Dueno.cs#L581) | Imprime `"Productos guardados en menu.txt"`. |
| [582](04_Editar_Productos_Dueno.cs#L582) | Termina aquí la función y devuelve `true`. |

<a id="04-editar-productos-dueno-l585"></a>

| Línea | Qué hace |
|---:|---|
| [585](04_Editar_Productos_Dueno.cs#L585) | Define `administrarProductos` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [587](04_Editar_Productos_Dueno.cs#L587) | Guarda `0` en `accion`. |
| [588](04_Editar_Productos_Dueno.cs#L588) | Guarda `0` en `opcion`. |
| [589](04_Editar_Productos_Dueno.cs#L589) | Guarda `0` en `precio`. |
| [590](04_Editar_Productos_Dueno.cs#L590) | Guarda `""` en `nombre`. |
| [591](04_Editar_Productos_Dueno.cs#L591) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [593](04_Editar_Productos_Dueno.cs#L593) | Imprime `"\n===== ADMINISTRAR PRODUCTOS ====="`. |
| [594](04_Editar_Productos_Dueno.cs#L594) | Imprime `"1. Agregar producto"`. |
| [595](04_Editar_Productos_Dueno.cs#L595) | Imprime `"2. Cambiar precio"`. |
| [596](04_Editar_Productos_Dueno.cs#L596) | Imprime `"3. Eliminar producto"`. |
| [597](04_Editar_Productos_Dueno.cs#L597) | Imprime `"4. Ver productos"`. |
| [598](04_Editar_Productos_Dueno.cs#L598) | Imprime `"0. Volver"`. |
| [599](04_Editar_Productos_Dueno.cs#L599) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [600](04_Editar_Productos_Dueno.cs#L600) | Lee el siguiente dato y lo convierte a número para `accion`. |
| [601](04_Editar_Productos_Dueno.cs#L601) | Toma esta rama si `accion == 1` se cumple. |
| [603](04_Editar_Productos_Dueno.cs#L603) | Toma esta rama si `totalProductos == MAX_PRODUCTOS` se cumple. |
| [605](04_Editar_Productos_Dueno.cs#L605) | Imprime `"Ya hay 20 productos. No se pueden agregar mas."`. |
| [607](04_Editar_Productos_Dueno.cs#L607) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [609](04_Editar_Productos_Dueno.cs#L609) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [610](04_Editar_Productos_Dueno.cs#L610) | Muestra sin cambiar de línea `"Nombre del nuevo perfume: "`. |
| [611](04_Editar_Productos_Dueno.cs#L611) | Lee una línea completa para `nombre`. |
| [612](04_Editar_Productos_Dueno.cs#L612) | Muestra sin cambiar de línea `"Precio: "`. |
| [613](04_Editar_Productos_Dueno.cs#L613) | Lee el siguiente dato y lo convierte a número para `precio`. |
| [614](04_Editar_Productos_Dueno.cs#L614) | Toma esta rama si `(nombre == "") \|\| (precio <= 0)` se cumple. |
| [616](04_Editar_Productos_Dueno.cs#L616) | Imprime `"Nombre o precio invalido."`. |
| [618](04_Editar_Productos_Dueno.cs#L618) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [620](04_Editar_Productos_Dueno.cs#L620) | Guarda `nombre` en `nombresPerfumes[totalProductos]`. |
| [621](04_Editar_Productos_Dueno.cs#L621) | Guarda `precio` en `preciosPerfumes[totalProductos]`. |
| [622](04_Editar_Productos_Dueno.cs#L622) | Incrementa `totalProductos` en una unidad. |
| [623](04_Editar_Productos_Dueno.cs#L623) | Ejecuta `guardarMenuArchivo()` con los valores disponibles en este punto. |
| [627](04_Editar_Productos_Dueno.cs#L627) | Toma esta rama si `if (accion == 2)` se cumple. |
| [629](04_Editar_Productos_Dueno.cs#L629) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [630](04_Editar_Productos_Dueno.cs#L630) | Muestra sin cambiar de línea `"Numero del perfume para cambiar precio: "`. |
| [631](04_Editar_Productos_Dueno.cs#L631) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [632](04_Editar_Productos_Dueno.cs#L632) | Toma esta rama si `(opcion < 1) \|\| (opcion > totalProductos)` se cumple. |
| [634](04_Editar_Productos_Dueno.cs#L634) | Imprime `"Producto invalido."`. |
| [636](04_Editar_Productos_Dueno.cs#L636) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [638](04_Editar_Productos_Dueno.cs#L638) | Muestra sin cambiar de línea `"Nuevo precio: "`. |
| [639](04_Editar_Productos_Dueno.cs#L639) | Lee el siguiente dato y lo convierte a número para `precio`. |
| [640](04_Editar_Productos_Dueno.cs#L640) | Toma esta rama si `precio <= 0` se cumple. |
| [642](04_Editar_Productos_Dueno.cs#L642) | Imprime `"El precio debe ser mayor que cero."`. |
| [644](04_Editar_Productos_Dueno.cs#L644) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [646](04_Editar_Productos_Dueno.cs#L646) | Guarda `precio` en `1]`. |
| [647](04_Editar_Productos_Dueno.cs#L647) | Ejecuta `guardarMenuArchivo()` con los valores disponibles en este punto. |
| [651](04_Editar_Productos_Dueno.cs#L651) | Toma esta rama si `if (accion == 3)` se cumple. |
| [653](04_Editar_Productos_Dueno.cs#L653) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [654](04_Editar_Productos_Dueno.cs#L654) | Toma esta rama si `totalProductos <= 1` se cumple. |
| [656](04_Editar_Productos_Dueno.cs#L656) | Imprime `"Debe quedar al menos un producto."`. |
| [658](04_Editar_Productos_Dueno.cs#L658) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [660](04_Editar_Productos_Dueno.cs#L660) | Muestra sin cambiar de línea `"Numero del perfume para eliminar: "`. |
| [661](04_Editar_Productos_Dueno.cs#L661) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [662](04_Editar_Productos_Dueno.cs#L662) | Toma esta rama si `(opcion < 1) \|\| (opcion > totalProductos)` se cumple. |
| [664](04_Editar_Productos_Dueno.cs#L664) | Imprime `"Producto invalido."`. |
| [666](04_Editar_Productos_Dueno.cs#L666) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [669](04_Editar_Productos_Dueno.cs#L669) | Controla el índice con inicialización, condición de continuación y actualización: `int i = opcion - 1; i < totalProductos - 1; i++`. |
| [671](04_Editar_Productos_Dueno.cs#L671) | Guarda `nombresPerfumes[i + 1]` en `nombresPerfumes[i]`. |
| [672](04_Editar_Productos_Dueno.cs#L672) | Guarda `preciosPerfumes[i + 1]` en `preciosPerfumes[i]`. |
| [674](04_Editar_Productos_Dueno.cs#L674) | Decrementa `totalProductos` en una unidad. |
| [675](04_Editar_Productos_Dueno.cs#L675) | Ejecuta `guardarMenuArchivo()` con los valores disponibles en este punto. |
| [679](04_Editar_Productos_Dueno.cs#L679) | Toma esta rama si `if (accion == 4)` se cumple. |
| [681](04_Editar_Productos_Dueno.cs#L681) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [683](04_Editar_Productos_Dueno.cs#L683) | Toma esta rama si `if (accion != 0)` se cumple. |
| [685](04_Editar_Productos_Dueno.cs#L685) | Imprime `"Opcion invalida."`. |
| [688](04_Editar_Productos_Dueno.cs#L688) | Repite el bloque mientras `accion != 0` se cumple. |

Líneas [691–700](04_Editar_Productos_Dueno.cs#L691): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="04-editar-productos-dueno-l701"></a>

| Línea | Qué hace |
|---:|---|
| [701](04_Editar_Productos_Dueno.cs#L701) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [702–711](04_Editar_Productos_Dueno.cs#L702): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="04-editar-productos-dueno-l712"></a>

| Línea | Qué hace |
|---:|---|
| [712](04_Editar_Productos_Dueno.cs#L712) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [714](04_Editar_Productos_Dueno.cs#L714) | Intenta la operación que puede fallar. |
| [715](04_Editar_Productos_Dueno.cs#L715) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="04-editar-productos-dueno-l717"></a>

| Línea | Qué hace |
|---:|---|
| [717](04_Editar_Productos_Dueno.cs#L717) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [719](04_Editar_Productos_Dueno.cs#L719) | Intenta la operación que puede fallar. |
| [720](04_Editar_Productos_Dueno.cs#L720) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="04-editar-productos-dueno-l722"></a>

| Línea | Qué hace |
|---:|---|
| [722](04_Editar_Productos_Dueno.cs#L722) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [724](04_Editar_Productos_Dueno.cs#L724) | Intenta la operación que puede fallar. |
| [725](04_Editar_Productos_Dueno.cs#L725) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
