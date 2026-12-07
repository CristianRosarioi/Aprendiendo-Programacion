# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [14_Devoluciones_Con_Inventario.cs](14_Devoluciones_Con_Inventario.cs)

VERSION 10 - PANEL DE ADMINISTRACION COMPLETO. A diferencia de la etapa 6, el Dueno puede agregar, cambiar y eliminar productos, manejar existencias y precios, crear/editar usuarios, ver reportes, consultar ventas y clientes. El Vendedor solo vende y consulta el inventario. Ambos pueden cambiar su propia clave. Los datos siguen en archivos .txt.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/14_Devoluciones_Con_Inventario/14_Devoluciones_Con_Inventario.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 1 ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000 ↵ 10 ↵ 1 ↵ 1 ↵ 1 ↵ 0`.

Líneas [1–20](14_Devoluciones_Con_Inventario.cs#L1): `// VERSION 10 - PANEL DE ADMINISTRACION COMPLETO. A diferencia de la etapa 6, el Dueno puede agregar, cambiar y eliminar productos, manejar existencias y precios, crear/editar usuarios, ver reportes, consultar ventas y clientes. El Vendedor solo vende y consulta el inventario. Ambos pueden cambiar su propia clave. Los datos siguen en archivos .txt.`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 1](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L1); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l1).

