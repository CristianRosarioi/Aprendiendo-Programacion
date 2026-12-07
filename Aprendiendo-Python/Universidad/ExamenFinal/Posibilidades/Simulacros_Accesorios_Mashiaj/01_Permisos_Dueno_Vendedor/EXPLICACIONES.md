# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [01_Permisos_Dueno_Vendedor.py](01_Permisos_Dueno_Vendedor.py)

POSIBILIDAD 01: Permisos por perfil Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Solo Dueno puede consultar ventas; Vendedor puede realizar ventas. No se modifica el registro de usuarios.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/01_Permisos_Dueno_Vendedor/01_Permisos_Dueno_Vendedor.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2 0`.

Líneas [1–11](01_Permisos_Dueno_Vendedor.py#L1): `# POSIBILIDAD 01: Permisos por perfil Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Solo Dueno puede consultar ventas; Vendedor puede realizar ventas. No se modifica el registro de usuarios.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../../../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="01-permisos-dueno-vendedor-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](01_Permisos_Dueno_Vendedor.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](01_Permisos_Dueno_Vendedor.py#L13) | Guarda `0` en `opcion`. |
| [14](01_Permisos_Dueno_Vendedor.py#L14) | Guarda `0` en `cantidad`. |
| [16](01_Permisos_Dueno_Vendedor.py#L16) | Guarda `""` en `nombreCliente`. |
| [17](01_Permisos_Dueno_Vendedor.py#L17) | Guarda `""` en `telefonoCliente`. |
| [19](01_Permisos_Dueno_Vendedor.py#L19) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [21](01_Permisos_Dueno_Vendedor.py#L21) | Toma esta rama si `not validarUsuario()` se cumple. |
| [22](01_Permisos_Dueno_Vendedor.py#L22) | Termina aquí la función y devuelve `0`. |
| [24](01_Permisos_Dueno_Vendedor.py#L24) | Toma esta rama si `not cargarMenu()` se cumple. |
| [25](01_Permisos_Dueno_Vendedor.py#L25) | Termina aquí la función y devuelve `0`. |
| [26](01_Permisos_Dueno_Vendedor.py#L26) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [28](01_Permisos_Dueno_Vendedor.py#L28) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [29](01_Permisos_Dueno_Vendedor.py#L29) | Imprime `f"Perfil: {perfilActivo}"`. |
| [31](01_Permisos_Dueno_Vendedor.py#L31) | Guarda `0` en `accionInicio`. |
| [32](01_Permisos_Dueno_Vendedor.py#L32) | Repite el bloque mientras `True` se cumple. |
| [33](01_Permisos_Dueno_Vendedor.py#L33) | Imprime `"\n1. Realizar una venta"`. |
| [34](01_Permisos_Dueno_Vendedor.py#L34) | Imprime `"2. Consultar historial de ventas (solo Dueno)"`. |
| [35](01_Permisos_Dueno_Vendedor.py#L35) | Imprime `"0. Salir"`. |
| [36](01_Permisos_Dueno_Vendedor.py#L36) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [37](01_Permisos_Dueno_Vendedor.py#L37) | Lee el siguiente dato y lo convierte a número para `accionInicio`. |
| [38](01_Permisos_Dueno_Vendedor.py#L38) | Toma esta rama si `accionInicio == 0` se cumple. |
| [39](01_Permisos_Dueno_Vendedor.py#L39) | Termina aquí la función y devuelve `0`. |
| [40](01_Permisos_Dueno_Vendedor.py#L40) | Toma esta rama si `accionInicio == 2` se cumple. |
| [41](01_Permisos_Dueno_Vendedor.py#L41) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [42](01_Permisos_Dueno_Vendedor.py#L42) | Ejecuta `consultarVentas()` con los valores disponibles en este punto. |
| [43](01_Permisos_Dueno_Vendedor.py#L43) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [44](01_Permisos_Dueno_Vendedor.py#L44) | Imprime `"Acceso denegado: solo el Dueno puede consultar ventas."`. |
| [45](01_Permisos_Dueno_Vendedor.py#L45) | Toma esta rama si `accionInicio != 1` se cumple. |
| [46](01_Permisos_Dueno_Vendedor.py#L46) | Imprime `"Opcion invalida."`. |
| [47](01_Permisos_Dueno_Vendedor.py#L47) | Toma esta rama si `accionInicio == 1` se cumple. |
| [48](01_Permisos_Dueno_Vendedor.py#L48) | Sale del ciclo o de la alternativa actual. |
| [49](01_Permisos_Dueno_Vendedor.py#L49) | Repite el bloque mientras `True` se cumple. |
| [50](01_Permisos_Dueno_Vendedor.py#L50) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [51](01_Permisos_Dueno_Vendedor.py#L51) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [52](01_Permisos_Dueno_Vendedor.py#L52) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [54](01_Permisos_Dueno_Vendedor.py#L54) | Repite el bloque mientras `opcion < 0) or (opcion > totalProductos` se cumple. |
| [55](01_Permisos_Dueno_Vendedor.py#L55) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [56](01_Permisos_Dueno_Vendedor.py#L56) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [57](01_Permisos_Dueno_Vendedor.py#L57) | Toma esta rama si `opcion != 0` se cumple. |
| [58](01_Permisos_Dueno_Vendedor.py#L58) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [59](01_Permisos_Dueno_Vendedor.py#L59) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [60](01_Permisos_Dueno_Vendedor.py#L60) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [61](01_Permisos_Dueno_Vendedor.py#L61) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [63](01_Permisos_Dueno_Vendedor.py#L63) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [64](01_Permisos_Dueno_Vendedor.py#L64) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [65](01_Permisos_Dueno_Vendedor.py#L65) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [67](01_Permisos_Dueno_Vendedor.py#L67) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [68](01_Permisos_Dueno_Vendedor.py#L68) | Imprime `"\nProducto agregado a su pedido."`. |
| [69](01_Permisos_Dueno_Vendedor.py#L69) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [70](01_Permisos_Dueno_Vendedor.py#L70) | Toma esta rama si `opcion == 0` se cumple. |
| [71](01_Permisos_Dueno_Vendedor.py#L71) | Sale del ciclo o de la alternativa actual. |
| [73](01_Permisos_Dueno_Vendedor.py#L73) | Guarda `0` en `totalUnidades`. |
| [74](01_Permisos_Dueno_Vendedor.py#L74) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [75](01_Permisos_Dueno_Vendedor.py#L75) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [76](01_Permisos_Dueno_Vendedor.py#L76) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [77](01_Permisos_Dueno_Vendedor.py#L77) | Imprime `"\nNo se realizo ninguna compra."`. |
| [78](01_Permisos_Dueno_Vendedor.py#L78) | Termina aquí la función y devuelve `0`. |
| [80](01_Permisos_Dueno_Vendedor.py#L80) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [81](01_Permisos_Dueno_Vendedor.py#L81) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [82](01_Permisos_Dueno_Vendedor.py#L82) | Lee una línea completa para `nombreCliente`. |
| [83](01_Permisos_Dueno_Vendedor.py#L83) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [84](01_Permisos_Dueno_Vendedor.py#L84) | Lee una línea completa para `telefonoCliente`. |
| [86](01_Permisos_Dueno_Vendedor.py#L86) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [87](01_Permisos_Dueno_Vendedor.py#L87) | Guarda `obtenerFecha()` en `fecha`. |
| [89](01_Permisos_Dueno_Vendedor.py#L89) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [91](01_Permisos_Dueno_Vendedor.py#L91) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [92](01_Permisos_Dueno_Vendedor.py#L92) | Termina aquí la función y devuelve `0`. |
| [94](01_Permisos_Dueno_Vendedor.py#L94) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [96](01_Permisos_Dueno_Vendedor.py#L96) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [98](01_Permisos_Dueno_Vendedor.py#L98) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [99](01_Permisos_Dueno_Vendedor.py#L99) | Termina aquí la función y devuelve `0`. |

Líneas [101–151](01_Permisos_Dueno_Vendedor.py#L101): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../../../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [152–204](01_Permisos_Dueno_Vendedor.py#L152): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="01-permisos-dueno-vendedor-l205"></a>

| Línea | Qué hace |
|---:|---|
| [205](01_Permisos_Dueno_Vendedor.py#L205) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [206](01_Permisos_Dueno_Vendedor.py#L206) | Imprime `"==============================================================="`. |
| [207](01_Permisos_Dueno_Vendedor.py#L207) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [208](01_Permisos_Dueno_Vendedor.py#L208) | Imprime `"                     Tu perfumeria preferida"`. |
| [209](01_Permisos_Dueno_Vendedor.py#L209) | Imprime `"==============================================================="`. |

Líneas [211–220](01_Permisos_Dueno_Vendedor.py#L211): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="01-permisos-dueno-vendedor-l221"></a>

| Línea | Qué hace |
|---:|---|
| [221](01_Permisos_Dueno_Vendedor.py#L221) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [222](01_Permisos_Dueno_Vendedor.py#L222) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [223](01_Permisos_Dueno_Vendedor.py#L223) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [224](01_Permisos_Dueno_Vendedor.py#L224) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="01-permisos-dueno-vendedor-l226"></a>

| Línea | Qué hace |
|---:|---|
| [226](01_Permisos_Dueno_Vendedor.py#L226) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [227](01_Permisos_Dueno_Vendedor.py#L227) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [228](01_Permisos_Dueno_Vendedor.py#L228) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [229](01_Permisos_Dueno_Vendedor.py#L229) | Termina aquí la función y devuelve `0`. |

<a id="01-permisos-dueno-vendedor-l231"></a>

| Línea | Qué hace |
|---:|---|
| [231](01_Permisos_Dueno_Vendedor.py#L231) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [232](01_Permisos_Dueno_Vendedor.py#L232) | Guarda `0.0` en `itbis`. |
| [233](01_Permisos_Dueno_Vendedor.py#L233) | Guarda `subtotal * 0.18` en `itbis`. |
| [234](01_Permisos_Dueno_Vendedor.py#L234) | Termina aquí la función y devuelve `itbis`. |

<a id="01-permisos-dueno-vendedor-l236"></a>

| Línea | Qué hace |
|---:|---|
| [236](01_Permisos_Dueno_Vendedor.py#L236) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [237](01_Permisos_Dueno_Vendedor.py#L237) | Guarda `0` en `subtotal`. |
| [238](01_Permisos_Dueno_Vendedor.py#L238) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [239](01_Permisos_Dueno_Vendedor.py#L239) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [240](01_Permisos_Dueno_Vendedor.py#L240) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="01-permisos-dueno-vendedor-l242"></a>

| Línea | Qué hace |
|---:|---|
| [242](01_Permisos_Dueno_Vendedor.py#L242) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [243](01_Permisos_Dueno_Vendedor.py#L243) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [245–269](01_Permisos_Dueno_Vendedor.py#L245): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [270–303](01_Permisos_Dueno_Vendedor.py#L270): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [304–345](01_Permisos_Dueno_Vendedor.py#L304): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [346–398](01_Permisos_Dueno_Vendedor.py#L346): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [399–414](01_Permisos_Dueno_Vendedor.py#L399): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [clientes.py, desde la línea 4](../../03_Proyecto_Modular/clientes.py#L4); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#clientes-l4).

<a id="01-permisos-dueno-vendedor-l415"></a>

| Línea | Qué hace |
|---:|---|
| [415](01_Permisos_Dueno_Vendedor.py#L415) | Define `consultarVentas` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [416](01_Permisos_Dueno_Vendedor.py#L416) | Guarda `abrir_r("ventas.txt")` en `archivo`. |
| [417](01_Permisos_Dueno_Vendedor.py#L417) | Toma esta rama si `archivo is None` se cumple. |
| [418](01_Permisos_Dueno_Vendedor.py#L418) | Imprime `"Todavia no hay ventas registradas."`. |
| [419](01_Permisos_Dueno_Vendedor.py#L419) | Termina aquí la función. |
| [420](01_Permisos_Dueno_Vendedor.py#L420) | Guarda `""` en `linea`. |
| [421](01_Permisos_Dueno_Vendedor.py#L421) | Imprime `"\n========== HISTORIAL DE VENTAS =========="`. |
| [422](01_Permisos_Dueno_Vendedor.py#L422) | Repite el bloque mientras `True` se cumple. |
| [423](01_Permisos_Dueno_Vendedor.py#L423) | Lee una línea completa para `lineaLeida10`. |
| [424](01_Permisos_Dueno_Vendedor.py#L424) | Toma esta rama si `lineaLeida10 is not None` se cumple. |
| [425](01_Permisos_Dueno_Vendedor.py#L425) | Guarda `lineaLeida10` en `linea`. |
| [426](01_Permisos_Dueno_Vendedor.py#L426) | Toma esta rama si `lineaLeida10 is None` se cumple. |
| [427](01_Permisos_Dueno_Vendedor.py#L427) | Sale del ciclo o de la alternativa actual. |
| [428](01_Permisos_Dueno_Vendedor.py#L428) | Imprime `f"{linea}"`. |
| [429](01_Permisos_Dueno_Vendedor.py#L429) | Toma esta rama si `archivo is not None` se cumple. |
| [430](01_Permisos_Dueno_Vendedor.py#L430) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [433](01_Permisos_Dueno_Vendedor.py#L433) | Guarda `""` en `pendiente`. |

Líneas [435–441](01_Permisos_Dueno_Vendedor.py#L435): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [442–449](01_Permisos_Dueno_Vendedor.py#L442): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [450–459](01_Permisos_Dueno_Vendedor.py#L450): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="01-permisos-dueno-vendedor-l460"></a>

| Línea | Qué hace |
|---:|---|
| [460](01_Permisos_Dueno_Vendedor.py#L460) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [461](01_Permisos_Dueno_Vendedor.py#L461) | Guarda `leer_caracter()` en `inicial`. |
| [462](01_Permisos_Dueno_Vendedor.py#L462) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [463](01_Permisos_Dueno_Vendedor.py#L463) | Termina aquí la función y devuelve `""`. |
| [464](01_Permisos_Dueno_Vendedor.py#L464) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="01-permisos-dueno-vendedor-l466"></a>

| Línea | Qué hace |
|---:|---|
| [466](01_Permisos_Dueno_Vendedor.py#L466) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [467](01_Permisos_Dueno_Vendedor.py#L467) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="01-permisos-dueno-vendedor-l469"></a>

| Línea | Qué hace |
|---:|---|
| [469](01_Permisos_Dueno_Vendedor.py#L469) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [470](01_Permisos_Dueno_Vendedor.py#L470) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [471](01_Permisos_Dueno_Vendedor.py#L471) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [473–487](01_Permisos_Dueno_Vendedor.py#L473): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="01-permisos-dueno-vendedor-l488"></a>

| Línea | Qué hace |
|---:|---|
| [488](01_Permisos_Dueno_Vendedor.py#L488) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [489](01_Permisos_Dueno_Vendedor.py#L489) | Intenta la operación que puede fallar. |
| [490](01_Permisos_Dueno_Vendedor.py#L490) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [491](01_Permisos_Dueno_Vendedor.py#L491) | Define qué ocurre en la ruta `except OSError`. |
| [492](01_Permisos_Dueno_Vendedor.py#L492) | Termina aquí la función y devuelve `None`. |

<a id="01-permisos-dueno-vendedor-l494"></a>

| Línea | Qué hace |
|---:|---|
| [494](01_Permisos_Dueno_Vendedor.py#L494) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [495](01_Permisos_Dueno_Vendedor.py#L495) | Intenta la operación que puede fallar. |
| [496](01_Permisos_Dueno_Vendedor.py#L496) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [497](01_Permisos_Dueno_Vendedor.py#L497) | Define qué ocurre en la ruta `except OSError`. |
| [498](01_Permisos_Dueno_Vendedor.py#L498) | Termina aquí la función y devuelve `None`. |

<a id="01-permisos-dueno-vendedor-l500"></a>

| Línea | Qué hace |
|---:|---|
| [500](01_Permisos_Dueno_Vendedor.py#L500) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [501](01_Permisos_Dueno_Vendedor.py#L501) | Intenta la operación que puede fallar. |
| [502](01_Permisos_Dueno_Vendedor.py#L502) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [503](01_Permisos_Dueno_Vendedor.py#L503) | Define qué ocurre en la ruta `except OSError`. |
| [504](01_Permisos_Dueno_Vendedor.py#L504) | Termina aquí la función y devuelve `None`. |

<a id="01-permisos-dueno-vendedor-l506"></a>

| Línea | Qué hace |
|---:|---|
| [506](01_Permisos_Dueno_Vendedor.py#L506) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [507](01_Permisos_Dueno_Vendedor.py#L507) | Ejecuta el programa principal y entrega su código de salida al sistema. |
