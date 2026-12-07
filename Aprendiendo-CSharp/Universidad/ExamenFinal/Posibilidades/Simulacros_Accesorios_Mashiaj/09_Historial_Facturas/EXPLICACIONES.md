# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [09_Historial_Facturas.cs](09_Historial_Facturas.cs)

POSIBILIDAD 09: Guardar todas las facturas completas Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Cambia recibo.txt a ios::app para conservar facturas detalladas; ventas.txt sigue conservando una fila por venta.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/09_Historial_Facturas/09_Historial_Facturas.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000`.

Líneas [1–14](09_Historial_Facturas.cs#L1): `// POSIBILIDAD 09: Guardar todas las facturas completas Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Cambia recibo.txt a ios::app para conservar facturas detalladas; ventas.txt sigue conservando una fila por venta.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 1](../../../AccMashEtapa6.cs#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

Líneas [15–104](09_Historial_Facturas.cs#L15): `static int Main()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 15](../../../AccMashEtapa6.cs#L15); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l15).

Líneas [105–176](09_Historial_Facturas.cs#L105): `static bool validarUsuario()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 105](../../../AccMashEtapa6.cs#L105); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l105).

Líneas [177–257](09_Historial_Facturas.cs#L177): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../../../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [258–265](09_Historial_Facturas.cs#L258): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [266–279](09_Historial_Facturas.cs#L266): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [280–288](09_Historial_Facturas.cs#L280): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [289–297](09_Historial_Facturas.cs#L289): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [298–304](09_Historial_Facturas.cs#L298): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [305–314](09_Historial_Facturas.cs#L305): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="09-historial-facturas-l315"></a>

| Línea | Qué hace |
|---:|---|
| [315](09_Historial_Facturas.cs#L315) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [317](09_Historial_Facturas.cs#L317) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [320–357](09_Historial_Facturas.cs#L320): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [358–403](09_Historial_Facturas.cs#L358): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l358).

Líneas [404–451](09_Historial_Facturas.cs#L404): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

<a id="09-historial-facturas-l452"></a>

| Línea | Qué hace |
|---:|---|
| [452](09_Historial_Facturas.cs#L452) | Define `guardarRecibo` con los parámetros `int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha`. El cuerpo se ejecuta al invocarla. |
| [455](09_Historial_Facturas.cs#L455) | Guarda `Abrir_a("recibo.txt")` en `archivo`. |
| [457](09_Historial_Facturas.cs#L457) | Toma esta rama si `archivo == null` se cumple. |
| [459](09_Historial_Facturas.cs#L459) | Imprime `"Error al abrir el archivo recibo.txt"`. |
| [460](09_Historial_Facturas.cs#L460) | Termina aquí la función. |
| [462](09_Historial_Facturas.cs#L462) | Guarda `0` en `subtotal`. |
| [463](09_Historial_Facturas.cs#L463) | Guarda `0` en `itbis`. |
| [464](09_Historial_Facturas.cs#L464) | Guarda `0` en `totalGeneral`. |
| [465](09_Historial_Facturas.cs#L465) | Guarda `0` en `importe`. |
| [466](09_Historial_Facturas.cs#L466) | Guarda `0` en `totalUnidades`. |
| [468](09_Historial_Facturas.cs#L468) | Guarda `\n")` en `archivo!.Write("\n\n==============================================================`. |
| [469](09_Historial_Facturas.cs#L469) | Ejecuta `archivo!.Write("                       ACCESORIOS MASHIAJ\n")` con los valores disponibles en este punto. |
| [470](09_Historial_Facturas.cs#L470) | Ejecuta `archivo!.Write("                         FACTURA DE COMPRA\n")` con los valores disponibles en este punto. |
| [471](09_Historial_Facturas.cs#L471) | Guarda `\n")` en `archivo!.Write("==============================================================`. |
| [473](09_Historial_Facturas.cs#L473) | Ejecuta `archivo!.Write($"Numero de recibo: {numeroRecibo}\n")` con los valores disponibles en este punto. |
| [474](09_Historial_Facturas.cs#L474) | Ejecuta `archivo!.Write($"Fecha: {fecha}\n")` con los valores disponibles en este punto. |
| [475](09_Historial_Facturas.cs#L475) | Ejecuta `archivo!.Write($"Usuario: {usuarioActivo}\n")` con los valores disponibles en este punto. |
| [476](09_Historial_Facturas.cs#L476) | Ejecuta `archivo!.Write($"Perfil: {perfilActivo}\n")` con los valores disponibles en este punto. |
| [478](09_Historial_Facturas.cs#L478) | Ejecuta `archivo!.Write($"Nombre del cliente: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [479](09_Historial_Facturas.cs#L479) | Ejecuta `archivo!.Write($"Numero de telefono: {telefonoCliente}\n")` con los valores disponibles en este punto. |
| [480](09_Historial_Facturas.cs#L480) | Ejecuta `archivo!.Write("\n")` con los valores disponibles en este punto. |
| [481](09_Historial_Facturas.cs#L481) | Ejecuta `archivo!.Write($"{"Perfume",-36}{"Cantidad",10}{"Precio",12}{"Importe",14}\n")` con los valores disponibles en este punto. |
| [482](09_Historial_Facturas.cs#L482) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [484](09_Historial_Facturas.cs#L484) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [487](09_Historial_Facturas.cs#L487) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [489](09_Historial_Facturas.cs#L489) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [490](09_Historial_Facturas.cs#L490) | Ejecuta `archivo!.Write($"{obtenerPerfume(i + 1),-36}{cantidades[i],10}{obtenerPrecio(i + 1),12:F2}{importe,14:F2}\n")` con los valores disponibles en este punto. |
| [491](09_Historial_Facturas.cs#L491) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [492](09_Historial_Facturas.cs#L492) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [496](09_Historial_Facturas.cs#L496) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [498](09_Historial_Facturas.cs#L498) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [499](09_Historial_Facturas.cs#L499) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [500](09_Historial_Facturas.cs#L500) | Ejecuta `archivo!.Write($"Total de unidades: {totalUnidades}\n")` con los valores disponibles en este punto. |
| [501](09_Historial_Facturas.cs#L501) | Ejecuta `archivo!.Write($"Subtotal: RD$ {subtotal:F2}\n")` con los valores disponibles en este punto. |
| [502](09_Historial_Facturas.cs#L502) | Ejecuta `archivo!.Write($"ITBIS (18%): RD$ {itbis:F2}\n")` con los valores disponibles en este punto. |
| [503](09_Historial_Facturas.cs#L503) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [504](09_Historial_Facturas.cs#L504) | Ejecuta `archivo!.Write($"TOTAL GENERAL: RD$ {totalGeneral:F2}\n")` con los valores disponibles en este punto. |
| [505](09_Historial_Facturas.cs#L505) | Guarda `\n")` en `archivo!.Write("==============================================================`. |
| [506](09_Historial_Facturas.cs#L506) | Ejecuta `archivo!.Write("Gracias por comprar en Accesorios Mashiaj.\n")` con los valores disponibles en este punto. |
| [508](09_Historial_Facturas.cs#L508) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [509](09_Historial_Facturas.cs#L509) | Imprime `"\nFactura agregada al historial de recibo.txt"`. |

Líneas [512–530](09_Historial_Facturas.cs#L512): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

Líneas [531–540](09_Historial_Facturas.cs#L531): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="09-historial-facturas-l541"></a>

| Línea | Qué hace |
|---:|---|
| [541](09_Historial_Facturas.cs#L541) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [542–551](09_Historial_Facturas.cs#L542): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="09-historial-facturas-l552"></a>

| Línea | Qué hace |
|---:|---|
| [552](09_Historial_Facturas.cs#L552) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [554](09_Historial_Facturas.cs#L554) | Intenta la operación que puede fallar. |
| [555](09_Historial_Facturas.cs#L555) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="09-historial-facturas-l557"></a>

| Línea | Qué hace |
|---:|---|
| [557](09_Historial_Facturas.cs#L557) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [559](09_Historial_Facturas.cs#L559) | Intenta la operación que puede fallar. |
| [560](09_Historial_Facturas.cs#L560) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
