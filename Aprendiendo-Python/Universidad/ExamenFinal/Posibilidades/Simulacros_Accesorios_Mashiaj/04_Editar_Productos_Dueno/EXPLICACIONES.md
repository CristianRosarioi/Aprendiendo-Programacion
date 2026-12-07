# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [04_Editar_Productos_Dueno.py](04_Editar_Productos_Dueno.py)

POSIBILIDAD 04: Administrar catalogo: agregar, cambiar precio, eliminar Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Solo el Dueno puede cambiar menu.txt. No controla unidades de stock, solo nombres y precios.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/04_Editar_Productos_Dueno/04_Editar_Productos_Dueno.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 2 2 1 90 0 0`.

Líneas [1–11](04_Editar_Productos_Dueno.py#L1): `# POSIBILIDAD 04: Administrar catalogo: agregar, cambiar precio, eliminar Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Solo el Dueno puede cambiar menu.txt. No controla unidades de stock, solo nombres y precios.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../../../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="04-editar-productos-dueno-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](04_Editar_Productos_Dueno.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](04_Editar_Productos_Dueno.py#L13) | Guarda `0` en `opcion`. |
| [14](04_Editar_Productos_Dueno.py#L14) | Guarda `0` en `cantidad`. |
| [16](04_Editar_Productos_Dueno.py#L16) | Guarda `""` en `nombreCliente`. |
| [17](04_Editar_Productos_Dueno.py#L17) | Guarda `""` en `telefonoCliente`. |
| [19](04_Editar_Productos_Dueno.py#L19) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [21](04_Editar_Productos_Dueno.py#L21) | Toma esta rama si `not validarUsuario()` se cumple. |
| [22](04_Editar_Productos_Dueno.py#L22) | Termina aquí la función y devuelve `0`. |
| [24](04_Editar_Productos_Dueno.py#L24) | Toma esta rama si `not cargarMenu()` se cumple. |
| [25](04_Editar_Productos_Dueno.py#L25) | Termina aquí la función y devuelve `0`. |
| [26](04_Editar_Productos_Dueno.py#L26) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [28](04_Editar_Productos_Dueno.py#L28) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [29](04_Editar_Productos_Dueno.py#L29) | Imprime `f"Perfil: {perfilActivo}"`. |
| [31](04_Editar_Productos_Dueno.py#L31) | Guarda `0` en `accionInicio`. |
| [32](04_Editar_Productos_Dueno.py#L32) | Repite el bloque mientras `True` se cumple. |
| [33](04_Editar_Productos_Dueno.py#L33) | Imprime `"\n1. Realizar una venta"`. |
| [34](04_Editar_Productos_Dueno.py#L34) | Imprime `"2. Agregar, cambiar o eliminar productos (solo Dueno)"`. |
| [35](04_Editar_Productos_Dueno.py#L35) | Imprime `"0. Salir"`. |
| [36](04_Editar_Productos_Dueno.py#L36) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [37](04_Editar_Productos_Dueno.py#L37) | Lee el siguiente dato y lo convierte a número para `accionInicio`. |
| [38](04_Editar_Productos_Dueno.py#L38) | Toma esta rama si `accionInicio == 0` se cumple. |
| [39](04_Editar_Productos_Dueno.py#L39) | Termina aquí la función y devuelve `0`. |
| [40](04_Editar_Productos_Dueno.py#L40) | Toma esta rama si `accionInicio == 2` se cumple. |
| [41](04_Editar_Productos_Dueno.py#L41) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [42](04_Editar_Productos_Dueno.py#L42) | Ejecuta `administrarProductos()` con los valores disponibles en este punto. |
| [43](04_Editar_Productos_Dueno.py#L43) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [44](04_Editar_Productos_Dueno.py#L44) | Imprime `"Acceso denegado: solo el Dueno modifica productos."`. |
| [45](04_Editar_Productos_Dueno.py#L45) | Toma esta rama si `accionInicio != 1` se cumple. |
| [46](04_Editar_Productos_Dueno.py#L46) | Imprime `"Opcion invalida."`. |
| [47](04_Editar_Productos_Dueno.py#L47) | Toma esta rama si `accionInicio == 1` se cumple. |
| [48](04_Editar_Productos_Dueno.py#L48) | Sale del ciclo o de la alternativa actual. |
| [49](04_Editar_Productos_Dueno.py#L49) | Repite el bloque mientras `True` se cumple. |
| [50](04_Editar_Productos_Dueno.py#L50) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [51](04_Editar_Productos_Dueno.py#L51) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [52](04_Editar_Productos_Dueno.py#L52) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [54](04_Editar_Productos_Dueno.py#L54) | Repite el bloque mientras `opcion < 0) or (opcion > totalProductos` se cumple. |
| [55](04_Editar_Productos_Dueno.py#L55) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [56](04_Editar_Productos_Dueno.py#L56) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [57](04_Editar_Productos_Dueno.py#L57) | Toma esta rama si `opcion != 0` se cumple. |
| [58](04_Editar_Productos_Dueno.py#L58) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [59](04_Editar_Productos_Dueno.py#L59) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [60](04_Editar_Productos_Dueno.py#L60) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [61](04_Editar_Productos_Dueno.py#L61) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [63](04_Editar_Productos_Dueno.py#L63) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [64](04_Editar_Productos_Dueno.py#L64) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [65](04_Editar_Productos_Dueno.py#L65) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [67](04_Editar_Productos_Dueno.py#L67) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [68](04_Editar_Productos_Dueno.py#L68) | Imprime `"\nProducto agregado a su pedido."`. |
| [69](04_Editar_Productos_Dueno.py#L69) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [70](04_Editar_Productos_Dueno.py#L70) | Toma esta rama si `opcion == 0` se cumple. |
| [71](04_Editar_Productos_Dueno.py#L71) | Sale del ciclo o de la alternativa actual. |
| [73](04_Editar_Productos_Dueno.py#L73) | Guarda `0` en `totalUnidades`. |
| [74](04_Editar_Productos_Dueno.py#L74) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [75](04_Editar_Productos_Dueno.py#L75) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [76](04_Editar_Productos_Dueno.py#L76) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [77](04_Editar_Productos_Dueno.py#L77) | Imprime `"\nNo se realizo ninguna compra."`. |
| [78](04_Editar_Productos_Dueno.py#L78) | Termina aquí la función y devuelve `0`. |
| [80](04_Editar_Productos_Dueno.py#L80) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [81](04_Editar_Productos_Dueno.py#L81) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [82](04_Editar_Productos_Dueno.py#L82) | Lee una línea completa para `nombreCliente`. |
| [83](04_Editar_Productos_Dueno.py#L83) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [84](04_Editar_Productos_Dueno.py#L84) | Lee una línea completa para `telefonoCliente`. |
| [86](04_Editar_Productos_Dueno.py#L86) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [87](04_Editar_Productos_Dueno.py#L87) | Guarda `obtenerFecha()` en `fecha`. |
| [89](04_Editar_Productos_Dueno.py#L89) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [91](04_Editar_Productos_Dueno.py#L91) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [92](04_Editar_Productos_Dueno.py#L92) | Termina aquí la función y devuelve `0`. |
| [94](04_Editar_Productos_Dueno.py#L94) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [96](04_Editar_Productos_Dueno.py#L96) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [98](04_Editar_Productos_Dueno.py#L98) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [99](04_Editar_Productos_Dueno.py#L99) | Termina aquí la función y devuelve `0`. |

Líneas [101–151](04_Editar_Productos_Dueno.py#L101): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../../../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [152–204](04_Editar_Productos_Dueno.py#L152): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="04-editar-productos-dueno-l205"></a>

| Línea | Qué hace |
|---:|---|
| [205](04_Editar_Productos_Dueno.py#L205) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [206](04_Editar_Productos_Dueno.py#L206) | Imprime `"==============================================================="`. |
| [207](04_Editar_Productos_Dueno.py#L207) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [208](04_Editar_Productos_Dueno.py#L208) | Imprime `"                     Tu perfumeria preferida"`. |
| [209](04_Editar_Productos_Dueno.py#L209) | Imprime `"==============================================================="`. |

Líneas [211–220](04_Editar_Productos_Dueno.py#L211): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="04-editar-productos-dueno-l221"></a>

| Línea | Qué hace |
|---:|---|
| [221](04_Editar_Productos_Dueno.py#L221) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [222](04_Editar_Productos_Dueno.py#L222) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [223](04_Editar_Productos_Dueno.py#L223) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [224](04_Editar_Productos_Dueno.py#L224) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="04-editar-productos-dueno-l226"></a>

| Línea | Qué hace |
|---:|---|
| [226](04_Editar_Productos_Dueno.py#L226) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [227](04_Editar_Productos_Dueno.py#L227) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [228](04_Editar_Productos_Dueno.py#L228) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [229](04_Editar_Productos_Dueno.py#L229) | Termina aquí la función y devuelve `0`. |

<a id="04-editar-productos-dueno-l231"></a>

| Línea | Qué hace |
|---:|---|
| [231](04_Editar_Productos_Dueno.py#L231) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [232](04_Editar_Productos_Dueno.py#L232) | Guarda `0.0` en `itbis`. |
| [233](04_Editar_Productos_Dueno.py#L233) | Guarda `subtotal * 0.18` en `itbis`. |
| [234](04_Editar_Productos_Dueno.py#L234) | Termina aquí la función y devuelve `itbis`. |

<a id="04-editar-productos-dueno-l236"></a>

| Línea | Qué hace |
|---:|---|
| [236](04_Editar_Productos_Dueno.py#L236) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [237](04_Editar_Productos_Dueno.py#L237) | Guarda `0` en `subtotal`. |
| [238](04_Editar_Productos_Dueno.py#L238) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [239](04_Editar_Productos_Dueno.py#L239) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [240](04_Editar_Productos_Dueno.py#L240) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="04-editar-productos-dueno-l242"></a>

| Línea | Qué hace |
|---:|---|
| [242](04_Editar_Productos_Dueno.py#L242) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [243](04_Editar_Productos_Dueno.py#L243) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [245–269](04_Editar_Productos_Dueno.py#L245): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [270–303](04_Editar_Productos_Dueno.py#L270): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [304–345](04_Editar_Productos_Dueno.py#L304): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [346–398](04_Editar_Productos_Dueno.py#L346): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [399–414](04_Editar_Productos_Dueno.py#L399): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [clientes.py, desde la línea 4](../../03_Proyecto_Modular/clientes.py#L4); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#clientes-l4).

<a id="04-editar-productos-dueno-l415"></a>

| Línea | Qué hace |
|---:|---|
| [415](04_Editar_Productos_Dueno.py#L415) | Define `guardarMenuArchivo` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [416](04_Editar_Productos_Dueno.py#L416) | Guarda `abrir_w("menu.txt")` en `archivo`. |
| [417](04_Editar_Productos_Dueno.py#L417) | Toma esta rama si `archivo is None` se cumple. |
| [418](04_Editar_Productos_Dueno.py#L418) | Imprime `"Error al abrir menu.txt"`. |
| [419](04_Editar_Productos_Dueno.py#L419) | Termina aquí la función y devuelve `False`. |
| [420](04_Editar_Productos_Dueno.py#L420) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [421](04_Editar_Productos_Dueno.py#L421) | Ejecuta `archivo.write(f"{nombresPerfumes[i]}\n")` con los valores disponibles en este punto. |
| [422](04_Editar_Productos_Dueno.py#L422) | Ejecuta `archivo.write(f"{preciosPerfumes[i]:.6g}\n")` con los valores disponibles en este punto. |
| [423](04_Editar_Productos_Dueno.py#L423) | Guarda `archivo is not None` en `guardado`. |
| [424](04_Editar_Productos_Dueno.py#L424) | Toma esta rama si `archivo is not None` se cumple. |
| [425](04_Editar_Productos_Dueno.py#L425) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [426](04_Editar_Productos_Dueno.py#L426) | Toma esta rama si `not guardado` se cumple. |
| [427](04_Editar_Productos_Dueno.py#L427) | Imprime `"Error al guardar los productos."`. |
| [428](04_Editar_Productos_Dueno.py#L428) | Termina aquí la función y devuelve `False`. |
| [429](04_Editar_Productos_Dueno.py#L429) | Imprime `"Productos guardados en menu.txt"`. |
| [430](04_Editar_Productos_Dueno.py#L430) | Termina aquí la función y devuelve `True`. |

<a id="04-editar-productos-dueno-l432"></a>

| Línea | Qué hace |
|---:|---|
| [432](04_Editar_Productos_Dueno.py#L432) | Define `administrarProductos` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [433](04_Editar_Productos_Dueno.py#L433) | Las asignaciones actualizan `totalProductos` del módulo y no crean otra variable local. |
| [434](04_Editar_Productos_Dueno.py#L434) | Guarda `0` en `accion`. |
| [435](04_Editar_Productos_Dueno.py#L435) | Guarda `0` en `opcion`. |
| [436](04_Editar_Productos_Dueno.py#L436) | Guarda `0.0` en `precio`. |
| [437](04_Editar_Productos_Dueno.py#L437) | Guarda `""` en `nombre`. |
| [438](04_Editar_Productos_Dueno.py#L438) | Repite el bloque mientras `True` se cumple. |
| [439](04_Editar_Productos_Dueno.py#L439) | Imprime `"\n===== ADMINISTRAR PRODUCTOS ====="`. |
| [440](04_Editar_Productos_Dueno.py#L440) | Imprime `"1. Agregar producto"`. |
| [441](04_Editar_Productos_Dueno.py#L441) | Imprime `"2. Cambiar precio"`. |
| [442](04_Editar_Productos_Dueno.py#L442) | Imprime `"3. Eliminar producto"`. |
| [443](04_Editar_Productos_Dueno.py#L443) | Imprime `"4. Ver productos"`. |
| [444](04_Editar_Productos_Dueno.py#L444) | Imprime `"0. Volver"`. |
| [445](04_Editar_Productos_Dueno.py#L445) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [446](04_Editar_Productos_Dueno.py#L446) | Lee el siguiente dato y lo convierte a número para `accion`. |
| [447](04_Editar_Productos_Dueno.py#L447) | Toma esta rama si `accion == 1` se cumple. |
| [448](04_Editar_Productos_Dueno.py#L448) | Toma esta rama si `totalProductos == MAX_PRODUCTOS` se cumple. |
| [449](04_Editar_Productos_Dueno.py#L449) | Imprime `"Ya hay 20 productos. No se pueden agregar mas."`. |
| [450](04_Editar_Productos_Dueno.py#L450) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [451](04_Editar_Productos_Dueno.py#L451) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [452](04_Editar_Productos_Dueno.py#L452) | Muestra sin cambiar de línea `"Nombre del nuevo perfume: "`. |
| [453](04_Editar_Productos_Dueno.py#L453) | Lee una línea completa para `nombre`. |
| [454](04_Editar_Productos_Dueno.py#L454) | Muestra sin cambiar de línea `"Precio: "`. |
| [455](04_Editar_Productos_Dueno.py#L455) | Lee el siguiente dato y lo convierte a número para `precio`. |
| [456](04_Editar_Productos_Dueno.py#L456) | Toma esta rama si `nombre == "") or (precio <= 0` se cumple. |
| [457](04_Editar_Productos_Dueno.py#L457) | Imprime `"Nombre o precio invalido."`. |
| [458](04_Editar_Productos_Dueno.py#L458) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [459](04_Editar_Productos_Dueno.py#L459) | Guarda `nombre` en `nombresPerfumes[totalProductos]`. |
| [460](04_Editar_Productos_Dueno.py#L460) | Guarda `precio` en `preciosPerfumes[totalProductos]`. |
| [461](04_Editar_Productos_Dueno.py#L461) | Añade al valor anterior de `totalProductos` la expresión `1`. |
| [462](04_Editar_Productos_Dueno.py#L462) | Ejecuta `guardarMenuArchivo()` con los valores disponibles en este punto. |
| [463](04_Editar_Productos_Dueno.py#L463) | Toma esta rama si `accion == 2` se cumple. |
| [464](04_Editar_Productos_Dueno.py#L464) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [465](04_Editar_Productos_Dueno.py#L465) | Muestra sin cambiar de línea `"Numero del perfume para cambiar precio: "`. |
| [466](04_Editar_Productos_Dueno.py#L466) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [467](04_Editar_Productos_Dueno.py#L467) | Toma esta rama si `opcion < 1) or (opcion > totalProductos` se cumple. |
| [468](04_Editar_Productos_Dueno.py#L468) | Imprime `"Producto invalido."`. |
| [469](04_Editar_Productos_Dueno.py#L469) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [470](04_Editar_Productos_Dueno.py#L470) | Muestra sin cambiar de línea `"Nuevo precio: "`. |
| [471](04_Editar_Productos_Dueno.py#L471) | Lee el siguiente dato y lo convierte a número para `precio`. |
| [472](04_Editar_Productos_Dueno.py#L472) | Toma esta rama si `precio <= 0` se cumple. |
| [473](04_Editar_Productos_Dueno.py#L473) | Imprime `"El precio debe ser mayor que cero."`. |
| [474](04_Editar_Productos_Dueno.py#L474) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [475](04_Editar_Productos_Dueno.py#L475) | Guarda `precio` en `1]`. |
| [476](04_Editar_Productos_Dueno.py#L476) | Ejecuta `guardarMenuArchivo()` con los valores disponibles en este punto. |
| [477](04_Editar_Productos_Dueno.py#L477) | Toma esta rama si `accion == 3` se cumple. |
| [478](04_Editar_Productos_Dueno.py#L478) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [479](04_Editar_Productos_Dueno.py#L479) | Toma esta rama si `totalProductos <= 1` se cumple. |
| [480](04_Editar_Productos_Dueno.py#L480) | Imprime `"Debe quedar al menos un producto."`. |
| [481](04_Editar_Productos_Dueno.py#L481) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [482](04_Editar_Productos_Dueno.py#L482) | Muestra sin cambiar de línea `"Numero del perfume para eliminar: "`. |
| [483](04_Editar_Productos_Dueno.py#L483) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [484](04_Editar_Productos_Dueno.py#L484) | Toma esta rama si `opcion < 1) or (opcion > totalProductos` se cumple. |
| [485](04_Editar_Productos_Dueno.py#L485) | Imprime `"Producto invalido."`. |
| [486](04_Editar_Productos_Dueno.py#L486) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [488](04_Editar_Productos_Dueno.py#L488) | Recorre `i in range(opcion - 1, totalProductos - 1)`; el límite final de `range` queda fuera del recorrido. |
| [489](04_Editar_Productos_Dueno.py#L489) | Guarda `nombresPerfumes[i + 1]` en `nombresPerfumes[i]`. |
| [490](04_Editar_Productos_Dueno.py#L490) | Guarda `preciosPerfumes[i + 1]` en `preciosPerfumes[i]`. |
| [491](04_Editar_Productos_Dueno.py#L491) | Resta del valor anterior de `totalProductos` la expresión `1`. |
| [492](04_Editar_Productos_Dueno.py#L492) | Ejecuta `guardarMenuArchivo()` con los valores disponibles en este punto. |
| [493](04_Editar_Productos_Dueno.py#L493) | Toma esta rama si `accion == 4` se cumple. |
| [494](04_Editar_Productos_Dueno.py#L494) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [495](04_Editar_Productos_Dueno.py#L495) | Toma esta rama si `accion != 0` se cumple. |
| [496](04_Editar_Productos_Dueno.py#L496) | Imprime `"Opcion invalida."`. |
| [497](04_Editar_Productos_Dueno.py#L497) | Toma esta rama si `accion == 0` se cumple. |
| [498](04_Editar_Productos_Dueno.py#L498) | Sale del ciclo o de la alternativa actual. |
| [501](04_Editar_Productos_Dueno.py#L501) | Guarda `""` en `pendiente`. |

Líneas [503–509](04_Editar_Productos_Dueno.py#L503): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [510–517](04_Editar_Productos_Dueno.py#L510): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [518–527](04_Editar_Productos_Dueno.py#L518): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="04-editar-productos-dueno-l528"></a>

| Línea | Qué hace |
|---:|---|
| [528](04_Editar_Productos_Dueno.py#L528) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [529](04_Editar_Productos_Dueno.py#L529) | Guarda `leer_caracter()` en `inicial`. |
| [530](04_Editar_Productos_Dueno.py#L530) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [531](04_Editar_Productos_Dueno.py#L531) | Termina aquí la función y devuelve `""`. |
| [532](04_Editar_Productos_Dueno.py#L532) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="04-editar-productos-dueno-l534"></a>

| Línea | Qué hace |
|---:|---|
| [534](04_Editar_Productos_Dueno.py#L534) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [535](04_Editar_Productos_Dueno.py#L535) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="04-editar-productos-dueno-l537"></a>

| Línea | Qué hace |
|---:|---|
| [537](04_Editar_Productos_Dueno.py#L537) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [538](04_Editar_Productos_Dueno.py#L538) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [539](04_Editar_Productos_Dueno.py#L539) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [541–555](04_Editar_Productos_Dueno.py#L541): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="04-editar-productos-dueno-l556"></a>

| Línea | Qué hace |
|---:|---|
| [556](04_Editar_Productos_Dueno.py#L556) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [557](04_Editar_Productos_Dueno.py#L557) | Intenta la operación que puede fallar. |
| [558](04_Editar_Productos_Dueno.py#L558) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [559](04_Editar_Productos_Dueno.py#L559) | Define qué ocurre en la ruta `except OSError`. |
| [560](04_Editar_Productos_Dueno.py#L560) | Termina aquí la función y devuelve `None`. |

<a id="04-editar-productos-dueno-l562"></a>

| Línea | Qué hace |
|---:|---|
| [562](04_Editar_Productos_Dueno.py#L562) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [563](04_Editar_Productos_Dueno.py#L563) | Intenta la operación que puede fallar. |
| [564](04_Editar_Productos_Dueno.py#L564) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [565](04_Editar_Productos_Dueno.py#L565) | Define qué ocurre en la ruta `except OSError`. |
| [566](04_Editar_Productos_Dueno.py#L566) | Termina aquí la función y devuelve `None`. |

<a id="04-editar-productos-dueno-l568"></a>

| Línea | Qué hace |
|---:|---|
| [568](04_Editar_Productos_Dueno.py#L568) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [569](04_Editar_Productos_Dueno.py#L569) | Intenta la operación que puede fallar. |
| [570](04_Editar_Productos_Dueno.py#L570) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [571](04_Editar_Productos_Dueno.py#L571) | Define qué ocurre en la ruta `except OSError`. |
| [572](04_Editar_Productos_Dueno.py#L572) | Termina aquí la función y devuelve `None`. |

<a id="04-editar-productos-dueno-l574"></a>

| Línea | Qué hace |
|---:|---|
| [574](04_Editar_Productos_Dueno.py#L574) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [575](04_Editar_Productos_Dueno.py#L575) | Ejecuta el programa principal y entrega su código de salida al sistema. |
