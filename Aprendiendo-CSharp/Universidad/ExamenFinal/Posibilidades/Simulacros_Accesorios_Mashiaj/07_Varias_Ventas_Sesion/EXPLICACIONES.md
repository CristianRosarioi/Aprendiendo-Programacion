# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [07_Varias_Ventas_Sesion.cs](07_Varias_Ventas_Sesion.cs)

POSIBILIDAD 07: Registrar varias ventas en un solo inicio de sesion Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Al terminar la factura se pregunta si desea otra venta; cada compra recibe un numero nuevo.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/07_Varias_Ventas_Sesion/07_Varias_Ventas_Sesion.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000 ↵ S ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000 ↵ N`.

Líneas [1–14](07_Varias_Ventas_Sesion.cs#L1): `// POSIBILIDAD 07: Registrar varias ventas en un solo inicio de sesion Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Al terminar la factura se pregunta si desea otra venta; cada compra recibe un numero nuevo.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 1](../../../AccMashEtapa6.cs#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="07-varias-ventas-sesion-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](07_Varias_Ventas_Sesion.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](07_Varias_Ventas_Sesion.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](07_Varias_Ventas_Sesion.cs#L18) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [20](07_Varias_Ventas_Sesion.cs#L20) | Termina aquí la función y devuelve `0`. |
| [22](07_Varias_Ventas_Sesion.cs#L22) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [24](07_Varias_Ventas_Sesion.cs#L24) | Termina aquí la función y devuelve `0`. |
| [26](07_Varias_Ventas_Sesion.cs#L26) | Guarda `'\0'` en `continuar`. |
| [27](07_Varias_Ventas_Sesion.cs#L27) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [29](07_Varias_Ventas_Sesion.cs#L29) | Ejecuta `realizarUnaVenta()` con los valores disponibles en este punto. |
| [30](07_Varias_Ventas_Sesion.cs#L30) | Muestra sin cambiar de línea `"\nDesea realizar otra venta? (S/N): "`. |
| [31](07_Varias_Ventas_Sesion.cs#L31) | Guarda `LeerLetra()` en `continuar`. |
| [32](07_Varias_Ventas_Sesion.cs#L32) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [34](07_Varias_Ventas_Sesion.cs#L34) | Repite el bloque mientras `(continuar == 'S') \|\| (continuar == 's')` se cumple. |
| [35](07_Varias_Ventas_Sesion.cs#L35) | Imprime `"\nSesion finalizada."`. |
| [36](07_Varias_Ventas_Sesion.cs#L36) | Termina aquí la función y devuelve `0`. |

<a id="07-varias-ventas-sesion-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](07_Varias_Ventas_Sesion.cs#L39) | Define `realizarUnaVenta` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [41](07_Varias_Ventas_Sesion.cs#L41) | Guarda `0` en `opcion`. |
| [42](07_Varias_Ventas_Sesion.cs#L42) | Guarda `0` en `cantidad`. |
| [44](07_Varias_Ventas_Sesion.cs#L44) | Guarda `""` en `nombreCliente`. |
| [45](07_Varias_Ventas_Sesion.cs#L45) | Guarda `""` en `telefonoCliente`. |
| [47](07_Varias_Ventas_Sesion.cs#L47) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [48](07_Varias_Ventas_Sesion.cs#L48) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [50](07_Varias_Ventas_Sesion.cs#L50) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [51](07_Varias_Ventas_Sesion.cs#L51) | Imprime `$"Perfil: {perfilActivo}"`. |
| [52](07_Varias_Ventas_Sesion.cs#L52) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [54](07_Varias_Ventas_Sesion.cs#L54) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [55](07_Varias_Ventas_Sesion.cs#L55) | Muestra sin cambiar de línea `$"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [56](07_Varias_Ventas_Sesion.cs#L56) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [58](07_Varias_Ventas_Sesion.cs#L58) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > totalProductos)` se cumple. |
| [60](07_Varias_Ventas_Sesion.cs#L60) | Muestra sin cambiar de línea `$"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [61](07_Varias_Ventas_Sesion.cs#L61) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [63](07_Varias_Ventas_Sesion.cs#L63) | Toma esta rama si `opcion != 0` se cumple. |
| [65](07_Varias_Ventas_Sesion.cs#L65) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [66](07_Varias_Ventas_Sesion.cs#L66) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [67](07_Varias_Ventas_Sesion.cs#L67) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [68](07_Varias_Ventas_Sesion.cs#L68) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [70](07_Varias_Ventas_Sesion.cs#L70) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [72](07_Varias_Ventas_Sesion.cs#L72) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [73](07_Varias_Ventas_Sesion.cs#L73) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [76](07_Varias_Ventas_Sesion.cs#L76) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [77](07_Varias_Ventas_Sesion.cs#L77) | Imprime `"\nProducto agregado a su pedido."`. |
| [78](07_Varias_Ventas_Sesion.cs#L78) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [81](07_Varias_Ventas_Sesion.cs#L81) | Repite el bloque mientras `opcion != 0` se cumple. |
| [83](07_Varias_Ventas_Sesion.cs#L83) | Guarda `0` en `totalUnidades`. |
| [84](07_Varias_Ventas_Sesion.cs#L84) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [86](07_Varias_Ventas_Sesion.cs#L86) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [88](07_Varias_Ventas_Sesion.cs#L88) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [90](07_Varias_Ventas_Sesion.cs#L90) | Imprime `"\nNo se realizo ninguna compra."`. |
| [91](07_Varias_Ventas_Sesion.cs#L91) | Termina aquí la función y devuelve `0`. |
| [94](07_Varias_Ventas_Sesion.cs#L94) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [95](07_Varias_Ventas_Sesion.cs#L95) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [96](07_Varias_Ventas_Sesion.cs#L96) | Lee una línea completa para `nombreCliente`. |
| [97](07_Varias_Ventas_Sesion.cs#L97) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [98](07_Varias_Ventas_Sesion.cs#L98) | Lee una línea completa para `telefonoCliente`. |
| [100](07_Varias_Ventas_Sesion.cs#L100) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [101](07_Varias_Ventas_Sesion.cs#L101) | Guarda `obtenerFecha()` en `fecha`. |
| [103](07_Varias_Ventas_Sesion.cs#L103) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [105](07_Varias_Ventas_Sesion.cs#L105) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [107](07_Varias_Ventas_Sesion.cs#L107) | Termina aquí la función y devuelve `0`. |
| [110](07_Varias_Ventas_Sesion.cs#L110) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [112](07_Varias_Ventas_Sesion.cs#L112) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [114](07_Varias_Ventas_Sesion.cs#L114) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [115](07_Varias_Ventas_Sesion.cs#L115) | Termina aquí la función y devuelve `0`. |

Líneas [118–189](07_Varias_Ventas_Sesion.cs#L118): `static bool validarUsuario()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 105](../../../AccMashEtapa6.cs#L105); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l105).

Líneas [190–270](07_Varias_Ventas_Sesion.cs#L190): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../../../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [271–278](07_Varias_Ventas_Sesion.cs#L271): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [279–292](07_Varias_Ventas_Sesion.cs#L279): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [293–301](07_Varias_Ventas_Sesion.cs#L293): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [302–310](07_Varias_Ventas_Sesion.cs#L302): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [311–317](07_Varias_Ventas_Sesion.cs#L311): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [318–327](07_Varias_Ventas_Sesion.cs#L318): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="07-varias-ventas-sesion-l328"></a>

| Línea | Qué hace |
|---:|---|
| [328](07_Varias_Ventas_Sesion.cs#L328) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [330](07_Varias_Ventas_Sesion.cs#L330) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [333–370](07_Varias_Ventas_Sesion.cs#L333): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [371–416](07_Varias_Ventas_Sesion.cs#L371): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l358).

Líneas [417–464](07_Varias_Ventas_Sesion.cs#L417): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [465–524](07_Varias_Ventas_Sesion.cs#L465): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [525–543](07_Varias_Ventas_Sesion.cs#L525): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

Líneas [544–553](07_Varias_Ventas_Sesion.cs#L544): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="07-varias-ventas-sesion-l554"></a>

| Línea | Qué hace |
|---:|---|
| [554](07_Varias_Ventas_Sesion.cs#L554) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [556](07_Varias_Ventas_Sesion.cs#L556) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [557](07_Varias_Ventas_Sesion.cs#L557) | Termina aquí la función y devuelve `(char)Console.Read()`. |

<a id="07-varias-ventas-sesion-l559"></a>

| Línea | Qué hace |
|---:|---|
| [559](07_Varias_Ventas_Sesion.cs#L559) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [560–569](07_Varias_Ventas_Sesion.cs#L560): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="07-varias-ventas-sesion-l570"></a>

| Línea | Qué hace |
|---:|---|
| [570](07_Varias_Ventas_Sesion.cs#L570) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [572](07_Varias_Ventas_Sesion.cs#L572) | Intenta la operación que puede fallar. |
| [573](07_Varias_Ventas_Sesion.cs#L573) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="07-varias-ventas-sesion-l575"></a>

| Línea | Qué hace |
|---:|---|
| [575](07_Varias_Ventas_Sesion.cs#L575) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [577](07_Varias_Ventas_Sesion.cs#L577) | Intenta la operación que puede fallar. |
| [578](07_Varias_Ventas_Sesion.cs#L578) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="07-varias-ventas-sesion-l580"></a>

| Línea | Qué hace |
|---:|---|
| [580](07_Varias_Ventas_Sesion.cs#L580) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [582](07_Varias_Ventas_Sesion.cs#L582) | Intenta la operación que puede fallar. |
| [583](07_Varias_Ventas_Sesion.cs#L583) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
