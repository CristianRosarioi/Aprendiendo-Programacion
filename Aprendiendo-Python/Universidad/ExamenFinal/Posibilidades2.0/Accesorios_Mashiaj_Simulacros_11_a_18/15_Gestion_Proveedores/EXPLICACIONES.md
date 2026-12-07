# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [15_Gestion_Proveedores.py](15_Gestion_Proveedores.py)

SIMULACRO 15 - PROVEEDORES. CAMBIO PRINCIPAL: El Dueno registra, lista y busca proveedores en proveedores.txt. Basado en Accesorios Mashiaj - Etapa 6.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/15_Gestion_Proveedores/15_Gestion_Proveedores.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2 1 9 ↵ Norte ↵ 000 ↵ Frasco ↵ Centro ↵ 2 3 9 0`.

Líneas [1–11](15_Gestion_Proveedores.py#L1): `# SIMULACRO 15 - PROVEEDORES. CAMBIO PRINCIPAL: El Dueno registra, lista y busca proveedores en proveedores.txt. Basado en Accesorios Mashiaj - Etapa 6.`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../../../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="15-gestion-proveedores-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](15_Gestion_Proveedores.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](15_Gestion_Proveedores.py#L13) | Guarda `True` en `lecturaCorrecta`. |
| [14](15_Gestion_Proveedores.py#L14) | Guarda `0` en `opcion`. |
| [15](15_Gestion_Proveedores.py#L15) | Guarda `0` en `cantidad`. |
| [17](15_Gestion_Proveedores.py#L17) | Guarda `""` en `nombreCliente`. |
| [18](15_Gestion_Proveedores.py#L18) | Guarda `""` en `telefonoCliente`. |
| [20](15_Gestion_Proveedores.py#L20) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [22](15_Gestion_Proveedores.py#L22) | Toma esta rama si `not validarUsuario()` se cumple. |
| [23](15_Gestion_Proveedores.py#L23) | Termina aquí la función y devuelve `0`. |
| [25](15_Gestion_Proveedores.py#L25) | Toma esta rama si `not cargarMenu()` se cumple. |
| [26](15_Gestion_Proveedores.py#L26) | Termina aquí la función y devuelve `0`. |
| [27](15_Gestion_Proveedores.py#L27) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [29](15_Gestion_Proveedores.py#L29) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [30](15_Gestion_Proveedores.py#L30) | Guarda `0` en `inicial`. |
| [31](15_Gestion_Proveedores.py#L31) | Imprime `"\n1. Realizar venta"`. |
| [32](15_Gestion_Proveedores.py#L32) | Imprime `"2. Administrar proveedores"`. |
| [33](15_Gestion_Proveedores.py#L33) | Muestra sin cambiar de línea `"Seleccione: "`. |
| [34](15_Gestion_Proveedores.py#L34) | Guarda `True` en `lecturaCorrecta`. |
| [35](15_Gestion_Proveedores.py#L35) | Intenta la operación que puede fallar. |
| [36](15_Gestion_Proveedores.py#L36) | Lee el siguiente dato y lo convierte a número para `inicial`. |
| [37](15_Gestion_Proveedores.py#L37) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [38](15_Gestion_Proveedores.py#L38) | Guarda `False` en `lecturaCorrecta`. |
| [39](15_Gestion_Proveedores.py#L39) | Repite el bloque mientras `(not lecturaCorrecta) or (inicial < 1)) or (inicial > 2` se cumple. |
| [40](15_Gestion_Proveedores.py#L40) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [41](15_Gestion_Proveedores.py#L41) | Muestra sin cambiar de línea `"Seleccione 1 o 2: "`. |
| [42](15_Gestion_Proveedores.py#L42) | Guarda `True` en `lecturaCorrecta`. |
| [43](15_Gestion_Proveedores.py#L43) | Intenta la operación que puede fallar. |
| [44](15_Gestion_Proveedores.py#L44) | Lee el siguiente dato y lo convierte a número para `inicial`. |
| [45](15_Gestion_Proveedores.py#L45) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [46](15_Gestion_Proveedores.py#L46) | Guarda `False` en `lecturaCorrecta`. |
| [47](15_Gestion_Proveedores.py#L47) | Toma esta rama si `inicial == 2` se cumple. |
| [48](15_Gestion_Proveedores.py#L48) | Ejecuta `administrarProveedores()` con los valores disponibles en este punto. |
| [49](15_Gestion_Proveedores.py#L49) | Termina aquí la función y devuelve `0`. |
| [51](15_Gestion_Proveedores.py#L51) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [52](15_Gestion_Proveedores.py#L52) | Imprime `f"Perfil: {perfilActivo}"`. |
| [53](15_Gestion_Proveedores.py#L53) | Repite el bloque mientras `True` se cumple. |
| [54](15_Gestion_Proveedores.py#L54) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [55](15_Gestion_Proveedores.py#L55) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [56](15_Gestion_Proveedores.py#L56) | Guarda `True` en `lecturaCorrecta`. |
| [57](15_Gestion_Proveedores.py#L57) | Intenta la operación que puede fallar. |
| [58](15_Gestion_Proveedores.py#L58) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [59](15_Gestion_Proveedores.py#L59) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [60](15_Gestion_Proveedores.py#L60) | Guarda `False` en `lecturaCorrecta`. |
| [62](15_Gestion_Proveedores.py#L62) | Repite el bloque mientras `opcion < 0) or (opcion > totalProductos` se cumple. |
| [63](15_Gestion_Proveedores.py#L63) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [64](15_Gestion_Proveedores.py#L64) | Guarda `True` en `lecturaCorrecta`. |
| [65](15_Gestion_Proveedores.py#L65) | Intenta la operación que puede fallar. |
| [66](15_Gestion_Proveedores.py#L66) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [67](15_Gestion_Proveedores.py#L67) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [68](15_Gestion_Proveedores.py#L68) | Guarda `False` en `lecturaCorrecta`. |
| [69](15_Gestion_Proveedores.py#L69) | Toma esta rama si `opcion != 0` se cumple. |
| [70](15_Gestion_Proveedores.py#L70) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [71](15_Gestion_Proveedores.py#L71) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [72](15_Gestion_Proveedores.py#L72) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [73](15_Gestion_Proveedores.py#L73) | Guarda `True` en `lecturaCorrecta`. |
| [74](15_Gestion_Proveedores.py#L74) | Intenta la operación que puede fallar. |
| [75](15_Gestion_Proveedores.py#L75) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [76](15_Gestion_Proveedores.py#L76) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [77](15_Gestion_Proveedores.py#L77) | Guarda `False` en `lecturaCorrecta`. |
| [79](15_Gestion_Proveedores.py#L79) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [80](15_Gestion_Proveedores.py#L80) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [81](15_Gestion_Proveedores.py#L81) | Guarda `True` en `lecturaCorrecta`. |
| [82](15_Gestion_Proveedores.py#L82) | Intenta la operación que puede fallar. |
| [83](15_Gestion_Proveedores.py#L83) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [84](15_Gestion_Proveedores.py#L84) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [85](15_Gestion_Proveedores.py#L85) | Guarda `False` en `lecturaCorrecta`. |
| [87](15_Gestion_Proveedores.py#L87) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [88](15_Gestion_Proveedores.py#L88) | Imprime `"\nProducto agregado a su pedido."`. |
| [89](15_Gestion_Proveedores.py#L89) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [90](15_Gestion_Proveedores.py#L90) | Toma esta rama si `opcion == 0` se cumple. |
| [91](15_Gestion_Proveedores.py#L91) | Sale del ciclo o de la alternativa actual. |
| [93](15_Gestion_Proveedores.py#L93) | Guarda `0` en `totalUnidades`. |
| [94](15_Gestion_Proveedores.py#L94) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [95](15_Gestion_Proveedores.py#L95) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [96](15_Gestion_Proveedores.py#L96) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [97](15_Gestion_Proveedores.py#L97) | Imprime `"\nNo se realizo ninguna compra."`. |
| [98](15_Gestion_Proveedores.py#L98) | Termina aquí la función y devuelve `0`. |
| [100](15_Gestion_Proveedores.py#L100) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [101](15_Gestion_Proveedores.py#L101) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [102](15_Gestion_Proveedores.py#L102) | Lee una línea completa para `nombreCliente`. |
| [103](15_Gestion_Proveedores.py#L103) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [104](15_Gestion_Proveedores.py#L104) | Lee una línea completa para `telefonoCliente`. |
| [106](15_Gestion_Proveedores.py#L106) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [107](15_Gestion_Proveedores.py#L107) | Guarda `obtenerFecha()` en `fecha`. |
| [109](15_Gestion_Proveedores.py#L109) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [111](15_Gestion_Proveedores.py#L111) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [112](15_Gestion_Proveedores.py#L112) | Termina aquí la función y devuelve `0`. |
| [114](15_Gestion_Proveedores.py#L114) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [116](15_Gestion_Proveedores.py#L116) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [118](15_Gestion_Proveedores.py#L118) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [119](15_Gestion_Proveedores.py#L119) | Termina aquí la función y devuelve `0`. |

Líneas [121–171](15_Gestion_Proveedores.py#L121): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../../../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [172–224](15_Gestion_Proveedores.py#L172): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="15-gestion-proveedores-l225"></a>

| Línea | Qué hace |
|---:|---|
| [225](15_Gestion_Proveedores.py#L225) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [226](15_Gestion_Proveedores.py#L226) | Imprime `"==============================================================="`. |
| [227](15_Gestion_Proveedores.py#L227) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [228](15_Gestion_Proveedores.py#L228) | Imprime `"                     Tu perfumeria preferida"`. |
| [229](15_Gestion_Proveedores.py#L229) | Imprime `"==============================================================="`. |

Líneas [231–240](15_Gestion_Proveedores.py#L231): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="15-gestion-proveedores-l241"></a>

| Línea | Qué hace |
|---:|---|
| [241](15_Gestion_Proveedores.py#L241) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [242](15_Gestion_Proveedores.py#L242) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [243](15_Gestion_Proveedores.py#L243) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [244](15_Gestion_Proveedores.py#L244) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="15-gestion-proveedores-l246"></a>

| Línea | Qué hace |
|---:|---|
| [246](15_Gestion_Proveedores.py#L246) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [247](15_Gestion_Proveedores.py#L247) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [248](15_Gestion_Proveedores.py#L248) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [249](15_Gestion_Proveedores.py#L249) | Termina aquí la función y devuelve `0`. |

<a id="15-gestion-proveedores-l251"></a>

| Línea | Qué hace |
|---:|---|
| [251](15_Gestion_Proveedores.py#L251) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [252](15_Gestion_Proveedores.py#L252) | Guarda `0.0` en `itbis`. |
| [253](15_Gestion_Proveedores.py#L253) | Guarda `subtotal * 0.18` en `itbis`. |
| [254](15_Gestion_Proveedores.py#L254) | Termina aquí la función y devuelve `itbis`. |

<a id="15-gestion-proveedores-l256"></a>

| Línea | Qué hace |
|---:|---|
| [256](15_Gestion_Proveedores.py#L256) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [257](15_Gestion_Proveedores.py#L257) | Guarda `0` en `subtotal`. |
| [258](15_Gestion_Proveedores.py#L258) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [259](15_Gestion_Proveedores.py#L259) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [260](15_Gestion_Proveedores.py#L260) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="15-gestion-proveedores-l262"></a>

| Línea | Qué hace |
|---:|---|
| [262](15_Gestion_Proveedores.py#L262) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [263](15_Gestion_Proveedores.py#L263) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [265–289](15_Gestion_Proveedores.py#L265): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [290–323](15_Gestion_Proveedores.py#L290): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [324–365](15_Gestion_Proveedores.py#L324): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [366–418](15_Gestion_Proveedores.py#L366): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [419–434](15_Gestion_Proveedores.py#L419): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [clientes.py, desde la línea 4](../../../Posibilidades/03_Proyecto_Modular/clientes.py#L4); [leer la explicación línea por línea](../../../Posibilidades/03_Proyecto_Modular/EXPLICACIONES.md#clientes-l4).

<a id="15-gestion-proveedores-l435"></a>

| Línea | Qué hace |
|---:|---|
| [435](15_Gestion_Proveedores.py#L435) | Define `existeCodigoProveedor` con los parámetros `codigo`. El cuerpo se ejecuta al invocarla. |
| [436](15_Gestion_Proveedores.py#L436) | Guarda `abrir_r("proveedores.txt")` en `archivo`. |
| [437](15_Gestion_Proveedores.py#L437) | Toma esta rama si `archivo is None` se cumple. |
| [438](15_Gestion_Proveedores.py#L438) | Termina aquí la función y devuelve `False`. |
| [439](15_Gestion_Proveedores.py#L439) | Guarda `0` en `codigoGuardado`. |
| [440](15_Gestion_Proveedores.py#L440) | Guarda `""` en `nombre`. |
| [441](15_Gestion_Proveedores.py#L441) | Guarda `""` en `telefono`. |
| [442](15_Gestion_Proveedores.py#L442) | Guarda `""` en `producto`. |
| [443](15_Gestion_Proveedores.py#L443) | Guarda `""` en `ciudad`. |
| [444](15_Gestion_Proveedores.py#L444) | Guarda `""` en `separador`. |
| [445](15_Gestion_Proveedores.py#L445) | Repite el bloque mientras `True` se cumple. |
| [446](15_Gestion_Proveedores.py#L446) | Guarda `True` en `datoValido10`. |
| [447](15_Gestion_Proveedores.py#L447) | Intenta la operación que puede fallar. |
| [448](15_Gestion_Proveedores.py#L448) | Guarda `int(palabra_archivo(archivo))` en `codigoGuardado`. |
| [449](15_Gestion_Proveedores.py#L449) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [450](15_Gestion_Proveedores.py#L450) | Guarda `False` en `datoValido10`. |
| [451](15_Gestion_Proveedores.py#L451) | Toma esta rama si `not datoValido10` se cumple. |
| [452](15_Gestion_Proveedores.py#L452) | Sale del ciclo o de la alternativa actual. |
| [453](15_Gestion_Proveedores.py#L453) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [454](15_Gestion_Proveedores.py#L454) | Lee una línea completa para `lineaLeida11`. |
| [455](15_Gestion_Proveedores.py#L455) | Toma esta rama si `lineaLeida11 is not None` se cumple. |
| [456](15_Gestion_Proveedores.py#L456) | Guarda `lineaLeida11` en `nombre`. |
| [457](15_Gestion_Proveedores.py#L457) | Guarda `not (lineaLeida11 is not None)` en `condicion13`. |
| [458](15_Gestion_Proveedores.py#L458) | Toma esta rama si `not condicion13` se cumple. |
| [459](15_Gestion_Proveedores.py#L459) | Lee una línea completa para `lineaLeida12`. |
| [460](15_Gestion_Proveedores.py#L460) | Toma esta rama si `lineaLeida12 is not None` se cumple. |
| [461](15_Gestion_Proveedores.py#L461) | Guarda `lineaLeida12` en `telefono`. |
| [462](15_Gestion_Proveedores.py#L462) | Guarda `not (lineaLeida12 is not None)` en `condicion13`. |
| [463](15_Gestion_Proveedores.py#L463) | Guarda `condicion13` en `condicion15`. |
| [464](15_Gestion_Proveedores.py#L464) | Toma esta rama si `not condicion15` se cumple. |
| [465](15_Gestion_Proveedores.py#L465) | Lee una línea completa para `lineaLeida14`. |
| [466](15_Gestion_Proveedores.py#L466) | Toma esta rama si `lineaLeida14 is not None` se cumple. |
| [467](15_Gestion_Proveedores.py#L467) | Guarda `lineaLeida14` en `producto`. |
| [468](15_Gestion_Proveedores.py#L468) | Guarda `not (lineaLeida14 is not None)` en `condicion15`. |
| [469](15_Gestion_Proveedores.py#L469) | Guarda `condicion15` en `condicion17`. |
| [470](15_Gestion_Proveedores.py#L470) | Toma esta rama si `not condicion17` se cumple. |
| [471](15_Gestion_Proveedores.py#L471) | Lee una línea completa para `lineaLeida16`. |
| [472](15_Gestion_Proveedores.py#L472) | Toma esta rama si `lineaLeida16 is not None` se cumple. |
| [473](15_Gestion_Proveedores.py#L473) | Guarda `lineaLeida16` en `ciudad`. |
| [474](15_Gestion_Proveedores.py#L474) | Guarda `not (lineaLeida16 is not None)` en `condicion17`. |
| [475](15_Gestion_Proveedores.py#L475) | Toma esta rama si `condicion17` se cumple. |
| [476](15_Gestion_Proveedores.py#L476) | Sale del ciclo o de la alternativa actual. |
| [477](15_Gestion_Proveedores.py#L477) | Lee una línea completa para `separador`. |
| [478](15_Gestion_Proveedores.py#L478) | Toma esta rama si `codigo == codigoGuardado` se cumple. |
| [479](15_Gestion_Proveedores.py#L479) | Toma esta rama si `archivo is not None` se cumple. |
| [480](15_Gestion_Proveedores.py#L480) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [481](15_Gestion_Proveedores.py#L481) | Termina aquí la función y devuelve `True`. |
| [482](15_Gestion_Proveedores.py#L482) | Toma esta rama si `archivo is not None` se cumple. |
| [483](15_Gestion_Proveedores.py#L483) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [484](15_Gestion_Proveedores.py#L484) | Termina aquí la función y devuelve `False`. |

<a id="15-gestion-proveedores-l486"></a>

| Línea | Qué hace |
|---:|---|
| [486](15_Gestion_Proveedores.py#L486) | Define `listarProveedores` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [487](15_Gestion_Proveedores.py#L487) | Guarda `abrir_r("proveedores.txt")` en `archivo`. |
| [488](15_Gestion_Proveedores.py#L488) | Toma esta rama si `archivo is None` se cumple. |
| [489](15_Gestion_Proveedores.py#L489) | Imprime `"No hay proveedores."`. |
| [490](15_Gestion_Proveedores.py#L490) | Termina aquí la función. |
| [491](15_Gestion_Proveedores.py#L491) | Guarda `0` en `codigo`. |
| [492](15_Gestion_Proveedores.py#L492) | Guarda `""` en `nombre`. |
| [493](15_Gestion_Proveedores.py#L493) | Guarda `""` en `telefono`. |
| [494](15_Gestion_Proveedores.py#L494) | Guarda `""` en `producto`. |
| [495](15_Gestion_Proveedores.py#L495) | Guarda `""` en `ciudad`. |
| [496](15_Gestion_Proveedores.py#L496) | Guarda `""` en `separador`. |
| [497](15_Gestion_Proveedores.py#L497) | Repite el bloque mientras `True` se cumple. |
| [498](15_Gestion_Proveedores.py#L498) | Guarda `True` en `datoValido18`. |
| [499](15_Gestion_Proveedores.py#L499) | Intenta la operación que puede fallar. |
| [500](15_Gestion_Proveedores.py#L500) | Guarda `int(palabra_archivo(archivo))` en `codigo`. |
| [501](15_Gestion_Proveedores.py#L501) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [502](15_Gestion_Proveedores.py#L502) | Guarda `False` en `datoValido18`. |
| [503](15_Gestion_Proveedores.py#L503) | Toma esta rama si `not datoValido18` se cumple. |
| [504](15_Gestion_Proveedores.py#L504) | Sale del ciclo o de la alternativa actual. |
| [505](15_Gestion_Proveedores.py#L505) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [506](15_Gestion_Proveedores.py#L506) | Lee una línea completa para `lineaLeida19`. |
| [507](15_Gestion_Proveedores.py#L507) | Toma esta rama si `lineaLeida19 is not None` se cumple. |
| [508](15_Gestion_Proveedores.py#L508) | Guarda `lineaLeida19` en `nombre`. |
| [509](15_Gestion_Proveedores.py#L509) | Guarda `not (lineaLeida19 is not None)` en `condicion21`. |
| [510](15_Gestion_Proveedores.py#L510) | Toma esta rama si `not condicion21` se cumple. |
| [511](15_Gestion_Proveedores.py#L511) | Lee una línea completa para `lineaLeida20`. |
| [512](15_Gestion_Proveedores.py#L512) | Toma esta rama si `lineaLeida20 is not None` se cumple. |
| [513](15_Gestion_Proveedores.py#L513) | Guarda `lineaLeida20` en `telefono`. |
| [514](15_Gestion_Proveedores.py#L514) | Guarda `not (lineaLeida20 is not None)` en `condicion21`. |
| [515](15_Gestion_Proveedores.py#L515) | Guarda `condicion21` en `condicion23`. |
| [516](15_Gestion_Proveedores.py#L516) | Toma esta rama si `not condicion23` se cumple. |
| [517](15_Gestion_Proveedores.py#L517) | Lee una línea completa para `lineaLeida22`. |
| [518](15_Gestion_Proveedores.py#L518) | Toma esta rama si `lineaLeida22 is not None` se cumple. |
| [519](15_Gestion_Proveedores.py#L519) | Guarda `lineaLeida22` en `producto`. |
| [520](15_Gestion_Proveedores.py#L520) | Guarda `not (lineaLeida22 is not None)` en `condicion23`. |
| [521](15_Gestion_Proveedores.py#L521) | Guarda `condicion23` en `condicion25`. |
| [522](15_Gestion_Proveedores.py#L522) | Toma esta rama si `not condicion25` se cumple. |
| [523](15_Gestion_Proveedores.py#L523) | Lee una línea completa para `lineaLeida24`. |
| [524](15_Gestion_Proveedores.py#L524) | Toma esta rama si `lineaLeida24 is not None` se cumple. |
| [525](15_Gestion_Proveedores.py#L525) | Guarda `lineaLeida24` en `ciudad`. |
| [526](15_Gestion_Proveedores.py#L526) | Guarda `not (lineaLeida24 is not None)` en `condicion25`. |
| [527](15_Gestion_Proveedores.py#L527) | Toma esta rama si `condicion25` se cumple. |
| [528](15_Gestion_Proveedores.py#L528) | Sale del ciclo o de la alternativa actual. |
| [529](15_Gestion_Proveedores.py#L529) | Lee una línea completa para `separador`. |
| [530](15_Gestion_Proveedores.py#L530) | Imprime `f"Codigo: {codigo} \| Nombre: {nombre} \| Telefono: {telefono} \| Producto: {producto} \| Ciudad: {ciudad}"`. |
| [531](15_Gestion_Proveedores.py#L531) | Toma esta rama si `archivo is not None` se cumple. |
| [532](15_Gestion_Proveedores.py#L532) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="15-gestion-proveedores-l534"></a>

| Línea | Qué hace |
|---:|---|
| [534](15_Gestion_Proveedores.py#L534) | Define `buscarProveedor` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [535](15_Gestion_Proveedores.py#L535) | Guarda `True` en `lecturaCorrecta`. |
| [536](15_Gestion_Proveedores.py#L536) | Guarda `0` en `codigoBuscado`. |
| [537](15_Gestion_Proveedores.py#L537) | Muestra sin cambiar de línea `"Codigo que desea buscar: "`. |
| [538](15_Gestion_Proveedores.py#L538) | Guarda `True` en `lecturaCorrecta`. |
| [539](15_Gestion_Proveedores.py#L539) | Intenta la operación que puede fallar. |
| [540](15_Gestion_Proveedores.py#L540) | Lee el siguiente dato y lo convierte a número para `codigoBuscado`. |
| [541](15_Gestion_Proveedores.py#L541) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [542](15_Gestion_Proveedores.py#L542) | Guarda `False` en `lecturaCorrecta`. |
| [543](15_Gestion_Proveedores.py#L543) | Repite el bloque mientras `not lecturaCorrecta) or (codigoBuscado <= 0` se cumple. |
| [544](15_Gestion_Proveedores.py#L544) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [545](15_Gestion_Proveedores.py#L545) | Muestra sin cambiar de línea `"Introduzca un codigo positivo: "`. |
| [546](15_Gestion_Proveedores.py#L546) | Guarda `True` en `lecturaCorrecta`. |
| [547](15_Gestion_Proveedores.py#L547) | Intenta la operación que puede fallar. |
| [548](15_Gestion_Proveedores.py#L548) | Lee el siguiente dato y lo convierte a número para `codigoBuscado`. |
| [549](15_Gestion_Proveedores.py#L549) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [550](15_Gestion_Proveedores.py#L550) | Guarda `False` en `lecturaCorrecta`. |
| [551](15_Gestion_Proveedores.py#L551) | Guarda `abrir_r("proveedores.txt")` en `archivo`. |
| [552](15_Gestion_Proveedores.py#L552) | Toma esta rama si `archivo is None` se cumple. |
| [553](15_Gestion_Proveedores.py#L553) | Imprime `"No hay proveedores."`. |
| [554](15_Gestion_Proveedores.py#L554) | Termina aquí la función. |
| [555](15_Gestion_Proveedores.py#L555) | Guarda `0` en `codigo`. |
| [556](15_Gestion_Proveedores.py#L556) | Guarda `False` en `encontrado`. |
| [557](15_Gestion_Proveedores.py#L557) | Guarda `""` en `nombre`. |
| [558](15_Gestion_Proveedores.py#L558) | Guarda `""` en `telefono`. |
| [559](15_Gestion_Proveedores.py#L559) | Guarda `""` en `producto`. |
| [560](15_Gestion_Proveedores.py#L560) | Guarda `""` en `ciudad`. |
| [561](15_Gestion_Proveedores.py#L561) | Guarda `""` en `separador`. |
| [562](15_Gestion_Proveedores.py#L562) | Repite el bloque mientras `True` se cumple. |
| [563](15_Gestion_Proveedores.py#L563) | Guarda `True` en `datoValido26`. |
| [564](15_Gestion_Proveedores.py#L564) | Intenta la operación que puede fallar. |
| [565](15_Gestion_Proveedores.py#L565) | Guarda `int(palabra_archivo(archivo))` en `codigo`. |
| [566](15_Gestion_Proveedores.py#L566) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [567](15_Gestion_Proveedores.py#L567) | Guarda `False` en `datoValido26`. |
| [568](15_Gestion_Proveedores.py#L568) | Toma esta rama si `not datoValido26` se cumple. |
| [569](15_Gestion_Proveedores.py#L569) | Sale del ciclo o de la alternativa actual. |
| [570](15_Gestion_Proveedores.py#L570) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [571](15_Gestion_Proveedores.py#L571) | Lee una línea completa para `lineaLeida27`. |
| [572](15_Gestion_Proveedores.py#L572) | Toma esta rama si `lineaLeida27 is not None` se cumple. |
| [573](15_Gestion_Proveedores.py#L573) | Guarda `lineaLeida27` en `nombre`. |
| [574](15_Gestion_Proveedores.py#L574) | Guarda `not (lineaLeida27 is not None)` en `condicion29`. |
| [575](15_Gestion_Proveedores.py#L575) | Toma esta rama si `not condicion29` se cumple. |
| [576](15_Gestion_Proveedores.py#L576) | Lee una línea completa para `lineaLeida28`. |
| [577](15_Gestion_Proveedores.py#L577) | Toma esta rama si `lineaLeida28 is not None` se cumple. |
| [578](15_Gestion_Proveedores.py#L578) | Guarda `lineaLeida28` en `telefono`. |
| [579](15_Gestion_Proveedores.py#L579) | Guarda `not (lineaLeida28 is not None)` en `condicion29`. |
| [580](15_Gestion_Proveedores.py#L580) | Guarda `condicion29` en `condicion31`. |
| [581](15_Gestion_Proveedores.py#L581) | Toma esta rama si `not condicion31` se cumple. |
| [582](15_Gestion_Proveedores.py#L582) | Lee una línea completa para `lineaLeida30`. |
| [583](15_Gestion_Proveedores.py#L583) | Toma esta rama si `lineaLeida30 is not None` se cumple. |
| [584](15_Gestion_Proveedores.py#L584) | Guarda `lineaLeida30` en `producto`. |
| [585](15_Gestion_Proveedores.py#L585) | Guarda `not (lineaLeida30 is not None)` en `condicion31`. |
| [586](15_Gestion_Proveedores.py#L586) | Guarda `condicion31` en `condicion33`. |
| [587](15_Gestion_Proveedores.py#L587) | Toma esta rama si `not condicion33` se cumple. |
| [588](15_Gestion_Proveedores.py#L588) | Lee una línea completa para `lineaLeida32`. |
| [589](15_Gestion_Proveedores.py#L589) | Toma esta rama si `lineaLeida32 is not None` se cumple. |
| [590](15_Gestion_Proveedores.py#L590) | Guarda `lineaLeida32` en `ciudad`. |
| [591](15_Gestion_Proveedores.py#L591) | Guarda `not (lineaLeida32 is not None)` en `condicion33`. |
| [592](15_Gestion_Proveedores.py#L592) | Toma esta rama si `condicion33` se cumple. |
| [593](15_Gestion_Proveedores.py#L593) | Sale del ciclo o de la alternativa actual. |
| [594](15_Gestion_Proveedores.py#L594) | Lee una línea completa para `separador`. |
| [595](15_Gestion_Proveedores.py#L595) | Toma esta rama si `codigo == codigoBuscado` se cumple. |
| [596](15_Gestion_Proveedores.py#L596) | Imprime `f"Proveedor encontrado: {nombre}"`. |
| [597](15_Gestion_Proveedores.py#L597) | Imprime `f"Telefono: {telefono}"`. |
| [598](15_Gestion_Proveedores.py#L598) | Imprime `f"Producto: {producto}"`. |
| [599](15_Gestion_Proveedores.py#L599) | Imprime `f"Ciudad: {ciudad}"`. |
| [600](15_Gestion_Proveedores.py#L600) | Guarda `True` en `encontrado`. |
| [601](15_Gestion_Proveedores.py#L601) | Sale del ciclo o de la alternativa actual. |
| [602](15_Gestion_Proveedores.py#L602) | Toma esta rama si `archivo is not None` se cumple. |
| [603](15_Gestion_Proveedores.py#L603) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [604](15_Gestion_Proveedores.py#L604) | Toma esta rama si `not encontrado` se cumple. |
| [605](15_Gestion_Proveedores.py#L605) | Imprime `"No se encontro ese codigo."`. |

<a id="15-gestion-proveedores-l607"></a>

| Línea | Qué hace |
|---:|---|
| [607](15_Gestion_Proveedores.py#L607) | Define `administrarProveedores` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [608](15_Gestion_Proveedores.py#L608) | Guarda `True` en `lecturaCorrecta`. |
| [609](15_Gestion_Proveedores.py#L609) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [610](15_Gestion_Proveedores.py#L610) | Imprime `"Acceso denegado."`. |
| [611](15_Gestion_Proveedores.py#L611) | Termina aquí la función. |
| [612](15_Gestion_Proveedores.py#L612) | Guarda `0` en `opcion`. |
| [613](15_Gestion_Proveedores.py#L613) | Repite el bloque mientras `True` se cumple. |
| [614](15_Gestion_Proveedores.py#L614) | Imprime `"\n===== PROVEEDORES ====="`. |
| [615](15_Gestion_Proveedores.py#L615) | Imprime `"1. Registrar proveedor"`. |
| [616](15_Gestion_Proveedores.py#L616) | Imprime `"2. Mostrar proveedores"`. |
| [617](15_Gestion_Proveedores.py#L617) | Imprime `"3. Buscar proveedor"`. |
| [618](15_Gestion_Proveedores.py#L618) | Imprime `"0. Salir"`. |
| [619](15_Gestion_Proveedores.py#L619) | Muestra sin cambiar de línea `"Opcion: "`. |
| [620](15_Gestion_Proveedores.py#L620) | Guarda `True` en `lecturaCorrecta`. |
| [621](15_Gestion_Proveedores.py#L621) | Intenta la operación que puede fallar. |
| [622](15_Gestion_Proveedores.py#L622) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [623](15_Gestion_Proveedores.py#L623) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [624](15_Gestion_Proveedores.py#L624) | Guarda `False` en `lecturaCorrecta`. |
| [625](15_Gestion_Proveedores.py#L625) | Repite el bloque mientras `(not lecturaCorrecta) or (opcion < 0)) or (opcion > 3` se cumple. |
| [626](15_Gestion_Proveedores.py#L626) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [627](15_Gestion_Proveedores.py#L627) | Muestra sin cambiar de línea `"Opcion invalida: "`. |
| [628](15_Gestion_Proveedores.py#L628) | Guarda `True` en `lecturaCorrecta`. |
| [629](15_Gestion_Proveedores.py#L629) | Intenta la operación que puede fallar. |
| [630](15_Gestion_Proveedores.py#L630) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [631](15_Gestion_Proveedores.py#L631) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [632](15_Gestion_Proveedores.py#L632) | Guarda `False` en `lecturaCorrecta`. |
| [633](15_Gestion_Proveedores.py#L633) | Toma esta rama si `opcion == 1` se cumple. |
| [634](15_Gestion_Proveedores.py#L634) | Guarda `0` en `codigo`. |
| [635](15_Gestion_Proveedores.py#L635) | Muestra sin cambiar de línea `"Codigo numerico: "`. |
| [636](15_Gestion_Proveedores.py#L636) | Guarda `True` en `lecturaCorrecta`. |
| [637](15_Gestion_Proveedores.py#L637) | Intenta la operación que puede fallar. |
| [638](15_Gestion_Proveedores.py#L638) | Lee el siguiente dato y lo convierte a número para `codigo`. |
| [639](15_Gestion_Proveedores.py#L639) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [640](15_Gestion_Proveedores.py#L640) | Guarda `False` en `lecturaCorrecta`. |
| [641](15_Gestion_Proveedores.py#L641) | Repite el bloque mientras `not lecturaCorrecta) or (codigo <= 0` se cumple. |
| [642](15_Gestion_Proveedores.py#L642) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [643](15_Gestion_Proveedores.py#L643) | Muestra sin cambiar de línea `"Codigo positivo: "`. |
| [644](15_Gestion_Proveedores.py#L644) | Guarda `True` en `lecturaCorrecta`. |
| [645](15_Gestion_Proveedores.py#L645) | Intenta la operación que puede fallar. |
| [646](15_Gestion_Proveedores.py#L646) | Lee el siguiente dato y lo convierte a número para `codigo`. |
| [647](15_Gestion_Proveedores.py#L647) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [648](15_Gestion_Proveedores.py#L648) | Guarda `False` en `lecturaCorrecta`. |
| [649](15_Gestion_Proveedores.py#L649) | Toma esta rama si `existeCodigoProveedor(codigo)` se cumple. |
| [650](15_Gestion_Proveedores.py#L650) | Imprime `"Ese codigo ya fue registrado."`. |
| [651](15_Gestion_Proveedores.py#L651) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [652](15_Gestion_Proveedores.py#L652) | Guarda `""` en `nombre`. |
| [653](15_Gestion_Proveedores.py#L653) | Guarda `""` en `telefono`. |
| [654](15_Gestion_Proveedores.py#L654) | Guarda `""` en `producto`. |
| [655](15_Gestion_Proveedores.py#L655) | Guarda `""` en `ciudad`. |
| [656](15_Gestion_Proveedores.py#L656) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [657](15_Gestion_Proveedores.py#L657) | Muestra sin cambiar de línea `"Nombre: "`. |
| [658](15_Gestion_Proveedores.py#L658) | Lee una línea completa para `nombre`. |
| [659](15_Gestion_Proveedores.py#L659) | Muestra sin cambiar de línea `"Telefono: "`. |
| [660](15_Gestion_Proveedores.py#L660) | Lee una línea completa para `telefono`. |
| [661](15_Gestion_Proveedores.py#L661) | Muestra sin cambiar de línea `"Producto: "`. |
| [662](15_Gestion_Proveedores.py#L662) | Lee una línea completa para `producto`. |
| [663](15_Gestion_Proveedores.py#L663) | Muestra sin cambiar de línea `"Ciudad: "`. |
| [664](15_Gestion_Proveedores.py#L664) | Lee una línea completa para `ciudad`. |
| [665](15_Gestion_Proveedores.py#L665) | Toma esta rama si `((nombre == "") or (telefono == "")) or (producto == "")) or (ciudad == ""` se cumple. |
| [666](15_Gestion_Proveedores.py#L666) | Imprime `"No se permiten campos vacios."`. |
| [667](15_Gestion_Proveedores.py#L667) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [668](15_Gestion_Proveedores.py#L668) | Guarda `abrir_a("proveedores.txt")` en `archivo`. |
| [669](15_Gestion_Proveedores.py#L669) | Toma esta rama si `archivo is None` se cumple. |
| [670](15_Gestion_Proveedores.py#L670) | Imprime `"Error al guardar."`. |
| [671](15_Gestion_Proveedores.py#L671) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [672](15_Gestion_Proveedores.py#L672) | Ejecuta `archivo.write(f"{codigo}\n{nombre}\n{telefono}\n{producto}\n{ciudad}\n\n")` con los valores disponibles en este punto. |
| [673](15_Gestion_Proveedores.py#L673) | Toma esta rama si `archivo is not None` se cumple. |
| [674](15_Gestion_Proveedores.py#L674) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [675](15_Gestion_Proveedores.py#L675) | Imprime `"Proveedor registrado."`. |
| [676](15_Gestion_Proveedores.py#L676) | Toma esta rama si `opcion == 2` se cumple. |
| [677](15_Gestion_Proveedores.py#L677) | Ejecuta `listarProveedores()` con los valores disponibles en este punto. |
| [678](15_Gestion_Proveedores.py#L678) | Toma esta rama si `opcion == 3` se cumple. |
| [679](15_Gestion_Proveedores.py#L679) | Ejecuta `buscarProveedor()` con los valores disponibles en este punto. |
| [680](15_Gestion_Proveedores.py#L680) | Toma esta rama si `opcion == 0` se cumple. |
| [681](15_Gestion_Proveedores.py#L681) | Sale del ciclo o de la alternativa actual. |
| [684](15_Gestion_Proveedores.py#L684) | Guarda `""` en `pendiente`. |

Líneas [686–692](15_Gestion_Proveedores.py#L686): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [693–700](15_Gestion_Proveedores.py#L693): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [701–710](15_Gestion_Proveedores.py#L701): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="15-gestion-proveedores-l711"></a>

| Línea | Qué hace |
|---:|---|
| [711](15_Gestion_Proveedores.py#L711) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [712](15_Gestion_Proveedores.py#L712) | Guarda `leer_caracter()` en `inicial`. |
| [713](15_Gestion_Proveedores.py#L713) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [714](15_Gestion_Proveedores.py#L714) | Termina aquí la función y devuelve `""`. |
| [715](15_Gestion_Proveedores.py#L715) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="15-gestion-proveedores-l717"></a>

| Línea | Qué hace |
|---:|---|
| [717](15_Gestion_Proveedores.py#L717) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [718](15_Gestion_Proveedores.py#L718) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="15-gestion-proveedores-l720"></a>

| Línea | Qué hace |
|---:|---|
| [720](15_Gestion_Proveedores.py#L720) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [721](15_Gestion_Proveedores.py#L721) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [722](15_Gestion_Proveedores.py#L722) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [724–738](15_Gestion_Proveedores.py#L724): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="15-gestion-proveedores-l739"></a>

| Línea | Qué hace |
|---:|---|
| [739](15_Gestion_Proveedores.py#L739) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [740](15_Gestion_Proveedores.py#L740) | Intenta la operación que puede fallar. |
| [741](15_Gestion_Proveedores.py#L741) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [742](15_Gestion_Proveedores.py#L742) | Define qué ocurre en la ruta `except OSError`. |
| [743](15_Gestion_Proveedores.py#L743) | Termina aquí la función y devuelve `None`. |

<a id="15-gestion-proveedores-l745"></a>

| Línea | Qué hace |
|---:|---|
| [745](15_Gestion_Proveedores.py#L745) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [746](15_Gestion_Proveedores.py#L746) | Intenta la operación que puede fallar. |
| [747](15_Gestion_Proveedores.py#L747) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [748](15_Gestion_Proveedores.py#L748) | Define qué ocurre en la ruta `except OSError`. |
| [749](15_Gestion_Proveedores.py#L749) | Termina aquí la función y devuelve `None`. |

<a id="15-gestion-proveedores-l751"></a>

| Línea | Qué hace |
|---:|---|
| [751](15_Gestion_Proveedores.py#L751) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [752](15_Gestion_Proveedores.py#L752) | Intenta la operación que puede fallar. |
| [753](15_Gestion_Proveedores.py#L753) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [754](15_Gestion_Proveedores.py#L754) | Define qué ocurre en la ruta `except OSError`. |
| [755](15_Gestion_Proveedores.py#L755) | Termina aquí la función y devuelve `None`. |

<a id="15-gestion-proveedores-l757"></a>

| Línea | Qué hace |
|---:|---|
| [757](15_Gestion_Proveedores.py#L757) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [758](15_Gestion_Proveedores.py#L758) | Ejecuta el programa principal y entrega su código de salida al sistema. |
