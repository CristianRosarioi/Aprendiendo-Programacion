# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [AccMashEtapa6_EditarPedido.cs](AccMashEtapa6_EditarPedido.cs)

por otros antes de finalizar la venta, sin cerrar el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/AccMashEtapa6_EditarPedido.cpp).

**Prueba:** comparación con C++. Entrada: `no-registrado ↵ prueba ↵ no-registrado ↵ prueba ↵ no-registrado ↵ prueba`.

Líneas [1–14](AccMashEtapa6_EditarPedido.cs#L1): `// por otros antes de finalizar la venta, sin cerrar el programa.`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 1](../../AccMashEtapa6.cs#L1); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="accmashetapa6-editarpedido-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](AccMashEtapa6_EditarPedido.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](AccMashEtapa6_EditarPedido.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](AccMashEtapa6_EditarPedido.cs#L18) | Guarda `0` en `opcion`. |
| [19](AccMashEtapa6_EditarPedido.cs#L19) | Guarda `0` en `cantidad`. |
| [21](AccMashEtapa6_EditarPedido.cs#L21) | Guarda `""` en `nombreCliente`. |
| [22](AccMashEtapa6_EditarPedido.cs#L22) | Guarda `""` en `telefonoCliente`. |
| [24](AccMashEtapa6_EditarPedido.cs#L24) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [26](AccMashEtapa6_EditarPedido.cs#L26) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [28](AccMashEtapa6_EditarPedido.cs#L28) | Termina aquí la función y devuelve `0`. |
| [31](AccMashEtapa6_EditarPedido.cs#L31) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [33](AccMashEtapa6_EditarPedido.cs#L33) | Termina aquí la función y devuelve `0`. |
| [35](AccMashEtapa6_EditarPedido.cs#L35) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [37](AccMashEtapa6_EditarPedido.cs#L37) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [38](AccMashEtapa6_EditarPedido.cs#L38) | Imprime `$"Perfil: {perfilActivo}"`. |
| [39](AccMashEtapa6_EditarPedido.cs#L39) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [41](AccMashEtapa6_EditarPedido.cs#L41) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [42](AccMashEtapa6_EditarPedido.cs#L42) | Muestra sin cambiar de línea `$"\nSeleccione una opcion (0-{totalProductos + 1}): "`. |
| [43](AccMashEtapa6_EditarPedido.cs#L43) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [45](AccMashEtapa6_EditarPedido.cs#L45) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > totalProductos + 1)` se cumple. |
| [47](AccMashEtapa6_EditarPedido.cs#L47) | Muestra sin cambiar de línea `$"Opcion invalida. Seleccione del 0 al {totalProductos + 1}: "`. |
| [48](AccMashEtapa6_EditarPedido.cs#L48) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [51](AccMashEtapa6_EditarPedido.cs#L51) | Toma esta rama si `opcion == totalProductos + 1` se cumple. |
| [53](AccMashEtapa6_EditarPedido.cs#L53) | Ejecuta `editarPedido(cantidades)` con los valores disponibles en este punto. |
| [55](AccMashEtapa6_EditarPedido.cs#L55) | Toma esta rama si `if (opcion != 0)` se cumple. |
| [57](AccMashEtapa6_EditarPedido.cs#L57) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [58](AccMashEtapa6_EditarPedido.cs#L58) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [59](AccMashEtapa6_EditarPedido.cs#L59) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [60](AccMashEtapa6_EditarPedido.cs#L60) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [62](AccMashEtapa6_EditarPedido.cs#L62) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [64](AccMashEtapa6_EditarPedido.cs#L64) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [65](AccMashEtapa6_EditarPedido.cs#L65) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [68](AccMashEtapa6_EditarPedido.cs#L68) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [69](AccMashEtapa6_EditarPedido.cs#L69) | Imprime `"\nProducto agregado a su pedido."`. |
| [70](AccMashEtapa6_EditarPedido.cs#L70) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [73](AccMashEtapa6_EditarPedido.cs#L73) | Repite el bloque mientras `opcion != 0` se cumple. |
| [75](AccMashEtapa6_EditarPedido.cs#L75) | Guarda `0` en `totalUnidades`. |
| [76](AccMashEtapa6_EditarPedido.cs#L76) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [78](AccMashEtapa6_EditarPedido.cs#L78) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [80](AccMashEtapa6_EditarPedido.cs#L80) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [82](AccMashEtapa6_EditarPedido.cs#L82) | Imprime `"\nNo se realizo ninguna compra."`. |
| [83](AccMashEtapa6_EditarPedido.cs#L83) | Termina aquí la función y devuelve `0`. |
| [86](AccMashEtapa6_EditarPedido.cs#L86) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [87](AccMashEtapa6_EditarPedido.cs#L87) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [88](AccMashEtapa6_EditarPedido.cs#L88) | Lee una línea completa para `nombreCliente`. |
| [89](AccMashEtapa6_EditarPedido.cs#L89) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [90](AccMashEtapa6_EditarPedido.cs#L90) | Lee una línea completa para `telefonoCliente`. |
| [92](AccMashEtapa6_EditarPedido.cs#L92) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [93](AccMashEtapa6_EditarPedido.cs#L93) | Guarda `obtenerFecha()` en `fecha`. |
| [95](AccMashEtapa6_EditarPedido.cs#L95) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [97](AccMashEtapa6_EditarPedido.cs#L97) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [99](AccMashEtapa6_EditarPedido.cs#L99) | Termina aquí la función y devuelve `0`. |
| [102](AccMashEtapa6_EditarPedido.cs#L102) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [104](AccMashEtapa6_EditarPedido.cs#L104) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [106](AccMashEtapa6_EditarPedido.cs#L106) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [107](AccMashEtapa6_EditarPedido.cs#L107) | Termina aquí la función y devuelve `0`. |

Líneas [110–181](AccMashEtapa6_EditarPedido.cs#L110): `static bool validarUsuario()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 105](../../AccMashEtapa6.cs#L105); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l105).

Líneas [182–262](AccMashEtapa6_EditarPedido.cs#L182): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [263–270](AccMashEtapa6_EditarPedido.cs#L263): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l258).

<a id="accmashetapa6-editarpedido-l271"></a>

| Línea | Qué hace |
|---:|---|
| [271](AccMashEtapa6_EditarPedido.cs#L271) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [273](AccMashEtapa6_EditarPedido.cs#L273) | Imprime `"\n                      MENU DE PERFUMES\n"`. |
| [274](AccMashEtapa6_EditarPedido.cs#L274) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [275](AccMashEtapa6_EditarPedido.cs#L275) | Imprime `$"\| {"Opcion",-6} \| {"Perfume",-40} \| {"Precio RD$",10} \|"`. |
| [276](AccMashEtapa6_EditarPedido.cs#L276) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [277](AccMashEtapa6_EditarPedido.cs#L277) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i <= totalProductos; i++`. |
| [279](AccMashEtapa6_EditarPedido.cs#L279) | Imprime `$"\| {i,-6} \| {obtenerPerfume(i),-40} \| {obtenerPrecio(i),10:F2} \|"`. |
| [281](AccMashEtapa6_EditarPedido.cs#L281) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [282](AccMashEtapa6_EditarPedido.cs#L282) | Imprime `$"{totalProductos + 1}. Ver o editar pedido actual"`. |
| [283](AccMashEtapa6_EditarPedido.cs#L283) | Imprime `"0. Finalizar compra"`. |

<a id="accmashetapa6-editarpedido-l286"></a>

| Línea | Qué hace |
|---:|---|
| [286](AccMashEtapa6_EditarPedido.cs#L286) | Define `editarPedido` con los parámetros `int[] cantidades`. El cuerpo se ejecuta al invocarla. |
| [288](AccMashEtapa6_EditarPedido.cs#L288) | Guarda `0` en `producto`. |
| [289](AccMashEtapa6_EditarPedido.cs#L289) | Guarda `0` en `accion`. |
| [290](AccMashEtapa6_EditarPedido.cs#L290) | Guarda `0` en `nuevaCantidad`. |
| [291](AccMashEtapa6_EditarPedido.cs#L291) | Guarda `0` en `nuevoProducto`. |
| [292](AccMashEtapa6_EditarPedido.cs#L292) | Guarda `0` en `totalUnidades`. |
| [293](AccMashEtapa6_EditarPedido.cs#L293) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [295](AccMashEtapa6_EditarPedido.cs#L295) | Guarda `0` en `totalUnidades`. |
| [296](AccMashEtapa6_EditarPedido.cs#L296) | Imprime `"\n================ PEDIDO ACTUAL ================"`. |
| [298](AccMashEtapa6_EditarPedido.cs#L298) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [300](AccMashEtapa6_EditarPedido.cs#L300) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [302](AccMashEtapa6_EditarPedido.cs#L302) | Imprime `$"{i + 1}. {obtenerPerfume(i + 1)} \| Cantidad: {cantidades[i]} \| Importe: RD$ {cantidades[i] * obtenerPre…`. |
| [303](AccMashEtapa6_EditarPedido.cs#L303) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [306](AccMashEtapa6_EditarPedido.cs#L306) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [308](AccMashEtapa6_EditarPedido.cs#L308) | Imprime `"No hay productos en el pedido."`. |
| [309](AccMashEtapa6_EditarPedido.cs#L309) | Termina aquí la función. |
| [311](AccMashEtapa6_EditarPedido.cs#L311) | Muestra sin cambiar de línea `"\nSeleccione el numero del perfume a corregir (0 para volver): "`. |
| [312](AccMashEtapa6_EditarPedido.cs#L312) | Lee el siguiente dato y lo convierte a número para `producto`. |
| [314](AccMashEtapa6_EditarPedido.cs#L314) | Repite el bloque mientras `((producto < 0) \|\| (producto > totalProductos)) \|\| ((producto != 0) && (cantidades[producto - 1] == 0))` se cumple. |
| [316](AccMashEtapa6_EditarPedido.cs#L316) | Muestra sin cambiar de línea `"Opcion invalida. Seleccione un perfume del pedido: "`. |
| [317](AccMashEtapa6_EditarPedido.cs#L317) | Lee el siguiente dato y lo convierte a número para `producto`. |
| [319](AccMashEtapa6_EditarPedido.cs#L319) | Toma esta rama si `producto != 0` se cumple. |
| [321](AccMashEtapa6_EditarPedido.cs#L321) | Imprime `"\n1. Cambiar cantidad"`. |
| [322](AccMashEtapa6_EditarPedido.cs#L322) | Imprime `"2. Quitar perfume del pedido"`. |
| [323](AccMashEtapa6_EditarPedido.cs#L323) | Imprime `"3. Cambiar por otro perfume"`. |
| [324](AccMashEtapa6_EditarPedido.cs#L324) | Imprime `"0. Volver al pedido"`. |
| [325](AccMashEtapa6_EditarPedido.cs#L325) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [326](AccMashEtapa6_EditarPedido.cs#L326) | Lee el siguiente dato y lo convierte a número para `accion`. |
| [327](AccMashEtapa6_EditarPedido.cs#L327) | Repite el bloque mientras `(accion < 0) \|\| (accion > 3)` se cumple. |
| [329](AccMashEtapa6_EditarPedido.cs#L329) | Muestra sin cambiar de línea `"Opcion invalida. Seleccione del 0 al 3: "`. |
| [330](AccMashEtapa6_EditarPedido.cs#L330) | Lee el siguiente dato y lo convierte a número para `accion`. |
| [332](AccMashEtapa6_EditarPedido.cs#L332) | Toma esta rama si `accion == 1` se cumple. |
| [334](AccMashEtapa6_EditarPedido.cs#L334) | Muestra sin cambiar de línea `"Introduzca la nueva cantidad (0 para quitarlo): "`. |
| [335](AccMashEtapa6_EditarPedido.cs#L335) | Lee el siguiente dato y lo convierte a número para `nuevaCantidad`. |
| [336](AccMashEtapa6_EditarPedido.cs#L336) | Repite el bloque mientras `nuevaCantidad < 0` se cumple. |
| [338](AccMashEtapa6_EditarPedido.cs#L338) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca 0 o mas: "`. |
| [339](AccMashEtapa6_EditarPedido.cs#L339) | Lee el siguiente dato y lo convierte a número para `nuevaCantidad`. |
| [342](AccMashEtapa6_EditarPedido.cs#L342) | Guarda `nuevaCantidad` en `1]`. |
| [343](AccMashEtapa6_EditarPedido.cs#L343) | Imprime `"Cantidad actualizada."`. |
| [345](AccMashEtapa6_EditarPedido.cs#L345) | Toma esta rama si `if (accion == 2)` se cumple. |
| [348](AccMashEtapa6_EditarPedido.cs#L348) | Guarda `0` en `1]`. |
| [349](AccMashEtapa6_EditarPedido.cs#L349) | Imprime `"Perfume quitado del pedido."`. |
| [351](AccMashEtapa6_EditarPedido.cs#L351) | Toma esta rama si `if (accion == 3)` se cumple. |
| [353](AccMashEtapa6_EditarPedido.cs#L353) | Imprime `"\nSeleccione el perfume correcto:"`. |
| [354](AccMashEtapa6_EditarPedido.cs#L354) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i <= totalProductos; i++`. |
| [356](AccMashEtapa6_EditarPedido.cs#L356) | Imprime `$"{i}. {obtenerPerfume(i)} \| RD$ {obtenerPrecio(i):F2}"`. |
| [358](AccMashEtapa6_EditarPedido.cs#L358) | Muestra sin cambiar de línea `"Nuevo perfume: "`. |
| [359](AccMashEtapa6_EditarPedido.cs#L359) | Lee el siguiente dato y lo convierte a número para `nuevoProducto`. |
| [360](AccMashEtapa6_EditarPedido.cs#L360) | Repite el bloque mientras `((nuevoProducto < 1) \|\| (nuevoProducto > totalProductos)) \|\| (nuevoProducto == producto)` se cumple. |
| [362](AccMashEtapa6_EditarPedido.cs#L362) | Muestra sin cambiar de línea `"Seleccione otro perfume valido: "`. |
| [363](AccMashEtapa6_EditarPedido.cs#L363) | Lee el siguiente dato y lo convierte a número para `nuevoProducto`. |
| [366](AccMashEtapa6_EditarPedido.cs#L366) | Añade al valor anterior de `1]` la expresión `cantidades[producto - 1]`. |
| [367](AccMashEtapa6_EditarPedido.cs#L367) | Guarda `0` en `1]`. |
| [368](AccMashEtapa6_EditarPedido.cs#L368) | Imprime `"Perfume cambiado correctamente."`. |
| [372](AccMashEtapa6_EditarPedido.cs#L372) | Repite el bloque mientras `producto != 0` se cumple. |

Líneas [375–383](AccMashEtapa6_EditarPedido.cs#L375): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [384–392](AccMashEtapa6_EditarPedido.cs#L384): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [393–399](AccMashEtapa6_EditarPedido.cs#L393): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [400–409](AccMashEtapa6_EditarPedido.cs#L400): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="accmashetapa6-editarpedido-l410"></a>

| Línea | Qué hace |
|---:|---|
| [410](AccMashEtapa6_EditarPedido.cs#L410) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [412](AccMashEtapa6_EditarPedido.cs#L412) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [415–452](AccMashEtapa6_EditarPedido.cs#L415): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [453–498](AccMashEtapa6_EditarPedido.cs#L453): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l358).

Líneas [499–546](AccMashEtapa6_EditarPedido.cs#L499): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [547–606](AccMashEtapa6_EditarPedido.cs#L547): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [607–625](AccMashEtapa6_EditarPedido.cs#L607): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l512).

Líneas [626–635](AccMashEtapa6_EditarPedido.cs#L626): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="accmashetapa6-editarpedido-l636"></a>

| Línea | Qué hace |
|---:|---|
| [636](AccMashEtapa6_EditarPedido.cs#L636) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [637–646](AccMashEtapa6_EditarPedido.cs#L637): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="accmashetapa6-editarpedido-l647"></a>

| Línea | Qué hace |
|---:|---|
| [647](AccMashEtapa6_EditarPedido.cs#L647) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [649](AccMashEtapa6_EditarPedido.cs#L649) | Intenta la operación que puede fallar. |
| [650](AccMashEtapa6_EditarPedido.cs#L650) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="accmashetapa6-editarpedido-l652"></a>

| Línea | Qué hace |
|---:|---|
| [652](AccMashEtapa6_EditarPedido.cs#L652) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [654](AccMashEtapa6_EditarPedido.cs#L654) | Intenta la operación que puede fallar. |
| [655](AccMashEtapa6_EditarPedido.cs#L655) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="accmashetapa6-editarpedido-l657"></a>

| Línea | Qué hace |
|---:|---|
| [657](AccMashEtapa6_EditarPedido.cs#L657) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [659](AccMashEtapa6_EditarPedido.cs#L659) | Intenta la operación que puede fallar. |
| [660](AccMashEtapa6_EditarPedido.cs#L660) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
