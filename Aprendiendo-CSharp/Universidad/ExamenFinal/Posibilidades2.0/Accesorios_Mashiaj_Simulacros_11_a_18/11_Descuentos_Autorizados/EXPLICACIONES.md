# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [11_Descuentos_Autorizados.cs](11_Descuentos_Autorizados.cs)

SIMULACRO 11 - DESCUENTOS DEL DUENO. CAMBIO PRINCIPAL: El Dueno puede aplicar un porcentaje; se refleja en factura y ventas.txt. Basado en Accesorios Mashiaj - Etapa 6.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/11_Descuentos_Autorizados/11_Descuentos_Autorizados.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000 ↵ 15`.

<a id="11-descuentos-autorizados-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](11_Descuentos_Autorizados.cs#L2) | Habilita los tipos de `System`. |
| [3](11_Descuentos_Autorizados.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](11_Descuentos_Autorizados.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](11_Descuentos_Autorizados.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](11_Descuentos_Autorizados.cs#L8) | Guarda `20` en `MAX_PRODUCTOS`. |
| [9](11_Descuentos_Autorizados.cs#L9) | Guarda `Enumerable.Repeat("", MAX_PRODUCTOS).ToArray()` en `nombresPerfumes`. |
| [10](11_Descuentos_Autorizados.cs#L10) | Guarda `new double[MAX_PRODUCTOS]` en `preciosPerfumes`. |
| [11](11_Descuentos_Autorizados.cs#L11) | Guarda `0` en `totalProductos`. |
| [12](11_Descuentos_Autorizados.cs#L12) | Guarda `""` en `usuarioActivo`. |
| [13](11_Descuentos_Autorizados.cs#L13) | Guarda `""` en `perfilActivo`. |
| [14](11_Descuentos_Autorizados.cs#L14) | Guarda `0` en `porcentajeDescuento`. |

<a id="11-descuentos-autorizados-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](11_Descuentos_Autorizados.cs#L16) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](11_Descuentos_Autorizados.cs#L18) | Fija el punto como separador decimal en la lectura y la impresión. |
| [19](11_Descuentos_Autorizados.cs#L19) | Guarda `true` en `lecturaCorrecta`. |
| [20](11_Descuentos_Autorizados.cs#L20) | Guarda `0` en `opcion`. |
| [21](11_Descuentos_Autorizados.cs#L21) | Guarda `0` en `cantidad`. |
| [23](11_Descuentos_Autorizados.cs#L23) | Guarda `""` en `nombreCliente`. |
| [24](11_Descuentos_Autorizados.cs#L24) | Guarda `""` en `telefonoCliente`. |
| [26](11_Descuentos_Autorizados.cs#L26) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [28](11_Descuentos_Autorizados.cs#L28) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [30](11_Descuentos_Autorizados.cs#L30) | Termina aquí la función y devuelve `0`. |
| [33](11_Descuentos_Autorizados.cs#L33) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [35](11_Descuentos_Autorizados.cs#L35) | Termina aquí la función y devuelve `0`. |
| [37](11_Descuentos_Autorizados.cs#L37) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [39](11_Descuentos_Autorizados.cs#L39) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [40](11_Descuentos_Autorizados.cs#L40) | Imprime `$"Perfil: {perfilActivo}"`. |
| [41](11_Descuentos_Autorizados.cs#L41) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [43](11_Descuentos_Autorizados.cs#L43) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [44](11_Descuentos_Autorizados.cs#L44) | Muestra sin cambiar de línea `$"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [45](11_Descuentos_Autorizados.cs#L45) | Guarda `true` en `lecturaCorrecta`. |
| [46](11_Descuentos_Autorizados.cs#L46) | Intenta la operación que puede fallar. |
| [48](11_Descuentos_Autorizados.cs#L48) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [50](11_Descuentos_Autorizados.cs#L50) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [52](11_Descuentos_Autorizados.cs#L52) | Guarda `false` en `lecturaCorrecta`. |
| [55](11_Descuentos_Autorizados.cs#L55) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > totalProductos)` se cumple. |
| [57](11_Descuentos_Autorizados.cs#L57) | Muestra sin cambiar de línea `$"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [58](11_Descuentos_Autorizados.cs#L58) | Guarda `true` en `lecturaCorrecta`. |
| [59](11_Descuentos_Autorizados.cs#L59) | Intenta la operación que puede fallar. |
| [61](11_Descuentos_Autorizados.cs#L61) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [63](11_Descuentos_Autorizados.cs#L63) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [65](11_Descuentos_Autorizados.cs#L65) | Guarda `false` en `lecturaCorrecta`. |
| [68](11_Descuentos_Autorizados.cs#L68) | Toma esta rama si `opcion != 0` se cumple. |
| [70](11_Descuentos_Autorizados.cs#L70) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [71](11_Descuentos_Autorizados.cs#L71) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [72](11_Descuentos_Autorizados.cs#L72) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [73](11_Descuentos_Autorizados.cs#L73) | Guarda `true` en `lecturaCorrecta`. |
| [74](11_Descuentos_Autorizados.cs#L74) | Intenta la operación que puede fallar. |
| [76](11_Descuentos_Autorizados.cs#L76) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [78](11_Descuentos_Autorizados.cs#L78) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [80](11_Descuentos_Autorizados.cs#L80) | Guarda `false` en `lecturaCorrecta`. |
| [83](11_Descuentos_Autorizados.cs#L83) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [85](11_Descuentos_Autorizados.cs#L85) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [86](11_Descuentos_Autorizados.cs#L86) | Guarda `true` en `lecturaCorrecta`. |
| [87](11_Descuentos_Autorizados.cs#L87) | Intenta la operación que puede fallar. |
| [89](11_Descuentos_Autorizados.cs#L89) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [91](11_Descuentos_Autorizados.cs#L91) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [93](11_Descuentos_Autorizados.cs#L93) | Guarda `false` en `lecturaCorrecta`. |
| [97](11_Descuentos_Autorizados.cs#L97) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [98](11_Descuentos_Autorizados.cs#L98) | Imprime `"\nProducto agregado a su pedido."`. |
| [99](11_Descuentos_Autorizados.cs#L99) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [102](11_Descuentos_Autorizados.cs#L102) | Repite el bloque mientras `opcion != 0` se cumple. |
| [104](11_Descuentos_Autorizados.cs#L104) | Guarda `0` en `totalUnidades`. |
| [105](11_Descuentos_Autorizados.cs#L105) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [107](11_Descuentos_Autorizados.cs#L107) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [109](11_Descuentos_Autorizados.cs#L109) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [111](11_Descuentos_Autorizados.cs#L111) | Imprime `"\nNo se realizo ninguna compra."`. |
| [112](11_Descuentos_Autorizados.cs#L112) | Termina aquí la función y devuelve `0`. |
| [115](11_Descuentos_Autorizados.cs#L115) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [116](11_Descuentos_Autorizados.cs#L116) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [117](11_Descuentos_Autorizados.cs#L117) | Lee una línea completa para `nombreCliente`. |
| [118](11_Descuentos_Autorizados.cs#L118) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [119](11_Descuentos_Autorizados.cs#L119) | Lee una línea completa para `telefonoCliente`. |
| [121](11_Descuentos_Autorizados.cs#L121) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [123](11_Descuentos_Autorizados.cs#L123) | Muestra sin cambiar de línea `"\nPorcentaje de descuento (0 a 100): "`. |
| [124](11_Descuentos_Autorizados.cs#L124) | Guarda `true` en `lecturaCorrecta`. |
| [125](11_Descuentos_Autorizados.cs#L125) | Intenta la operación que puede fallar. |
| [127](11_Descuentos_Autorizados.cs#L127) | Lee el siguiente dato y lo convierte a número para `porcentajeDescuento`. |
| [129](11_Descuentos_Autorizados.cs#L129) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [131](11_Descuentos_Autorizados.cs#L131) | Guarda `false` en `lecturaCorrecta`. |
| [133](11_Descuentos_Autorizados.cs#L133) | Repite el bloque mientras `((!lecturaCorrecta) \|\| (porcentajeDescuento < 0)) \|\| (porcentajeDescuento > 100)` se cumple. |
| [135](11_Descuentos_Autorizados.cs#L135) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [136](11_Descuentos_Autorizados.cs#L136) | Muestra sin cambiar de línea `"Porcentaje invalido (0 a 100): "`. |
| [137](11_Descuentos_Autorizados.cs#L137) | Guarda `true` en `lecturaCorrecta`. |
| [138](11_Descuentos_Autorizados.cs#L138) | Intenta la operación que puede fallar. |
| [140](11_Descuentos_Autorizados.cs#L140) | Lee el siguiente dato y lo convierte a número para `porcentajeDescuento`. |
| [142](11_Descuentos_Autorizados.cs#L142) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [144](11_Descuentos_Autorizados.cs#L144) | Guarda `false` en `lecturaCorrecta`. |
| [149](11_Descuentos_Autorizados.cs#L149) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [150](11_Descuentos_Autorizados.cs#L150) | Guarda `obtenerFecha()` en `fecha`. |
| [152](11_Descuentos_Autorizados.cs#L152) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [154](11_Descuentos_Autorizados.cs#L154) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [156](11_Descuentos_Autorizados.cs#L156) | Termina aquí la función y devuelve `0`. |
| [159](11_Descuentos_Autorizados.cs#L159) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [161](11_Descuentos_Autorizados.cs#L161) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [163](11_Descuentos_Autorizados.cs#L163) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [164](11_Descuentos_Autorizados.cs#L164) | Termina aquí la función y devuelve `0`. |

Líneas [167–238](11_Descuentos_Autorizados.cs#L167): `static bool validarUsuario()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 105](../../../AccMashEtapa6.cs#L105); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l105).

Líneas [239–319](11_Descuentos_Autorizados.cs#L239): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../../../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [320–327](11_Descuentos_Autorizados.cs#L320): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [328–341](11_Descuentos_Autorizados.cs#L328): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [342–350](11_Descuentos_Autorizados.cs#L342): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [351–359](11_Descuentos_Autorizados.cs#L351): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [360–366](11_Descuentos_Autorizados.cs#L360): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

<a id="11-descuentos-autorizados-l367"></a>

| Línea | Qué hace |
|---:|---|
| [367](11_Descuentos_Autorizados.cs#L367) | Define `calcularTotalVenta` con los parámetros `int[] cantidades`. El cuerpo se ejecuta al invocarla. |
| [369](11_Descuentos_Autorizados.cs#L369) | Guarda `0` en `subtotal`. |
| [370](11_Descuentos_Autorizados.cs#L370) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [372](11_Descuentos_Autorizados.cs#L372) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [375](11_Descuentos_Autorizados.cs#L375) | Guarda `subtotal * porcentajeDescuento / 100.0` en `descuento`. |
| [376](11_Descuentos_Autorizados.cs#L376) | Guarda `subtotal - descuento` en `baseImponible`. |
| [377](11_Descuentos_Autorizados.cs#L377) | Termina aquí la función y devuelve `baseImponible + calcularITBIS(baseImponible)`. |

<a id="11-descuentos-autorizados-l380"></a>

| Línea | Qué hace |
|---:|---|
| [380](11_Descuentos_Autorizados.cs#L380) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [382](11_Descuentos_Autorizados.cs#L382) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [385–422](11_Descuentos_Autorizados.cs#L385): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [423–468](11_Descuentos_Autorizados.cs#L423): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l358).

<a id="11-descuentos-autorizados-l469"></a>

| Línea | Qué hace |
|---:|---|
| [469](11_Descuentos_Autorizados.cs#L469) | Define `mostrarFactura` con los parámetros `int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha`. El cuerpo se ejecuta al invocarla. |
| [471](11_Descuentos_Autorizados.cs#L471) | Guarda `0` en `subtotal`. |
| [472](11_Descuentos_Autorizados.cs#L472) | Guarda `0` en `itbis`. |
| [473](11_Descuentos_Autorizados.cs#L473) | Guarda `0` en `totalGeneral`. |
| [474](11_Descuentos_Autorizados.cs#L474) | Guarda `0` en `importe`. |
| [475](11_Descuentos_Autorizados.cs#L475) | Guarda `0` en `totalUnidades`. |
| [476](11_Descuentos_Autorizados.cs#L476) | Imprime `"\n\n========================================================================"`. |
| [477](11_Descuentos_Autorizados.cs#L477) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [478](11_Descuentos_Autorizados.cs#L478) | Imprime `"                         FACTURA DE COMPRA"`. |
| [479](11_Descuentos_Autorizados.cs#L479) | Imprime `"========================================================================"`. |
| [481](11_Descuentos_Autorizados.cs#L481) | Imprime `$"Numero de recibo: {numeroRecibo}"`. |
| [482](11_Descuentos_Autorizados.cs#L482) | Imprime `$"Fecha: {fecha}"`. |
| [483](11_Descuentos_Autorizados.cs#L483) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [484](11_Descuentos_Autorizados.cs#L484) | Imprime `$"Perfil: {perfilActivo}"`. |
| [486](11_Descuentos_Autorizados.cs#L486) | Imprime `$"Nombre del cliente: {nombreCliente}"`. |
| [487](11_Descuentos_Autorizados.cs#L487) | Imprime `$"Numero de telefono: {telefonoCliente}"`. |
| [488](11_Descuentos_Autorizados.cs#L488) | Termina la línea de salida. |
| [489](11_Descuentos_Autorizados.cs#L489) | Imprime `$"{"Perfume",-36}{"Cantidad",10}{"Precio",12}{"Importe",14}"`. |
| [490](11_Descuentos_Autorizados.cs#L490) | Imprime `"------------------------------------------------------------------------"`. |
| [492](11_Descuentos_Autorizados.cs#L492) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [495](11_Descuentos_Autorizados.cs#L495) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [497](11_Descuentos_Autorizados.cs#L497) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [498](11_Descuentos_Autorizados.cs#L498) | Imprime `$"{obtenerPerfume(i + 1),-36}{cantidades[i],10}{obtenerPrecio(i + 1),12:F2}{importe,14:F2}"`. |
| [499](11_Descuentos_Autorizados.cs#L499) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [500](11_Descuentos_Autorizados.cs#L500) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [504](11_Descuentos_Autorizados.cs#L504) | Guarda `subtotal * porcentajeDescuento / 100.0` en `descuento`. |
| [505](11_Descuentos_Autorizados.cs#L505) | Guarda `subtotal - descuento` en `baseImponible`. |
| [506](11_Descuentos_Autorizados.cs#L506) | Guarda `calcularITBIS(baseImponible)` en `itbis`. |
| [508](11_Descuentos_Autorizados.cs#L508) | Guarda `baseImponible + itbis` en `totalGeneral`. |
| [509](11_Descuentos_Autorizados.cs#L509) | Imprime `"------------------------------------------------------------------------"`. |
| [510](11_Descuentos_Autorizados.cs#L510) | Imprime `$"Total de unidades: {totalUnidades}"`. |
| [511](11_Descuentos_Autorizados.cs#L511) | Imprime `$"Subtotal: RD$ {subtotal:F2}"`. |
| [512](11_Descuentos_Autorizados.cs#L512) | Imprime `$"Descuento ({porcentajeDescuento:F2}%): RD$ {descuento:F2}"`. |
| [513](11_Descuentos_Autorizados.cs#L513) | Imprime `$"Base para ITBIS: RD$ {baseImponible:F2}"`. |
| [514](11_Descuentos_Autorizados.cs#L514) | Imprime `$"ITBIS (18%): RD$ {itbis:F2}"`. |
| [515](11_Descuentos_Autorizados.cs#L515) | Imprime `"------------------------------------------------------------------------"`. |
| [516](11_Descuentos_Autorizados.cs#L516) | Imprime `$"TOTAL GENERAL: RD$ {totalGeneral:F2}"`. |
| [517](11_Descuentos_Autorizados.cs#L517) | Imprime `"========================================================================"`. |
| [518](11_Descuentos_Autorizados.cs#L518) | Imprime `"Gracias por comprar en Accesorios Mashiaj."`. |

<a id="11-descuentos-autorizados-l521"></a>

| Línea | Qué hace |
|---:|---|
| [521](11_Descuentos_Autorizados.cs#L521) | Define `guardarRecibo` con los parámetros `int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha`. El cuerpo se ejecuta al invocarla. |
| [524](11_Descuentos_Autorizados.cs#L524) | Guarda `Abrir_w("recibo.txt")` en `archivo`. |
| [526](11_Descuentos_Autorizados.cs#L526) | Toma esta rama si `archivo == null` se cumple. |
| [528](11_Descuentos_Autorizados.cs#L528) | Imprime `"Error al abrir el archivo recibo.txt"`. |
| [529](11_Descuentos_Autorizados.cs#L529) | Termina aquí la función. |
| [531](11_Descuentos_Autorizados.cs#L531) | Guarda `0` en `subtotal`. |
| [532](11_Descuentos_Autorizados.cs#L532) | Guarda `0` en `itbis`. |
| [533](11_Descuentos_Autorizados.cs#L533) | Guarda `0` en `totalGeneral`. |
| [534](11_Descuentos_Autorizados.cs#L534) | Guarda `0` en `importe`. |
| [535](11_Descuentos_Autorizados.cs#L535) | Guarda `0` en `totalUnidades`. |
| [537](11_Descuentos_Autorizados.cs#L537) | Guarda `\n")` en `archivo!.Write("\n\n==============================================================`. |
| [538](11_Descuentos_Autorizados.cs#L538) | Ejecuta `archivo!.Write("                       ACCESORIOS MASHIAJ\n")` con los valores disponibles en este punto. |
| [539](11_Descuentos_Autorizados.cs#L539) | Ejecuta `archivo!.Write("                         FACTURA DE COMPRA\n")` con los valores disponibles en este punto. |
| [540](11_Descuentos_Autorizados.cs#L540) | Guarda `\n")` en `archivo!.Write("==============================================================`. |
| [542](11_Descuentos_Autorizados.cs#L542) | Ejecuta `archivo!.Write($"Numero de recibo: {numeroRecibo}\n")` con los valores disponibles en este punto. |
| [543](11_Descuentos_Autorizados.cs#L543) | Ejecuta `archivo!.Write($"Fecha: {fecha}\n")` con los valores disponibles en este punto. |
| [544](11_Descuentos_Autorizados.cs#L544) | Ejecuta `archivo!.Write($"Usuario: {usuarioActivo}\n")` con los valores disponibles en este punto. |
| [545](11_Descuentos_Autorizados.cs#L545) | Ejecuta `archivo!.Write($"Perfil: {perfilActivo}\n")` con los valores disponibles en este punto. |
| [547](11_Descuentos_Autorizados.cs#L547) | Ejecuta `archivo!.Write($"Nombre del cliente: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [548](11_Descuentos_Autorizados.cs#L548) | Ejecuta `archivo!.Write($"Numero de telefono: {telefonoCliente}\n")` con los valores disponibles en este punto. |
| [549](11_Descuentos_Autorizados.cs#L549) | Ejecuta `archivo!.Write("\n")` con los valores disponibles en este punto. |
| [550](11_Descuentos_Autorizados.cs#L550) | Ejecuta `archivo!.Write($"{"Perfume",-36}{"Cantidad",10}{"Precio",12}{"Importe",14}\n")` con los valores disponibles en este punto. |
| [551](11_Descuentos_Autorizados.cs#L551) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [553](11_Descuentos_Autorizados.cs#L553) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [556](11_Descuentos_Autorizados.cs#L556) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [558](11_Descuentos_Autorizados.cs#L558) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [559](11_Descuentos_Autorizados.cs#L559) | Ejecuta `archivo!.Write($"{obtenerPerfume(i + 1),-36}{cantidades[i],10}{obtenerPrecio(i + 1),12:F2}{importe,14:F2}\n")` con los valores disponibles en este punto. |
| [560](11_Descuentos_Autorizados.cs#L560) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [561](11_Descuentos_Autorizados.cs#L561) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [565](11_Descuentos_Autorizados.cs#L565) | Guarda `subtotal * porcentajeDescuento / 100.0` en `descuento`. |
| [566](11_Descuentos_Autorizados.cs#L566) | Guarda `subtotal - descuento` en `baseImponible`. |
| [567](11_Descuentos_Autorizados.cs#L567) | Guarda `calcularITBIS(baseImponible)` en `itbis`. |
| [569](11_Descuentos_Autorizados.cs#L569) | Guarda `baseImponible + itbis` en `totalGeneral`. |
| [570](11_Descuentos_Autorizados.cs#L570) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [571](11_Descuentos_Autorizados.cs#L571) | Ejecuta `archivo!.Write($"Total de unidades: {totalUnidades}\n")` con los valores disponibles en este punto. |
| [572](11_Descuentos_Autorizados.cs#L572) | Ejecuta `archivo!.Write($"Subtotal: RD$ {subtotal:F2}\n")` con los valores disponibles en este punto. |
| [573](11_Descuentos_Autorizados.cs#L573) | Ejecuta `archivo!.Write($"Descuento ({porcentajeDescuento:F2}%): RD$ {descuento:F2}\n")` con los valores disponibles en este punto. |
| [574](11_Descuentos_Autorizados.cs#L574) | Ejecuta `archivo!.Write($"Base para ITBIS: RD$ {baseImponible:F2}\n")` con los valores disponibles en este punto. |
| [575](11_Descuentos_Autorizados.cs#L575) | Ejecuta `archivo!.Write($"ITBIS (18%): RD$ {itbis:F2}\n")` con los valores disponibles en este punto. |
| [576](11_Descuentos_Autorizados.cs#L576) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [577](11_Descuentos_Autorizados.cs#L577) | Ejecuta `archivo!.Write($"TOTAL GENERAL: RD$ {totalGeneral:F2}\n")` con los valores disponibles en este punto. |
| [578](11_Descuentos_Autorizados.cs#L578) | Guarda `\n")` en `archivo!.Write("==============================================================`. |
| [579](11_Descuentos_Autorizados.cs#L579) | Ejecuta `archivo!.Write("Gracias por comprar en Accesorios Mashiaj.\n")` con los valores disponibles en este punto. |
| [581](11_Descuentos_Autorizados.cs#L581) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [582](11_Descuentos_Autorizados.cs#L582) | Imprime `"\nFactura guardada en recibo.txt"`. |

Líneas [585–603](11_Descuentos_Autorizados.cs#L585): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

Líneas [604–613](11_Descuentos_Autorizados.cs#L604): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="11-descuentos-autorizados-l614"></a>

| Línea | Qué hace |
|---:|---|
| [614](11_Descuentos_Autorizados.cs#L614) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [615–624](11_Descuentos_Autorizados.cs#L615): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="11-descuentos-autorizados-l625"></a>

| Línea | Qué hace |
|---:|---|
| [625](11_Descuentos_Autorizados.cs#L625) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [627](11_Descuentos_Autorizados.cs#L627) | Intenta la operación que puede fallar. |
| [628](11_Descuentos_Autorizados.cs#L628) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="11-descuentos-autorizados-l630"></a>

| Línea | Qué hace |
|---:|---|
| [630](11_Descuentos_Autorizados.cs#L630) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [632](11_Descuentos_Autorizados.cs#L632) | Intenta la operación que puede fallar. |
| [633](11_Descuentos_Autorizados.cs#L633) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="11-descuentos-autorizados-l635"></a>

| Línea | Qué hace |
|---:|---|
| [635](11_Descuentos_Autorizados.cs#L635) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [637](11_Descuentos_Autorizados.cs#L637) | Intenta la operación que puede fallar. |
| [638](11_Descuentos_Autorizados.cs#L638) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
