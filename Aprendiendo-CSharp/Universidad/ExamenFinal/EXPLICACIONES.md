# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [AccMashEtapa6.cs](AccMashEtapa6.cs)

Sigue validarUsuario, cargarMenu, mostrarNegocio, mostrarMenu, obtenerPerfume en el programa y observa la salida «Usuario».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/AccMashEtapa6.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 3 1 0 2 0 ↵ Ana Ruiz ↵ 000`.

<a id="accmashetapa6-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](AccMashEtapa6.cs#L2) | Habilita los tipos de `System`. |
| [3](AccMashEtapa6.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](AccMashEtapa6.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](AccMashEtapa6.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](AccMashEtapa6.cs#L8) | Guarda `20` en `MAX_PRODUCTOS`. |
| [9](AccMashEtapa6.cs#L9) | Guarda `Enumerable.Repeat("", MAX_PRODUCTOS).ToArray()` en `nombresPerfumes`. |
| [10](AccMashEtapa6.cs#L10) | Guarda `new double[MAX_PRODUCTOS]` en `preciosPerfumes`. |
| [11](AccMashEtapa6.cs#L11) | Guarda `0` en `totalProductos`. |
| [12](AccMashEtapa6.cs#L12) | Guarda `""` en `usuarioActivo`. |
| [13](AccMashEtapa6.cs#L13) | Guarda `""` en `perfilActivo`. |

<a id="accmashetapa6-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](AccMashEtapa6.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](AccMashEtapa6.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](AccMashEtapa6.cs#L18) | Guarda `0` en `opcion`. |
| [19](AccMashEtapa6.cs#L19) | Guarda `0` en `cantidad`. |
| [21](AccMashEtapa6.cs#L21) | Guarda `""` en `nombreCliente`. |
| [22](AccMashEtapa6.cs#L22) | Guarda `""` en `telefonoCliente`. |
| [24](AccMashEtapa6.cs#L24) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [26](AccMashEtapa6.cs#L26) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [28](AccMashEtapa6.cs#L28) | Termina aquí la función y devuelve `0`. |
| [31](AccMashEtapa6.cs#L31) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [33](AccMashEtapa6.cs#L33) | Termina aquí la función y devuelve `0`. |
| [35](AccMashEtapa6.cs#L35) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [37](AccMashEtapa6.cs#L37) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [38](AccMashEtapa6.cs#L38) | Imprime `$"Perfil: {perfilActivo}"`. |
| [39](AccMashEtapa6.cs#L39) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [41](AccMashEtapa6.cs#L41) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [42](AccMashEtapa6.cs#L42) | Muestra sin cambiar de línea `$"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [43](AccMashEtapa6.cs#L43) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [45](AccMashEtapa6.cs#L45) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > totalProductos)` se cumple. |
| [47](AccMashEtapa6.cs#L47) | Muestra sin cambiar de línea `$"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [48](AccMashEtapa6.cs#L48) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [50](AccMashEtapa6.cs#L50) | Toma esta rama si `opcion != 0` se cumple. |
| [52](AccMashEtapa6.cs#L52) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [53](AccMashEtapa6.cs#L53) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [54](AccMashEtapa6.cs#L54) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [55](AccMashEtapa6.cs#L55) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [57](AccMashEtapa6.cs#L57) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [59](AccMashEtapa6.cs#L59) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [60](AccMashEtapa6.cs#L60) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [63](AccMashEtapa6.cs#L63) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [64](AccMashEtapa6.cs#L64) | Imprime `"\nProducto agregado a su pedido."`. |
| [65](AccMashEtapa6.cs#L65) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [68](AccMashEtapa6.cs#L68) | Repite el bloque mientras `opcion != 0` se cumple. |
| [70](AccMashEtapa6.cs#L70) | Guarda `0` en `totalUnidades`. |
| [71](AccMashEtapa6.cs#L71) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [73](AccMashEtapa6.cs#L73) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [75](AccMashEtapa6.cs#L75) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [77](AccMashEtapa6.cs#L77) | Imprime `"\nNo se realizo ninguna compra."`. |
| [78](AccMashEtapa6.cs#L78) | Termina aquí la función y devuelve `0`. |
| [81](AccMashEtapa6.cs#L81) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [82](AccMashEtapa6.cs#L82) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [83](AccMashEtapa6.cs#L83) | Lee una línea completa para `nombreCliente`. |
| [84](AccMashEtapa6.cs#L84) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [85](AccMashEtapa6.cs#L85) | Lee una línea completa para `telefonoCliente`. |
| [87](AccMashEtapa6.cs#L87) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [88](AccMashEtapa6.cs#L88) | Guarda `obtenerFecha()` en `fecha`. |
| [90](AccMashEtapa6.cs#L90) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [92](AccMashEtapa6.cs#L92) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [94](AccMashEtapa6.cs#L94) | Termina aquí la función y devuelve `0`. |
| [97](AccMashEtapa6.cs#L97) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [99](AccMashEtapa6.cs#L99) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [101](AccMashEtapa6.cs#L101) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [102](AccMashEtapa6.cs#L102) | Termina aquí la función y devuelve `0`. |

<a id="accmashetapa6-l105"></a>

| Línea | Qué hace |
|---:|---|
| [105](AccMashEtapa6.cs#L105) | Define `validarUsuario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [107](AccMashEtapa6.cs#L107) | Guarda `""` en `Usuario`. |
| [108](AccMashEtapa6.cs#L108) | Guarda `""` en `Clave`. |
| [109](AccMashEtapa6.cs#L109) | Guarda `""` en `usuarioGuardado`. |
| [110](AccMashEtapa6.cs#L110) | Guarda `""` en `claveGuardada`. |
| [111](AccMashEtapa6.cs#L111) | Guarda `""` en `perfilGuardado`. |
| [112](AccMashEtapa6.cs#L112) | Muestra sin cambiar de línea `"\nIntroduzca su Usuario: "`. |
| [113](AccMashEtapa6.cs#L113) | Lee una línea completa para `Usuario`. |
| [114](AccMashEtapa6.cs#L114) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [115](AccMashEtapa6.cs#L115) | Lee una línea completa para `Clave`. |
| [117](AccMashEtapa6.cs#L117) | Guarda `Abrir_r("usuarios.txt")` en `archivo`. |
| [118](AccMashEtapa6.cs#L118) | Toma esta rama si `archivo == null` se cumple. |
| [120](AccMashEtapa6.cs#L120) | Imprime `"Error al abrir el archivo usuarios.txt"`. |
| [121](AccMashEtapa6.cs#L121) | Termina aquí la función y devuelve `false`. |
| [124](AccMashEtapa6.cs#L124) | Repite el bloque mientras `true` se cumple. |
| [126](AccMashEtapa6.cs#L126) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [127](AccMashEtapa6.cs#L127) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [129](AccMashEtapa6.cs#L129) | Guarda `lineaLeida1` en `usuarioGuardado`. |
| [131](AccMashEtapa6.cs#L131) | Toma esta rama si `lineaLeida1 == null` se cumple. |
| [133](AccMashEtapa6.cs#L133) | Sale del ciclo o de la alternativa actual. |
| [136](AccMashEtapa6.cs#L136) | Toma esta rama si `usuarioGuardado != ""` se cumple. |
| [138](AccMashEtapa6.cs#L138) | Guarda `archivo?.ReadLine()` en `lineaLeida2`. |
| [139](AccMashEtapa6.cs#L139) | Toma esta rama si `lineaLeida2 != null` se cumple. |
| [141](AccMashEtapa6.cs#L141) | Guarda `lineaLeida2` en `claveGuardada`. |
| [143](AccMashEtapa6.cs#L143) | Toma esta rama si `lineaLeida2 == null` se cumple. |
| [145](AccMashEtapa6.cs#L145) | Sale del ciclo o de la alternativa actual. |
| [148](AccMashEtapa6.cs#L148) | Guarda `archivo?.ReadLine()` en `lineaLeida3`. |
| [149](AccMashEtapa6.cs#L149) | Toma esta rama si `lineaLeida3 != null` se cumple. |
| [151](AccMashEtapa6.cs#L151) | Guarda `lineaLeida3` en `perfilGuardado`. |
| [153](AccMashEtapa6.cs#L153) | Toma esta rama si `lineaLeida3 == null` se cumple. |
| [155](AccMashEtapa6.cs#L155) | Guarda `""` en `perfilGuardado`. |
| [157](AccMashEtapa6.cs#L157) | Toma esta rama si `perfilGuardado == ""` se cumple. |
| [159](AccMashEtapa6.cs#L159) | Guarda `"Vendedor"` en `perfilGuardado`. |
| [162](AccMashEtapa6.cs#L162) | Toma esta rama si `(Usuario == usuarioGuardado) && (Clave == claveGuardada)` se cumple. |
| [164](AccMashEtapa6.cs#L164) | Guarda `usuarioGuardado` en `usuarioActivo`. |
| [165](AccMashEtapa6.cs#L165) | Guarda `perfilGuardado` en `perfilActivo`. |
| [166](AccMashEtapa6.cs#L166) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [167](AccMashEtapa6.cs#L167) | Imprime `"\nAcceso exitoso."`. |
| [168](AccMashEtapa6.cs#L168) | Termina aquí la función y devuelve `true`. |
| [172](AccMashEtapa6.cs#L172) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [173](AccMashEtapa6.cs#L173) | Imprime `"\nUsuario o clave incorrectos. Acceso denegado."`. |
| [174](AccMashEtapa6.cs#L174) | Termina aquí la función y devuelve `false`. |

<a id="accmashetapa6-l177"></a>

| Línea | Qué hace |
|---:|---|
| [177](AccMashEtapa6.cs#L177) | Define `cargarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [179](AccMashEtapa6.cs#L179) | Guarda `Abrir_r("menu.txt")` en `archivo`. |
| [180](AccMashEtapa6.cs#L180) | Toma esta rama si `archivo == null` se cumple. |
| [182](AccMashEtapa6.cs#L182) | Imprime `"Error al abrir el archivo menu.txt"`. |
| [183](AccMashEtapa6.cs#L183) | Termina aquí la función y devuelve `false`. |
| [186](AccMashEtapa6.cs#L186) | Repite el bloque mientras `true` se cumple. |
| [188](AccMashEtapa6.cs#L188) | Guarda `totalProductos < MAX_PRODUCTOS` en `condicion5`. |
| [189](AccMashEtapa6.cs#L189) | Toma esta rama si `condicion5` se cumple. |
| [191](AccMashEtapa6.cs#L191) | Guarda `archivo?.ReadLine()` en `lineaLeida4`. |
| [192](AccMashEtapa6.cs#L192) | Toma esta rama si `lineaLeida4 != null` se cumple. |
| [194](AccMashEtapa6.cs#L194) | Guarda `lineaLeida4` en `nombresPerfumes[totalProductos]`. |
| [196](AccMashEtapa6.cs#L196) | Guarda `lineaLeida4 != null` en `condicion5`. |
| [198](AccMashEtapa6.cs#L198) | Toma esta rama si `!(condicion5)` se cumple. |
| [200](AccMashEtapa6.cs#L200) | Sale del ciclo o de la alternativa actual. |
| [203](AccMashEtapa6.cs#L203) | Toma esta rama si `nombresPerfumes[totalProductos] == ""` se cumple. |
| [205](AccMashEtapa6.cs#L205) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [208](AccMashEtapa6.cs#L208) | Guarda `true` en `datoValido6`. |
| [209](AccMashEtapa6.cs#L209) | Intenta la operación que puede fallar. |
| [211](AccMashEtapa6.cs#L211) | Guarda `double.Parse(PalabraArchivo(archivo))` en `preciosPerfumes[totalProductos]`. |
| [213](AccMashEtapa6.cs#L213) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [215](AccMashEtapa6.cs#L215) | Guarda `false` en `datoValido6`. |
| [217](AccMashEtapa6.cs#L217) | Toma esta rama si `(!(datoValido6)) \|\| (preciosPerfumes[totalProductos] <= 0)` se cumple. |
| [219](AccMashEtapa6.cs#L219) | Imprime `"Error en los datos del archivo menu.txt"`. |
| [220](AccMashEtapa6.cs#L220) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [221](AccMashEtapa6.cs#L221) | Termina aquí la función y devuelve `false`. |
| [223](AccMashEtapa6.cs#L223) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [224](AccMashEtapa6.cs#L224) | Incrementa `totalProductos` en una unidad. |
| [226](AccMashEtapa6.cs#L226) | Toma esta rama si `totalProductos == MAX_PRODUCTOS` se cumple. |
| [228](AccMashEtapa6.cs#L228) | Guarda `""` en `extra`. |
| [230](AccMashEtapa6.cs#L230) | Repite el bloque mientras `true` se cumple. |
| [232](AccMashEtapa6.cs#L232) | Guarda `archivo?.ReadLine()` en `lineaLeida7`. |
| [233](AccMashEtapa6.cs#L233) | Toma esta rama si `lineaLeida7 != null` se cumple. |
| [235](AccMashEtapa6.cs#L235) | Guarda `lineaLeida7` en `extra`. |
| [237](AccMashEtapa6.cs#L237) | Toma esta rama si `lineaLeida7 == null` se cumple. |
| [239](AccMashEtapa6.cs#L239) | Sale del ciclo o de la alternativa actual. |
| [241](AccMashEtapa6.cs#L241) | Toma esta rama si `extra != ""` se cumple. |
| [243](AccMashEtapa6.cs#L243) | Imprime `$"Error: menu.txt permite un maximo de {MAX_PRODUCTOS} productos."`. |
| [244](AccMashEtapa6.cs#L244) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [245](AccMashEtapa6.cs#L245) | Termina aquí la función y devuelve `false`. |
| [249](AccMashEtapa6.cs#L249) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [250](AccMashEtapa6.cs#L250) | Toma esta rama si `totalProductos == 0` se cumple. |
| [252](AccMashEtapa6.cs#L252) | Imprime `"El archivo menu.txt no contiene productos."`. |
| [253](AccMashEtapa6.cs#L253) | Termina aquí la función y devuelve `false`. |
| [255](AccMashEtapa6.cs#L255) | Termina aquí la función y devuelve `true`. |

<a id="accmashetapa6-l258"></a>

| Línea | Qué hace |
|---:|---|
| [258](AccMashEtapa6.cs#L258) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [260](AccMashEtapa6.cs#L260) | Imprime `"==============================================================="`. |
| [261](AccMashEtapa6.cs#L261) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [262](AccMashEtapa6.cs#L262) | Imprime `"                     Tu perfumeria preferida"`. |
| [263](AccMashEtapa6.cs#L263) | Imprime `"==============================================================="`. |

<a id="accmashetapa6-l266"></a>

| Línea | Qué hace |
|---:|---|
| [266](AccMashEtapa6.cs#L266) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [268](AccMashEtapa6.cs#L268) | Imprime `"\n                      MENU DE PERFUMES\n"`. |
| [269](AccMashEtapa6.cs#L269) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [270](AccMashEtapa6.cs#L270) | Imprime `$"\| {"Opcion",-6} \| {"Perfume",-40} \| {"Precio RD$",10} \|"`. |
| [271](AccMashEtapa6.cs#L271) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [272](AccMashEtapa6.cs#L272) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i <= totalProductos; i++`. |
| [274](AccMashEtapa6.cs#L274) | Imprime `$"\| {i,-6} \| {obtenerPerfume(i),-40} \| {obtenerPrecio(i),10:F2} \|"`. |
| [276](AccMashEtapa6.cs#L276) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [277](AccMashEtapa6.cs#L277) | Imprime `"0. Finalizar compra"`. |

<a id="accmashetapa6-l280"></a>

| Línea | Qué hace |
|---:|---|
| [280](AccMashEtapa6.cs#L280) | Define `obtenerPerfume` con los parámetros `int opcion`. El cuerpo se ejecuta al invocarla. |
| [282](AccMashEtapa6.cs#L282) | Toma esta rama si `(opcion >= 1) && (opcion <= totalProductos)` se cumple. |
| [284](AccMashEtapa6.cs#L284) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [286](AccMashEtapa6.cs#L286) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="accmashetapa6-l289"></a>

| Línea | Qué hace |
|---:|---|
| [289](AccMashEtapa6.cs#L289) | Define `obtenerPrecio` con los parámetros `int opcion`. El cuerpo se ejecuta al invocarla. |
| [291](AccMashEtapa6.cs#L291) | Toma esta rama si `(opcion >= 1) && (opcion <= totalProductos)` se cumple. |
| [293](AccMashEtapa6.cs#L293) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [295](AccMashEtapa6.cs#L295) | Termina aquí la función y devuelve `0`. |

<a id="accmashetapa6-l298"></a>

| Línea | Qué hace |
|---:|---|
| [298](AccMashEtapa6.cs#L298) | Define `calcularITBIS` con los parámetros `double subtotal`. El cuerpo se ejecuta al invocarla. |
| [300](AccMashEtapa6.cs#L300) | Guarda `0` en `itbis`. |
| [301](AccMashEtapa6.cs#L301) | Guarda `subtotal * 0.18` en `itbis`. |
| [302](AccMashEtapa6.cs#L302) | Termina aquí la función y devuelve `itbis`. |

<a id="accmashetapa6-l305"></a>

| Línea | Qué hace |
|---:|---|
| [305](AccMashEtapa6.cs#L305) | Define `calcularTotalVenta` con los parámetros `int[] cantidades`. El cuerpo se ejecuta al invocarla. |
| [307](AccMashEtapa6.cs#L307) | Guarda `0` en `subtotal`. |
| [308](AccMashEtapa6.cs#L308) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [310](AccMashEtapa6.cs#L310) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [312](AccMashEtapa6.cs#L312) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="accmashetapa6-l315"></a>

| Línea | Qué hace |
|---:|---|
| [315](AccMashEtapa6.cs#L315) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [317](AccMashEtapa6.cs#L317) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

<a id="accmashetapa6-l320"></a>

| Línea | Qué hace |
|---:|---|
| [320](AccMashEtapa6.cs#L320) | Define `obtenerNumeroRecibo` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [322](AccMashEtapa6.cs#L322) | Guarda `Abrir_r("ventas.txt")` en `archivo`. |
| [323](AccMashEtapa6.cs#L323) | Guarda `0` en `ultimoRecibo`. |
| [324](AccMashEtapa6.cs#L324) | Guarda `0` en `numero`. |
| [325](AccMashEtapa6.cs#L325) | Guarda `""` en `linea`. |
| [326](AccMashEtapa6.cs#L326) | Toma esta rama si `archivo != null` se cumple. |
| [329](AccMashEtapa6.cs#L329) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [330](AccMashEtapa6.cs#L330) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [332](AccMashEtapa6.cs#L332) | Repite el bloque mientras `true` se cumple. |
| [334](AccMashEtapa6.cs#L334) | Guarda `true` en `datoValido8`. |
| [335](AccMashEtapa6.cs#L335) | Intenta la operación que puede fallar. |
| [337](AccMashEtapa6.cs#L337) | Guarda `int.Parse(PalabraArchivo(archivo))` en `numero`. |
| [339](AccMashEtapa6.cs#L339) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [341](AccMashEtapa6.cs#L341) | Guarda `false` en `datoValido8`. |
| [343](AccMashEtapa6.cs#L343) | Toma esta rama si `!(datoValido8)` se cumple. |
| [345](AccMashEtapa6.cs#L345) | Sale del ciclo o de la alternativa actual. |
| [347](AccMashEtapa6.cs#L347) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [348](AccMashEtapa6.cs#L348) | Toma esta rama si `numero > ultimoRecibo` se cumple. |
| [350](AccMashEtapa6.cs#L350) | Guarda `numero` en `ultimoRecibo`. |
| [353](AccMashEtapa6.cs#L353) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [355](AccMashEtapa6.cs#L355) | Termina aquí la función y devuelve `ultimoRecibo + 1`. |

<a id="accmashetapa6-l358"></a>

| Línea | Qué hace |
|---:|---|
| [358](AccMashEtapa6.cs#L358) | Define `guardarVenta` con los parámetros `int numeroRecibo, string nombreCliente, string fecha, double totalVenta`. El cuerpo se ejecuta al invocarla. |
| [360](AccMashEtapa6.cs#L360) | Guarda `true` en `archivoVacio`. |
| [361](AccMashEtapa6.cs#L361) | Guarda `""` en `primeraLinea`. |
| [363](AccMashEtapa6.cs#L363) | Guarda `Abrir_r("ventas.txt")` en `lectura`. |
| [364](AccMashEtapa6.cs#L364) | Toma esta rama si `lectura != null` se cumple. |
| [366](AccMashEtapa6.cs#L366) | Guarda `lectura?.ReadLine()` en `lineaLeida9`. |
| [367](AccMashEtapa6.cs#L367) | Toma esta rama si `lineaLeida9 != null` se cumple. |
| [369](AccMashEtapa6.cs#L369) | Guarda `lineaLeida9` en `primeraLinea`. |
| [371](AccMashEtapa6.cs#L371) | Toma esta rama si `lineaLeida9 != null` se cumple. |
| [373](AccMashEtapa6.cs#L373) | Guarda `false` en `archivoVacio`. |
| [375](AccMashEtapa6.cs#L375) | Ejecuta `lectura?.Dispose()` con los valores disponibles en este punto. |
| [378](AccMashEtapa6.cs#L378) | Guarda `Abrir_a("ventas.txt")` en `archivo`. |
| [379](AccMashEtapa6.cs#L379) | Toma esta rama si `archivo == null` se cumple. |
| [381](AccMashEtapa6.cs#L381) | Imprime `"Error al abrir el archivo ventas.txt"`. |
| [382](AccMashEtapa6.cs#L382) | Termina aquí la función y devuelve `false`. |
| [385](AccMashEtapa6.cs#L385) | Toma esta rama si `archivoVacio` se cumple. |
| [387](AccMashEtapa6.cs#L387) | Ejecuta `archivo!.Write($"{"Recibo",-12}{"Usuario (perfil)",-27}{"Nombre del cliente",-30}{"Fecha",-14}Total con ITBIS\n")` con los valores disponibles en este punto. |
| [388](AccMashEtapa6.cs#L388) | Ejecuta `archivo!.Write("------------------------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [391](AccMashEtapa6.cs#L391) | Guarda `usuarioActivo + " (" + perfilActivo + ")"` en `usuarioPerfil`. |
| [392](AccMashEtapa6.cs#L392) | Ejecuta `archivo!.Write($"{numeroRecibo,-12}{usuarioPerfil,-27}{nombreCliente,-30}{fecha,-14}{totalVenta:F2}\n")` con los valores disponibles en este punto. |
| [393](AccMashEtapa6.cs#L393) | Guarda `archivo != null` en `guardado`. |
| [394](AccMashEtapa6.cs#L394) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [395](AccMashEtapa6.cs#L395) | Toma esta rama si `!(guardado)` se cumple. |
| [397](AccMashEtapa6.cs#L397) | Imprime `"Error al guardar la venta en ventas.txt"`. |
| [398](AccMashEtapa6.cs#L398) | Termina aquí la función y devuelve `false`. |
| [400](AccMashEtapa6.cs#L400) | Imprime `$"\nVenta No. {numeroRecibo} registrada en ventas.txt"`. |
| [401](AccMashEtapa6.cs#L401) | Termina aquí la función y devuelve `true`. |

<a id="accmashetapa6-l404"></a>

| Línea | Qué hace |
|---:|---|
| [404](AccMashEtapa6.cs#L404) | Define `mostrarFactura` con los parámetros `int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha`. El cuerpo se ejecuta al invocarla. |
| [406](AccMashEtapa6.cs#L406) | Guarda `0` en `subtotal`. |
| [407](AccMashEtapa6.cs#L407) | Guarda `0` en `itbis`. |
| [408](AccMashEtapa6.cs#L408) | Guarda `0` en `totalGeneral`. |
| [409](AccMashEtapa6.cs#L409) | Guarda `0` en `importe`. |
| [410](AccMashEtapa6.cs#L410) | Guarda `0` en `totalUnidades`. |
| [411](AccMashEtapa6.cs#L411) | Imprime `"\n\n========================================================================"`. |
| [412](AccMashEtapa6.cs#L412) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [413](AccMashEtapa6.cs#L413) | Imprime `"                         FACTURA DE COMPRA"`. |
| [414](AccMashEtapa6.cs#L414) | Imprime `"========================================================================"`. |
| [416](AccMashEtapa6.cs#L416) | Imprime `$"Numero de recibo: {numeroRecibo}"`. |
| [417](AccMashEtapa6.cs#L417) | Imprime `$"Fecha: {fecha}"`. |
| [418](AccMashEtapa6.cs#L418) | Imprime `$"Usuario: {usuarioActivo}"`. |
| [419](AccMashEtapa6.cs#L419) | Imprime `$"Perfil: {perfilActivo}"`. |
| [421](AccMashEtapa6.cs#L421) | Imprime `$"Nombre del cliente: {nombreCliente}"`. |
| [422](AccMashEtapa6.cs#L422) | Imprime `$"Numero de telefono: {telefonoCliente}"`. |
| [423](AccMashEtapa6.cs#L423) | Termina la línea de salida. |
| [424](AccMashEtapa6.cs#L424) | Imprime `$"{"Perfume",-36}{"Cantidad",10}{"Precio",12}{"Importe",14}"`. |
| [425](AccMashEtapa6.cs#L425) | Imprime `"------------------------------------------------------------------------"`. |
| [427](AccMashEtapa6.cs#L427) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [430](AccMashEtapa6.cs#L430) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [432](AccMashEtapa6.cs#L432) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [433](AccMashEtapa6.cs#L433) | Imprime `$"{obtenerPerfume(i + 1),-36}{cantidades[i],10}{obtenerPrecio(i + 1),12:F2}{importe,14:F2}"`. |
| [434](AccMashEtapa6.cs#L434) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [435](AccMashEtapa6.cs#L435) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [439](AccMashEtapa6.cs#L439) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [441](AccMashEtapa6.cs#L441) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [442](AccMashEtapa6.cs#L442) | Imprime `"------------------------------------------------------------------------"`. |
| [443](AccMashEtapa6.cs#L443) | Imprime `$"Total de unidades: {totalUnidades}"`. |
| [444](AccMashEtapa6.cs#L444) | Imprime `$"Subtotal: RD$ {subtotal:F2}"`. |
| [445](AccMashEtapa6.cs#L445) | Imprime `$"ITBIS (18%): RD$ {itbis:F2}"`. |
| [446](AccMashEtapa6.cs#L446) | Imprime `"------------------------------------------------------------------------"`. |
| [447](AccMashEtapa6.cs#L447) | Imprime `$"TOTAL GENERAL: RD$ {totalGeneral:F2}"`. |
| [448](AccMashEtapa6.cs#L448) | Imprime `"========================================================================"`. |
| [449](AccMashEtapa6.cs#L449) | Imprime `"Gracias por comprar en Accesorios Mashiaj."`. |

<a id="accmashetapa6-l452"></a>

| Línea | Qué hace |
|---:|---|
| [452](AccMashEtapa6.cs#L452) | Define `guardarRecibo` con los parámetros `int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha`. El cuerpo se ejecuta al invocarla. |
| [455](AccMashEtapa6.cs#L455) | Guarda `Abrir_w("recibo.txt")` en `archivo`. |
| [457](AccMashEtapa6.cs#L457) | Toma esta rama si `archivo == null` se cumple. |
| [459](AccMashEtapa6.cs#L459) | Imprime `"Error al abrir el archivo recibo.txt"`. |
| [460](AccMashEtapa6.cs#L460) | Termina aquí la función. |
| [462](AccMashEtapa6.cs#L462) | Guarda `0` en `subtotal`. |
| [463](AccMashEtapa6.cs#L463) | Guarda `0` en `itbis`. |
| [464](AccMashEtapa6.cs#L464) | Guarda `0` en `totalGeneral`. |
| [465](AccMashEtapa6.cs#L465) | Guarda `0` en `importe`. |
| [466](AccMashEtapa6.cs#L466) | Guarda `0` en `totalUnidades`. |
| [468](AccMashEtapa6.cs#L468) | Guarda `\n")` en `archivo!.Write("\n\n==============================================================`. |
| [469](AccMashEtapa6.cs#L469) | Ejecuta `archivo!.Write("                       ACCESORIOS MASHIAJ\n")` con los valores disponibles en este punto. |
| [470](AccMashEtapa6.cs#L470) | Ejecuta `archivo!.Write("                         FACTURA DE COMPRA\n")` con los valores disponibles en este punto. |
| [471](AccMashEtapa6.cs#L471) | Guarda `\n")` en `archivo!.Write("==============================================================`. |
| [473](AccMashEtapa6.cs#L473) | Ejecuta `archivo!.Write($"Numero de recibo: {numeroRecibo}\n")` con los valores disponibles en este punto. |
| [474](AccMashEtapa6.cs#L474) | Ejecuta `archivo!.Write($"Fecha: {fecha}\n")` con los valores disponibles en este punto. |
| [475](AccMashEtapa6.cs#L475) | Ejecuta `archivo!.Write($"Usuario: {usuarioActivo}\n")` con los valores disponibles en este punto. |
| [476](AccMashEtapa6.cs#L476) | Ejecuta `archivo!.Write($"Perfil: {perfilActivo}\n")` con los valores disponibles en este punto. |
| [478](AccMashEtapa6.cs#L478) | Ejecuta `archivo!.Write($"Nombre del cliente: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [479](AccMashEtapa6.cs#L479) | Ejecuta `archivo!.Write($"Numero de telefono: {telefonoCliente}\n")` con los valores disponibles en este punto. |
| [480](AccMashEtapa6.cs#L480) | Ejecuta `archivo!.Write("\n")` con los valores disponibles en este punto. |
| [481](AccMashEtapa6.cs#L481) | Ejecuta `archivo!.Write($"{"Perfume",-36}{"Cantidad",10}{"Precio",12}{"Importe",14}\n")` con los valores disponibles en este punto. |
| [482](AccMashEtapa6.cs#L482) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [484](AccMashEtapa6.cs#L484) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [487](AccMashEtapa6.cs#L487) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [489](AccMashEtapa6.cs#L489) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [490](AccMashEtapa6.cs#L490) | Ejecuta `archivo!.Write($"{obtenerPerfume(i + 1),-36}{cantidades[i],10}{obtenerPrecio(i + 1),12:F2}{importe,14:F2}\n")` con los valores disponibles en este punto. |
| [491](AccMashEtapa6.cs#L491) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [492](AccMashEtapa6.cs#L492) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [496](AccMashEtapa6.cs#L496) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [498](AccMashEtapa6.cs#L498) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [499](AccMashEtapa6.cs#L499) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [500](AccMashEtapa6.cs#L500) | Ejecuta `archivo!.Write($"Total de unidades: {totalUnidades}\n")` con los valores disponibles en este punto. |
| [501](AccMashEtapa6.cs#L501) | Ejecuta `archivo!.Write($"Subtotal: RD$ {subtotal:F2}\n")` con los valores disponibles en este punto. |
| [502](AccMashEtapa6.cs#L502) | Ejecuta `archivo!.Write($"ITBIS (18%): RD$ {itbis:F2}\n")` con los valores disponibles en este punto. |
| [503](AccMashEtapa6.cs#L503) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [504](AccMashEtapa6.cs#L504) | Ejecuta `archivo!.Write($"TOTAL GENERAL: RD$ {totalGeneral:F2}\n")` con los valores disponibles en este punto. |
| [505](AccMashEtapa6.cs#L505) | Guarda `\n")` en `archivo!.Write("==============================================================`. |
| [506](AccMashEtapa6.cs#L506) | Ejecuta `archivo!.Write("Gracias por comprar en Accesorios Mashiaj.\n")` con los valores disponibles en este punto. |
| [508](AccMashEtapa6.cs#L508) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [509](AccMashEtapa6.cs#L509) | Imprime `"\nFactura guardada en recibo.txt"`. |

<a id="accmashetapa6-l512"></a>

| Línea | Qué hace |
|---:|---|
| [512](AccMashEtapa6.cs#L512) | Define `guardarCliente` con los parámetros `string nombreCliente, string telefonoCliente`. El cuerpo se ejecuta al invocarla. |
| [515](AccMashEtapa6.cs#L515) | Guarda `Abrir_a("cliente.txt")` en `archivo`. |
| [517](AccMashEtapa6.cs#L517) | Toma esta rama si `archivo == null` se cumple. |
| [519](AccMashEtapa6.cs#L519) | Imprime `"Error al abrir el archivo cliente.txt"`. |
| [520](AccMashEtapa6.cs#L520) | Termina aquí la función. |
| [523](AccMashEtapa6.cs#L523) | Ejecuta `archivo!.Write("DATOS DEL CLIENTE\n")` con los valores disponibles en este punto. |
| [524](AccMashEtapa6.cs#L524) | Ejecuta `archivo!.Write($"Nombre: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [525](AccMashEtapa6.cs#L525) | Ejecuta `archivo!.Write($"Telefono: {telefonoCliente}\n\n")` con los valores disponibles en este punto. |
| [527](AccMashEtapa6.cs#L527) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [528](AccMashEtapa6.cs#L528) | Imprime `"\nDatos del cliente guardados en cliente.txt"`. |

Líneas [531–540](AccMashEtapa6.cs#L531): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="accmashetapa6-l541"></a>

| Línea | Qué hace |
|---:|---|
| [541](AccMashEtapa6.cs#L541) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

<a id="accmashetapa6-l542"></a>

| Línea | Qué hace |
|---:|---|
| [542](AccMashEtapa6.cs#L542) | Define `PalabraArchivo` con los parámetros `StreamReader? archivo`. El cuerpo se ejecuta al invocarla. |
| [544](AccMashEtapa6.cs#L544) | Toma esta rama si `archivo == null) throw new System.IO.EndOfStreamException(` se cumple. |
| [545](AccMashEtapa6.cs#L545) | Repite el bloque mientras `archivo.Peek() >= 0 && char.IsWhiteSpace((char)archivo.Peek())) archivo.Read(` se cumple. |
| [546](AccMashEtapa6.cs#L546) | Toma esta rama si `archivo.Peek() < 0) throw new System.IO.EndOfStreamException(` se cumple. |
| [547](AccMashEtapa6.cs#L547) | Guarda `""` en `palabra`. |
| [548](AccMashEtapa6.cs#L548) | Repite el bloque mientras `archivo.Peek() >= 0 && !char.IsWhiteSpace((char)archivo.Peek())` se cumple. |
| [549](AccMashEtapa6.cs#L549) | Añade al valor anterior de `palabra` la expresión `(char)archivo.Read()`. |
| [550](AccMashEtapa6.cs#L550) | Termina aquí la función y devuelve `palabra`. |

<a id="accmashetapa6-l552"></a>

| Línea | Qué hace |
|---:|---|
| [552](AccMashEtapa6.cs#L552) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [554](AccMashEtapa6.cs#L554) | Intenta la operación que puede fallar. |
| [555](AccMashEtapa6.cs#L555) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="accmashetapa6-l557"></a>

| Línea | Qué hace |
|---:|---|
| [557](AccMashEtapa6.cs#L557) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [559](AccMashEtapa6.cs#L559) | Intenta la operación que puede fallar. |
| [560](AccMashEtapa6.cs#L560) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="accmashetapa6-l562"></a>

| Línea | Qué hace |
|---:|---|
| [562](AccMashEtapa6.cs#L562) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [564](AccMashEtapa6.cs#L564) | Intenta la operación que puede fallar. |
| [565](AccMashEtapa6.cs#L565) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [Cuadre.cs](Cuadre.cs)

Sigue los datos desde el mensaje «CUADRE DE VENTAS» hasta «No se encontraron ventas de este usuario».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Cuadre.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ 06/12/2026`.

<a id="cuadre-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Cuadre.cs#L2) | Habilita los tipos de `System`. |
| [3](Cuadre.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](Cuadre.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="cuadre-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](Cuadre.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](Cuadre.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](Cuadre.cs#L10) | Guarda `""` en `usuario`. |
| [11](Cuadre.cs#L11) | Guarda `""` en `fecha`. |
| [12](Cuadre.cs#L12) | Guarda `""` en `linea`. |
| [13](Cuadre.cs#L13) | Guarda `""` en `cliente`. |
| [14](Cuadre.cs#L14) | Guarda `0` en `recibo`. |
| [15](Cuadre.cs#L15) | Guarda `0` en `cantidadVentas`. |
| [16](Cuadre.cs#L16) | Guarda `0` en `monto`. |
| [17](Cuadre.cs#L17) | Guarda `0` en `totalVendido`. |
| [19](Cuadre.cs#L19) | Imprime `"======= CUADRE DE VENTAS ======="`. |
| [20](Cuadre.cs#L20) | Muestra sin cambiar de línea `"\nIntroduzca el usuario: "`. |
| [21](Cuadre.cs#L21) | Lee una línea completa para `usuario`. |
| [22](Cuadre.cs#L22) | Muestra sin cambiar de línea `"Introduzca la fecha (dd/mm/aaaa): "`. |
| [23](Cuadre.cs#L23) | Lee una línea completa para `fecha`. |
| [25](Cuadre.cs#L25) | Guarda `Abrir_r("ventas.txt")` en `archivo`. |
| [26](Cuadre.cs#L26) | Toma esta rama si `archivo == null` se cumple. |
| [28](Cuadre.cs#L28) | Imprime `"Error al abrir ventas.txt"`. |
| [29](Cuadre.cs#L29) | Termina aquí la función y devuelve `0`. |
| [32](Cuadre.cs#L32) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [33](Cuadre.cs#L33) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [34](Cuadre.cs#L34) | Imprime `$"\nVentas de: {usuario}"`. |
| [35](Cuadre.cs#L35) | Imprime `$"Fecha: {fecha}"`. |
| [36](Cuadre.cs#L36) | Imprime `"\n--------------------------------------------"`. |
| [38](Cuadre.cs#L38) | Repite el bloque mientras `true` se cumple. |
| [40](Cuadre.cs#L40) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [41](Cuadre.cs#L41) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [43](Cuadre.cs#L43) | Guarda `lineaLeida1` en `linea`. |
| [45](Cuadre.cs#L45) | Toma esta rama si `lineaLeida1 == null` se cumple. |
| [47](Cuadre.cs#L47) | Sale del ciclo o de la alternativa actual. |
| [50](Cuadre.cs#L50) | Toma esta rama si `linea.Length >= 84` se cumple. |
| [53](Cuadre.cs#L53) | Toma esta rama si `(linea.IndexOf(usuario + " (") == 12) && (linea.Substring(69, 10) == fecha)` se cumple. |
| [56](Cuadre.cs#L56) | Guarda `int.Parse(linea.Substring(0, 12))` en `recibo`. |
| [57](Cuadre.cs#L57) | Guarda `linea.Substring(39, 30)` en `cliente`. |
| [58](Cuadre.cs#L58) | Guarda `double.Parse(linea.Substring(83))` en `monto`. |
| [59](Cuadre.cs#L59) | Imprime `$"Recibo: {recibo}"`. |
| [60](Cuadre.cs#L60) | Imprime `$"Cliente: {cliente}"`. |
| [61](Cuadre.cs#L61) | Imprime `$"Total: RD$ {monto:F2}"`. |
| [62](Cuadre.cs#L62) | Imprime `"--------------------------------------------"`. |
| [64](Cuadre.cs#L64) | Añade al valor anterior de `totalVendido` la expresión `monto`. |
| [65](Cuadre.cs#L65) | Incrementa `cantidadVentas` en una unidad. |
| [70](Cuadre.cs#L70) | Toma esta rama si `cantidadVentas > 0` se cumple. |
| [72](Cuadre.cs#L72) | Imprime `$"\nCantidad de ventas: {cantidadVentas}"`. |
| [73](Cuadre.cs#L73) | Imprime `$"TOTAL VENDIDO: RD$ {totalVendido:F2}"`. |
| [75](Cuadre.cs#L75) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [77](Cuadre.cs#L77) | Imprime `"\nNo se encontraron ventas de este usuario en esa fecha."`. |
| [80](Cuadre.cs#L80) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [81](Cuadre.cs#L81) | Termina aquí la función y devuelve `0`. |

<a id="cuadre-l84"></a>

| Línea | Qué hace |
|---:|---|
| [84](Cuadre.cs#L84) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [86](Cuadre.cs#L86) | Intenta la operación que puede fallar. |
| [87](Cuadre.cs#L87) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [GuardarUsuario.cs](GuardarUsuario.cs)

Sigue guardarUsuario en el programa y observa la salida «Introduzca su Usuario».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/GuardarUsuario.cpp).

**Prueba:** comparación con C++. Entrada: `practica ↵ solo-demostracion ↵ 2`.

<a id="guardarusuario-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](GuardarUsuario.cs#L2) | Habilita los tipos de `System`. |
| [3](GuardarUsuario.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](GuardarUsuario.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="guardarusuario-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](GuardarUsuario.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](GuardarUsuario.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](GuardarUsuario.cs#L10) | Guarda `""` en `Usuario`. |
| [11](GuardarUsuario.cs#L11) | Guarda `""` en `Clave`. |
| [12](GuardarUsuario.cs#L12) | Guarda `""` en `Perfil`. |
| [13](GuardarUsuario.cs#L13) | Guarda `0` en `opcion`. |
| [14](GuardarUsuario.cs#L14) | Muestra sin cambiar de línea `"\nIntroduzca su Usuario: "`. |
| [15](GuardarUsuario.cs#L15) | Lee una línea completa para `Usuario`. |
| [16](GuardarUsuario.cs#L16) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [17](GuardarUsuario.cs#L17) | Lee una línea completa para `Clave`. |
| [18](GuardarUsuario.cs#L18) | Imprime `"\nSeleccione el perfil del usuario:"`. |
| [19](GuardarUsuario.cs#L19) | Imprime `"1. Dueno"`. |
| [20](GuardarUsuario.cs#L20) | Imprime `"2. Vendedor"`. |
| [21](GuardarUsuario.cs#L21) | Muestra sin cambiar de línea `"Opcion: "`. |
| [22](GuardarUsuario.cs#L22) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [23](GuardarUsuario.cs#L23) | Repite el bloque mientras `(opcion < 1) \|\| (opcion > 2)` se cumple. |
| [25](GuardarUsuario.cs#L25) | Muestra sin cambiar de línea `"Opcion invalida. Introduzca 1 o 2: "`. |
| [26](GuardarUsuario.cs#L26) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [28](GuardarUsuario.cs#L28) | Toma esta rama si `opcion == 1` se cumple. |
| [30](GuardarUsuario.cs#L30) | Guarda `"Dueno"` en `Perfil`. |
| [32](GuardarUsuario.cs#L32) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [34](GuardarUsuario.cs#L34) | Guarda `"Vendedor"` en `Perfil`. |
| [36](GuardarUsuario.cs#L36) | Ejecuta `guardarUsuario(Usuario, Clave, Perfil)` con los valores disponibles en este punto. |
| [37](GuardarUsuario.cs#L37) | Termina aquí la función y devuelve `0`. |

<a id="guardarusuario-l40"></a>

| Línea | Qué hace |
|---:|---|
| [40](GuardarUsuario.cs#L40) | Define `guardarUsuario` con los parámetros `string Usuario, string Clave, string Perfil`. El cuerpo se ejecuta al invocarla. |
| [42](GuardarUsuario.cs#L42) | Guarda `Abrir_a("usuarios.txt")` en `archivo`. |
| [43](GuardarUsuario.cs#L43) | Toma esta rama si `archivo == null` se cumple. |
| [45](GuardarUsuario.cs#L45) | Imprime `"Error al abrir el archivo usuarios.txt"`. |
| [46](GuardarUsuario.cs#L46) | Termina aquí la función. |
| [48](GuardarUsuario.cs#L48) | Ejecuta `archivo!.Write($"{Usuario}\n")` con los valores disponibles en este punto. |
| [49](GuardarUsuario.cs#L49) | Ejecuta `archivo!.Write($"{Clave}\n")` con los valores disponibles en este punto. |
| [50](GuardarUsuario.cs#L50) | Ejecuta `archivo!.Write($"{Perfil}\n\n")` con los valores disponibles en este punto. |
| [51](GuardarUsuario.cs#L51) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [52](GuardarUsuario.cs#L52) | Imprime `"\nUsuario y perfil guardados en usuarios.txt"`. |

Líneas [55–64](GuardarUsuario.cs#L55): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="guardarusuario-l65"></a>

| Línea | Qué hace |
|---:|---|
| [65](GuardarUsuario.cs#L65) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [67](GuardarUsuario.cs#L67) | Intenta la operación que puede fallar. |
| [68](GuardarUsuario.cs#L68) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [ej0.cs](ej0.cs)

Sigue validarDueno, quitarEspacios, cargarVentas, mostrarMenu, mostrarCuadre en el programa y observa la salida «Seleccione una opcio».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/ej0.cpp).

**Prueba:** comparación con C++. Entrada: `no-registrado ↵ prueba ↵ no-registrado ↵ prueba ↵ no-registrado ↵ prueba`.

<a id="ej0-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej0.cs#L2) | Habilita los tipos de `System`. |
| [3](ej0.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](ej0.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](ej0.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](ej0.cs#L8) | Define `class Venta`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](ej0.cs#L10) | Guarda `0` en `recibo`. |
| [11](ej0.cs#L11) | Guarda `""` en `usuario`. |
| [12](ej0.cs#L12) | Guarda `""` en `cliente`. |
| [13](ej0.cs#L13) | Guarda `""` en `fecha`. |
| [14](ej0.cs#L14) | Guarda `0` en `total`. |
| [17](ej0.cs#L17) | Guarda `1000` en `MAX_VENTAS`. |
| [18](ej0.cs#L18) | Guarda `Enumerable.Range(0, MAX_VENTAS).Select(_ => new Venta()).ToArray()` en `ventas`. |
| [19](ej0.cs#L19) | Guarda `0` en `totalVentas`. |

<a id="ej0-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](ej0.cs#L21) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [23](ej0.cs#L23) | Fija el punto como separador decimal en la lectura y la impresión. |
| [24](ej0.cs#L24) | Guarda `0` en `opcion`. |
| [25](ej0.cs#L25) | Guarda `""` en `fecha`. |
| [27](ej0.cs#L27) | Toma esta rama si `!(validarDueno())` se cumple. |
| [29](ej0.cs#L29) | Termina aquí la función y devuelve `0`. |
| [32](ej0.cs#L32) | Toma esta rama si `!(cargarVentas())` se cumple. |
| [34](ej0.cs#L34) | Termina aquí la función y devuelve `0`. |
| [36](ej0.cs#L36) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [38](ej0.cs#L38) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [39](ej0.cs#L39) | Muestra sin cambiar de línea `"\nSeleccione una opcion: "`. |
| [40](ej0.cs#L40) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [41](ej0.cs#L41) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > 2)` se cumple. |
| [43](ej0.cs#L43) | Muestra sin cambiar de línea `"Opcion invalida. Seleccione del 0 al 2: "`. |
| [44](ej0.cs#L44) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [46](ej0.cs#L46) | Toma esta rama si `opcion == 1` se cumple. |
| [49](ej0.cs#L49) | Ejecuta `mostrarCuadre("")` con los valores disponibles en este punto. |
| [51](ej0.cs#L51) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [54](ej0.cs#L54) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [55](ej0.cs#L55) | Muestra sin cambiar de línea `"\nIntroduzca la fecha (dd/mm/aaaa): "`. |
| [56](ej0.cs#L56) | Lee una línea completa para `fecha`. |
| [57](ej0.cs#L57) | Ejecuta `mostrarCuadre(fecha)` con los valores disponibles en este punto. |
| [60](ej0.cs#L60) | Repite el bloque mientras `opcion != 0` se cumple. |
| [61](ej0.cs#L61) | Imprime `"\nPrograma finalizado."`. |
| [62](ej0.cs#L62) | Termina aquí la función y devuelve `0`. |

<a id="ej0-l65"></a>

| Línea | Qué hace |
|---:|---|
| [65](ej0.cs#L65) | Define `validarDueno` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [67](ej0.cs#L67) | Guarda `""` en `usuario`. |
| [68](ej0.cs#L68) | Guarda `""` en `clave`. |
| [69](ej0.cs#L69) | Guarda `""` en `usuarioGuardado`. |
| [70](ej0.cs#L70) | Guarda `""` en `claveGuardada`. |
| [71](ej0.cs#L71) | Guarda `""` en `perfilGuardado`. |
| [72](ej0.cs#L72) | Imprime `"\n======= ACCESO DEL DUENO ======="`. |
| [73](ej0.cs#L73) | Muestra sin cambiar de línea `"Usuario: "`. |
| [74](ej0.cs#L74) | Lee una línea completa para `usuario`. |
| [75](ej0.cs#L75) | Muestra sin cambiar de línea `"Clave: "`. |
| [76](ej0.cs#L76) | Lee una línea completa para `clave`. |
| [77](ej0.cs#L77) | Guarda `Abrir_r("usuarios.txt")` en `archivo`. |
| [78](ej0.cs#L78) | Toma esta rama si `archivo == null` se cumple. |
| [80](ej0.cs#L80) | Imprime `"Error al abrir usuarios.txt"`. |
| [81](ej0.cs#L81) | Termina aquí la función y devuelve `false`. |
| [84](ej0.cs#L84) | Repite el bloque mientras `true` se cumple. |
| [86](ej0.cs#L86) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [87](ej0.cs#L87) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [89](ej0.cs#L89) | Guarda `lineaLeida1` en `usuarioGuardado`. |
| [91](ej0.cs#L91) | Toma esta rama si `lineaLeida1 == null` se cumple. |
| [93](ej0.cs#L93) | Sale del ciclo o de la alternativa actual. |
| [95](ej0.cs#L95) | Toma esta rama si `usuarioGuardado != ""` se cumple. |
| [97](ej0.cs#L97) | Guarda `archivo?.ReadLine()` en `lineaLeida2`. |
| [98](ej0.cs#L98) | Toma esta rama si `lineaLeida2 != null` se cumple. |
| [100](ej0.cs#L100) | Guarda `lineaLeida2` en `claveGuardada`. |
| [102](ej0.cs#L102) | Toma esta rama si `lineaLeida2 == null` se cumple. |
| [104](ej0.cs#L104) | Sale del ciclo o de la alternativa actual. |
| [107](ej0.cs#L107) | Guarda `archivo?.ReadLine()` en `lineaLeida3`. |
| [108](ej0.cs#L108) | Toma esta rama si `lineaLeida3 != null` se cumple. |
| [110](ej0.cs#L110) | Guarda `lineaLeida3` en `perfilGuardado`. |
| [112](ej0.cs#L112) | Toma esta rama si `lineaLeida3 == null` se cumple. |
| [114](ej0.cs#L114) | Guarda `""` en `perfilGuardado`. |
| [117](ej0.cs#L117) | Toma esta rama si `perfilGuardado == ""` se cumple. |
| [119](ej0.cs#L119) | Guarda `"Vendedor"` en `perfilGuardado`. |
| [122](ej0.cs#L122) | Toma esta rama si `(usuario == usuarioGuardado) && (clave == claveGuardada)` se cumple. |
| [124](ej0.cs#L124) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [126](ej0.cs#L126) | Toma esta rama si `perfilGuardado == "Dueno"` se cumple. |
| [128](ej0.cs#L128) | Imprime `"\nAcceso autorizado."`. |
| [129](ej0.cs#L129) | Termina aquí la función y devuelve `true`. |
| [131](ej0.cs#L131) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [133](ej0.cs#L133) | Imprime `"\nAcceso denegado."`. |
| [134](ej0.cs#L134) | Imprime `"Solo el dueno puede consultar el cuadre."`. |
| [135](ej0.cs#L135) | Termina aquí la función y devuelve `false`. |
| [140](ej0.cs#L140) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [141](ej0.cs#L141) | Imprime `"\nUsuario o clave incorrectos."`. |
| [142](ej0.cs#L142) | Imprime `"Acceso denegado."`. |
| [143](ej0.cs#L143) | Termina aquí la función y devuelve `false`. |

<a id="ej0-l146"></a>

| Línea | Qué hace |
|---:|---|
| [146](ej0.cs#L146) | Define `quitarEspacios` con los parámetros `string texto`. El cuerpo se ejecuta al invocarla. |
| [148](ej0.cs#L148) | Repite el bloque mientras `(texto.Length > 0) && (texto[0] == ' ')` se cumple. |
| [150](ej0.cs#L150) | Guarda `texto.Remove(0, 1)` en `texto`. |
| [152](ej0.cs#L152) | Repite el bloque mientras `(texto.Length > 0) && (texto[texto.Length - 1] == ' ')` se cumple. |
| [154](ej0.cs#L154) | Guarda `texto.Remove(texto.Length - 1, 1)` en `texto`. |
| [156](ej0.cs#L156) | Termina aquí la función y devuelve `texto`. |

<a id="ej0-l159"></a>

| Línea | Qué hace |
|---:|---|
| [159](ej0.cs#L159) | Define `cargarVentas` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [161](ej0.cs#L161) | Guarda `Abrir_r("ventas.txt")` en `archivo`. |
| [162](ej0.cs#L162) | Toma esta rama si `archivo == null` se cumple. |
| [164](ej0.cs#L164) | Imprime `"Error al abrir ventas.txt"`. |
| [165](ej0.cs#L165) | Termina aquí la función y devuelve `false`. |
| [167](ej0.cs#L167) | Guarda `""` en `linea`. |
| [169](ej0.cs#L169) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [170](ej0.cs#L170) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [172](ej0.cs#L172) | Repite el bloque mientras `true` se cumple. |
| [174](ej0.cs#L174) | Guarda `archivo?.ReadLine()` en `lineaLeida4`. |
| [175](ej0.cs#L175) | Toma esta rama si `lineaLeida4 != null` se cumple. |
| [177](ej0.cs#L177) | Guarda `lineaLeida4` en `linea`. |
| [179](ej0.cs#L179) | Toma esta rama si `lineaLeida4 == null` se cumple. |
| [181](ej0.cs#L181) | Sale del ciclo o de la alternativa actual. |
| [183](ej0.cs#L183) | Toma esta rama si `linea == ""` se cumple. |
| [185](ej0.cs#L185) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [187](ej0.cs#L187) | Toma esta rama si `totalVentas >= MAX_VENTAS` se cumple. |
| [189](ej0.cs#L189) | Imprime `"Se alcanzo el limite de ventas."`. |
| [190](ej0.cs#L190) | Sale del ciclo o de la alternativa actual. |
| [193](ej0.cs#L193) | Toma esta rama si `linea.Length < 84` se cumple. |
| [195](ej0.cs#L195) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [197](ej0.cs#L197) | Guarda `int.Parse(linea.Substring(0, 12))` en `numero`. |
| [198](ej0.cs#L198) | Toma esta rama si `numero <= 0` se cumple. |
| [200](ej0.cs#L200) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [202](ej0.cs#L202) | Guarda `numero` en `ventas[totalVentas].recibo`. |
| [203](ej0.cs#L203) | Guarda `quitarEspacios(linea.Substring(12, 27))` en `ventas[totalVentas].usuario`. |
| [204](ej0.cs#L204) | Guarda `quitarEspacios(linea.Substring(39, 30))` en `ventas[totalVentas].cliente`. |
| [205](ej0.cs#L205) | Guarda `quitarEspacios(linea.Substring(69, 14))` en `ventas[totalVentas].fecha`. |
| [206](ej0.cs#L206) | Guarda `double.Parse(linea.Substring(83))` en `ventas[totalVentas].total`. |
| [207](ej0.cs#L207) | Incrementa `totalVentas` en una unidad. |
| [209](ej0.cs#L209) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [210](ej0.cs#L210) | Termina aquí la función y devuelve `true`. |

<a id="ej0-l213"></a>

| Línea | Qué hace |
|---:|---|
| [213](ej0.cs#L213) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [215](ej0.cs#L215) | Imprime `"\n===================================="`. |
| [216](ej0.cs#L216) | Imprime `"       ACCESORIOS MASHIAJ"`. |
| [217](ej0.cs#L217) | Imprime `"         CUADRE DE VENTAS"`. |
| [218](ej0.cs#L218) | Imprime `"===================================="`. |
| [219](ej0.cs#L219) | Imprime `"1. Cuadre general de ventas"`. |
| [220](ej0.cs#L220) | Imprime `"2. Cuadre de ventas por fecha"`. |
| [221](ej0.cs#L221) | Imprime `"0. Salir"`. |

<a id="ej0-l224"></a>

| Línea | Qué hace |
|---:|---|
| [224](ej0.cs#L224) | Define `mostrarCuadre` con los parámetros `string fechaFiltro`. El cuerpo se ejecuta al invocarla. |
| [226](ej0.cs#L226) | Guarda `0` en `totalGeneral`. |
| [227](ej0.cs#L227) | Guarda `0` en `cantidadGeneral`. |
| [228](ej0.cs#L228) | Imprime `"\n====================================================="`. |
| [229](ej0.cs#L229) | Imprime `"             REPORTE DE VENTAS"`. |
| [230](ej0.cs#L230) | Imprime `"====================================================="`. |
| [231](ej0.cs#L231) | Toma esta rama si `fechaFiltro == ""` se cumple. |
| [233](ej0.cs#L233) | Imprime `"Periodo: Todas las fechas"`. |
| [235](ej0.cs#L235) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [237](ej0.cs#L237) | Imprime `$"Fecha consultada: {fechaFiltro}"`. |
| [240](ej0.cs#L240) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalVentas; i++`. |
| [243](ej0.cs#L243) | Toma esta rama si `(fechaFiltro != "") && (ventas[i].fecha != fechaFiltro)` se cumple. |
| [245](ej0.cs#L245) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [248](ej0.cs#L248) | Guarda `false` en `repetido`. |
| [249](ej0.cs#L249) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < i; j++`. |
| [251](ej0.cs#L251) | Toma esta rama si `(ventas[j].usuario == ventas[i].usuario) && ((fechaFiltro == "") \|\| (ventas[j].fecha == fechaFiltro))` se cumple. |
| [253](ej0.cs#L253) | Guarda `true` en `repetido`. |
| [254](ej0.cs#L254) | Sale del ciclo o de la alternativa actual. |
| [257](ej0.cs#L257) | Toma esta rama si `repetido` se cumple. |
| [259](ej0.cs#L259) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [261](ej0.cs#L261) | Guarda `0` en `totalUsuario`. |
| [262](ej0.cs#L262) | Guarda `0` en `cantidadUsuario`. |
| [263](ej0.cs#L263) | Imprime `"\n-----------------------------------------------------"`. |
| [264](ej0.cs#L264) | Imprime `$"VENDEDOR: {ventas[i].usuario}"`. |
| [265](ej0.cs#L265) | Imprime `"-----------------------------------------------------"`. |
| [266](ej0.cs#L266) | Imprime `$"{"Recibo",-10}{"Cliente",-25}{"Fecha",-14}{"Total",12}"`. |
| [267](ej0.cs#L267) | Imprime `"-----------------------------------------------------"`. |
| [269](ej0.cs#L269) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < totalVentas; j++`. |
| [271](ej0.cs#L271) | Toma esta rama si `(ventas[j].usuario == ventas[i].usuario) && ((fechaFiltro == "") \|\| (ventas[j].fecha == fechaFiltro))` se cumple. |
| [273](ej0.cs#L273) | Imprime `$"{ventas[j].recibo,-10}{ventas[j].cliente,-25}{ventas[j].fecha,-14}{ventas[j].total,12:F2}"`. |
| [274](ej0.cs#L274) | Añade al valor anterior de `totalUsuario` la expresión `ventas[j].total`. |
| [275](ej0.cs#L275) | Incrementa `cantidadUsuario` en una unidad. |
| [278](ej0.cs#L278) | Imprime `"-----------------------------------------------------"`. |
| [279](ej0.cs#L279) | Imprime `$"Cantidad de ventas: {cantidadUsuario}"`. |
| [280](ej0.cs#L280) | Imprime `$"TOTAL DEL VENDEDOR: RD$ {totalUsuario:F2}"`. |
| [282](ej0.cs#L282) | Añade al valor anterior de `totalGeneral` la expresión `totalUsuario`. |
| [283](ej0.cs#L283) | Añade al valor anterior de `cantidadGeneral` la expresión `cantidadUsuario`. |
| [286](ej0.cs#L286) | Imprime `"\n====================================================="`. |
| [287](ej0.cs#L287) | Imprime `"            CUADRE GENERAL"`. |
| [288](ej0.cs#L288) | Imprime `"====================================================="`. |
| [289](ej0.cs#L289) | Imprime `$"Total de ventas realizadas: {cantidadGeneral}"`. |
| [290](ej0.cs#L290) | Imprime `$"TOTAL GENERAL RECAUDADO: RD$ {totalGeneral:F2}"`. |
| [291](ej0.cs#L291) | Imprime `"====================================================="`. |
| [292](ej0.cs#L292) | Toma esta rama si `cantidadGeneral == 0` se cumple. |
| [294](ej0.cs#L294) | Imprime `"No se encontraron ventas para esta consulta."`. |

Líneas [298–307](ej0.cs#L298): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="ej0-l308"></a>

| Línea | Qué hace |
|---:|---|
| [308](ej0.cs#L308) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

<a id="ej0-l309"></a>

| Línea | Qué hace |
|---:|---|
| [309](ej0.cs#L309) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [311](ej0.cs#L311) | Intenta la operación que puede fallar. |
| [312](ej0.cs#L312) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
