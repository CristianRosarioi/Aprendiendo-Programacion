# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [07_Varias_Ventas_Sesion.py](07_Varias_Ventas_Sesion.py)

POSIBILIDAD 07: Registrar varias ventas en un solo inicio de sesion Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Al terminar la factura se pregunta si desea otra venta; cada compra recibe un numero nuevo.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/07_Varias_Ventas_Sesion/07_Varias_Ventas_Sesion.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000 ↵ S ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000 ↵ N`.

Líneas [1–11](07_Varias_Ventas_Sesion.py#L1): `# POSIBILIDAD 07: Registrar varias ventas en un solo inicio de sesion Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Al terminar la factura se pregunta si desea otra venta; cada compra recibe un numero nuevo.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../../../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="07-varias-ventas-sesion-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](07_Varias_Ventas_Sesion.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](07_Varias_Ventas_Sesion.py#L13) | Toma esta rama si `not validarUsuario()` se cumple. |
| [14](07_Varias_Ventas_Sesion.py#L14) | Termina aquí la función y devuelve `0`. |
| [15](07_Varias_Ventas_Sesion.py#L15) | Toma esta rama si `not cargarMenu()` se cumple. |
| [16](07_Varias_Ventas_Sesion.py#L16) | Termina aquí la función y devuelve `0`. |
| [17](07_Varias_Ventas_Sesion.py#L17) | Guarda `""` en `continuar`. |
| [18](07_Varias_Ventas_Sesion.py#L18) | Repite el bloque mientras `True` se cumple. |
| [19](07_Varias_Ventas_Sesion.py#L19) | Ejecuta `realizarUnaVenta()` con los valores disponibles en este punto. |
| [20](07_Varias_Ventas_Sesion.py#L20) | Muestra sin cambiar de línea `"\nDesea realizar otra venta? (S/N): "`. |
| [21](07_Varias_Ventas_Sesion.py#L21) | Lee el siguiente dato para `continuar`. |
| [22](07_Varias_Ventas_Sesion.py#L22) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [23](07_Varias_Ventas_Sesion.py#L23) | Toma esta rama si `not ((continuar == 'S') or (continuar == 's'))` se cumple. |
| [24](07_Varias_Ventas_Sesion.py#L24) | Sale del ciclo o de la alternativa actual. |
| [25](07_Varias_Ventas_Sesion.py#L25) | Imprime `"\nSesion finalizada."`. |
| [26](07_Varias_Ventas_Sesion.py#L26) | Termina aquí la función y devuelve `0`. |

<a id="07-varias-ventas-sesion-l28"></a>

| Línea | Qué hace |
|---:|---|
| [28](07_Varias_Ventas_Sesion.py#L28) | Define `realizarUnaVenta` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [29](07_Varias_Ventas_Sesion.py#L29) | Guarda `0` en `opcion`. |
| [30](07_Varias_Ventas_Sesion.py#L30) | Guarda `0` en `cantidad`. |
| [32](07_Varias_Ventas_Sesion.py#L32) | Guarda `""` en `nombreCliente`. |
| [33](07_Varias_Ventas_Sesion.py#L33) | Guarda `""` en `telefonoCliente`. |
| [35](07_Varias_Ventas_Sesion.py#L35) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [36](07_Varias_Ventas_Sesion.py#L36) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [38](07_Varias_Ventas_Sesion.py#L38) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [39](07_Varias_Ventas_Sesion.py#L39) | Imprime `f"Perfil: {perfilActivo}"`. |
| [40](07_Varias_Ventas_Sesion.py#L40) | Repite el bloque mientras `True` se cumple. |
| [41](07_Varias_Ventas_Sesion.py#L41) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [42](07_Varias_Ventas_Sesion.py#L42) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [43](07_Varias_Ventas_Sesion.py#L43) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [45](07_Varias_Ventas_Sesion.py#L45) | Repite el bloque mientras `opcion < 0) or (opcion > totalProductos` se cumple. |
| [46](07_Varias_Ventas_Sesion.py#L46) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [47](07_Varias_Ventas_Sesion.py#L47) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [48](07_Varias_Ventas_Sesion.py#L48) | Toma esta rama si `opcion != 0` se cumple. |
| [49](07_Varias_Ventas_Sesion.py#L49) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [50](07_Varias_Ventas_Sesion.py#L50) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [51](07_Varias_Ventas_Sesion.py#L51) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [52](07_Varias_Ventas_Sesion.py#L52) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [54](07_Varias_Ventas_Sesion.py#L54) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [55](07_Varias_Ventas_Sesion.py#L55) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [56](07_Varias_Ventas_Sesion.py#L56) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [58](07_Varias_Ventas_Sesion.py#L58) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [59](07_Varias_Ventas_Sesion.py#L59) | Imprime `"\nProducto agregado a su pedido."`. |
| [60](07_Varias_Ventas_Sesion.py#L60) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [61](07_Varias_Ventas_Sesion.py#L61) | Toma esta rama si `opcion == 0` se cumple. |
| [62](07_Varias_Ventas_Sesion.py#L62) | Sale del ciclo o de la alternativa actual. |
| [64](07_Varias_Ventas_Sesion.py#L64) | Guarda `0` en `totalUnidades`. |
| [65](07_Varias_Ventas_Sesion.py#L65) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [66](07_Varias_Ventas_Sesion.py#L66) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [67](07_Varias_Ventas_Sesion.py#L67) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [68](07_Varias_Ventas_Sesion.py#L68) | Imprime `"\nNo se realizo ninguna compra."`. |
| [69](07_Varias_Ventas_Sesion.py#L69) | Termina aquí la función y devuelve `0`. |
| [71](07_Varias_Ventas_Sesion.py#L71) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [72](07_Varias_Ventas_Sesion.py#L72) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [73](07_Varias_Ventas_Sesion.py#L73) | Lee una línea completa para `nombreCliente`. |
| [74](07_Varias_Ventas_Sesion.py#L74) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [75](07_Varias_Ventas_Sesion.py#L75) | Lee una línea completa para `telefonoCliente`. |
| [77](07_Varias_Ventas_Sesion.py#L77) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [78](07_Varias_Ventas_Sesion.py#L78) | Guarda `obtenerFecha()` en `fecha`. |
| [80](07_Varias_Ventas_Sesion.py#L80) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [82](07_Varias_Ventas_Sesion.py#L82) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [83](07_Varias_Ventas_Sesion.py#L83) | Termina aquí la función y devuelve `0`. |
| [85](07_Varias_Ventas_Sesion.py#L85) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [87](07_Varias_Ventas_Sesion.py#L87) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [89](07_Varias_Ventas_Sesion.py#L89) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [90](07_Varias_Ventas_Sesion.py#L90) | Termina aquí la función y devuelve `0`. |

Líneas [92–142](07_Varias_Ventas_Sesion.py#L92): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../../../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [143–195](07_Varias_Ventas_Sesion.py#L143): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="07-varias-ventas-sesion-l196"></a>

| Línea | Qué hace |
|---:|---|
| [196](07_Varias_Ventas_Sesion.py#L196) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [197](07_Varias_Ventas_Sesion.py#L197) | Imprime `"==============================================================="`. |
| [198](07_Varias_Ventas_Sesion.py#L198) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [199](07_Varias_Ventas_Sesion.py#L199) | Imprime `"                     Tu perfumeria preferida"`. |
| [200](07_Varias_Ventas_Sesion.py#L200) | Imprime `"==============================================================="`. |

Líneas [202–211](07_Varias_Ventas_Sesion.py#L202): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="07-varias-ventas-sesion-l212"></a>

| Línea | Qué hace |
|---:|---|
| [212](07_Varias_Ventas_Sesion.py#L212) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [213](07_Varias_Ventas_Sesion.py#L213) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [214](07_Varias_Ventas_Sesion.py#L214) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [215](07_Varias_Ventas_Sesion.py#L215) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="07-varias-ventas-sesion-l217"></a>

| Línea | Qué hace |
|---:|---|
| [217](07_Varias_Ventas_Sesion.py#L217) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [218](07_Varias_Ventas_Sesion.py#L218) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [219](07_Varias_Ventas_Sesion.py#L219) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [220](07_Varias_Ventas_Sesion.py#L220) | Termina aquí la función y devuelve `0`. |

<a id="07-varias-ventas-sesion-l222"></a>

| Línea | Qué hace |
|---:|---|
| [222](07_Varias_Ventas_Sesion.py#L222) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [223](07_Varias_Ventas_Sesion.py#L223) | Guarda `0.0` en `itbis`. |
| [224](07_Varias_Ventas_Sesion.py#L224) | Guarda `subtotal * 0.18` en `itbis`. |
| [225](07_Varias_Ventas_Sesion.py#L225) | Termina aquí la función y devuelve `itbis`. |

<a id="07-varias-ventas-sesion-l227"></a>

| Línea | Qué hace |
|---:|---|
| [227](07_Varias_Ventas_Sesion.py#L227) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [228](07_Varias_Ventas_Sesion.py#L228) | Guarda `0` en `subtotal`. |
| [229](07_Varias_Ventas_Sesion.py#L229) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [230](07_Varias_Ventas_Sesion.py#L230) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [231](07_Varias_Ventas_Sesion.py#L231) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="07-varias-ventas-sesion-l233"></a>

| Línea | Qué hace |
|---:|---|
| [233](07_Varias_Ventas_Sesion.py#L233) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [234](07_Varias_Ventas_Sesion.py#L234) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [236–260](07_Varias_Ventas_Sesion.py#L236): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [261–294](07_Varias_Ventas_Sesion.py#L261): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [295–336](07_Varias_Ventas_Sesion.py#L295): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [337–389](07_Varias_Ventas_Sesion.py#L337): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [390–408](07_Varias_Ventas_Sesion.py#L390): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 380](../../../AccMashEtapa6.py#L380); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l380).

Líneas [409–415](07_Varias_Ventas_Sesion.py#L409): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [416–423](07_Varias_Ventas_Sesion.py#L416): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [424–433](07_Varias_Ventas_Sesion.py#L424): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="07-varias-ventas-sesion-l434"></a>

| Línea | Qué hace |
|---:|---|
| [434](07_Varias_Ventas_Sesion.py#L434) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [435](07_Varias_Ventas_Sesion.py#L435) | Guarda `leer_caracter()` en `inicial`. |
| [436](07_Varias_Ventas_Sesion.py#L436) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [437](07_Varias_Ventas_Sesion.py#L437) | Termina aquí la función y devuelve `""`. |
| [438](07_Varias_Ventas_Sesion.py#L438) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="07-varias-ventas-sesion-l440"></a>

| Línea | Qué hace |
|---:|---|
| [440](07_Varias_Ventas_Sesion.py#L440) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [441](07_Varias_Ventas_Sesion.py#L441) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="07-varias-ventas-sesion-l443"></a>

| Línea | Qué hace |
|---:|---|
| [443](07_Varias_Ventas_Sesion.py#L443) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [444](07_Varias_Ventas_Sesion.py#L444) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [445](07_Varias_Ventas_Sesion.py#L445) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [447–461](07_Varias_Ventas_Sesion.py#L447): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="07-varias-ventas-sesion-l462"></a>

| Línea | Qué hace |
|---:|---|
| [462](07_Varias_Ventas_Sesion.py#L462) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [463](07_Varias_Ventas_Sesion.py#L463) | Intenta la operación que puede fallar. |
| [464](07_Varias_Ventas_Sesion.py#L464) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [465](07_Varias_Ventas_Sesion.py#L465) | Define qué ocurre en la ruta `except OSError`. |
| [466](07_Varias_Ventas_Sesion.py#L466) | Termina aquí la función y devuelve `None`. |

<a id="07-varias-ventas-sesion-l468"></a>

| Línea | Qué hace |
|---:|---|
| [468](07_Varias_Ventas_Sesion.py#L468) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [469](07_Varias_Ventas_Sesion.py#L469) | Intenta la operación que puede fallar. |
| [470](07_Varias_Ventas_Sesion.py#L470) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [471](07_Varias_Ventas_Sesion.py#L471) | Define qué ocurre en la ruta `except OSError`. |
| [472](07_Varias_Ventas_Sesion.py#L472) | Termina aquí la función y devuelve `None`. |

<a id="07-varias-ventas-sesion-l474"></a>

| Línea | Qué hace |
|---:|---|
| [474](07_Varias_Ventas_Sesion.py#L474) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [475](07_Varias_Ventas_Sesion.py#L475) | Intenta la operación que puede fallar. |
| [476](07_Varias_Ventas_Sesion.py#L476) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [477](07_Varias_Ventas_Sesion.py#L477) | Define qué ocurre en la ruta `except OSError`. |
| [478](07_Varias_Ventas_Sesion.py#L478) | Termina aquí la función y devuelve `None`. |

<a id="07-varias-ventas-sesion-l480"></a>

| Línea | Qué hace |
|---:|---|
| [480](07_Varias_Ventas_Sesion.py#L480) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [481](07_Varias_Ventas_Sesion.py#L481) | Ejecuta el programa principal y entrega su código de salida al sistema. |
