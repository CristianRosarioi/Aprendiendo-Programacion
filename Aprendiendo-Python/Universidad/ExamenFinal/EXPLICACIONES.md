# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [AccMashEtapa6.py](AccMashEtapa6.py)

Sigue validarUsuario, cargarMenu, mostrarNegocio, mostrarMenu, obtenerPerfume en el programa y observa la salida «Usuario».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/AccMashEtapa6.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 3 1 0 2 0 ↵ Ana Ruiz ↵ 000`.

<a id="accmashetapa6-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](AccMashEtapa6.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](AccMashEtapa6.py#L3) | Carga `import datetime` para usar sus funciones o tipos en este archivo. |
| [5](AccMashEtapa6.py#L5) | Guarda `20` en `MAX_PRODUCTOS`. |
| [6](AccMashEtapa6.py#L6) | Guarda `[""] * MAX_PRODUCTOS` en `nombresPerfumes`. |
| [7](AccMashEtapa6.py#L7) | Guarda `[0.0] * MAX_PRODUCTOS` en `preciosPerfumes`. |
| [8](AccMashEtapa6.py#L8) | Guarda `0` en `totalProductos`. |
| [9](AccMashEtapa6.py#L9) | Guarda `""` en `usuarioActivo`. |
| [10](AccMashEtapa6.py#L10) | Guarda `""` en `perfilActivo`. |

<a id="accmashetapa6-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](AccMashEtapa6.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](AccMashEtapa6.py#L13) | Guarda `0` en `opcion`. |
| [14](AccMashEtapa6.py#L14) | Guarda `0` en `cantidad`. |
| [16](AccMashEtapa6.py#L16) | Guarda `""` en `nombreCliente`. |
| [17](AccMashEtapa6.py#L17) | Guarda `""` en `telefonoCliente`. |
| [19](AccMashEtapa6.py#L19) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [21](AccMashEtapa6.py#L21) | Toma esta rama si `not validarUsuario()` se cumple. |
| [22](AccMashEtapa6.py#L22) | Termina aquí la función y devuelve `0`. |
| [24](AccMashEtapa6.py#L24) | Toma esta rama si `not cargarMenu()` se cumple. |
| [25](AccMashEtapa6.py#L25) | Termina aquí la función y devuelve `0`. |
| [26](AccMashEtapa6.py#L26) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [28](AccMashEtapa6.py#L28) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [29](AccMashEtapa6.py#L29) | Imprime `f"Perfil: {perfilActivo}"`. |
| [30](AccMashEtapa6.py#L30) | Repite el bloque mientras `True` se cumple. |
| [31](AccMashEtapa6.py#L31) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [32](AccMashEtapa6.py#L32) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [33](AccMashEtapa6.py#L33) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [35](AccMashEtapa6.py#L35) | Repite el bloque mientras `opcion < 0) or (opcion > totalProductos` se cumple. |
| [36](AccMashEtapa6.py#L36) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [37](AccMashEtapa6.py#L37) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [38](AccMashEtapa6.py#L38) | Toma esta rama si `opcion != 0` se cumple. |
| [39](AccMashEtapa6.py#L39) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [40](AccMashEtapa6.py#L40) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [41](AccMashEtapa6.py#L41) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [42](AccMashEtapa6.py#L42) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [44](AccMashEtapa6.py#L44) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [45](AccMashEtapa6.py#L45) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [46](AccMashEtapa6.py#L46) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [48](AccMashEtapa6.py#L48) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [49](AccMashEtapa6.py#L49) | Imprime `"\nProducto agregado a su pedido."`. |
| [50](AccMashEtapa6.py#L50) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [51](AccMashEtapa6.py#L51) | Toma esta rama si `opcion == 0` se cumple. |
| [52](AccMashEtapa6.py#L52) | Sale del ciclo o de la alternativa actual. |
| [54](AccMashEtapa6.py#L54) | Guarda `0` en `totalUnidades`. |
| [55](AccMashEtapa6.py#L55) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [56](AccMashEtapa6.py#L56) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [57](AccMashEtapa6.py#L57) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [58](AccMashEtapa6.py#L58) | Imprime `"\nNo se realizo ninguna compra."`. |
| [59](AccMashEtapa6.py#L59) | Termina aquí la función y devuelve `0`. |
| [61](AccMashEtapa6.py#L61) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [62](AccMashEtapa6.py#L62) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [63](AccMashEtapa6.py#L63) | Lee una línea completa para `nombreCliente`. |
| [64](AccMashEtapa6.py#L64) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [65](AccMashEtapa6.py#L65) | Lee una línea completa para `telefonoCliente`. |
| [67](AccMashEtapa6.py#L67) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [68](AccMashEtapa6.py#L68) | Guarda `obtenerFecha()` en `fecha`. |
| [70](AccMashEtapa6.py#L70) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [72](AccMashEtapa6.py#L72) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [73](AccMashEtapa6.py#L73) | Termina aquí la función y devuelve `0`. |
| [75](AccMashEtapa6.py#L75) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [77](AccMashEtapa6.py#L77) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [79](AccMashEtapa6.py#L79) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [80](AccMashEtapa6.py#L80) | Termina aquí la función y devuelve `0`. |

<a id="accmashetapa6-l82"></a>

| Línea | Qué hace |
|---:|---|
| [82](AccMashEtapa6.py#L82) | Define `validarUsuario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [83](AccMashEtapa6.py#L83) | Las asignaciones actualizan `perfilActivo, usuarioActivo` del módulo y no crean otra variable local. |
| [84](AccMashEtapa6.py#L84) | Guarda `""` en `Usuario`. |
| [85](AccMashEtapa6.py#L85) | Guarda `""` en `Clave`. |
| [86](AccMashEtapa6.py#L86) | Guarda `""` en `usuarioGuardado`. |
| [87](AccMashEtapa6.py#L87) | Guarda `""` en `claveGuardada`. |
| [88](AccMashEtapa6.py#L88) | Guarda `""` en `perfilGuardado`. |
| [89](AccMashEtapa6.py#L89) | Muestra sin cambiar de línea `"\nIntroduzca su Usuario: "`. |
| [90](AccMashEtapa6.py#L90) | Lee una línea completa para `Usuario`. |
| [91](AccMashEtapa6.py#L91) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [92](AccMashEtapa6.py#L92) | Lee una línea completa para `Clave`. |
| [94](AccMashEtapa6.py#L94) | Guarda `abrir_r("usuarios.txt")` en `archivo`. |
| [95](AccMashEtapa6.py#L95) | Toma esta rama si `archivo is None` se cumple. |
| [96](AccMashEtapa6.py#L96) | Imprime `"Error al abrir el archivo usuarios.txt"`. |
| [97](AccMashEtapa6.py#L97) | Termina aquí la función y devuelve `False`. |
| [99](AccMashEtapa6.py#L99) | Repite el bloque mientras `True` se cumple. |
| [100](AccMashEtapa6.py#L100) | Lee una línea completa para `lineaLeida1`. |
| [101](AccMashEtapa6.py#L101) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [102](AccMashEtapa6.py#L102) | Guarda `lineaLeida1` en `usuarioGuardado`. |
| [103](AccMashEtapa6.py#L103) | Toma esta rama si `lineaLeida1 is None` se cumple. |
| [104](AccMashEtapa6.py#L104) | Sale del ciclo o de la alternativa actual. |
| [106](AccMashEtapa6.py#L106) | Toma esta rama si `usuarioGuardado != ""` se cumple. |
| [107](AccMashEtapa6.py#L107) | Lee una línea completa para `lineaLeida2`. |
| [108](AccMashEtapa6.py#L108) | Toma esta rama si `lineaLeida2 is not None` se cumple. |
| [109](AccMashEtapa6.py#L109) | Guarda `lineaLeida2` en `claveGuardada`. |
| [110](AccMashEtapa6.py#L110) | Toma esta rama si `lineaLeida2 is None` se cumple. |
| [111](AccMashEtapa6.py#L111) | Sale del ciclo o de la alternativa actual. |
| [113](AccMashEtapa6.py#L113) | Lee una línea completa para `lineaLeida3`. |
| [114](AccMashEtapa6.py#L114) | Toma esta rama si `lineaLeida3 is not None` se cumple. |
| [115](AccMashEtapa6.py#L115) | Guarda `lineaLeida3` en `perfilGuardado`. |
| [116](AccMashEtapa6.py#L116) | Toma esta rama si `lineaLeida3 is None` se cumple. |
| [117](AccMashEtapa6.py#L117) | Guarda `""` en `perfilGuardado`. |
| [118](AccMashEtapa6.py#L118) | Toma esta rama si `perfilGuardado == ""` se cumple. |
| [119](AccMashEtapa6.py#L119) | Guarda `"Vendedor"` en `perfilGuardado`. |
| [121](AccMashEtapa6.py#L121) | Toma esta rama si `Usuario == usuarioGuardado) and (Clave == claveGuardada` se cumple. |
| [122](AccMashEtapa6.py#L122) | Guarda `usuarioGuardado` en `usuarioActivo`. |
| [123](AccMashEtapa6.py#L123) | Guarda `perfilGuardado` en `perfilActivo`. |
| [124](AccMashEtapa6.py#L124) | Toma esta rama si `archivo is not None` se cumple. |
| [125](AccMashEtapa6.py#L125) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [126](AccMashEtapa6.py#L126) | Imprime `"\nAcceso exitoso."`. |
| [127](AccMashEtapa6.py#L127) | Termina aquí la función y devuelve `True`. |
| [128](AccMashEtapa6.py#L128) | Toma esta rama si `archivo is not None` se cumple. |
| [129](AccMashEtapa6.py#L129) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [130](AccMashEtapa6.py#L130) | Imprime `"\nUsuario o clave incorrectos. Acceso denegado."`. |
| [131](AccMashEtapa6.py#L131) | Termina aquí la función y devuelve `False`. |

<a id="accmashetapa6-l133"></a>

| Línea | Qué hace |
|---:|---|
| [133](AccMashEtapa6.py#L133) | Define `cargarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [134](AccMashEtapa6.py#L134) | Las asignaciones actualizan `totalProductos` del módulo y no crean otra variable local. |
| [135](AccMashEtapa6.py#L135) | Guarda `abrir_r("menu.txt")` en `archivo`. |
| [136](AccMashEtapa6.py#L136) | Toma esta rama si `archivo is None` se cumple. |
| [137](AccMashEtapa6.py#L137) | Imprime `"Error al abrir el archivo menu.txt"`. |
| [138](AccMashEtapa6.py#L138) | Termina aquí la función y devuelve `False`. |
| [140](AccMashEtapa6.py#L140) | Repite el bloque mientras `True` se cumple. |
| [141](AccMashEtapa6.py#L141) | Guarda `totalProductos < MAX_PRODUCTOS` en `condicion5`. |
| [142](AccMashEtapa6.py#L142) | Toma esta rama si `condicion5` se cumple. |
| [143](AccMashEtapa6.py#L143) | Lee una línea completa para `lineaLeida4`. |
| [144](AccMashEtapa6.py#L144) | Toma esta rama si `lineaLeida4 is not None` se cumple. |
| [145](AccMashEtapa6.py#L145) | Guarda `lineaLeida4` en `nombresPerfumes[totalProductos]`. |
| [146](AccMashEtapa6.py#L146) | Guarda `lineaLeida4 is not None` en `condicion5`. |
| [147](AccMashEtapa6.py#L147) | Toma esta rama si `not condicion5` se cumple. |
| [148](AccMashEtapa6.py#L148) | Sale del ciclo o de la alternativa actual. |
| [150](AccMashEtapa6.py#L150) | Toma esta rama si `nombresPerfumes[totalProductos] == ""` se cumple. |
| [151](AccMashEtapa6.py#L151) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [153](AccMashEtapa6.py#L153) | Guarda `True` en `datoValido6`. |
| [154](AccMashEtapa6.py#L154) | Intenta la operación que puede fallar. |
| [155](AccMashEtapa6.py#L155) | Guarda `float(palabra_archivo(archivo))` en `preciosPerfumes[totalProductos]`. |
| [156](AccMashEtapa6.py#L156) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [157](AccMashEtapa6.py#L157) | Guarda `False` en `datoValido6`. |
| [158](AccMashEtapa6.py#L158) | Toma esta rama si `not (datoValido6)) or (preciosPerfumes[totalProductos] <= 0` se cumple. |
| [159](AccMashEtapa6.py#L159) | Imprime `"Error en los datos del archivo menu.txt"`. |
| [160](AccMashEtapa6.py#L160) | Toma esta rama si `archivo is not None` se cumple. |
| [161](AccMashEtapa6.py#L161) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [162](AccMashEtapa6.py#L162) | Termina aquí la función y devuelve `False`. |
| [163](AccMashEtapa6.py#L163) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [164](AccMashEtapa6.py#L164) | Añade al valor anterior de `totalProductos` la expresión `1`. |
| [165](AccMashEtapa6.py#L165) | Toma esta rama si `totalProductos == MAX_PRODUCTOS` se cumple. |
| [166](AccMashEtapa6.py#L166) | Guarda `""` en `extra`. |
| [168](AccMashEtapa6.py#L168) | Repite el bloque mientras `True` se cumple. |
| [169](AccMashEtapa6.py#L169) | Lee una línea completa para `lineaLeida7`. |
| [170](AccMashEtapa6.py#L170) | Toma esta rama si `lineaLeida7 is not None` se cumple. |
| [171](AccMashEtapa6.py#L171) | Guarda `lineaLeida7` en `extra`. |
| [172](AccMashEtapa6.py#L172) | Toma esta rama si `lineaLeida7 is None` se cumple. |
| [173](AccMashEtapa6.py#L173) | Sale del ciclo o de la alternativa actual. |
| [174](AccMashEtapa6.py#L174) | Toma esta rama si `extra != ""` se cumple. |
| [175](AccMashEtapa6.py#L175) | Imprime `f"Error: menu.txt permite un maximo de {MAX_PRODUCTOS} productos."`. |
| [176](AccMashEtapa6.py#L176) | Toma esta rama si `archivo is not None` se cumple. |
| [177](AccMashEtapa6.py#L177) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [178](AccMashEtapa6.py#L178) | Termina aquí la función y devuelve `False`. |
| [179](AccMashEtapa6.py#L179) | Toma esta rama si `archivo is not None` se cumple. |
| [180](AccMashEtapa6.py#L180) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [181](AccMashEtapa6.py#L181) | Toma esta rama si `totalProductos == 0` se cumple. |
| [182](AccMashEtapa6.py#L182) | Imprime `"El archivo menu.txt no contiene productos."`. |
| [183](AccMashEtapa6.py#L183) | Termina aquí la función y devuelve `False`. |
| [184](AccMashEtapa6.py#L184) | Termina aquí la función y devuelve `True`. |

<a id="accmashetapa6-l186"></a>

| Línea | Qué hace |
|---:|---|
| [186](AccMashEtapa6.py#L186) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [187](AccMashEtapa6.py#L187) | Imprime `"==============================================================="`. |
| [188](AccMashEtapa6.py#L188) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [189](AccMashEtapa6.py#L189) | Imprime `"                     Tu perfumeria preferida"`. |
| [190](AccMashEtapa6.py#L190) | Imprime `"==============================================================="`. |

<a id="accmashetapa6-l192"></a>

| Línea | Qué hace |
|---:|---|
| [192](AccMashEtapa6.py#L192) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [193](AccMashEtapa6.py#L193) | Imprime `"\n                      MENU DE PERFUMES\n"`. |
| [194](AccMashEtapa6.py#L194) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [195](AccMashEtapa6.py#L195) | Imprime `f"\| {"Opcion":<6} \| {"Perfume":<40} \| {"Precio RD$":>10} \|"`. |
| [196](AccMashEtapa6.py#L196) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [197](AccMashEtapa6.py#L197) | Recorre `i in range(1, totalProductos + 1)`; el límite final de `range` queda fuera del recorrido. |
| [198](AccMashEtapa6.py#L198) | Imprime `f"\| {i:<6} \| {obtenerPerfume(i):<40} \| {obtenerPrecio(i):>10.2f} \|"`. |
| [199](AccMashEtapa6.py#L199) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [200](AccMashEtapa6.py#L200) | Imprime `"0. Finalizar compra"`. |

<a id="accmashetapa6-l202"></a>

| Línea | Qué hace |
|---:|---|
| [202](AccMashEtapa6.py#L202) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [203](AccMashEtapa6.py#L203) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [204](AccMashEtapa6.py#L204) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [205](AccMashEtapa6.py#L205) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="accmashetapa6-l207"></a>

| Línea | Qué hace |
|---:|---|
| [207](AccMashEtapa6.py#L207) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [208](AccMashEtapa6.py#L208) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [209](AccMashEtapa6.py#L209) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [210](AccMashEtapa6.py#L210) | Termina aquí la función y devuelve `0`. |

<a id="accmashetapa6-l212"></a>

| Línea | Qué hace |
|---:|---|
| [212](AccMashEtapa6.py#L212) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [213](AccMashEtapa6.py#L213) | Guarda `0.0` en `itbis`. |
| [214](AccMashEtapa6.py#L214) | Guarda `subtotal * 0.18` en `itbis`. |
| [215](AccMashEtapa6.py#L215) | Termina aquí la función y devuelve `itbis`. |

<a id="accmashetapa6-l217"></a>

| Línea | Qué hace |
|---:|---|
| [217](AccMashEtapa6.py#L217) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [218](AccMashEtapa6.py#L218) | Guarda `0` en `subtotal`. |
| [219](AccMashEtapa6.py#L219) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [220](AccMashEtapa6.py#L220) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [221](AccMashEtapa6.py#L221) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="accmashetapa6-l223"></a>

| Línea | Qué hace |
|---:|---|
| [223](AccMashEtapa6.py#L223) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [224](AccMashEtapa6.py#L224) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

<a id="accmashetapa6-l226"></a>

| Línea | Qué hace |
|---:|---|
| [226](AccMashEtapa6.py#L226) | Define `obtenerNumeroRecibo` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [227](AccMashEtapa6.py#L227) | Guarda `abrir_r("ventas.txt")` en `archivo`. |
| [228](AccMashEtapa6.py#L228) | Guarda `0` en `ultimoRecibo`. |
| [229](AccMashEtapa6.py#L229) | Guarda `0` en `numero`. |
| [230](AccMashEtapa6.py#L230) | Guarda `""` en `linea`. |
| [231](AccMashEtapa6.py#L231) | Toma esta rama si `archivo is not None` se cumple. |
| [233](AccMashEtapa6.py#L233) | Lee una línea completa para `linea`. |
| [234](AccMashEtapa6.py#L234) | Lee una línea completa para `linea`. |
| [236](AccMashEtapa6.py#L236) | Repite el bloque mientras `True` se cumple. |
| [237](AccMashEtapa6.py#L237) | Guarda `True` en `datoValido8`. |
| [238](AccMashEtapa6.py#L238) | Intenta la operación que puede fallar. |
| [239](AccMashEtapa6.py#L239) | Guarda `int(palabra_archivo(archivo))` en `numero`. |
| [240](AccMashEtapa6.py#L240) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [241](AccMashEtapa6.py#L241) | Guarda `False` en `datoValido8`. |
| [242](AccMashEtapa6.py#L242) | Toma esta rama si `not datoValido8` se cumple. |
| [243](AccMashEtapa6.py#L243) | Sale del ciclo o de la alternativa actual. |
| [244](AccMashEtapa6.py#L244) | Lee una línea completa para `linea`. |
| [245](AccMashEtapa6.py#L245) | Toma esta rama si `numero > ultimoRecibo` se cumple. |
| [246](AccMashEtapa6.py#L246) | Guarda `numero` en `ultimoRecibo`. |
| [247](AccMashEtapa6.py#L247) | Toma esta rama si `archivo is not None` se cumple. |
| [248](AccMashEtapa6.py#L248) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [249](AccMashEtapa6.py#L249) | Termina aquí la función y devuelve `ultimoRecibo + 1`. |

<a id="accmashetapa6-l251"></a>

| Línea | Qué hace |
|---:|---|
| [251](AccMashEtapa6.py#L251) | Define `guardarVenta` con los parámetros `numeroRecibo, nombreCliente, fecha, totalVenta`. El cuerpo se ejecuta al invocarla. |
| [252](AccMashEtapa6.py#L252) | Guarda `True` en `archivoVacio`. |
| [253](AccMashEtapa6.py#L253) | Guarda `""` en `primeraLinea`. |
| [255](AccMashEtapa6.py#L255) | Guarda `abrir_r("ventas.txt")` en `lectura`. |
| [256](AccMashEtapa6.py#L256) | Toma esta rama si `lectura is not None` se cumple. |
| [257](AccMashEtapa6.py#L257) | Lee una línea completa para `lineaLeida9`. |
| [258](AccMashEtapa6.py#L258) | Toma esta rama si `lineaLeida9 is not None` se cumple. |
| [259](AccMashEtapa6.py#L259) | Guarda `lineaLeida9` en `primeraLinea`. |
| [260](AccMashEtapa6.py#L260) | Toma esta rama si `lineaLeida9 is not None` se cumple. |
| [261](AccMashEtapa6.py#L261) | Guarda `False` en `archivoVacio`. |
| [262](AccMashEtapa6.py#L262) | Toma esta rama si `lectura is not None` se cumple. |
| [263](AccMashEtapa6.py#L263) | Ejecuta `lectura.close()` con los valores disponibles en este punto. |
| [265](AccMashEtapa6.py#L265) | Guarda `abrir_a("ventas.txt")` en `archivo`. |
| [266](AccMashEtapa6.py#L266) | Toma esta rama si `archivo is None` se cumple. |
| [267](AccMashEtapa6.py#L267) | Imprime `"Error al abrir el archivo ventas.txt"`. |
| [268](AccMashEtapa6.py#L268) | Termina aquí la función y devuelve `False`. |
| [270](AccMashEtapa6.py#L270) | Toma esta rama si `archivoVacio` se cumple. |
| [271](AccMashEtapa6.py#L271) | Ejecuta `archivo.write(f"{"Recibo":<12}{"Usuario (perfil)":<27}{"Nombre del cliente":<30}{"Fecha":<14}Total con ITBIS\n")` con los valores disponibles en este punto. |
| [272](AccMashEtapa6.py#L272) | Ejecuta `archivo.write("------------------------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [274](AccMashEtapa6.py#L274) | Guarda `usuarioActivo + " (" + perfilActivo + ")"` en `usuarioPerfil`. |
| [275](AccMashEtapa6.py#L275) | Ejecuta `archivo.write(f"{numeroRecibo:<12}{usuarioPerfil:<27}{nombreCliente:<30}{fecha:<14}{totalVenta:.2f}\n")` con los valores disponibles en este punto. |
| [276](AccMashEtapa6.py#L276) | Guarda `archivo is not None` en `guardado`. |
| [277](AccMashEtapa6.py#L277) | Toma esta rama si `archivo is not None` se cumple. |
| [278](AccMashEtapa6.py#L278) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [279](AccMashEtapa6.py#L279) | Toma esta rama si `not guardado` se cumple. |
| [280](AccMashEtapa6.py#L280) | Imprime `"Error al guardar la venta en ventas.txt"`. |
| [281](AccMashEtapa6.py#L281) | Termina aquí la función y devuelve `False`. |
| [282](AccMashEtapa6.py#L282) | Imprime `f"\nVenta No. {numeroRecibo} registrada en ventas.txt"`. |
| [283](AccMashEtapa6.py#L283) | Termina aquí la función y devuelve `True`. |

<a id="accmashetapa6-l285"></a>

| Línea | Qué hace |
|---:|---|
| [285](AccMashEtapa6.py#L285) | Define `mostrarFactura` con los parámetros `cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha`. El cuerpo se ejecuta al invocarla. |
| [286](AccMashEtapa6.py#L286) | Guarda `0` en `subtotal`. |
| [287](AccMashEtapa6.py#L287) | Guarda `0.0` en `itbis`. |
| [288](AccMashEtapa6.py#L288) | Guarda `0.0` en `totalGeneral`. |
| [289](AccMashEtapa6.py#L289) | Guarda `0.0` en `importe`. |
| [290](AccMashEtapa6.py#L290) | Guarda `0` en `totalUnidades`. |
| [291](AccMashEtapa6.py#L291) | Imprime `"\n\n========================================================================"`. |
| [292](AccMashEtapa6.py#L292) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [293](AccMashEtapa6.py#L293) | Imprime `"                         FACTURA DE COMPRA"`. |
| [294](AccMashEtapa6.py#L294) | Imprime `"========================================================================"`. |
| [296](AccMashEtapa6.py#L296) | Imprime `f"Numero de recibo: {numeroRecibo}"`. |
| [297](AccMashEtapa6.py#L297) | Imprime `f"Fecha: {fecha}"`. |
| [298](AccMashEtapa6.py#L298) | Imprime `f"Usuario: {usuarioActivo}"`. |
| [299](AccMashEtapa6.py#L299) | Imprime `f"Perfil: {perfilActivo}"`. |
| [301](AccMashEtapa6.py#L301) | Imprime `f"Nombre del cliente: {nombreCliente}"`. |
| [302](AccMashEtapa6.py#L302) | Imprime `f"Numero de telefono: {telefonoCliente}"`. |
| [303](AccMashEtapa6.py#L303) | Termina la línea de salida. |
| [304](AccMashEtapa6.py#L304) | Imprime `f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}"`. |
| [305](AccMashEtapa6.py#L305) | Imprime `"------------------------------------------------------------------------"`. |
| [307](AccMashEtapa6.py#L307) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [309](AccMashEtapa6.py#L309) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [310](AccMashEtapa6.py#L310) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [311](AccMashEtapa6.py#L311) | Imprime `f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}"`. |
| [312](AccMashEtapa6.py#L312) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [313](AccMashEtapa6.py#L313) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [315](AccMashEtapa6.py#L315) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [317](AccMashEtapa6.py#L317) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [318](AccMashEtapa6.py#L318) | Imprime `"------------------------------------------------------------------------"`. |
| [319](AccMashEtapa6.py#L319) | Imprime `f"Total de unidades: {totalUnidades}"`. |
| [320](AccMashEtapa6.py#L320) | Imprime `f"Subtotal: RD$ {subtotal:.2f}"`. |
| [321](AccMashEtapa6.py#L321) | Imprime `f"ITBIS (18%): RD$ {itbis:.2f}"`. |
| [322](AccMashEtapa6.py#L322) | Imprime `"------------------------------------------------------------------------"`. |
| [323](AccMashEtapa6.py#L323) | Imprime `f"TOTAL GENERAL: RD$ {totalGeneral:.2f}"`. |
| [324](AccMashEtapa6.py#L324) | Imprime `"========================================================================"`. |
| [325](AccMashEtapa6.py#L325) | Imprime `"Gracias por comprar en Accesorios Mashiaj."`. |

<a id="accmashetapa6-l327"></a>

| Línea | Qué hace |
|---:|---|
| [327](AccMashEtapa6.py#L327) | Define `guardarRecibo` con los parámetros `cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha`. El cuerpo se ejecuta al invocarla. |
| [329](AccMashEtapa6.py#L329) | Guarda `abrir_w("recibo.txt")` en `archivo`. |
| [331](AccMashEtapa6.py#L331) | Toma esta rama si `archivo is None` se cumple. |
| [332](AccMashEtapa6.py#L332) | Imprime `"Error al abrir el archivo recibo.txt"`. |
| [333](AccMashEtapa6.py#L333) | Termina aquí la función. |
| [334](AccMashEtapa6.py#L334) | Guarda `0` en `subtotal`. |
| [335](AccMashEtapa6.py#L335) | Guarda `0.0` en `itbis`. |
| [336](AccMashEtapa6.py#L336) | Guarda `0.0` en `totalGeneral`. |
| [337](AccMashEtapa6.py#L337) | Guarda `0.0` en `importe`. |
| [338](AccMashEtapa6.py#L338) | Guarda `0` en `totalUnidades`. |
| [340](AccMashEtapa6.py#L340) | Guarda `\n")` en `archivo.write("\n\n==============================================================`. |
| [341](AccMashEtapa6.py#L341) | Ejecuta `archivo.write("                       ACCESORIOS MASHIAJ\n")` con los valores disponibles en este punto. |
| [342](AccMashEtapa6.py#L342) | Ejecuta `archivo.write("                         FACTURA DE COMPRA\n")` con los valores disponibles en este punto. |
| [343](AccMashEtapa6.py#L343) | Guarda `\n")` en `archivo.write("==============================================================`. |
| [345](AccMashEtapa6.py#L345) | Ejecuta `archivo.write(f"Numero de recibo: {numeroRecibo}\n")` con los valores disponibles en este punto. |
| [346](AccMashEtapa6.py#L346) | Ejecuta `archivo.write(f"Fecha: {fecha}\n")` con los valores disponibles en este punto. |
| [347](AccMashEtapa6.py#L347) | Ejecuta `archivo.write(f"Usuario: {usuarioActivo}\n")` con los valores disponibles en este punto. |
| [348](AccMashEtapa6.py#L348) | Ejecuta `archivo.write(f"Perfil: {perfilActivo}\n")` con los valores disponibles en este punto. |
| [350](AccMashEtapa6.py#L350) | Ejecuta `archivo.write(f"Nombre del cliente: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [351](AccMashEtapa6.py#L351) | Ejecuta `archivo.write(f"Numero de telefono: {telefonoCliente}\n")` con los valores disponibles en este punto. |
| [352](AccMashEtapa6.py#L352) | Ejecuta `archivo.write("\n")` con los valores disponibles en este punto. |
| [353](AccMashEtapa6.py#L353) | Ejecuta `archivo.write(f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}\n")` con los valores disponibles en este punto. |
| [354](AccMashEtapa6.py#L354) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [356](AccMashEtapa6.py#L356) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [358](AccMashEtapa6.py#L358) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [359](AccMashEtapa6.py#L359) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [360](AccMashEtapa6.py#L360) | Ejecuta `archivo.write(f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}\n")` con los valores disponibles en este punto. |
| [361](AccMashEtapa6.py#L361) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [362](AccMashEtapa6.py#L362) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [364](AccMashEtapa6.py#L364) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [366](AccMashEtapa6.py#L366) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [367](AccMashEtapa6.py#L367) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [368](AccMashEtapa6.py#L368) | Ejecuta `archivo.write(f"Total de unidades: {totalUnidades}\n")` con los valores disponibles en este punto. |
| [369](AccMashEtapa6.py#L369) | Ejecuta `archivo.write(f"Subtotal: RD$ {subtotal:.2f}\n")` con los valores disponibles en este punto. |
| [370](AccMashEtapa6.py#L370) | Ejecuta `archivo.write(f"ITBIS (18%): RD$ {itbis:.2f}\n")` con los valores disponibles en este punto. |
| [371](AccMashEtapa6.py#L371) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [372](AccMashEtapa6.py#L372) | Ejecuta `archivo.write(f"TOTAL GENERAL: RD$ {totalGeneral:.2f}\n")` con los valores disponibles en este punto. |
| [373](AccMashEtapa6.py#L373) | Guarda `\n")` en `archivo.write("==============================================================`. |
| [374](AccMashEtapa6.py#L374) | Ejecuta `archivo.write("Gracias por comprar en Accesorios Mashiaj.\n")` con los valores disponibles en este punto. |
| [376](AccMashEtapa6.py#L376) | Toma esta rama si `archivo is not None` se cumple. |
| [377](AccMashEtapa6.py#L377) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [378](AccMashEtapa6.py#L378) | Imprime `"\nFactura guardada en recibo.txt"`. |

<a id="accmashetapa6-l380"></a>

| Línea | Qué hace |
|---:|---|
| [380](AccMashEtapa6.py#L380) | Define `guardarCliente` con los parámetros `nombreCliente, telefonoCliente`. El cuerpo se ejecuta al invocarla. |
| [382](AccMashEtapa6.py#L382) | Guarda `abrir_a("cliente.txt")` en `archivo`. |
| [384](AccMashEtapa6.py#L384) | Toma esta rama si `archivo is None` se cumple. |
| [385](AccMashEtapa6.py#L385) | Imprime `"Error al abrir el archivo cliente.txt"`. |
| [386](AccMashEtapa6.py#L386) | Termina aquí la función. |
| [388](AccMashEtapa6.py#L388) | Ejecuta `archivo.write("DATOS DEL CLIENTE\n")` con los valores disponibles en este punto. |
| [389](AccMashEtapa6.py#L389) | Ejecuta `archivo.write(f"Nombre: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [390](AccMashEtapa6.py#L390) | Ejecuta `archivo.write(f"Telefono: {telefonoCliente}\n\n")` con los valores disponibles en este punto. |
| [392](AccMashEtapa6.py#L392) | Toma esta rama si `archivo is not None` se cumple. |
| [393](AccMashEtapa6.py#L393) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [394](AccMashEtapa6.py#L394) | Imprime `"\nDatos del cliente guardados en cliente.txt"`. |
| [397](AccMashEtapa6.py#L397) | Guarda `""` en `pendiente`. |

<a id="accmashetapa6-l399"></a>

| Línea | Qué hace |
|---:|---|
| [399](AccMashEtapa6.py#L399) | Define `leer_caracter` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [400](AccMashEtapa6.py#L400) | Las asignaciones actualizan `pendiente` del módulo y no crean otra variable local. |
| [401](AccMashEtapa6.py#L401) | Toma esta rama si `pendiente` se cumple. |
| [402](AccMashEtapa6.py#L402) | Guarda `pendiente, ""` en `pendiente`. |
| [403](AccMashEtapa6.py#L403) | Termina aquí la función y devuelve `caracter`. |
| [404](AccMashEtapa6.py#L404) | Termina aquí la función y devuelve `sys.stdin.read(1)`. |

<a id="accmashetapa6-l406"></a>

| Línea | Qué hace |
|---:|---|
| [406](AccMashEtapa6.py#L406) | Define `leer_letra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [407](AccMashEtapa6.py#L407) | Guarda `leer_caracter()` en `caracter`. |
| [408](AccMashEtapa6.py#L408) | Repite el bloque mientras `caracter and caracter.isspace()` se cumple. |
| [409](AccMashEtapa6.py#L409) | Guarda `leer_caracter()` en `caracter`. |
| [410](AccMashEtapa6.py#L410) | Toma esta rama si `not caracter` se cumple. |
| [411](AccMashEtapa6.py#L411) | Interrumpe esta ruta de ejecución con `EOFError("Se esperaba otro dato")`. |
| [412](AccMashEtapa6.py#L412) | Termina aquí la función y devuelve `caracter`. |

<a id="accmashetapa6-l414"></a>

| Línea | Qué hace |
|---:|---|
| [414](AccMashEtapa6.py#L414) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [415](AccMashEtapa6.py#L415) | Las asignaciones actualizan `pendiente` del módulo y no crean otra variable local. |
| [416](AccMashEtapa6.py#L416) | Lee el siguiente dato para `palabra`. |
| [417](AccMashEtapa6.py#L417) | Guarda `leer_caracter()` en `caracter`. |
| [418](AccMashEtapa6.py#L418) | Repite el bloque mientras `caracter and not caracter.isspace()` se cumple. |
| [419](AccMashEtapa6.py#L419) | Añade al valor anterior de `palabra` la expresión `caracter`. |
| [420](AccMashEtapa6.py#L420) | Guarda `leer_caracter()` en `caracter`. |
| [421](AccMashEtapa6.py#L421) | Guarda `caracter` en `pendiente`. |
| [422](AccMashEtapa6.py#L422) | Termina aquí la función y devuelve `palabra`. |

<a id="accmashetapa6-l424"></a>

| Línea | Qué hace |
|---:|---|
| [424](AccMashEtapa6.py#L424) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [425](AccMashEtapa6.py#L425) | Guarda `leer_caracter()` en `inicial`. |
| [426](AccMashEtapa6.py#L426) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [427](AccMashEtapa6.py#L427) | Termina aquí la función y devuelve `""`. |
| [428](AccMashEtapa6.py#L428) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="accmashetapa6-l430"></a>

| Línea | Qué hace |
|---:|---|
| [430](AccMashEtapa6.py#L430) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [431](AccMashEtapa6.py#L431) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="accmashetapa6-l433"></a>

| Línea | Qué hace |
|---:|---|
| [433](AccMashEtapa6.py#L433) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [434](AccMashEtapa6.py#L434) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [435](AccMashEtapa6.py#L435) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

<a id="accmashetapa6-l437"></a>

| Línea | Qué hace |
|---:|---|
| [437](AccMashEtapa6.py#L437) | Define `palabra_archivo` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [438](AccMashEtapa6.py#L438) | Guarda `archivo.read(1)` en `letra`. |
| [439](AccMashEtapa6.py#L439) | Repite el bloque mientras `letra and letra.isspace()` se cumple. |
| [440](AccMashEtapa6.py#L440) | Guarda `archivo.read(1)` en `letra`. |
| [441](AccMashEtapa6.py#L441) | Toma esta rama si `not letra` se cumple. |
| [442](AccMashEtapa6.py#L442) | Interrumpe esta ruta de ejecución con `EOFError`. |
| [443](AccMashEtapa6.py#L443) | Guarda `letra` en `palabra`. |
| [444](AccMashEtapa6.py#L444) | Repite el bloque mientras `True` se cumple. |
| [445](AccMashEtapa6.py#L445) | Guarda `archivo.tell()` en `posicion`. |
| [446](AccMashEtapa6.py#L446) | Guarda `archivo.read(1)` en `letra`. |
| [447](AccMashEtapa6.py#L447) | Toma esta rama si `not letra or letra.isspace()` se cumple. |
| [448](AccMashEtapa6.py#L448) | Ejecuta `archivo.seek(posicion)` con los valores disponibles en este punto. |
| [449](AccMashEtapa6.py#L449) | Termina aquí la función y devuelve `palabra`. |
| [450](AccMashEtapa6.py#L450) | Añade al valor anterior de `palabra` la expresión `letra`. |

<a id="accmashetapa6-l452"></a>

| Línea | Qué hace |
|---:|---|
| [452](AccMashEtapa6.py#L452) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [453](AccMashEtapa6.py#L453) | Intenta la operación que puede fallar. |
| [454](AccMashEtapa6.py#L454) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [455](AccMashEtapa6.py#L455) | Define qué ocurre en la ruta `except OSError`. |
| [456](AccMashEtapa6.py#L456) | Termina aquí la función y devuelve `None`. |

<a id="accmashetapa6-l458"></a>

| Línea | Qué hace |
|---:|---|
| [458](AccMashEtapa6.py#L458) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [459](AccMashEtapa6.py#L459) | Intenta la operación que puede fallar. |
| [460](AccMashEtapa6.py#L460) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [461](AccMashEtapa6.py#L461) | Define qué ocurre en la ruta `except OSError`. |
| [462](AccMashEtapa6.py#L462) | Termina aquí la función y devuelve `None`. |

<a id="accmashetapa6-l464"></a>

| Línea | Qué hace |
|---:|---|
| [464](AccMashEtapa6.py#L464) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [465](AccMashEtapa6.py#L465) | Intenta la operación que puede fallar. |
| [466](AccMashEtapa6.py#L466) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [467](AccMashEtapa6.py#L467) | Define qué ocurre en la ruta `except OSError`. |
| [468](AccMashEtapa6.py#L468) | Termina aquí la función y devuelve `None`. |

<a id="accmashetapa6-l470"></a>

| Línea | Qué hace |
|---:|---|
| [470](AccMashEtapa6.py#L470) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [471](AccMashEtapa6.py#L471) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Cuadre.py](Cuadre.py)

Sigue los datos desde el mensaje «CUADRE DE VENTAS» hasta «No se encontraron ventas de este usuario».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Cuadre.cpp).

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
| [12](Cuadre.py#L12) | Imprime `"======= CUADRE DE VENTAS ======="`. |
| [13](Cuadre.py#L13) | Muestra sin cambiar de línea `"\nIntroduzca el usuario: "`. |
| [14](Cuadre.py#L14) | Lee una línea completa para `usuario`. |
| [15](Cuadre.py#L15) | Muestra sin cambiar de línea `"Introduzca la fecha (dd/mm/aaaa): "`. |
| [16](Cuadre.py#L16) | Lee una línea completa para `fecha`. |
| [18](Cuadre.py#L18) | Guarda `abrir_r("ventas.txt")` en `archivo`. |
| [19](Cuadre.py#L19) | Toma esta rama si `archivo is None` se cumple. |
| [20](Cuadre.py#L20) | Imprime `"Error al abrir ventas.txt"`. |
| [21](Cuadre.py#L21) | Termina aquí la función y devuelve `0`. |
| [23](Cuadre.py#L23) | Lee una línea completa para `linea`. |
| [24](Cuadre.py#L24) | Lee una línea completa para `linea`. |
| [25](Cuadre.py#L25) | Imprime `f"\nVentas de: {usuario}"`. |
| [26](Cuadre.py#L26) | Imprime `f"Fecha: {fecha}"`. |
| [27](Cuadre.py#L27) | Imprime `"\n--------------------------------------------"`. |
| [29](Cuadre.py#L29) | Repite el bloque mientras `True` se cumple. |
| [30](Cuadre.py#L30) | Lee una línea completa para `lineaLeida1`. |
| [31](Cuadre.py#L31) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [32](Cuadre.py#L32) | Guarda `lineaLeida1` en `linea`. |
| [33](Cuadre.py#L33) | Toma esta rama si `lineaLeida1 is None` se cumple. |
| [34](Cuadre.py#L34) | Sale del ciclo o de la alternativa actual. |
| [36](Cuadre.py#L36) | Toma esta rama si `len(linea) >= 84` se cumple. |
| [38](Cuadre.py#L38) | Toma esta rama si `linea.find(usuario + " (") == 12) and (linea[69:69 + 10] == fecha` se cumple. |
| [40](Cuadre.py#L40) | Guarda `int(linea[0:0 + 12])` en `recibo`. |
| [41](Cuadre.py#L41) | Guarda `linea[39:39 + 30]` en `cliente`. |
| [42](Cuadre.py#L42) | Guarda `float(linea[83:])` en `monto`. |
| [43](Cuadre.py#L43) | Imprime `f"Recibo: {recibo}"`. |
| [44](Cuadre.py#L44) | Imprime `f"Cliente: {cliente}"`. |
| [45](Cuadre.py#L45) | Imprime `f"Total: RD$ {monto:.2f}"`. |
| [46](Cuadre.py#L46) | Imprime `"--------------------------------------------"`. |
| [48](Cuadre.py#L48) | Añade al valor anterior de `totalVendido` la expresión `monto`. |
| [49](Cuadre.py#L49) | Añade al valor anterior de `cantidadVentas` la expresión `1`. |
| [51](Cuadre.py#L51) | Toma esta rama si `cantidadVentas > 0` se cumple. |
| [52](Cuadre.py#L52) | Imprime `f"\nCantidad de ventas: {cantidadVentas}"`. |
| [53](Cuadre.py#L53) | Imprime `f"TOTAL VENDIDO: RD$ {totalVendido:.2f}"`. |
| [54](Cuadre.py#L54) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [55](Cuadre.py#L55) | Imprime `"\nNo se encontraron ventas de este usuario en esa fecha."`. |
| [57](Cuadre.py#L57) | Toma esta rama si `archivo is not None` se cumple. |
| [58](Cuadre.py#L58) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [59](Cuadre.py#L59) | Termina aquí la función y devuelve `0`. |

<a id="cuadre-l61"></a>

| Línea | Qué hace |
|---:|---|
| [61](Cuadre.py#L61) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [62](Cuadre.py#L62) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [63](Cuadre.py#L63) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

<a id="cuadre-l65"></a>

| Línea | Qué hace |
|---:|---|
| [65](Cuadre.py#L65) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [66](Cuadre.py#L66) | Intenta la operación que puede fallar. |
| [67](Cuadre.py#L67) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [68](Cuadre.py#L68) | Define qué ocurre en la ruta `except OSError`. |
| [69](Cuadre.py#L69) | Termina aquí la función y devuelve `None`. |

<a id="cuadre-l71"></a>

| Línea | Qué hace |
|---:|---|
| [71](Cuadre.py#L71) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [72](Cuadre.py#L72) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [GuardarUsuario.py](GuardarUsuario.py)

Sigue guardarUsuario en el programa y observa la salida «Introduzca su Usuario».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/GuardarUsuario.cpp).

**Prueba:** comparación con C++. Entrada: `practica ↵ solo-demostracion ↵ 2`.

<a id="guardarusuario-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](GuardarUsuario.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="guardarusuario-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](GuardarUsuario.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](GuardarUsuario.py#L5) | Guarda `""` en `Usuario`. |
| [6](GuardarUsuario.py#L6) | Guarda `""` en `Clave`. |
| [7](GuardarUsuario.py#L7) | Guarda `""` en `Perfil`. |
| [8](GuardarUsuario.py#L8) | Guarda `0` en `opcion`. |
| [9](GuardarUsuario.py#L9) | Muestra sin cambiar de línea `"\nIntroduzca su Usuario: "`. |
| [10](GuardarUsuario.py#L10) | Lee una línea completa para `Usuario`. |
| [11](GuardarUsuario.py#L11) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [12](GuardarUsuario.py#L12) | Lee una línea completa para `Clave`. |
| [13](GuardarUsuario.py#L13) | Imprime `"\nSeleccione el perfil del usuario:"`. |
| [14](GuardarUsuario.py#L14) | Imprime `"1. Dueno"`. |
| [15](GuardarUsuario.py#L15) | Imprime `"2. Vendedor"`. |
| [16](GuardarUsuario.py#L16) | Muestra sin cambiar de línea `"Opcion: "`. |
| [17](GuardarUsuario.py#L17) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [18](GuardarUsuario.py#L18) | Repite el bloque mientras `opcion < 1) or (opcion > 2` se cumple. |
| [19](GuardarUsuario.py#L19) | Muestra sin cambiar de línea `"Opcion invalida. Introduzca 1 o 2: "`. |
| [20](GuardarUsuario.py#L20) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [21](GuardarUsuario.py#L21) | Toma esta rama si `opcion == 1` se cumple. |
| [22](GuardarUsuario.py#L22) | Guarda `"Dueno"` en `Perfil`. |
| [23](GuardarUsuario.py#L23) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [24](GuardarUsuario.py#L24) | Guarda `"Vendedor"` en `Perfil`. |
| [25](GuardarUsuario.py#L25) | Ejecuta `guardarUsuario(Usuario, Clave, Perfil)` con los valores disponibles en este punto. |
| [26](GuardarUsuario.py#L26) | Termina aquí la función y devuelve `0`. |

<a id="guardarusuario-l28"></a>

| Línea | Qué hace |
|---:|---|
| [28](GuardarUsuario.py#L28) | Define `guardarUsuario` con los parámetros `Usuario, Clave, Perfil`. El cuerpo se ejecuta al invocarla. |
| [29](GuardarUsuario.py#L29) | Guarda `abrir_a("usuarios.txt")` en `archivo`. |
| [30](GuardarUsuario.py#L30) | Toma esta rama si `archivo is None` se cumple. |
| [31](GuardarUsuario.py#L31) | Imprime `"Error al abrir el archivo usuarios.txt"`. |
| [32](GuardarUsuario.py#L32) | Termina aquí la función. |
| [33](GuardarUsuario.py#L33) | Ejecuta `archivo.write(f"{Usuario}\n")` con los valores disponibles en este punto. |
| [34](GuardarUsuario.py#L34) | Ejecuta `archivo.write(f"{Clave}\n")` con los valores disponibles en este punto. |
| [35](GuardarUsuario.py#L35) | Ejecuta `archivo.write(f"{Perfil}\n\n")` con los valores disponibles en este punto. |
| [36](GuardarUsuario.py#L36) | Toma esta rama si `archivo is not None` se cumple. |
| [37](GuardarUsuario.py#L37) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [38](GuardarUsuario.py#L38) | Imprime `"\nUsuario y perfil guardados en usuarios.txt"`. |
| [41](GuardarUsuario.py#L41) | Guarda `""` en `pendiente`. |

Líneas [43–49](GuardarUsuario.py#L43): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](AccMashEtapa6.py#L399); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa6-l399).

Líneas [50–57](GuardarUsuario.py#L50): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](AccMashEtapa6.py#L406); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa6-l406).

Líneas [58–67](GuardarUsuario.py#L58): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](AccMashEtapa6.py#L414); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa6-l414).

Líneas [68–74](GuardarUsuario.py#L68): `def leer_linea_consola():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 424](AccMashEtapa6.py#L424); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa6-l424).

<a id="guardarusuario-l75"></a>

| Línea | Qué hace |
|---:|---|
| [75](GuardarUsuario.py#L75) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [76](GuardarUsuario.py#L76) | Intenta la operación que puede fallar. |
| [77](GuardarUsuario.py#L77) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [78](GuardarUsuario.py#L78) | Define qué ocurre en la ruta `except OSError`. |
| [79](GuardarUsuario.py#L79) | Termina aquí la función y devuelve `None`. |

<a id="guardarusuario-l81"></a>

| Línea | Qué hace |
|---:|---|
| [81](GuardarUsuario.py#L81) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [82](GuardarUsuario.py#L82) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [ej0.py](ej0.py)

Sigue validarDueno, quitarEspacios, cargarVentas, mostrarMenu, mostrarCuadre en el programa y observa la salida «Seleccione una opcio».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/ej0.cpp).

**Prueba:** comparación con C++. Entrada: `no-registrado ↵ prueba ↵ no-registrado ↵ prueba ↵ no-registrado ↵ prueba`.

<a id="ej0-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej0.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](ej0.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](ej0.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="ej0-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](ej0.py#L6) | Define `class Venta`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](ej0.py#L7) | Guarda `0` en `int`. |
| [8](ej0.py#L8) | Guarda `""` en `str`. |
| [9](ej0.py#L9) | Guarda `""` en `str`. |
| [10](ej0.py#L10) | Guarda `""` en `str`. |
| [11](ej0.py#L11) | Guarda `0.0` en `float`. |
| [13](ej0.py#L13) | Guarda `1000` en `MAX_VENTAS`. |
| [14](ej0.py#L14) | Guarda `[Venta() for _ in range(MAX_VENTAS)]` en `ventas`. |
| [15](ej0.py#L15) | Guarda `0` en `totalVentas`. |

<a id="ej0-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](ej0.py#L17) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](ej0.py#L18) | Guarda `0` en `opcion`. |
| [19](ej0.py#L19) | Guarda `""` en `fecha`. |
| [21](ej0.py#L21) | Toma esta rama si `not validarDueno()` se cumple. |
| [22](ej0.py#L22) | Termina aquí la función y devuelve `0`. |
| [24](ej0.py#L24) | Toma esta rama si `not cargarVentas()` se cumple. |
| [25](ej0.py#L25) | Termina aquí la función y devuelve `0`. |
| [26](ej0.py#L26) | Repite el bloque mientras `True` se cumple. |
| [27](ej0.py#L27) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [28](ej0.py#L28) | Muestra sin cambiar de línea `"\nSeleccione una opcion: "`. |
| [29](ej0.py#L29) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [30](ej0.py#L30) | Repite el bloque mientras `opcion < 0) or (opcion > 2` se cumple. |
| [31](ej0.py#L31) | Muestra sin cambiar de línea `"Opcion invalida. Seleccione del 0 al 2: "`. |
| [32](ej0.py#L32) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [33](ej0.py#L33) | Toma esta rama si `opcion == 1` se cumple. |
| [35](ej0.py#L35) | Ejecuta `mostrarCuadre("")` con los valores disponibles en este punto. |
| [36](ej0.py#L36) | Toma esta rama si `opcion == 2` se cumple. |
| [38](ej0.py#L38) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [39](ej0.py#L39) | Muestra sin cambiar de línea `"\nIntroduzca la fecha (dd/mm/aaaa): "`. |
| [40](ej0.py#L40) | Lee una línea completa para `fecha`. |
| [41](ej0.py#L41) | Ejecuta `mostrarCuadre(fecha)` con los valores disponibles en este punto. |
| [42](ej0.py#L42) | Toma esta rama si `opcion == 0` se cumple. |
| [43](ej0.py#L43) | Sale del ciclo o de la alternativa actual. |
| [44](ej0.py#L44) | Imprime `"\nPrograma finalizado."`. |
| [45](ej0.py#L45) | Termina aquí la función y devuelve `0`. |

<a id="ej0-l47"></a>

| Línea | Qué hace |
|---:|---|
| [47](ej0.py#L47) | Define `validarDueno` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [48](ej0.py#L48) | Guarda `""` en `usuario`. |
| [49](ej0.py#L49) | Guarda `""` en `clave`. |
| [50](ej0.py#L50) | Guarda `""` en `usuarioGuardado`. |
| [51](ej0.py#L51) | Guarda `""` en `claveGuardada`. |
| [52](ej0.py#L52) | Guarda `""` en `perfilGuardado`. |
| [53](ej0.py#L53) | Imprime `"\n======= ACCESO DEL DUENO ======="`. |
| [54](ej0.py#L54) | Muestra sin cambiar de línea `"Usuario: "`. |
| [55](ej0.py#L55) | Lee una línea completa para `usuario`. |
| [56](ej0.py#L56) | Muestra sin cambiar de línea `"Clave: "`. |
| [57](ej0.py#L57) | Lee una línea completa para `clave`. |
| [58](ej0.py#L58) | Guarda `abrir_r("usuarios.txt")` en `archivo`. |
| [59](ej0.py#L59) | Toma esta rama si `archivo is None` se cumple. |
| [60](ej0.py#L60) | Imprime `"Error al abrir usuarios.txt"`. |
| [61](ej0.py#L61) | Termina aquí la función y devuelve `False`. |
| [63](ej0.py#L63) | Repite el bloque mientras `True` se cumple. |
| [64](ej0.py#L64) | Lee una línea completa para `lineaLeida1`. |
| [65](ej0.py#L65) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [66](ej0.py#L66) | Guarda `lineaLeida1` en `usuarioGuardado`. |
| [67](ej0.py#L67) | Toma esta rama si `lineaLeida1 is None` se cumple. |
| [68](ej0.py#L68) | Sale del ciclo o de la alternativa actual. |
| [69](ej0.py#L69) | Toma esta rama si `usuarioGuardado != ""` se cumple. |
| [70](ej0.py#L70) | Lee una línea completa para `lineaLeida2`. |
| [71](ej0.py#L71) | Toma esta rama si `lineaLeida2 is not None` se cumple. |
| [72](ej0.py#L72) | Guarda `lineaLeida2` en `claveGuardada`. |
| [73](ej0.py#L73) | Toma esta rama si `lineaLeida2 is None` se cumple. |
| [74](ej0.py#L74) | Sale del ciclo o de la alternativa actual. |
| [76](ej0.py#L76) | Lee una línea completa para `lineaLeida3`. |
| [77](ej0.py#L77) | Toma esta rama si `lineaLeida3 is not None` se cumple. |
| [78](ej0.py#L78) | Guarda `lineaLeida3` en `perfilGuardado`. |
| [79](ej0.py#L79) | Toma esta rama si `lineaLeida3 is None` se cumple. |
| [80](ej0.py#L80) | Guarda `""` en `perfilGuardado`. |
| [82](ej0.py#L82) | Toma esta rama si `perfilGuardado == ""` se cumple. |
| [83](ej0.py#L83) | Guarda `"Vendedor"` en `perfilGuardado`. |
| [85](ej0.py#L85) | Toma esta rama si `usuario == usuarioGuardado) and (clave == claveGuardada` se cumple. |
| [86](ej0.py#L86) | Toma esta rama si `archivo is not None` se cumple. |
| [87](ej0.py#L87) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [89](ej0.py#L89) | Toma esta rama si `perfilGuardado == "Dueno"` se cumple. |
| [90](ej0.py#L90) | Imprime `"\nAcceso autorizado."`. |
| [91](ej0.py#L91) | Termina aquí la función y devuelve `True`. |
| [92](ej0.py#L92) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [93](ej0.py#L93) | Imprime `"\nAcceso denegado."`. |
| [94](ej0.py#L94) | Imprime `"Solo el dueno puede consultar el cuadre."`. |
| [95](ej0.py#L95) | Termina aquí la función y devuelve `False`. |
| [96](ej0.py#L96) | Toma esta rama si `archivo is not None` se cumple. |
| [97](ej0.py#L97) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [98](ej0.py#L98) | Imprime `"\nUsuario o clave incorrectos."`. |
| [99](ej0.py#L99) | Imprime `"Acceso denegado."`. |
| [100](ej0.py#L100) | Termina aquí la función y devuelve `False`. |

<a id="ej0-l102"></a>

| Línea | Qué hace |
|---:|---|
| [102](ej0.py#L102) | Define `quitarEspacios` con los parámetros `texto`. El cuerpo se ejecuta al invocarla. |
| [103](ej0.py#L103) | Repite el bloque mientras `len(texto) > 0) and (texto[0] == ' '` se cumple. |
| [104](ej0.py#L104) | Guarda `texto[:0] + texto[0 + 1:]` en `texto`. |
| [105](ej0.py#L105) | Repite el bloque mientras `len(texto) > 0) and (texto[len(texto) - 1] == ' '` se cumple. |
| [106](ej0.py#L106) | Guarda `texto[:len(texto) - 1] + texto[len(texto) - 1 + 1:]` en `texto`. |
| [107](ej0.py#L107) | Termina aquí la función y devuelve `texto`. |

<a id="ej0-l109"></a>

| Línea | Qué hace |
|---:|---|
| [109](ej0.py#L109) | Define `cargarVentas` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [110](ej0.py#L110) | Las asignaciones actualizan `totalVentas` del módulo y no crean otra variable local. |
| [111](ej0.py#L111) | Guarda `abrir_r("ventas.txt")` en `archivo`. |
| [112](ej0.py#L112) | Toma esta rama si `archivo is None` se cumple. |
| [113](ej0.py#L113) | Imprime `"Error al abrir ventas.txt"`. |
| [114](ej0.py#L114) | Termina aquí la función y devuelve `False`. |
| [115](ej0.py#L115) | Guarda `""` en `linea`. |
| [117](ej0.py#L117) | Lee una línea completa para `linea`. |
| [118](ej0.py#L118) | Lee una línea completa para `linea`. |
| [120](ej0.py#L120) | Repite el bloque mientras `True` se cumple. |
| [121](ej0.py#L121) | Lee una línea completa para `lineaLeida4`. |
| [122](ej0.py#L122) | Toma esta rama si `lineaLeida4 is not None` se cumple. |
| [123](ej0.py#L123) | Guarda `lineaLeida4` en `linea`. |
| [124](ej0.py#L124) | Toma esta rama si `lineaLeida4 is None` se cumple. |
| [125](ej0.py#L125) | Sale del ciclo o de la alternativa actual. |
| [126](ej0.py#L126) | Toma esta rama si `linea == ""` se cumple. |
| [127](ej0.py#L127) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [128](ej0.py#L128) | Toma esta rama si `totalVentas >= MAX_VENTAS` se cumple. |
| [129](ej0.py#L129) | Imprime `"Se alcanzo el limite de ventas."`. |
| [130](ej0.py#L130) | Sale del ciclo o de la alternativa actual. |
| [132](ej0.py#L132) | Toma esta rama si `len(linea) < 84` se cumple. |
| [133](ej0.py#L133) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [134](ej0.py#L134) | Guarda `int(linea[0:0 + 12])` en `numero`. |
| [135](ej0.py#L135) | Toma esta rama si `numero <= 0` se cumple. |
| [136](ej0.py#L136) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [137](ej0.py#L137) | Guarda `numero` en `ventas[totalVentas].recibo`. |
| [138](ej0.py#L138) | Guarda `quitarEspacios(linea[12:12 + 27])` en `ventas[totalVentas].usuario`. |
| [139](ej0.py#L139) | Guarda `quitarEspacios(linea[39:39 + 30])` en `ventas[totalVentas].cliente`. |
| [140](ej0.py#L140) | Guarda `quitarEspacios(linea[69:69 + 14])` en `ventas[totalVentas].fecha`. |
| [141](ej0.py#L141) | Guarda `float(linea[83:])` en `ventas[totalVentas].total`. |
| [142](ej0.py#L142) | Añade al valor anterior de `totalVentas` la expresión `1`. |
| [143](ej0.py#L143) | Toma esta rama si `archivo is not None` se cumple. |
| [144](ej0.py#L144) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [145](ej0.py#L145) | Termina aquí la función y devuelve `True`. |

<a id="ej0-l147"></a>

| Línea | Qué hace |
|---:|---|
| [147](ej0.py#L147) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [148](ej0.py#L148) | Imprime `"\n===================================="`. |
| [149](ej0.py#L149) | Imprime `"       ACCESORIOS MASHIAJ"`. |
| [150](ej0.py#L150) | Imprime `"         CUADRE DE VENTAS"`. |
| [151](ej0.py#L151) | Imprime `"===================================="`. |
| [152](ej0.py#L152) | Imprime `"1. Cuadre general de ventas"`. |
| [153](ej0.py#L153) | Imprime `"2. Cuadre de ventas por fecha"`. |
| [154](ej0.py#L154) | Imprime `"0. Salir"`. |

<a id="ej0-l156"></a>

| Línea | Qué hace |
|---:|---|
| [156](ej0.py#L156) | Define `mostrarCuadre` con los parámetros `fechaFiltro`. El cuerpo se ejecuta al invocarla. |
| [157](ej0.py#L157) | Guarda `0` en `totalGeneral`. |
| [158](ej0.py#L158) | Guarda `0` en `cantidadGeneral`. |
| [159](ej0.py#L159) | Imprime `"\n====================================================="`. |
| [160](ej0.py#L160) | Imprime `"             REPORTE DE VENTAS"`. |
| [161](ej0.py#L161) | Imprime `"====================================================="`. |
| [162](ej0.py#L162) | Toma esta rama si `fechaFiltro == ""` se cumple. |
| [163](ej0.py#L163) | Imprime `"Periodo: Todas las fechas"`. |
| [164](ej0.py#L164) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [165](ej0.py#L165) | Imprime `f"Fecha consultada: {fechaFiltro}"`. |
| [167](ej0.py#L167) | Recorre `i in range(0, totalVentas)`; el límite final de `range` queda fuera del recorrido. |
| [169](ej0.py#L169) | Toma esta rama si `fechaFiltro != "") and (ventas[i].fecha != fechaFiltro` se cumple. |
| [170](ej0.py#L170) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [172](ej0.py#L172) | Guarda `False` en `repetido`. |
| [173](ej0.py#L173) | Recorre `j in range(0, i)`; el límite final de `range` queda fuera del recorrido. |
| [174](ej0.py#L174) | Toma esta rama si `ventas[j].usuario == ventas[i].usuario) and ((fechaFiltro == "") or (ventas[j].fecha == fechaFiltro)` se cumple. |
| [175](ej0.py#L175) | Guarda `True` en `repetido`. |
| [176](ej0.py#L176) | Sale del ciclo o de la alternativa actual. |
| [177](ej0.py#L177) | Toma esta rama si `repetido` se cumple. |
| [178](ej0.py#L178) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [179](ej0.py#L179) | Guarda `0` en `totalUsuario`. |
| [180](ej0.py#L180) | Guarda `0` en `cantidadUsuario`. |
| [181](ej0.py#L181) | Imprime `"\n-----------------------------------------------------"`. |
| [182](ej0.py#L182) | Imprime `f"VENDEDOR: {ventas[i].usuario}"`. |
| [183](ej0.py#L183) | Imprime `"-----------------------------------------------------"`. |
| [184](ej0.py#L184) | Imprime `f"{"Recibo":<10}{"Cliente":<25}{"Fecha":<14}{"Total":>12}"`. |
| [185](ej0.py#L185) | Imprime `"-----------------------------------------------------"`. |
| [187](ej0.py#L187) | Recorre `j in range(0, totalVentas)`; el límite final de `range` queda fuera del recorrido. |
| [188](ej0.py#L188) | Toma esta rama si `ventas[j].usuario == ventas[i].usuario) and ((fechaFiltro == "") or (ventas[j].fecha == fechaFiltro)` se cumple. |
| [189](ej0.py#L189) | Imprime `f"{ventas[j].recibo:<10}{ventas[j].cliente:<25}{ventas[j].fecha:<14}{ventas[j].total:>12.2f}"`. |
| [190](ej0.py#L190) | Añade al valor anterior de `totalUsuario` la expresión `ventas[j].total`. |
| [191](ej0.py#L191) | Añade al valor anterior de `cantidadUsuario` la expresión `1`. |
| [192](ej0.py#L192) | Imprime `"-----------------------------------------------------"`. |
| [193](ej0.py#L193) | Imprime `f"Cantidad de ventas: {cantidadUsuario}"`. |
| [194](ej0.py#L194) | Imprime `f"TOTAL DEL VENDEDOR: RD$ {totalUsuario:.2f}"`. |
| [196](ej0.py#L196) | Añade al valor anterior de `totalGeneral` la expresión `totalUsuario`. |
| [197](ej0.py#L197) | Añade al valor anterior de `cantidadGeneral` la expresión `cantidadUsuario`. |
| [199](ej0.py#L199) | Imprime `"\n====================================================="`. |
| [200](ej0.py#L200) | Imprime `"            CUADRE GENERAL"`. |
| [201](ej0.py#L201) | Imprime `"====================================================="`. |
| [202](ej0.py#L202) | Imprime `f"Total de ventas realizadas: {cantidadGeneral}"`. |
| [203](ej0.py#L203) | Imprime `f"TOTAL GENERAL RECAUDADO: RD$ {totalGeneral:.2f}"`. |
| [204](ej0.py#L204) | Imprime `"====================================================="`. |
| [205](ej0.py#L205) | Toma esta rama si `cantidadGeneral == 0` se cumple. |
| [206](ej0.py#L206) | Imprime `"No se encontraron ventas para esta consulta."`. |
| [209](ej0.py#L209) | Guarda `""` en `pendiente`. |

Líneas [211–217](ej0.py#L211): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](AccMashEtapa6.py#L399); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa6-l399).

Líneas [218–225](ej0.py#L218): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](AccMashEtapa6.py#L406); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa6-l406).

Líneas [226–235](ej0.py#L226): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](AccMashEtapa6.py#L414); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa6-l414).

<a id="ej0-l236"></a>

| Línea | Qué hace |
|---:|---|
| [236](ej0.py#L236) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [237](ej0.py#L237) | Guarda `leer_caracter()` en `inicial`. |
| [238](ej0.py#L238) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [239](ej0.py#L239) | Termina aquí la función y devuelve `""`. |
| [240](ej0.py#L240) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="ej0-l242"></a>

| Línea | Qué hace |
|---:|---|
| [242](ej0.py#L242) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [243](ej0.py#L243) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="ej0-l245"></a>

| Línea | Qué hace |
|---:|---|
| [245](ej0.py#L245) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [246](ej0.py#L246) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [247](ej0.py#L247) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

<a id="ej0-l249"></a>

| Línea | Qué hace |
|---:|---|
| [249](ej0.py#L249) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [250](ej0.py#L250) | Intenta la operación que puede fallar. |
| [251](ej0.py#L251) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [252](ej0.py#L252) | Define qué ocurre en la ruta `except OSError`. |
| [253](ej0.py#L253) | Termina aquí la función y devuelve `None`. |

<a id="ej0-l255"></a>

| Línea | Qué hace |
|---:|---|
| [255](ej0.py#L255) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [256](ej0.py#L256) | Ejecuta el programa principal y entrega su código de salida al sistema. |
