# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [10_Panel_Administrador_Completo.cs](10_Panel_Administrador_Completo.cs)

VERSION 10 - PANEL DE ADMINISTRACION COMPLETO. A diferencia de la etapa 6, el Dueno puede agregar, cambiar y eliminar productos, manejar existencias y precios, crear/editar usuarios, ver reportes, consultar ventas y clientes. El Vendedor solo vende y consulta el inventario. Ambos pueden cambiar su propia clave. Los datos siguen en archivos .txt.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ incorrecto ↵ 3 ↵ 1 ↵ 0 ↵ 1 ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000 ↵ 0`.

<a id="10-panel-administrador-completo-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](10_Panel_Administrador_Completo.cs#L2) | Habilita los tipos de `System`. |
| [3](10_Panel_Administrador_Completo.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](10_Panel_Administrador_Completo.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](10_Panel_Administrador_Completo.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](10_Panel_Administrador_Completo.cs#L8) | Guarda `20` en `MAX_PRODUCTOS`. |
| [9](10_Panel_Administrador_Completo.cs#L9) | Guarda `Enumerable.Repeat("", MAX_PRODUCTOS).ToArray()` en `nombresPerfumes`. |
| [10](10_Panel_Administrador_Completo.cs#L10) | Guarda `new double[MAX_PRODUCTOS]` en `preciosPerfumes`. |
| [11](10_Panel_Administrador_Completo.cs#L11) | Guarda `new int[MAX_PRODUCTOS]` en `existencias`. |
| [12](10_Panel_Administrador_Completo.cs#L12) | Guarda `0` en `totalProductos`. |
| [13](10_Panel_Administrador_Completo.cs#L13) | Guarda `30` en `MAX_USUARIOS`. |
| [14](10_Panel_Administrador_Completo.cs#L14) | Guarda `Enumerable.Repeat("", MAX_USUARIOS).ToArray()` en `nombresUsuarios`. |
| [15](10_Panel_Administrador_Completo.cs#L15) | Guarda `Enumerable.Repeat("", MAX_USUARIOS).ToArray()` en `clavesUsuarios`. |
| [16](10_Panel_Administrador_Completo.cs#L16) | Guarda `Enumerable.Repeat("", MAX_USUARIOS).ToArray()` en `perfilesUsuarios`. |
| [17](10_Panel_Administrador_Completo.cs#L17) | Guarda `0` en `totalUsuarios`. |
| [18](10_Panel_Administrador_Completo.cs#L18) | Guarda `""` en `usuarioActivo`. |
| [19](10_Panel_Administrador_Completo.cs#L19) | Guarda `""` en `perfilActivo`. |

<a id="10-panel-administrador-completo-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](10_Panel_Administrador_Completo.cs#L21) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [23](10_Panel_Administrador_Completo.cs#L23) | Fija el punto como separador decimal en la lectura y la impresión. |
| [25](10_Panel_Administrador_Completo.cs#L25) | Toma esta rama si `!(cargarUsuarios())` se cumple. |
| [27](10_Panel_Administrador_Completo.cs#L27) | Termina aquí la función y devuelve `0`. |
| [29](10_Panel_Administrador_Completo.cs#L29) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [31](10_Panel_Administrador_Completo.cs#L31) | Termina aquí la función y devuelve `0`. |
| [35](10_Panel_Administrador_Completo.cs#L35) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [37](10_Panel_Administrador_Completo.cs#L37) | Termina aquí la función y devuelve `0`. |
| [39](10_Panel_Administrador_Completo.cs#L39) | Toma esta rama si `!(cargarInventario())` se cumple. |
| [41](10_Panel_Administrador_Completo.cs#L41) | Termina aquí la función y devuelve `0`. |
| [43](10_Panel_Administrador_Completo.cs#L43) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [44](10_Panel_Administrador_Completo.cs#L44) | Ejecuta `menuPrincipal()` con los valores disponibles en este punto. |
| [45](10_Panel_Administrador_Completo.cs#L45) | Termina aquí la función y devuelve `0`. |

<a id="10-panel-administrador-completo-l48"></a>

| Línea | Qué hace |
|---:|---|
| [48](10_Panel_Administrador_Completo.cs#L48) | Define `leerEntero` con los parámetros `string mensaje, int minimo, int maximo`. El cuerpo se ejecuta al invocarla. |
| [50](10_Panel_Administrador_Completo.cs#L50) | Guarda `true` en `lecturaCorrecta`. |
| [51](10_Panel_Administrador_Completo.cs#L51) | Guarda `0` en `numero`. |
| [52](10_Panel_Administrador_Completo.cs#L52) | Repite el bloque mientras `true` se cumple. |
| [54](10_Panel_Administrador_Completo.cs#L54) | Muestra sin cambiar de línea `$"{mensaje}"`. |
| [55](10_Panel_Administrador_Completo.cs#L55) | Guarda `true` en `lecturaCorrecta`. |
| [56](10_Panel_Administrador_Completo.cs#L56) | Intenta la operación que puede fallar. |
| [58](10_Panel_Administrador_Completo.cs#L58) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [60](10_Panel_Administrador_Completo.cs#L60) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [62](10_Panel_Administrador_Completo.cs#L62) | Guarda `false` en `lecturaCorrecta`. |
| [64](10_Panel_Administrador_Completo.cs#L64) | Toma esta rama si `!lecturaCorrecta` se cumple. |
| [66](10_Panel_Administrador_Completo.cs#L66) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [67](10_Panel_Administrador_Completo.cs#L67) | Imprime `"Debe introducir un numero."`. |
| [69](10_Panel_Administrador_Completo.cs#L69) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [71](10_Panel_Administrador_Completo.cs#L71) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [72](10_Panel_Administrador_Completo.cs#L72) | Toma esta rama si `(numero >= minimo) && (numero <= maximo)` se cumple. |
| [74](10_Panel_Administrador_Completo.cs#L74) | Termina aquí la función y devuelve `numero`. |
| [76](10_Panel_Administrador_Completo.cs#L76) | Imprime `"Numero fuera del rango permitido."`. |

<a id="10-panel-administrador-completo-l81"></a>

| Línea | Qué hace |
|---:|---|
| [81](10_Panel_Administrador_Completo.cs#L81) | Define `leerPrecio` con los parámetros `string mensaje`. El cuerpo se ejecuta al invocarla. |
| [83](10_Panel_Administrador_Completo.cs#L83) | Guarda `true` en `lecturaCorrecta`. |
| [84](10_Panel_Administrador_Completo.cs#L84) | Guarda `0` en `precio`. |
| [85](10_Panel_Administrador_Completo.cs#L85) | Repite el bloque mientras `true` se cumple. |
| [87](10_Panel_Administrador_Completo.cs#L87) | Muestra sin cambiar de línea `$"{mensaje}"`. |
| [88](10_Panel_Administrador_Completo.cs#L88) | Guarda `true` en `lecturaCorrecta`. |
| [89](10_Panel_Administrador_Completo.cs#L89) | Intenta la operación que puede fallar. |
| [91](10_Panel_Administrador_Completo.cs#L91) | Lee el siguiente dato y lo convierte a número para `precio`. |
| [93](10_Panel_Administrador_Completo.cs#L93) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [95](10_Panel_Administrador_Completo.cs#L95) | Guarda `false` en `lecturaCorrecta`. |
| [97](10_Panel_Administrador_Completo.cs#L97) | Toma esta rama si `!lecturaCorrecta` se cumple. |
| [99](10_Panel_Administrador_Completo.cs#L99) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [100](10_Panel_Administrador_Completo.cs#L100) | Imprime `"Debe introducir un numero."`. |
| [102](10_Panel_Administrador_Completo.cs#L102) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [104](10_Panel_Administrador_Completo.cs#L104) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [105](10_Panel_Administrador_Completo.cs#L105) | Toma esta rama si `(precio > 0) && (precio <= 100000000)` se cumple. |
| [107](10_Panel_Administrador_Completo.cs#L107) | Termina aquí la función y devuelve `precio`. |
| [109](10_Panel_Administrador_Completo.cs#L109) | Imprime `"Introduzca un precio mayor que cero."`. |

<a id="10-panel-administrador-completo-l114"></a>

| Línea | Qué hace |
|---:|---|
| [114](10_Panel_Administrador_Completo.cs#L114) | Define `leerTexto` con los parámetros `string mensaje, int maximo`. El cuerpo se ejecuta al invocarla. |
| [116](10_Panel_Administrador_Completo.cs#L116) | Guarda `""` en `texto`. |
| [117](10_Panel_Administrador_Completo.cs#L117) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [119](10_Panel_Administrador_Completo.cs#L119) | Muestra sin cambiar de línea `$"{mensaje}"`. |
| [120](10_Panel_Administrador_Completo.cs#L120) | Lee una línea completa para `texto`. |
| [121](10_Panel_Administrador_Completo.cs#L121) | Toma esta rama si `(texto == "") \|\| ((int)(texto.Length) > maximo)` se cumple. |
| [123](10_Panel_Administrador_Completo.cs#L123) | Imprime `$"El texto debe tener de 1 a {maximo} caracteres."`. |
| [126](10_Panel_Administrador_Completo.cs#L126) | Repite el bloque mientras `(texto == "") \|\| ((int)(texto.Length) > maximo)` se cumple. |
| [127](10_Panel_Administrador_Completo.cs#L127) | Termina aquí la función y devuelve `texto`. |

<a id="10-panel-administrador-completo-l130"></a>

| Línea | Qué hace |
|---:|---|
| [130](10_Panel_Administrador_Completo.cs#L130) | Define `cargarUsuarios` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [132](10_Panel_Administrador_Completo.cs#L132) | Guarda `Abrir_r("usuarios.txt")` en `archivo`. |
| [133](10_Panel_Administrador_Completo.cs#L133) | Toma esta rama si `archivo == null` se cumple. |
| [135](10_Panel_Administrador_Completo.cs#L135) | Imprime `"Error: no existe usuarios.txt. Cree primero un Dueno."`. |
| [136](10_Panel_Administrador_Completo.cs#L136) | Termina aquí la función y devuelve `false`. |
| [138](10_Panel_Administrador_Completo.cs#L138) | Guarda `0` en `totalUsuarios`. |
| [139](10_Panel_Administrador_Completo.cs#L139) | Guarda `""` en `nombre`. |
| [140](10_Panel_Administrador_Completo.cs#L140) | Guarda `""` en `clave`. |
| [141](10_Panel_Administrador_Completo.cs#L141) | Guarda `""` en `perfil`. |
| [142](10_Panel_Administrador_Completo.cs#L142) | Repite el bloque mientras `true` se cumple. |
| [144](10_Panel_Administrador_Completo.cs#L144) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [145](10_Panel_Administrador_Completo.cs#L145) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [147](10_Panel_Administrador_Completo.cs#L147) | Guarda `lineaLeida1` en `nombre`. |
| [149](10_Panel_Administrador_Completo.cs#L149) | Toma esta rama si `lineaLeida1 == null` se cumple. |
| [151](10_Panel_Administrador_Completo.cs#L151) | Sale del ciclo o de la alternativa actual. |
| [153](10_Panel_Administrador_Completo.cs#L153) | Toma esta rama si `nombre == ""` se cumple. |
| [155](10_Panel_Administrador_Completo.cs#L155) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [157](10_Panel_Administrador_Completo.cs#L157) | Guarda `totalUsuarios >= MAX_USUARIOS` en `condicion3`. |
| [158](10_Panel_Administrador_Completo.cs#L158) | Toma esta rama si `!condicion3` se cumple. |
| [160](10_Panel_Administrador_Completo.cs#L160) | Guarda `archivo?.ReadLine()` en `lineaLeida2`. |
| [161](10_Panel_Administrador_Completo.cs#L161) | Toma esta rama si `lineaLeida2 != null` se cumple. |
| [163](10_Panel_Administrador_Completo.cs#L163) | Guarda `lineaLeida2` en `clave`. |
| [165](10_Panel_Administrador_Completo.cs#L165) | Guarda `!(lineaLeida2 != null)` en `condicion3`. |
| [167](10_Panel_Administrador_Completo.cs#L167) | Toma esta rama si `condicion3` se cumple. |
| [169](10_Panel_Administrador_Completo.cs#L169) | Imprime `"Error de formato o exceso de usuarios en usuarios.txt"`. |
| [170](10_Panel_Administrador_Completo.cs#L170) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [171](10_Panel_Administrador_Completo.cs#L171) | Termina aquí la función y devuelve `false`. |
| [174](10_Panel_Administrador_Completo.cs#L174) | Guarda `archivo?.ReadLine()` en `lineaLeida4`. |
| [175](10_Panel_Administrador_Completo.cs#L175) | Toma esta rama si `lineaLeida4 != null` se cumple. |
| [177](10_Panel_Administrador_Completo.cs#L177) | Guarda `lineaLeida4` en `perfil`. |
| [179](10_Panel_Administrador_Completo.cs#L179) | Toma esta rama si `(!(lineaLeida4 != null)) \|\| (perfil == "")` se cumple. |
| [181](10_Panel_Administrador_Completo.cs#L181) | Guarda `"Vendedor"` en `perfil`. |
| [183](10_Panel_Administrador_Completo.cs#L183) | Toma esta rama si `(perfil != "Dueno") && (perfil != "Vendedor")` se cumple. |
| [185](10_Panel_Administrador_Completo.cs#L185) | Guarda `"Vendedor"` en `perfil`. |
| [188](10_Panel_Administrador_Completo.cs#L188) | Guarda `nombre` en `nombresUsuarios[totalUsuarios]`. |
| [189](10_Panel_Administrador_Completo.cs#L189) | Guarda `clave` en `clavesUsuarios[totalUsuarios]`. |
| [190](10_Panel_Administrador_Completo.cs#L190) | Guarda `perfil` en `perfilesUsuarios[totalUsuarios]`. |
| [191](10_Panel_Administrador_Completo.cs#L191) | Incrementa `totalUsuarios` en una unidad. |
| [193](10_Panel_Administrador_Completo.cs#L193) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [194](10_Panel_Administrador_Completo.cs#L194) | Toma esta rama si `totalUsuarios == 0` se cumple. |
| [196](10_Panel_Administrador_Completo.cs#L196) | Imprime `"No hay usuarios registrados."`. |
| [197](10_Panel_Administrador_Completo.cs#L197) | Termina aquí la función y devuelve `false`. |
| [199](10_Panel_Administrador_Completo.cs#L199) | Termina aquí la función y devuelve `true`. |

<a id="10-panel-administrador-completo-l202"></a>

| Línea | Qué hace |
|---:|---|
| [202](10_Panel_Administrador_Completo.cs#L202) | Define `guardarUsuarios` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [204](10_Panel_Administrador_Completo.cs#L204) | Guarda `Abrir_w("usuarios.txt")` en `archivo`. |
| [205](10_Panel_Administrador_Completo.cs#L205) | Toma esta rama si `archivo == null` se cumple. |
| [207](10_Panel_Administrador_Completo.cs#L207) | Imprime `"Error al guardar usuarios.txt"`. |
| [208](10_Panel_Administrador_Completo.cs#L208) | Termina aquí la función y devuelve `false`. |
| [210](10_Panel_Administrador_Completo.cs#L210) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalUsuarios; i++`. |
| [212](10_Panel_Administrador_Completo.cs#L212) | Ejecuta `archivo!.Write($"{nombresUsuarios[i]}\n")` con los valores disponibles en este punto. |
| [213](10_Panel_Administrador_Completo.cs#L213) | Ejecuta `archivo!.Write($"{clavesUsuarios[i]}\n")` con los valores disponibles en este punto. |
| [214](10_Panel_Administrador_Completo.cs#L214) | Ejecuta `archivo!.Write($"{perfilesUsuarios[i]}\n\n")` con los valores disponibles en este punto. |
| [216](10_Panel_Administrador_Completo.cs#L216) | Guarda `archivo != null` en `correcto`. |
| [217](10_Panel_Administrador_Completo.cs#L217) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [218](10_Panel_Administrador_Completo.cs#L218) | Termina aquí la función y devuelve `correcto`. |

<a id="10-panel-administrador-completo-l221"></a>

| Línea | Qué hace |
|---:|---|
| [221](10_Panel_Administrador_Completo.cs#L221) | Define `buscarUsuario` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [223](10_Panel_Administrador_Completo.cs#L223) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalUsuarios; i++`. |
| [225](10_Panel_Administrador_Completo.cs#L225) | Toma esta rama si `nombresUsuarios[i] == nombre` se cumple. |
| [227](10_Panel_Administrador_Completo.cs#L227) | Termina aquí la función y devuelve `i`. |
| [230](10_Panel_Administrador_Completo.cs#L230) | Termina aquí la función y devuelve `-1`. |

<a id="10-panel-administrador-completo-l233"></a>

| Línea | Qué hace |
|---:|---|
| [233](10_Panel_Administrador_Completo.cs#L233) | Define `contarDuenos` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [235](10_Panel_Administrador_Completo.cs#L235) | Guarda `0` en `cantidad`. |
| [236](10_Panel_Administrador_Completo.cs#L236) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalUsuarios; i++`. |
| [238](10_Panel_Administrador_Completo.cs#L238) | Toma esta rama si `perfilesUsuarios[i] == "Dueno"` se cumple. |
| [240](10_Panel_Administrador_Completo.cs#L240) | Incrementa `cantidad` en una unidad. |
| [243](10_Panel_Administrador_Completo.cs#L243) | Termina aquí la función y devuelve `cantidad`. |

<a id="10-panel-administrador-completo-l246"></a>

| Línea | Qué hace |
|---:|---|
| [246](10_Panel_Administrador_Completo.cs#L246) | Define `validarUsuario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [248](10_Panel_Administrador_Completo.cs#L248) | Controla el índice con inicialización, condición de continuación y actualización: `int intento = 1; intento <= 3; intento++`. |
| [250](10_Panel_Administrador_Completo.cs#L250) | Guarda `""` en `usuario`. |
| [251](10_Panel_Administrador_Completo.cs#L251) | Guarda `""` en `clave`. |
| [252](10_Panel_Administrador_Completo.cs#L252) | Imprime `$"\nIntento {intento} de 3"`. |
| [253](10_Panel_Administrador_Completo.cs#L253) | Muestra sin cambiar de línea `"Introduzca su Usuario: "`. |
| [254](10_Panel_Administrador_Completo.cs#L254) | Lee una línea completa para `usuario`. |
| [255](10_Panel_Administrador_Completo.cs#L255) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [256](10_Panel_Administrador_Completo.cs#L256) | Lee una línea completa para `clave`. |
| [257](10_Panel_Administrador_Completo.cs#L257) | Guarda `buscarUsuario(usuario)` en `posicion`. |
| [258](10_Panel_Administrador_Completo.cs#L258) | Toma esta rama si `(posicion != -1) && (clavesUsuarios[posicion] == clave)` se cumple. |
| [260](10_Panel_Administrador_Completo.cs#L260) | Guarda `nombresUsuarios[posicion]` en `usuarioActivo`. |
| [261](10_Panel_Administrador_Completo.cs#L261) | Guarda `perfilesUsuarios[posicion]` en `perfilActivo`. |
| [262](10_Panel_Administrador_Completo.cs#L262) | Imprime `$"Acceso exitoso. Perfil: {perfilActivo}"`. |
| [263](10_Panel_Administrador_Completo.cs#L263) | Termina aquí la función y devuelve `true`. |
| [265](10_Panel_Administrador_Completo.cs#L265) | Imprime `"Usuario o clave incorrectos."`. |
| [267](10_Panel_Administrador_Completo.cs#L267) | Imprime `"Ha agotado los 3 intentos. Acceso denegado."`. |
| [268](10_Panel_Administrador_Completo.cs#L268) | Termina aquí la función y devuelve `false`. |

<a id="10-panel-administrador-completo-l271"></a>

| Línea | Qué hace |
|---:|---|
| [271](10_Panel_Administrador_Completo.cs#L271) | Define `cargarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [273](10_Panel_Administrador_Completo.cs#L273) | Guarda `Abrir_r("menu.txt")` en `archivo`. |
| [274](10_Panel_Administrador_Completo.cs#L274) | Toma esta rama si `archivo == null` se cumple. |
| [276](10_Panel_Administrador_Completo.cs#L276) | Imprime `"Error al abrir menu.txt"`. |
| [277](10_Panel_Administrador_Completo.cs#L277) | Termina aquí la función y devuelve `false`. |
| [279](10_Panel_Administrador_Completo.cs#L279) | Guarda `0` en `totalProductos`. |
| [280](10_Panel_Administrador_Completo.cs#L280) | Repite el bloque mientras `true` se cumple. |
| [282](10_Panel_Administrador_Completo.cs#L282) | Guarda `totalProductos < MAX_PRODUCTOS` en `condicion6`. |
| [283](10_Panel_Administrador_Completo.cs#L283) | Toma esta rama si `condicion6` se cumple. |
| [285](10_Panel_Administrador_Completo.cs#L285) | Guarda `archivo?.ReadLine()` en `lineaLeida5`. |
| [286](10_Panel_Administrador_Completo.cs#L286) | Toma esta rama si `lineaLeida5 != null` se cumple. |
| [288](10_Panel_Administrador_Completo.cs#L288) | Guarda `lineaLeida5` en `nombresPerfumes[totalProductos]`. |
| [290](10_Panel_Administrador_Completo.cs#L290) | Guarda `lineaLeida5 != null` en `condicion6`. |
| [292](10_Panel_Administrador_Completo.cs#L292) | Toma esta rama si `!(condicion6)` se cumple. |
| [294](10_Panel_Administrador_Completo.cs#L294) | Sale del ciclo o de la alternativa actual. |
| [297](10_Panel_Administrador_Completo.cs#L297) | Toma esta rama si `nombresPerfumes[totalProductos] == ""` se cumple. |
| [299](10_Panel_Administrador_Completo.cs#L299) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [301](10_Panel_Administrador_Completo.cs#L301) | Guarda `true` en `datoValido7`. |
| [302](10_Panel_Administrador_Completo.cs#L302) | Intenta la operación que puede fallar. |
| [304](10_Panel_Administrador_Completo.cs#L304) | Guarda `double.Parse(PalabraArchivo(archivo))` en `preciosPerfumes[totalProductos]`. |
| [306](10_Panel_Administrador_Completo.cs#L306) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [308](10_Panel_Administrador_Completo.cs#L308) | Guarda `false` en `datoValido7`. |
| [310](10_Panel_Administrador_Completo.cs#L310) | Toma esta rama si `(!(datoValido7)) \|\| (preciosPerfumes[totalProductos] <= 0)` se cumple. |
| [312](10_Panel_Administrador_Completo.cs#L312) | Imprime `"Error en los datos de menu.txt"`. |
| [313](10_Panel_Administrador_Completo.cs#L313) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [314](10_Panel_Administrador_Completo.cs#L314) | Termina aquí la función y devuelve `false`. |
| [316](10_Panel_Administrador_Completo.cs#L316) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [317](10_Panel_Administrador_Completo.cs#L317) | Incrementa `totalProductos` en una unidad. |
| [320](10_Panel_Administrador_Completo.cs#L320) | Toma esta rama si `totalProductos == MAX_PRODUCTOS` se cumple. |
| [322](10_Panel_Administrador_Completo.cs#L322) | Guarda `""` en `texto`. |
| [323](10_Panel_Administrador_Completo.cs#L323) | Repite el bloque mientras `true` se cumple. |
| [325](10_Panel_Administrador_Completo.cs#L325) | Guarda `archivo?.ReadLine()` en `lineaLeida8`. |
| [326](10_Panel_Administrador_Completo.cs#L326) | Toma esta rama si `lineaLeida8 != null` se cumple. |
| [328](10_Panel_Administrador_Completo.cs#L328) | Guarda `lineaLeida8` en `texto`. |
| [330](10_Panel_Administrador_Completo.cs#L330) | Toma esta rama si `lineaLeida8 == null` se cumple. |
| [332](10_Panel_Administrador_Completo.cs#L332) | Sale del ciclo o de la alternativa actual. |
| [334](10_Panel_Administrador_Completo.cs#L334) | Toma esta rama si `texto != ""` se cumple. |
| [336](10_Panel_Administrador_Completo.cs#L336) | Imprime `"Demasiados productos en menu.txt"`. |
| [337](10_Panel_Administrador_Completo.cs#L337) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [338](10_Panel_Administrador_Completo.cs#L338) | Termina aquí la función y devuelve `false`. |
| [342](10_Panel_Administrador_Completo.cs#L342) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [343](10_Panel_Administrador_Completo.cs#L343) | Toma esta rama si `totalProductos == 0` se cumple. |
| [345](10_Panel_Administrador_Completo.cs#L345) | Imprime `"No hay productos en menu.txt"`. |
| [346](10_Panel_Administrador_Completo.cs#L346) | Termina aquí la función y devuelve `false`. |
| [348](10_Panel_Administrador_Completo.cs#L348) | Termina aquí la función y devuelve `true`. |

<a id="10-panel-administrador-completo-l351"></a>

| Línea | Qué hace |
|---:|---|
| [351](10_Panel_Administrador_Completo.cs#L351) | Define `cargarInventario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [353](10_Panel_Administrador_Completo.cs#L353) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [355](10_Panel_Administrador_Completo.cs#L355) | Guarda `0` en `existencias[i]`. |
| [357](10_Panel_Administrador_Completo.cs#L357) | Guarda `Abrir_r("inventario.txt")` en `archivo`. |
| [358](10_Panel_Administrador_Completo.cs#L358) | Toma esta rama si `archivo == null` se cumple. |
| [360](10_Panel_Administrador_Completo.cs#L360) | Imprime `"No existe inventario.txt: se creara con stock cero."`. |
| [361](10_Panel_Administrador_Completo.cs#L361) | Termina aquí la función y devuelve `guardarInventario()`. |
| [363](10_Panel_Administrador_Completo.cs#L363) | Guarda `""` en `nombre`. |
| [364](10_Panel_Administrador_Completo.cs#L364) | Guarda `0` en `unidades`. |
| [365](10_Panel_Administrador_Completo.cs#L365) | Repite el bloque mientras `true` se cumple. |
| [367](10_Panel_Administrador_Completo.cs#L367) | Guarda `archivo?.ReadLine()` en `lineaLeida9`. |
| [368](10_Panel_Administrador_Completo.cs#L368) | Toma esta rama si `lineaLeida9 != null` se cumple. |
| [370](10_Panel_Administrador_Completo.cs#L370) | Guarda `lineaLeida9` en `nombre`. |
| [372](10_Panel_Administrador_Completo.cs#L372) | Toma esta rama si `lineaLeida9 == null` se cumple. |
| [374](10_Panel_Administrador_Completo.cs#L374) | Sale del ciclo o de la alternativa actual. |
| [376](10_Panel_Administrador_Completo.cs#L376) | Toma esta rama si `nombre == ""` se cumple. |
| [378](10_Panel_Administrador_Completo.cs#L378) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [380](10_Panel_Administrador_Completo.cs#L380) | Guarda `true` en `datoValido10`. |
| [381](10_Panel_Administrador_Completo.cs#L381) | Intenta la operación que puede fallar. |
| [383](10_Panel_Administrador_Completo.cs#L383) | Guarda `int.Parse(PalabraArchivo(archivo))` en `unidades`. |
| [385](10_Panel_Administrador_Completo.cs#L385) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [387](10_Panel_Administrador_Completo.cs#L387) | Guarda `false` en `datoValido10`. |
| [389](10_Panel_Administrador_Completo.cs#L389) | Toma esta rama si `(!(datoValido10)) \|\| (unidades < 0)` se cumple. |
| [391](10_Panel_Administrador_Completo.cs#L391) | Imprime `"Error en los datos de inventario.txt"`. |
| [392](10_Panel_Administrador_Completo.cs#L392) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [393](10_Panel_Administrador_Completo.cs#L393) | Termina aquí la función y devuelve `false`. |
| [395](10_Panel_Administrador_Completo.cs#L395) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [396](10_Panel_Administrador_Completo.cs#L396) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [398](10_Panel_Administrador_Completo.cs#L398) | Toma esta rama si `nombresPerfumes[i] == nombre` se cumple. |
| [400](10_Panel_Administrador_Completo.cs#L400) | Guarda `unidades` en `existencias[i]`. |
| [401](10_Panel_Administrador_Completo.cs#L401) | Sale del ciclo o de la alternativa actual. |
| [405](10_Panel_Administrador_Completo.cs#L405) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [406](10_Panel_Administrador_Completo.cs#L406) | Termina aquí la función y devuelve `true`. |

<a id="10-panel-administrador-completo-l409"></a>

| Línea | Qué hace |
|---:|---|
| [409](10_Panel_Administrador_Completo.cs#L409) | Define `guardarInventario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [411](10_Panel_Administrador_Completo.cs#L411) | Guarda `Abrir_w("inventario.txt")` en `archivo`. |
| [412](10_Panel_Administrador_Completo.cs#L412) | Toma esta rama si `archivo == null` se cumple. |
| [414](10_Panel_Administrador_Completo.cs#L414) | Imprime `"Error al abrir inventario.txt"`. |
| [415](10_Panel_Administrador_Completo.cs#L415) | Termina aquí la función y devuelve `false`. |
| [417](10_Panel_Administrador_Completo.cs#L417) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [419](10_Panel_Administrador_Completo.cs#L419) | Ejecuta `archivo!.Write($"{nombresPerfumes[i]}\n")` con los valores disponibles en este punto. |
| [420](10_Panel_Administrador_Completo.cs#L420) | Ejecuta `archivo!.Write($"{existencias[i]}\n\n")` con los valores disponibles en este punto. |
| [422](10_Panel_Administrador_Completo.cs#L422) | Guarda `archivo != null` en `correcto`. |
| [423](10_Panel_Administrador_Completo.cs#L423) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [424](10_Panel_Administrador_Completo.cs#L424) | Termina aquí la función y devuelve `correcto`. |

<a id="10-panel-administrador-completo-l427"></a>

| Línea | Qué hace |
|---:|---|
| [427](10_Panel_Administrador_Completo.cs#L427) | Define `guardarMenuArchivo` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [429](10_Panel_Administrador_Completo.cs#L429) | Guarda `Abrir_w("menu.txt")` en `archivo`. |
| [430](10_Panel_Administrador_Completo.cs#L430) | Toma esta rama si `archivo == null` se cumple. |
| [432](10_Panel_Administrador_Completo.cs#L432) | Imprime `"Error al abrir menu.txt para guardar"`. |
| [433](10_Panel_Administrador_Completo.cs#L433) | Termina aquí la función y devuelve `false`. |
| [435](10_Panel_Administrador_Completo.cs#L435) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [437](10_Panel_Administrador_Completo.cs#L437) | Ejecuta `archivo!.Write($"{nombresPerfumes[i]}\n")` con los valores disponibles en este punto. |
| [438](10_Panel_Administrador_Completo.cs#L438) | Ejecuta `archivo!.Write($"{preciosPerfumes[i]:F2}\n")` con los valores disponibles en este punto. |
| [440](10_Panel_Administrador_Completo.cs#L440) | Guarda `archivo != null` en `correcto`. |
| [441](10_Panel_Administrador_Completo.cs#L441) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [442](10_Panel_Administrador_Completo.cs#L442) | Termina aquí la función y devuelve `correcto`. |

<a id="10-panel-administrador-completo-l445"></a>

| Línea | Qué hace |
|---:|---|
| [445](10_Panel_Administrador_Completo.cs#L445) | Define `registrarAccion` con los parámetros `string accion`. El cuerpo se ejecuta al invocarla. |
| [447](10_Panel_Administrador_Completo.cs#L447) | Guarda `Abrir_a("auditoria.txt")` en `archivo`. |
| [448](10_Panel_Administrador_Completo.cs#L448) | Toma esta rama si `archivo != null` se cumple. |
| [450](10_Panel_Administrador_Completo.cs#L450) | Ejecuta `archivo!.Write($"{obtenerFecha()} \| {usuarioActivo} \| {accion}\n")` con los valores disponibles en este punto. |
| [451](10_Panel_Administrador_Completo.cs#L451) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="10-panel-administrador-completo-l455"></a>

| Línea | Qué hace |
|---:|---|
| [455](10_Panel_Administrador_Completo.cs#L455) | Define `menuPrincipal` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [457](10_Panel_Administrador_Completo.cs#L457) | Guarda `0` en `opcion`. |
| [458](10_Panel_Administrador_Completo.cs#L458) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [460](10_Panel_Administrador_Completo.cs#L460) | Imprime `"\n============= MENU PRINCIPAL ============="`. |
| [461](10_Panel_Administrador_Completo.cs#L461) | Imprime `$"Usuario: {usuarioActivo} \| Perfil: {perfilActivo}"`. |
| [462](10_Panel_Administrador_Completo.cs#L462) | Imprime `"1. Realizar una venta"`. |
| [463](10_Panel_Administrador_Completo.cs#L463) | Imprime `"2. Ver productos y existencias"`. |
| [464](10_Panel_Administrador_Completo.cs#L464) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [466](10_Panel_Administrador_Completo.cs#L466) | Imprime `"3. Administrar productos e inventario"`. |
| [467](10_Panel_Administrador_Completo.cs#L467) | Imprime `"4. Administrar usuarios"`. |
| [468](10_Panel_Administrador_Completo.cs#L468) | Imprime `"5. Consultar historial de ventas"`. |
| [469](10_Panel_Administrador_Completo.cs#L469) | Imprime `"6. Reporte de ventas"`. |
| [470](10_Panel_Administrador_Completo.cs#L470) | Imprime `"7. Buscar venta por recibo"`. |
| [471](10_Panel_Administrador_Completo.cs#L471) | Imprime `"8. Consultar clientes"`. |
| [473](10_Panel_Administrador_Completo.cs#L473) | Imprime `"9. Cambiar mi propia clave"`. |
| [474](10_Panel_Administrador_Completo.cs#L474) | Imprime `"0. Cerrar sesion"`. |
| [475](10_Panel_Administrador_Completo.cs#L475) | Guarda `leerEntero("Seleccione una opcion: ", 0, 9)` en `opcion`. |
| [476](10_Panel_Administrador_Completo.cs#L476) | Toma esta rama si `((opcion >= 3) && (opcion <= 8)) && (perfilActivo != "Dueno")` se cumple. |
| [478](10_Panel_Administrador_Completo.cs#L478) | Imprime `"Acceso denegado. Solo el Dueno puede administrar."`. |
| [479](10_Panel_Administrador_Completo.cs#L479) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [481](10_Panel_Administrador_Completo.cs#L481) | Toma esta rama si `opcion == 1` se cumple. |
| [483](10_Panel_Administrador_Completo.cs#L483) | Ejecuta `realizarVenta()` con los valores disponibles en este punto. |
| [485](10_Panel_Administrador_Completo.cs#L485) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [487](10_Panel_Administrador_Completo.cs#L487) | Ejecuta `mostrarInventario()` con los valores disponibles en este punto. |
| [489](10_Panel_Administrador_Completo.cs#L489) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [491](10_Panel_Administrador_Completo.cs#L491) | Ejecuta `administrarProductos()` con los valores disponibles en este punto. |
| [493](10_Panel_Administrador_Completo.cs#L493) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [495](10_Panel_Administrador_Completo.cs#L495) | Ejecuta `administrarUsuarios()` con los valores disponibles en este punto. |
| [497](10_Panel_Administrador_Completo.cs#L497) | Toma esta rama si `if (opcion == 5)` se cumple. |
| [499](10_Panel_Administrador_Completo.cs#L499) | Ejecuta `consultarVentas()` con los valores disponibles en este punto. |
| [501](10_Panel_Administrador_Completo.cs#L501) | Toma esta rama si `if (opcion == 6)` se cumple. |
| [503](10_Panel_Administrador_Completo.cs#L503) | Ejecuta `reporteVentas()` con los valores disponibles en este punto. |
| [505](10_Panel_Administrador_Completo.cs#L505) | Toma esta rama si `if (opcion == 7)` se cumple. |
| [507](10_Panel_Administrador_Completo.cs#L507) | Ejecuta `buscarVenta()` con los valores disponibles en este punto. |
| [509](10_Panel_Administrador_Completo.cs#L509) | Toma esta rama si `if (opcion == 8)` se cumple. |
| [511](10_Panel_Administrador_Completo.cs#L511) | Ejecuta `consultarClientes()` con los valores disponibles en este punto. |
| [513](10_Panel_Administrador_Completo.cs#L513) | Toma esta rama si `if (opcion == 9)` se cumple. |
| [515](10_Panel_Administrador_Completo.cs#L515) | Ejecuta `cambiarMiClave()` con los valores disponibles en este punto. |
| [517](10_Panel_Administrador_Completo.cs#L517) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [519](10_Panel_Administrador_Completo.cs#L519) | Imprime `"Sesion finalizada."`. |
| [522](10_Panel_Administrador_Completo.cs#L522) | Repite el bloque mientras `opcion != 0` se cumple. |

<a id="10-panel-administrador-completo-l525"></a>

| Línea | Qué hace |
|---:|---|
| [525](10_Panel_Administrador_Completo.cs#L525) | Define `realizarVenta` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [527](10_Panel_Administrador_Completo.cs#L527) | Toma esta rama si `totalProductos == 0` se cumple. |
| [529](10_Panel_Administrador_Completo.cs#L529) | Imprime `"No hay productos disponibles."`. |
| [530](10_Panel_Administrador_Completo.cs#L530) | Termina aquí la función. |
| [532](10_Panel_Administrador_Completo.cs#L532) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [533](10_Panel_Administrador_Completo.cs#L533) | Guarda `0` en `opcion`. |
| [534](10_Panel_Administrador_Completo.cs#L534) | Guarda `0` en `cantidad`. |
| [535](10_Panel_Administrador_Completo.cs#L535) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [537](10_Panel_Administrador_Completo.cs#L537) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [538](10_Panel_Administrador_Completo.cs#L538) | Guarda `leerEntero("\nSeleccione una opcion: ", 0, totalProductos)` en `opcion`. |
| [539](10_Panel_Administrador_Completo.cs#L539) | Toma esta rama si `opcion != 0` se cumple. |
| [541](10_Panel_Administrador_Completo.cs#L541) | Guarda `existencias[opcion - 1] - cantidades[opcion - 1]` en `disponible`. |
| [542](10_Panel_Administrador_Completo.cs#L542) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [543](10_Panel_Administrador_Completo.cs#L543) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [544](10_Panel_Administrador_Completo.cs#L544) | Imprime `$"Unidades disponibles: {disponible}"`. |
| [545](10_Panel_Administrador_Completo.cs#L545) | Toma esta rama si `disponible == 0` se cumple. |
| [547](10_Panel_Administrador_Completo.cs#L547) | Imprime `"No hay suficientes unidades de este producto."`. |
| [548](10_Panel_Administrador_Completo.cs#L548) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [550](10_Panel_Administrador_Completo.cs#L550) | Guarda `leerEntero("Cantidad que desea comprar: ", 1, disponible)` en `cantidad`. |
| [551](10_Panel_Administrador_Completo.cs#L551) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [552](10_Panel_Administrador_Completo.cs#L552) | Imprime `"\nProducto agregado a su pedido."`. |
| [553](10_Panel_Administrador_Completo.cs#L553) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [556](10_Panel_Administrador_Completo.cs#L556) | Repite el bloque mientras `opcion != 0` se cumple. |
| [557](10_Panel_Administrador_Completo.cs#L557) | Guarda `0` en `totalUnidades`. |
| [558](10_Panel_Administrador_Completo.cs#L558) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [560](10_Panel_Administrador_Completo.cs#L560) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [562](10_Panel_Administrador_Completo.cs#L562) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [564](10_Panel_Administrador_Completo.cs#L564) | Imprime `"No se realizo ninguna compra."`. |
| [565](10_Panel_Administrador_Completo.cs#L565) | Termina aquí la función. |
| [567](10_Panel_Administrador_Completo.cs#L567) | Guarda `leerTexto("\nIntroduzca el nombre del cliente: ", 29)` en `nombreCliente`. |
| [568](10_Panel_Administrador_Completo.cs#L568) | Guarda `leerTexto("Introduzca el numero de telefono: ", 30)` en `telefonoCliente`. |
| [569](10_Panel_Administrador_Completo.cs#L569) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [570](10_Panel_Administrador_Completo.cs#L570) | Guarda `obtenerFecha()` en `fecha`. |
| [571](10_Panel_Administrador_Completo.cs#L571) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [573](10_Panel_Administrador_Completo.cs#L573) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [575](10_Panel_Administrador_Completo.cs#L575) | Resta del valor anterior de `existencias[i]` la expresión `cantidades[i]`. |
| [577](10_Panel_Administrador_Completo.cs#L577) | Toma esta rama si `!(guardarInventario())` se cumple. |
| [579](10_Panel_Administrador_Completo.cs#L579) | Imprime `"No se pudo actualizar el inventario. Venta cancelada."`. |
| [580](10_Panel_Administrador_Completo.cs#L580) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [582](10_Panel_Administrador_Completo.cs#L582) | Añade al valor anterior de `existencias[i]` la expresión `cantidades[i]`. |
| [584](10_Panel_Administrador_Completo.cs#L584) | Termina aquí la función. |
| [587](10_Panel_Administrador_Completo.cs#L587) | Toma esta rama si `!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [590](10_Panel_Administrador_Completo.cs#L590) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [592](10_Panel_Administrador_Completo.cs#L592) | Añade al valor anterior de `existencias[i]` la expresión `cantidades[i]`. |
| [594](10_Panel_Administrador_Completo.cs#L594) | Ejecuta `guardarInventario()` con los valores disponibles en este punto. |
| [595](10_Panel_Administrador_Completo.cs#L595) | Imprime `"La venta no fue registrada."`. |
| [596](10_Panel_Administrador_Completo.cs#L596) | Termina aquí la función. |
| [598](10_Panel_Administrador_Completo.cs#L598) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [599](10_Panel_Administrador_Completo.cs#L599) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [600](10_Panel_Administrador_Completo.cs#L600) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [601](10_Panel_Administrador_Completo.cs#L601) | Ejecuta `registrarAccion("Realizo una venta")` con los valores disponibles en este punto. |

<a id="10-panel-administrador-completo-l604"></a>

| Línea | Qué hace |
|---:|---|
| [604](10_Panel_Administrador_Completo.cs#L604) | Define `mostrarInventario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [606](10_Panel_Administrador_Completo.cs#L606) | Imprime `"\n==================== INVENTARIO ===================="`. |
| [607](10_Panel_Administrador_Completo.cs#L607) | Imprime `$"{"Opcion",-7}{"Producto",-40}{"Precio",12}{"Unidades",10}"`. |
| [608](10_Panel_Administrador_Completo.cs#L608) | Imprime `"---------------------------------------------------------------------"`. |
| [609](10_Panel_Administrador_Completo.cs#L609) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [611](10_Panel_Administrador_Completo.cs#L611) | Imprime `$"{i + 1,-7}{nombresPerfumes[i],-40}{preciosPerfumes[i],12:F2}{existencias[i],10}"`. |

<a id="10-panel-administrador-completo-l615"></a>

| Línea | Qué hace |
|---:|---|
| [615](10_Panel_Administrador_Completo.cs#L615) | Define `mostrarExistenciasBajas` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [617](10_Panel_Administrador_Completo.cs#L617) | Imprime `"\n===== PRODUCTOS CON POCAS EXISTENCIAS (0 A 3) ====="`. |
| [618](10_Panel_Administrador_Completo.cs#L618) | Guarda `false` en `hay`. |
| [619](10_Panel_Administrador_Completo.cs#L619) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [621](10_Panel_Administrador_Completo.cs#L621) | Toma esta rama si `existencias[i] <= 3` se cumple. |
| [623](10_Panel_Administrador_Completo.cs#L623) | Imprime `$"{nombresPerfumes[i]}: {existencias[i]} unidades"`. |
| [624](10_Panel_Administrador_Completo.cs#L624) | Guarda `true` en `hay`. |
| [627](10_Panel_Administrador_Completo.cs#L627) | Toma esta rama si `!(hay)` se cumple. |
| [629](10_Panel_Administrador_Completo.cs#L629) | Imprime `"No hay productos con existencias bajas."`. |

<a id="10-panel-administrador-completo-l633"></a>

| Línea | Qué hace |
|---:|---|
| [633](10_Panel_Administrador_Completo.cs#L633) | Define `mostrarValorInventario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [635](10_Panel_Administrador_Completo.cs#L635) | Guarda `0` en `valor`. |
| [636](10_Panel_Administrador_Completo.cs#L636) | Guarda `0` en `unidades`. |
| [637](10_Panel_Administrador_Completo.cs#L637) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [639](10_Panel_Administrador_Completo.cs#L639) | Añade al valor anterior de `valor` la expresión `preciosPerfumes[i] * existencias[i]`. |
| [640](10_Panel_Administrador_Completo.cs#L640) | Añade al valor anterior de `unidades` la expresión `existencias[i]`. |
| [642](10_Panel_Administrador_Completo.cs#L642) | Imprime `$"\nUnidades en inventario: {unidades}"`. |
| [643](10_Panel_Administrador_Completo.cs#L643) | Imprime `$"Valor a precios de venta: RD$ {valor:F2}"`. |

<a id="10-panel-administrador-completo-l646"></a>

| Línea | Qué hace |
|---:|---|
| [646](10_Panel_Administrador_Completo.cs#L646) | Define `administrarProductos` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [648](10_Panel_Administrador_Completo.cs#L648) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [650](10_Panel_Administrador_Completo.cs#L650) | Imprime `"Acceso denegado."`. |
| [651](10_Panel_Administrador_Completo.cs#L651) | Termina aquí la función. |
| [653](10_Panel_Administrador_Completo.cs#L653) | Guarda `0` en `opcion`. |
| [654](10_Panel_Administrador_Completo.cs#L654) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [656](10_Panel_Administrador_Completo.cs#L656) | Imprime `"\n========= ADMINISTRAR PRODUCTOS ========="`. |
| [657](10_Panel_Administrador_Completo.cs#L657) | Imprime `"1. Ver inventario"`. |
| [658](10_Panel_Administrador_Completo.cs#L658) | Imprime `"2. Agregar producto"`. |
| [659](10_Panel_Administrador_Completo.cs#L659) | Imprime `"3. Cambiar precio"`. |
| [660](10_Panel_Administrador_Completo.cs#L660) | Imprime `"4. Recibir mercancia (sumar existencias)"`. |
| [661](10_Panel_Administrador_Completo.cs#L661) | Imprime `"5. Ajustar existencias"`. |
| [662](10_Panel_Administrador_Completo.cs#L662) | Imprime `"6. Cambiar nombre de producto"`. |
| [663](10_Panel_Administrador_Completo.cs#L663) | Imprime `"7. Eliminar producto sin existencias"`. |
| [664](10_Panel_Administrador_Completo.cs#L664) | Imprime `"8. Consultar existencias bajas"`. |
| [665](10_Panel_Administrador_Completo.cs#L665) | Imprime `"9. Valor del inventario"`. |
| [666](10_Panel_Administrador_Completo.cs#L666) | Imprime `"0. Volver"`. |
| [667](10_Panel_Administrador_Completo.cs#L667) | Guarda `leerEntero("Opcion: ", 0, 9)` en `opcion`. |
| [668](10_Panel_Administrador_Completo.cs#L668) | Toma esta rama si `opcion == 0` se cumple. |
| [670](10_Panel_Administrador_Completo.cs#L670) | Sale del ciclo o de la alternativa actual. |
| [672](10_Panel_Administrador_Completo.cs#L672) | Toma esta rama si `opcion == 1` se cumple. |
| [674](10_Panel_Administrador_Completo.cs#L674) | Ejecuta `mostrarInventario()` con los valores disponibles en este punto. |
| [675](10_Panel_Administrador_Completo.cs#L675) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [677](10_Panel_Administrador_Completo.cs#L677) | Toma esta rama si `opcion == 8` se cumple. |
| [679](10_Panel_Administrador_Completo.cs#L679) | Ejecuta `mostrarExistenciasBajas()` con los valores disponibles en este punto. |
| [680](10_Panel_Administrador_Completo.cs#L680) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [682](10_Panel_Administrador_Completo.cs#L682) | Toma esta rama si `opcion == 9` se cumple. |
| [684](10_Panel_Administrador_Completo.cs#L684) | Ejecuta `mostrarValorInventario()` con los valores disponibles en este punto. |
| [685](10_Panel_Administrador_Completo.cs#L685) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [687](10_Panel_Administrador_Completo.cs#L687) | Toma esta rama si `opcion == 2` se cumple. |
| [689](10_Panel_Administrador_Completo.cs#L689) | Toma esta rama si `totalProductos >= MAX_PRODUCTOS` se cumple. |
| [691](10_Panel_Administrador_Completo.cs#L691) | Imprime `"Limite de productos alcanzado."`. |
| [692](10_Panel_Administrador_Completo.cs#L692) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [694](10_Panel_Administrador_Completo.cs#L694) | Guarda `leerTexto("Nombre del perfume: ", 40)` en `nombre`. |
| [695](10_Panel_Administrador_Completo.cs#L695) | Guarda `false` en `repetido`. |
| [696](10_Panel_Administrador_Completo.cs#L696) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [698](10_Panel_Administrador_Completo.cs#L698) | Toma esta rama si `nombresPerfumes[i] == nombre` se cumple. |
| [700](10_Panel_Administrador_Completo.cs#L700) | Guarda `true` en `repetido`. |
| [703](10_Panel_Administrador_Completo.cs#L703) | Toma esta rama si `repetido` se cumple. |
| [705](10_Panel_Administrador_Completo.cs#L705) | Imprime `"Ese perfume ya existe."`. |
| [706](10_Panel_Administrador_Completo.cs#L706) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [708](10_Panel_Administrador_Completo.cs#L708) | Guarda `leerPrecio("Precio: RD$ ")` en `precio`. |
| [709](10_Panel_Administrador_Completo.cs#L709) | Guarda `leerEntero("Existencias iniciales: ", 0, 1000000)` en `stock`. |
| [710](10_Panel_Administrador_Completo.cs#L710) | Guarda `nombre` en `nombresPerfumes[totalProductos]`. |
| [711](10_Panel_Administrador_Completo.cs#L711) | Guarda `precio` en `preciosPerfumes[totalProductos]`. |
| [712](10_Panel_Administrador_Completo.cs#L712) | Guarda `stock` en `existencias[totalProductos]`. |
| [713](10_Panel_Administrador_Completo.cs#L713) | Incrementa `totalProductos` en una unidad. |
| [714](10_Panel_Administrador_Completo.cs#L714) | Toma esta rama si `(guardarMenuArchivo()) && (guardarInventario())` se cumple. |
| [716](10_Panel_Administrador_Completo.cs#L716) | Imprime `"Producto agregado y guardado."`. |
| [717](10_Panel_Administrador_Completo.cs#L717) | Ejecuta `registrarAccion("Creo producto " + nombre)` con los valores disponibles en este punto. |
| [719](10_Panel_Administrador_Completo.cs#L719) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [721](10_Panel_Administrador_Completo.cs#L721) | Imprime `"Revise menu.txt e inventario.txt."`. |
| [723](10_Panel_Administrador_Completo.cs#L723) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [725](10_Panel_Administrador_Completo.cs#L725) | Ejecuta `mostrarInventario()` con los valores disponibles en este punto. |
| [726](10_Panel_Administrador_Completo.cs#L726) | Guarda `leerEntero("Numero del producto (0 para cancelar): ", 0, totalProductos)` en `indice`. |
| [727](10_Panel_Administrador_Completo.cs#L727) | Toma esta rama si `indice == 0` se cumple. |
| [729](10_Panel_Administrador_Completo.cs#L729) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [731](10_Panel_Administrador_Completo.cs#L731) | Decrementa `indice` en una unidad. |
| [732](10_Panel_Administrador_Completo.cs#L732) | Toma esta rama si `opcion == 3` se cumple. |
| [734](10_Panel_Administrador_Completo.cs#L734) | Guarda `leerPrecio("Nuevo precio: RD$ ")` en `precio`. |
| [735](10_Panel_Administrador_Completo.cs#L735) | Guarda `precio` en `preciosPerfumes[indice]`. |
| [736](10_Panel_Administrador_Completo.cs#L736) | Toma esta rama si `guardarMenuArchivo()` se cumple. |
| [738](10_Panel_Administrador_Completo.cs#L738) | Imprime `"Precio actualizado."`. |
| [739](10_Panel_Administrador_Completo.cs#L739) | Ejecuta `registrarAccion("Cambio precio " + nombresPerfumes[indice])` con los valores disponibles en este punto. |
| [742](10_Panel_Administrador_Completo.cs#L742) | Toma esta rama si `opcion == 4` se cumple. |
| [744](10_Panel_Administrador_Completo.cs#L744) | Guarda `leerEntero("Unidades que entraron: ", 1, 1000000)` en `unidades`. |
| [745](10_Panel_Administrador_Completo.cs#L745) | Toma esta rama si `existencias[indice] > 1000000 - unidades` se cumple. |
| [747](10_Panel_Administrador_Completo.cs#L747) | Imprime `"Se excede el limite de existencias."`. |
| [748](10_Panel_Administrador_Completo.cs#L748) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [750](10_Panel_Administrador_Completo.cs#L750) | Añade al valor anterior de `existencias[indice]` la expresión `unidades`. |
| [751](10_Panel_Administrador_Completo.cs#L751) | Toma esta rama si `guardarInventario()` se cumple. |
| [753](10_Panel_Administrador_Completo.cs#L753) | Imprime `"Existencias actualizadas."`. |
| [754](10_Panel_Administrador_Completo.cs#L754) | Ejecuta `registrarAccion("Recibio inventario " + nombresPerfumes[indice])` con los valores disponibles en este punto. |
| [757](10_Panel_Administrador_Completo.cs#L757) | Toma esta rama si `opcion == 5` se cumple. |
| [759](10_Panel_Administrador_Completo.cs#L759) | Guarda `leerEntero("Nueva cantidad disponible: ", 0, 1000000)` en `nuevo`. |
| [760](10_Panel_Administrador_Completo.cs#L760) | Guarda `nuevo` en `existencias[indice]`. |
| [761](10_Panel_Administrador_Completo.cs#L761) | Toma esta rama si `guardarInventario()` se cumple. |
| [763](10_Panel_Administrador_Completo.cs#L763) | Imprime `"Existencias ajustadas."`. |
| [764](10_Panel_Administrador_Completo.cs#L764) | Ejecuta `registrarAccion("Ajusto inventario " + nombresPerfumes[indice])` con los valores disponibles en este punto. |
| [767](10_Panel_Administrador_Completo.cs#L767) | Toma esta rama si `opcion == 6` se cumple. |
| [769](10_Panel_Administrador_Completo.cs#L769) | Guarda `leerTexto("Nuevo nombre: ", 40)` en `nuevo`. |
| [770](10_Panel_Administrador_Completo.cs#L770) | Guarda `false` en `repetido`. |
| [771](10_Panel_Administrador_Completo.cs#L771) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [773](10_Panel_Administrador_Completo.cs#L773) | Toma esta rama si `(i != indice) && (nombresPerfumes[i] == nuevo)` se cumple. |
| [775](10_Panel_Administrador_Completo.cs#L775) | Guarda `true` en `repetido`. |
| [778](10_Panel_Administrador_Completo.cs#L778) | Toma esta rama si `repetido` se cumple. |
| [780](10_Panel_Administrador_Completo.cs#L780) | Imprime `"Ya existe un producto con ese nombre."`. |
| [781](10_Panel_Administrador_Completo.cs#L781) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [783](10_Panel_Administrador_Completo.cs#L783) | Guarda `nombresPerfumes[indice]` en `anterior`. |
| [784](10_Panel_Administrador_Completo.cs#L784) | Guarda `nuevo` en `nombresPerfumes[indice]`. |
| [785](10_Panel_Administrador_Completo.cs#L785) | Toma esta rama si `(guardarMenuArchivo()) && (guardarInventario())` se cumple. |
| [787](10_Panel_Administrador_Completo.cs#L787) | Imprime `"Nombre actualizado."`. |
| [788](10_Panel_Administrador_Completo.cs#L788) | Ejecuta `registrarAccion("Renombro " + anterior + " a " + nuevo)` con los valores disponibles en este punto. |
| [791](10_Panel_Administrador_Completo.cs#L791) | Toma esta rama si `opcion == 7` se cumple. |
| [793](10_Panel_Administrador_Completo.cs#L793) | Toma esta rama si `existencias[indice] > 0` se cumple. |
| [795](10_Panel_Administrador_Completo.cs#L795) | Imprime `"No se puede eliminar: tiene existencias."`. |
| [796](10_Panel_Administrador_Completo.cs#L796) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [798](10_Panel_Administrador_Completo.cs#L798) | Toma esta rama si `totalProductos == 1` se cumple. |
| [800](10_Panel_Administrador_Completo.cs#L800) | Imprime `"Debe existir al menos un producto."`. |
| [801](10_Panel_Administrador_Completo.cs#L801) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [803](10_Panel_Administrador_Completo.cs#L803) | Guarda `nombresPerfumes[indice]` en `nombre`. |
| [804](10_Panel_Administrador_Completo.cs#L804) | Controla el índice con inicialización, condición de continuación y actualización: `int i = indice; i < totalProductos - 1; i++`. |
| [806](10_Panel_Administrador_Completo.cs#L806) | Guarda `nombresPerfumes[i + 1]` en `nombresPerfumes[i]`. |
| [807](10_Panel_Administrador_Completo.cs#L807) | Guarda `preciosPerfumes[i + 1]` en `preciosPerfumes[i]`. |
| [808](10_Panel_Administrador_Completo.cs#L808) | Guarda `existencias[i + 1]` en `existencias[i]`. |
| [810](10_Panel_Administrador_Completo.cs#L810) | Decrementa `totalProductos` en una unidad. |
| [811](10_Panel_Administrador_Completo.cs#L811) | Toma esta rama si `(guardarMenuArchivo()) && (guardarInventario())` se cumple. |
| [813](10_Panel_Administrador_Completo.cs#L813) | Imprime `"Producto eliminado."`. |
| [814](10_Panel_Administrador_Completo.cs#L814) | Ejecuta `registrarAccion("Elimino producto " + nombre)` con los valores disponibles en este punto. |
| [818](10_Panel_Administrador_Completo.cs#L818) | Repite el bloque mientras `opcion != 0` se cumple. |

<a id="10-panel-administrador-completo-l821"></a>

| Línea | Qué hace |
|---:|---|
| [821](10_Panel_Administrador_Completo.cs#L821) | Define `listarUsuarios` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [823](10_Panel_Administrador_Completo.cs#L823) | Imprime `"\n===== USUARIOS REGISTRADOS ====="`. |
| [824](10_Panel_Administrador_Completo.cs#L824) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalUsuarios; i++`. |
| [826](10_Panel_Administrador_Completo.cs#L826) | Imprime `$"{i + 1}. {nombresUsuarios[i]} - {perfilesUsuarios[i]}"`. |

<a id="10-panel-administrador-completo-l830"></a>

| Línea | Qué hace |
|---:|---|
| [830](10_Panel_Administrador_Completo.cs#L830) | Define `administrarUsuarios` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [832](10_Panel_Administrador_Completo.cs#L832) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [834](10_Panel_Administrador_Completo.cs#L834) | Imprime `"Acceso denegado."`. |
| [835](10_Panel_Administrador_Completo.cs#L835) | Termina aquí la función. |
| [837](10_Panel_Administrador_Completo.cs#L837) | Guarda `0` en `opcion`. |
| [838](10_Panel_Administrador_Completo.cs#L838) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [840](10_Panel_Administrador_Completo.cs#L840) | Imprime `"\n========= ADMINISTRAR USUARIOS ========="`. |
| [841](10_Panel_Administrador_Completo.cs#L841) | Imprime `"1. Listar usuarios"`. |
| [842](10_Panel_Administrador_Completo.cs#L842) | Imprime `"2. Crear usuario"`. |
| [843](10_Panel_Administrador_Completo.cs#L843) | Imprime `"3. Cambiar clave de usuario"`. |
| [844](10_Panel_Administrador_Completo.cs#L844) | Imprime `"4. Cambiar perfil (Dueno / Vendedor)"`. |
| [845](10_Panel_Administrador_Completo.cs#L845) | Imprime `"5. Eliminar usuario"`. |
| [846](10_Panel_Administrador_Completo.cs#L846) | Imprime `"0. Volver"`. |
| [847](10_Panel_Administrador_Completo.cs#L847) | Guarda `leerEntero("Opcion: ", 0, 5)` en `opcion`. |
| [848](10_Panel_Administrador_Completo.cs#L848) | Toma esta rama si `opcion == 0` se cumple. |
| [850](10_Panel_Administrador_Completo.cs#L850) | Sale del ciclo o de la alternativa actual. |
| [852](10_Panel_Administrador_Completo.cs#L852) | Toma esta rama si `opcion == 1` se cumple. |
| [854](10_Panel_Administrador_Completo.cs#L854) | Ejecuta `listarUsuarios()` con los valores disponibles en este punto. |
| [855](10_Panel_Administrador_Completo.cs#L855) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [857](10_Panel_Administrador_Completo.cs#L857) | Toma esta rama si `opcion == 2` se cumple. |
| [859](10_Panel_Administrador_Completo.cs#L859) | Toma esta rama si `totalUsuarios >= MAX_USUARIOS` se cumple. |
| [861](10_Panel_Administrador_Completo.cs#L861) | Imprime `"Limite de usuarios alcanzado."`. |
| [862](10_Panel_Administrador_Completo.cs#L862) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [864](10_Panel_Administrador_Completo.cs#L864) | Guarda `leerTexto("Nuevo usuario: ", 15)` en `nombre`. |
| [865](10_Panel_Administrador_Completo.cs#L865) | Toma esta rama si `buscarUsuario(nombre) != -1` se cumple. |
| [867](10_Panel_Administrador_Completo.cs#L867) | Imprime `"Ese nombre de usuario ya existe."`. |
| [868](10_Panel_Administrador_Completo.cs#L868) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [870](10_Panel_Administrador_Completo.cs#L870) | Guarda `leerTexto("Clave del nuevo usuario: ", 50)` en `clave`. |
| [871](10_Panel_Administrador_Completo.cs#L871) | Guarda `leerEntero("Perfil (1 Dueno, 2 Vendedor): ", 1, 2)` en `tipo`. |
| [872](10_Panel_Administrador_Completo.cs#L872) | Guarda `nombre` en `nombresUsuarios[totalUsuarios]`. |
| [873](10_Panel_Administrador_Completo.cs#L873) | Guarda `clave` en `clavesUsuarios[totalUsuarios]`. |
| [874](10_Panel_Administrador_Completo.cs#L874) | Guarda `((tipo == 1 ? "Dueno" : "Vendedor"))` en `perfilesUsuarios[totalUsuarios]`. |
| [875](10_Panel_Administrador_Completo.cs#L875) | Incrementa `totalUsuarios` en una unidad. |
| [876](10_Panel_Administrador_Completo.cs#L876) | Toma esta rama si `guardarUsuarios()` se cumple. |
| [878](10_Panel_Administrador_Completo.cs#L878) | Imprime `"Usuario creado."`. |
| [879](10_Panel_Administrador_Completo.cs#L879) | Ejecuta `registrarAccion("Creo usuario " + nombre)` con los valores disponibles en este punto. |
| [881](10_Panel_Administrador_Completo.cs#L881) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [883](10_Panel_Administrador_Completo.cs#L883) | Ejecuta `listarUsuarios()` con los valores disponibles en este punto. |
| [884](10_Panel_Administrador_Completo.cs#L884) | Guarda `leerEntero("Numero de usuario (0 para cancelar): ", 0, totalUsuarios)` en `indice`. |
| [885](10_Panel_Administrador_Completo.cs#L885) | Toma esta rama si `indice == 0` se cumple. |
| [887](10_Panel_Administrador_Completo.cs#L887) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [889](10_Panel_Administrador_Completo.cs#L889) | Decrementa `indice` en una unidad. |
| [890](10_Panel_Administrador_Completo.cs#L890) | Toma esta rama si `opcion == 3` se cumple. |
| [892](10_Panel_Administrador_Completo.cs#L892) | Guarda `leerTexto("Nueva clave: ", 50)` en `clave`. |
| [893](10_Panel_Administrador_Completo.cs#L893) | Guarda `clave` en `clavesUsuarios[indice]`. |
| [894](10_Panel_Administrador_Completo.cs#L894) | Toma esta rama si `guardarUsuarios()` se cumple. |
| [896](10_Panel_Administrador_Completo.cs#L896) | Imprime `"Clave actualizada."`. |
| [897](10_Panel_Administrador_Completo.cs#L897) | Ejecuta `registrarAccion("Restablecio clave de " + nombresUsuarios[indice])` con los valores disponibles en este punto. |
| [900](10_Panel_Administrador_Completo.cs#L900) | Toma esta rama si `opcion == 4` se cumple. |
| [902](10_Panel_Administrador_Completo.cs#L902) | Toma esta rama si `nombresUsuarios[indice] == usuarioActivo` se cumple. |
| [904](10_Panel_Administrador_Completo.cs#L904) | Imprime `"No puede cambiar su propio perfil mientras esta conectado."`. |
| [905](10_Panel_Administrador_Completo.cs#L905) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [907](10_Panel_Administrador_Completo.cs#L907) | Guarda `leerEntero("Nuevo perfil (1 Dueno, 2 Vendedor): ", 1, 2)` en `tipo`. |
| [908](10_Panel_Administrador_Completo.cs#L908) | Toma esta rama si `((tipo == 2) && (perfilesUsuarios[indice] == "Dueno")) && (contarDuenos() == 1)` se cumple. |
| [910](10_Panel_Administrador_Completo.cs#L910) | Imprime `"Debe permanecer al menos un Dueno."`. |
| [911](10_Panel_Administrador_Completo.cs#L911) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [913](10_Panel_Administrador_Completo.cs#L913) | Guarda `((tipo == 1 ? "Dueno" : "Vendedor"))` en `perfilesUsuarios[indice]`. |
| [914](10_Panel_Administrador_Completo.cs#L914) | Toma esta rama si `guardarUsuarios()` se cumple. |
| [916](10_Panel_Administrador_Completo.cs#L916) | Imprime `"Perfil actualizado."`. |
| [917](10_Panel_Administrador_Completo.cs#L917) | Ejecuta `registrarAccion("Cambio perfil de " + nombresUsuarios[indice])` con los valores disponibles en este punto. |
| [920](10_Panel_Administrador_Completo.cs#L920) | Toma esta rama si `opcion == 5` se cumple. |
| [922](10_Panel_Administrador_Completo.cs#L922) | Toma esta rama si `nombresUsuarios[indice] == usuarioActivo` se cumple. |
| [924](10_Panel_Administrador_Completo.cs#L924) | Imprime `"No puede eliminar la cuenta conectada."`. |
| [925](10_Panel_Administrador_Completo.cs#L925) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [927](10_Panel_Administrador_Completo.cs#L927) | Toma esta rama si `(perfilesUsuarios[indice] == "Dueno") && (contarDuenos() == 1)` se cumple. |
| [929](10_Panel_Administrador_Completo.cs#L929) | Imprime `"No puede borrar el ultimo Dueno."`. |
| [930](10_Panel_Administrador_Completo.cs#L930) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [932](10_Panel_Administrador_Completo.cs#L932) | Guarda `nombresUsuarios[indice]` en `nombre`. |
| [933](10_Panel_Administrador_Completo.cs#L933) | Controla el índice con inicialización, condición de continuación y actualización: `int i = indice; i < totalUsuarios - 1; i++`. |
| [935](10_Panel_Administrador_Completo.cs#L935) | Guarda `nombresUsuarios[i + 1]` en `nombresUsuarios[i]`. |
| [936](10_Panel_Administrador_Completo.cs#L936) | Guarda `clavesUsuarios[i + 1]` en `clavesUsuarios[i]`. |
| [937](10_Panel_Administrador_Completo.cs#L937) | Guarda `perfilesUsuarios[i + 1]` en `perfilesUsuarios[i]`. |
| [939](10_Panel_Administrador_Completo.cs#L939) | Decrementa `totalUsuarios` en una unidad. |
| [940](10_Panel_Administrador_Completo.cs#L940) | Toma esta rama si `guardarUsuarios()` se cumple. |
| [942](10_Panel_Administrador_Completo.cs#L942) | Imprime `"Usuario eliminado."`. |
| [943](10_Panel_Administrador_Completo.cs#L943) | Ejecuta `registrarAccion("Elimino usuario " + nombre)` con los valores disponibles en este punto. |
| [947](10_Panel_Administrador_Completo.cs#L947) | Repite el bloque mientras `opcion != 0` se cumple. |

<a id="10-panel-administrador-completo-l950"></a>

| Línea | Qué hace |
|---:|---|
| [950](10_Panel_Administrador_Completo.cs#L950) | Define `cambiarMiClave` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [952](10_Panel_Administrador_Completo.cs#L952) | Guarda `buscarUsuario(usuarioActivo)` en `indice`. |
| [953](10_Panel_Administrador_Completo.cs#L953) | Toma esta rama si `indice == -1` se cumple. |
| [955](10_Panel_Administrador_Completo.cs#L955) | Termina aquí la función. |
| [957](10_Panel_Administrador_Completo.cs#L957) | Guarda `leerTexto("Clave actual: ", 50)` en `anterior`. |
| [958](10_Panel_Administrador_Completo.cs#L958) | Toma esta rama si `anterior != clavesUsuarios[indice]` se cumple. |
| [960](10_Panel_Administrador_Completo.cs#L960) | Imprime `"Clave actual incorrecta."`. |
| [961](10_Panel_Administrador_Completo.cs#L961) | Termina aquí la función. |
| [963](10_Panel_Administrador_Completo.cs#L963) | Guarda `leerTexto("Clave nueva: ", 50)` en `nueva`. |
| [964](10_Panel_Administrador_Completo.cs#L964) | Guarda `leerTexto("Repetir clave nueva: ", 50)` en `confirmacion`. |
| [965](10_Panel_Administrador_Completo.cs#L965) | Toma esta rama si `nueva != confirmacion` se cumple. |
| [967](10_Panel_Administrador_Completo.cs#L967) | Imprime `"Las claves nuevas no coinciden."`. |
| [968](10_Panel_Administrador_Completo.cs#L968) | Termina aquí la función. |
| [970](10_Panel_Administrador_Completo.cs#L970) | Guarda `nueva` en `clavesUsuarios[indice]`. |
| [971](10_Panel_Administrador_Completo.cs#L971) | Toma esta rama si `guardarUsuarios()` se cumple. |
| [973](10_Panel_Administrador_Completo.cs#L973) | Imprime `"Clave cambiada correctamente."`. |
| [974](10_Panel_Administrador_Completo.cs#L974) | Ejecuta `registrarAccion("Cambio su propia clave")` con los valores disponibles en este punto. |

<a id="10-panel-administrador-completo-l978"></a>

| Línea | Qué hace |
|---:|---|
| [978](10_Panel_Administrador_Completo.cs#L978) | Define `consultarVentas` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [980](10_Panel_Administrador_Completo.cs#L980) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [982](10_Panel_Administrador_Completo.cs#L982) | Imprime `"Acceso denegado."`. |
| [983](10_Panel_Administrador_Completo.cs#L983) | Termina aquí la función. |
| [985](10_Panel_Administrador_Completo.cs#L985) | Guarda `Abrir_r("ventas.txt")` en `archivo`. |
| [986](10_Panel_Administrador_Completo.cs#L986) | Toma esta rama si `archivo == null` se cumple. |
| [988](10_Panel_Administrador_Completo.cs#L988) | Imprime `"Todavia no hay ventas."`. |
| [989](10_Panel_Administrador_Completo.cs#L989) | Termina aquí la función. |
| [991](10_Panel_Administrador_Completo.cs#L991) | Guarda `""` en `linea`. |
| [992](10_Panel_Administrador_Completo.cs#L992) | Imprime `"\n================ HISTORIAL DE VENTAS ================"`. |
| [993](10_Panel_Administrador_Completo.cs#L993) | Repite el bloque mientras `true` se cumple. |
| [995](10_Panel_Administrador_Completo.cs#L995) | Guarda `archivo?.ReadLine()` en `lineaLeida11`. |
| [996](10_Panel_Administrador_Completo.cs#L996) | Toma esta rama si `lineaLeida11 != null` se cumple. |
| [998](10_Panel_Administrador_Completo.cs#L998) | Guarda `lineaLeida11` en `linea`. |
| [1000](10_Panel_Administrador_Completo.cs#L1000) | Toma esta rama si `lineaLeida11 == null` se cumple. |
| [1002](10_Panel_Administrador_Completo.cs#L1002) | Sale del ciclo o de la alternativa actual. |
| [1004](10_Panel_Administrador_Completo.cs#L1004) | Imprime `$"{linea}"`. |
| [1006](10_Panel_Administrador_Completo.cs#L1006) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="10-panel-administrador-completo-l1009"></a>

| Línea | Qué hace |
|---:|---|
| [1009](10_Panel_Administrador_Completo.cs#L1009) | Define `buscarVenta` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [1011](10_Panel_Administrador_Completo.cs#L1011) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [1013](10_Panel_Administrador_Completo.cs#L1013) | Imprime `"Acceso denegado."`. |
| [1014](10_Panel_Administrador_Completo.cs#L1014) | Termina aquí la función. |
| [1016](10_Panel_Administrador_Completo.cs#L1016) | Guarda `leerEntero("Numero de recibo a buscar: ", 1, 100000000)` en `buscado`. |
| [1017](10_Panel_Administrador_Completo.cs#L1017) | Guarda `Abrir_r("ventas.txt")` en `archivo`. |
| [1018](10_Panel_Administrador_Completo.cs#L1018) | Toma esta rama si `archivo == null` se cumple. |
| [1020](10_Panel_Administrador_Completo.cs#L1020) | Imprime `"Todavia no hay ventas."`. |
| [1021](10_Panel_Administrador_Completo.cs#L1021) | Termina aquí la función. |
| [1023](10_Panel_Administrador_Completo.cs#L1023) | Guarda `""` en `linea`. |
| [1024](10_Panel_Administrador_Completo.cs#L1024) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [1025](10_Panel_Administrador_Completo.cs#L1025) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [1026](10_Panel_Administrador_Completo.cs#L1026) | Guarda `0` en `numero`. |
| [1027](10_Panel_Administrador_Completo.cs#L1027) | Guarda `false` en `encontrado`. |
| [1028](10_Panel_Administrador_Completo.cs#L1028) | Repite el bloque mientras `true` se cumple. |
| [1030](10_Panel_Administrador_Completo.cs#L1030) | Guarda `true` en `datoValido12`. |
| [1031](10_Panel_Administrador_Completo.cs#L1031) | Intenta la operación que puede fallar. |
| [1033](10_Panel_Administrador_Completo.cs#L1033) | Guarda `int.Parse(PalabraArchivo(archivo))` en `numero`. |
| [1035](10_Panel_Administrador_Completo.cs#L1035) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [1037](10_Panel_Administrador_Completo.cs#L1037) | Guarda `false` en `datoValido12`. |
| [1039](10_Panel_Administrador_Completo.cs#L1039) | Toma esta rama si `!(datoValido12)` se cumple. |
| [1041](10_Panel_Administrador_Completo.cs#L1041) | Sale del ciclo o de la alternativa actual. |
| [1043](10_Panel_Administrador_Completo.cs#L1043) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [1044](10_Panel_Administrador_Completo.cs#L1044) | Toma esta rama si `numero == buscado` se cumple. |
| [1046](10_Panel_Administrador_Completo.cs#L1046) | Imprime `$"Recibo: {numero} {linea}"`. |
| [1047](10_Panel_Administrador_Completo.cs#L1047) | Guarda `true` en `encontrado`. |
| [1048](10_Panel_Administrador_Completo.cs#L1048) | Sale del ciclo o de la alternativa actual. |
| [1051](10_Panel_Administrador_Completo.cs#L1051) | Toma esta rama si `!(encontrado)` se cumple. |
| [1053](10_Panel_Administrador_Completo.cs#L1053) | Imprime `"No existe ese numero de recibo."`. |
| [1055](10_Panel_Administrador_Completo.cs#L1055) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="10-panel-administrador-completo-l1058"></a>

| Línea | Qué hace |
|---:|---|
| [1058](10_Panel_Administrador_Completo.cs#L1058) | Define `reporteVentas` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [1060](10_Panel_Administrador_Completo.cs#L1060) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [1062](10_Panel_Administrador_Completo.cs#L1062) | Imprime `"Acceso denegado."`. |
| [1063](10_Panel_Administrador_Completo.cs#L1063) | Termina aquí la función. |
| [1065](10_Panel_Administrador_Completo.cs#L1065) | Guarda `Abrir_r("ventas.txt")` en `archivo`. |
| [1066](10_Panel_Administrador_Completo.cs#L1066) | Toma esta rama si `archivo == null` se cumple. |
| [1068](10_Panel_Administrador_Completo.cs#L1068) | Imprime `"Todavia no hay ventas."`. |
| [1069](10_Panel_Administrador_Completo.cs#L1069) | Termina aquí la función. |
| [1071](10_Panel_Administrador_Completo.cs#L1071) | Guarda `""` en `linea`. |
| [1072](10_Panel_Administrador_Completo.cs#L1072) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [1073](10_Panel_Administrador_Completo.cs#L1073) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [1074](10_Panel_Administrador_Completo.cs#L1074) | Guarda `0` en `numero`. |
| [1075](10_Panel_Administrador_Completo.cs#L1075) | Guarda `0` en `cantidad`. |
| [1076](10_Panel_Administrador_Completo.cs#L1076) | Guarda `0` en `suma`. |
| [1077](10_Panel_Administrador_Completo.cs#L1077) | Repite el bloque mientras `true` se cumple. |
| [1079](10_Panel_Administrador_Completo.cs#L1079) | Guarda `true` en `datoValido13`. |
| [1080](10_Panel_Administrador_Completo.cs#L1080) | Intenta la operación que puede fallar. |
| [1082](10_Panel_Administrador_Completo.cs#L1082) | Guarda `int.Parse(PalabraArchivo(archivo))` en `numero`. |
| [1084](10_Panel_Administrador_Completo.cs#L1084) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [1086](10_Panel_Administrador_Completo.cs#L1086) | Guarda `false` en `datoValido13`. |
| [1088](10_Panel_Administrador_Completo.cs#L1088) | Toma esta rama si `!(datoValido13)` se cumple. |
| [1090](10_Panel_Administrador_Completo.cs#L1090) | Sale del ciclo o de la alternativa actual. |
| [1092](10_Panel_Administrador_Completo.cs#L1092) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [1094](10_Panel_Administrador_Completo.cs#L1094) | Guarda `linea.LastIndexOf(' ')` en `posicion`. |
| [1095](10_Panel_Administrador_Completo.cs#L1095) | Guarda `linea.Substring(posicion + 1)` en `ultimoDato`. |
| [1096](10_Panel_Administrador_Completo.cs#L1096) | Añade al valor anterior de `suma` la expresión `double.Parse(ultimoDato)`. |
| [1097](10_Panel_Administrador_Completo.cs#L1097) | Incrementa `cantidad` en una unidad. |
| [1099](10_Panel_Administrador_Completo.cs#L1099) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [1100](10_Panel_Administrador_Completo.cs#L1100) | Imprime `"\n===== REPORTE DE VENTAS ====="`. |
| [1101](10_Panel_Administrador_Completo.cs#L1101) | Imprime `$"Numero de ventas: {cantidad}"`. |
| [1102](10_Panel_Administrador_Completo.cs#L1102) | Imprime `$"Total recaudado con ITBIS: RD$ {suma:F2}"`. |

<a id="10-panel-administrador-completo-l1105"></a>

| Línea | Qué hace |
|---:|---|
| [1105](10_Panel_Administrador_Completo.cs#L1105) | Define `consultarClientes` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [1107](10_Panel_Administrador_Completo.cs#L1107) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [1109](10_Panel_Administrador_Completo.cs#L1109) | Imprime `"Acceso denegado."`. |
| [1110](10_Panel_Administrador_Completo.cs#L1110) | Termina aquí la función. |
| [1112](10_Panel_Administrador_Completo.cs#L1112) | Guarda `Abrir_r("cliente.txt")` en `archivo`. |
| [1113](10_Panel_Administrador_Completo.cs#L1113) | Toma esta rama si `archivo == null` se cumple. |
| [1115](10_Panel_Administrador_Completo.cs#L1115) | Imprime `"Todavia no hay clientes."`. |
| [1116](10_Panel_Administrador_Completo.cs#L1116) | Termina aquí la función. |
| [1118](10_Panel_Administrador_Completo.cs#L1118) | Guarda `""` en `linea`. |
| [1119](10_Panel_Administrador_Completo.cs#L1119) | Imprime `"\n===== CLIENTES REGISTRADOS ====="`. |
| [1120](10_Panel_Administrador_Completo.cs#L1120) | Repite el bloque mientras `true` se cumple. |
| [1122](10_Panel_Administrador_Completo.cs#L1122) | Guarda `archivo?.ReadLine()` en `lineaLeida14`. |
| [1123](10_Panel_Administrador_Completo.cs#L1123) | Toma esta rama si `lineaLeida14 != null` se cumple. |
| [1125](10_Panel_Administrador_Completo.cs#L1125) | Guarda `lineaLeida14` en `linea`. |
| [1127](10_Panel_Administrador_Completo.cs#L1127) | Toma esta rama si `lineaLeida14 == null` se cumple. |
| [1129](10_Panel_Administrador_Completo.cs#L1129) | Sale del ciclo o de la alternativa actual. |
| [1131](10_Panel_Administrador_Completo.cs#L1131) | Imprime `$"{linea}"`. |
| [1133](10_Panel_Administrador_Completo.cs#L1133) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

Líneas [1136–1143](10_Panel_Administrador_Completo.cs#L1136): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [1144–1157](10_Panel_Administrador_Completo.cs#L1144): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [1158–1166](10_Panel_Administrador_Completo.cs#L1158): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [1167–1175](10_Panel_Administrador_Completo.cs#L1167): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [1176–1182](10_Panel_Administrador_Completo.cs#L1176): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [1183–1192](10_Panel_Administrador_Completo.cs#L1183): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="10-panel-administrador-completo-l1193"></a>

| Línea | Qué hace |
|---:|---|
| [1193](10_Panel_Administrador_Completo.cs#L1193) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [1195](10_Panel_Administrador_Completo.cs#L1195) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

<a id="10-panel-administrador-completo-l1198"></a>

| Línea | Qué hace |
|---:|---|
| [1198](10_Panel_Administrador_Completo.cs#L1198) | Define `obtenerNumeroRecibo` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [1200](10_Panel_Administrador_Completo.cs#L1200) | Guarda `Abrir_r("ventas.txt")` en `archivo`. |
| [1201](10_Panel_Administrador_Completo.cs#L1201) | Guarda `0` en `ultimoRecibo`. |
| [1202](10_Panel_Administrador_Completo.cs#L1202) | Guarda `0` en `numero`. |
| [1203](10_Panel_Administrador_Completo.cs#L1203) | Guarda `""` en `linea`. |
| [1204](10_Panel_Administrador_Completo.cs#L1204) | Toma esta rama si `archivo != null` se cumple. |
| [1207](10_Panel_Administrador_Completo.cs#L1207) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [1208](10_Panel_Administrador_Completo.cs#L1208) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [1210](10_Panel_Administrador_Completo.cs#L1210) | Repite el bloque mientras `true` se cumple. |
| [1212](10_Panel_Administrador_Completo.cs#L1212) | Guarda `true` en `datoValido15`. |
| [1213](10_Panel_Administrador_Completo.cs#L1213) | Intenta la operación que puede fallar. |
| [1215](10_Panel_Administrador_Completo.cs#L1215) | Guarda `int.Parse(PalabraArchivo(archivo))` en `numero`. |
| [1217](10_Panel_Administrador_Completo.cs#L1217) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [1219](10_Panel_Administrador_Completo.cs#L1219) | Guarda `false` en `datoValido15`. |
| [1221](10_Panel_Administrador_Completo.cs#L1221) | Toma esta rama si `!(datoValido15)` se cumple. |
| [1223](10_Panel_Administrador_Completo.cs#L1223) | Sale del ciclo o de la alternativa actual. |
| [1225](10_Panel_Administrador_Completo.cs#L1225) | Guarda `(archivo?.ReadLine() ?? "")` en `linea`. |
| [1226](10_Panel_Administrador_Completo.cs#L1226) | Toma esta rama si `numero > ultimoRecibo` se cumple. |
| [1228](10_Panel_Administrador_Completo.cs#L1228) | Guarda `numero` en `ultimoRecibo`. |
| [1231](10_Panel_Administrador_Completo.cs#L1231) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [1233](10_Panel_Administrador_Completo.cs#L1233) | Termina aquí la función y devuelve `ultimoRecibo + 1`. |

<a id="10-panel-administrador-completo-l1236"></a>

| Línea | Qué hace |
|---:|---|
| [1236](10_Panel_Administrador_Completo.cs#L1236) | Define `guardarVenta` con los parámetros `int numeroRecibo, string nombreCliente, string fecha, double totalVenta`. El cuerpo se ejecuta al invocarla. |
| [1238](10_Panel_Administrador_Completo.cs#L1238) | Guarda `true` en `archivoVacio`. |
| [1239](10_Panel_Administrador_Completo.cs#L1239) | Guarda `""` en `primeraLinea`. |
| [1241](10_Panel_Administrador_Completo.cs#L1241) | Guarda `Abrir_r("ventas.txt")` en `lectura`. |
| [1242](10_Panel_Administrador_Completo.cs#L1242) | Toma esta rama si `lectura != null` se cumple. |
| [1244](10_Panel_Administrador_Completo.cs#L1244) | Guarda `lectura?.ReadLine()` en `lineaLeida16`. |
| [1245](10_Panel_Administrador_Completo.cs#L1245) | Toma esta rama si `lineaLeida16 != null` se cumple. |
| [1247](10_Panel_Administrador_Completo.cs#L1247) | Guarda `lineaLeida16` en `primeraLinea`. |
| [1249](10_Panel_Administrador_Completo.cs#L1249) | Toma esta rama si `lineaLeida16 != null` se cumple. |
| [1251](10_Panel_Administrador_Completo.cs#L1251) | Guarda `false` en `archivoVacio`. |
| [1253](10_Panel_Administrador_Completo.cs#L1253) | Ejecuta `lectura?.Dispose()` con los valores disponibles en este punto. |
| [1256](10_Panel_Administrador_Completo.cs#L1256) | Guarda `Abrir_a("ventas.txt")` en `archivo`. |
| [1257](10_Panel_Administrador_Completo.cs#L1257) | Toma esta rama si `archivo == null` se cumple. |
| [1259](10_Panel_Administrador_Completo.cs#L1259) | Imprime `"Error al abrir el archivo ventas.txt"`. |
| [1260](10_Panel_Administrador_Completo.cs#L1260) | Termina aquí la función y devuelve `false`. |
| [1263](10_Panel_Administrador_Completo.cs#L1263) | Toma esta rama si `archivoVacio` se cumple. |
| [1265](10_Panel_Administrador_Completo.cs#L1265) | Ejecuta `archivo!.Write($"{"Recibo",-12}{"Usuario (perfil)",-27}{"Nombre del cliente",-30}{"Fecha",-14}Total con ITBIS\n")` con los valores disponibles en este punto. |
| [1266](10_Panel_Administrador_Completo.cs#L1266) | Ejecuta `archivo!.Write("------------------------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [1269](10_Panel_Administrador_Completo.cs#L1269) | Guarda `usuarioActivo + " (" + perfilActivo + ")"` en `usuarioPerfil`. |
| [1270](10_Panel_Administrador_Completo.cs#L1270) | Ejecuta `archivo!.Write($"{numeroRecibo,-12}{usuarioPerfil,-27}{nombreCliente,-30}{fecha,-14}{totalVenta:F2}\n")` con los valores disponibles en este punto. |
| [1271](10_Panel_Administrador_Completo.cs#L1271) | Guarda `archivo != null` en `guardado`. |
| [1272](10_Panel_Administrador_Completo.cs#L1272) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [1273](10_Panel_Administrador_Completo.cs#L1273) | Toma esta rama si `!(guardado)` se cumple. |
| [1275](10_Panel_Administrador_Completo.cs#L1275) | Imprime `"Error al guardar la venta en ventas.txt"`. |
| [1276](10_Panel_Administrador_Completo.cs#L1276) | Termina aquí la función y devuelve `false`. |
| [1278](10_Panel_Administrador_Completo.cs#L1278) | Imprime `$"\nVenta No. {numeroRecibo} registrada en ventas.txt"`. |
| [1279](10_Panel_Administrador_Completo.cs#L1279) | Termina aquí la función y devuelve `true`. |

Líneas [1282–1329](10_Panel_Administrador_Completo.cs#L1282): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [1330–1389](10_Panel_Administrador_Completo.cs#L1330): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [1390–1408](10_Panel_Administrador_Completo.cs#L1390): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

Líneas [1409–1418](10_Panel_Administrador_Completo.cs#L1409): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="10-panel-administrador-completo-l1419"></a>

| Línea | Qué hace |
|---:|---|
| [1419](10_Panel_Administrador_Completo.cs#L1419) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [1420–1429](10_Panel_Administrador_Completo.cs#L1420): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="10-panel-administrador-completo-l1430"></a>

| Línea | Qué hace |
|---:|---|
| [1430](10_Panel_Administrador_Completo.cs#L1430) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [1432](10_Panel_Administrador_Completo.cs#L1432) | Intenta la operación que puede fallar. |
| [1433](10_Panel_Administrador_Completo.cs#L1433) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="10-panel-administrador-completo-l1435"></a>

| Línea | Qué hace |
|---:|---|
| [1435](10_Panel_Administrador_Completo.cs#L1435) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [1437](10_Panel_Administrador_Completo.cs#L1437) | Intenta la operación que puede fallar. |
| [1438](10_Panel_Administrador_Completo.cs#L1438) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="10-panel-administrador-completo-l1440"></a>

| Línea | Qué hace |
|---:|---|
| [1440](10_Panel_Administrador_Completo.cs#L1440) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [1442](10_Panel_Administrador_Completo.cs#L1442) | Intenta la operación que puede fallar. |
| [1443](10_Panel_Administrador_Completo.cs#L1443) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [GuardarUsuario_Inicial.cs](GuardarUsuario_Inicial.cs)

Sigue guardarUsuario en el programa y observa la salida «Introduzca su Usuario».
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/GuardarUsuario_Inicial.cpp).

**Prueba:** comparación con C++. Entrada: `practica ↵ solo-demostracion ↵ 2`.

<a id="guardarusuario-inicial-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](GuardarUsuario_Inicial.cs#L2) | Habilita los tipos de `System`. |
| [3](GuardarUsuario_Inicial.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](GuardarUsuario_Inicial.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

Líneas [7–39](GuardarUsuario_Inicial.cs#L7): `static int Main()`. Las instrucciones se repiten en [GuardarUsuario.cs, desde la línea 7](../../../GuardarUsuario.cs#L7); [leer la explicación línea por línea](../../../EXPLICACIONES.md#guardarusuario-l7).

Líneas [40–54](GuardarUsuario_Inicial.cs#L40): `static void guardarUsuario(string Usuario, string Clave, string Perfil)`. Las instrucciones se repiten en [GuardarUsuario.cs, desde la línea 40](../../../GuardarUsuario.cs#L40); [leer la explicación línea por línea](../../../EXPLICACIONES.md#guardarusuario-l40).

Líneas [55–64](GuardarUsuario_Inicial.cs#L55): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="guardarusuario-inicial-l65"></a>

| Línea | Qué hace |
|---:|---|
| [65](GuardarUsuario_Inicial.cs#L65) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [67](GuardarUsuario_Inicial.cs#L67) | Intenta la operación que puede fallar. |
| [68](GuardarUsuario_Inicial.cs#L68) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
