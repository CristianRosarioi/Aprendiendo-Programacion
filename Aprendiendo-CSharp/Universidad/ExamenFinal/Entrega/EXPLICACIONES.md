# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Cuadre.cs](Cuadre.cs)

Sigue los datos desde el mensaje «CUADRE DE VENTAS» hasta «No se encontraron ventas de este usuario».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Entrega/Cuadre.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ 06/12/2026`.

<a id="cuadre-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Cuadre.cs#L2) | Habilita los tipos de `System`. |
| [3](Cuadre.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](Cuadre.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="cuadre-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](Cuadre.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](Cuadre.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](Cuadre.cs#L10) | Guarda `""` en `usuario`. |
| [11](Cuadre.cs#L11) | Guarda `""` en `fecha`. |
| [12](Cuadre.cs#L12) | Guarda `""` en `linea`. |
| [13](Cuadre.cs#L13) | Guarda `""` en `cliente`. |
| [14](Cuadre.cs#L14) | Guarda `0` en `recibo`. |
| [15](Cuadre.cs#L15) | Guarda `0` en `cantidadVentas`. |
| [16](Cuadre.cs#L16) | Guarda `0` en `monto`. |
| [17](Cuadre.cs#L17) | Guarda `0` en `totalVendido`. |
| [18](Cuadre.cs#L18) | Imprime `"  CUADRE DE VENTAS "`. |
| [19](Cuadre.cs#L19) | Muestra sin cambiar de línea `"\nIntroduzca el usuario: "`. |
| [20](Cuadre.cs#L20) | Lee una línea completa para `usuario`. |
| [21](Cuadre.cs#L21) | Muestra sin cambiar de línea `"Introduzca la fecha (dd/mm/aaaa): "`. |
| [22](Cuadre.cs#L22) | Lee una línea completa para `fecha`. |
| [24](Cuadre.cs#L24) | Guarda `Abrir_r("ventas.txt")` en `archivo`. |
| [25](Cuadre.cs#L25) | Toma esta rama si `archivo == null` se cumple. |
| [27](Cuadre.cs#L27) | Imprime `"Error al abrir ventas.txt"`. |
| [28](Cuadre.cs#L28) | Termina aquí la función y devuelve `0`. |
| [30](Cuadre.cs#L30) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [31](Cuadre.cs#L31) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [32](Cuadre.cs#L32) | Imprime `$"\nVentas de: {usuario}"`. |
| [33](Cuadre.cs#L33) | Imprime `$"Fecha: {fecha}"`. |
| [34](Cuadre.cs#L34) | Imprime `"\n--------------------------------------------"`. |
| [35](Cuadre.cs#L35) | Repite el bloque mientras `true` se cumple. |
| [37](Cuadre.cs#L37) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [38](Cuadre.cs#L38) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [40](Cuadre.cs#L40) | Guarda `lineaLeida1` en `linea`. |
| [42](Cuadre.cs#L42) | Toma esta rama si `lineaLeida1 == null` se cumple. |
| [44](Cuadre.cs#L44) | Sale del ciclo o de la alternativa actual. |
| [46](Cuadre.cs#L46) | Toma esta rama si `linea.Length >= 84` se cumple. |
| [49](Cuadre.cs#L49) | Toma esta rama si `(linea.IndexOf(usuario + " (") == 12) && (linea.Substring(69, 10) == fecha)` se cumple. |
| [52](Cuadre.cs#L52) | Guarda `int.Parse(linea.Substring(0, 12))` en `recibo`. |
| [53](Cuadre.cs#L53) | Guarda `linea.Substring(39, 30)` en `cliente`. |
| [54](Cuadre.cs#L54) | Guarda `double.Parse(linea.Substring(83))` en `monto`. |
| [55](Cuadre.cs#L55) | Imprime `$"# de Recibo: {recibo}"`. |
| [56](Cuadre.cs#L56) | Imprime `$"Cliente: {cliente}"`. |
| [57](Cuadre.cs#L57) | Imprime `$"Total: RD$ {monto:F2}"`. |
| [58](Cuadre.cs#L58) | Imprime `"--------------------------------------------"`. |
| [60](Cuadre.cs#L60) | Añade al valor anterior de `totalVendido` la expresión `monto`. |
| [61](Cuadre.cs#L61) | Incrementa `cantidadVentas` en una unidad. |
| [66](Cuadre.cs#L66) | Toma esta rama si `cantidadVentas > 0` se cumple. |
| [68](Cuadre.cs#L68) | Imprime `$"\nCantidad de ventas: {cantidadVentas}"`. |
| [69](Cuadre.cs#L69) | Imprime `$"TOTAL VENDIDO: RD$ {totalVendido:F2}"`. |
| [71](Cuadre.cs#L71) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [73](Cuadre.cs#L73) | Imprime `"\nNo se encontraron ventas de este usuario en esa fecha."`. |
| [76](Cuadre.cs#L76) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [77](Cuadre.cs#L77) | Termina aquí la función y devuelve `0`. |

<a id="cuadre-l80"></a>

| Línea | Qué hace |
|---:|---|
| [80](Cuadre.cs#L80) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [82](Cuadre.cs#L82) | Intenta la operación que puede fallar. |
| [83](Cuadre.cs#L83) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [Sistemadeventas.cs](Sistemadeventas.cs)

Sigue validarUsuario, cargarMenu, mostrarNegocio, mostrarMenu, obtenerPerfume en el programa y observa la salida «Usuario».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Entrega/Sistemadeventas.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 3 1 0 2 0 ↵ Ana Ruiz ↵ 000`.

