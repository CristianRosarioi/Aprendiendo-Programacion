# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [18_Buscar_Productos_Nombre.cs](18_Buscar_Productos_Nombre.cs)

SIMULACRO 18 - BUSQUEDA DE PERFUMES. CAMBIO PRINCIPAL: Antes de vender permite buscar productos por nombre completo o parcial. Basado en Accesorios Mashiaj - Etapa 6.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/18_Buscar_Productos_Nombre/18_Buscar_Productos_Nombre.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 1 ↵ lAv ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000`.

Líneas [1–14](18_Buscar_Productos_Nombre.cs#L1): `// SIMULACRO 18 - BUSQUEDA DE PERFUMES. CAMBIO PRINCIPAL: Antes de vender permite buscar productos por nombre completo o parcial. Basado en Accesorios Mashiaj - Etapa 6.`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 1](../../../AccMashEtapa6.cs#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="18-buscar-productos-nombre-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](18_Buscar_Productos_Nombre.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](18_Buscar_Productos_Nombre.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](18_Buscar_Productos_Nombre.cs#L18) | Guarda `true` en `lecturaCorrecta`. |
| [19](18_Buscar_Productos_Nombre.cs#L19) | Guarda `0` en `opcion`. |
| [20](18_Buscar_Productos_Nombre.cs#L20) | Guarda `0` en `cantidad`. |
| [22](18_Buscar_Productos_Nombre.cs#L22) | Guarda `""` en `nombreCliente`. |
| [23](18_Buscar_Productos_Nombre.cs#L23) | Guarda `""` en `telefonoCliente`. |
| [25](18_Buscar_Productos_Nombre.cs#L25) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [27](18_Buscar_Productos_Nombre.cs#L27) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [29](18_Buscar_Productos_Nombre.cs#L29) | Termina aquí la función y devuelve `0`. |
| [32](18_Buscar_Productos_Nombre.cs#L32) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [34](18_Buscar_Productos_Nombre.cs#L34) | Termina aquí la función y devuelve `0`. |
| [36](18_Buscar_Productos_Nombre.cs#L36) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [38](18_Buscar_Productos_Nombre.cs#L38) | Guarda `0` en `buscar`. |
| [39](18_Buscar_Productos_Nombre.cs#L39) | Muestra sin cambiar de línea `"\nDesea buscar productos antes de vender? (1=Si, 2=No): "`. |
| [40](18_Buscar_Productos_Nombre.cs#L40) | Guarda `true` en `lecturaCorrecta`. |
| [41](18_Buscar_Productos_Nombre.cs#L41) | Intenta la operación que puede fallar. |
| [43](18_Buscar_Productos_Nombre.cs#L43) | Lee el siguiente dato y lo convierte a número para `buscar`. |
| [45](18_Buscar_Productos_Nombre.cs#L45) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [47](18_Buscar_Productos_Nombre.cs#L47) | Guarda `false` en `lecturaCorrecta`. |
| [49](18_Buscar_Productos_Nombre.cs#L49) | Repite el bloque mientras `(!lecturaCorrecta) \|\| ((buscar != 1) && (buscar != 2))` se cumple. |
| [51](18_Buscar_Productos_Nombre.cs#L51) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [52](18_Buscar_Productos_Nombre.cs#L52) | Muestra sin cambiar de línea `"Introduzca 1 o 2: "`. |
| [53](18_Buscar_Productos_Nombre.cs#L53) | Guarda `true` en `lecturaCorrecta`. |
| [54](18_Buscar_Productos_Nombre.cs#L54) | Intenta la operación que puede fallar. |
| [56](18_Buscar_Productos_Nombre.cs#L56) | Lee el siguiente dato y lo convierte a número para `buscar`. |
| [58](18_Buscar_Productos_Nombre.cs#L58) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [60](18_Buscar_Productos_Nombre.cs#L60) | Guarda `false` en `lecturaCorrecta`. |
| [63](18_Buscar_Productos_Nombre.cs#L63) | Toma esta rama si `buscar == 1` se cumple. |
| [65](18_Buscar_Productos_Nombre.cs#L65) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [66](18_Buscar_Productos_Nombre.cs#L66) | Ejecuta `buscarPerfumes()` con los valores disponibles en este punto. |
| [69](18_Buscar_Productos_Nombre.cs#L69) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [70](18_Buscar_Productos_Nombre.cs#L70) | Imprime `$"Perfil: {perfilActivo}"`. |
| [71](18_Buscar_Productos_Nombre.cs#L71) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [73](18_Buscar_Productos_Nombre.cs#L73) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [74](18_Buscar_Productos_Nombre.cs#L74) | Muestra sin cambiar de línea `$"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [75](18_Buscar_Productos_Nombre.cs#L75) | Guarda `true` en `lecturaCorrecta`. |
| [76](18_Buscar_Productos_Nombre.cs#L76) | Intenta la operación que puede fallar. |
| [78](18_Buscar_Productos_Nombre.cs#L78) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [80](18_Buscar_Productos_Nombre.cs#L80) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [82](18_Buscar_Productos_Nombre.cs#L82) | Guarda `false` en `lecturaCorrecta`. |
| [85](18_Buscar_Productos_Nombre.cs#L85) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > totalProductos)` se cumple. |
| [87](18_Buscar_Productos_Nombre.cs#L87) | Muestra sin cambiar de línea `$"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [88](18_Buscar_Productos_Nombre.cs#L88) | Guarda `true` en `lecturaCorrecta`. |
| [89](18_Buscar_Productos_Nombre.cs#L89) | Intenta la operación que puede fallar. |
| [91](18_Buscar_Productos_Nombre.cs#L91) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [93](18_Buscar_Productos_Nombre.cs#L93) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [95](18_Buscar_Productos_Nombre.cs#L95) | Guarda `false` en `lecturaCorrecta`. |
| [98](18_Buscar_Productos_Nombre.cs#L98) | Toma esta rama si `opcion != 0` se cumple. |
| [100](18_Buscar_Productos_Nombre.cs#L100) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [101](18_Buscar_Productos_Nombre.cs#L101) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [102](18_Buscar_Productos_Nombre.cs#L102) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [103](18_Buscar_Productos_Nombre.cs#L103) | Guarda `true` en `lecturaCorrecta`. |
| [104](18_Buscar_Productos_Nombre.cs#L104) | Intenta la operación que puede fallar. |
| [106](18_Buscar_Productos_Nombre.cs#L106) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [108](18_Buscar_Productos_Nombre.cs#L108) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [110](18_Buscar_Productos_Nombre.cs#L110) | Guarda `false` en `lecturaCorrecta`. |
| [113](18_Buscar_Productos_Nombre.cs#L113) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [115](18_Buscar_Productos_Nombre.cs#L115) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [116](18_Buscar_Productos_Nombre.cs#L116) | Guarda `true` en `lecturaCorrecta`. |
| [117](18_Buscar_Productos_Nombre.cs#L117) | Intenta la operación que puede fallar. |
| [119](18_Buscar_Productos_Nombre.cs#L119) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [121](18_Buscar_Productos_Nombre.cs#L121) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [123](18_Buscar_Productos_Nombre.cs#L123) | Guarda `false` en `lecturaCorrecta`. |
| [127](18_Buscar_Productos_Nombre.cs#L127) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [128](18_Buscar_Productos_Nombre.cs#L128) | Imprime `"\nProducto agregado a su pedido."`. |
| [129](18_Buscar_Productos_Nombre.cs#L129) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [132](18_Buscar_Productos_Nombre.cs#L132) | Repite el bloque mientras `opcion != 0` se cumple. |
| [134](18_Buscar_Productos_Nombre.cs#L134) | Guarda `0` en `totalUnidades`. |
| [135](18_Buscar_Productos_Nombre.cs#L135) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [137](18_Buscar_Productos_Nombre.cs#L137) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [139](18_Buscar_Productos_Nombre.cs#L139) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [141](18_Buscar_Productos_Nombre.cs#L141) | Imprime `"\nNo se realizo ninguna compra."`. |
| [142](18_Buscar_Productos_Nombre.cs#L142) | Termina aquí la función y devuelve `0`. |
| [145](18_Buscar_Productos_Nombre.cs#L145) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [146](18_Buscar_Productos_Nombre.cs#L146) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [147](18_Buscar_Productos_Nombre.cs#L147) | Lee una línea completa para `nombreCliente`. |
| [148](18_Buscar_Productos_Nombre.cs#L148) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [149](18_Buscar_Productos_Nombre.cs#L149) | Lee una línea completa para `telefonoCliente`. |
| [151](18_Buscar_Productos_Nombre.cs#L151) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [152](18_Buscar_Productos_Nombre.cs#L152) | Guarda `obtenerFecha()` en `fecha`. |
| [154](18_Buscar_Productos_Nombre.cs#L154) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [156](18_Buscar_Productos_Nombre.cs#L156) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [158](18_Buscar_Productos_Nombre.cs#L158) | Termina aquí la función y devuelve `0`. |
| [161](18_Buscar_Productos_Nombre.cs#L161) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [163](18_Buscar_Productos_Nombre.cs#L163) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [165](18_Buscar_Productos_Nombre.cs#L165) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [166](18_Buscar_Productos_Nombre.cs#L166) | Termina aquí la función y devuelve `0`. |

Líneas [169–240](18_Buscar_Productos_Nombre.cs#L169): `static bool validarUsuario()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 105](../../../AccMashEtapa6.cs#L105); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l105).

Líneas [241–321](18_Buscar_Productos_Nombre.cs#L241): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../../../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [322–329](18_Buscar_Productos_Nombre.cs#L322): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [330–343](18_Buscar_Productos_Nombre.cs#L330): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [344–352](18_Buscar_Productos_Nombre.cs#L344): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [353–361](18_Buscar_Productos_Nombre.cs#L353): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [362–368](18_Buscar_Productos_Nombre.cs#L362): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [369–378](18_Buscar_Productos_Nombre.cs#L369): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="18-buscar-productos-nombre-l379"></a>

| Línea | Qué hace |
|---:|---|
| [379](18_Buscar_Productos_Nombre.cs#L379) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [381](18_Buscar_Productos_Nombre.cs#L381) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [384–421](18_Buscar_Productos_Nombre.cs#L384): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [422–467](18_Buscar_Productos_Nombre.cs#L422): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l358).

Líneas [468–515](18_Buscar_Productos_Nombre.cs#L468): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [516–575](18_Buscar_Productos_Nombre.cs#L516): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [576–594](18_Buscar_Productos_Nombre.cs#L576): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

<a id="18-buscar-productos-nombre-l595"></a>

| Línea | Qué hace |
|---:|---|
| [595](18_Buscar_Productos_Nombre.cs#L595) | Define `convertirMinusculas` con los parámetros `string texto`. El cuerpo se ejecuta al invocarla. |
| [597](18_Buscar_Productos_Nombre.cs#L597) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < (int)(texto.Length); i++`. |
| [599](18_Buscar_Productos_Nombre.cs#L599) | Guarda `texto[..i] + char.ToLowerInvariant(texto[i]) + texto[(i + 1)..]` en `texto`. |
| [601](18_Buscar_Productos_Nombre.cs#L601) | Termina aquí la función y devuelve `texto`. |

<a id="18-buscar-productos-nombre-l604"></a>

| Línea | Qué hace |
|---:|---|
| [604](18_Buscar_Productos_Nombre.cs#L604) | Define `buscarPerfumes` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [606](18_Buscar_Productos_Nombre.cs#L606) | Guarda `""` en `buscado`. |
| [607](18_Buscar_Productos_Nombre.cs#L607) | Guarda `0` en `encontrados`. |
| [608](18_Buscar_Productos_Nombre.cs#L608) | Muestra sin cambiar de línea `"\nEscriba el nombre o una parte del perfume: "`. |
| [609](18_Buscar_Productos_Nombre.cs#L609) | Lee una línea completa para `buscado`. |
| [610](18_Buscar_Productos_Nombre.cs#L610) | Toma esta rama si `buscado == ""` se cumple. |
| [612](18_Buscar_Productos_Nombre.cs#L612) | Imprime `"Debe escribir algun texto."`. |
| [613](18_Buscar_Productos_Nombre.cs#L613) | Termina aquí la función. |
| [615](18_Buscar_Productos_Nombre.cs#L615) | Guarda `convertirMinusculas(buscado)` en `buscado`. |
| [616](18_Buscar_Productos_Nombre.cs#L616) | Imprime `"\nRESULTADOS:"`. |
| [617](18_Buscar_Productos_Nombre.cs#L617) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [619](18_Buscar_Productos_Nombre.cs#L619) | Guarda `convertirMinusculas(nombresPerfumes[i])` en `nombre`. |
| [620](18_Buscar_Productos_Nombre.cs#L620) | Toma esta rama si `nombre.IndexOf(buscado) != -1` se cumple. |
| [622](18_Buscar_Productos_Nombre.cs#L622) | Imprime `$"{i + 1}. {nombresPerfumes[i]} - RD$ {preciosPerfumes[i]:F2}"`. |
| [623](18_Buscar_Productos_Nombre.cs#L623) | Incrementa `encontrados` en una unidad. |
| [626](18_Buscar_Productos_Nombre.cs#L626) | Toma esta rama si `encontrados == 0` se cumple. |
| [628](18_Buscar_Productos_Nombre.cs#L628) | Imprime `"No se encontraron perfumes."`. |
| [630](18_Buscar_Productos_Nombre.cs#L630) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [632](18_Buscar_Productos_Nombre.cs#L632) | Imprime `$"Coincidencias encontradas: {encontrados}"`. |

Líneas [636–645](18_Buscar_Productos_Nombre.cs#L636): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="18-buscar-productos-nombre-l646"></a>

| Línea | Qué hace |
|---:|---|
| [646](18_Buscar_Productos_Nombre.cs#L646) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [647–656](18_Buscar_Productos_Nombre.cs#L647): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="18-buscar-productos-nombre-l657"></a>

| Línea | Qué hace |
|---:|---|
| [657](18_Buscar_Productos_Nombre.cs#L657) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [659](18_Buscar_Productos_Nombre.cs#L659) | Intenta la operación que puede fallar. |
| [660](18_Buscar_Productos_Nombre.cs#L660) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="18-buscar-productos-nombre-l662"></a>

| Línea | Qué hace |
|---:|---|
| [662](18_Buscar_Productos_Nombre.cs#L662) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [664](18_Buscar_Productos_Nombre.cs#L664) | Intenta la operación que puede fallar. |
| [665](18_Buscar_Productos_Nombre.cs#L665) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="18-buscar-productos-nombre-l667"></a>

| Línea | Qué hace |
|---:|---|
| [667](18_Buscar_Productos_Nombre.cs#L667) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [669](18_Buscar_Productos_Nombre.cs#L669) | Intenta la operación que puede fallar. |
| [670](18_Buscar_Productos_Nombre.cs#L670) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
