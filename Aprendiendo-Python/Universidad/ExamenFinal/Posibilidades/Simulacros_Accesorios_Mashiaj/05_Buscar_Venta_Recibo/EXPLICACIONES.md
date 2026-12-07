# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [05_Buscar_Venta_Recibo.py](05_Buscar_Venta_Recibo.py)

POSIBILIDAD 05: Buscar una venta por su recibo Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Consulta una fila de ventas.txt utilizando su numero. No busca el detalle de perfumes.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/05_Buscar_Venta_Recibo/05_Buscar_Venta_Recibo.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2 1 0`.

Líneas [1–11](05_Buscar_Venta_Recibo.py#L1): `# POSIBILIDAD 05: Buscar una venta por su recibo Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Consulta una fila de ventas.txt utilizando su numero. No busca el detalle de perfumes.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../../../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="05-buscar-venta-recibo-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](05_Buscar_Venta_Recibo.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](05_Buscar_Venta_Recibo.py#L13) | Guarda `0` en `opcion`. |
| [14](05_Buscar_Venta_Recibo.py#L14) | Guarda `0` en `cantidad`. |
| [16](05_Buscar_Venta_Recibo.py#L16) | Guarda `""` en `nombreCliente`. |
| [17](05_Buscar_Venta_Recibo.py#L17) | Guarda `""` en `telefonoCliente`. |
| [19](05_Buscar_Venta_Recibo.py#L19) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [21](05_Buscar_Venta_Recibo.py#L21) | Toma esta rama si `not validarUsuario()` se cumple. |
| [22](05_Buscar_Venta_Recibo.py#L22) | Termina aquí la función y devuelve `0`. |
| [24](05_Buscar_Venta_Recibo.py#L24) | Toma esta rama si `not cargarMenu()` se cumple. |
| [25](05_Buscar_Venta_Recibo.py#L25) | Termina aquí la función y devuelve `0`. |
| [26](05_Buscar_Venta_Recibo.py#L26) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [28](05_Buscar_Venta_Recibo.py#L28) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [29](05_Buscar_Venta_Recibo.py#L29) | Imprime `f"Perfil: {perfilActivo}"`. |
| [31](05_Buscar_Venta_Recibo.py#L31) | Guarda `0` en `accionInicio`. |
| [32](05_Buscar_Venta_Recibo.py#L32) | Repite el bloque mientras `True` se cumple. |
| [33](05_Buscar_Venta_Recibo.py#L33) | Imprime `"\n1. Realizar una venta"`. |
| [34](05_Buscar_Venta_Recibo.py#L34) | Imprime `"2. Buscar venta por numero de recibo"`. |
| [35](05_Buscar_Venta_Recibo.py#L35) | Imprime `"0. Salir"`. |
| [36](05_Buscar_Venta_Recibo.py#L36) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [37](05_Buscar_Venta_Recibo.py#L37) | Lee el siguiente dato y lo convierte a número para `accionInicio`. |
| [38](05_Buscar_Venta_Recibo.py#L38) | Toma esta rama si `accionInicio == 0` se cumple. |
| [39](05_Buscar_Venta_Recibo.py#L39) | Termina aquí la función y devuelve `0`. |
| [40](05_Buscar_Venta_Recibo.py#L40) | Toma esta rama si `accionInicio == 2` se cumple. |
| [41](05_Buscar_Venta_Recibo.py#L41) | Ejecuta `buscarVentaPorRecibo()` con los valores disponibles en este punto. |
| [42](05_Buscar_Venta_Recibo.py#L42) | Toma esta rama si `accionInicio != 1` se cumple. |
| [43](05_Buscar_Venta_Recibo.py#L43) | Imprime `"Opcion invalida."`. |
| [44](05_Buscar_Venta_Recibo.py#L44) | Toma esta rama si `accionInicio == 1` se cumple. |
| [45](05_Buscar_Venta_Recibo.py#L45) | Sale del ciclo o de la alternativa actual. |
| [46](05_Buscar_Venta_Recibo.py#L46) | Repite el bloque mientras `True` se cumple. |
| [47](05_Buscar_Venta_Recibo.py#L47) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [48](05_Buscar_Venta_Recibo.py#L48) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [49](05_Buscar_Venta_Recibo.py#L49) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [51](05_Buscar_Venta_Recibo.py#L51) | Repite el bloque mientras `opcion < 0) or (opcion > totalProductos` se cumple. |
| [52](05_Buscar_Venta_Recibo.py#L52) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [53](05_Buscar_Venta_Recibo.py#L53) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [54](05_Buscar_Venta_Recibo.py#L54) | Toma esta rama si `opcion != 0` se cumple. |
| [55](05_Buscar_Venta_Recibo.py#L55) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [56](05_Buscar_Venta_Recibo.py#L56) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [57](05_Buscar_Venta_Recibo.py#L57) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [58](05_Buscar_Venta_Recibo.py#L58) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [60](05_Buscar_Venta_Recibo.py#L60) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [61](05_Buscar_Venta_Recibo.py#L61) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [62](05_Buscar_Venta_Recibo.py#L62) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [64](05_Buscar_Venta_Recibo.py#L64) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [65](05_Buscar_Venta_Recibo.py#L65) | Imprime `"\nProducto agregado a su pedido."`. |
| [66](05_Buscar_Venta_Recibo.py#L66) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [67](05_Buscar_Venta_Recibo.py#L67) | Toma esta rama si `opcion == 0` se cumple. |
| [68](05_Buscar_Venta_Recibo.py#L68) | Sale del ciclo o de la alternativa actual. |
| [70](05_Buscar_Venta_Recibo.py#L70) | Guarda `0` en `totalUnidades`. |
| [71](05_Buscar_Venta_Recibo.py#L71) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [72](05_Buscar_Venta_Recibo.py#L72) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [73](05_Buscar_Venta_Recibo.py#L73) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [74](05_Buscar_Venta_Recibo.py#L74) | Imprime `"\nNo se realizo ninguna compra."`. |
| [75](05_Buscar_Venta_Recibo.py#L75) | Termina aquí la función y devuelve `0`. |
| [77](05_Buscar_Venta_Recibo.py#L77) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [78](05_Buscar_Venta_Recibo.py#L78) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [79](05_Buscar_Venta_Recibo.py#L79) | Lee una línea completa para `nombreCliente`. |
| [80](05_Buscar_Venta_Recibo.py#L80) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [81](05_Buscar_Venta_Recibo.py#L81) | Lee una línea completa para `telefonoCliente`. |
| [83](05_Buscar_Venta_Recibo.py#L83) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [84](05_Buscar_Venta_Recibo.py#L84) | Guarda `obtenerFecha()` en `fecha`. |
| [86](05_Buscar_Venta_Recibo.py#L86) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [88](05_Buscar_Venta_Recibo.py#L88) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [89](05_Buscar_Venta_Recibo.py#L89) | Termina aquí la función y devuelve `0`. |
| [91](05_Buscar_Venta_Recibo.py#L91) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [93](05_Buscar_Venta_Recibo.py#L93) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [95](05_Buscar_Venta_Recibo.py#L95) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [96](05_Buscar_Venta_Recibo.py#L96) | Termina aquí la función y devuelve `0`. |

Líneas [98–148](05_Buscar_Venta_Recibo.py#L98): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../../../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [149–201](05_Buscar_Venta_Recibo.py#L149): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="05-buscar-venta-recibo-l202"></a>

| Línea | Qué hace |
|---:|---|
| [202](05_Buscar_Venta_Recibo.py#L202) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [203](05_Buscar_Venta_Recibo.py#L203) | Imprime `"==============================================================="`. |
| [204](05_Buscar_Venta_Recibo.py#L204) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [205](05_Buscar_Venta_Recibo.py#L205) | Imprime `"                     Tu perfumeria preferida"`. |
| [206](05_Buscar_Venta_Recibo.py#L206) | Imprime `"==============================================================="`. |

Líneas [208–217](05_Buscar_Venta_Recibo.py#L208): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="05-buscar-venta-recibo-l218"></a>

| Línea | Qué hace |
|---:|---|
| [218](05_Buscar_Venta_Recibo.py#L218) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [219](05_Buscar_Venta_Recibo.py#L219) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [220](05_Buscar_Venta_Recibo.py#L220) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [221](05_Buscar_Venta_Recibo.py#L221) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="05-buscar-venta-recibo-l223"></a>

| Línea | Qué hace |
|---:|---|
| [223](05_Buscar_Venta_Recibo.py#L223) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [224](05_Buscar_Venta_Recibo.py#L224) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [225](05_Buscar_Venta_Recibo.py#L225) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [226](05_Buscar_Venta_Recibo.py#L226) | Termina aquí la función y devuelve `0`. |

<a id="05-buscar-venta-recibo-l228"></a>

| Línea | Qué hace |
|---:|---|
| [228](05_Buscar_Venta_Recibo.py#L228) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [229](05_Buscar_Venta_Recibo.py#L229) | Guarda `0.0` en `itbis`. |
| [230](05_Buscar_Venta_Recibo.py#L230) | Guarda `subtotal * 0.18` en `itbis`. |
| [231](05_Buscar_Venta_Recibo.py#L231) | Termina aquí la función y devuelve `itbis`. |

<a id="05-buscar-venta-recibo-l233"></a>

| Línea | Qué hace |
|---:|---|
| [233](05_Buscar_Venta_Recibo.py#L233) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [234](05_Buscar_Venta_Recibo.py#L234) | Guarda `0` en `subtotal`. |
| [235](05_Buscar_Venta_Recibo.py#L235) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [236](05_Buscar_Venta_Recibo.py#L236) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [237](05_Buscar_Venta_Recibo.py#L237) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="05-buscar-venta-recibo-l239"></a>

| Línea | Qué hace |
|---:|---|
| [239](05_Buscar_Venta_Recibo.py#L239) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [240](05_Buscar_Venta_Recibo.py#L240) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [242–266](05_Buscar_Venta_Recibo.py#L242): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [267–300](05_Buscar_Venta_Recibo.py#L267): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [301–342](05_Buscar_Venta_Recibo.py#L301): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [343–395](05_Buscar_Venta_Recibo.py#L343): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [396–411](05_Buscar_Venta_Recibo.py#L396): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [clientes.py, desde la línea 4](../../03_Proyecto_Modular/clientes.py#L4); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#clientes-l4).

<a id="05-buscar-venta-recibo-l412"></a>

| Línea | Qué hace |
|---:|---|
| [412](05_Buscar_Venta_Recibo.py#L412) | Define `buscarVentaPorRecibo` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [413](05_Buscar_Venta_Recibo.py#L413) | Guarda `0` en `buscado`. |
| [414](05_Buscar_Venta_Recibo.py#L414) | Guarda `0` en `numero`. |
| [415](05_Buscar_Venta_Recibo.py#L415) | Guarda `""` en `titulo`. |
| [416](05_Buscar_Venta_Recibo.py#L416) | Guarda `""` en `separador`. |
| [417](05_Buscar_Venta_Recibo.py#L417) | Guarda `""` en `resto`. |
| [418](05_Buscar_Venta_Recibo.py#L418) | Muestra sin cambiar de línea `"Numero de recibo que desea buscar: "`. |
| [419](05_Buscar_Venta_Recibo.py#L419) | Lee el siguiente dato y lo convierte a número para `buscado`. |
| [420](05_Buscar_Venta_Recibo.py#L420) | Guarda `abrir_r("ventas.txt")` en `archivo`. |
| [421](05_Buscar_Venta_Recibo.py#L421) | Toma esta rama si `archivo is None` se cumple. |
| [422](05_Buscar_Venta_Recibo.py#L422) | Imprime `"No hay ventas registradas."`. |
| [423](05_Buscar_Venta_Recibo.py#L423) | Termina aquí la función. |
| [424](05_Buscar_Venta_Recibo.py#L424) | Lee una línea completa para `titulo`. |
| [425](05_Buscar_Venta_Recibo.py#L425) | Lee una línea completa para `separador`. |
| [426](05_Buscar_Venta_Recibo.py#L426) | Repite el bloque mientras `True` se cumple. |
| [427](05_Buscar_Venta_Recibo.py#L427) | Guarda `True` en `datoValido10`. |
| [428](05_Buscar_Venta_Recibo.py#L428) | Intenta la operación que puede fallar. |
| [429](05_Buscar_Venta_Recibo.py#L429) | Guarda `int(palabra_archivo(archivo))` en `numero`. |
| [430](05_Buscar_Venta_Recibo.py#L430) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [431](05_Buscar_Venta_Recibo.py#L431) | Guarda `False` en `datoValido10`. |
| [432](05_Buscar_Venta_Recibo.py#L432) | Toma esta rama si `not datoValido10` se cumple. |
| [433](05_Buscar_Venta_Recibo.py#L433) | Sale del ciclo o de la alternativa actual. |
| [434](05_Buscar_Venta_Recibo.py#L434) | Lee una línea completa para `resto`. |
| [435](05_Buscar_Venta_Recibo.py#L435) | Toma esta rama si `numero == buscado` se cumple. |
| [436](05_Buscar_Venta_Recibo.py#L436) | Imprime `"\nVENTA ENCONTRADA"`. |
| [437](05_Buscar_Venta_Recibo.py#L437) | Imprime `f"{titulo}\n{separador}"`. |
| [438](05_Buscar_Venta_Recibo.py#L438) | Imprime `f"{numero:<12}{resto}"`. |
| [439](05_Buscar_Venta_Recibo.py#L439) | Toma esta rama si `archivo is not None` se cumple. |
| [440](05_Buscar_Venta_Recibo.py#L440) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [441](05_Buscar_Venta_Recibo.py#L441) | Termina aquí la función. |
| [442](05_Buscar_Venta_Recibo.py#L442) | Toma esta rama si `archivo is not None` se cumple. |
| [443](05_Buscar_Venta_Recibo.py#L443) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [444](05_Buscar_Venta_Recibo.py#L444) | Imprime `f"No se encontro el recibo No. {buscado}"`. |
| [447](05_Buscar_Venta_Recibo.py#L447) | Guarda `""` en `pendiente`. |

Líneas [449–455](05_Buscar_Venta_Recibo.py#L449): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [456–463](05_Buscar_Venta_Recibo.py#L456): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [464–473](05_Buscar_Venta_Recibo.py#L464): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="05-buscar-venta-recibo-l474"></a>

| Línea | Qué hace |
|---:|---|
| [474](05_Buscar_Venta_Recibo.py#L474) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [475](05_Buscar_Venta_Recibo.py#L475) | Guarda `leer_caracter()` en `inicial`. |
| [476](05_Buscar_Venta_Recibo.py#L476) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [477](05_Buscar_Venta_Recibo.py#L477) | Termina aquí la función y devuelve `""`. |
| [478](05_Buscar_Venta_Recibo.py#L478) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="05-buscar-venta-recibo-l480"></a>

| Línea | Qué hace |
|---:|---|
| [480](05_Buscar_Venta_Recibo.py#L480) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [481](05_Buscar_Venta_Recibo.py#L481) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="05-buscar-venta-recibo-l483"></a>

| Línea | Qué hace |
|---:|---|
| [483](05_Buscar_Venta_Recibo.py#L483) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [484](05_Buscar_Venta_Recibo.py#L484) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [485](05_Buscar_Venta_Recibo.py#L485) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [487–501](05_Buscar_Venta_Recibo.py#L487): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="05-buscar-venta-recibo-l502"></a>

| Línea | Qué hace |
|---:|---|
| [502](05_Buscar_Venta_Recibo.py#L502) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [503](05_Buscar_Venta_Recibo.py#L503) | Intenta la operación que puede fallar. |
| [504](05_Buscar_Venta_Recibo.py#L504) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [505](05_Buscar_Venta_Recibo.py#L505) | Define qué ocurre en la ruta `except OSError`. |
| [506](05_Buscar_Venta_Recibo.py#L506) | Termina aquí la función y devuelve `None`. |

<a id="05-buscar-venta-recibo-l508"></a>

| Línea | Qué hace |
|---:|---|
| [508](05_Buscar_Venta_Recibo.py#L508) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [509](05_Buscar_Venta_Recibo.py#L509) | Intenta la operación que puede fallar. |
| [510](05_Buscar_Venta_Recibo.py#L510) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [511](05_Buscar_Venta_Recibo.py#L511) | Define qué ocurre en la ruta `except OSError`. |
| [512](05_Buscar_Venta_Recibo.py#L512) | Termina aquí la función y devuelve `None`. |

<a id="05-buscar-venta-recibo-l514"></a>

| Línea | Qué hace |
|---:|---|
| [514](05_Buscar_Venta_Recibo.py#L514) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [515](05_Buscar_Venta_Recibo.py#L515) | Intenta la operación que puede fallar. |
| [516](05_Buscar_Venta_Recibo.py#L516) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [517](05_Buscar_Venta_Recibo.py#L517) | Define qué ocurre en la ruta `except OSError`. |
| [518](05_Buscar_Venta_Recibo.py#L518) | Termina aquí la función y devuelve `None`. |

<a id="05-buscar-venta-recibo-l520"></a>

| Línea | Qué hace |
|---:|---|
| [520](05_Buscar_Venta_Recibo.py#L520) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [521](05_Buscar_Venta_Recibo.py#L521) | Ejecuta el programa principal y entrega su código de salida al sistema. |
