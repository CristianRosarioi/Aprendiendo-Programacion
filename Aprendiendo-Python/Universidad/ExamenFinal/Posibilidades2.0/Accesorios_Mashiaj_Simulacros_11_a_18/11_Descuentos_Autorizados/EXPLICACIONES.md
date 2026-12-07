# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [11_Descuentos_Autorizados.py](11_Descuentos_Autorizados.py)

SIMULACRO 11 - DESCUENTOS DEL DUENO. CAMBIO PRINCIPAL: El Dueno puede aplicar un porcentaje; se refleja en factura y ventas.txt. Basado en Accesorios Mashiaj - Etapa 6.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/11_Descuentos_Autorizados/11_Descuentos_Autorizados.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000 ↵ 15`.

<a id="11-descuentos-autorizados-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](11_Descuentos_Autorizados.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](11_Descuentos_Autorizados.py#L3) | Carga `import datetime` para usar sus funciones o tipos en este archivo. |
| [5](11_Descuentos_Autorizados.py#L5) | Guarda `20` en `MAX_PRODUCTOS`. |
| [6](11_Descuentos_Autorizados.py#L6) | Guarda `[""] * MAX_PRODUCTOS` en `nombresPerfumes`. |
| [7](11_Descuentos_Autorizados.py#L7) | Guarda `[0.0] * MAX_PRODUCTOS` en `preciosPerfumes`. |
| [8](11_Descuentos_Autorizados.py#L8) | Guarda `0` en `totalProductos`. |
| [9](11_Descuentos_Autorizados.py#L9) | Guarda `""` en `usuarioActivo`. |
| [10](11_Descuentos_Autorizados.py#L10) | Guarda `""` en `perfilActivo`. |
| [11](11_Descuentos_Autorizados.py#L11) | Guarda `0` en `porcentajeDescuento`. |

<a id="11-descuentos-autorizados-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](11_Descuentos_Autorizados.py#L13) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](11_Descuentos_Autorizados.py#L14) | Las asignaciones actualizan `porcentajeDescuento` del módulo y no crean otra variable local. |
| [15](11_Descuentos_Autorizados.py#L15) | Guarda `True` en `lecturaCorrecta`. |
| [16](11_Descuentos_Autorizados.py#L16) | Guarda `0` en `opcion`. |
| [17](11_Descuentos_Autorizados.py#L17) | Guarda `0` en `cantidad`. |
| [19](11_Descuentos_Autorizados.py#L19) | Guarda `""` en `nombreCliente`. |
| [20](11_Descuentos_Autorizados.py#L20) | Guarda `""` en `telefonoCliente`. |
| [22](11_Descuentos_Autorizados.py#L22) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [24](11_Descuentos_Autorizados.py#L24) | Toma esta rama si `not validarUsuario()` se cumple. |
| [25](11_Descuentos_Autorizados.py#L25) | Termina aquí la función y devuelve `0`. |
| [27](11_Descuentos_Autorizados.py#L27) | Toma esta rama si `not cargarMenu()` se cumple. |
| [28](11_Descuentos_Autorizados.py#L28) | Termina aquí la función y devuelve `0`. |
| [29](11_Descuentos_Autorizados.py#L29) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [31](11_Descuentos_Autorizados.py#L31) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [32](11_Descuentos_Autorizados.py#L32) | Imprime `f"Perfil: {perfilActivo}"`. |
| [33](11_Descuentos_Autorizados.py#L33) | Repite el bloque mientras `True` se cumple. |
| [34](11_Descuentos_Autorizados.py#L34) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [35](11_Descuentos_Autorizados.py#L35) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [36](11_Descuentos_Autorizados.py#L36) | Guarda `True` en `lecturaCorrecta`. |
| [37](11_Descuentos_Autorizados.py#L37) | Intenta la operación que puede fallar. |
| [38](11_Descuentos_Autorizados.py#L38) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [39](11_Descuentos_Autorizados.py#L39) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [40](11_Descuentos_Autorizados.py#L40) | Guarda `False` en `lecturaCorrecta`. |
| [42](11_Descuentos_Autorizados.py#L42) | Repite el bloque mientras `opcion < 0) or (opcion > totalProductos` se cumple. |
| [43](11_Descuentos_Autorizados.py#L43) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [44](11_Descuentos_Autorizados.py#L44) | Guarda `True` en `lecturaCorrecta`. |
| [45](11_Descuentos_Autorizados.py#L45) | Intenta la operación que puede fallar. |
| [46](11_Descuentos_Autorizados.py#L46) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [47](11_Descuentos_Autorizados.py#L47) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [48](11_Descuentos_Autorizados.py#L48) | Guarda `False` en `lecturaCorrecta`. |
| [49](11_Descuentos_Autorizados.py#L49) | Toma esta rama si `opcion != 0` se cumple. |
| [50](11_Descuentos_Autorizados.py#L50) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [51](11_Descuentos_Autorizados.py#L51) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [52](11_Descuentos_Autorizados.py#L52) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [53](11_Descuentos_Autorizados.py#L53) | Guarda `True` en `lecturaCorrecta`. |
| [54](11_Descuentos_Autorizados.py#L54) | Intenta la operación que puede fallar. |
| [55](11_Descuentos_Autorizados.py#L55) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [56](11_Descuentos_Autorizados.py#L56) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [57](11_Descuentos_Autorizados.py#L57) | Guarda `False` en `lecturaCorrecta`. |
| [59](11_Descuentos_Autorizados.py#L59) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [60](11_Descuentos_Autorizados.py#L60) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [61](11_Descuentos_Autorizados.py#L61) | Guarda `True` en `lecturaCorrecta`. |
| [62](11_Descuentos_Autorizados.py#L62) | Intenta la operación que puede fallar. |
| [63](11_Descuentos_Autorizados.py#L63) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [64](11_Descuentos_Autorizados.py#L64) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [65](11_Descuentos_Autorizados.py#L65) | Guarda `False` en `lecturaCorrecta`. |
| [67](11_Descuentos_Autorizados.py#L67) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [68](11_Descuentos_Autorizados.py#L68) | Imprime `"\nProducto agregado a su pedido."`. |
| [69](11_Descuentos_Autorizados.py#L69) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [70](11_Descuentos_Autorizados.py#L70) | Toma esta rama si `opcion == 0` se cumple. |
| [71](11_Descuentos_Autorizados.py#L71) | Sale del ciclo o de la alternativa actual. |
| [73](11_Descuentos_Autorizados.py#L73) | Guarda `0` en `totalUnidades`. |
| [74](11_Descuentos_Autorizados.py#L74) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [75](11_Descuentos_Autorizados.py#L75) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [76](11_Descuentos_Autorizados.py#L76) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [77](11_Descuentos_Autorizados.py#L77) | Imprime `"\nNo se realizo ninguna compra."`. |
| [78](11_Descuentos_Autorizados.py#L78) | Termina aquí la función y devuelve `0`. |
| [80](11_Descuentos_Autorizados.py#L80) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [81](11_Descuentos_Autorizados.py#L81) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [82](11_Descuentos_Autorizados.py#L82) | Lee una línea completa para `nombreCliente`. |
| [83](11_Descuentos_Autorizados.py#L83) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [84](11_Descuentos_Autorizados.py#L84) | Lee una línea completa para `telefonoCliente`. |
| [86](11_Descuentos_Autorizados.py#L86) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [87](11_Descuentos_Autorizados.py#L87) | Muestra sin cambiar de línea `"\nPorcentaje de descuento (0 a 100): "`. |
| [88](11_Descuentos_Autorizados.py#L88) | Guarda `True` en `lecturaCorrecta`. |
| [89](11_Descuentos_Autorizados.py#L89) | Intenta la operación que puede fallar. |
| [90](11_Descuentos_Autorizados.py#L90) | Lee el siguiente dato y lo convierte a número para `porcentajeDescuento`. |
| [91](11_Descuentos_Autorizados.py#L91) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [92](11_Descuentos_Autorizados.py#L92) | Guarda `False` en `lecturaCorrecta`. |
| [93](11_Descuentos_Autorizados.py#L93) | Repite el bloque mientras `(not lecturaCorrecta) or (porcentajeDescuento < 0)) or (porcentajeDescuento > 100` se cumple. |
| [94](11_Descuentos_Autorizados.py#L94) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [95](11_Descuentos_Autorizados.py#L95) | Muestra sin cambiar de línea `"Porcentaje invalido (0 a 100): "`. |
| [96](11_Descuentos_Autorizados.py#L96) | Guarda `True` en `lecturaCorrecta`. |
| [97](11_Descuentos_Autorizados.py#L97) | Intenta la operación que puede fallar. |
| [98](11_Descuentos_Autorizados.py#L98) | Lee el siguiente dato y lo convierte a número para `porcentajeDescuento`. |
| [99](11_Descuentos_Autorizados.py#L99) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [100](11_Descuentos_Autorizados.py#L100) | Guarda `False` en `lecturaCorrecta`. |
| [102](11_Descuentos_Autorizados.py#L102) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [103](11_Descuentos_Autorizados.py#L103) | Guarda `obtenerFecha()` en `fecha`. |
| [105](11_Descuentos_Autorizados.py#L105) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [107](11_Descuentos_Autorizados.py#L107) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [108](11_Descuentos_Autorizados.py#L108) | Termina aquí la función y devuelve `0`. |
| [110](11_Descuentos_Autorizados.py#L110) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [112](11_Descuentos_Autorizados.py#L112) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [114](11_Descuentos_Autorizados.py#L114) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [115](11_Descuentos_Autorizados.py#L115) | Termina aquí la función y devuelve `0`. |

Líneas [117–167](11_Descuentos_Autorizados.py#L117): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../../../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [168–220](11_Descuentos_Autorizados.py#L168): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="11-descuentos-autorizados-l221"></a>

| Línea | Qué hace |
|---:|---|
| [221](11_Descuentos_Autorizados.py#L221) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [222](11_Descuentos_Autorizados.py#L222) | Imprime `"==============================================================="`. |
| [223](11_Descuentos_Autorizados.py#L223) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [224](11_Descuentos_Autorizados.py#L224) | Imprime `"                     Tu perfumeria preferida"`. |
| [225](11_Descuentos_Autorizados.py#L225) | Imprime `"==============================================================="`. |

Líneas [227–236](11_Descuentos_Autorizados.py#L227): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="11-descuentos-autorizados-l237"></a>

| Línea | Qué hace |
|---:|---|
| [237](11_Descuentos_Autorizados.py#L237) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [238](11_Descuentos_Autorizados.py#L238) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [239](11_Descuentos_Autorizados.py#L239) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [240](11_Descuentos_Autorizados.py#L240) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="11-descuentos-autorizados-l242"></a>

| Línea | Qué hace |
|---:|---|
| [242](11_Descuentos_Autorizados.py#L242) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [243](11_Descuentos_Autorizados.py#L243) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [244](11_Descuentos_Autorizados.py#L244) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [245](11_Descuentos_Autorizados.py#L245) | Termina aquí la función y devuelve `0`. |

<a id="11-descuentos-autorizados-l247"></a>

| Línea | Qué hace |
|---:|---|
| [247](11_Descuentos_Autorizados.py#L247) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [248](11_Descuentos_Autorizados.py#L248) | Guarda `0.0` en `itbis`. |
| [249](11_Descuentos_Autorizados.py#L249) | Guarda `subtotal * 0.18` en `itbis`. |
| [250](11_Descuentos_Autorizados.py#L250) | Termina aquí la función y devuelve `itbis`. |

<a id="11-descuentos-autorizados-l252"></a>

| Línea | Qué hace |
|---:|---|
| [252](11_Descuentos_Autorizados.py#L252) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [253](11_Descuentos_Autorizados.py#L253) | Guarda `0` en `subtotal`. |
| [254](11_Descuentos_Autorizados.py#L254) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [255](11_Descuentos_Autorizados.py#L255) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [257](11_Descuentos_Autorizados.py#L257) | Guarda `subtotal * porcentajeDescuento / 100.0` en `descuento`. |
| [258](11_Descuentos_Autorizados.py#L258) | Guarda `subtotal - descuento` en `baseImponible`. |
| [259](11_Descuentos_Autorizados.py#L259) | Termina aquí la función y devuelve `baseImponible + calcularITBIS(baseImponible)`. |

<a id="11-descuentos-autorizados-l261"></a>

| Línea | Qué hace |
|---:|---|
| [261](11_Descuentos_Autorizados.py#L261) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [262](11_Descuentos_Autorizados.py#L262) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [264–288](11_Descuentos_Autorizados.py#L264): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [289–322](11_Descuentos_Autorizados.py#L289): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l251).

<a id="11-descuentos-autorizados-l323"></a>

| Línea | Qué hace |
|---:|---|
| [323](11_Descuentos_Autorizados.py#L323) | Define `mostrarFactura` con los parámetros `cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha`. El cuerpo se ejecuta al invocarla. |
| [324](11_Descuentos_Autorizados.py#L324) | Guarda `0` en `subtotal`. |
| [325](11_Descuentos_Autorizados.py#L325) | Guarda `0.0` en `itbis`. |
| [326](11_Descuentos_Autorizados.py#L326) | Guarda `0.0` en `totalGeneral`. |
| [327](11_Descuentos_Autorizados.py#L327) | Guarda `0.0` en `importe`. |
| [328](11_Descuentos_Autorizados.py#L328) | Guarda `0` en `totalUnidades`. |
| [329](11_Descuentos_Autorizados.py#L329) | Imprime `"\n\n========================================================================"`. |
| [330](11_Descuentos_Autorizados.py#L330) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [331](11_Descuentos_Autorizados.py#L331) | Imprime `"                         FACTURA DE COMPRA"`. |
| [332](11_Descuentos_Autorizados.py#L332) | Imprime `"========================================================================"`. |
| [334](11_Descuentos_Autorizados.py#L334) | Imprime `f"Numero de recibo: {numeroRecibo}"`. |
| [335](11_Descuentos_Autorizados.py#L335) | Imprime `f"Fecha: {fecha}"`. |
| [336](11_Descuentos_Autorizados.py#L336) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [337](11_Descuentos_Autorizados.py#L337) | Imprime `f"Perfil: {perfilActivo}"`. |
| [339](11_Descuentos_Autorizados.py#L339) | Imprime `f"Nombre del cliente: {nombreCliente}"`. |
| [340](11_Descuentos_Autorizados.py#L340) | Imprime `f"Numero de telefono: {telefonoCliente}"`. |
| [341](11_Descuentos_Autorizados.py#L341) | Termina la línea de salida. |
| [342](11_Descuentos_Autorizados.py#L342) | Imprime `f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}"`. |
| [343](11_Descuentos_Autorizados.py#L343) | Imprime `"------------------------------------------------------------------------"`. |
| [345](11_Descuentos_Autorizados.py#L345) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [347](11_Descuentos_Autorizados.py#L347) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [348](11_Descuentos_Autorizados.py#L348) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [349](11_Descuentos_Autorizados.py#L349) | Imprime `f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}"`. |
| [350](11_Descuentos_Autorizados.py#L350) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [351](11_Descuentos_Autorizados.py#L351) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [353](11_Descuentos_Autorizados.py#L353) | Guarda `subtotal * porcentajeDescuento / 100.0` en `descuento`. |
| [354](11_Descuentos_Autorizados.py#L354) | Guarda `subtotal - descuento` en `baseImponible`. |
| [355](11_Descuentos_Autorizados.py#L355) | Guarda `calcularITBIS(baseImponible)` en `itbis`. |
| [357](11_Descuentos_Autorizados.py#L357) | Guarda `baseImponible + itbis` en `totalGeneral`. |
| [358](11_Descuentos_Autorizados.py#L358) | Imprime `"------------------------------------------------------------------------"`. |
| [359](11_Descuentos_Autorizados.py#L359) | Imprime `f"Total de unidades: {totalUnidades}"`. |
| [360](11_Descuentos_Autorizados.py#L360) | Imprime `f"Subtotal: RD$ {subtotal:.2f}"`. |
| [361](11_Descuentos_Autorizados.py#L361) | Imprime `f"Descuento ({porcentajeDescuento:.2f}%): RD$ {descuento:.2f}"`. |
| [362](11_Descuentos_Autorizados.py#L362) | Imprime `f"Base para ITBIS: RD$ {baseImponible:.2f}"`. |
| [363](11_Descuentos_Autorizados.py#L363) | Imprime `f"ITBIS (18%): RD$ {itbis:.2f}"`. |
| [364](11_Descuentos_Autorizados.py#L364) | Imprime `"------------------------------------------------------------------------"`. |
| [365](11_Descuentos_Autorizados.py#L365) | Imprime `f"TOTAL GENERAL: RD$ {totalGeneral:.2f}"`. |
| [366](11_Descuentos_Autorizados.py#L366) | Imprime `"========================================================================"`. |
| [367](11_Descuentos_Autorizados.py#L367) | Imprime `"Gracias por comprar en Accesorios Mashiaj."`. |

<a id="11-descuentos-autorizados-l369"></a>

| Línea | Qué hace |
|---:|---|
| [369](11_Descuentos_Autorizados.py#L369) | Define `guardarRecibo` con los parámetros `cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha`. El cuerpo se ejecuta al invocarla. |
| [371](11_Descuentos_Autorizados.py#L371) | Guarda `abrir_w("recibo.txt")` en `archivo`. |
| [373](11_Descuentos_Autorizados.py#L373) | Toma esta rama si `archivo is None` se cumple. |
| [374](11_Descuentos_Autorizados.py#L374) | Imprime `"Error al abrir el archivo recibo.txt"`. |
| [375](11_Descuentos_Autorizados.py#L375) | Termina aquí la función. |
| [376](11_Descuentos_Autorizados.py#L376) | Guarda `0` en `subtotal`. |
| [377](11_Descuentos_Autorizados.py#L377) | Guarda `0.0` en `itbis`. |
| [378](11_Descuentos_Autorizados.py#L378) | Guarda `0.0` en `totalGeneral`. |
| [379](11_Descuentos_Autorizados.py#L379) | Guarda `0.0` en `importe`. |
| [380](11_Descuentos_Autorizados.py#L380) | Guarda `0` en `totalUnidades`. |
| [382](11_Descuentos_Autorizados.py#L382) | Guarda `\n")` en `archivo.write("\n\n==============================================================`. |
| [383](11_Descuentos_Autorizados.py#L383) | Ejecuta `archivo.write("                       ACCESORIOS MASHIAJ\n")` con los valores disponibles en este punto. |
| [384](11_Descuentos_Autorizados.py#L384) | Ejecuta `archivo.write("                         FACTURA DE COMPRA\n")` con los valores disponibles en este punto. |
| [385](11_Descuentos_Autorizados.py#L385) | Guarda `\n")` en `archivo.write("==============================================================`. |
| [387](11_Descuentos_Autorizados.py#L387) | Ejecuta `archivo.write(f"Numero de recibo: {numeroRecibo}\n")` con los valores disponibles en este punto. |
| [388](11_Descuentos_Autorizados.py#L388) | Ejecuta `archivo.write(f"Fecha: {fecha}\n")` con los valores disponibles en este punto. |
| [389](11_Descuentos_Autorizados.py#L389) | Ejecuta `archivo.write(f"Usuario: {usuarioActivo}\n")` con los valores disponibles en este punto. |
| [390](11_Descuentos_Autorizados.py#L390) | Ejecuta `archivo.write(f"Perfil: {perfilActivo}\n")` con los valores disponibles en este punto. |
| [392](11_Descuentos_Autorizados.py#L392) | Ejecuta `archivo.write(f"Nombre del cliente: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [393](11_Descuentos_Autorizados.py#L393) | Ejecuta `archivo.write(f"Numero de telefono: {telefonoCliente}\n")` con los valores disponibles en este punto. |
| [394](11_Descuentos_Autorizados.py#L394) | Ejecuta `archivo.write("\n")` con los valores disponibles en este punto. |
| [395](11_Descuentos_Autorizados.py#L395) | Ejecuta `archivo.write(f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}\n")` con los valores disponibles en este punto. |
| [396](11_Descuentos_Autorizados.py#L396) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [398](11_Descuentos_Autorizados.py#L398) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [400](11_Descuentos_Autorizados.py#L400) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [401](11_Descuentos_Autorizados.py#L401) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [402](11_Descuentos_Autorizados.py#L402) | Ejecuta `archivo.write(f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}\n")` con los valores disponibles en este punto. |
| [403](11_Descuentos_Autorizados.py#L403) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [404](11_Descuentos_Autorizados.py#L404) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [406](11_Descuentos_Autorizados.py#L406) | Guarda `subtotal * porcentajeDescuento / 100.0` en `descuento`. |
| [407](11_Descuentos_Autorizados.py#L407) | Guarda `subtotal - descuento` en `baseImponible`. |
| [408](11_Descuentos_Autorizados.py#L408) | Guarda `calcularITBIS(baseImponible)` en `itbis`. |
| [410](11_Descuentos_Autorizados.py#L410) | Guarda `baseImponible + itbis` en `totalGeneral`. |
| [411](11_Descuentos_Autorizados.py#L411) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [412](11_Descuentos_Autorizados.py#L412) | Ejecuta `archivo.write(f"Total de unidades: {totalUnidades}\n")` con los valores disponibles en este punto. |
| [413](11_Descuentos_Autorizados.py#L413) | Ejecuta `archivo.write(f"Subtotal: RD$ {subtotal:.2f}\n")` con los valores disponibles en este punto. |
| [414](11_Descuentos_Autorizados.py#L414) | Ejecuta `archivo.write(f"Descuento ({porcentajeDescuento:.2f}%): RD$ {descuento:.2f}\n")` con los valores disponibles en este punto. |
| [415](11_Descuentos_Autorizados.py#L415) | Ejecuta `archivo.write(f"Base para ITBIS: RD$ {baseImponible:.2f}\n")` con los valores disponibles en este punto. |
| [416](11_Descuentos_Autorizados.py#L416) | Ejecuta `archivo.write(f"ITBIS (18%): RD$ {itbis:.2f}\n")` con los valores disponibles en este punto. |
| [417](11_Descuentos_Autorizados.py#L417) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [418](11_Descuentos_Autorizados.py#L418) | Ejecuta `archivo.write(f"TOTAL GENERAL: RD$ {totalGeneral:.2f}\n")` con los valores disponibles en este punto. |
| [419](11_Descuentos_Autorizados.py#L419) | Guarda `\n")` en `archivo.write("==============================================================`. |
| [420](11_Descuentos_Autorizados.py#L420) | Ejecuta `archivo.write("Gracias por comprar en Accesorios Mashiaj.\n")` con los valores disponibles en este punto. |
| [422](11_Descuentos_Autorizados.py#L422) | Toma esta rama si `archivo is not None` se cumple. |
| [423](11_Descuentos_Autorizados.py#L423) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [424](11_Descuentos_Autorizados.py#L424) | Imprime `"\nFactura guardada en recibo.txt"`. |

Líneas [426–444](11_Descuentos_Autorizados.py#L426): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 380](../../../AccMashEtapa6.py#L380); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l380).

Líneas [445–451](11_Descuentos_Autorizados.py#L445): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [452–459](11_Descuentos_Autorizados.py#L452): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [460–469](11_Descuentos_Autorizados.py#L460): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="11-descuentos-autorizados-l470"></a>

| Línea | Qué hace |
|---:|---|
| [470](11_Descuentos_Autorizados.py#L470) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [471](11_Descuentos_Autorizados.py#L471) | Guarda `leer_caracter()` en `inicial`. |
| [472](11_Descuentos_Autorizados.py#L472) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [473](11_Descuentos_Autorizados.py#L473) | Termina aquí la función y devuelve `""`. |
| [474](11_Descuentos_Autorizados.py#L474) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="11-descuentos-autorizados-l476"></a>

| Línea | Qué hace |
|---:|---|
| [476](11_Descuentos_Autorizados.py#L476) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [477](11_Descuentos_Autorizados.py#L477) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="11-descuentos-autorizados-l479"></a>

| Línea | Qué hace |
|---:|---|
| [479](11_Descuentos_Autorizados.py#L479) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [480](11_Descuentos_Autorizados.py#L480) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [481](11_Descuentos_Autorizados.py#L481) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [483–497](11_Descuentos_Autorizados.py#L483): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="11-descuentos-autorizados-l498"></a>

| Línea | Qué hace |
|---:|---|
| [498](11_Descuentos_Autorizados.py#L498) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [499](11_Descuentos_Autorizados.py#L499) | Intenta la operación que puede fallar. |
| [500](11_Descuentos_Autorizados.py#L500) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [501](11_Descuentos_Autorizados.py#L501) | Define qué ocurre en la ruta `except OSError`. |
| [502](11_Descuentos_Autorizados.py#L502) | Termina aquí la función y devuelve `None`. |

<a id="11-descuentos-autorizados-l504"></a>

| Línea | Qué hace |
|---:|---|
| [504](11_Descuentos_Autorizados.py#L504) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [505](11_Descuentos_Autorizados.py#L505) | Intenta la operación que puede fallar. |
| [506](11_Descuentos_Autorizados.py#L506) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [507](11_Descuentos_Autorizados.py#L507) | Define qué ocurre en la ruta `except OSError`. |
| [508](11_Descuentos_Autorizados.py#L508) | Termina aquí la función y devuelve `None`. |

<a id="11-descuentos-autorizados-l510"></a>

| Línea | Qué hace |
|---:|---|
| [510](11_Descuentos_Autorizados.py#L510) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [511](11_Descuentos_Autorizados.py#L511) | Intenta la operación que puede fallar. |
| [512](11_Descuentos_Autorizados.py#L512) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [513](11_Descuentos_Autorizados.py#L513) | Define qué ocurre en la ruta `except OSError`. |
| [514](11_Descuentos_Autorizados.py#L514) | Termina aquí la función y devuelve `None`. |

<a id="11-descuentos-autorizados-l516"></a>

| Línea | Qué hace |
|---:|---|
| [516](11_Descuentos_Autorizados.py#L516) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [517](11_Descuentos_Autorizados.py#L517) | Ejecuta el programa principal y entrega su código de salida al sistema. |
