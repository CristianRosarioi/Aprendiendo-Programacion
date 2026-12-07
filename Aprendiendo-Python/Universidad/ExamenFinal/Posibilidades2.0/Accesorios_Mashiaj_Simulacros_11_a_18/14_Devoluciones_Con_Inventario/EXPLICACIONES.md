# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [14_Devoluciones_Con_Inventario.py](14_Devoluciones_Con_Inventario.py)

VERSION 10 - PANEL DE ADMINISTRACION COMPLETO. A diferencia de la etapa 6, el Dueno puede agregar, cambiar y eliminar productos, manejar existencias y precios, crear/editar usuarios, ver reportes, consultar ventas y clientes. El Vendedor solo vende y consulta el inventario. Ambos pueden cambiar su propia clave. Los datos siguen en archivos .txt.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/14_Devoluciones_Con_Inventario/14_Devoluciones_Con_Inventario.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 1 ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000 ↵ 10 ↵ 1 ↵ 1 ↵ 1 ↵ 0`.

Líneas [1–17](14_Devoluciones_Con_Inventario.py#L1): `# VERSION 10 - PANEL DE ADMINISTRACION COMPLETO. A diferencia de la etapa 6, el Dueno puede agregar, cambiar y eliminar productos, manejar existencias y precios, crear/editar usuarios, ver reportes, consultar ventas y clientes. El Vendedor solo vende y consulta el inventario. Ambos pueden cambiar su propia clave. Los datos siguen en archivos .txt.`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 1](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L1); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l1).

