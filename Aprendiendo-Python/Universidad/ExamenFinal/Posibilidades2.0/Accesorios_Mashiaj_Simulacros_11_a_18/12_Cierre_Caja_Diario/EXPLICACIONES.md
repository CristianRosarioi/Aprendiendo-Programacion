# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [12_Cierre_Caja_Diario.py](12_Cierre_Caja_Diario.py)

SIMULACRO 12 - CIERRE DE CAJA. CAMBIO PRINCIPAL: El Dueno consulta los recibos de hoy, suma sus totales y guarda cierre_caja.txt. Basado en Accesorios Mashiaj - Etapa 6.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/12_Cierre_Caja_Diario/12_Cierre_Caja_Diario.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2`.

Líneas [1–11](12_Cierre_Caja_Diario.py#L1): `# SIMULACRO 12 - CIERRE DE CAJA. CAMBIO PRINCIPAL: El Dueno consulta los recibos de hoy, suma sus totales y guarda cierre_caja.txt. Basado en Accesorios Mashiaj - Etapa 6.`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../../../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="12-cierre-caja-diario-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](12_Cierre_Caja_Diario.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](12_Cierre_Caja_Diario.py#L13) | Guarda `True` en `lecturaCorrecta`. |
| [14](12_Cierre_Caja_Diario.py#L14) | Guarda `0` en `opcion`. |
| [15](12_Cierre_Caja_Diario.py#L15) | Guarda `0` en `cantidad`. |
| [17](12_Cierre_Caja_Diario.py#L17) | Guarda `""` en `nombreCliente`. |
| [18](12_Cierre_Caja_Diario.py#L18) | Guarda `""` en `telefonoCliente`. |
| [20](12_Cierre_Caja_Diario.py#L20) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [22](12_Cierre_Caja_Diario.py#L22) | Toma esta rama si `not validarUsuario()` se cumple. |
| [23](12_Cierre_Caja_Diario.py#L23) | Termina aquí la función y devuelve `0`. |
| [25](12_Cierre_Caja_Diario.py#L25) | Toma esta rama si `not cargarMenu()` se cumple. |
| [26](12_Cierre_Caja_Diario.py#L26) | Termina aquí la función y devuelve `0`. |
| [27](12_Cierre_Caja_Diario.py#L27) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [29](12_Cierre_Caja_Diario.py#L29) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [30](12_Cierre_Caja_Diario.py#L30) | Guarda `0` en `opcionInicial`. |
| [31](12_Cierre_Caja_Diario.py#L31) | Imprime `"\n1. Realizar una venta"`. |
| [32](12_Cierre_Caja_Diario.py#L32) | Imprime `"2. Consultar cierre de caja de hoy"`. |
| [33](12_Cierre_Caja_Diario.py#L33) | Muestra sin cambiar de línea `"Seleccione: "`. |
| [34](12_Cierre_Caja_Diario.py#L34) | Guarda `True` en `lecturaCorrecta`. |
| [35](12_Cierre_Caja_Diario.py#L35) | Intenta la operación que puede fallar. |
| [36](12_Cierre_Caja_Diario.py#L36) | Lee el siguiente dato y lo convierte a número para `opcionInicial`. |
| [37](12_Cierre_Caja_Diario.py#L37) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [38](12_Cierre_Caja_Diario.py#L38) | Guarda `False` en `lecturaCorrecta`. |
| [39](12_Cierre_Caja_Diario.py#L39) | Repite el bloque mientras `(not lecturaCorrecta) or (opcionInicial < 1)) or (opcionInicial > 2` se cumple. |
| [40](12_Cierre_Caja_Diario.py#L40) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [41](12_Cierre_Caja_Diario.py#L41) | Muestra sin cambiar de línea `"Seleccione 1 o 2: "`. |
| [42](12_Cierre_Caja_Diario.py#L42) | Guarda `True` en `lecturaCorrecta`. |
| [43](12_Cierre_Caja_Diario.py#L43) | Intenta la operación que puede fallar. |
| [44](12_Cierre_Caja_Diario.py#L44) | Lee el siguiente dato y lo convierte a número para `opcionInicial`. |
| [45](12_Cierre_Caja_Diario.py#L45) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [46](12_Cierre_Caja_Diario.py#L46) | Guarda `False` en `lecturaCorrecta`. |
| [47](12_Cierre_Caja_Diario.py#L47) | Toma esta rama si `opcionInicial == 2` se cumple. |
| [48](12_Cierre_Caja_Diario.py#L48) | Ejecuta `cierreCaja()` con los valores disponibles en este punto. |
| [49](12_Cierre_Caja_Diario.py#L49) | Termina aquí la función y devuelve `0`. |
| [51](12_Cierre_Caja_Diario.py#L51) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [52](12_Cierre_Caja_Diario.py#L52) | Imprime `f"Perfil: {perfilActivo}"`. |
| [53](12_Cierre_Caja_Diario.py#L53) | Repite el bloque mientras `True` se cumple. |
| [54](12_Cierre_Caja_Diario.py#L54) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [55](12_Cierre_Caja_Diario.py#L55) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [56](12_Cierre_Caja_Diario.py#L56) | Guarda `True` en `lecturaCorrecta`. |
| [57](12_Cierre_Caja_Diario.py#L57) | Intenta la operación que puede fallar. |
| [58](12_Cierre_Caja_Diario.py#L58) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [59](12_Cierre_Caja_Diario.py#L59) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [60](12_Cierre_Caja_Diario.py#L60) | Guarda `False` en `lecturaCorrecta`. |
| [62](12_Cierre_Caja_Diario.py#L62) | Repite el bloque mientras `opcion < 0) or (opcion > totalProductos` se cumple. |
| [63](12_Cierre_Caja_Diario.py#L63) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [64](12_Cierre_Caja_Diario.py#L64) | Guarda `True` en `lecturaCorrecta`. |
| [65](12_Cierre_Caja_Diario.py#L65) | Intenta la operación que puede fallar. |
| [66](12_Cierre_Caja_Diario.py#L66) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [67](12_Cierre_Caja_Diario.py#L67) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [68](12_Cierre_Caja_Diario.py#L68) | Guarda `False` en `lecturaCorrecta`. |
| [69](12_Cierre_Caja_Diario.py#L69) | Toma esta rama si `opcion != 0` se cumple. |
| [70](12_Cierre_Caja_Diario.py#L70) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [71](12_Cierre_Caja_Diario.py#L71) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [72](12_Cierre_Caja_Diario.py#L72) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [73](12_Cierre_Caja_Diario.py#L73) | Guarda `True` en `lecturaCorrecta`. |
| [74](12_Cierre_Caja_Diario.py#L74) | Intenta la operación que puede fallar. |
| [75](12_Cierre_Caja_Diario.py#L75) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [76](12_Cierre_Caja_Diario.py#L76) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [77](12_Cierre_Caja_Diario.py#L77) | Guarda `False` en `lecturaCorrecta`. |
| [79](12_Cierre_Caja_Diario.py#L79) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [80](12_Cierre_Caja_Diario.py#L80) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [81](12_Cierre_Caja_Diario.py#L81) | Guarda `True` en `lecturaCorrecta`. |
| [82](12_Cierre_Caja_Diario.py#L82) | Intenta la operación que puede fallar. |
| [83](12_Cierre_Caja_Diario.py#L83) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [84](12_Cierre_Caja_Diario.py#L84) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [85](12_Cierre_Caja_Diario.py#L85) | Guarda `False` en `lecturaCorrecta`. |
| [87](12_Cierre_Caja_Diario.py#L87) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [88](12_Cierre_Caja_Diario.py#L88) | Imprime `"\nProducto agregado a su pedido."`. |
| [89](12_Cierre_Caja_Diario.py#L89) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [90](12_Cierre_Caja_Diario.py#L90) | Toma esta rama si `opcion == 0` se cumple. |
| [91](12_Cierre_Caja_Diario.py#L91) | Sale del ciclo o de la alternativa actual. |
| [93](12_Cierre_Caja_Diario.py#L93) | Guarda `0` en `totalUnidades`. |
| [94](12_Cierre_Caja_Diario.py#L94) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [95](12_Cierre_Caja_Diario.py#L95) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [96](12_Cierre_Caja_Diario.py#L96) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [97](12_Cierre_Caja_Diario.py#L97) | Imprime `"\nNo se realizo ninguna compra."`. |
| [98](12_Cierre_Caja_Diario.py#L98) | Termina aquí la función y devuelve `0`. |
| [100](12_Cierre_Caja_Diario.py#L100) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [101](12_Cierre_Caja_Diario.py#L101) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [102](12_Cierre_Caja_Diario.py#L102) | Lee una línea completa para `nombreCliente`. |
| [103](12_Cierre_Caja_Diario.py#L103) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [104](12_Cierre_Caja_Diario.py#L104) | Lee una línea completa para `telefonoCliente`. |
| [106](12_Cierre_Caja_Diario.py#L106) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [107](12_Cierre_Caja_Diario.py#L107) | Guarda `obtenerFecha()` en `fecha`. |
| [109](12_Cierre_Caja_Diario.py#L109) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [111](12_Cierre_Caja_Diario.py#L111) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [112](12_Cierre_Caja_Diario.py#L112) | Termina aquí la función y devuelve `0`. |
| [114](12_Cierre_Caja_Diario.py#L114) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [116](12_Cierre_Caja_Diario.py#L116) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [118](12_Cierre_Caja_Diario.py#L118) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [119](12_Cierre_Caja_Diario.py#L119) | Termina aquí la función y devuelve `0`. |

Líneas [121–171](12_Cierre_Caja_Diario.py#L121): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../../../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [172–224](12_Cierre_Caja_Diario.py#L172): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="12-cierre-caja-diario-l225"></a>

| Línea | Qué hace |
|---:|---|
| [225](12_Cierre_Caja_Diario.py#L225) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [226](12_Cierre_Caja_Diario.py#L226) | Imprime `"==============================================================="`. |
| [227](12_Cierre_Caja_Diario.py#L227) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [228](12_Cierre_Caja_Diario.py#L228) | Imprime `"                     Tu perfumeria preferida"`. |
| [229](12_Cierre_Caja_Diario.py#L229) | Imprime `"==============================================================="`. |

Líneas [231–240](12_Cierre_Caja_Diario.py#L231): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="12-cierre-caja-diario-l241"></a>

| Línea | Qué hace |
|---:|---|
| [241](12_Cierre_Caja_Diario.py#L241) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [242](12_Cierre_Caja_Diario.py#L242) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [243](12_Cierre_Caja_Diario.py#L243) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [244](12_Cierre_Caja_Diario.py#L244) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="12-cierre-caja-diario-l246"></a>

| Línea | Qué hace |
|---:|---|
| [246](12_Cierre_Caja_Diario.py#L246) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [247](12_Cierre_Caja_Diario.py#L247) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [248](12_Cierre_Caja_Diario.py#L248) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [249](12_Cierre_Caja_Diario.py#L249) | Termina aquí la función y devuelve `0`. |

<a id="12-cierre-caja-diario-l251"></a>

| Línea | Qué hace |
|---:|---|
| [251](12_Cierre_Caja_Diario.py#L251) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [252](12_Cierre_Caja_Diario.py#L252) | Guarda `0.0` en `itbis`. |
| [253](12_Cierre_Caja_Diario.py#L253) | Guarda `subtotal * 0.18` en `itbis`. |
| [254](12_Cierre_Caja_Diario.py#L254) | Termina aquí la función y devuelve `itbis`. |

<a id="12-cierre-caja-diario-l256"></a>

| Línea | Qué hace |
|---:|---|
| [256](12_Cierre_Caja_Diario.py#L256) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [257](12_Cierre_Caja_Diario.py#L257) | Guarda `0` en `subtotal`. |
| [258](12_Cierre_Caja_Diario.py#L258) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [259](12_Cierre_Caja_Diario.py#L259) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [260](12_Cierre_Caja_Diario.py#L260) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="12-cierre-caja-diario-l262"></a>

| Línea | Qué hace |
|---:|---|
| [262](12_Cierre_Caja_Diario.py#L262) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [263](12_Cierre_Caja_Diario.py#L263) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [265–289](12_Cierre_Caja_Diario.py#L265): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [290–323](12_Cierre_Caja_Diario.py#L290): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [324–365](12_Cierre_Caja_Diario.py#L324): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [366–418](12_Cierre_Caja_Diario.py#L366): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [419–434](12_Cierre_Caja_Diario.py#L419): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [clientes.py, desde la línea 4](../../../Posibilidades/03_Proyecto_Modular/clientes.py#L4); [leer la explicación línea por línea](../../../Posibilidades/03_Proyecto_Modular/EXPLICACIONES.md#clientes-l4).

<a id="12-cierre-caja-diario-l435"></a>

| Línea | Qué hace |
|---:|---|
| [435](12_Cierre_Caja_Diario.py#L435) | Define `quitarEspacios` con los parámetros `texto`. El cuerpo se ejecuta al invocarla. |
| [436](12_Cierre_Caja_Diario.py#L436) | Repite el bloque mientras `len(texto) > 0) and (texto[0] == ' '` se cumple. |
| [437](12_Cierre_Caja_Diario.py#L437) | Guarda `texto[1:]` en `texto`. |
| [438](12_Cierre_Caja_Diario.py#L438) | Repite el bloque mientras `len(texto) > 0) and (texto[len(texto) - 1] == ' '` se cumple. |
| [439](12_Cierre_Caja_Diario.py#L439) | Guarda `texto[0:0 + len(texto) - 1]` en `texto`. |
| [440](12_Cierre_Caja_Diario.py#L440) | Termina aquí la función y devuelve `texto`. |

<a id="12-cierre-caja-diario-l442"></a>

| Línea | Qué hace |
|---:|---|
| [442](12_Cierre_Caja_Diario.py#L442) | Define `cierreCaja` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [443](12_Cierre_Caja_Diario.py#L443) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [444](12_Cierre_Caja_Diario.py#L444) | Imprime `"Acceso denegado: solo el Dueno puede cerrar la caja."`. |
| [445](12_Cierre_Caja_Diario.py#L445) | Termina aquí la función. |
| [446](12_Cierre_Caja_Diario.py#L446) | Guarda `abrir_r("ventas.txt")` en `archivo`. |
| [447](12_Cierre_Caja_Diario.py#L447) | Toma esta rama si `archivo is None` se cumple. |
| [448](12_Cierre_Caja_Diario.py#L448) | Imprime `"Todavia no existe ventas.txt. No hay ventas para revisar."`. |
| [449](12_Cierre_Caja_Diario.py#L449) | Termina aquí la función. |
| [450](12_Cierre_Caja_Diario.py#L450) | Guarda `""` en `linea`. |
| [451](12_Cierre_Caja_Diario.py#L451) | Lee una línea completa para `linea`. |
| [453](12_Cierre_Caja_Diario.py#L453) | Lee una línea completa para `linea`. |
| [455](12_Cierre_Caja_Diario.py#L455) | Guarda `obtenerFecha()` en `hoy`. |
| [456](12_Cierre_Caja_Diario.py#L456) | Guarda `0` en `cantidadVentas`. |
| [457](12_Cierre_Caja_Diario.py#L457) | Guarda `0` en `totalDia`. |
| [458](12_Cierre_Caja_Diario.py#L458) | Repite el bloque mientras `True` se cumple. |
| [459](12_Cierre_Caja_Diario.py#L459) | Lee una línea completa para `lineaLeida10`. |
| [460](12_Cierre_Caja_Diario.py#L460) | Toma esta rama si `lineaLeida10 is not None` se cumple. |
| [461](12_Cierre_Caja_Diario.py#L461) | Guarda `lineaLeida10` en `linea`. |
| [462](12_Cierre_Caja_Diario.py#L462) | Toma esta rama si `lineaLeida10 is None` se cumple. |
| [463](12_Cierre_Caja_Diario.py#L463) | Sale del ciclo o de la alternativa actual. |
| [464](12_Cierre_Caja_Diario.py#L464) | Toma esta rama si `len(linea) < 84` se cumple. |
| [465](12_Cierre_Caja_Diario.py#L465) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [466](12_Cierre_Caja_Diario.py#L466) | Guarda `quitarEspacios(linea[69:69 + 14])` en `fechaVenta`. |
| [467](12_Cierre_Caja_Diario.py#L467) | Guarda `float(linea[83:])` en `importe`. |
| [468](12_Cierre_Caja_Diario.py#L468) | Toma esta rama si `fechaVenta == hoy` se cumple. |
| [469](12_Cierre_Caja_Diario.py#L469) | Añade al valor anterior de `cantidadVentas` la expresión `1`. |
| [470](12_Cierre_Caja_Diario.py#L470) | Añade al valor anterior de `totalDia` la expresión `importe`. |
| [471](12_Cierre_Caja_Diario.py#L471) | Toma esta rama si `archivo is not None` se cumple. |
| [472](12_Cierre_Caja_Diario.py#L472) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [473](12_Cierre_Caja_Diario.py#L473) | Imprime `"\n===== CIERRE DE CAJA ====="`. |
| [474](12_Cierre_Caja_Diario.py#L474) | Imprime `f"Fecha: {hoy}"`. |
| [475](12_Cierre_Caja_Diario.py#L475) | Imprime `f"Ventas del dia: {cantidadVentas}"`. |
| [476](12_Cierre_Caja_Diario.py#L476) | Imprime `f"Total del dia (ITBIS incluido): RD$ {totalDia:.2f}"`. |
| [478](12_Cierre_Caja_Diario.py#L478) | Guarda `abrir_w("cierre_caja.txt")` en `salida`. |
| [479](12_Cierre_Caja_Diario.py#L479) | Toma esta rama si `salida is not None` se cumple. |
| [480](12_Cierre_Caja_Diario.py#L480) | Ejecuta `salida.write(f"Fecha: {hoy}\n")` con los valores disponibles en este punto. |
| [481](12_Cierre_Caja_Diario.py#L481) | Ejecuta `salida.write(f"Cantidad de ventas: {cantidadVentas}\n")` con los valores disponibles en este punto. |
| [482](12_Cierre_Caja_Diario.py#L482) | Ejecuta `salida.write(f"Total RD$: {totalDia:.2f}\n")` con los valores disponibles en este punto. |
| [483](12_Cierre_Caja_Diario.py#L483) | Toma esta rama si `salida is not None` se cumple. |
| [484](12_Cierre_Caja_Diario.py#L484) | Ejecuta `salida.close()` con los valores disponibles en este punto. |
| [485](12_Cierre_Caja_Diario.py#L485) | Imprime `"Reporte guardado en cierre_caja.txt"`. |
| [488](12_Cierre_Caja_Diario.py#L488) | Guarda `""` en `pendiente`. |

Líneas [490–496](12_Cierre_Caja_Diario.py#L490): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [497–504](12_Cierre_Caja_Diario.py#L497): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [505–514](12_Cierre_Caja_Diario.py#L505): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="12-cierre-caja-diario-l515"></a>

| Línea | Qué hace |
|---:|---|
| [515](12_Cierre_Caja_Diario.py#L515) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [516](12_Cierre_Caja_Diario.py#L516) | Guarda `leer_caracter()` en `inicial`. |
| [517](12_Cierre_Caja_Diario.py#L517) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [518](12_Cierre_Caja_Diario.py#L518) | Termina aquí la función y devuelve `""`. |
| [519](12_Cierre_Caja_Diario.py#L519) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="12-cierre-caja-diario-l521"></a>

| Línea | Qué hace |
|---:|---|
| [521](12_Cierre_Caja_Diario.py#L521) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [522](12_Cierre_Caja_Diario.py#L522) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="12-cierre-caja-diario-l524"></a>

| Línea | Qué hace |
|---:|---|
| [524](12_Cierre_Caja_Diario.py#L524) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [525](12_Cierre_Caja_Diario.py#L525) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [526](12_Cierre_Caja_Diario.py#L526) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [528–542](12_Cierre_Caja_Diario.py#L528): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="12-cierre-caja-diario-l543"></a>

| Línea | Qué hace |
|---:|---|
| [543](12_Cierre_Caja_Diario.py#L543) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [544](12_Cierre_Caja_Diario.py#L544) | Intenta la operación que puede fallar. |
| [545](12_Cierre_Caja_Diario.py#L545) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [546](12_Cierre_Caja_Diario.py#L546) | Define qué ocurre en la ruta `except OSError`. |
| [547](12_Cierre_Caja_Diario.py#L547) | Termina aquí la función y devuelve `None`. |

<a id="12-cierre-caja-diario-l549"></a>

| Línea | Qué hace |
|---:|---|
| [549](12_Cierre_Caja_Diario.py#L549) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [550](12_Cierre_Caja_Diario.py#L550) | Intenta la operación que puede fallar. |
| [551](12_Cierre_Caja_Diario.py#L551) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [552](12_Cierre_Caja_Diario.py#L552) | Define qué ocurre en la ruta `except OSError`. |
| [553](12_Cierre_Caja_Diario.py#L553) | Termina aquí la función y devuelve `None`. |

<a id="12-cierre-caja-diario-l555"></a>

| Línea | Qué hace |
|---:|---|
| [555](12_Cierre_Caja_Diario.py#L555) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [556](12_Cierre_Caja_Diario.py#L556) | Intenta la operación que puede fallar. |
| [557](12_Cierre_Caja_Diario.py#L557) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [558](12_Cierre_Caja_Diario.py#L558) | Define qué ocurre en la ruta `except OSError`. |
| [559](12_Cierre_Caja_Diario.py#L559) | Termina aquí la función y devuelve `None`. |

<a id="12-cierre-caja-diario-l561"></a>

| Línea | Qué hace |
|---:|---|
| [561](12_Cierre_Caja_Diario.py#L561) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [562](12_Cierre_Caja_Diario.py#L562) | Ejecuta el programa principal y entrega su código de salida al sistema. |