Líneas [21–47](14_Devoluciones_Con_Inventario.cs#L21): `static int Main()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 21](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L21); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l21).

Líneas [48–80](14_Devoluciones_Con_Inventario.cs#L48): `static int leerEntero(string mensaje, int minimo, int maximo)`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 48](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L48); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l48).

Líneas [81–113](14_Devoluciones_Con_Inventario.cs#L81): `static double leerPrecio(string mensaje)`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 81](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L81); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l81).

Líneas [114–129](14_Devoluciones_Con_Inventario.cs#L114): `static string leerTexto(string mensaje, int maximo)`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 114](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L114); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l114).

Líneas [130–201](14_Devoluciones_Con_Inventario.cs#L130): `static bool cargarUsuarios()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 130](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L130); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l130).

Líneas [202–220](14_Devoluciones_Con_Inventario.cs#L202): `static bool guardarUsuarios()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 202](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L202); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l202).

Líneas [221–232](14_Devoluciones_Con_Inventario.cs#L221): `static int buscarUsuario(string nombre)`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 221](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L221); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l221).

Líneas [233–245](14_Devoluciones_Con_Inventario.cs#L233): `static int contarDuenos()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 233](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L233); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l233).

Líneas [246–270](14_Devoluciones_Con_Inventario.cs#L246): `static bool validarUsuario()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 246](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L246); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l246).

Líneas [271–350](14_Devoluciones_Con_Inventario.cs#L271): `static bool cargarMenu()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 271](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L271); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l271).

Líneas [351–408](14_Devoluciones_Con_Inventario.cs#L351): `static bool cargarInventario()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 351](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L351); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l351).

Líneas [409–426](14_Devoluciones_Con_Inventario.cs#L409): `static bool guardarInventario()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 409](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L409); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l409).

Líneas [427–444](14_Devoluciones_Con_Inventario.cs#L427): `static bool guardarMenuArchivo()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 427](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L427); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l427).

Líneas [445–454](14_Devoluciones_Con_Inventario.cs#L445): `static void registrarAccion(string accion)`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 445](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L445); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l445).

<a id="14-devoluciones-con-inventario-l455"></a>

| Línea | Qué hace |
|---:|---|
| [455](14_Devoluciones_Con_Inventario.cs#L455) | Define `menuPrincipal` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [457](14_Devoluciones_Con_Inventario.cs#L457) | Guarda `0` en `opcion`. |
| [458](14_Devoluciones_Con_Inventario.cs#L458) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [460](14_Devoluciones_Con_Inventario.cs#L460) | Imprime `"\n============= MENU PRINCIPAL ============="`. |
| [461](14_Devoluciones_Con_Inventario.cs#L461) | Imprime `$"Usuario: {usuarioActivo} \| Perfil: {perfilActivo}"`. |
| [462](14_Devoluciones_Con_Inventario.cs#L462) | Imprime `"1. Realizar una venta"`. |
| [463](14_Devoluciones_Con_Inventario.cs#L463) | Imprime `"2. Ver productos y existencias"`. |
| [464](14_Devoluciones_Con_Inventario.cs#L464) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [466](14_Devoluciones_Con_Inventario.cs#L466) | Imprime `"3. Administrar productos e inventario"`. |
| [467](14_Devoluciones_Con_Inventario.cs#L467) | Imprime `"4. Administrar usuarios"`. |
| [468](14_Devoluciones_Con_Inventario.cs#L468) | Imprime `"5. Consultar historial de ventas"`. |
| [469](14_Devoluciones_Con_Inventario.cs#L469) | Imprime `"6. Reporte de ventas"`. |
| [470](14_Devoluciones_Con_Inventario.cs#L470) | Imprime `"7. Buscar venta por recibo"`. |
| [471](14_Devoluciones_Con_Inventario.cs#L471) | Imprime `"8. Consultar clientes"`. |
| [473](14_Devoluciones_Con_Inventario.cs#L473) | Imprime `"9. Cambiar mi propia clave"`. |
| [474](14_Devoluciones_Con_Inventario.cs#L474) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [476](14_Devoluciones_Con_Inventario.cs#L476) | Imprime `"10. Registrar devolucion"`. |
| [478](14_Devoluciones_Con_Inventario.cs#L478) | Imprime `"0. Cerrar sesion"`. |
| [479](14_Devoluciones_Con_Inventario.cs#L479) | Guarda `leerEntero("Seleccione una opcion: ", 0, 10)` en `opcion`. |
| [480](14_Devoluciones_Con_Inventario.cs#L480) | Toma esta rama si `(((opcion >= 3) && (opcion <= 8)) \|\| (opcion == 10)) && (perfilActivo != "Dueno")` se cumple. |
| [482](14_Devoluciones_Con_Inventario.cs#L482) | Imprime `"Acceso denegado. Solo el Dueno puede administrar."`. |
| [483](14_Devoluciones_Con_Inventario.cs#L483) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [485](14_Devoluciones_Con_Inventario.cs#L485) | Toma esta rama si `opcion == 1` se cumple. |
| [487](14_Devoluciones_Con_Inventario.cs#L487) | Ejecuta `realizarVenta()` con los valores disponibles en este punto. |
| [489](14_Devoluciones_Con_Inventario.cs#L489) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [491](14_Devoluciones_Con_Inventario.cs#L491) | Ejecuta `mostrarInventario()` con los valores disponibles en este punto. |
| [493](14_Devoluciones_Con_Inventario.cs#L493) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [495](14_Devoluciones_Con_Inventario.cs#L495) | Ejecuta `administrarProductos()` con los valores disponibles en este punto. |
| [497](14_Devoluciones_Con_Inventario.cs#L497) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [499](14_Devoluciones_Con_Inventario.cs#L499) | Ejecuta `administrarUsuarios()` con los valores disponibles en este punto. |
| [501](14_Devoluciones_Con_Inventario.cs#L501) | Toma esta rama si `if (opcion == 5)` se cumple. |
| [503](14_Devoluciones_Con_Inventario.cs#L503) | Ejecuta `consultarVentas()` con los valores disponibles en este punto. |
| [505](14_Devoluciones_Con_Inventario.cs#L505) | Toma esta rama si `if (opcion == 6)` se cumple. |
| [507](14_Devoluciones_Con_Inventario.cs#L507) | Ejecuta `reporteVentas()` con los valores disponibles en este punto. |
| [509](14_Devoluciones_Con_Inventario.cs#L509) | Toma esta rama si `if (opcion == 7)` se cumple. |
| [511](14_Devoluciones_Con_Inventario.cs#L511) | Ejecuta `buscarVenta()` con los valores disponibles en este punto. |
| [513](14_Devoluciones_Con_Inventario.cs#L513) | Toma esta rama si `if (opcion == 8)` se cumple. |
| [515](14_Devoluciones_Con_Inventario.cs#L515) | Ejecuta `consultarClientes()` con los valores disponibles en este punto. |
| [517](14_Devoluciones_Con_Inventario.cs#L517) | Toma esta rama si `if (opcion == 9)` se cumple. |
| [519](14_Devoluciones_Con_Inventario.cs#L519) | Ejecuta `cambiarMiClave()` con los valores disponibles en este punto. |
| [521](14_Devoluciones_Con_Inventario.cs#L521) | Toma esta rama si `if (opcion == 10)` se cumple. |
| [523](14_Devoluciones_Con_Inventario.cs#L523) | Ejecuta `registrarDevolucion()` con los valores disponibles en este punto. |
| [525](14_Devoluciones_Con_Inventario.cs#L525) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [527](14_Devoluciones_Con_Inventario.cs#L527) | Imprime `"Sesion finalizada."`. |
| [530](14_Devoluciones_Con_Inventario.cs#L530) | Repite el bloque mientras `opcion != 0` se cumple. |

<a id="14-devoluciones-con-inventario-l533"></a>

| Línea | Qué hace |
|---:|---|
| [533](14_Devoluciones_Con_Inventario.cs#L533) | Define `realizarVenta` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [535](14_Devoluciones_Con_Inventario.cs#L535) | Toma esta rama si `totalProductos == 0` se cumple. |
| [537](14_Devoluciones_Con_Inventario.cs#L537) | Imprime `"No hay productos disponibles."`. |
| [538](14_Devoluciones_Con_Inventario.cs#L538) | Termina aquí la función. |
| [540](14_Devoluciones_Con_Inventario.cs#L540) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [541](14_Devoluciones_Con_Inventario.cs#L541) | Guarda `0` en `opcion`. |
| [542](14_Devoluciones_Con_Inventario.cs#L542) | Guarda `0` en `cantidad`. |
| [543](14_Devoluciones_Con_Inventario.cs#L543) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [545](14_Devoluciones_Con_Inventario.cs#L545) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [546](14_Devoluciones_Con_Inventario.cs#L546) | Guarda `leerEntero("\nSeleccione una opcion: ", 0, totalProductos)` en `opcion`. |
| [547](14_Devoluciones_Con_Inventario.cs#L547) | Toma esta rama si `opcion != 0` se cumple. |
| [549](14_Devoluciones_Con_Inventario.cs#L549) | Guarda `existencias[opcion - 1] - cantidades[opcion - 1]` en `disponible`. |
| [550](14_Devoluciones_Con_Inventario.cs#L550) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [551](14_Devoluciones_Con_Inventario.cs#L551) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [552](14_Devoluciones_Con_Inventario.cs#L552) | Imprime `$"Unidades disponibles: {disponible}"`. |
| [553](14_Devoluciones_Con_Inventario.cs#L553) | Toma esta rama si `disponible == 0` se cumple. |
| [555](14_Devoluciones_Con_Inventario.cs#L555) | Imprime `"No hay suficientes unidades de este producto."`. |
| [556](14_Devoluciones_Con_Inventario.cs#L556) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [558](14_Devoluciones_Con_Inventario.cs#L558) | Guarda `leerEntero("Cantidad que desea comprar: ", 1, disponible)` en `cantidad`. |
| [559](14_Devoluciones_Con_Inventario.cs#L559) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [560](14_Devoluciones_Con_Inventario.cs#L560) | Imprime `"\nProducto agregado a su pedido."`. |
| [561](14_Devoluciones_Con_Inventario.cs#L561) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [564](14_Devoluciones_Con_Inventario.cs#L564) | Repite el bloque mientras `opcion != 0` se cumple. |
| [565](14_Devoluciones_Con_Inventario.cs#L565) | Guarda `0` en `totalUnidades`. |
| [566](14_Devoluciones_Con_Inventario.cs#L566) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [568](14_Devoluciones_Con_Inventario.cs#L568) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [570](14_Devoluciones_Con_Inventario.cs#L570) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [572](14_Devoluciones_Con_Inventario.cs#L572) | Imprime `"No se realizo ninguna compra."`. |
| [573](14_Devoluciones_Con_Inventario.cs#L573) | Termina aquí la función. |
| [575](14_Devoluciones_Con_Inventario.cs#L575) | Guarda `leerTexto("\nIntroduzca el nombre del cliente: ", 29)` en `nombreCliente`. |
| [576](14_Devoluciones_Con_Inventario.cs#L576) | Guarda `leerTexto("Introduzca el numero de telefono: ", 30)` en `telefonoCliente`. |
| [577](14_Devoluciones_Con_Inventario.cs#L577) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [578](14_Devoluciones_Con_Inventario.cs#L578) | Guarda `obtenerFecha()` en `fecha`. |
| [579](14_Devoluciones_Con_Inventario.cs#L579) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [581](14_Devoluciones_Con_Inventario.cs#L581) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [583](14_Devoluciones_Con_Inventario.cs#L583) | Resta del valor anterior de `existencias[i]` la expresión `cantidades[i]`. |
| [585](14_Devoluciones_Con_Inventario.cs#L585) | Toma esta rama si `!(guardarInventario())` se cumple. |
| [587](14_Devoluciones_Con_Inventario.cs#L587) | Imprime `"No se pudo actualizar el inventario. Venta cancelada."`. |
| [588](14_Devoluciones_Con_Inventario.cs#L588) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [590](14_Devoluciones_Con_Inventario.cs#L590) | Añade al valor anterior de `existencias[i]` la expresión `cantidades[i]`. |
| [592](14_Devoluciones_Con_Inventario.cs#L592) | Termina aquí la función. |
| [595](14_Devoluciones_Con_Inventario.cs#L595) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [598](14_Devoluciones_Con_Inventario.cs#L598) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [600](14_Devoluciones_Con_Inventario.cs#L600) | Añade al valor anterior de `existencias[i]` la expresión `cantidades[i]`. |
| [602](14_Devoluciones_Con_Inventario.cs#L602) | Ejecuta `guardarInventario()` con los valores disponibles en este punto. |
| [603](14_Devoluciones_Con_Inventario.cs#L603) | Imprime `"La venta no fue registrada."`. |
| [604](14_Devoluciones_Con_Inventario.cs#L604) | Termina aquí la función. |
| [608](14_Devoluciones_Con_Inventario.cs#L608) | Toma esta rama si `!(guardarDetalleVenta(numeroRecibo, cantidades))` se cumple. |
| [610](14_Devoluciones_Con_Inventario.cs#L610) | Imprime `"AVISO: sin detalle guardado; no se podra devolver esta venta."`. |
| [612](14_Devoluciones_Con_Inventario.cs#L612) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [613](14_Devoluciones_Con_Inventario.cs#L613) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [614](14_Devoluciones_Con_Inventario.cs#L614) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [615](14_Devoluciones_Con_Inventario.cs#L615) | Ejecuta `registrarAccion("Realizo una venta")` con los valores disponibles en este punto. |

Líneas [618–628](14_Devoluciones_Con_Inventario.cs#L618): `static void mostrarInventario()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 604](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L604); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l604).

Líneas [629–646](14_Devoluciones_Con_Inventario.cs#L629): `static void mostrarExistenciasBajas()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 615](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L615); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l615).

Líneas [647–659](14_Devoluciones_Con_Inventario.cs#L647): `static void mostrarValorInventario()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 633](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L633); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l633).

Líneas [660–834](14_Devoluciones_Con_Inventario.cs#L660): `static void administrarProductos()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 646](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L646); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l646).

Líneas [835–843](14_Devoluciones_Con_Inventario.cs#L835): `static void listarUsuarios()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 821](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L821); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l821).

Líneas [844–963](14_Devoluciones_Con_Inventario.cs#L844): `static void administrarUsuarios()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 830](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L830); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l830).

Líneas [964–991](14_Devoluciones_Con_Inventario.cs#L964): `static void cambiarMiClave()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 950](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L950); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l950).

Líneas [992–1022](14_Devoluciones_Con_Inventario.cs#L992): `static void consultarVentas()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 978](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L978); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l978).

Líneas [1023–1071](14_Devoluciones_Con_Inventario.cs#L1023): `static void buscarVenta()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 1009](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L1009); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l1009).

Líneas [1072–1118](14_Devoluciones_Con_Inventario.cs#L1072): `static void reporteVentas()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 1058](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L1058); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l1058).

Líneas [1119–1149](14_Devoluciones_Con_Inventario.cs#L1119): `static void consultarClientes()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 1105](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L1105); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l1105).

Líneas [1150–1157](14_Devoluciones_Con_Inventario.cs#L1150): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [1158–1171](14_Devoluciones_Con_Inventario.cs#L1158): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [1172–1180](14_Devoluciones_Con_Inventario.cs#L1172): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [1181–1189](14_Devoluciones_Con_Inventario.cs#L1181): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [1190–1196](14_Devoluciones_Con_Inventario.cs#L1190): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [1197–1206](14_Devoluciones_Con_Inventario.cs#L1197): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="14-devoluciones-con-inventario-l1207"></a>

| Línea | Qué hace |
|---:|---|
| [1207](14_Devoluciones_Con_Inventario.cs#L1207) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [1209](14_Devoluciones_Con_Inventario.cs#L1209) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [1212–1249](14_Devoluciones_Con_Inventario.cs#L1212): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 1198](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L1198); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l1198).

Líneas [1250–1295](14_Devoluciones_Con_Inventario.cs#L1250): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 1236](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L1236); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l1236).

Líneas [1296–1343](14_Devoluciones_Con_Inventario.cs#L1296): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [1344–1403](14_Devoluciones_Con_Inventario.cs#L1344): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [1404–1422](14_Devoluciones_Con_Inventario.cs#L1404): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

<a id="14-devoluciones-con-inventario-l1423"></a>

| Línea | Qué hace |
|---:|---|
| [1423](14_Devoluciones_Con_Inventario.cs#L1423) | Define `guardarDetalleVenta` con los parámetros `int numeroRecibo, int[] cantidades`. El cuerpo se ejecuta al invocarla. |
| [1425](14_Devoluciones_Con_Inventario.cs#L1425) | Guarda `Abrir_a("detalle_ventas.txt")` en `archivo`. |
| [1426](14_Devoluciones_Con_Inventario.cs#L1426) | Toma esta rama si `archivo == null` se cumple. |
| [1428](14_Devoluciones_Con_Inventario.cs#L1428) | Imprime `"No se pudo abrir detalle_ventas.txt"`. |
| [1429](14_Devoluciones_Con_Inventario.cs#L1429) | Termina aquí la función y devuelve `false`. |
| [1431](14_Devoluciones_Con_Inventario.cs#L1431) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [1433](14_Devoluciones_Con_Inventario.cs#L1433) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [1435](14_Devoluciones_Con_Inventario.cs#L1435) | Ejecuta `archivo!.Write($"{numeroRecibo}\n")` con los valores disponibles en este punto. |
| [1436](14_Devoluciones_Con_Inventario.cs#L1436) | Ejecuta `archivo!.Write($"{nombresPerfumes[i]}\n")` con los valores disponibles en este punto. |
| [1437](14_Devoluciones_Con_Inventario.cs#L1437) | Ejecuta `archivo!.Write($"{cantidades[i]}\n")` con los valores disponibles en este punto. |
| [1438](14_Devoluciones_Con_Inventario.cs#L1438) | Ejecuta `archivo!.Write($"{preciosPerfumes[i]:F2}\n")` con los valores disponibles en este punto. |
| [1439](14_Devoluciones_Con_Inventario.cs#L1439) | Ejecuta `archivo!.Write("\n")` con los valores disponibles en este punto. |
| [1442](14_Devoluciones_Con_Inventario.cs#L1442) | Guarda `archivo != null` en `correcto`. |
| [1443](14_Devoluciones_Con_Inventario.cs#L1443) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [1444](14_Devoluciones_Con_Inventario.cs#L1444) | Termina aquí la función y devuelve `correcto`. |

<a id="14-devoluciones-con-inventario-l1447"></a>

| Línea | Qué hace |
|---:|---|
| [1447](14_Devoluciones_Con_Inventario.cs#L1447) | Define `registrarDevolucion` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [1449](14_Devoluciones_Con_Inventario.cs#L1449) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [1451](14_Devoluciones_Con_Inventario.cs#L1451) | Imprime `"Acceso denegado. Solo el Dueno puede registrar devoluciones."`. |
| [1452](14_Devoluciones_Con_Inventario.cs#L1452) | Termina aquí la función. |
| [1454](14_Devoluciones_Con_Inventario.cs#L1454) | Guarda `leerEntero("Numero de recibo a devolver: ", 1, 1000000)` en `numeroRecibo`. |
| [1455](14_Devoluciones_Con_Inventario.cs#L1455) | Guarda `new int[MAX_PRODUCTOS]` en `vendidos`. |
| [1456](14_Devoluciones_Con_Inventario.cs#L1456) | Guarda `new int[MAX_PRODUCTOS]` en `devueltos`. |
| [1457](14_Devoluciones_Con_Inventario.cs#L1457) | Guarda `new double[MAX_PRODUCTOS]` en `precioVenta`. |
| [1459](14_Devoluciones_Con_Inventario.cs#L1459) | Guarda `Abrir_r("detalle_ventas.txt")` en `detalle`. |
| [1460](14_Devoluciones_Con_Inventario.cs#L1460) | Toma esta rama si `detalle == null` se cumple. |
| [1462](14_Devoluciones_Con_Inventario.cs#L1462) | Imprime `"No existe detalle_ventas.txt. Primero registra una venta."`. |
| [1463](14_Devoluciones_Con_Inventario.cs#L1463) | Termina aquí la función. |
| [1465](14_Devoluciones_Con_Inventario.cs#L1465) | Guarda `0` en `numero`. |
| [1466](14_Devoluciones_Con_Inventario.cs#L1466) | Guarda `0` en `cantidad`. |
| [1467](14_Devoluciones_Con_Inventario.cs#L1467) | Guarda `""` en `nombre`. |
| [1468](14_Devoluciones_Con_Inventario.cs#L1468) | Guarda `""` en `separador`. |
| [1469](14_Devoluciones_Con_Inventario.cs#L1469) | Guarda `0` en `precio`. |
| [1470](14_Devoluciones_Con_Inventario.cs#L1470) | Repite el bloque mientras `true` se cumple. |
| [1472](14_Devoluciones_Con_Inventario.cs#L1472) | Guarda `true` en `datoValido17`. |
| [1473](14_Devoluciones_Con_Inventario.cs#L1473) | Intenta la operación que puede fallar. |
| [1475](14_Devoluciones_Con_Inventario.cs#L1475) | Guarda `int.Parse(PalabraArchivo(detalle))` en `numero`. |
| [1477](14_Devoluciones_Con_Inventario.cs#L1477) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [1479](14_Devoluciones_Con_Inventario.cs#L1479) | Guarda `false` en `datoValido17`. |
| [1481](14_Devoluciones_Con_Inventario.cs#L1481) | Toma esta rama si `!(datoValido17)` se cumple. |
| [1483](14_Devoluciones_Con_Inventario.cs#L1483) | Sale del ciclo o de la alternativa actual. |
| [1485](14_Devoluciones_Con_Inventario.cs#L1485) | Ejecuta `detalle?.ReadLine()` con los valores disponibles en este punto. |
| [1486](14_Devoluciones_Con_Inventario.cs#L1486) | Guarda `detalle?.ReadLine()` en `lineaLeida18`. |
| [1487](14_Devoluciones_Con_Inventario.cs#L1487) | Toma esta rama si `lineaLeida18 != null` se cumple. |
| [1489](14_Devoluciones_Con_Inventario.cs#L1489) | Guarda `lineaLeida18` en `nombre`. |
| [1491](14_Devoluciones_Con_Inventario.cs#L1491) | Toma esta rama si `lineaLeida18 == null` se cumple. |
| [1493](14_Devoluciones_Con_Inventario.cs#L1493) | Sale del ciclo o de la alternativa actual. |
| [1495](14_Devoluciones_Con_Inventario.cs#L1495) | Guarda `true` en `datoValido19`. |
| [1496](14_Devoluciones_Con_Inventario.cs#L1496) | Intenta la operación que puede fallar. |
| [1498](14_Devoluciones_Con_Inventario.cs#L1498) | Guarda `int.Parse(PalabraArchivo(detalle))` en `cantidad`. |
| [1500](14_Devoluciones_Con_Inventario.cs#L1500) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [1502](14_Devoluciones_Con_Inventario.cs#L1502) | Guarda `false` en `datoValido19`. |
| [1504](14_Devoluciones_Con_Inventario.cs#L1504) | Toma esta rama si `!(datoValido19)` se cumple. |
| [1506](14_Devoluciones_Con_Inventario.cs#L1506) | Sale del ciclo o de la alternativa actual. |
| [1508](14_Devoluciones_Con_Inventario.cs#L1508) | Ejecuta `detalle?.ReadLine()` con los valores disponibles en este punto. |
| [1509](14_Devoluciones_Con_Inventario.cs#L1509) | Guarda `true` en `datoValido20`. |
| [1510](14_Devoluciones_Con_Inventario.cs#L1510) | Intenta la operación que puede fallar. |
| [1512](14_Devoluciones_Con_Inventario.cs#L1512) | Guarda `double.Parse(PalabraArchivo(detalle))` en `precio`. |
| [1514](14_Devoluciones_Con_Inventario.cs#L1514) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [1516](14_Devoluciones_Con_Inventario.cs#L1516) | Guarda `false` en `datoValido20`. |
| [1518](14_Devoluciones_Con_Inventario.cs#L1518) | Toma esta rama si `!(datoValido20)` se cumple. |
| [1520](14_Devoluciones_Con_Inventario.cs#L1520) | Sale del ciclo o de la alternativa actual. |
| [1522](14_Devoluciones_Con_Inventario.cs#L1522) | Ejecuta `detalle?.ReadLine()` con los valores disponibles en este punto. |
| [1523](14_Devoluciones_Con_Inventario.cs#L1523) | Guarda `(detalle?.ReadLine() ?? "")` en `separador`. |
| [1524](14_Devoluciones_Con_Inventario.cs#L1524) | Toma esta rama si `numero == numeroRecibo` se cumple. |
| [1526](14_Devoluciones_Con_Inventario.cs#L1526) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [1528](14_Devoluciones_Con_Inventario.cs#L1528) | Toma esta rama si `nombresPerfumes[i] == nombre` se cumple. |
| [1530](14_Devoluciones_Con_Inventario.cs#L1530) | Añade al valor anterior de `vendidos[i]` la expresión `cantidad`. |
| [1531](14_Devoluciones_Con_Inventario.cs#L1531) | Guarda `precio` en `precioVenta[i]`. |
| [1536](14_Devoluciones_Con_Inventario.cs#L1536) | Ejecuta `detalle?.Dispose()` con los valores disponibles en este punto. |
| [1538](14_Devoluciones_Con_Inventario.cs#L1538) | Guarda `Abrir_r("devoluciones.txt")` en `historial`. |
| [1539](14_Devoluciones_Con_Inventario.cs#L1539) | Toma esta rama si `historial != null` se cumple. |
| [1541](14_Devoluciones_Con_Inventario.cs#L1541) | Guarda `0` en `importe`. |
| [1542](14_Devoluciones_Con_Inventario.cs#L1542) | Repite el bloque mientras `true` se cumple. |
| [1544](14_Devoluciones_Con_Inventario.cs#L1544) | Guarda `true` en `datoValido21`. |
| [1545](14_Devoluciones_Con_Inventario.cs#L1545) | Intenta la operación que puede fallar. |
| [1547](14_Devoluciones_Con_Inventario.cs#L1547) | Guarda `int.Parse(PalabraArchivo(historial))` en `numero`. |
| [1549](14_Devoluciones_Con_Inventario.cs#L1549) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [1551](14_Devoluciones_Con_Inventario.cs#L1551) | Guarda `false` en `datoValido21`. |
| [1553](14_Devoluciones_Con_Inventario.cs#L1553) | Toma esta rama si `!(datoValido21)` se cumple. |
| [1555](14_Devoluciones_Con_Inventario.cs#L1555) | Sale del ciclo o de la alternativa actual. |
| [1557](14_Devoluciones_Con_Inventario.cs#L1557) | Ejecuta `historial?.ReadLine()` con los valores disponibles en este punto. |
| [1558](14_Devoluciones_Con_Inventario.cs#L1558) | Guarda `historial?.ReadLine()` en `lineaLeida22`. |
| [1559](14_Devoluciones_Con_Inventario.cs#L1559) | Toma esta rama si `lineaLeida22 != null` se cumple. |
| [1561](14_Devoluciones_Con_Inventario.cs#L1561) | Guarda `lineaLeida22` en `nombre`. |
| [1563](14_Devoluciones_Con_Inventario.cs#L1563) | Toma esta rama si `lineaLeida22 == null` se cumple. |
| [1565](14_Devoluciones_Con_Inventario.cs#L1565) | Sale del ciclo o de la alternativa actual. |
| [1567](14_Devoluciones_Con_Inventario.cs#L1567) | Guarda `true` en `datoValido23`. |
| [1568](14_Devoluciones_Con_Inventario.cs#L1568) | Intenta la operación que puede fallar. |
| [1570](14_Devoluciones_Con_Inventario.cs#L1570) | Guarda `int.Parse(PalabraArchivo(historial))` en `cantidad`. |
| [1572](14_Devoluciones_Con_Inventario.cs#L1572) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [1574](14_Devoluciones_Con_Inventario.cs#L1574) | Guarda `false` en `datoValido23`. |
| [1576](14_Devoluciones_Con_Inventario.cs#L1576) | Toma esta rama si `!(datoValido23)` se cumple. |
| [1578](14_Devoluciones_Con_Inventario.cs#L1578) | Sale del ciclo o de la alternativa actual. |
| [1580](14_Devoluciones_Con_Inventario.cs#L1580) | Ejecuta `historial?.ReadLine()` con los valores disponibles en este punto. |
| [1581](14_Devoluciones_Con_Inventario.cs#L1581) | Guarda `true` en `datoValido24`. |
| [1582](14_Devoluciones_Con_Inventario.cs#L1582) | Intenta la operación que puede fallar. |
| [1584](14_Devoluciones_Con_Inventario.cs#L1584) | Guarda `double.Parse(PalabraArchivo(historial))` en `importe`. |
| [1586](14_Devoluciones_Con_Inventario.cs#L1586) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [1588](14_Devoluciones_Con_Inventario.cs#L1588) | Guarda `false` en `datoValido24`. |
| [1590](14_Devoluciones_Con_Inventario.cs#L1590) | Toma esta rama si `!(datoValido24)` se cumple. |
| [1592](14_Devoluciones_Con_Inventario.cs#L1592) | Sale del ciclo o de la alternativa actual. |
| [1594](14_Devoluciones_Con_Inventario.cs#L1594) | Ejecuta `historial?.ReadLine()` con los valores disponibles en este punto. |
| [1595](14_Devoluciones_Con_Inventario.cs#L1595) | Guarda `(historial?.ReadLine() ?? "")` en `separador`. |
| [1596](14_Devoluciones_Con_Inventario.cs#L1596) | Toma esta rama si `numero == numeroRecibo` se cumple. |
| [1598](14_Devoluciones_Con_Inventario.cs#L1598) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [1600](14_Devoluciones_Con_Inventario.cs#L1600) | Toma esta rama si `nombresPerfumes[i] == nombre` se cumple. |
| [1602](14_Devoluciones_Con_Inventario.cs#L1602) | Añade al valor anterior de `devueltos[i]` la expresión `cantidad`. |
| [1607](14_Devoluciones_Con_Inventario.cs#L1607) | Ejecuta `historial?.Dispose()` con los valores disponibles en este punto. |
| [1609](14_Devoluciones_Con_Inventario.cs#L1609) | Guarda `false` en `hayPendientes`. |
| [1610](14_Devoluciones_Con_Inventario.cs#L1610) | Imprime `"\nARTICULOS QUE TODAVIA PUEDEN DEVOLVERSE:"`. |
| [1611](14_Devoluciones_Con_Inventario.cs#L1611) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [1613](14_Devoluciones_Con_Inventario.cs#L1613) | Guarda `vendidos[i] - devueltos[i]` en `pendienteFila`. |
| [1614](14_Devoluciones_Con_Inventario.cs#L1614) | Toma esta rama si `pendienteFila > 0` se cumple. |
| [1616](14_Devoluciones_Con_Inventario.cs#L1616) | Imprime `$"{i + 1}. {nombresPerfumes[i]} \| Pendiente: {pendienteFila}"`. |
| [1617](14_Devoluciones_Con_Inventario.cs#L1617) | Guarda `true` en `hayPendientes`. |
| [1620](14_Devoluciones_Con_Inventario.cs#L1620) | Toma esta rama si `!(hayPendientes)` se cumple. |
| [1622](14_Devoluciones_Con_Inventario.cs#L1622) | Imprime `"Recibo no encontrado, sin detalles, o ya devuelto completamente."`. |
| [1623](14_Devoluciones_Con_Inventario.cs#L1623) | Termina aquí la función. |
| [1625](14_Devoluciones_Con_Inventario.cs#L1625) | Guarda `leerEntero("Numero del producto a devolver (0 cancela): ", 0, totalProductos)` en `producto`. |
| [1626](14_Devoluciones_Con_Inventario.cs#L1626) | Toma esta rama si `producto == 0` se cumple. |
| [1628](14_Devoluciones_Con_Inventario.cs#L1628) | Termina aquí la función. |
| [1630](14_Devoluciones_Con_Inventario.cs#L1630) | Guarda `producto - 1` en `indice`. |
| [1631](14_Devoluciones_Con_Inventario.cs#L1631) | Guarda `vendidos[indice] - devueltos[indice]` en `pendiente`. |
| [1632](14_Devoluciones_Con_Inventario.cs#L1632) | Toma esta rama si `pendiente <= 0` se cumple. |
| [1634](14_Devoluciones_Con_Inventario.cs#L1634) | Imprime `"Ese producto no tiene unidades pendientes en el recibo."`. |
| [1635](14_Devoluciones_Con_Inventario.cs#L1635) | Termina aquí la función. |
| [1637](14_Devoluciones_Con_Inventario.cs#L1637) | Guarda `leerEntero("Cantidad a devolver: ", 1, pendiente)` en `devolver`. |
| [1638](14_Devoluciones_Con_Inventario.cs#L1638) | Guarda `devolver * precioVenta[indice] * 1.18` en `reembolso`. |
| [1639](14_Devoluciones_Con_Inventario.cs#L1639) | Imprime `$"Reembolso con ITBIS: RD$ {reembolso:F2}"`. |
| [1641](14_Devoluciones_Con_Inventario.cs#L1641) | Añade al valor anterior de `existencias[indice]` la expresión `devolver`. |
| [1642](14_Devoluciones_Con_Inventario.cs#L1642) | Toma esta rama si `!(guardarInventario())` se cumple. |
| [1644](14_Devoluciones_Con_Inventario.cs#L1644) | Resta del valor anterior de `existencias[indice]` la expresión `devolver`. |
| [1645](14_Devoluciones_Con_Inventario.cs#L1645) | Imprime `"Error al actualizar el inventario."`. |
| [1646](14_Devoluciones_Con_Inventario.cs#L1646) | Termina aquí la función. |
| [1648](14_Devoluciones_Con_Inventario.cs#L1648) | Guarda `Abrir_a("devoluciones.txt")` en `archivo`. |
| [1649](14_Devoluciones_Con_Inventario.cs#L1649) | Toma esta rama si `archivo == null` se cumple. |
| [1651](14_Devoluciones_Con_Inventario.cs#L1651) | Resta del valor anterior de `existencias[indice]` la expresión `devolver`. |
| [1652](14_Devoluciones_Con_Inventario.cs#L1652) | Ejecuta `guardarInventario()` con los valores disponibles en este punto. |
| [1653](14_Devoluciones_Con_Inventario.cs#L1653) | Imprime `"Error al abrir devoluciones.txt; operacion cancelada."`. |
| [1654](14_Devoluciones_Con_Inventario.cs#L1654) | Termina aquí la función. |
| [1656](14_Devoluciones_Con_Inventario.cs#L1656) | Ejecuta `archivo!.Write($"{numeroRecibo}\n{nombresPerfumes[indice]}\n{devolver}\n{reembolso:F2}\n\n")` con los valores disponibles en este punto. |
| [1657](14_Devoluciones_Con_Inventario.cs#L1657) | Guarda `archivo != null` en `correcto`. |
| [1658](14_Devoluciones_Con_Inventario.cs#L1658) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [1659](14_Devoluciones_Con_Inventario.cs#L1659) | Toma esta rama si `!(correcto)` se cumple. |
| [1661](14_Devoluciones_Con_Inventario.cs#L1661) | Imprime `"AVISO: error de escritura. Revise devoluciones.txt e inventario.txt."`. |
| [1662](14_Devoluciones_Con_Inventario.cs#L1662) | Termina aquí la función. |
| [1664](14_Devoluciones_Con_Inventario.cs#L1664) | Imprime `"Devolucion registrada. Existencias actualizadas."`. |
| [1665](14_Devoluciones_Con_Inventario.cs#L1665) | Imprime `"La venta original permanece en ventas.txt."`. |

Líneas [1668–1677](14_Devoluciones_Con_Inventario.cs#L1668): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="14-devoluciones-con-inventario-l1678"></a>

| Línea | Qué hace |
|---:|---|
| [1678](14_Devoluciones_Con_Inventario.cs#L1678) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [1679–1688](14_Devoluciones_Con_Inventario.cs#L1679): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="14-devoluciones-con-inventario-l1689"></a>

| Línea | Qué hace |
|---:|---|
| [1689](14_Devoluciones_Con_Inventario.cs#L1689) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [1691](14_Devoluciones_Con_Inventario.cs#L1691) | Intenta la operación que puede fallar. |
| [1692](14_Devoluciones_Con_Inventario.cs#L1692) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="14-devoluciones-con-inventario-l1694"></a>

| Línea | Qué hace |
|---:|---|
| [1694](14_Devoluciones_Con_Inventario.cs#L1694) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [1696](14_Devoluciones_Con_Inventario.cs#L1696) | Intenta la operación que puede fallar. |
| [1697](14_Devoluciones_Con_Inventario.cs#L1697) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="14-devoluciones-con-inventario-l1699"></a>

| Línea | Qué hace |
|---:|---|
| [1699](14_Devoluciones_Con_Inventario.cs#L1699) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [1701](14_Devoluciones_Con_Inventario.cs#L1701) | Intenta la operación que puede fallar. |
| [1702](14_Devoluciones_Con_Inventario.cs#L1702) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