Líneas [18–33](14_Devoluciones_Con_Inventario.py#L18): `def main():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 18](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L18); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l18).

Líneas [34–52](14_Devoluciones_Con_Inventario.py#L34): `def leerEntero(mensaje, minimo, maximo):`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 34](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L34); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l34).

Líneas [53–71](14_Devoluciones_Con_Inventario.py#L53): `def leerPrecio(mensaje):`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 53](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L53); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l53).

Líneas [72–82](14_Devoluciones_Con_Inventario.py#L72): `def leerTexto(mensaje, maximo):`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 72](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L72); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l72).

Líneas [83–131](14_Devoluciones_Con_Inventario.py#L83): `def cargarUsuarios():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 83](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L83); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l83).

Líneas [132–145](14_Devoluciones_Con_Inventario.py#L132): `def guardarUsuarios():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 132](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L132); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l132).

<a id="14-devoluciones-con-inventario-l146"></a>

| Línea | Qué hace |
|---:|---|
| [146](14_Devoluciones_Con_Inventario.py#L146) | Define `buscarUsuario` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [147](14_Devoluciones_Con_Inventario.py#L147) | Recorre `i in range(0, totalUsuarios)`; el límite final de `range` queda fuera del recorrido. |
| [148](14_Devoluciones_Con_Inventario.py#L148) | Toma esta rama si `nombresUsuarios[i] == nombre` se cumple. |
| [149](14_Devoluciones_Con_Inventario.py#L149) | Termina aquí la función y devuelve `i`. |
| [150](14_Devoluciones_Con_Inventario.py#L150) | Termina aquí la función y devuelve `-1`. |

Líneas [152–158](14_Devoluciones_Con_Inventario.py#L152): `def contarDuenos():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 152](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L152); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l152).

Líneas [159–178](14_Devoluciones_Con_Inventario.py#L159): `def validarUsuario():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 159](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L159); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l159).

Líneas [179–230](14_Devoluciones_Con_Inventario.py#L179): `def cargarMenu():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 179](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L179); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l179).

Líneas [231–266](14_Devoluciones_Con_Inventario.py#L231): `def cargarInventario():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 231](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L231); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l231).

Líneas [267–279](14_Devoluciones_Con_Inventario.py#L267): `def guardarInventario():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 267](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L267); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l267).

Líneas [280–292](14_Devoluciones_Con_Inventario.py#L280): `def guardarMenuArchivo():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 280](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L280); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l280).

Líneas [293–299](14_Devoluciones_Con_Inventario.py#L293): `def registrarAccion(accion):`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 293](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L293); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l293).

<a id="14-devoluciones-con-inventario-l300"></a>

| Línea | Qué hace |
|---:|---|
| [300](14_Devoluciones_Con_Inventario.py#L300) | Define `menuPrincipal` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [301](14_Devoluciones_Con_Inventario.py#L301) | Guarda `0` en `opcion`. |
| [302](14_Devoluciones_Con_Inventario.py#L302) | Repite el bloque mientras `True` se cumple. |
| [303](14_Devoluciones_Con_Inventario.py#L303) | Imprime `"\n============= MENU PRINCIPAL ============="`. |
| [304](14_Devoluciones_Con_Inventario.py#L304) | Imprime `f"Usuario: {usuarioActivo} \| Perfil: {perfilActivo}"`. |
| [305](14_Devoluciones_Con_Inventario.py#L305) | Imprime `"1. Realizar una venta"`. |
| [306](14_Devoluciones_Con_Inventario.py#L306) | Imprime `"2. Ver productos y existencias"`. |
| [307](14_Devoluciones_Con_Inventario.py#L307) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [308](14_Devoluciones_Con_Inventario.py#L308) | Imprime `"3. Administrar productos e inventario"`. |
| [309](14_Devoluciones_Con_Inventario.py#L309) | Imprime `"4. Administrar usuarios"`. |
| [310](14_Devoluciones_Con_Inventario.py#L310) | Imprime `"5. Consultar historial de ventas"`. |
| [311](14_Devoluciones_Con_Inventario.py#L311) | Imprime `"6. Reporte de ventas"`. |
| [312](14_Devoluciones_Con_Inventario.py#L312) | Imprime `"7. Buscar venta por recibo"`. |
| [313](14_Devoluciones_Con_Inventario.py#L313) | Imprime `"8. Consultar clientes"`. |
| [314](14_Devoluciones_Con_Inventario.py#L314) | Imprime `"9. Cambiar mi propia clave"`. |
| [315](14_Devoluciones_Con_Inventario.py#L315) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [316](14_Devoluciones_Con_Inventario.py#L316) | Imprime `"10. Registrar devolucion"`. |
| [317](14_Devoluciones_Con_Inventario.py#L317) | Imprime `"0. Cerrar sesion"`. |
| [318](14_Devoluciones_Con_Inventario.py#L318) | Guarda `leerEntero("Seleccione una opcion: ", 0, 10)` en `opcion`. |
| [319](14_Devoluciones_Con_Inventario.py#L319) | Toma esta rama si `((opcion >= 3) and (opcion <= 8)) or (opcion == 10)) and (perfilActivo != "Dueno"` se cumple. |
| [320](14_Devoluciones_Con_Inventario.py#L320) | Imprime `"Acceso denegado. Solo el Dueno puede administrar."`. |
| [321](14_Devoluciones_Con_Inventario.py#L321) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [322](14_Devoluciones_Con_Inventario.py#L322) | Toma esta rama si `opcion == 1` se cumple. |
| [323](14_Devoluciones_Con_Inventario.py#L323) | Ejecuta `realizarVenta()` con los valores disponibles en este punto. |
| [324](14_Devoluciones_Con_Inventario.py#L324) | Toma esta rama si `opcion == 2` se cumple. |
| [325](14_Devoluciones_Con_Inventario.py#L325) | Ejecuta `mostrarInventario()` con los valores disponibles en este punto. |
| [326](14_Devoluciones_Con_Inventario.py#L326) | Toma esta rama si `opcion == 3` se cumple. |
| [327](14_Devoluciones_Con_Inventario.py#L327) | Ejecuta `administrarProductos()` con los valores disponibles en este punto. |
| [328](14_Devoluciones_Con_Inventario.py#L328) | Toma esta rama si `opcion == 4` se cumple. |
| [329](14_Devoluciones_Con_Inventario.py#L329) | Ejecuta `administrarUsuarios()` con los valores disponibles en este punto. |
| [330](14_Devoluciones_Con_Inventario.py#L330) | Toma esta rama si `opcion == 5` se cumple. |
| [331](14_Devoluciones_Con_Inventario.py#L331) | Ejecuta `consultarVentas()` con los valores disponibles en este punto. |
| [332](14_Devoluciones_Con_Inventario.py#L332) | Toma esta rama si `opcion == 6` se cumple. |
| [333](14_Devoluciones_Con_Inventario.py#L333) | Ejecuta `reporteVentas()` con los valores disponibles en este punto. |
| [334](14_Devoluciones_Con_Inventario.py#L334) | Toma esta rama si `opcion == 7` se cumple. |
| [335](14_Devoluciones_Con_Inventario.py#L335) | Ejecuta `buscarVenta()` con los valores disponibles en este punto. |
| [336](14_Devoluciones_Con_Inventario.py#L336) | Toma esta rama si `opcion == 8` se cumple. |
| [337](14_Devoluciones_Con_Inventario.py#L337) | Ejecuta `consultarClientes()` con los valores disponibles en este punto. |
| [338](14_Devoluciones_Con_Inventario.py#L338) | Toma esta rama si `opcion == 9` se cumple. |
| [339](14_Devoluciones_Con_Inventario.py#L339) | Ejecuta `cambiarMiClave()` con los valores disponibles en este punto. |
| [340](14_Devoluciones_Con_Inventario.py#L340) | Toma esta rama si `opcion == 10` se cumple. |
| [341](14_Devoluciones_Con_Inventario.py#L341) | Ejecuta `registrarDevolucion()` con los valores disponibles en este punto. |
| [342](14_Devoluciones_Con_Inventario.py#L342) | Toma esta rama si `opcion == 0` se cumple. |
| [343](14_Devoluciones_Con_Inventario.py#L343) | Imprime `"Sesion finalizada."`. |
| [344](14_Devoluciones_Con_Inventario.py#L344) | Toma esta rama si `opcion == 0` se cumple. |
| [345](14_Devoluciones_Con_Inventario.py#L345) | Sale del ciclo o de la alternativa actual. |

<a id="14-devoluciones-con-inventario-l347"></a>

| Línea | Qué hace |
|---:|---|
| [347](14_Devoluciones_Con_Inventario.py#L347) | Define `realizarVenta` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [348](14_Devoluciones_Con_Inventario.py#L348) | Toma esta rama si `totalProductos == 0` se cumple. |
| [349](14_Devoluciones_Con_Inventario.py#L349) | Imprime `"No hay productos disponibles."`. |
| [350](14_Devoluciones_Con_Inventario.py#L350) | Termina aquí la función. |
| [351](14_Devoluciones_Con_Inventario.py#L351) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [352](14_Devoluciones_Con_Inventario.py#L352) | Guarda `0` en `opcion`. |
| [353](14_Devoluciones_Con_Inventario.py#L353) | Guarda `0` en `cantidad`. |
| [354](14_Devoluciones_Con_Inventario.py#L354) | Repite el bloque mientras `True` se cumple. |
| [355](14_Devoluciones_Con_Inventario.py#L355) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [356](14_Devoluciones_Con_Inventario.py#L356) | Guarda `leerEntero("\nSeleccione una opcion: ", 0, totalProductos)` en `opcion`. |
| [357](14_Devoluciones_Con_Inventario.py#L357) | Toma esta rama si `opcion != 0` se cumple. |
| [358](14_Devoluciones_Con_Inventario.py#L358) | Guarda `existencias[opcion - 1] - cantidades[opcion - 1]` en `disponible`. |
| [359](14_Devoluciones_Con_Inventario.py#L359) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [360](14_Devoluciones_Con_Inventario.py#L360) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [361](14_Devoluciones_Con_Inventario.py#L361) | Imprime `f"Unidades disponibles: {disponible}"`. |
| [362](14_Devoluciones_Con_Inventario.py#L362) | Toma esta rama si `disponible == 0` se cumple. |
| [363](14_Devoluciones_Con_Inventario.py#L363) | Imprime `"No hay suficientes unidades de este producto."`. |
| [364](14_Devoluciones_Con_Inventario.py#L364) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [365](14_Devoluciones_Con_Inventario.py#L365) | Guarda `leerEntero("Cantidad que desea comprar: ", 1, disponible)` en `cantidad`. |
| [366](14_Devoluciones_Con_Inventario.py#L366) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [367](14_Devoluciones_Con_Inventario.py#L367) | Imprime `"\nProducto agregado a su pedido."`. |
| [368](14_Devoluciones_Con_Inventario.py#L368) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [369](14_Devoluciones_Con_Inventario.py#L369) | Toma esta rama si `opcion == 0` se cumple. |
| [370](14_Devoluciones_Con_Inventario.py#L370) | Sale del ciclo o de la alternativa actual. |
| [371](14_Devoluciones_Con_Inventario.py#L371) | Guarda `0` en `totalUnidades`. |
| [372](14_Devoluciones_Con_Inventario.py#L372) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [373](14_Devoluciones_Con_Inventario.py#L373) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [374](14_Devoluciones_Con_Inventario.py#L374) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [375](14_Devoluciones_Con_Inventario.py#L375) | Imprime `"No se realizo ninguna compra."`. |
| [376](14_Devoluciones_Con_Inventario.py#L376) | Termina aquí la función. |
| [377](14_Devoluciones_Con_Inventario.py#L377) | Guarda `leerTexto("\nIntroduzca el nombre del cliente: ", 29)` en `nombreCliente`. |
| [378](14_Devoluciones_Con_Inventario.py#L378) | Guarda `leerTexto("Introduzca el numero de telefono: ", 30)` en `telefonoCliente`. |
| [379](14_Devoluciones_Con_Inventario.py#L379) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [380](14_Devoluciones_Con_Inventario.py#L380) | Guarda `obtenerFecha()` en `fecha`. |
| [381](14_Devoluciones_Con_Inventario.py#L381) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [383](14_Devoluciones_Con_Inventario.py#L383) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [384](14_Devoluciones_Con_Inventario.py#L384) | Resta del valor anterior de `existencias[i]` la expresión `cantidades[i]`. |
| [385](14_Devoluciones_Con_Inventario.py#L385) | Toma esta rama si `not guardarInventario()` se cumple. |
| [386](14_Devoluciones_Con_Inventario.py#L386) | Imprime `"No se pudo actualizar el inventario. Venta cancelada."`. |
| [387](14_Devoluciones_Con_Inventario.py#L387) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [388](14_Devoluciones_Con_Inventario.py#L388) | Añade al valor anterior de `existencias[i]` la expresión `cantidades[i]`. |
| [389](14_Devoluciones_Con_Inventario.py#L389) | Termina aquí la función. |
| [391](14_Devoluciones_Con_Inventario.py#L391) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [393](14_Devoluciones_Con_Inventario.py#L393) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [394](14_Devoluciones_Con_Inventario.py#L394) | Añade al valor anterior de `existencias[i]` la expresión `cantidades[i]`. |
| [395](14_Devoluciones_Con_Inventario.py#L395) | Ejecuta `guardarInventario()` con los valores disponibles en este punto. |
| [396](14_Devoluciones_Con_Inventario.py#L396) | Imprime `"La venta no fue registrada."`. |
| [397](14_Devoluciones_Con_Inventario.py#L397) | Termina aquí la función. |
| [400](14_Devoluciones_Con_Inventario.py#L400) | Toma esta rama si `not (guardarDetalleVenta(numeroRecibo, cantidades))` se cumple. |
| [401](14_Devoluciones_Con_Inventario.py#L401) | Imprime `"AVISO: sin detalle guardado; no se podra devolver esta venta."`. |
| [402](14_Devoluciones_Con_Inventario.py#L402) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [403](14_Devoluciones_Con_Inventario.py#L403) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [404](14_Devoluciones_Con_Inventario.py#L404) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [405](14_Devoluciones_Con_Inventario.py#L405) | Ejecuta `registrarAccion("Realizo una venta")` con los valores disponibles en este punto. |

Líneas [407–413](14_Devoluciones_Con_Inventario.py#L407): `def mostrarInventario():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 399](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L399); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l399).

Líneas [414–423](14_Devoluciones_Con_Inventario.py#L414): `def mostrarExistenciasBajas():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 406](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L406); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l406).

Líneas [424–432](14_Devoluciones_Con_Inventario.py#L424): `def mostrarValorInventario():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 416](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L416); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l416).

Líneas [433–545](14_Devoluciones_Con_Inventario.py#L433): `def administrarProductos():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 425](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L425); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l425).

<a id="14-devoluciones-con-inventario-l546"></a>

| Línea | Qué hace |
|---:|---|
| [546](14_Devoluciones_Con_Inventario.py#L546) | Define `listarUsuarios` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [547](14_Devoluciones_Con_Inventario.py#L547) | Imprime `"\n===== USUARIOS REGISTRADOS ====="`. |
| [548](14_Devoluciones_Con_Inventario.py#L548) | Recorre `i in range(0, totalUsuarios)`; el límite final de `range` queda fuera del recorrido. |
| [549](14_Devoluciones_Con_Inventario.py#L549) | Imprime `f"{i + 1}. {nombresUsuarios[i]} - {perfilesUsuarios[i]}"`. |

Líneas [551–630](14_Devoluciones_Con_Inventario.py#L551): `def administrarUsuarios():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 543](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L543); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l543).

Líneas [631–648](14_Devoluciones_Con_Inventario.py#L631): `def cambiarMiClave():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 623](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L623); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l623).

Líneas [649–668](14_Devoluciones_Con_Inventario.py#L649): `def consultarVentas():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 641](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L641); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l641).

Líneas [669–700](14_Devoluciones_Con_Inventario.py#L669): `def buscarVenta():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 661](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L661); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l661).

Líneas [701–734](14_Devoluciones_Con_Inventario.py#L701): `def reporteVentas():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 693](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L693); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l693).

Líneas [735–754](14_Devoluciones_Con_Inventario.py#L735): `def consultarClientes():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 727](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L727); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l727).

<a id="14-devoluciones-con-inventario-l755"></a>

| Línea | Qué hace |
|---:|---|
| [755](14_Devoluciones_Con_Inventario.py#L755) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [756](14_Devoluciones_Con_Inventario.py#L756) | Imprime `"==============================================================="`. |
| [757](14_Devoluciones_Con_Inventario.py#L757) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [758](14_Devoluciones_Con_Inventario.py#L758) | Imprime `"                     Tu perfumeria preferida"`. |
| [759](14_Devoluciones_Con_Inventario.py#L759) | Imprime `"==============================================================="`. |

Líneas [761–770](14_Devoluciones_Con_Inventario.py#L761): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="14-devoluciones-con-inventario-l771"></a>

| Línea | Qué hace |
|---:|---|
| [771](14_Devoluciones_Con_Inventario.py#L771) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [772](14_Devoluciones_Con_Inventario.py#L772) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [773](14_Devoluciones_Con_Inventario.py#L773) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [774](14_Devoluciones_Con_Inventario.py#L774) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="14-devoluciones-con-inventario-l776"></a>

| Línea | Qué hace |
|---:|---|
| [776](14_Devoluciones_Con_Inventario.py#L776) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [777](14_Devoluciones_Con_Inventario.py#L777) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [778](14_Devoluciones_Con_Inventario.py#L778) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [779](14_Devoluciones_Con_Inventario.py#L779) | Termina aquí la función y devuelve `0`. |

<a id="14-devoluciones-con-inventario-l781"></a>

| Línea | Qué hace |
|---:|---|
| [781](14_Devoluciones_Con_Inventario.py#L781) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [782](14_Devoluciones_Con_Inventario.py#L782) | Guarda `0.0` en `itbis`. |
| [783](14_Devoluciones_Con_Inventario.py#L783) | Guarda `subtotal * 0.18` en `itbis`. |
| [784](14_Devoluciones_Con_Inventario.py#L784) | Termina aquí la función y devuelve `itbis`. |

<a id="14-devoluciones-con-inventario-l786"></a>

| Línea | Qué hace |
|---:|---|
| [786](14_Devoluciones_Con_Inventario.py#L786) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [787](14_Devoluciones_Con_Inventario.py#L787) | Guarda `0` en `subtotal`. |
| [788](14_Devoluciones_Con_Inventario.py#L788) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [789](14_Devoluciones_Con_Inventario.py#L789) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [790](14_Devoluciones_Con_Inventario.py#L790) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="14-devoluciones-con-inventario-l792"></a>

| Línea | Qué hace |
|---:|---|
| [792](14_Devoluciones_Con_Inventario.py#L792) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [793](14_Devoluciones_Con_Inventario.py#L793) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [795–819](14_Devoluciones_Con_Inventario.py#L795): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 787](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L787); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l787).

Líneas [820–853](14_Devoluciones_Con_Inventario.py#L820): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 812](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L812); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l812).

Líneas [854–895](14_Devoluciones_Con_Inventario.py#L854): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [896–948](14_Devoluciones_Con_Inventario.py#L896): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [949–964](14_Devoluciones_Con_Inventario.py#L949): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [clientes.py, desde la línea 4](../../../Posibilidades/03_Proyecto_Modular/clientes.py#L4); [leer la explicación línea por línea](../../../Posibilidades/03_Proyecto_Modular/EXPLICACIONES.md#clientes-l4).

<a id="14-devoluciones-con-inventario-l965"></a>

| Línea | Qué hace |
|---:|---|
| [965](14_Devoluciones_Con_Inventario.py#L965) | Define `guardarDetalleVenta` con los parámetros `numeroRecibo, cantidades`. El cuerpo se ejecuta al invocarla. |
| [966](14_Devoluciones_Con_Inventario.py#L966) | Guarda `abrir_a("detalle_ventas.txt")` en `archivo`. |
| [967](14_Devoluciones_Con_Inventario.py#L967) | Toma esta rama si `archivo is None` se cumple. |
| [968](14_Devoluciones_Con_Inventario.py#L968) | Imprime `"No se pudo abrir detalle_ventas.txt"`. |
| [969](14_Devoluciones_Con_Inventario.py#L969) | Termina aquí la función y devuelve `False`. |
| [970](14_Devoluciones_Con_Inventario.py#L970) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [971](14_Devoluciones_Con_Inventario.py#L971) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [972](14_Devoluciones_Con_Inventario.py#L972) | Ejecuta `archivo.write(f"{numeroRecibo}\n")` con los valores disponibles en este punto. |
| [973](14_Devoluciones_Con_Inventario.py#L973) | Ejecuta `archivo.write(f"{nombresPerfumes[i]}\n")` con los valores disponibles en este punto. |
| [974](14_Devoluciones_Con_Inventario.py#L974) | Ejecuta `archivo.write(f"{cantidades[i]}\n")` con los valores disponibles en este punto. |
| [975](14_Devoluciones_Con_Inventario.py#L975) | Ejecuta `archivo.write(f"{preciosPerfumes[i]:.2f}\n")` con los valores disponibles en este punto. |
| [976](14_Devoluciones_Con_Inventario.py#L976) | Ejecuta `archivo.write("\n")` con los valores disponibles en este punto. |
| [977](14_Devoluciones_Con_Inventario.py#L977) | Guarda `archivo is not None` en `correcto`. |
| [978](14_Devoluciones_Con_Inventario.py#L978) | Toma esta rama si `archivo is not None` se cumple. |
| [979](14_Devoluciones_Con_Inventario.py#L979) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [980](14_Devoluciones_Con_Inventario.py#L980) | Termina aquí la función y devuelve `correcto`. |

<a id="14-devoluciones-con-inventario-l982"></a>

| Línea | Qué hace |
|---:|---|
| [982](14_Devoluciones_Con_Inventario.py#L982) | Define `registrarDevolucion` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [983](14_Devoluciones_Con_Inventario.py#L983) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [984](14_Devoluciones_Con_Inventario.py#L984) | Imprime `"Acceso denegado. Solo el Dueno puede registrar devoluciones."`. |
| [985](14_Devoluciones_Con_Inventario.py#L985) | Termina aquí la función. |
| [986](14_Devoluciones_Con_Inventario.py#L986) | Guarda `leerEntero("Numero de recibo a devolver: ", 1, 1000000)` en `numeroRecibo`. |
| [987](14_Devoluciones_Con_Inventario.py#L987) | Guarda `[0] * MAX_PRODUCTOS` en `vendidos`. |
| [988](14_Devoluciones_Con_Inventario.py#L988) | Guarda `[0] * MAX_PRODUCTOS` en `devueltos`. |
| [989](14_Devoluciones_Con_Inventario.py#L989) | Guarda `[0.0] * MAX_PRODUCTOS` en `precioVenta`. |
| [991](14_Devoluciones_Con_Inventario.py#L991) | Guarda `abrir_r("detalle_ventas.txt")` en `detalle`. |
| [992](14_Devoluciones_Con_Inventario.py#L992) | Toma esta rama si `detalle is None` se cumple. |
| [993](14_Devoluciones_Con_Inventario.py#L993) | Imprime `"No existe detalle_ventas.txt. Primero registra una venta."`. |
| [994](14_Devoluciones_Con_Inventario.py#L994) | Termina aquí la función. |
| [995](14_Devoluciones_Con_Inventario.py#L995) | Guarda `0` en `numero`. |
| [996](14_Devoluciones_Con_Inventario.py#L996) | Guarda `0` en `cantidad`. |
| [997](14_Devoluciones_Con_Inventario.py#L997) | Guarda `""` en `nombre`. |
| [998](14_Devoluciones_Con_Inventario.py#L998) | Guarda `""` en `separador`. |
| [999](14_Devoluciones_Con_Inventario.py#L999) | Guarda `0.0` en `precio`. |
| [1000](14_Devoluciones_Con_Inventario.py#L1000) | Repite el bloque mientras `True` se cumple. |
| [1001](14_Devoluciones_Con_Inventario.py#L1001) | Guarda `True` en `datoValido17`. |
| [1002](14_Devoluciones_Con_Inventario.py#L1002) | Intenta la operación que puede fallar. |
| [1003](14_Devoluciones_Con_Inventario.py#L1003) | Guarda `int(palabra_archivo(detalle))` en `numero`. |
| [1004](14_Devoluciones_Con_Inventario.py#L1004) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [1005](14_Devoluciones_Con_Inventario.py#L1005) | Guarda `False` en `datoValido17`. |
| [1006](14_Devoluciones_Con_Inventario.py#L1006) | Toma esta rama si `not datoValido17` se cumple. |
| [1007](14_Devoluciones_Con_Inventario.py#L1007) | Sale del ciclo o de la alternativa actual. |
| [1008](14_Devoluciones_Con_Inventario.py#L1008) | Ejecuta `detalle.readline()` con los valores disponibles en este punto. |
| [1009](14_Devoluciones_Con_Inventario.py#L1009) | Lee una línea completa para `lineaLeida18`. |
| [1010](14_Devoluciones_Con_Inventario.py#L1010) | Toma esta rama si `lineaLeida18 is not None` se cumple. |
| [1011](14_Devoluciones_Con_Inventario.py#L1011) | Guarda `lineaLeida18` en `nombre`. |
| [1012](14_Devoluciones_Con_Inventario.py#L1012) | Toma esta rama si `lineaLeida18 is None` se cumple. |
| [1013](14_Devoluciones_Con_Inventario.py#L1013) | Sale del ciclo o de la alternativa actual. |
| [1014](14_Devoluciones_Con_Inventario.py#L1014) | Guarda `True` en `datoValido19`. |
| [1015](14_Devoluciones_Con_Inventario.py#L1015) | Intenta la operación que puede fallar. |
| [1016](14_Devoluciones_Con_Inventario.py#L1016) | Guarda `int(palabra_archivo(detalle))` en `cantidad`. |
| [1017](14_Devoluciones_Con_Inventario.py#L1017) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [1018](14_Devoluciones_Con_Inventario.py#L1018) | Guarda `False` en `datoValido19`. |
| [1019](14_Devoluciones_Con_Inventario.py#L1019) | Toma esta rama si `not datoValido19` se cumple. |
| [1020](14_Devoluciones_Con_Inventario.py#L1020) | Sale del ciclo o de la alternativa actual. |
| [1021](14_Devoluciones_Con_Inventario.py#L1021) | Ejecuta `detalle.readline()` con los valores disponibles en este punto. |
| [1022](14_Devoluciones_Con_Inventario.py#L1022) | Guarda `True` en `datoValido20`. |
| [1023](14_Devoluciones_Con_Inventario.py#L1023) | Intenta la operación que puede fallar. |
| [1024](14_Devoluciones_Con_Inventario.py#L1024) | Guarda `float(palabra_archivo(detalle))` en `precio`. |
| [1025](14_Devoluciones_Con_Inventario.py#L1025) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [1026](14_Devoluciones_Con_Inventario.py#L1026) | Guarda `False` en `datoValido20`. |
| [1027](14_Devoluciones_Con_Inventario.py#L1027) | Toma esta rama si `not datoValido20` se cumple. |
| [1028](14_Devoluciones_Con_Inventario.py#L1028) | Sale del ciclo o de la alternativa actual. |
| [1029](14_Devoluciones_Con_Inventario.py#L1029) | Ejecuta `detalle.readline()` con los valores disponibles en este punto. |
| [1030](14_Devoluciones_Con_Inventario.py#L1030) | Lee una línea completa para `separador`. |
| [1031](14_Devoluciones_Con_Inventario.py#L1031) | Toma esta rama si `numero == numeroRecibo` se cumple. |
| [1032](14_Devoluciones_Con_Inventario.py#L1032) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [1033](14_Devoluciones_Con_Inventario.py#L1033) | Toma esta rama si `nombresPerfumes[i] == nombre` se cumple. |
| [1034](14_Devoluciones_Con_Inventario.py#L1034) | Añade al valor anterior de `vendidos[i]` la expresión `cantidad`. |
| [1035](14_Devoluciones_Con_Inventario.py#L1035) | Guarda `precio` en `precioVenta[i]`. |
| [1036](14_Devoluciones_Con_Inventario.py#L1036) | Toma esta rama si `detalle is not None` se cumple. |
| [1037](14_Devoluciones_Con_Inventario.py#L1037) | Ejecuta `detalle.close()` con los valores disponibles en este punto. |
| [1039](14_Devoluciones_Con_Inventario.py#L1039) | Guarda `abrir_r("devoluciones.txt")` en `historial`. |
| [1040](14_Devoluciones_Con_Inventario.py#L1040) | Toma esta rama si `historial is not None` se cumple. |
| [1041](14_Devoluciones_Con_Inventario.py#L1041) | Guarda `0.0` en `importe`. |
| [1042](14_Devoluciones_Con_Inventario.py#L1042) | Repite el bloque mientras `True` se cumple. |
| [1043](14_Devoluciones_Con_Inventario.py#L1043) | Guarda `True` en `datoValido21`. |
| [1044](14_Devoluciones_Con_Inventario.py#L1044) | Intenta la operación que puede fallar. |
| [1045](14_Devoluciones_Con_Inventario.py#L1045) | Guarda `int(palabra_archivo(historial))` en `numero`. |
| [1046](14_Devoluciones_Con_Inventario.py#L1046) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [1047](14_Devoluciones_Con_Inventario.py#L1047) | Guarda `False` en `datoValido21`. |
| [1048](14_Devoluciones_Con_Inventario.py#L1048) | Toma esta rama si `not datoValido21` se cumple. |
| [1049](14_Devoluciones_Con_Inventario.py#L1049) | Sale del ciclo o de la alternativa actual. |
| [1050](14_Devoluciones_Con_Inventario.py#L1050) | Ejecuta `historial.readline()` con los valores disponibles en este punto. |
| [1051](14_Devoluciones_Con_Inventario.py#L1051) | Lee una línea completa para `lineaLeida22`. |
| [1052](14_Devoluciones_Con_Inventario.py#L1052) | Toma esta rama si `lineaLeida22 is not None` se cumple. |
| [1053](14_Devoluciones_Con_Inventario.py#L1053) | Guarda `lineaLeida22` en `nombre`. |
| [1054](14_Devoluciones_Con_Inventario.py#L1054) | Toma esta rama si `lineaLeida22 is None` se cumple. |
| [1055](14_Devoluciones_Con_Inventario.py#L1055) | Sale del ciclo o de la alternativa actual. |
| [1056](14_Devoluciones_Con_Inventario.py#L1056) | Guarda `True` en `datoValido23`. |
| [1057](14_Devoluciones_Con_Inventario.py#L1057) | Intenta la operación que puede fallar. |
| [1058](14_Devoluciones_Con_Inventario.py#L1058) | Guarda `int(palabra_archivo(historial))` en `cantidad`. |
| [1059](14_Devoluciones_Con_Inventario.py#L1059) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [1060](14_Devoluciones_Con_Inventario.py#L1060) | Guarda `False` en `datoValido23`. |
| [1061](14_Devoluciones_Con_Inventario.py#L1061) | Toma esta rama si `not datoValido23` se cumple. |
| [1062](14_Devoluciones_Con_Inventario.py#L1062) | Sale del ciclo o de la alternativa actual. |
| [1063](14_Devoluciones_Con_Inventario.py#L1063) | Ejecuta `historial.readline()` con los valores disponibles en este punto. |
| [1064](14_Devoluciones_Con_Inventario.py#L1064) | Guarda `True` en `datoValido24`. |
| [1065](14_Devoluciones_Con_Inventario.py#L1065) | Intenta la operación que puede fallar. |
| [1066](14_Devoluciones_Con_Inventario.py#L1066) | Guarda `float(palabra_archivo(historial))` en `importe`. |
| [1067](14_Devoluciones_Con_Inventario.py#L1067) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [1068](14_Devoluciones_Con_Inventario.py#L1068) | Guarda `False` en `datoValido24`. |
| [1069](14_Devoluciones_Con_Inventario.py#L1069) | Toma esta rama si `not datoValido24` se cumple. |
| [1070](14_Devoluciones_Con_Inventario.py#L1070) | Sale del ciclo o de la alternativa actual. |
| [1071](14_Devoluciones_Con_Inventario.py#L1071) | Ejecuta `historial.readline()` con los valores disponibles en este punto. |
| [1072](14_Devoluciones_Con_Inventario.py#L1072) | Lee una línea completa para `separador`. |
| [1073](14_Devoluciones_Con_Inventario.py#L1073) | Toma esta rama si `numero == numeroRecibo` se cumple. |
| [1074](14_Devoluciones_Con_Inventario.py#L1074) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [1075](14_Devoluciones_Con_Inventario.py#L1075) | Toma esta rama si `nombresPerfumes[i] == nombre` se cumple. |
| [1076](14_Devoluciones_Con_Inventario.py#L1076) | Añade al valor anterior de `devueltos[i]` la expresión `cantidad`. |
| [1077](14_Devoluciones_Con_Inventario.py#L1077) | Toma esta rama si `historial is not None` se cumple. |
| [1078](14_Devoluciones_Con_Inventario.py#L1078) | Ejecuta `historial.close()` con los valores disponibles en este punto. |
| [1079](14_Devoluciones_Con_Inventario.py#L1079) | Guarda `False` en `hayPendientes`. |
| [1080](14_Devoluciones_Con_Inventario.py#L1080) | Imprime `"\nARTICULOS QUE TODAVIA PUEDEN DEVOLVERSE:"`. |
| [1081](14_Devoluciones_Con_Inventario.py#L1081) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [1082](14_Devoluciones_Con_Inventario.py#L1082) | Guarda `vendidos[i] - devueltos[i]` en `pendienteFila`. |
| [1083](14_Devoluciones_Con_Inventario.py#L1083) | Toma esta rama si `pendienteFila > 0` se cumple. |
| [1084](14_Devoluciones_Con_Inventario.py#L1084) | Imprime `f"{i + 1}. {nombresPerfumes[i]} \| Pendiente: {pendienteFila}"`. |
| [1085](14_Devoluciones_Con_Inventario.py#L1085) | Guarda `True` en `hayPendientes`. |
| [1086](14_Devoluciones_Con_Inventario.py#L1086) | Toma esta rama si `not hayPendientes` se cumple. |
| [1087](14_Devoluciones_Con_Inventario.py#L1087) | Imprime `"Recibo no encontrado, sin detalles, o ya devuelto completamente."`. |
| [1088](14_Devoluciones_Con_Inventario.py#L1088) | Termina aquí la función. |
| [1089](14_Devoluciones_Con_Inventario.py#L1089) | Guarda `leerEntero("Numero del producto a devolver (0 cancela): ", 0, totalProductos)` en `producto`. |
| [1090](14_Devoluciones_Con_Inventario.py#L1090) | Toma esta rama si `producto == 0` se cumple. |
| [1091](14_Devoluciones_Con_Inventario.py#L1091) | Termina aquí la función. |
| [1092](14_Devoluciones_Con_Inventario.py#L1092) | Guarda `producto - 1` en `indice`. |
| [1093](14_Devoluciones_Con_Inventario.py#L1093) | Guarda `vendidos[indice] - devueltos[indice]` en `pendiente`. |
| [1094](14_Devoluciones_Con_Inventario.py#L1094) | Toma esta rama si `pendiente <= 0` se cumple. |
| [1095](14_Devoluciones_Con_Inventario.py#L1095) | Imprime `"Ese producto no tiene unidades pendientes en el recibo."`. |
| [1096](14_Devoluciones_Con_Inventario.py#L1096) | Termina aquí la función. |
| [1097](14_Devoluciones_Con_Inventario.py#L1097) | Guarda `leerEntero("Cantidad a devolver: ", 1, pendiente)` en `devolver`. |
| [1098](14_Devoluciones_Con_Inventario.py#L1098) | Guarda `devolver * precioVenta[indice] * 1.18` en `reembolso`. |
| [1099](14_Devoluciones_Con_Inventario.py#L1099) | Imprime `f"Reembolso con ITBIS: RD$ {reembolso:.2f}"`. |
| [1101](14_Devoluciones_Con_Inventario.py#L1101) | Añade al valor anterior de `existencias[indice]` la expresión `devolver`. |
| [1102](14_Devoluciones_Con_Inventario.py#L1102) | Toma esta rama si `not guardarInventario()` se cumple. |
| [1103](14_Devoluciones_Con_Inventario.py#L1103) | Resta del valor anterior de `existencias[indice]` la expresión `devolver`. |
| [1104](14_Devoluciones_Con_Inventario.py#L1104) | Imprime `"Error al actualizar el inventario."`. |
| [1105](14_Devoluciones_Con_Inventario.py#L1105) | Termina aquí la función. |
| [1106](14_Devoluciones_Con_Inventario.py#L1106) | Guarda `abrir_a("devoluciones.txt")` en `archivo`. |
| [1107](14_Devoluciones_Con_Inventario.py#L1107) | Toma esta rama si `archivo is None` se cumple. |
| [1108](14_Devoluciones_Con_Inventario.py#L1108) | Resta del valor anterior de `existencias[indice]` la expresión `devolver`. |
| [1109](14_Devoluciones_Con_Inventario.py#L1109) | Ejecuta `guardarInventario()` con los valores disponibles en este punto. |
| [1110](14_Devoluciones_Con_Inventario.py#L1110) | Imprime `"Error al abrir devoluciones.txt; operacion cancelada."`. |
| [1111](14_Devoluciones_Con_Inventario.py#L1111) | Termina aquí la función. |
| [1112](14_Devoluciones_Con_Inventario.py#L1112) | Ejecuta `archivo.write(f"{numeroRecibo}\n{nombresPerfumes[indice]}\n{devolver}\n{reembolso:.2f}\n\n")` con los valores disponibles en este punto. |
| [1113](14_Devoluciones_Con_Inventario.py#L1113) | Guarda `archivo is not None` en `correcto`. |
| [1114](14_Devoluciones_Con_Inventario.py#L1114) | Toma esta rama si `archivo is not None` se cumple. |
| [1115](14_Devoluciones_Con_Inventario.py#L1115) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [1116](14_Devoluciones_Con_Inventario.py#L1116) | Toma esta rama si `not correcto` se cumple. |
| [1117](14_Devoluciones_Con_Inventario.py#L1117) | Imprime `"AVISO: error de escritura. Revise devoluciones.txt e inventario.txt."`. |
| [1118](14_Devoluciones_Con_Inventario.py#L1118) | Termina aquí la función. |
| [1119](14_Devoluciones_Con_Inventario.py#L1119) | Imprime `"Devolucion registrada. Existencias actualizadas."`. |
| [1120](14_Devoluciones_Con_Inventario.py#L1120) | Imprime `"La venta original permanece en ventas.txt."`. |
| [1123](14_Devoluciones_Con_Inventario.py#L1123) | Guarda `""` en `pendiente`. |

Líneas [1125–1131](14_Devoluciones_Con_Inventario.py#L1125): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [1132–1139](14_Devoluciones_Con_Inventario.py#L1132): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [1140–1149](14_Devoluciones_Con_Inventario.py#L1140): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="14-devoluciones-con-inventario-l1150"></a>

| Línea | Qué hace |
|---:|---|
| [1150](14_Devoluciones_Con_Inventario.py#L1150) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [1151](14_Devoluciones_Con_Inventario.py#L1151) | Guarda `leer_caracter()` en `inicial`. |
| [1152](14_Devoluciones_Con_Inventario.py#L1152) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [1153](14_Devoluciones_Con_Inventario.py#L1153) | Termina aquí la función y devuelve `""`. |
| [1154](14_Devoluciones_Con_Inventario.py#L1154) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="14-devoluciones-con-inventario-l1156"></a>

| Línea | Qué hace |
|---:|---|
| [1156](14_Devoluciones_Con_Inventario.py#L1156) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [1157](14_Devoluciones_Con_Inventario.py#L1157) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="14-devoluciones-con-inventario-l1159"></a>

| Línea | Qué hace |
|---:|---|
| [1159](14_Devoluciones_Con_Inventario.py#L1159) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [1160](14_Devoluciones_Con_Inventario.py#L1160) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [1161](14_Devoluciones_Con_Inventario.py#L1161) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [1163–1177](14_Devoluciones_Con_Inventario.py#L1163): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="14-devoluciones-con-inventario-l1178"></a>

| Línea | Qué hace |
|---:|---|
| [1178](14_Devoluciones_Con_Inventario.py#L1178) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [1179](14_Devoluciones_Con_Inventario.py#L1179) | Intenta la operación que puede fallar. |
| [1180](14_Devoluciones_Con_Inventario.py#L1180) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [1181](14_Devoluciones_Con_Inventario.py#L1181) | Define qué ocurre en la ruta `except OSError`. |
| [1182](14_Devoluciones_Con_Inventario.py#L1182) | Termina aquí la función y devuelve `None`. |

<a id="14-devoluciones-con-inventario-l1184"></a>

| Línea | Qué hace |
|---:|---|
| [1184](14_Devoluciones_Con_Inventario.py#L1184) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [1185](14_Devoluciones_Con_Inventario.py#L1185) | Intenta la operación que puede fallar. |
| [1186](14_Devoluciones_Con_Inventario.py#L1186) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [1187](14_Devoluciones_Con_Inventario.py#L1187) | Define qué ocurre en la ruta `except OSError`. |
| [1188](14_Devoluciones_Con_Inventario.py#L1188) | Termina aquí la función y devuelve `None`. |

<a id="14-devoluciones-con-inventario-l1190"></a>

| Línea | Qué hace |
|---:|---|
| [1190](14_Devoluciones_Con_Inventario.py#L1190) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [1191](14_Devoluciones_Con_Inventario.py#L1191) | Intenta la operación que puede fallar. |
| [1192](14_Devoluciones_Con_Inventario.py#L1192) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [1193](14_Devoluciones_Con_Inventario.py#L1193) | Define qué ocurre en la ruta `except OSError`. |
| [1194](14_Devoluciones_Con_Inventario.py#L1194) | Termina aquí la función y devuelve `None`. |

<a id="14-devoluciones-con-inventario-l1196"></a>

| Línea | Qué hace |
|---:|---|
| [1196](14_Devoluciones_Con_Inventario.py#L1196) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [1197](14_Devoluciones_Con_Inventario.py#L1197) | Ejecuta el programa principal y entrega su código de salida al sistema. |
