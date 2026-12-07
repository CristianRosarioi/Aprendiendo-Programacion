# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [06_Reporte_Ventas_Dueno.py](06_Reporte_Ventas_Dueno.py)

POSIBILIDAD 06: Contar ventas y calcular recaudacion Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Solo Dueno puede ver cantidad de ventas y suma del importe final de cada fila en ventas.txt.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/06_Reporte_Ventas_Dueno/06_Reporte_Ventas_Dueno.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2 0`.

Líneas [1–11](06_Reporte_Ventas_Dueno.py#L1): `# POSIBILIDAD 06: Contar ventas y calcular recaudacion Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Solo Dueno puede ver cantidad de ventas y suma del importe final de cada fila en ventas.txt.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../../../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="06-reporte-ventas-dueno-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](06_Reporte_Ventas_Dueno.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](06_Reporte_Ventas_Dueno.py#L13) | Guarda `0` en `opcion`. |
| [14](06_Reporte_Ventas_Dueno.py#L14) | Guarda `0` en `cantidad`. |
| [16](06_Reporte_Ventas_Dueno.py#L16) | Guarda `""` en `nombreCliente`. |
| [17](06_Reporte_Ventas_Dueno.py#L17) | Guarda `""` en `telefonoCliente`. |
| [19](06_Reporte_Ventas_Dueno.py#L19) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [21](06_Reporte_Ventas_Dueno.py#L21) | Toma esta rama si `not validarUsuario()` se cumple. |
| [22](06_Reporte_Ventas_Dueno.py#L22) | Termina aquí la función y devuelve `0`. |
| [24](06_Reporte_Ventas_Dueno.py#L24) | Toma esta rama si `not cargarMenu()` se cumple. |
| [25](06_Reporte_Ventas_Dueno.py#L25) | Termina aquí la función y devuelve `0`. |
| [26](06_Reporte_Ventas_Dueno.py#L26) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [28](06_Reporte_Ventas_Dueno.py#L28) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [29](06_Reporte_Ventas_Dueno.py#L29) | Imprime `f"Perfil: {perfilActivo}"`. |
| [31](06_Reporte_Ventas_Dueno.py#L31) | Guarda `0` en `accionInicio`. |
| [32](06_Reporte_Ventas_Dueno.py#L32) | Repite el bloque mientras `True` se cumple. |
| [33](06_Reporte_Ventas_Dueno.py#L33) | Imprime `"\n1. Realizar una venta"`. |
| [34](06_Reporte_Ventas_Dueno.py#L34) | Imprime `"2. Mostrar reporte de ventas (solo Dueno)"`. |
| [35](06_Reporte_Ventas_Dueno.py#L35) | Imprime `"0. Salir"`. |
| [36](06_Reporte_Ventas_Dueno.py#L36) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [37](06_Reporte_Ventas_Dueno.py#L37) | Lee el siguiente dato y lo convierte a número para `accionInicio`. |
| [38](06_Reporte_Ventas_Dueno.py#L38) | Toma esta rama si `accionInicio == 0` se cumple. |
| [39](06_Reporte_Ventas_Dueno.py#L39) | Termina aquí la función y devuelve `0`. |
| [40](06_Reporte_Ventas_Dueno.py#L40) | Toma esta rama si `accionInicio == 2` se cumple. |
| [41](06_Reporte_Ventas_Dueno.py#L41) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [42](06_Reporte_Ventas_Dueno.py#L42) | Ejecuta `reporteVentas()` con los valores disponibles en este punto. |
| [43](06_Reporte_Ventas_Dueno.py#L43) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [44](06_Reporte_Ventas_Dueno.py#L44) | Imprime `"Acceso denegado: solo el Dueno ve reportes."`. |
| [45](06_Reporte_Ventas_Dueno.py#L45) | Toma esta rama si `accionInicio != 1` se cumple. |
| [46](06_Reporte_Ventas_Dueno.py#L46) | Imprime `"Opcion invalida."`. |
| [47](06_Reporte_Ventas_Dueno.py#L47) | Toma esta rama si `accionInicio == 1` se cumple. |
| [48](06_Reporte_Ventas_Dueno.py#L48) | Sale del ciclo o de la alternativa actual. |
| [49](06_Reporte_Ventas_Dueno.py#L49) | Repite el bloque mientras `True` se cumple. |
| [50](06_Reporte_Ventas_Dueno.py#L50) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [51](06_Reporte_Ventas_Dueno.py#L51) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [52](06_Reporte_Ventas_Dueno.py#L52) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [54](06_Reporte_Ventas_Dueno.py#L54) | Repite el bloque mientras `opcion < 0) or (opcion > totalProductos` se cumple. |
| [55](06_Reporte_Ventas_Dueno.py#L55) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [56](06_Reporte_Ventas_Dueno.py#L56) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [57](06_Reporte_Ventas_Dueno.py#L57) | Toma esta rama si `opcion != 0` se cumple. |
| [58](06_Reporte_Ventas_Dueno.py#L58) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [59](06_Reporte_Ventas_Dueno.py#L59) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [60](06_Reporte_Ventas_Dueno.py#L60) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [61](06_Reporte_Ventas_Dueno.py#L61) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [63](06_Reporte_Ventas_Dueno.py#L63) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [64](06_Reporte_Ventas_Dueno.py#L64) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [65](06_Reporte_Ventas_Dueno.py#L65) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [67](06_Reporte_Ventas_Dueno.py#L67) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [68](06_Reporte_Ventas_Dueno.py#L68) | Imprime `"\nProducto agregado a su pedido."`. |
| [69](06_Reporte_Ventas_Dueno.py#L69) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [70](06_Reporte_Ventas_Dueno.py#L70) | Toma esta rama si `opcion == 0` se cumple. |
| [71](06_Reporte_Ventas_Dueno.py#L71) | Sale del ciclo o de la alternativa actual. |
| [73](06_Reporte_Ventas_Dueno.py#L73) | Guarda `0` en `totalUnidades`. |
| [74](06_Reporte_Ventas_Dueno.py#L74) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [75](06_Reporte_Ventas_Dueno.py#L75) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [76](06_Reporte_Ventas_Dueno.py#L76) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [77](06_Reporte_Ventas_Dueno.py#L77) | Imprime `"\nNo se realizo ninguna compra."`. |
| [78](06_Reporte_Ventas_Dueno.py#L78) | Termina aquí la función y devuelve `0`. |
| [80](06_Reporte_Ventas_Dueno.py#L80) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [81](06_Reporte_Ventas_Dueno.py#L81) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [82](06_Reporte_Ventas_Dueno.py#L82) | Lee una línea completa para `nombreCliente`. |
| [83](06_Reporte_Ventas_Dueno.py#L83) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [84](06_Reporte_Ventas_Dueno.py#L84) | Lee una línea completa para `telefonoCliente`. |
| [86](06_Reporte_Ventas_Dueno.py#L86) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [87](06_Reporte_Ventas_Dueno.py#L87) | Guarda `obtenerFecha()` en `fecha`. |
| [89](06_Reporte_Ventas_Dueno.py#L89) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [91](06_Reporte_Ventas_Dueno.py#L91) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [92](06_Reporte_Ventas_Dueno.py#L92) | Termina aquí la función y devuelve `0`. |
| [94](06_Reporte_Ventas_Dueno.py#L94) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [96](06_Reporte_Ventas_Dueno.py#L96) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [98](06_Reporte_Ventas_Dueno.py#L98) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [99](06_Reporte_Ventas_Dueno.py#L99) | Termina aquí la función y devuelve `0`. |

Líneas [101–151](06_Reporte_Ventas_Dueno.py#L101): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../../../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [152–204](06_Reporte_Ventas_Dueno.py#L152): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="06-reporte-ventas-dueno-l205"></a>

| Línea | Qué hace |
|---:|---|
| [205](06_Reporte_Ventas_Dueno.py#L205) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [206](06_Reporte_Ventas_Dueno.py#L206) | Imprime `"==============================================================="`. |
| [207](06_Reporte_Ventas_Dueno.py#L207) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [208](06_Reporte_Ventas_Dueno.py#L208) | Imprime `"                     Tu perfumeria preferida"`. |
| [209](06_Reporte_Ventas_Dueno.py#L209) | Imprime `"==============================================================="`. |

Líneas [211–220](06_Reporte_Ventas_Dueno.py#L211): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="06-reporte-ventas-dueno-l221"></a>

| Línea | Qué hace |
|---:|---|
| [221](06_Reporte_Ventas_Dueno.py#L221) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [222](06_Reporte_Ventas_Dueno.py#L222) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [223](06_Reporte_Ventas_Dueno.py#L223) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [224](06_Reporte_Ventas_Dueno.py#L224) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="06-reporte-ventas-dueno-l226"></a>

| Línea | Qué hace |
|---:|---|
| [226](06_Reporte_Ventas_Dueno.py#L226) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [227](06_Reporte_Ventas_Dueno.py#L227) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [228](06_Reporte_Ventas_Dueno.py#L228) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [229](06_Reporte_Ventas_Dueno.py#L229) | Termina aquí la función y devuelve `0`. |

<a id="06-reporte-ventas-dueno-l231"></a>

| Línea | Qué hace |
|---:|---|
| [231](06_Reporte_Ventas_Dueno.py#L231) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [232](06_Reporte_Ventas_Dueno.py#L232) | Guarda `0.0` en `itbis`. |
| [233](06_Reporte_Ventas_Dueno.py#L233) | Guarda `subtotal * 0.18` en `itbis`. |
| [234](06_Reporte_Ventas_Dueno.py#L234) | Termina aquí la función y devuelve `itbis`. |

<a id="06-reporte-ventas-dueno-l236"></a>

| Línea | Qué hace |
|---:|---|
| [236](06_Reporte_Ventas_Dueno.py#L236) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [237](06_Reporte_Ventas_Dueno.py#L237) | Guarda `0` en `subtotal`. |
| [238](06_Reporte_Ventas_Dueno.py#L238) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [239](06_Reporte_Ventas_Dueno.py#L239) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [240](06_Reporte_Ventas_Dueno.py#L240) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="06-reporte-ventas-dueno-l242"></a>

| Línea | Qué hace |
|---:|---|
| [242](06_Reporte_Ventas_Dueno.py#L242) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [243](06_Reporte_Ventas_Dueno.py#L243) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [245–269](06_Reporte_Ventas_Dueno.py#L245): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [270–303](06_Reporte_Ventas_Dueno.py#L270): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [304–345](06_Reporte_Ventas_Dueno.py#L304): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [346–398](06_Reporte_Ventas_Dueno.py#L346): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [399–414](06_Reporte_Ventas_Dueno.py#L399): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [clientes.py, desde la línea 4](../../03_Proyecto_Modular/clientes.py#L4); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#clientes-l4).

<a id="06-reporte-ventas-dueno-l415"></a>

| Línea | Qué hace |
|---:|---|
| [415](06_Reporte_Ventas_Dueno.py#L415) | Define `reporteVentas` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [416](06_Reporte_Ventas_Dueno.py#L416) | Guarda `abrir_r("ventas.txt")` en `archivo`. |
| [417](06_Reporte_Ventas_Dueno.py#L417) | Toma esta rama si `archivo is None` se cumple. |
| [418](06_Reporte_Ventas_Dueno.py#L418) | Imprime `"Todavia no hay ventas registradas."`. |
| [419](06_Reporte_Ventas_Dueno.py#L419) | Termina aquí la función. |
| [420](06_Reporte_Ventas_Dueno.py#L420) | Guarda `""` en `linea`. |
| [421](06_Reporte_Ventas_Dueno.py#L421) | Guarda `0` en `cantidadVentas`. |
| [422](06_Reporte_Ventas_Dueno.py#L422) | Guarda `0` en `totalRecaudado`. |
| [423](06_Reporte_Ventas_Dueno.py#L423) | Lee una línea completa para `linea`. |
| [425](06_Reporte_Ventas_Dueno.py#L425) | Lee una línea completa para `linea`. |
| [427](06_Reporte_Ventas_Dueno.py#L427) | Repite el bloque mientras `True` se cumple. |
| [428](06_Reporte_Ventas_Dueno.py#L428) | Lee una línea completa para `lineaLeida10`. |
| [429](06_Reporte_Ventas_Dueno.py#L429) | Toma esta rama si `lineaLeida10 is not None` se cumple. |
| [430](06_Reporte_Ventas_Dueno.py#L430) | Guarda `lineaLeida10` en `linea`. |
| [431](06_Reporte_Ventas_Dueno.py#L431) | Toma esta rama si `lineaLeida10 is None` se cumple. |
| [432](06_Reporte_Ventas_Dueno.py#L432) | Sale del ciclo o de la alternativa actual. |
| [434](06_Reporte_Ventas_Dueno.py#L434) | Toma esta rama si `len(linea) > 83` se cumple. |
| [435](06_Reporte_Ventas_Dueno.py#L435) | Guarda `linea[83:]` en `cantidad`. |
| [436](06_Reporte_Ventas_Dueno.py#L436) | Guarda `float(cantidad)` en `total`. |
| [437](06_Reporte_Ventas_Dueno.py#L437) | Añade al valor anterior de `totalRecaudado` la expresión `total`. |
| [438](06_Reporte_Ventas_Dueno.py#L438) | Añade al valor anterior de `cantidadVentas` la expresión `1`. |
| [439](06_Reporte_Ventas_Dueno.py#L439) | Toma esta rama si `archivo is not None` se cumple. |
| [440](06_Reporte_Ventas_Dueno.py#L440) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [441](06_Reporte_Ventas_Dueno.py#L441) | Imprime `"\n========== REPORTE GENERAL ==========="`. |
| [442](06_Reporte_Ventas_Dueno.py#L442) | Imprime `f"Cantidad de ventas: {cantidadVentas}"`. |
| [443](06_Reporte_Ventas_Dueno.py#L443) | Imprime `f"Total vendido (ITBIS incluido): RD$ {totalRecaudado:.2f}"`. |
| [446](06_Reporte_Ventas_Dueno.py#L446) | Guarda `""` en `pendiente`. |

Líneas [448–454](06_Reporte_Ventas_Dueno.py#L448): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [455–462](06_Reporte_Ventas_Dueno.py#L455): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [463–472](06_Reporte_Ventas_Dueno.py#L463): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="06-reporte-ventas-dueno-l473"></a>

| Línea | Qué hace |
|---:|---|
| [473](06_Reporte_Ventas_Dueno.py#L473) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [474](06_Reporte_Ventas_Dueno.py#L474) | Guarda `leer_caracter()` en `inicial`. |
| [475](06_Reporte_Ventas_Dueno.py#L475) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [476](06_Reporte_Ventas_Dueno.py#L476) | Termina aquí la función y devuelve `""`. |
| [477](06_Reporte_Ventas_Dueno.py#L477) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="06-reporte-ventas-dueno-l479"></a>

| Línea | Qué hace |
|---:|---|
| [479](06_Reporte_Ventas_Dueno.py#L479) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [480](06_Reporte_Ventas_Dueno.py#L480) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="06-reporte-ventas-dueno-l482"></a>

| Línea | Qué hace |
|---:|---|
| [482](06_Reporte_Ventas_Dueno.py#L482) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [483](06_Reporte_Ventas_Dueno.py#L483) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [484](06_Reporte_Ventas_Dueno.py#L484) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [486–500](06_Reporte_Ventas_Dueno.py#L486): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="06-reporte-ventas-dueno-l501"></a>

| Línea | Qué hace |
|---:|---|
| [501](06_Reporte_Ventas_Dueno.py#L501) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [502](06_Reporte_Ventas_Dueno.py#L502) | Intenta la operación que puede fallar. |
| [503](06_Reporte_Ventas_Dueno.py#L503) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [504](06_Reporte_Ventas_Dueno.py#L504) | Define qué ocurre en la ruta `except OSError`. |
| [505](06_Reporte_Ventas_Dueno.py#L505) | Termina aquí la función y devuelve `None`. |

<a id="06-reporte-ventas-dueno-l507"></a>

| Línea | Qué hace |
|---:|---|
| [507](06_Reporte_Ventas_Dueno.py#L507) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [508](06_Reporte_Ventas_Dueno.py#L508) | Intenta la operación que puede fallar. |
| [509](06_Reporte_Ventas_Dueno.py#L509) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [510](06_Reporte_Ventas_Dueno.py#L510) | Define qué ocurre en la ruta `except OSError`. |
| [511](06_Reporte_Ventas_Dueno.py#L511) | Termina aquí la función y devuelve `None`. |

<a id="06-reporte-ventas-dueno-l513"></a>

| Línea | Qué hace |
|---:|---|
| [513](06_Reporte_Ventas_Dueno.py#L513) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [514](06_Reporte_Ventas_Dueno.py#L514) | Intenta la operación que puede fallar. |
| [515](06_Reporte_Ventas_Dueno.py#L515) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [516](06_Reporte_Ventas_Dueno.py#L516) | Define qué ocurre en la ruta `except OSError`. |
| [517](06_Reporte_Ventas_Dueno.py#L517) | Termina aquí la función y devuelve `None`. |

<a id="06-reporte-ventas-dueno-l519"></a>

| Línea | Qué hace |
|---:|---|
| [519](06_Reporte_Ventas_Dueno.py#L519) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [520](06_Reporte_Ventas_Dueno.py#L520) | Ejecuta el programa principal y entrega su código de salida al sistema. |
