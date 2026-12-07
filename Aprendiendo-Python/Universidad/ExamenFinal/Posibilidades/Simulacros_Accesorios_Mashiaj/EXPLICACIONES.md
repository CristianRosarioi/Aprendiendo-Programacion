# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [AccMashEtapa6_EditarPedido.py](AccMashEtapa6_EditarPedido.py)

por otros antes de finalizar la venta, sin cerrar el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/AccMashEtapa6_EditarPedido.cpp).

**Prueba:** comparación con C++. Entrada: `no-registrado ↵ prueba ↵ no-registrado ↵ prueba ↵ no-registrado ↵ prueba`.

Líneas [1–11](AccMashEtapa6_EditarPedido.py#L1): `# por otros antes de finalizar la venta, sin cerrar el programa.`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l1).

<a id="accmashetapa6-editarpedido-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](AccMashEtapa6_EditarPedido.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](AccMashEtapa6_EditarPedido.py#L13) | Guarda `0` en `opcion`. |
| [14](AccMashEtapa6_EditarPedido.py#L14) | Guarda `0` en `cantidad`. |
| [16](AccMashEtapa6_EditarPedido.py#L16) | Guarda `""` en `nombreCliente`. |
| [17](AccMashEtapa6_EditarPedido.py#L17) | Guarda `""` en `telefonoCliente`. |
| [19](AccMashEtapa6_EditarPedido.py#L19) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [21](AccMashEtapa6_EditarPedido.py#L21) | Toma esta rama si `not validarUsuario()` se cumple. |
| [22](AccMashEtapa6_EditarPedido.py#L22) | Termina aquí la función y devuelve `0`. |
| [24](AccMashEtapa6_EditarPedido.py#L24) | Toma esta rama si `not cargarMenu()` se cumple. |
| [25](AccMashEtapa6_EditarPedido.py#L25) | Termina aquí la función y devuelve `0`. |
| [26](AccMashEtapa6_EditarPedido.py#L26) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [28](AccMashEtapa6_EditarPedido.py#L28) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [29](AccMashEtapa6_EditarPedido.py#L29) | Imprime `f"Perfil: {perfilActivo}"`. |
| [30](AccMashEtapa6_EditarPedido.py#L30) | Repite el bloque mientras `True` se cumple. |
| [31](AccMashEtapa6_EditarPedido.py#L31) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [32](AccMashEtapa6_EditarPedido.py#L32) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{totalProductos + 1}): "`. |
| [33](AccMashEtapa6_EditarPedido.py#L33) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [35](AccMashEtapa6_EditarPedido.py#L35) | Repite el bloque mientras `opcion < 0) or (opcion > totalProductos + 1` se cumple. |
| [36](AccMashEtapa6_EditarPedido.py#L36) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {totalProductos + 1}: "`. |
| [37](AccMashEtapa6_EditarPedido.py#L37) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [39](AccMashEtapa6_EditarPedido.py#L39) | Toma esta rama si `opcion == totalProductos + 1` se cumple. |
| [40](AccMashEtapa6_EditarPedido.py#L40) | Ejecuta `editarPedido(cantidades)` con los valores disponibles en este punto. |
| [41](AccMashEtapa6_EditarPedido.py#L41) | Toma esta rama si `opcion != 0` se cumple. |
| [42](AccMashEtapa6_EditarPedido.py#L42) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [43](AccMashEtapa6_EditarPedido.py#L43) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [44](AccMashEtapa6_EditarPedido.py#L44) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [45](AccMashEtapa6_EditarPedido.py#L45) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [47](AccMashEtapa6_EditarPedido.py#L47) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [48](AccMashEtapa6_EditarPedido.py#L48) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [49](AccMashEtapa6_EditarPedido.py#L49) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [51](AccMashEtapa6_EditarPedido.py#L51) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [52](AccMashEtapa6_EditarPedido.py#L52) | Imprime `"\nProducto agregado a su pedido."`. |
| [53](AccMashEtapa6_EditarPedido.py#L53) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [54](AccMashEtapa6_EditarPedido.py#L54) | Toma esta rama si `opcion == 0` se cumple. |
| [55](AccMashEtapa6_EditarPedido.py#L55) | Sale del ciclo o de la alternativa actual. |
| [57](AccMashEtapa6_EditarPedido.py#L57) | Guarda `0` en `totalUnidades`. |
| [58](AccMashEtapa6_EditarPedido.py#L58) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [59](AccMashEtapa6_EditarPedido.py#L59) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [60](AccMashEtapa6_EditarPedido.py#L60) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [61](AccMashEtapa6_EditarPedido.py#L61) | Imprime `"\nNo se realizo ninguna compra."`. |
| [62](AccMashEtapa6_EditarPedido.py#L62) | Termina aquí la función y devuelve `0`. |
| [64](AccMashEtapa6_EditarPedido.py#L64) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [65](AccMashEtapa6_EditarPedido.py#L65) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [66](AccMashEtapa6_EditarPedido.py#L66) | Lee una línea completa para `nombreCliente`. |
| [67](AccMashEtapa6_EditarPedido.py#L67) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [68](AccMashEtapa6_EditarPedido.py#L68) | Lee una línea completa para `telefonoCliente`. |
| [70](AccMashEtapa6_EditarPedido.py#L70) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [71](AccMashEtapa6_EditarPedido.py#L71) | Guarda `obtenerFecha()` en `fecha`. |
| [73](AccMashEtapa6_EditarPedido.py#L73) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [75](AccMashEtapa6_EditarPedido.py#L75) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [76](AccMashEtapa6_EditarPedido.py#L76) | Termina aquí la función y devuelve `0`. |
| [78](AccMashEtapa6_EditarPedido.py#L78) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [80](AccMashEtapa6_EditarPedido.py#L80) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [82](AccMashEtapa6_EditarPedido.py#L82) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [83](AccMashEtapa6_EditarPedido.py#L83) | Termina aquí la función y devuelve `0`. |

Líneas [85–135](AccMashEtapa6_EditarPedido.py#L85): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [136–188](AccMashEtapa6_EditarPedido.py#L136): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="accmashetapa6-editarpedido-l189"></a>

| Línea | Qué hace |
|---:|---|
| [189](AccMashEtapa6_EditarPedido.py#L189) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [190](AccMashEtapa6_EditarPedido.py#L190) | Imprime `"==============================================================="`. |
| [191](AccMashEtapa6_EditarPedido.py#L191) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [192](AccMashEtapa6_EditarPedido.py#L192) | Imprime `"                     Tu perfumeria preferida"`. |
| [193](AccMashEtapa6_EditarPedido.py#L193) | Imprime `"==============================================================="`. |

<a id="accmashetapa6-editarpedido-l195"></a>

| Línea | Qué hace |
|---:|---|
| [195](AccMashEtapa6_EditarPedido.py#L195) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [196](AccMashEtapa6_EditarPedido.py#L196) | Imprime `"\n                      MENU DE PERFUMES\n"`. |
| [197](AccMashEtapa6_EditarPedido.py#L197) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [198](AccMashEtapa6_EditarPedido.py#L198) | Imprime `f"\| {"Opcion":<6} \| {"Perfume":<40} \| {"Precio RD$":>10} \|"`. |
| [199](AccMashEtapa6_EditarPedido.py#L199) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [200](AccMashEtapa6_EditarPedido.py#L200) | Recorre `i in range(1, totalProductos + 1)`; el límite final de `range` queda fuera del recorrido. |
| [201](AccMashEtapa6_EditarPedido.py#L201) | Imprime `f"\| {i:<6} \| {obtenerPerfume(i):<40} \| {obtenerPrecio(i):>10.2f} \|"`. |
| [202](AccMashEtapa6_EditarPedido.py#L202) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [203](AccMashEtapa6_EditarPedido.py#L203) | Imprime `f"{totalProductos + 1}. Ver o editar pedido actual"`. |
| [204](AccMashEtapa6_EditarPedido.py#L204) | Imprime `"0. Finalizar compra"`. |

<a id="accmashetapa6-editarpedido-l206"></a>

| Línea | Qué hace |
|---:|---|
| [206](AccMashEtapa6_EditarPedido.py#L206) | Define `editarPedido` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [207](AccMashEtapa6_EditarPedido.py#L207) | Guarda `0` en `producto`. |
| [208](AccMashEtapa6_EditarPedido.py#L208) | Guarda `0` en `accion`. |
| [209](AccMashEtapa6_EditarPedido.py#L209) | Guarda `0` en `nuevaCantidad`. |
| [210](AccMashEtapa6_EditarPedido.py#L210) | Guarda `0` en `nuevoProducto`. |
| [211](AccMashEtapa6_EditarPedido.py#L211) | Guarda `0` en `totalUnidades`. |
| [212](AccMashEtapa6_EditarPedido.py#L212) | Repite el bloque mientras `True` se cumple. |
| [213](AccMashEtapa6_EditarPedido.py#L213) | Guarda `0` en `totalUnidades`. |
| [214](AccMashEtapa6_EditarPedido.py#L214) | Imprime `"\n================ PEDIDO ACTUAL ================"`. |
| [216](AccMashEtapa6_EditarPedido.py#L216) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [217](AccMashEtapa6_EditarPedido.py#L217) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [218](AccMashEtapa6_EditarPedido.py#L218) | Imprime `f"{i + 1}. {obtenerPerfume(i + 1)} \| Cantidad: {cantidades[i]} \| Importe: RD$ {cantidades[i] * obtenerPre…`. |
| [219](AccMashEtapa6_EditarPedido.py#L219) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [220](AccMashEtapa6_EditarPedido.py#L220) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [221](AccMashEtapa6_EditarPedido.py#L221) | Imprime `"No hay productos en el pedido."`. |
| [222](AccMashEtapa6_EditarPedido.py#L222) | Termina aquí la función. |
| [223](AccMashEtapa6_EditarPedido.py#L223) | Muestra sin cambiar de línea `"\nSeleccione el numero del perfume a corregir (0 para volver): "`. |
| [224](AccMashEtapa6_EditarPedido.py#L224) | Lee el siguiente dato y lo convierte a número para `producto`. |
| [226](AccMashEtapa6_EditarPedido.py#L226) | Repite el bloque mientras `(producto < 0) or (producto > totalProductos)) or ((producto != 0) and (cantidades[producto - 1] == 0)` se cumple. |
| [227](AccMashEtapa6_EditarPedido.py#L227) | Muestra sin cambiar de línea `"Opcion invalida. Seleccione un perfume del pedido: "`. |
| [228](AccMashEtapa6_EditarPedido.py#L228) | Lee el siguiente dato y lo convierte a número para `producto`. |
| [229](AccMashEtapa6_EditarPedido.py#L229) | Toma esta rama si `producto != 0` se cumple. |
| [230](AccMashEtapa6_EditarPedido.py#L230) | Imprime `"\n1. Cambiar cantidad"`. |
| [231](AccMashEtapa6_EditarPedido.py#L231) | Imprime `"2. Quitar perfume del pedido"`. |
| [232](AccMashEtapa6_EditarPedido.py#L232) | Imprime `"3. Cambiar por otro perfume"`. |
| [233](AccMashEtapa6_EditarPedido.py#L233) | Imprime `"0. Volver al pedido"`. |
| [234](AccMashEtapa6_EditarPedido.py#L234) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [235](AccMashEtapa6_EditarPedido.py#L235) | Lee el siguiente dato y lo convierte a número para `accion`. |
| [236](AccMashEtapa6_EditarPedido.py#L236) | Repite el bloque mientras `accion < 0) or (accion > 3` se cumple. |
| [237](AccMashEtapa6_EditarPedido.py#L237) | Muestra sin cambiar de línea `"Opcion invalida. Seleccione del 0 al 3: "`. |
| [238](AccMashEtapa6_EditarPedido.py#L238) | Lee el siguiente dato y lo convierte a número para `accion`. |
| [239](AccMashEtapa6_EditarPedido.py#L239) | Toma esta rama si `accion == 1` se cumple. |
| [240](AccMashEtapa6_EditarPedido.py#L240) | Muestra sin cambiar de línea `"Introduzca la nueva cantidad (0 para quitarlo): "`. |
| [241](AccMashEtapa6_EditarPedido.py#L241) | Lee el siguiente dato y lo convierte a número para `nuevaCantidad`. |
| [242](AccMashEtapa6_EditarPedido.py#L242) | Repite el bloque mientras `nuevaCantidad < 0` se cumple. |
| [243](AccMashEtapa6_EditarPedido.py#L243) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca 0 o mas: "`. |
| [244](AccMashEtapa6_EditarPedido.py#L244) | Lee el siguiente dato y lo convierte a número para `nuevaCantidad`. |
| [246](AccMashEtapa6_EditarPedido.py#L246) | Guarda `nuevaCantidad` en `1]`. |
| [247](AccMashEtapa6_EditarPedido.py#L247) | Imprime `"Cantidad actualizada."`. |
| [248](AccMashEtapa6_EditarPedido.py#L248) | Toma esta rama si `accion == 2` se cumple. |
| [250](AccMashEtapa6_EditarPedido.py#L250) | Guarda `0` en `1]`. |
| [251](AccMashEtapa6_EditarPedido.py#L251) | Imprime `"Perfume quitado del pedido."`. |
| [252](AccMashEtapa6_EditarPedido.py#L252) | Toma esta rama si `accion == 3` se cumple. |
| [253](AccMashEtapa6_EditarPedido.py#L253) | Imprime `"\nSeleccione el perfume correcto:"`. |
| [254](AccMashEtapa6_EditarPedido.py#L254) | Recorre `i in range(1, totalProductos + 1)`; el límite final de `range` queda fuera del recorrido. |
| [255](AccMashEtapa6_EditarPedido.py#L255) | Imprime `f"{i}. {obtenerPerfume(i)} \| RD$ {obtenerPrecio(i):.2f}"`. |
| [256](AccMashEtapa6_EditarPedido.py#L256) | Muestra sin cambiar de línea `"Nuevo perfume: "`. |
| [257](AccMashEtapa6_EditarPedido.py#L257) | Lee el siguiente dato y lo convierte a número para `nuevoProducto`. |
| [258](AccMashEtapa6_EditarPedido.py#L258) | Repite el bloque mientras `(nuevoProducto < 1) or (nuevoProducto > totalProductos)) or (nuevoProducto == producto` se cumple. |
| [259](AccMashEtapa6_EditarPedido.py#L259) | Muestra sin cambiar de línea `"Seleccione otro perfume valido: "`. |
| [260](AccMashEtapa6_EditarPedido.py#L260) | Lee el siguiente dato y lo convierte a número para `nuevoProducto`. |
| [262](AccMashEtapa6_EditarPedido.py#L262) | Añade al valor anterior de `1]` la expresión `cantidades[producto - 1]`. |
| [263](AccMashEtapa6_EditarPedido.py#L263) | Guarda `0` en `1]`. |
| [264](AccMashEtapa6_EditarPedido.py#L264) | Imprime `"Perfume cambiado correctamente."`. |
| [265](AccMashEtapa6_EditarPedido.py#L265) | Toma esta rama si `producto == 0` se cumple. |
| [266](AccMashEtapa6_EditarPedido.py#L266) | Sale del ciclo o de la alternativa actual. |

<a id="accmashetapa6-editarpedido-l268"></a>

| Línea | Qué hace |
|---:|---|
| [268](AccMashEtapa6_EditarPedido.py#L268) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [269](AccMashEtapa6_EditarPedido.py#L269) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [270](AccMashEtapa6_EditarPedido.py#L270) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [271](AccMashEtapa6_EditarPedido.py#L271) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="accmashetapa6-editarpedido-l273"></a>

| Línea | Qué hace |
|---:|---|
| [273](AccMashEtapa6_EditarPedido.py#L273) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [274](AccMashEtapa6_EditarPedido.py#L274) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [275](AccMashEtapa6_EditarPedido.py#L275) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [276](AccMashEtapa6_EditarPedido.py#L276) | Termina aquí la función y devuelve `0`. |

<a id="accmashetapa6-editarpedido-l278"></a>

| Línea | Qué hace |
|---:|---|
| [278](AccMashEtapa6_EditarPedido.py#L278) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [279](AccMashEtapa6_EditarPedido.py#L279) | Guarda `0.0` en `itbis`. |
| [280](AccMashEtapa6_EditarPedido.py#L280) | Guarda `subtotal * 0.18` en `itbis`. |
| [281](AccMashEtapa6_EditarPedido.py#L281) | Termina aquí la función y devuelve `itbis`. |

<a id="accmashetapa6-editarpedido-l283"></a>

| Línea | Qué hace |
|---:|---|
| [283](AccMashEtapa6_EditarPedido.py#L283) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [284](AccMashEtapa6_EditarPedido.py#L284) | Guarda `0` en `subtotal`. |
| [285](AccMashEtapa6_EditarPedido.py#L285) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [286](AccMashEtapa6_EditarPedido.py#L286) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [287](AccMashEtapa6_EditarPedido.py#L287) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="accmashetapa6-editarpedido-l289"></a>

| Línea | Qué hace |
|---:|---|
| [289](AccMashEtapa6_EditarPedido.py#L289) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [290](AccMashEtapa6_EditarPedido.py#L290) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [292–316](AccMashEtapa6_EditarPedido.py#L292): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [317–350](AccMashEtapa6_EditarPedido.py#L317): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [351–392](AccMashEtapa6_EditarPedido.py#L351): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [393–445](AccMashEtapa6_EditarPedido.py#L393): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [446–464](AccMashEtapa6_EditarPedido.py#L446): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 380](../../AccMashEtapa6.py#L380); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l380).

Líneas [465–471](AccMashEtapa6_EditarPedido.py#L465): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [472–479](AccMashEtapa6_EditarPedido.py#L472): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [480–489](AccMashEtapa6_EditarPedido.py#L480): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="accmashetapa6-editarpedido-l490"></a>

| Línea | Qué hace |
|---:|---|
| [490](AccMashEtapa6_EditarPedido.py#L490) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [491](AccMashEtapa6_EditarPedido.py#L491) | Guarda `leer_caracter()` en `inicial`. |
| [492](AccMashEtapa6_EditarPedido.py#L492) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [493](AccMashEtapa6_EditarPedido.py#L493) | Termina aquí la función y devuelve `""`. |
| [494](AccMashEtapa6_EditarPedido.py#L494) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="accmashetapa6-editarpedido-l496"></a>

| Línea | Qué hace |
|---:|---|
| [496](AccMashEtapa6_EditarPedido.py#L496) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [497](AccMashEtapa6_EditarPedido.py#L497) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="accmashetapa6-editarpedido-l499"></a>

| Línea | Qué hace |
|---:|---|
| [499](AccMashEtapa6_EditarPedido.py#L499) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [500](AccMashEtapa6_EditarPedido.py#L500) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [501](AccMashEtapa6_EditarPedido.py#L501) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [503–517](AccMashEtapa6_EditarPedido.py#L503): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="accmashetapa6-editarpedido-l518"></a>

| Línea | Qué hace |
|---:|---|
| [518](AccMashEtapa6_EditarPedido.py#L518) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [519](AccMashEtapa6_EditarPedido.py#L519) | Intenta la operación que puede fallar. |
| [520](AccMashEtapa6_EditarPedido.py#L520) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [521](AccMashEtapa6_EditarPedido.py#L521) | Define qué ocurre en la ruta `except OSError`. |
| [522](AccMashEtapa6_EditarPedido.py#L522) | Termina aquí la función y devuelve `None`. |

<a id="accmashetapa6-editarpedido-l524"></a>

| Línea | Qué hace |
|---:|---|
| [524](AccMashEtapa6_EditarPedido.py#L524) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [525](AccMashEtapa6_EditarPedido.py#L525) | Intenta la operación que puede fallar. |
| [526](AccMashEtapa6_EditarPedido.py#L526) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [527](AccMashEtapa6_EditarPedido.py#L527) | Define qué ocurre en la ruta `except OSError`. |
| [528](AccMashEtapa6_EditarPedido.py#L528) | Termina aquí la función y devuelve `None`. |

<a id="accmashetapa6-editarpedido-l530"></a>

| Línea | Qué hace |
|---:|---|
| [530](AccMashEtapa6_EditarPedido.py#L530) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [531](AccMashEtapa6_EditarPedido.py#L531) | Intenta la operación que puede fallar. |
| [532](AccMashEtapa6_EditarPedido.py#L532) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [533](AccMashEtapa6_EditarPedido.py#L533) | Define qué ocurre en la ruta `except OSError`. |
| [534](AccMashEtapa6_EditarPedido.py#L534) | Termina aquí la función y devuelve `None`. |

<a id="accmashetapa6-editarpedido-l536"></a>

| Línea | Qué hace |
|---:|---|
| [536](AccMashEtapa6_EditarPedido.py#L536) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [537](AccMashEtapa6_EditarPedido.py#L537) | Ejecuta el programa principal y entrega su código de salida al sistema. |
