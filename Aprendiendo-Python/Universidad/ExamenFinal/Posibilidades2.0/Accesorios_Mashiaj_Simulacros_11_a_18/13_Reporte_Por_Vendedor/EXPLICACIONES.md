# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [13_Reporte_Por_Vendedor.py](13_Reporte_Por_Vendedor.py)

SIMULACRO 13 - REPORTE POR VENDEDOR. CAMBIO PRINCIPAL: El Dueno consulta ventas totales y recibos de un usuario especifico. Basado en Accesorios Mashiaj - Etapa 6.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/13_Reporte_Por_Vendedor/13_Reporte_Por_Vendedor.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2 ↵ demo`.

Líneas [1–11](13_Reporte_Por_Vendedor.py#L1): `# SIMULACRO 13 - REPORTE POR VENDEDOR. CAMBIO PRINCIPAL: El Dueno consulta ventas totales y recibos de un usuario especifico. Basado en Accesorios Mashiaj - Etapa 6.`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../../../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="13-reporte-por-vendedor-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](13_Reporte_Por_Vendedor.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](13_Reporte_Por_Vendedor.py#L13) | Guarda `True` en `lecturaCorrecta`. |
| [14](13_Reporte_Por_Vendedor.py#L14) | Guarda `0` en `opcion`. |
| [15](13_Reporte_Por_Vendedor.py#L15) | Guarda `0` en `cantidad`. |
| [17](13_Reporte_Por_Vendedor.py#L17) | Guarda `""` en `nombreCliente`. |
| [18](13_Reporte_Por_Vendedor.py#L18) | Guarda `""` en `telefonoCliente`. |
| [20](13_Reporte_Por_Vendedor.py#L20) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [22](13_Reporte_Por_Vendedor.py#L22) | Toma esta rama si `not validarUsuario()` se cumple. |
| [23](13_Reporte_Por_Vendedor.py#L23) | Termina aquí la función y devuelve `0`. |
| [25](13_Reporte_Por_Vendedor.py#L25) | Toma esta rama si `not cargarMenu()` se cumple. |
| [26](13_Reporte_Por_Vendedor.py#L26) | Termina aquí la función y devuelve `0`. |
| [27](13_Reporte_Por_Vendedor.py#L27) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [29](13_Reporte_Por_Vendedor.py#L29) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [30](13_Reporte_Por_Vendedor.py#L30) | Guarda `0` en `opcionInicial`. |
| [31](13_Reporte_Por_Vendedor.py#L31) | Imprime `"\n1. Realizar venta"`. |
| [32](13_Reporte_Por_Vendedor.py#L32) | Imprime `"2. Reporte por vendedor"`. |
| [33](13_Reporte_Por_Vendedor.py#L33) | Muestra sin cambiar de línea `"Seleccione: "`. |
| [34](13_Reporte_Por_Vendedor.py#L34) | Guarda `True` en `lecturaCorrecta`. |
| [35](13_Reporte_Por_Vendedor.py#L35) | Intenta la operación que puede fallar. |
| [36](13_Reporte_Por_Vendedor.py#L36) | Lee el siguiente dato y lo convierte a número para `opcionInicial`. |
| [37](13_Reporte_Por_Vendedor.py#L37) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [38](13_Reporte_Por_Vendedor.py#L38) | Guarda `False` en `lecturaCorrecta`. |
| [39](13_Reporte_Por_Vendedor.py#L39) | Repite el bloque mientras `(not lecturaCorrecta) or (opcionInicial < 1)) or (opcionInicial > 2` se cumple. |
| [40](13_Reporte_Por_Vendedor.py#L40) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [41](13_Reporte_Por_Vendedor.py#L41) | Muestra sin cambiar de línea `"Seleccione 1 o 2: "`. |
| [42](13_Reporte_Por_Vendedor.py#L42) | Guarda `True` en `lecturaCorrecta`. |
| [43](13_Reporte_Por_Vendedor.py#L43) | Intenta la operación que puede fallar. |
| [44](13_Reporte_Por_Vendedor.py#L44) | Lee el siguiente dato y lo convierte a número para `opcionInicial`. |
| [45](13_Reporte_Por_Vendedor.py#L45) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [46](13_Reporte_Por_Vendedor.py#L46) | Guarda `False` en `lecturaCorrecta`. |
| [47](13_Reporte_Por_Vendedor.py#L47) | Toma esta rama si `opcionInicial == 2` se cumple. |
| [48](13_Reporte_Por_Vendedor.py#L48) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [49](13_Reporte_Por_Vendedor.py#L49) | Ejecuta `reportePorVendedor()` con los valores disponibles en este punto. |
| [50](13_Reporte_Por_Vendedor.py#L50) | Termina aquí la función y devuelve `0`. |
| [52](13_Reporte_Por_Vendedor.py#L52) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [53](13_Reporte_Por_Vendedor.py#L53) | Imprime `f"Perfil: {perfilActivo}"`. |
| [54](13_Reporte_Por_Vendedor.py#L54) | Repite el bloque mientras `True` se cumple. |
| [55](13_Reporte_Por_Vendedor.py#L55) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [56](13_Reporte_Por_Vendedor.py#L56) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [57](13_Reporte_Por_Vendedor.py#L57) | Guarda `True` en `lecturaCorrecta`. |
| [58](13_Reporte_Por_Vendedor.py#L58) | Intenta la operación que puede fallar. |
| [59](13_Reporte_Por_Vendedor.py#L59) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [60](13_Reporte_Por_Vendedor.py#L60) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [61](13_Reporte_Por_Vendedor.py#L61) | Guarda `False` en `lecturaCorrecta`. |
| [63](13_Reporte_Por_Vendedor.py#L63) | Repite el bloque mientras `opcion < 0) or (opcion > totalProductos` se cumple. |
| [64](13_Reporte_Por_Vendedor.py#L64) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [65](13_Reporte_Por_Vendedor.py#L65) | Guarda `True` en `lecturaCorrecta`. |
| [66](13_Reporte_Por_Vendedor.py#L66) | Intenta la operación que puede fallar. |
| [67](13_Reporte_Por_Vendedor.py#L67) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [68](13_Reporte_Por_Vendedor.py#L68) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [69](13_Reporte_Por_Vendedor.py#L69) | Guarda `False` en `lecturaCorrecta`. |
| [70](13_Reporte_Por_Vendedor.py#L70) | Toma esta rama si `opcion != 0` se cumple. |
| [71](13_Reporte_Por_Vendedor.py#L71) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [72](13_Reporte_Por_Vendedor.py#L72) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [73](13_Reporte_Por_Vendedor.py#L73) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [74](13_Reporte_Por_Vendedor.py#L74) | Guarda `True` en `lecturaCorrecta`. |
| [75](13_Reporte_Por_Vendedor.py#L75) | Intenta la operación que puede fallar. |
| [76](13_Reporte_Por_Vendedor.py#L76) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [77](13_Reporte_Por_Vendedor.py#L77) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [78](13_Reporte_Por_Vendedor.py#L78) | Guarda `False` en `lecturaCorrecta`. |
| [80](13_Reporte_Por_Vendedor.py#L80) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [81](13_Reporte_Por_Vendedor.py#L81) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [82](13_Reporte_Por_Vendedor.py#L82) | Guarda `True` en `lecturaCorrecta`. |
| [83](13_Reporte_Por_Vendedor.py#L83) | Intenta la operación que puede fallar. |
| [84](13_Reporte_Por_Vendedor.py#L84) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [85](13_Reporte_Por_Vendedor.py#L85) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [86](13_Reporte_Por_Vendedor.py#L86) | Guarda `False` en `lecturaCorrecta`. |
| [88](13_Reporte_Por_Vendedor.py#L88) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [89](13_Reporte_Por_Vendedor.py#L89) | Imprime `"\nProducto agregado a su pedido."`. |
| [90](13_Reporte_Por_Vendedor.py#L90) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [91](13_Reporte_Por_Vendedor.py#L91) | Toma esta rama si `opcion == 0` se cumple. |
| [92](13_Reporte_Por_Vendedor.py#L92) | Sale del ciclo o de la alternativa actual. |
| [94](13_Reporte_Por_Vendedor.py#L94) | Guarda `0` en `totalUnidades`. |
| [95](13_Reporte_Por_Vendedor.py#L95) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [96](13_Reporte_Por_Vendedor.py#L96) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [97](13_Reporte_Por_Vendedor.py#L97) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [98](13_Reporte_Por_Vendedor.py#L98) | Imprime `"\nNo se realizo ninguna compra."`. |
| [99](13_Reporte_Por_Vendedor.py#L99) | Termina aquí la función y devuelve `0`. |
| [101](13_Reporte_Por_Vendedor.py#L101) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [102](13_Reporte_Por_Vendedor.py#L102) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [103](13_Reporte_Por_Vendedor.py#L103) | Lee una línea completa para `nombreCliente`. |
| [104](13_Reporte_Por_Vendedor.py#L104) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [105](13_Reporte_Por_Vendedor.py#L105) | Lee una línea completa para `telefonoCliente`. |
| [107](13_Reporte_Por_Vendedor.py#L107) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [108](13_Reporte_Por_Vendedor.py#L108) | Guarda `obtenerFecha()` en `fecha`. |
| [110](13_Reporte_Por_Vendedor.py#L110) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [112](13_Reporte_Por_Vendedor.py#L112) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [113](13_Reporte_Por_Vendedor.py#L113) | Termina aquí la función y devuelve `0`. |
| [115](13_Reporte_Por_Vendedor.py#L115) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [117](13_Reporte_Por_Vendedor.py#L117) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [119](13_Reporte_Por_Vendedor.py#L119) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [120](13_Reporte_Por_Vendedor.py#L120) | Termina aquí la función y devuelve `0`. |

Líneas [122–172](13_Reporte_Por_Vendedor.py#L122): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../../../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [173–225](13_Reporte_Por_Vendedor.py#L173): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="13-reporte-por-vendedor-l226"></a>

| Línea | Qué hace |
|---:|---|
| [226](13_Reporte_Por_Vendedor.py#L226) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [227](13_Reporte_Por_Vendedor.py#L227) | Imprime `"==============================================================="`. |
| [228](13_Reporte_Por_Vendedor.py#L228) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [229](13_Reporte_Por_Vendedor.py#L229) | Imprime `"                     Tu perfumeria preferida"`. |
| [230](13_Reporte_Por_Vendedor.py#L230) | Imprime `"==============================================================="`. |

Líneas [232–241](13_Reporte_Por_Vendedor.py#L232): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="13-reporte-por-vendedor-l242"></a>

| Línea | Qué hace |
|---:|---|
| [242](13_Reporte_Por_Vendedor.py#L242) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [243](13_Reporte_Por_Vendedor.py#L243) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [244](13_Reporte_Por_Vendedor.py#L244) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [245](13_Reporte_Por_Vendedor.py#L245) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="13-reporte-por-vendedor-l247"></a>

| Línea | Qué hace |
|---:|---|
| [247](13_Reporte_Por_Vendedor.py#L247) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [248](13_Reporte_Por_Vendedor.py#L248) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [249](13_Reporte_Por_Vendedor.py#L249) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [250](13_Reporte_Por_Vendedor.py#L250) | Termina aquí la función y devuelve `0`. |

<a id="13-reporte-por-vendedor-l252"></a>

| Línea | Qué hace |
|---:|---|
| [252](13_Reporte_Por_Vendedor.py#L252) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [253](13_Reporte_Por_Vendedor.py#L253) | Guarda `0.0` en `itbis`. |
| [254](13_Reporte_Por_Vendedor.py#L254) | Guarda `subtotal * 0.18` en `itbis`. |
| [255](13_Reporte_Por_Vendedor.py#L255) | Termina aquí la función y devuelve `itbis`. |

<a id="13-reporte-por-vendedor-l257"></a>

| Línea | Qué hace |
|---:|---|
| [257](13_Reporte_Por_Vendedor.py#L257) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [258](13_Reporte_Por_Vendedor.py#L258) | Guarda `0` en `subtotal`. |
| [259](13_Reporte_Por_Vendedor.py#L259) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [260](13_Reporte_Por_Vendedor.py#L260) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [261](13_Reporte_Por_Vendedor.py#L261) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="13-reporte-por-vendedor-l263"></a>

| Línea | Qué hace |
|---:|---|
| [263](13_Reporte_Por_Vendedor.py#L263) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [264](13_Reporte_Por_Vendedor.py#L264) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [266–290](13_Reporte_Por_Vendedor.py#L266): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [291–324](13_Reporte_Por_Vendedor.py#L291): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [325–366](13_Reporte_Por_Vendedor.py#L325): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [367–419](13_Reporte_Por_Vendedor.py#L367): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [420–435](13_Reporte_Por_Vendedor.py#L420): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [clientes.py, desde la línea 4](../../../Posibilidades/03_Proyecto_Modular/clientes.py#L4); [leer la explicación línea por línea](../../../Posibilidades/03_Proyecto_Modular/EXPLICACIONES.md#clientes-l4).

Líneas [436–442](13_Reporte_Por_Vendedor.py#L436): `def quitarEspacios(texto):`. Las instrucciones se repiten en [12_Cierre_Caja_Diario.py, desde la línea 435](../12_Cierre_Caja_Diario/12_Cierre_Caja_Diario.py#L435); [leer la explicación línea por línea](../12_Cierre_Caja_Diario/EXPLICACIONES.md#12-cierre-caja-diario-l435).

<a id="13-reporte-por-vendedor-l443"></a>

| Línea | Qué hace |
|---:|---|
| [443](13_Reporte_Por_Vendedor.py#L443) | Define `reportePorVendedor` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [444](13_Reporte_Por_Vendedor.py#L444) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [445](13_Reporte_Por_Vendedor.py#L445) | Imprime `"Acceso denegado."`. |
| [446](13_Reporte_Por_Vendedor.py#L446) | Termina aquí la función. |
| [447](13_Reporte_Por_Vendedor.py#L447) | Guarda `""` en `buscado`. |
| [448](13_Reporte_Por_Vendedor.py#L448) | Muestra sin cambiar de línea `"\nUsuario del vendedor a consultar: "`. |
| [449](13_Reporte_Por_Vendedor.py#L449) | Lee una línea completa para `buscado`. |
| [450](13_Reporte_Por_Vendedor.py#L450) | Guarda `abrir_r("ventas.txt")` en `archivo`. |
| [451](13_Reporte_Por_Vendedor.py#L451) | Toma esta rama si `archivo is None` se cumple. |
| [452](13_Reporte_Por_Vendedor.py#L452) | Imprime `"No existe ventas.txt todavia."`. |
| [453](13_Reporte_Por_Vendedor.py#L453) | Termina aquí la función. |
| [454](13_Reporte_Por_Vendedor.py#L454) | Guarda `""` en `linea`. |
| [455](13_Reporte_Por_Vendedor.py#L455) | Lee una línea completa para `linea`. |
| [457](13_Reporte_Por_Vendedor.py#L457) | Lee una línea completa para `linea`. |
| [459](13_Reporte_Por_Vendedor.py#L459) | Guarda `0` en `cantidad`. |
| [460](13_Reporte_Por_Vendedor.py#L460) | Guarda `0` en `total`. |
| [461](13_Reporte_Por_Vendedor.py#L461) | Imprime `"\nRECIBOS ENCONTRADOS:"`. |
| [462](13_Reporte_Por_Vendedor.py#L462) | Repite el bloque mientras `True` se cumple. |
| [463](13_Reporte_Por_Vendedor.py#L463) | Lee una línea completa para `lineaLeida10`. |
| [464](13_Reporte_Por_Vendedor.py#L464) | Toma esta rama si `lineaLeida10 is not None` se cumple. |
| [465](13_Reporte_Por_Vendedor.py#L465) | Guarda `lineaLeida10` en `linea`. |
| [466](13_Reporte_Por_Vendedor.py#L466) | Toma esta rama si `lineaLeida10 is None` se cumple. |
| [467](13_Reporte_Por_Vendedor.py#L467) | Sale del ciclo o de la alternativa actual. |
| [468](13_Reporte_Por_Vendedor.py#L468) | Toma esta rama si `len(linea) < 84` se cumple. |
| [469](13_Reporte_Por_Vendedor.py#L469) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [470](13_Reporte_Por_Vendedor.py#L470) | Guarda `quitarEspacios(linea[12:12 + 27])` en `usuarioPerfil`. |
| [472](13_Reporte_Por_Vendedor.py#L472) | Guarda `usuarioPerfil.find(" (")` en `posicion`. |
| [473](13_Reporte_Por_Vendedor.py#L473) | Guarda `usuarioPerfil` en `usuario`. |
| [474](13_Reporte_Por_Vendedor.py#L474) | Toma esta rama si `posicion != -1` se cumple. |
| [475](13_Reporte_Por_Vendedor.py#L475) | Guarda `usuarioPerfil[0:0 + posicion]` en `usuario`. |
| [476](13_Reporte_Por_Vendedor.py#L476) | Toma esta rama si `usuario == buscado` se cumple. |
| [477](13_Reporte_Por_Vendedor.py#L477) | Imprime `f"Recibo {quitarEspacios(linea[0:0 + 12])}"`. |
| [478](13_Reporte_Por_Vendedor.py#L478) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [479](13_Reporte_Por_Vendedor.py#L479) | Añade al valor anterior de `total` la expresión `float(linea[83:])`. |
| [480](13_Reporte_Por_Vendedor.py#L480) | Toma esta rama si `archivo is not None` se cumple. |
| [481](13_Reporte_Por_Vendedor.py#L481) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [482](13_Reporte_Por_Vendedor.py#L482) | Imprime `f"Usuario: {buscado}"`. |
| [483](13_Reporte_Por_Vendedor.py#L483) | Imprime `f"Cantidad de ventas: {cantidad}"`. |
| [484](13_Reporte_Por_Vendedor.py#L484) | Imprime `f"Total vendido con ITBIS: RD$ {total:.2f}"`. |
| [487](13_Reporte_Por_Vendedor.py#L487) | Guarda `""` en `pendiente`. |

Líneas [489–495](13_Reporte_Por_Vendedor.py#L489): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [496–503](13_Reporte_Por_Vendedor.py#L496): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [504–513](13_Reporte_Por_Vendedor.py#L504): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="13-reporte-por-vendedor-l514"></a>

| Línea | Qué hace |
|---:|---|
| [514](13_Reporte_Por_Vendedor.py#L514) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [515](13_Reporte_Por_Vendedor.py#L515) | Guarda `leer_caracter()` en `inicial`. |
| [516](13_Reporte_Por_Vendedor.py#L516) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [517](13_Reporte_Por_Vendedor.py#L517) | Termina aquí la función y devuelve `""`. |
| [518](13_Reporte_Por_Vendedor.py#L518) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="13-reporte-por-vendedor-l520"></a>

| Línea | Qué hace |
|---:|---|
| [520](13_Reporte_Por_Vendedor.py#L520) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [521](13_Reporte_Por_Vendedor.py#L521) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="13-reporte-por-vendedor-l523"></a>

| Línea | Qué hace |
|---:|---|
| [523](13_Reporte_Por_Vendedor.py#L523) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [524](13_Reporte_Por_Vendedor.py#L524) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [525](13_Reporte_Por_Vendedor.py#L525) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [527–541](13_Reporte_Por_Vendedor.py#L527): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="13-reporte-por-vendedor-l542"></a>

| Línea | Qué hace |
|---:|---|
| [542](13_Reporte_Por_Vendedor.py#L542) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [543](13_Reporte_Por_Vendedor.py#L543) | Intenta la operación que puede fallar. |
| [544](13_Reporte_Por_Vendedor.py#L544) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [545](13_Reporte_Por_Vendedor.py#L545) | Define qué ocurre en la ruta `except OSError`. |
| [546](13_Reporte_Por_Vendedor.py#L546) | Termina aquí la función y devuelve `None`. |

<a id="13-reporte-por-vendedor-l548"></a>

| Línea | Qué hace |
|---:|---|
| [548](13_Reporte_Por_Vendedor.py#L548) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [549](13_Reporte_Por_Vendedor.py#L549) | Intenta la operación que puede fallar. |
| [550](13_Reporte_Por_Vendedor.py#L550) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [551](13_Reporte_Por_Vendedor.py#L551) | Define qué ocurre en la ruta `except OSError`. |
| [552](13_Reporte_Por_Vendedor.py#L552) | Termina aquí la función y devuelve `None`. |

<a id="13-reporte-por-vendedor-l554"></a>

| Línea | Qué hace |
|---:|---|
| [554](13_Reporte_Por_Vendedor.py#L554) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [555](13_Reporte_Por_Vendedor.py#L555) | Intenta la operación que puede fallar. |
| [556](13_Reporte_Por_Vendedor.py#L556) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [557](13_Reporte_Por_Vendedor.py#L557) | Define qué ocurre en la ruta `except OSError`. |
| [558](13_Reporte_Por_Vendedor.py#L558) | Termina aquí la función y devuelve `None`. |

<a id="13-reporte-por-vendedor-l560"></a>

| Línea | Qué hace |
|---:|---|
| [560](13_Reporte_Por_Vendedor.py#L560) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [561](13_Reporte_Por_Vendedor.py#L561) | Ejecuta el programa principal y entrega su código de salida al sistema. |
