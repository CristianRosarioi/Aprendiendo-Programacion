# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [08_Buscar_Clientes.py](08_Buscar_Clientes.py)

POSIBILIDAD 08: Consultar datos de un cliente por nombre Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Busca coincidencia exacta de nombre en cliente.txt y muestra el telefono; no cambia registros.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/08_Buscar_Clientes/08_Buscar_Clientes.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2 ↵ Ana Ruiz ↵ 0`.

Líneas [1–11](08_Buscar_Clientes.py#L1): `# POSIBILIDAD 08: Consultar datos de un cliente por nombre Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Busca coincidencia exacta de nombre en cliente.txt y muestra el telefono; no cambia registros.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../../../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="08-buscar-clientes-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](08_Buscar_Clientes.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](08_Buscar_Clientes.py#L13) | Guarda `0` en `opcion`. |
| [14](08_Buscar_Clientes.py#L14) | Guarda `0` en `cantidad`. |
| [16](08_Buscar_Clientes.py#L16) | Guarda `""` en `nombreCliente`. |
| [17](08_Buscar_Clientes.py#L17) | Guarda `""` en `telefonoCliente`. |
| [19](08_Buscar_Clientes.py#L19) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [21](08_Buscar_Clientes.py#L21) | Toma esta rama si `not validarUsuario()` se cumple. |
| [22](08_Buscar_Clientes.py#L22) | Termina aquí la función y devuelve `0`. |
| [24](08_Buscar_Clientes.py#L24) | Toma esta rama si `not cargarMenu()` se cumple. |
| [25](08_Buscar_Clientes.py#L25) | Termina aquí la función y devuelve `0`. |
| [26](08_Buscar_Clientes.py#L26) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [28](08_Buscar_Clientes.py#L28) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [29](08_Buscar_Clientes.py#L29) | Imprime `f"Perfil: {perfilActivo}"`. |
| [31](08_Buscar_Clientes.py#L31) | Guarda `0` en `accionInicio`. |
| [32](08_Buscar_Clientes.py#L32) | Repite el bloque mientras `True` se cumple. |
| [33](08_Buscar_Clientes.py#L33) | Imprime `"\n1. Realizar una venta"`. |
| [34](08_Buscar_Clientes.py#L34) | Imprime `"2. Buscar un cliente por nombre"`. |
| [35](08_Buscar_Clientes.py#L35) | Imprime `"0. Salir"`. |
| [36](08_Buscar_Clientes.py#L36) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [37](08_Buscar_Clientes.py#L37) | Lee el siguiente dato y lo convierte a número para `accionInicio`. |
| [38](08_Buscar_Clientes.py#L38) | Toma esta rama si `accionInicio == 0` se cumple. |
| [39](08_Buscar_Clientes.py#L39) | Termina aquí la función y devuelve `0`. |
| [40](08_Buscar_Clientes.py#L40) | Toma esta rama si `accionInicio == 2` se cumple. |
| [41](08_Buscar_Clientes.py#L41) | Ejecuta `buscarCliente()` con los valores disponibles en este punto. |
| [42](08_Buscar_Clientes.py#L42) | Toma esta rama si `accionInicio != 1` se cumple. |
| [43](08_Buscar_Clientes.py#L43) | Imprime `"Opcion invalida."`. |
| [44](08_Buscar_Clientes.py#L44) | Toma esta rama si `accionInicio == 1` se cumple. |
| [45](08_Buscar_Clientes.py#L45) | Sale del ciclo o de la alternativa actual. |
| [46](08_Buscar_Clientes.py#L46) | Repite el bloque mientras `True` se cumple. |
| [47](08_Buscar_Clientes.py#L47) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [48](08_Buscar_Clientes.py#L48) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [49](08_Buscar_Clientes.py#L49) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [51](08_Buscar_Clientes.py#L51) | Repite el bloque mientras `opcion < 0) or (opcion > totalProductos` se cumple. |
| [52](08_Buscar_Clientes.py#L52) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [53](08_Buscar_Clientes.py#L53) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [54](08_Buscar_Clientes.py#L54) | Toma esta rama si `opcion != 0` se cumple. |
| [55](08_Buscar_Clientes.py#L55) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [56](08_Buscar_Clientes.py#L56) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [57](08_Buscar_Clientes.py#L57) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [58](08_Buscar_Clientes.py#L58) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [60](08_Buscar_Clientes.py#L60) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [61](08_Buscar_Clientes.py#L61) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [62](08_Buscar_Clientes.py#L62) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [64](08_Buscar_Clientes.py#L64) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [65](08_Buscar_Clientes.py#L65) | Imprime `"\nProducto agregado a su pedido."`. |
| [66](08_Buscar_Clientes.py#L66) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [67](08_Buscar_Clientes.py#L67) | Toma esta rama si `opcion == 0` se cumple. |
| [68](08_Buscar_Clientes.py#L68) | Sale del ciclo o de la alternativa actual. |
| [70](08_Buscar_Clientes.py#L70) | Guarda `0` en `totalUnidades`. |
| [71](08_Buscar_Clientes.py#L71) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [72](08_Buscar_Clientes.py#L72) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [73](08_Buscar_Clientes.py#L73) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [74](08_Buscar_Clientes.py#L74) | Imprime `"\nNo se realizo ninguna compra."`. |
| [75](08_Buscar_Clientes.py#L75) | Termina aquí la función y devuelve `0`. |
| [77](08_Buscar_Clientes.py#L77) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [78](08_Buscar_Clientes.py#L78) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [79](08_Buscar_Clientes.py#L79) | Lee una línea completa para `nombreCliente`. |
| [80](08_Buscar_Clientes.py#L80) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [81](08_Buscar_Clientes.py#L81) | Lee una línea completa para `telefonoCliente`. |
| [83](08_Buscar_Clientes.py#L83) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [84](08_Buscar_Clientes.py#L84) | Guarda `obtenerFecha()` en `fecha`. |
| [86](08_Buscar_Clientes.py#L86) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [88](08_Buscar_Clientes.py#L88) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [89](08_Buscar_Clientes.py#L89) | Termina aquí la función y devuelve `0`. |
| [91](08_Buscar_Clientes.py#L91) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [93](08_Buscar_Clientes.py#L93) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [95](08_Buscar_Clientes.py#L95) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [96](08_Buscar_Clientes.py#L96) | Termina aquí la función y devuelve `0`. |

Líneas [98–148](08_Buscar_Clientes.py#L98): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../../../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [149–201](08_Buscar_Clientes.py#L149): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="08-buscar-clientes-l202"></a>

| Línea | Qué hace |
|---:|---|
| [202](08_Buscar_Clientes.py#L202) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [203](08_Buscar_Clientes.py#L203) | Imprime `"==============================================================="`. |
| [204](08_Buscar_Clientes.py#L204) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [205](08_Buscar_Clientes.py#L205) | Imprime `"                     Tu perfumeria preferida"`. |
| [206](08_Buscar_Clientes.py#L206) | Imprime `"==============================================================="`. |

Líneas [208–217](08_Buscar_Clientes.py#L208): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="08-buscar-clientes-l218"></a>

| Línea | Qué hace |
|---:|---|
| [218](08_Buscar_Clientes.py#L218) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [219](08_Buscar_Clientes.py#L219) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [220](08_Buscar_Clientes.py#L220) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [221](08_Buscar_Clientes.py#L221) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="08-buscar-clientes-l223"></a>

| Línea | Qué hace |
|---:|---|
| [223](08_Buscar_Clientes.py#L223) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [224](08_Buscar_Clientes.py#L224) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [225](08_Buscar_Clientes.py#L225) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [226](08_Buscar_Clientes.py#L226) | Termina aquí la función y devuelve `0`. |

<a id="08-buscar-clientes-l228"></a>

| Línea | Qué hace |
|---:|---|
| [228](08_Buscar_Clientes.py#L228) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [229](08_Buscar_Clientes.py#L229) | Guarda `0.0` en `itbis`. |
| [230](08_Buscar_Clientes.py#L230) | Guarda `subtotal * 0.18` en `itbis`. |
| [231](08_Buscar_Clientes.py#L231) | Termina aquí la función y devuelve `itbis`. |

<a id="08-buscar-clientes-l233"></a>

| Línea | Qué hace |
|---:|---|
| [233](08_Buscar_Clientes.py#L233) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [234](08_Buscar_Clientes.py#L234) | Guarda `0` en `subtotal`. |
| [235](08_Buscar_Clientes.py#L235) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [236](08_Buscar_Clientes.py#L236) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [237](08_Buscar_Clientes.py#L237) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="08-buscar-clientes-l239"></a>

| Línea | Qué hace |
|---:|---|
| [239](08_Buscar_Clientes.py#L239) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [240](08_Buscar_Clientes.py#L240) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [242–266](08_Buscar_Clientes.py#L242): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [267–300](08_Buscar_Clientes.py#L267): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [301–342](08_Buscar_Clientes.py#L301): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [343–395](08_Buscar_Clientes.py#L343): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [396–411](08_Buscar_Clientes.py#L396): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [clientes.py, desde la línea 4](../../03_Proyecto_Modular/clientes.py#L4); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#clientes-l4).

<a id="08-buscar-clientes-l412"></a>

| Línea | Qué hace |
|---:|---|
| [412](08_Buscar_Clientes.py#L412) | Define `buscarCliente` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [413](08_Buscar_Clientes.py#L413) | Guarda `""` en `buscado`. |
| [414](08_Buscar_Clientes.py#L414) | Guarda `""` en `linea`. |
| [415](08_Buscar_Clientes.py#L415) | Guarda `""` en `nombre`. |
| [416](08_Buscar_Clientes.py#L416) | Guarda `""` en `telefono`. |
| [417](08_Buscar_Clientes.py#L417) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [418](08_Buscar_Clientes.py#L418) | Muestra sin cambiar de línea `"Nombre exacto del cliente: "`. |
| [419](08_Buscar_Clientes.py#L419) | Lee una línea completa para `buscado`. |
| [420](08_Buscar_Clientes.py#L420) | Guarda `abrir_r("cliente.txt")` en `archivo`. |
| [421](08_Buscar_Clientes.py#L421) | Toma esta rama si `archivo is None` se cumple. |
| [422](08_Buscar_Clientes.py#L422) | Imprime `"No hay clientes registrados."`. |
| [423](08_Buscar_Clientes.py#L423) | Termina aquí la función. |
| [424](08_Buscar_Clientes.py#L424) | Guarda `False` en `encontrado`. |
| [425](08_Buscar_Clientes.py#L425) | Repite el bloque mientras `True` se cumple. |
| [426](08_Buscar_Clientes.py#L426) | Lee una línea completa para `lineaLeida10`. |
| [427](08_Buscar_Clientes.py#L427) | Toma esta rama si `lineaLeida10 is not None` se cumple. |
| [428](08_Buscar_Clientes.py#L428) | Guarda `lineaLeida10` en `linea`. |
| [429](08_Buscar_Clientes.py#L429) | Toma esta rama si `lineaLeida10 is None` se cumple. |
| [430](08_Buscar_Clientes.py#L430) | Sale del ciclo o de la alternativa actual. |
| [431](08_Buscar_Clientes.py#L431) | Toma esta rama si `linea == "DATOS DEL CLIENTE"` se cumple. |
| [432](08_Buscar_Clientes.py#L432) | Lee una línea completa para `nombre`. |
| [433](08_Buscar_Clientes.py#L433) | Lee una línea completa para `telefono`. |
| [434](08_Buscar_Clientes.py#L434) | Toma esta rama si `nombre == "Nombre: " + buscado` se cumple. |
| [435](08_Buscar_Clientes.py#L435) | Imprime `"\nCLIENTE ENCONTRADO"`. |
| [436](08_Buscar_Clientes.py#L436) | Imprime `f"{nombre}\n{telefono}"`. |
| [437](08_Buscar_Clientes.py#L437) | Guarda `True` en `encontrado`. |
| [438](08_Buscar_Clientes.py#L438) | Toma esta rama si `archivo is not None` se cumple. |
| [439](08_Buscar_Clientes.py#L439) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [440](08_Buscar_Clientes.py#L440) | Toma esta rama si `not encontrado` se cumple. |
| [441](08_Buscar_Clientes.py#L441) | Imprime `"Cliente no encontrado."`. |
| [444](08_Buscar_Clientes.py#L444) | Guarda `""` en `pendiente`. |

Líneas [446–452](08_Buscar_Clientes.py#L446): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [453–460](08_Buscar_Clientes.py#L453): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [461–470](08_Buscar_Clientes.py#L461): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="08-buscar-clientes-l471"></a>

| Línea | Qué hace |
|---:|---|
| [471](08_Buscar_Clientes.py#L471) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [472](08_Buscar_Clientes.py#L472) | Guarda `leer_caracter()` en `inicial`. |
| [473](08_Buscar_Clientes.py#L473) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [474](08_Buscar_Clientes.py#L474) | Termina aquí la función y devuelve `""`. |
| [475](08_Buscar_Clientes.py#L475) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="08-buscar-clientes-l477"></a>

| Línea | Qué hace |
|---:|---|
| [477](08_Buscar_Clientes.py#L477) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [478](08_Buscar_Clientes.py#L478) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="08-buscar-clientes-l480"></a>

| Línea | Qué hace |
|---:|---|
| [480](08_Buscar_Clientes.py#L480) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [481](08_Buscar_Clientes.py#L481) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [482](08_Buscar_Clientes.py#L482) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [484–498](08_Buscar_Clientes.py#L484): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="08-buscar-clientes-l499"></a>

| Línea | Qué hace |
|---:|---|
| [499](08_Buscar_Clientes.py#L499) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [500](08_Buscar_Clientes.py#L500) | Intenta la operación que puede fallar. |
| [501](08_Buscar_Clientes.py#L501) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [502](08_Buscar_Clientes.py#L502) | Define qué ocurre en la ruta `except OSError`. |
| [503](08_Buscar_Clientes.py#L503) | Termina aquí la función y devuelve `None`. |

<a id="08-buscar-clientes-l505"></a>

| Línea | Qué hace |
|---:|---|
| [505](08_Buscar_Clientes.py#L505) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [506](08_Buscar_Clientes.py#L506) | Intenta la operación que puede fallar. |
| [507](08_Buscar_Clientes.py#L507) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [508](08_Buscar_Clientes.py#L508) | Define qué ocurre en la ruta `except OSError`. |
| [509](08_Buscar_Clientes.py#L509) | Termina aquí la función y devuelve `None`. |

<a id="08-buscar-clientes-l511"></a>

| Línea | Qué hace |
|---:|---|
| [511](08_Buscar_Clientes.py#L511) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [512](08_Buscar_Clientes.py#L512) | Intenta la operación que puede fallar. |
| [513](08_Buscar_Clientes.py#L513) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [514](08_Buscar_Clientes.py#L514) | Define qué ocurre en la ruta `except OSError`. |
| [515](08_Buscar_Clientes.py#L515) | Termina aquí la función y devuelve `None`. |

<a id="08-buscar-clientes-l517"></a>

| Línea | Qué hace |
|---:|---|
| [517](08_Buscar_Clientes.py#L517) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [518](08_Buscar_Clientes.py#L518) | Ejecuta el programa principal y entrega su código de salida al sistema. |