Líneas [1–14](Sistemadeventas.cs#L1): `// Sigue validarUsuario, cargarMenu, mostrarNegocio, mostrarMenu, obtenerPerfume en el programa y observa la salida «Usuario».`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 1](../AccMashEtapa6.cs#L1); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l1).

Líneas [15–97](Sistemadeventas.cs#L15): `static int Main()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 15](../AccMashEtapa6.cs#L15); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l15).

Líneas [98–166](Sistemadeventas.cs#L98): `static bool validarUsuario()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 105](../AccMashEtapa6.cs#L105); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l105).

Líneas [167–246](Sistemadeventas.cs#L167): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [247–254](Sistemadeventas.cs#L247): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [255–268](Sistemadeventas.cs#L255): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [269–277](Sistemadeventas.cs#L269): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [278–286](Sistemadeventas.cs#L278): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [287–293](Sistemadeventas.cs#L287): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [294–303](Sistemadeventas.cs#L294): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l305).

<a id="sistemadeventas-l304"></a>

| Línea | Qué hace |
|---:|---|
| [304](Sistemadeventas.cs#L304) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [306](Sistemadeventas.cs#L306) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [309–346](Sistemadeventas.cs#L309): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [347–392](Sistemadeventas.cs#L347): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l358).

Líneas [393–440](Sistemadeventas.cs#L393): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [441–500](Sistemadeventas.cs#L441): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [501–519](Sistemadeventas.cs#L501): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l512).

Líneas [520–529](Sistemadeventas.cs#L520): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="sistemadeventas-l530"></a>

| Línea | Qué hace |
|---:|---|
| [530](Sistemadeventas.cs#L530) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [531–540](Sistemadeventas.cs#L531): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l542).

<a id="sistemadeventas-l541"></a>

| Línea | Qué hace |
|---:|---|
| [541](Sistemadeventas.cs#L541) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [543](Sistemadeventas.cs#L543) | Intenta la operación que puede fallar. |
| [544](Sistemadeventas.cs#L544) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="sistemadeventas-l546"></a>

| Línea | Qué hace |
|---:|---|
| [546](Sistemadeventas.cs#L546) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [548](Sistemadeventas.cs#L548) | Intenta la operación que puede fallar. |
| [549](Sistemadeventas.cs#L549) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="sistemadeventas-l551"></a>

| Línea | Qué hace |
|---:|---|
| [551](Sistemadeventas.cs#L551) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [553](Sistemadeventas.cs#L553) | Intenta la operación que puede fallar. |
| [554](Sistemadeventas.cs#L554) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
