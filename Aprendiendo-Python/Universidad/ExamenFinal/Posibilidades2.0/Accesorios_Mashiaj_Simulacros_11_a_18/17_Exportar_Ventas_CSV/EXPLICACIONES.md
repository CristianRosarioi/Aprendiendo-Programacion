# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [17_Exportar_Ventas_CSV.py](17_Exportar_Ventas_CSV.py)

SIMULACRO 17 - EXPORTAR CSV. CAMBIO PRINCIPAL: El Dueno genera ventas.csv compatible con Excel conservando ventas.txt. Basado en Accesorios Mashiaj - Etapa 6.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/17_Exportar_Ventas_CSV/17_Exportar_Ventas_CSV.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2`.

Líneas [1–11](17_Exportar_Ventas_CSV.py#L1): `# SIMULACRO 17 - EXPORTAR CSV. CAMBIO PRINCIPAL: El Dueno genera ventas.csv compatible con Excel conservando ventas.txt. Basado en Accesorios Mashiaj - Etapa 6.`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../../../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="17-exportar-ventas-csv-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](17_Exportar_Ventas_CSV.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](17_Exportar_Ventas_CSV.py#L13) | Guarda `True` en `lecturaCorrecta`. |
| [14](17_Exportar_Ventas_CSV.py#L14) | Guarda `0` en `opcion`. |
| [15](17_Exportar_Ventas_CSV.py#L15) | Guarda `0` en `cantidad`. |
| [17](17_Exportar_Ventas_CSV.py#L17) | Guarda `""` en `nombreCliente`. |
| [18](17_Exportar_Ventas_CSV.py#L18) | Guarda `""` en `telefonoCliente`. |
| [20](17_Exportar_Ventas_CSV.py#L20) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [22](17_Exportar_Ventas_CSV.py#L22) | Toma esta rama si `not validarUsuario()` se cumple. |
| [23](17_Exportar_Ventas_CSV.py#L23) | Termina aquí la función y devuelve `0`. |
| [25](17_Exportar_Ventas_CSV.py#L25) | Toma esta rama si `not cargarMenu()` se cumple. |
| [26](17_Exportar_Ventas_CSV.py#L26) | Termina aquí la función y devuelve `0`. |
| [27](17_Exportar_Ventas_CSV.py#L27) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [29](17_Exportar_Ventas_CSV.py#L29) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [30](17_Exportar_Ventas_CSV.py#L30) | Guarda `0` en `inicial`. |
| [31](17_Exportar_Ventas_CSV.py#L31) | Imprime `"\n1. Realizar venta"`. |
| [32](17_Exportar_Ventas_CSV.py#L32) | Imprime `"2. Exportar historial a ventas.csv"`. |
| [33](17_Exportar_Ventas_CSV.py#L33) | Muestra sin cambiar de línea `"Seleccione: "`. |
| [34](17_Exportar_Ventas_CSV.py#L34) | Guarda `True` en `lecturaCorrecta`. |
| [35](17_Exportar_Ventas_CSV.py#L35) | Intenta la operación que puede fallar. |
| [36](17_Exportar_Ventas_CSV.py#L36) | Lee el siguiente dato y lo convierte a número para `inicial`. |
| [37](17_Exportar_Ventas_CSV.py#L37) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [38](17_Exportar_Ventas_CSV.py#L38) | Guarda `False` en `lecturaCorrecta`. |
| [39](17_Exportar_Ventas_CSV.py#L39) | Repite el bloque mientras `(not lecturaCorrecta) or (inicial < 1)) or (inicial > 2` se cumple. |
| [40](17_Exportar_Ventas_CSV.py#L40) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [41](17_Exportar_Ventas_CSV.py#L41) | Muestra sin cambiar de línea `"Seleccione 1 o 2: "`. |
| [42](17_Exportar_Ventas_CSV.py#L42) | Guarda `True` en `lecturaCorrecta`. |
| [43](17_Exportar_Ventas_CSV.py#L43) | Intenta la operación que puede fallar. |
| [44](17_Exportar_Ventas_CSV.py#L44) | Lee el siguiente dato y lo convierte a número para `inicial`. |
| [45](17_Exportar_Ventas_CSV.py#L45) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [46](17_Exportar_Ventas_CSV.py#L46) | Guarda `False` en `lecturaCorrecta`. |
| [47](17_Exportar_Ventas_CSV.py#L47) | Toma esta rama si `inicial == 2` se cumple. |
| [48](17_Exportar_Ventas_CSV.py#L48) | Ejecuta `exportarVentasCSV()` con los valores disponibles en este punto. |
| [49](17_Exportar_Ventas_CSV.py#L49) | Termina aquí la función y devuelve `0`. |
| [51](17_Exportar_Ventas_CSV.py#L51) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [52](17_Exportar_Ventas_CSV.py#L52) | Imprime `f"Perfil: {perfilActivo}"`. |
| [53](17_Exportar_Ventas_CSV.py#L53) | Repite el bloque mientras `True` se cumple. |
| [54](17_Exportar_Ventas_CSV.py#L54) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [55](17_Exportar_Ventas_CSV.py#L55) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [56](17_Exportar_Ventas_CSV.py#L56) | Guarda `True` en `lecturaCorrecta`. |
| [57](17_Exportar_Ventas_CSV.py#L57) | Intenta la operación que puede fallar. |
| [58](17_Exportar_Ventas_CSV.py#L58) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [59](17_Exportar_Ventas_CSV.py#L59) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [60](17_Exportar_Ventas_CSV.py#L60) | Guarda `False` en `lecturaCorrecta`. |
| [62](17_Exportar_Ventas_CSV.py#L62) | Repite el bloque mientras `opcion < 0) or (opcion > totalProductos` se cumple. |
| [63](17_Exportar_Ventas_CSV.py#L63) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [64](17_Exportar_Ventas_CSV.py#L64) | Guarda `True` en `lecturaCorrecta`. |
| [65](17_Exportar_Ventas_CSV.py#L65) | Intenta la operación que puede fallar. |
| [66](17_Exportar_Ventas_CSV.py#L66) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [67](17_Exportar_Ventas_CSV.py#L67) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [68](17_Exportar_Ventas_CSV.py#L68) | Guarda `False` en `lecturaCorrecta`. |
| [69](17_Exportar_Ventas_CSV.py#L69) | Toma esta rama si `opcion != 0` se cumple. |
| [70](17_Exportar_Ventas_CSV.py#L70) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [71](17_Exportar_Ventas_CSV.py#L71) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [72](17_Exportar_Ventas_CSV.py#L72) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [73](17_Exportar_Ventas_CSV.py#L73) | Guarda `True` en `lecturaCorrecta`. |
| [74](17_Exportar_Ventas_CSV.py#L74) | Intenta la operación que puede fallar. |
| [75](17_Exportar_Ventas_CSV.py#L75) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [76](17_Exportar_Ventas_CSV.py#L76) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [77](17_Exportar_Ventas_CSV.py#L77) | Guarda `False` en `lecturaCorrecta`. |
| [79](17_Exportar_Ventas_CSV.py#L79) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [80](17_Exportar_Ventas_CSV.py#L80) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [81](17_Exportar_Ventas_CSV.py#L81) | Guarda `True` en `lecturaCorrecta`. |
| [82](17_Exportar_Ventas_CSV.py#L82) | Intenta la operación que puede fallar. |
| [83](17_Exportar_Ventas_CSV.py#L83) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [84](17_Exportar_Ventas_CSV.py#L84) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [85](17_Exportar_Ventas_CSV.py#L85) | Guarda `False` en `lecturaCorrecta`. |
| [87](17_Exportar_Ventas_CSV.py#L87) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [88](17_Exportar_Ventas_CSV.py#L88) | Imprime `"\nProducto agregado a su pedido."`. |
| [89](17_Exportar_Ventas_CSV.py#L89) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [90](17_Exportar_Ventas_CSV.py#L90) | Toma esta rama si `opcion == 0` se cumple. |
| [91](17_Exportar_Ventas_CSV.py#L91) | Sale del ciclo o de la alternativa actual. |
| [93](17_Exportar_Ventas_CSV.py#L93) | Guarda `0` en `totalUnidades`. |
| [94](17_Exportar_Ventas_CSV.py#L94) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [95](17_Exportar_Ventas_CSV.py#L95) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [96](17_Exportar_Ventas_CSV.py#L96) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [97](17_Exportar_Ventas_CSV.py#L97) | Imprime `"\nNo se realizo ninguna compra."`. |
| [98](17_Exportar_Ventas_CSV.py#L98) | Termina aquí la función y devuelve `0`. |
| [100](17_Exportar_Ventas_CSV.py#L100) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [101](17_Exportar_Ventas_CSV.py#L101) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [102](17_Exportar_Ventas_CSV.py#L102) | Lee una línea completa para `nombreCliente`. |
| [103](17_Exportar_Ventas_CSV.py#L103) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [104](17_Exportar_Ventas_CSV.py#L104) | Lee una línea completa para `telefonoCliente`. |
| [106](17_Exportar_Ventas_CSV.py#L106) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [107](17_Exportar_Ventas_CSV.py#L107) | Guarda `obtenerFecha()` en `fecha`. |
| [109](17_Exportar_Ventas_CSV.py#L109) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [111](17_Exportar_Ventas_CSV.py#L111) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [112](17_Exportar_Ventas_CSV.py#L112) | Termina aquí la función y devuelve `0`. |
| [114](17_Exportar_Ventas_CSV.py#L114) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [116](17_Exportar_Ventas_CSV.py#L116) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [118](17_Exportar_Ventas_CSV.py#L118) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [119](17_Exportar_Ventas_CSV.py#L119) | Termina aquí la función y devuelve `0`. |

Líneas [121–171](17_Exportar_Ventas_CSV.py#L121): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../../../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [172–224](17_Exportar_Ventas_CSV.py#L172): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="17-exportar-ventas-csv-l225"></a>

| Línea | Qué hace |
|---:|---|
| [225](17_Exportar_Ventas_CSV.py#L225) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [226](17_Exportar_Ventas_CSV.py#L226) | Imprime `"==============================================================="`. |
| [227](17_Exportar_Ventas_CSV.py#L227) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [228](17_Exportar_Ventas_CSV.py#L228) | Imprime `"                     Tu perfumeria preferida"`. |
| [229](17_Exportar_Ventas_CSV.py#L229) | Imprime `"==============================================================="`. |

Líneas [231–240](17_Exportar_Ventas_CSV.py#L231): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="17-exportar-ventas-csv-l241"></a>

| Línea | Qué hace |
|---:|---|
| [241](17_Exportar_Ventas_CSV.py#L241) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [242](17_Exportar_Ventas_CSV.py#L242) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [243](17_Exportar_Ventas_CSV.py#L243) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [244](17_Exportar_Ventas_CSV.py#L244) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="17-exportar-ventas-csv-l246"></a>

| Línea | Qué hace |
|---:|---|
| [246](17_Exportar_Ventas_CSV.py#L246) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [247](17_Exportar_Ventas_CSV.py#L247) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [248](17_Exportar_Ventas_CSV.py#L248) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [249](17_Exportar_Ventas_CSV.py#L249) | Termina aquí la función y devuelve `0`. |

<a id="17-exportar-ventas-csv-l251"></a>

| Línea | Qué hace |
|---:|---|
| [251](17_Exportar_Ventas_CSV.py#L251) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [252](17_Exportar_Ventas_CSV.py#L252) | Guarda `0.0` en `itbis`. |
| [253](17_Exportar_Ventas_CSV.py#L253) | Guarda `subtotal * 0.18` en `itbis`. |
| [254](17_Exportar_Ventas_CSV.py#L254) | Termina aquí la función y devuelve `itbis`. |

<a id="17-exportar-ventas-csv-l256"></a>

| Línea | Qué hace |
|---:|---|
| [256](17_Exportar_Ventas_CSV.py#L256) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [257](17_Exportar_Ventas_CSV.py#L257) | Guarda `0` en `subtotal`. |
| [258](17_Exportar_Ventas_CSV.py#L258) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [259](17_Exportar_Ventas_CSV.py#L259) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [260](17_Exportar_Ventas_CSV.py#L260) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="17-exportar-ventas-csv-l262"></a>

| Línea | Qué hace |
|---:|---|
| [262](17_Exportar_Ventas_CSV.py#L262) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [263](17_Exportar_Ventas_CSV.py#L263) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [265–289](17_Exportar_Ventas_CSV.py#L265): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [290–323](17_Exportar_Ventas_CSV.py#L290): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [324–365](17_Exportar_Ventas_CSV.py#L324): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [366–418](17_Exportar_Ventas_CSV.py#L366): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [419–434](17_Exportar_Ventas_CSV.py#L419): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [clientes.py, desde la línea 4](../../../Posibilidades/03_Proyecto_Modular/clientes.py#L4); [leer la explicación línea por línea](../../../Posibilidades/03_Proyecto_Modular/EXPLICACIONES.md#clientes-l4).

Líneas [435–441](17_Exportar_Ventas_CSV.py#L435): `def quitarEspacios(texto):`. Las instrucciones se repiten en [12_Cierre_Caja_Diario.py, desde la línea 435](../12_Cierre_Caja_Diario/12_Cierre_Caja_Diario.py#L435); [leer la explicación línea por línea](../12_Cierre_Caja_Diario/EXPLICACIONES.md#12-cierre-caja-diario-l435).

<a id="17-exportar-ventas-csv-l442"></a>

| Línea | Qué hace |
|---:|---|
| [442](17_Exportar_Ventas_CSV.py#L442) | Define `campoCSV` con los parámetros `texto`. El cuerpo se ejecuta al invocarla. |
| [443](17_Exportar_Ventas_CSV.py#L443) | Guarda `"\""` en `resultado`. |
| [444](17_Exportar_Ventas_CSV.py#L444) | Recorre `i in range(0, int(len(texto)))`; el límite final de `range` queda fuera del recorrido. |
| [445](17_Exportar_Ventas_CSV.py#L445) | Toma esta rama si `texto[i] == '"'` se cumple. |
| [446](17_Exportar_Ventas_CSV.py#L446) | Añade al valor anterior de `resultado` la expresión `"\"\""`. |
| [447](17_Exportar_Ventas_CSV.py#L447) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [448](17_Exportar_Ventas_CSV.py#L448) | Añade al valor anterior de `resultado` la expresión `texto[i]`. |
| [449](17_Exportar_Ventas_CSV.py#L449) | Añade al valor anterior de `resultado` la expresión `"\""`. |
| [450](17_Exportar_Ventas_CSV.py#L450) | Termina aquí la función y devuelve `resultado`. |

<a id="17-exportar-ventas-csv-l452"></a>

| Línea | Qué hace |
|---:|---|
| [452](17_Exportar_Ventas_CSV.py#L452) | Define `exportarVentasCSV` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [453](17_Exportar_Ventas_CSV.py#L453) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [454](17_Exportar_Ventas_CSV.py#L454) | Imprime `"Acceso denegado."`. |
| [455](17_Exportar_Ventas_CSV.py#L455) | Termina aquí la función. |
| [456](17_Exportar_Ventas_CSV.py#L456) | Guarda `abrir_r("ventas.txt")` en `entrada`. |
| [457](17_Exportar_Ventas_CSV.py#L457) | Toma esta rama si `entrada is None` se cumple. |
| [458](17_Exportar_Ventas_CSV.py#L458) | Imprime `"No existe ventas.txt. Primero registra alguna venta."`. |
| [459](17_Exportar_Ventas_CSV.py#L459) | Termina aquí la función. |
| [460](17_Exportar_Ventas_CSV.py#L460) | Guarda `abrir_w("ventas.csv")` en `salida`. |
| [461](17_Exportar_Ventas_CSV.py#L461) | Toma esta rama si `salida is None` se cumple. |
| [462](17_Exportar_Ventas_CSV.py#L462) | Imprime `"No se pudo crear ventas.csv"`. |
| [463](17_Exportar_Ventas_CSV.py#L463) | Toma esta rama si `entrada is not None` se cumple. |
| [464](17_Exportar_Ventas_CSV.py#L464) | Ejecuta `entrada.close()` con los valores disponibles en este punto. |
| [465](17_Exportar_Ventas_CSV.py#L465) | Termina aquí la función. |
| [466](17_Exportar_Ventas_CSV.py#L466) | Ejecuta `salida.write("Recibo;Usuario (perfil);Nombre del cliente;Fecha;Total con ITBIS\n")` con los valores disponibles en este punto. |
| [467](17_Exportar_Ventas_CSV.py#L467) | Guarda `""` en `linea`. |
| [468](17_Exportar_Ventas_CSV.py#L468) | Lee una línea completa para `linea`. |
| [470](17_Exportar_Ventas_CSV.py#L470) | Lee una línea completa para `linea`. |
| [472](17_Exportar_Ventas_CSV.py#L472) | Guarda `0` en `filas`. |
| [473](17_Exportar_Ventas_CSV.py#L473) | Repite el bloque mientras `True` se cumple. |
| [474](17_Exportar_Ventas_CSV.py#L474) | Lee una línea completa para `lineaLeida10`. |
| [475](17_Exportar_Ventas_CSV.py#L475) | Toma esta rama si `lineaLeida10 is not None` se cumple. |
| [476](17_Exportar_Ventas_CSV.py#L476) | Guarda `lineaLeida10` en `linea`. |
| [477](17_Exportar_Ventas_CSV.py#L477) | Toma esta rama si `lineaLeida10 is None` se cumple. |
| [478](17_Exportar_Ventas_CSV.py#L478) | Sale del ciclo o de la alternativa actual. |
| [479](17_Exportar_Ventas_CSV.py#L479) | Toma esta rama si `len(linea) < 84` se cumple. |
| [480](17_Exportar_Ventas_CSV.py#L480) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [481](17_Exportar_Ventas_CSV.py#L481) | Guarda `quitarEspacios(linea[0:0 + 12])` en `recibo`. |
| [482](17_Exportar_Ventas_CSV.py#L482) | Guarda `quitarEspacios(linea[12:12 + 27])` en `usuario`. |
| [483](17_Exportar_Ventas_CSV.py#L483) | Guarda `quitarEspacios(linea[39:39 + 30])` en `cliente`. |
| [484](17_Exportar_Ventas_CSV.py#L484) | Guarda `quitarEspacios(linea[69:69 + 14])` en `fecha`. |
| [485](17_Exportar_Ventas_CSV.py#L485) | Guarda `quitarEspacios(linea[83:])` en `total`. |
| [486](17_Exportar_Ventas_CSV.py#L486) | Ejecuta `salida.write(f"{campoCSV(recibo)};{campoCSV(usuario)};{campoCSV(cliente)};{campoCSV(fecha)};{campoCSV(total)}\n")` con los valores disponibles en este punto. |
| [487](17_Exportar_Ventas_CSV.py#L487) | Añade al valor anterior de `filas` la expresión `1`. |
| [488](17_Exportar_Ventas_CSV.py#L488) | Guarda `salida is not None` en `correcto`. |
| [489](17_Exportar_Ventas_CSV.py#L489) | Toma esta rama si `salida is not None` se cumple. |
| [490](17_Exportar_Ventas_CSV.py#L490) | Ejecuta `salida.close()` con los valores disponibles en este punto. |
| [491](17_Exportar_Ventas_CSV.py#L491) | Toma esta rama si `entrada is not None` se cumple. |
| [492](17_Exportar_Ventas_CSV.py#L492) | Ejecuta `entrada.close()` con los valores disponibles en este punto. |
| [493](17_Exportar_Ventas_CSV.py#L493) | Toma esta rama si `correcto` se cumple. |
| [494](17_Exportar_Ventas_CSV.py#L494) | Imprime `f"Archivo ventas.csv creado con {filas} ventas."`. |
| [495](17_Exportar_Ventas_CSV.py#L495) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [496](17_Exportar_Ventas_CSV.py#L496) | Imprime `"Error al exportar el archivo CSV."`. |
| [499](17_Exportar_Ventas_CSV.py#L499) | Guarda `""` en `pendiente`. |

Líneas [501–507](17_Exportar_Ventas_CSV.py#L501): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [508–515](17_Exportar_Ventas_CSV.py#L508): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [516–525](17_Exportar_Ventas_CSV.py#L516): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="17-exportar-ventas-csv-l526"></a>

| Línea | Qué hace |
|---:|---|
| [526](17_Exportar_Ventas_CSV.py#L526) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [527](17_Exportar_Ventas_CSV.py#L527) | Guarda `leer_caracter()` en `inicial`. |
| [528](17_Exportar_Ventas_CSV.py#L528) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [529](17_Exportar_Ventas_CSV.py#L529) | Termina aquí la función y devuelve `""`. |
| [530](17_Exportar_Ventas_CSV.py#L530) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="17-exportar-ventas-csv-l532"></a>

| Línea | Qué hace |
|---:|---|
| [532](17_Exportar_Ventas_CSV.py#L532) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [533](17_Exportar_Ventas_CSV.py#L533) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="17-exportar-ventas-csv-l535"></a>

| Línea | Qué hace |
|---:|---|
| [535](17_Exportar_Ventas_CSV.py#L535) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [536](17_Exportar_Ventas_CSV.py#L536) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [537](17_Exportar_Ventas_CSV.py#L537) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [539–553](17_Exportar_Ventas_CSV.py#L539): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="17-exportar-ventas-csv-l554"></a>

| Línea | Qué hace |
|---:|---|
| [554](17_Exportar_Ventas_CSV.py#L554) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [555](17_Exportar_Ventas_CSV.py#L555) | Intenta la operación que puede fallar. |
| [556](17_Exportar_Ventas_CSV.py#L556) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [557](17_Exportar_Ventas_CSV.py#L557) | Define qué ocurre en la ruta `except OSError`. |
| [558](17_Exportar_Ventas_CSV.py#L558) | Termina aquí la función y devuelve `None`. |

<a id="17-exportar-ventas-csv-l560"></a>

| Línea | Qué hace |
|---:|---|
| [560](17_Exportar_Ventas_CSV.py#L560) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [561](17_Exportar_Ventas_CSV.py#L561) | Intenta la operación que puede fallar. |
| [562](17_Exportar_Ventas_CSV.py#L562) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [563](17_Exportar_Ventas_CSV.py#L563) | Define qué ocurre en la ruta `except OSError`. |
| [564](17_Exportar_Ventas_CSV.py#L564) | Termina aquí la función y devuelve `None`. |

<a id="17-exportar-ventas-csv-l566"></a>

| Línea | Qué hace |
|---:|---|
| [566](17_Exportar_Ventas_CSV.py#L566) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [567](17_Exportar_Ventas_CSV.py#L567) | Intenta la operación que puede fallar. |
| [568](17_Exportar_Ventas_CSV.py#L568) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [569](17_Exportar_Ventas_CSV.py#L569) | Define qué ocurre en la ruta `except OSError`. |
| [570](17_Exportar_Ventas_CSV.py#L570) | Termina aquí la función y devuelve `None`. |

<a id="17-exportar-ventas-csv-l572"></a>

| Línea | Qué hace |
|---:|---|
| [572](17_Exportar_Ventas_CSV.py#L572) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [573](17_Exportar_Ventas_CSV.py#L573) | Ejecuta el programa principal y entrega su código de salida al sistema. |
