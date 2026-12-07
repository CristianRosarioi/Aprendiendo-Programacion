# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [18_Buscar_Productos_Nombre.py](18_Buscar_Productos_Nombre.py)

SIMULACRO 18 - BUSQUEDA DE PERFUMES. CAMBIO PRINCIPAL: Antes de vender permite buscar productos por nombre completo o parcial. Basado en Accesorios Mashiaj - Etapa 6.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/18_Buscar_Productos_Nombre/18_Buscar_Productos_Nombre.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 1 ↵ lAv ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000`.

Líneas [1–11](18_Buscar_Productos_Nombre.py#L1): `# SIMULACRO 18 - BUSQUEDA DE PERFUMES. CAMBIO PRINCIPAL: Antes de vender permite buscar productos por nombre completo o parcial. Basado en Accesorios Mashiaj - Etapa 6.`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../../../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="18-buscar-productos-nombre-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](18_Buscar_Productos_Nombre.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](18_Buscar_Productos_Nombre.py#L13) | Guarda `True` en `lecturaCorrecta`. |
| [14](18_Buscar_Productos_Nombre.py#L14) | Guarda `0` en `opcion`. |
| [15](18_Buscar_Productos_Nombre.py#L15) | Guarda `0` en `cantidad`. |
| [17](18_Buscar_Productos_Nombre.py#L17) | Guarda `""` en `nombreCliente`. |
| [18](18_Buscar_Productos_Nombre.py#L18) | Guarda `""` en `telefonoCliente`. |
| [20](18_Buscar_Productos_Nombre.py#L20) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [22](18_Buscar_Productos_Nombre.py#L22) | Toma esta rama si `not validarUsuario()` se cumple. |
| [23](18_Buscar_Productos_Nombre.py#L23) | Termina aquí la función y devuelve `0`. |
| [25](18_Buscar_Productos_Nombre.py#L25) | Toma esta rama si `not cargarMenu()` se cumple. |
| [26](18_Buscar_Productos_Nombre.py#L26) | Termina aquí la función y devuelve `0`. |
| [27](18_Buscar_Productos_Nombre.py#L27) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [29](18_Buscar_Productos_Nombre.py#L29) | Guarda `0` en `buscar`. |
| [30](18_Buscar_Productos_Nombre.py#L30) | Muestra sin cambiar de línea `"\nDesea buscar productos antes de vender? (1=Si, 2=No): "`. |
| [31](18_Buscar_Productos_Nombre.py#L31) | Guarda `True` en `lecturaCorrecta`. |
| [32](18_Buscar_Productos_Nombre.py#L32) | Intenta la operación que puede fallar. |
| [33](18_Buscar_Productos_Nombre.py#L33) | Lee el siguiente dato y lo convierte a número para `buscar`. |
| [34](18_Buscar_Productos_Nombre.py#L34) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [35](18_Buscar_Productos_Nombre.py#L35) | Guarda `False` en `lecturaCorrecta`. |
| [36](18_Buscar_Productos_Nombre.py#L36) | Repite el bloque mientras `not lecturaCorrecta) or ((buscar != 1) and (buscar != 2)` se cumple. |
| [37](18_Buscar_Productos_Nombre.py#L37) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [38](18_Buscar_Productos_Nombre.py#L38) | Muestra sin cambiar de línea `"Introduzca 1 o 2: "`. |
| [39](18_Buscar_Productos_Nombre.py#L39) | Guarda `True` en `lecturaCorrecta`. |
| [40](18_Buscar_Productos_Nombre.py#L40) | Intenta la operación que puede fallar. |
| [41](18_Buscar_Productos_Nombre.py#L41) | Lee el siguiente dato y lo convierte a número para `buscar`. |
| [42](18_Buscar_Productos_Nombre.py#L42) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [43](18_Buscar_Productos_Nombre.py#L43) | Guarda `False` en `lecturaCorrecta`. |
| [44](18_Buscar_Productos_Nombre.py#L44) | Toma esta rama si `buscar == 1` se cumple. |
| [45](18_Buscar_Productos_Nombre.py#L45) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [46](18_Buscar_Productos_Nombre.py#L46) | Ejecuta `buscarPerfumes()` con los valores disponibles en este punto. |
| [48](18_Buscar_Productos_Nombre.py#L48) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [49](18_Buscar_Productos_Nombre.py#L49) | Imprime `f"Perfil: {perfilActivo}"`. |
| [50](18_Buscar_Productos_Nombre.py#L50) | Repite el bloque mientras `True` se cumple. |
| [51](18_Buscar_Productos_Nombre.py#L51) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [52](18_Buscar_Productos_Nombre.py#L52) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [53](18_Buscar_Productos_Nombre.py#L53) | Guarda `True` en `lecturaCorrecta`. |
| [54](18_Buscar_Productos_Nombre.py#L54) | Intenta la operación que puede fallar. |
| [55](18_Buscar_Productos_Nombre.py#L55) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [56](18_Buscar_Productos_Nombre.py#L56) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [57](18_Buscar_Productos_Nombre.py#L57) | Guarda `False` en `lecturaCorrecta`. |
| [59](18_Buscar_Productos_Nombre.py#L59) | Repite el bloque mientras `opcion < 0) or (opcion > totalProductos` se cumple. |
| [60](18_Buscar_Productos_Nombre.py#L60) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [61](18_Buscar_Productos_Nombre.py#L61) | Guarda `True` en `lecturaCorrecta`. |
| [62](18_Buscar_Productos_Nombre.py#L62) | Intenta la operación que puede fallar. |
| [63](18_Buscar_Productos_Nombre.py#L63) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [64](18_Buscar_Productos_Nombre.py#L64) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [65](18_Buscar_Productos_Nombre.py#L65) | Guarda `False` en `lecturaCorrecta`. |
| [66](18_Buscar_Productos_Nombre.py#L66) | Toma esta rama si `opcion != 0` se cumple. |
| [67](18_Buscar_Productos_Nombre.py#L67) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [68](18_Buscar_Productos_Nombre.py#L68) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [69](18_Buscar_Productos_Nombre.py#L69) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [70](18_Buscar_Productos_Nombre.py#L70) | Guarda `True` en `lecturaCorrecta`. |
| [71](18_Buscar_Productos_Nombre.py#L71) | Intenta la operación que puede fallar. |
| [72](18_Buscar_Productos_Nombre.py#L72) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [73](18_Buscar_Productos_Nombre.py#L73) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [74](18_Buscar_Productos_Nombre.py#L74) | Guarda `False` en `lecturaCorrecta`. |
| [76](18_Buscar_Productos_Nombre.py#L76) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [77](18_Buscar_Productos_Nombre.py#L77) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [78](18_Buscar_Productos_Nombre.py#L78) | Guarda `True` en `lecturaCorrecta`. |
| [79](18_Buscar_Productos_Nombre.py#L79) | Intenta la operación que puede fallar. |
| [80](18_Buscar_Productos_Nombre.py#L80) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [81](18_Buscar_Productos_Nombre.py#L81) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [82](18_Buscar_Productos_Nombre.py#L82) | Guarda `False` en `lecturaCorrecta`. |
| [84](18_Buscar_Productos_Nombre.py#L84) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [85](18_Buscar_Productos_Nombre.py#L85) | Imprime `"\nProducto agregado a su pedido."`. |
| [86](18_Buscar_Productos_Nombre.py#L86) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [87](18_Buscar_Productos_Nombre.py#L87) | Toma esta rama si `opcion == 0` se cumple. |
| [88](18_Buscar_Productos_Nombre.py#L88) | Sale del ciclo o de la alternativa actual. |
| [90](18_Buscar_Productos_Nombre.py#L90) | Guarda `0` en `totalUnidades`. |
| [91](18_Buscar_Productos_Nombre.py#L91) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [92](18_Buscar_Productos_Nombre.py#L92) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [93](18_Buscar_Productos_Nombre.py#L93) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [94](18_Buscar_Productos_Nombre.py#L94) | Imprime `"\nNo se realizo ninguna compra."`. |
| [95](18_Buscar_Productos_Nombre.py#L95) | Termina aquí la función y devuelve `0`. |
| [97](18_Buscar_Productos_Nombre.py#L97) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [98](18_Buscar_Productos_Nombre.py#L98) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [99](18_Buscar_Productos_Nombre.py#L99) | Lee una línea completa para `nombreCliente`. |
| [100](18_Buscar_Productos_Nombre.py#L100) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [101](18_Buscar_Productos_Nombre.py#L101) | Lee una línea completa para `telefonoCliente`. |
| [103](18_Buscar_Productos_Nombre.py#L103) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [104](18_Buscar_Productos_Nombre.py#L104) | Guarda `obtenerFecha()` en `fecha`. |
| [106](18_Buscar_Productos_Nombre.py#L106) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [108](18_Buscar_Productos_Nombre.py#L108) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [109](18_Buscar_Productos_Nombre.py#L109) | Termina aquí la función y devuelve `0`. |
| [111](18_Buscar_Productos_Nombre.py#L111) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [113](18_Buscar_Productos_Nombre.py#L113) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [115](18_Buscar_Productos_Nombre.py#L115) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [116](18_Buscar_Productos_Nombre.py#L116) | Termina aquí la función y devuelve `0`. |

Líneas [118–168](18_Buscar_Productos_Nombre.py#L118): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../../../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [169–221](18_Buscar_Productos_Nombre.py#L169): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="18-buscar-productos-nombre-l222"></a>

| Línea | Qué hace |
|---:|---|
| [222](18_Buscar_Productos_Nombre.py#L222) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [223](18_Buscar_Productos_Nombre.py#L223) | Imprime `"==============================================================="`. |
| [224](18_Buscar_Productos_Nombre.py#L224) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [225](18_Buscar_Productos_Nombre.py#L225) | Imprime `"                     Tu perfumeria preferida"`. |
| [226](18_Buscar_Productos_Nombre.py#L226) | Imprime `"==============================================================="`. |

Líneas [228–237](18_Buscar_Productos_Nombre.py#L228): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="18-buscar-productos-nombre-l238"></a>

| Línea | Qué hace |
|---:|---|
| [238](18_Buscar_Productos_Nombre.py#L238) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [239](18_Buscar_Productos_Nombre.py#L239) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [240](18_Buscar_Productos_Nombre.py#L240) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [241](18_Buscar_Productos_Nombre.py#L241) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="18-buscar-productos-nombre-l243"></a>

| Línea | Qué hace |
|---:|---|
| [243](18_Buscar_Productos_Nombre.py#L243) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [244](18_Buscar_Productos_Nombre.py#L244) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [245](18_Buscar_Productos_Nombre.py#L245) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [246](18_Buscar_Productos_Nombre.py#L246) | Termina aquí la función y devuelve `0`. |

<a id="18-buscar-productos-nombre-l248"></a>

| Línea | Qué hace |
|---:|---|
| [248](18_Buscar_Productos_Nombre.py#L248) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [249](18_Buscar_Productos_Nombre.py#L249) | Guarda `0.0` en `itbis`. |
| [250](18_Buscar_Productos_Nombre.py#L250) | Guarda `subtotal * 0.18` en `itbis`. |
| [251](18_Buscar_Productos_Nombre.py#L251) | Termina aquí la función y devuelve `itbis`. |

<a id="18-buscar-productos-nombre-l253"></a>

| Línea | Qué hace |
|---:|---|
| [253](18_Buscar_Productos_Nombre.py#L253) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [254](18_Buscar_Productos_Nombre.py#L254) | Guarda `0` en `subtotal`. |
| [255](18_Buscar_Productos_Nombre.py#L255) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [256](18_Buscar_Productos_Nombre.py#L256) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [257](18_Buscar_Productos_Nombre.py#L257) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="18-buscar-productos-nombre-l259"></a>

| Línea | Qué hace |
|---:|---|
| [259](18_Buscar_Productos_Nombre.py#L259) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [260](18_Buscar_Productos_Nombre.py#L260) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [262–286](18_Buscar_Productos_Nombre.py#L262): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [287–320](18_Buscar_Productos_Nombre.py#L287): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [321–362](18_Buscar_Productos_Nombre.py#L321): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [363–415](18_Buscar_Productos_Nombre.py#L363): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [416–431](18_Buscar_Productos_Nombre.py#L416): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [clientes.py, desde la línea 4](../../../Posibilidades/03_Proyecto_Modular/clientes.py#L4); [leer la explicación línea por línea](../../../Posibilidades/03_Proyecto_Modular/EXPLICACIONES.md#clientes-l4).

<a id="18-buscar-productos-nombre-l432"></a>

| Línea | Qué hace |
|---:|---|
| [432](18_Buscar_Productos_Nombre.py#L432) | Define `convertirMinusculas` con los parámetros `texto`. El cuerpo se ejecuta al invocarla. |
| [433](18_Buscar_Productos_Nombre.py#L433) | Recorre `i in range(0, int(len(texto)))`; el límite final de `range` queda fuera del recorrido. |
| [434](18_Buscar_Productos_Nombre.py#L434) | Guarda `texto[:i] + texto[i].lower() + texto[i + 1:]` en `texto`. |
| [435](18_Buscar_Productos_Nombre.py#L435) | Termina aquí la función y devuelve `texto`. |

<a id="18-buscar-productos-nombre-l437"></a>

| Línea | Qué hace |
|---:|---|
| [437](18_Buscar_Productos_Nombre.py#L437) | Define `buscarPerfumes` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [438](18_Buscar_Productos_Nombre.py#L438) | Guarda `""` en `buscado`. |
| [439](18_Buscar_Productos_Nombre.py#L439) | Guarda `0` en `encontrados`. |
| [440](18_Buscar_Productos_Nombre.py#L440) | Muestra sin cambiar de línea `"\nEscriba el nombre o una parte del perfume: "`. |
| [441](18_Buscar_Productos_Nombre.py#L441) | Lee una línea completa para `buscado`. |
| [442](18_Buscar_Productos_Nombre.py#L442) | Toma esta rama si `buscado == ""` se cumple. |
| [443](18_Buscar_Productos_Nombre.py#L443) | Imprime `"Debe escribir algun texto."`. |
| [444](18_Buscar_Productos_Nombre.py#L444) | Termina aquí la función. |
| [445](18_Buscar_Productos_Nombre.py#L445) | Guarda `convertirMinusculas(buscado)` en `buscado`. |
| [446](18_Buscar_Productos_Nombre.py#L446) | Imprime `"\nRESULTADOS:"`. |
| [447](18_Buscar_Productos_Nombre.py#L447) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [448](18_Buscar_Productos_Nombre.py#L448) | Guarda `convertirMinusculas(nombresPerfumes[i])` en `nombre`. |
| [449](18_Buscar_Productos_Nombre.py#L449) | Toma esta rama si `nombre.find(buscado) != -1` se cumple. |
| [450](18_Buscar_Productos_Nombre.py#L450) | Imprime `f"{i + 1}. {nombresPerfumes[i]} - RD$ {preciosPerfumes[i]:.2f}"`. |
| [451](18_Buscar_Productos_Nombre.py#L451) | Añade al valor anterior de `encontrados` la expresión `1`. |
| [452](18_Buscar_Productos_Nombre.py#L452) | Toma esta rama si `encontrados == 0` se cumple. |
| [453](18_Buscar_Productos_Nombre.py#L453) | Imprime `"No se encontraron perfumes."`. |
| [454](18_Buscar_Productos_Nombre.py#L454) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [455](18_Buscar_Productos_Nombre.py#L455) | Imprime `f"Coincidencias encontradas: {encontrados}"`. |
| [458](18_Buscar_Productos_Nombre.py#L458) | Guarda `""` en `pendiente`. |

Líneas [460–466](18_Buscar_Productos_Nombre.py#L460): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [467–474](18_Buscar_Productos_Nombre.py#L467): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [475–484](18_Buscar_Productos_Nombre.py#L475): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="18-buscar-productos-nombre-l485"></a>

| Línea | Qué hace |
|---:|---|
| [485](18_Buscar_Productos_Nombre.py#L485) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [486](18_Buscar_Productos_Nombre.py#L486) | Guarda `leer_caracter()` en `inicial`. |
| [487](18_Buscar_Productos_Nombre.py#L487) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [488](18_Buscar_Productos_Nombre.py#L488) | Termina aquí la función y devuelve `""`. |
| [489](18_Buscar_Productos_Nombre.py#L489) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="18-buscar-productos-nombre-l491"></a>

| Línea | Qué hace |
|---:|---|
| [491](18_Buscar_Productos_Nombre.py#L491) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [492](18_Buscar_Productos_Nombre.py#L492) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="18-buscar-productos-nombre-l494"></a>

| Línea | Qué hace |
|---:|---|
| [494](18_Buscar_Productos_Nombre.py#L494) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [495](18_Buscar_Productos_Nombre.py#L495) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [496](18_Buscar_Productos_Nombre.py#L496) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [498–512](18_Buscar_Productos_Nombre.py#L498): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="18-buscar-productos-nombre-l513"></a>

| Línea | Qué hace |
|---:|---|
| [513](18_Buscar_Productos_Nombre.py#L513) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [514](18_Buscar_Productos_Nombre.py#L514) | Intenta la operación que puede fallar. |
| [515](18_Buscar_Productos_Nombre.py#L515) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [516](18_Buscar_Productos_Nombre.py#L516) | Define qué ocurre en la ruta `except OSError`. |
| [517](18_Buscar_Productos_Nombre.py#L517) | Termina aquí la función y devuelve `None`. |

<a id="18-buscar-productos-nombre-l519"></a>

| Línea | Qué hace |
|---:|---|
| [519](18_Buscar_Productos_Nombre.py#L519) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [520](18_Buscar_Productos_Nombre.py#L520) | Intenta la operación que puede fallar. |
| [521](18_Buscar_Productos_Nombre.py#L521) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [522](18_Buscar_Productos_Nombre.py#L522) | Define qué ocurre en la ruta `except OSError`. |
| [523](18_Buscar_Productos_Nombre.py#L523) | Termina aquí la función y devuelve `None`. |

<a id="18-buscar-productos-nombre-l525"></a>

| Línea | Qué hace |
|---:|---|
| [525](18_Buscar_Productos_Nombre.py#L525) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [526](18_Buscar_Productos_Nombre.py#L526) | Intenta la operación que puede fallar. |
| [527](18_Buscar_Productos_Nombre.py#L527) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [528](18_Buscar_Productos_Nombre.py#L528) | Define qué ocurre en la ruta `except OSError`. |
| [529](18_Buscar_Productos_Nombre.py#L529) | Termina aquí la función y devuelve `None`. |

<a id="18-buscar-productos-nombre-l531"></a>

| Línea | Qué hace |
|---:|---|
| [531](18_Buscar_Productos_Nombre.py#L531) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [532](18_Buscar_Productos_Nombre.py#L532) | Ejecuta el programa principal y entrega su código de salida al sistema. |
