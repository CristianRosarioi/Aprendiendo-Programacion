# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Cuadre.py](Cuadre.py)

Sigue los datos desde el mensaje «CUADRE DE VENTAS» hasta «No se encontraron ventas de este usuario».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Entrega/Cuadre.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ 06/12/2026`.

<a id="cuadre-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](Cuadre.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](Cuadre.py#L3) | Guarda `""` en `usuario`. |
| [4](Cuadre.py#L4) | Guarda `""` en `fecha`. |
| [5](Cuadre.py#L5) | Guarda `""` en `linea`. |
| [6](Cuadre.py#L6) | Guarda `""` en `cliente`. |
| [7](Cuadre.py#L7) | Guarda `0` en `recibo`. |
| [8](Cuadre.py#L8) | Guarda `0` en `cantidadVentas`. |
| [9](Cuadre.py#L9) | Guarda `0.0` en `monto`. |
| [10](Cuadre.py#L10) | Guarda `0` en `totalVendido`. |
| [11](Cuadre.py#L11) | Imprime `"  CUADRE DE VENTAS "`. |
| [12](Cuadre.py#L12) | Muestra sin cambiar de línea `"\nIntroduzca el usuario: "`. |
| [13](Cuadre.py#L13) | Lee una línea completa para `usuario`. |
| [14](Cuadre.py#L14) | Muestra sin cambiar de línea `"Introduzca la fecha (dd/mm/aaaa): "`. |
| [15](Cuadre.py#L15) | Lee una línea completa para `fecha`. |
| [17](Cuadre.py#L17) | Guarda `abrir_r("ventas.txt")` en `archivo`. |
| [18](Cuadre.py#L18) | Toma esta rama si `archivo is None` se cumple. |
| [19](Cuadre.py#L19) | Imprime `"Error al abrir ventas.txt"`. |
| [20](Cuadre.py#L20) | Termina aquí la función y devuelve `0`. |
| [21](Cuadre.py#L21) | Lee una línea completa para `linea`. |
| [22](Cuadre.py#L22) | Lee una línea completa para `linea`. |
| [23](Cuadre.py#L23) | Imprime `f"\nVentas de: {usuario}"`. |
| [24](Cuadre.py#L24) | Imprime `f"Fecha: {fecha}"`. |
| [25](Cuadre.py#L25) | Imprime `"\n--------------------------------------------"`. |
| [26](Cuadre.py#L26) | Repite el bloque mientras `True` se cumple. |
| [27](Cuadre.py#L27) | Lee una línea completa para `lineaLeida1`. |
| [28](Cuadre.py#L28) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [29](Cuadre.py#L29) | Guarda `lineaLeida1` en `linea`. |
| [30](Cuadre.py#L30) | Toma esta rama si `lineaLeida1 is None` se cumple. |
| [31](Cuadre.py#L31) | Sale del ciclo o de la alternativa actual. |
| [32](Cuadre.py#L32) | Toma esta rama si `len(linea) >= 84` se cumple. |
| [34](Cuadre.py#L34) | Toma esta rama si `linea.find(usuario + " (") == 12) and (linea[69:69 + 10] == fecha` se cumple. |
| [36](Cuadre.py#L36) | Guarda `int(linea[0:0 + 12])` en `recibo`. |
| [37](Cuadre.py#L37) | Guarda `linea[39:39 + 30]` en `cliente`. |
| [38](Cuadre.py#L38) | Guarda `float(linea[83:])` en `monto`. |
| [39](Cuadre.py#L39) | Imprime `f"# de Recibo: {recibo}"`. |
| [40](Cuadre.py#L40) | Imprime `f"Cliente: {cliente}"`. |
| [41](Cuadre.py#L41) | Imprime `f"Total: RD$ {monto:.2f}"`. |
| [42](Cuadre.py#L42) | Imprime `"--------------------------------------------"`. |
| [44](Cuadre.py#L44) | Añade al valor anterior de `totalVendido` la expresión `monto`. |
| [45](Cuadre.py#L45) | Añade al valor anterior de `cantidadVentas` la expresión `1`. |
| [47](Cuadre.py#L47) | Toma esta rama si `cantidadVentas > 0` se cumple. |
| [48](Cuadre.py#L48) | Imprime `f"\nCantidad de ventas: {cantidadVentas}"`. |
| [49](Cuadre.py#L49) | Imprime `f"TOTAL VENDIDO: RD$ {totalVendido:.2f}"`. |
| [50](Cuadre.py#L50) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [51](Cuadre.py#L51) | Imprime `"\nNo se encontraron ventas de este usuario en esa fecha."`. |
| [53](Cuadre.py#L53) | Toma esta rama si `archivo is not None` se cumple. |
| [54](Cuadre.py#L54) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [55](Cuadre.py#L55) | Termina aquí la función y devuelve `0`. |

<a id="cuadre-l57"></a>

| Línea | Qué hace |
|---:|---|
| [57](Cuadre.py#L57) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [58](Cuadre.py#L58) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [59](Cuadre.py#L59) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

<a id="cuadre-l61"></a>

| Línea | Qué hace |
|---:|---|
| [61](Cuadre.py#L61) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [62](Cuadre.py#L62) | Intenta la operación que puede fallar. |
| [63](Cuadre.py#L63) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [64](Cuadre.py#L64) | Define qué ocurre en la ruta `except OSError`. |
| [65](Cuadre.py#L65) | Termina aquí la función y devuelve `None`. |

<a id="cuadre-l67"></a>

| Línea | Qué hace |
|---:|---|
| [67](Cuadre.py#L67) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [68](Cuadre.py#L68) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Sistemadeventas.py](Sistemadeventas.py)

Sigue validarUsuario, cargarMenu, mostrarNegocio, mostrarMenu, obtenerPerfume en el programa y observa la salida «Usuario».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Entrega/Sistemadeventas.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 3 1 0 2 0 ↵ Ana Ruiz ↵ 000`.

Líneas [1–11](Sistemadeventas.py#L1): `# Sigue validarUsuario, cargarMenu, mostrarNegocio, mostrarMenu, obtenerPerfume en el programa y observa la salida «Usuario».`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l1).

Líneas [12–74](Sistemadeventas.py#L12): `def main():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 12](../AccMashEtapa6.py#L12); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l12).

Líneas [75–122](Sistemadeventas.py#L75): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [123–174](Sistemadeventas.py#L123): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l133).

<a id="sistemadeventas-l175"></a>

| Línea | Qué hace |
|---:|---|
| [175](Sistemadeventas.py#L175) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [176](Sistemadeventas.py#L176) | Imprime `"==============================================================="`. |
| [177](Sistemadeventas.py#L177) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [178](Sistemadeventas.py#L178) | Imprime `"                     Tu perfumeria preferida"`. |
| [179](Sistemadeventas.py#L179) | Imprime `"==============================================================="`. |

Líneas [181–190](Sistemadeventas.py#L181): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l192).

<a id="sistemadeventas-l191"></a>

| Línea | Qué hace |
|---:|---|
| [191](Sistemadeventas.py#L191) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [192](Sistemadeventas.py#L192) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [193](Sistemadeventas.py#L193) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [194](Sistemadeventas.py#L194) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="sistemadeventas-l196"></a>

| Línea | Qué hace |
|---:|---|
| [196](Sistemadeventas.py#L196) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [197](Sistemadeventas.py#L197) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [198](Sistemadeventas.py#L198) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [199](Sistemadeventas.py#L199) | Termina aquí la función y devuelve `0`. |

<a id="sistemadeventas-l201"></a>

| Línea | Qué hace |
|---:|---|
| [201](Sistemadeventas.py#L201) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [202](Sistemadeventas.py#L202) | Guarda `0.0` en `itbis`. |
| [203](Sistemadeventas.py#L203) | Guarda `subtotal * 0.18` en `itbis`. |
| [204](Sistemadeventas.py#L204) | Termina aquí la función y devuelve `itbis`. |

<a id="sistemadeventas-l206"></a>

| Línea | Qué hace |
|---:|---|
| [206](Sistemadeventas.py#L206) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [207](Sistemadeventas.py#L207) | Guarda `0` en `subtotal`. |
| [208](Sistemadeventas.py#L208) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [209](Sistemadeventas.py#L209) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [210](Sistemadeventas.py#L210) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="sistemadeventas-l212"></a>

| Línea | Qué hace |
|---:|---|
| [212](Sistemadeventas.py#L212) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [213](Sistemadeventas.py#L213) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [215–239](Sistemadeventas.py#L215): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [240–273](Sistemadeventas.py#L240): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [274–315](Sistemadeventas.py#L274): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [316–368](Sistemadeventas.py#L316): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [369–387](Sistemadeventas.py#L369): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 380](../AccMashEtapa6.py#L380); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l380).

Líneas [388–394](Sistemadeventas.py#L388): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [395–402](Sistemadeventas.py#L395): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [403–412](Sistemadeventas.py#L403): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l414).

<a id="sistemadeventas-l413"></a>

| Línea | Qué hace |
|---:|---|
| [413](Sistemadeventas.py#L413) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [414](Sistemadeventas.py#L414) | Guarda `leer_caracter()` en `inicial`. |
| [415](Sistemadeventas.py#L415) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [416](Sistemadeventas.py#L416) | Termina aquí la función y devuelve `""`. |
| [417](Sistemadeventas.py#L417) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="sistemadeventas-l419"></a>

| Línea | Qué hace |
|---:|---|
| [419](Sistemadeventas.py#L419) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [420](Sistemadeventas.py#L420) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="sistemadeventas-l422"></a>

| Línea | Qué hace |
|---:|---|
| [422](Sistemadeventas.py#L422) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [423](Sistemadeventas.py#L423) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [424](Sistemadeventas.py#L424) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [426–440](Sistemadeventas.py#L426): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l437).

<a id="sistemadeventas-l441"></a>

| Línea | Qué hace |
|---:|---|
| [441](Sistemadeventas.py#L441) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [442](Sistemadeventas.py#L442) | Intenta la operación que puede fallar. |
| [443](Sistemadeventas.py#L443) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [444](Sistemadeventas.py#L444) | Define qué ocurre en la ruta `except OSError`. |
| [445](Sistemadeventas.py#L445) | Termina aquí la función y devuelve `None`. |

<a id="sistemadeventas-l447"></a>

| Línea | Qué hace |
|---:|---|
| [447](Sistemadeventas.py#L447) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [448](Sistemadeventas.py#L448) | Intenta la operación que puede fallar. |
| [449](Sistemadeventas.py#L449) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [450](Sistemadeventas.py#L450) | Define qué ocurre en la ruta `except OSError`. |
| [451](Sistemadeventas.py#L451) | Termina aquí la función y devuelve `None`. |

<a id="sistemadeventas-l453"></a>

| Línea | Qué hace |
|---:|---|
| [453](Sistemadeventas.py#L453) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [454](Sistemadeventas.py#L454) | Intenta la operación que puede fallar. |
| [455](Sistemadeventas.py#L455) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [456](Sistemadeventas.py#L456) | Define qué ocurre en la ruta `except OSError`. |
| [457](Sistemadeventas.py#L457) | Termina aquí la función y devuelve `None`. |

<a id="sistemadeventas-l459"></a>

| Línea | Qué hace |
|---:|---|
| [459](Sistemadeventas.py#L459) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [460](Sistemadeventas.py#L460) | Ejecuta el programa principal y entrega su código de salida al sistema. |
