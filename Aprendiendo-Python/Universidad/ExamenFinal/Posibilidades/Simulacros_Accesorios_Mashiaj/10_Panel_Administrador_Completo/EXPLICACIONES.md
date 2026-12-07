# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [10_Panel_Administrador_Completo.py](10_Panel_Administrador_Completo.py)

VERSION 10 - PANEL DE ADMINISTRACION COMPLETO. A diferencia de la etapa 6, el Dueno puede agregar, cambiar y eliminar productos, manejar existencias y precios, crear/editar usuarios, ver reportes, consultar ventas y clientes. El Vendedor solo vende y consulta el inventario. Ambos pueden cambiar su propia clave. Los datos siguen en archivos .txt.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ incorrecto ↵ 3 ↵ 1 ↵ 0 ↵ 1 ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000 ↵ 0`.

<a id="10-panel-administrador-completo-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](10_Panel_Administrador_Completo.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](10_Panel_Administrador_Completo.py#L3) | Carga `import datetime` para usar sus funciones o tipos en este archivo. |
| [5](10_Panel_Administrador_Completo.py#L5) | Guarda `20` en `MAX_PRODUCTOS`. |
| [6](10_Panel_Administrador_Completo.py#L6) | Guarda `[""] * MAX_PRODUCTOS` en `nombresPerfumes`. |
| [7](10_Panel_Administrador_Completo.py#L7) | Guarda `[0.0] * MAX_PRODUCTOS` en `preciosPerfumes`. |
| [8](10_Panel_Administrador_Completo.py#L8) | Guarda `[0] * MAX_PRODUCTOS` en `existencias`. |
| [9](10_Panel_Administrador_Completo.py#L9) | Guarda `0` en `totalProductos`. |
| [10](10_Panel_Administrador_Completo.py#L10) | Guarda `30` en `MAX_USUARIOS`. |
| [11](10_Panel_Administrador_Completo.py#L11) | Guarda `[""] * MAX_USUARIOS` en `nombresUsuarios`. |
| [12](10_Panel_Administrador_Completo.py#L12) | Guarda `[""] * MAX_USUARIOS` en `clavesUsuarios`. |
| [13](10_Panel_Administrador_Completo.py#L13) | Guarda `[""] * MAX_USUARIOS` en `perfilesUsuarios`. |
| [14](10_Panel_Administrador_Completo.py#L14) | Guarda `0` en `totalUsuarios`. |
| [15](10_Panel_Administrador_Completo.py#L15) | Guarda `""` en `usuarioActivo`. |
| [16](10_Panel_Administrador_Completo.py#L16) | Guarda `""` en `perfilActivo`. |

<a id="10-panel-administrador-completo-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](10_Panel_Administrador_Completo.py#L18) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [20](10_Panel_Administrador_Completo.py#L20) | Toma esta rama si `not cargarUsuarios()` se cumple. |
| [21](10_Panel_Administrador_Completo.py#L21) | Termina aquí la función y devuelve `0`. |
| [22](10_Panel_Administrador_Completo.py#L22) | Toma esta rama si `not validarUsuario()` se cumple. |
| [23](10_Panel_Administrador_Completo.py#L23) | Termina aquí la función y devuelve `0`. |
| [26](10_Panel_Administrador_Completo.py#L26) | Toma esta rama si `not cargarMenu()` se cumple. |
| [27](10_Panel_Administrador_Completo.py#L27) | Termina aquí la función y devuelve `0`. |
| [28](10_Panel_Administrador_Completo.py#L28) | Toma esta rama si `not cargarInventario()` se cumple. |
| [29](10_Panel_Administrador_Completo.py#L29) | Termina aquí la función y devuelve `0`. |
| [30](10_Panel_Administrador_Completo.py#L30) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [31](10_Panel_Administrador_Completo.py#L31) | Ejecuta `menuPrincipal()` con los valores disponibles en este punto. |
| [32](10_Panel_Administrador_Completo.py#L32) | Termina aquí la función y devuelve `0`. |

<a id="10-panel-administrador-completo-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](10_Panel_Administrador_Completo.py#L34) | Define `leerEntero` con los parámetros `mensaje, minimo, maximo`. El cuerpo se ejecuta al invocarla. |
| [35](10_Panel_Administrador_Completo.py#L35) | Guarda `True` en `lecturaCorrecta`. |
| [36](10_Panel_Administrador_Completo.py#L36) | Guarda `0` en `numero`. |
| [37](10_Panel_Administrador_Completo.py#L37) | Repite el bloque mientras `True` se cumple. |
| [38](10_Panel_Administrador_Completo.py#L38) | Muestra sin cambiar de línea `f"{mensaje}"`. |
| [39](10_Panel_Administrador_Completo.py#L39) | Guarda `True` en `lecturaCorrecta`. |
| [40](10_Panel_Administrador_Completo.py#L40) | Intenta la operación que puede fallar. |
| [41](10_Panel_Administrador_Completo.py#L41) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [42](10_Panel_Administrador_Completo.py#L42) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [43](10_Panel_Administrador_Completo.py#L43) | Guarda `False` en `lecturaCorrecta`. |
| [44](10_Panel_Administrador_Completo.py#L44) | Toma esta rama si `not lecturaCorrecta` se cumple. |
| [45](10_Panel_Administrador_Completo.py#L45) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [46](10_Panel_Administrador_Completo.py#L46) | Imprime `"Debe introducir un numero."`. |
| [47](10_Panel_Administrador_Completo.py#L47) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [48](10_Panel_Administrador_Completo.py#L48) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [49](10_Panel_Administrador_Completo.py#L49) | Toma esta rama si `numero >= minimo) and (numero <= maximo` se cumple. |
| [50](10_Panel_Administrador_Completo.py#L50) | Termina aquí la función y devuelve `numero`. |
| [51](10_Panel_Administrador_Completo.py#L51) | Imprime `"Numero fuera del rango permitido."`. |

<a id="10-panel-administrador-completo-l53"></a>

| Línea | Qué hace |
|---:|---|
| [53](10_Panel_Administrador_Completo.py#L53) | Define `leerPrecio` con los parámetros `mensaje`. El cuerpo se ejecuta al invocarla. |
| [54](10_Panel_Administrador_Completo.py#L54) | Guarda `True` en `lecturaCorrecta`. |
| [55](10_Panel_Administrador_Completo.py#L55) | Guarda `0.0` en `precio`. |
| [56](10_Panel_Administrador_Completo.py#L56) | Repite el bloque mientras `True` se cumple. |
| [57](10_Panel_Administrador_Completo.py#L57) | Muestra sin cambiar de línea `f"{mensaje}"`. |
| [58](10_Panel_Administrador_Completo.py#L58) | Guarda `True` en `lecturaCorrecta`. |
| [59](10_Panel_Administrador_Completo.py#L59) | Intenta la operación que puede fallar. |
| [60](10_Panel_Administrador_Completo.py#L60) | Lee el siguiente dato y lo convierte a número para `precio`. |
| [61](10_Panel_Administrador_Completo.py#L61) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [62](10_Panel_Administrador_Completo.py#L62) | Guarda `False` en `lecturaCorrecta`. |
| [63](10_Panel_Administrador_Completo.py#L63) | Toma esta rama si `not lecturaCorrecta` se cumple. |
| [64](10_Panel_Administrador_Completo.py#L64) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [65](10_Panel_Administrador_Completo.py#L65) | Imprime `"Debe introducir un numero."`. |
| [66](10_Panel_Administrador_Completo.py#L66) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [67](10_Panel_Administrador_Completo.py#L67) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [68](10_Panel_Administrador_Completo.py#L68) | Toma esta rama si `precio > 0) and (precio <= 100000000` se cumple. |
| [69](10_Panel_Administrador_Completo.py#L69) | Termina aquí la función y devuelve `precio`. |
| [70](10_Panel_Administrador_Completo.py#L70) | Imprime `"Introduzca un precio mayor que cero."`. |

<a id="10-panel-administrador-completo-l72"></a>

| Línea | Qué hace |
|---:|---|
| [72](10_Panel_Administrador_Completo.py#L72) | Define `leerTexto` con los parámetros `mensaje, maximo`. El cuerpo se ejecuta al invocarla. |
| [73](10_Panel_Administrador_Completo.py#L73) | Guarda `""` en `texto`. |
| [74](10_Panel_Administrador_Completo.py#L74) | Repite el bloque mientras `True` se cumple. |
| [75](10_Panel_Administrador_Completo.py#L75) | Muestra sin cambiar de línea `f"{mensaje}"`. |
| [76](10_Panel_Administrador_Completo.py#L76) | Lee una línea completa para `texto`. |
| [77](10_Panel_Administrador_Completo.py#L77) | Toma esta rama si `texto == "") or (int(len(texto)) > maximo` se cumple. |
| [78](10_Panel_Administrador_Completo.py#L78) | Imprime `f"El texto debe tener de 1 a {maximo} caracteres."`. |
| [79](10_Panel_Administrador_Completo.py#L79) | Toma esta rama si `not ((texto == "") or (int(len(texto)) > maximo))` se cumple. |
| [80](10_Panel_Administrador_Completo.py#L80) | Sale del ciclo o de la alternativa actual. |
| [81](10_Panel_Administrador_Completo.py#L81) | Termina aquí la función y devuelve `texto`. |

<a id="10-panel-administrador-completo-l83"></a>

| Línea | Qué hace |
|---:|---|
| [83](10_Panel_Administrador_Completo.py#L83) | Define `cargarUsuarios` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [84](10_Panel_Administrador_Completo.py#L84) | Las asignaciones actualizan `totalUsuarios` del módulo y no crean otra variable local. |
| [85](10_Panel_Administrador_Completo.py#L85) | Guarda `abrir_r("usuarios.txt")` en `archivo`. |
| [86](10_Panel_Administrador_Completo.py#L86) | Toma esta rama si `archivo is None` se cumple. |
| [87](10_Panel_Administrador_Completo.py#L87) | Imprime `"Error: no existe usuarios.txt. Cree primero un Dueno."`. |
| [88](10_Panel_Administrador_Completo.py#L88) | Termina aquí la función y devuelve `False`. |
| [89](10_Panel_Administrador_Completo.py#L89) | Guarda `0` en `totalUsuarios`. |
| [90](10_Panel_Administrador_Completo.py#L90) | Guarda `""` en `nombre`. |
| [91](10_Panel_Administrador_Completo.py#L91) | Guarda `""` en `clave`. |
| [92](10_Panel_Administrador_Completo.py#L92) | Guarda `""` en `perfil`. |
| [93](10_Panel_Administrador_Completo.py#L93) | Repite el bloque mientras `True` se cumple. |
| [94](10_Panel_Administrador_Completo.py#L94) | Lee una línea completa para `lineaLeida1`. |
| [95](10_Panel_Administrador_Completo.py#L95) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [96](10_Panel_Administrador_Completo.py#L96) | Guarda `lineaLeida1` en `nombre`. |
| [97](10_Panel_Administrador_Completo.py#L97) | Toma esta rama si `lineaLeida1 is None` se cumple. |
| [98](10_Panel_Administrador_Completo.py#L98) | Sale del ciclo o de la alternativa actual. |
| [99](10_Panel_Administrador_Completo.py#L99) | Toma esta rama si `nombre == ""` se cumple. |
| [100](10_Panel_Administrador_Completo.py#L100) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [101](10_Panel_Administrador_Completo.py#L101) | Guarda `totalUsuarios >= MAX_USUARIOS` en `condicion3`. |
| [102](10_Panel_Administrador_Completo.py#L102) | Toma esta rama si `not condicion3` se cumple. |
| [103](10_Panel_Administrador_Completo.py#L103) | Lee una línea completa para `lineaLeida2`. |
| [104](10_Panel_Administrador_Completo.py#L104) | Toma esta rama si `lineaLeida2 is not None` se cumple. |
| [105](10_Panel_Administrador_Completo.py#L105) | Guarda `lineaLeida2` en `clave`. |
| [106](10_Panel_Administrador_Completo.py#L106) | Guarda `not (lineaLeida2 is not None)` en `condicion3`. |
| [107](10_Panel_Administrador_Completo.py#L107) | Toma esta rama si `condicion3` se cumple. |
| [108](10_Panel_Administrador_Completo.py#L108) | Imprime `"Error de formato o exceso de usuarios en usuarios.txt"`. |
| [109](10_Panel_Administrador_Completo.py#L109) | Toma esta rama si `archivo is not None` se cumple. |
| [110](10_Panel_Administrador_Completo.py#L110) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [111](10_Panel_Administrador_Completo.py#L111) | Termina aquí la función y devuelve `False`. |
| [113](10_Panel_Administrador_Completo.py#L113) | Lee una línea completa para `lineaLeida4`. |
| [114](10_Panel_Administrador_Completo.py#L114) | Toma esta rama si `lineaLeida4 is not None` se cumple. |
| [115](10_Panel_Administrador_Completo.py#L115) | Guarda `lineaLeida4` en `perfil`. |
| [116](10_Panel_Administrador_Completo.py#L116) | Toma esta rama si `not (lineaLeida4 is not None)) or (perfil == ""` se cumple. |
| [117](10_Panel_Administrador_Completo.py#L117) | Guarda `"Vendedor"` en `perfil`. |
| [118](10_Panel_Administrador_Completo.py#L118) | Toma esta rama si `perfil != "Dueno") and (perfil != "Vendedor"` se cumple. |
| [119](10_Panel_Administrador_Completo.py#L119) | Guarda `"Vendedor"` en `perfil`. |
| [121](10_Panel_Administrador_Completo.py#L121) | Guarda `nombre` en `nombresUsuarios[totalUsuarios]`. |
| [122](10_Panel_Administrador_Completo.py#L122) | Guarda `clave` en `clavesUsuarios[totalUsuarios]`. |
| [123](10_Panel_Administrador_Completo.py#L123) | Guarda `perfil` en `perfilesUsuarios[totalUsuarios]`. |
| [124](10_Panel_Administrador_Completo.py#L124) | Añade al valor anterior de `totalUsuarios` la expresión `1`. |
| [125](10_Panel_Administrador_Completo.py#L125) | Toma esta rama si `archivo is not None` se cumple. |
| [126](10_Panel_Administrador_Completo.py#L126) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [127](10_Panel_Administrador_Completo.py#L127) | Toma esta rama si `totalUsuarios == 0` se cumple. |
| [128](10_Panel_Administrador_Completo.py#L128) | Imprime `"No hay usuarios registrados."`. |
| [129](10_Panel_Administrador_Completo.py#L129) | Termina aquí la función y devuelve `False`. |
| [130](10_Panel_Administrador_Completo.py#L130) | Termina aquí la función y devuelve `True`. |

<a id="10-panel-administrador-completo-l132"></a>

| Línea | Qué hace |
|---:|---|
| [132](10_Panel_Administrador_Completo.py#L132) | Define `guardarUsuarios` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [133](10_Panel_Administrador_Completo.py#L133) | Guarda `abrir_w("usuarios.txt")` en `archivo`. |
| [134](10_Panel_Administrador_Completo.py#L134) | Toma esta rama si `archivo is None` se cumple. |
| [135](10_Panel_Administrador_Completo.py#L135) | Imprime `"Error al guardar usuarios.txt"`. |
| [136](10_Panel_Administrador_Completo.py#L136) | Termina aquí la función y devuelve `False`. |
| [137](10_Panel_Administrador_Completo.py#L137) | Recorre `i in range(0, totalUsuarios)`; el límite final de `range` queda fuera del recorrido. |
| [138](10_Panel_Administrador_Completo.py#L138) | Ejecuta `archivo.write(f"{nombresUsuarios[i]}\n")` con los valores disponibles en este punto. |
| [139](10_Panel_Administrador_Completo.py#L139) | Ejecuta `archivo.write(f"{clavesUsuarios[i]}\n")` con los valores disponibles en este punto. |
| [140](10_Panel_Administrador_Completo.py#L140) | Ejecuta `archivo.write(f"{perfilesUsuarios[i]}\n\n")` con los valores disponibles en este punto. |
| [141](10_Panel_Administrador_Completo.py#L141) | Guarda `archivo is not None` en `correcto`. |
| [142](10_Panel_Administrador_Completo.py#L142) | Toma esta rama si `archivo is not None` se cumple. |
| [143](10_Panel_Administrador_Completo.py#L143) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [144](10_Panel_Administrador_Completo.py#L144) | Termina aquí la función y devuelve `correcto`. |

<a id="10-panel-administrador-completo-l146"></a>

| Línea | Qué hace |
|---:|---|
| [146](10_Panel_Administrador_Completo.py#L146) | Define `buscarUsuario` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [147](10_Panel_Administrador_Completo.py#L147) | Recorre `i in range(0, totalUsuarios)`; el límite final de `range` queda fuera del recorrido. |
| [148](10_Panel_Administrador_Completo.py#L148) | Toma esta rama si `nombresUsuarios[i] == nombre` se cumple. |
| [149](10_Panel_Administrador_Completo.py#L149) | Termina aquí la función y devuelve `i`. |
| [150](10_Panel_Administrador_Completo.py#L150) | Termina aquí la función y devuelve `-1`. |

<a id="10-panel-administrador-completo-l152"></a>

| Línea | Qué hace |
|---:|---|
| [152](10_Panel_Administrador_Completo.py#L152) | Define `contarDuenos` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [153](10_Panel_Administrador_Completo.py#L153) | Guarda `0` en `cantidad`. |
| [154](10_Panel_Administrador_Completo.py#L154) | Recorre `i in range(0, totalUsuarios)`; el límite final de `range` queda fuera del recorrido. |
| [155](10_Panel_Administrador_Completo.py#L155) | Toma esta rama si `perfilesUsuarios[i] == "Dueno"` se cumple. |
| [156](10_Panel_Administrador_Completo.py#L156) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [157](10_Panel_Administrador_Completo.py#L157) | Termina aquí la función y devuelve `cantidad`. |

<a id="10-panel-administrador-completo-l159"></a>

| Línea | Qué hace |
|---:|---|
| [159](10_Panel_Administrador_Completo.py#L159) | Define `validarUsuario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [160](10_Panel_Administrador_Completo.py#L160) | Las asignaciones actualizan `perfilActivo, usuarioActivo` del módulo y no crean otra variable local. |
| [161](10_Panel_Administrador_Completo.py#L161) | Recorre `intento in range(1, 3 + 1)`; el límite final de `range` queda fuera del recorrido. |
| [162](10_Panel_Administrador_Completo.py#L162) | Guarda `""` en `usuario`. |
| [163](10_Panel_Administrador_Completo.py#L163) | Guarda `""` en `clave`. |
| [164](10_Panel_Administrador_Completo.py#L164) | Imprime `f"\nIntento {intento} de 3"`. |
| [165](10_Panel_Administrador_Completo.py#L165) | Muestra sin cambiar de línea `"Introduzca su Usuario: "`. |
| [166](10_Panel_Administrador_Completo.py#L166) | Lee una línea completa para `usuario`. |
| [167](10_Panel_Administrador_Completo.py#L167) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [168](10_Panel_Administrador_Completo.py#L168) | Lee una línea completa para `clave`. |
| [169](10_Panel_Administrador_Completo.py#L169) | Guarda `buscarUsuario(usuario)` en `posicion`. |
| [170](10_Panel_Administrador_Completo.py#L170) | Toma esta rama si `posicion != -1) and (clavesUsuarios[posicion] == clave` se cumple. |
| [171](10_Panel_Administrador_Completo.py#L171) | Guarda `nombresUsuarios[posicion]` en `usuarioActivo`. |
| [172](10_Panel_Administrador_Completo.py#L172) | Guarda `perfilesUsuarios[posicion]` en `perfilActivo`. |
| [173](10_Panel_Administrador_Completo.py#L173) | Imprime `f"Acceso exitoso. Perfil: {perfilActivo}"`. |
| [174](10_Panel_Administrador_Completo.py#L174) | Termina aquí la función y devuelve `True`. |
| [175](10_Panel_Administrador_Completo.py#L175) | Imprime `"Usuario o clave incorrectos."`. |
| [176](10_Panel_Administrador_Completo.py#L176) | Imprime `"Ha agotado los 3 intentos. Acceso denegado."`. |
| [177](10_Panel_Administrador_Completo.py#L177) | Termina aquí la función y devuelve `False`. |

<a id="10-panel-administrador-completo-l179"></a>

| Línea | Qué hace |
|---:|---|
| [179](10_Panel_Administrador_Completo.py#L179) | Define `cargarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [180](10_Panel_Administrador_Completo.py#L180) | Las asignaciones actualizan `totalProductos` del módulo y no crean otra variable local. |
| [181](10_Panel_Administrador_Completo.py#L181) | Guarda `abrir_r("menu.txt")` en `archivo`. |
| [182](10_Panel_Administrador_Completo.py#L182) | Toma esta rama si `archivo is None` se cumple. |
| [183](10_Panel_Administrador_Completo.py#L183) | Imprime `"Error al abrir menu.txt"`. |
| [184](10_Panel_Administrador_Completo.py#L184) | Termina aquí la función y devuelve `False`. |
| [185](10_Panel_Administrador_Completo.py#L185) | Guarda `0` en `totalProductos`. |
| [186](10_Panel_Administrador_Completo.py#L186) | Repite el bloque mientras `True` se cumple. |
| [187](10_Panel_Administrador_Completo.py#L187) | Guarda `totalProductos < MAX_PRODUCTOS` en `condicion6`. |
| [188](10_Panel_Administrador_Completo.py#L188) | Toma esta rama si `condicion6` se cumple. |
| [189](10_Panel_Administrador_Completo.py#L189) | Lee una línea completa para `lineaLeida5`. |
| [190](10_Panel_Administrador_Completo.py#L190) | Toma esta rama si `lineaLeida5 is not None` se cumple. |
| [191](10_Panel_Administrador_Completo.py#L191) | Guarda `lineaLeida5` en `nombresPerfumes[totalProductos]`. |
| [192](10_Panel_Administrador_Completo.py#L192) | Guarda `lineaLeida5 is not None` en `condicion6`. |
| [193](10_Panel_Administrador_Completo.py#L193) | Toma esta rama si `not condicion6` se cumple. |
| [194](10_Panel_Administrador_Completo.py#L194) | Sale del ciclo o de la alternativa actual. |
| [196](10_Panel_Administrador_Completo.py#L196) | Toma esta rama si `nombresPerfumes[totalProductos] == ""` se cumple. |
| [197](10_Panel_Administrador_Completo.py#L197) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [198](10_Panel_Administrador_Completo.py#L198) | Guarda `True` en `datoValido7`. |
| [199](10_Panel_Administrador_Completo.py#L199) | Intenta la operación que puede fallar. |
| [200](10_Panel_Administrador_Completo.py#L200) | Guarda `float(palabra_archivo(archivo))` en `preciosPerfumes[totalProductos]`. |
| [201](10_Panel_Administrador_Completo.py#L201) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [202](10_Panel_Administrador_Completo.py#L202) | Guarda `False` en `datoValido7`. |
| [203](10_Panel_Administrador_Completo.py#L203) | Toma esta rama si `not (datoValido7)) or (preciosPerfumes[totalProductos] <= 0` se cumple. |
| [204](10_Panel_Administrador_Completo.py#L204) | Imprime `"Error en los datos de menu.txt"`. |
| [205](10_Panel_Administrador_Completo.py#L205) | Toma esta rama si `archivo is not None` se cumple. |
| [206](10_Panel_Administrador_Completo.py#L206) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [207](10_Panel_Administrador_Completo.py#L207) | Termina aquí la función y devuelve `False`. |
| [208](10_Panel_Administrador_Completo.py#L208) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [209](10_Panel_Administrador_Completo.py#L209) | Añade al valor anterior de `totalProductos` la expresión `1`. |
| [211](10_Panel_Administrador_Completo.py#L211) | Toma esta rama si `totalProductos == MAX_PRODUCTOS` se cumple. |
| [212](10_Panel_Administrador_Completo.py#L212) | Guarda `""` en `texto`. |
| [213](10_Panel_Administrador_Completo.py#L213) | Repite el bloque mientras `True` se cumple. |
| [214](10_Panel_Administrador_Completo.py#L214) | Lee una línea completa para `lineaLeida8`. |
| [215](10_Panel_Administrador_Completo.py#L215) | Toma esta rama si `lineaLeida8 is not None` se cumple. |
| [216](10_Panel_Administrador_Completo.py#L216) | Guarda `lineaLeida8` en `texto`. |
| [217](10_Panel_Administrador_Completo.py#L217) | Toma esta rama si `lineaLeida8 is None` se cumple. |
| [218](10_Panel_Administrador_Completo.py#L218) | Sale del ciclo o de la alternativa actual. |
| [219](10_Panel_Administrador_Completo.py#L219) | Toma esta rama si `texto != ""` se cumple. |
| [220](10_Panel_Administrador_Completo.py#L220) | Imprime `"Demasiados productos en menu.txt"`. |
| [221](10_Panel_Administrador_Completo.py#L221) | Toma esta rama si `archivo is not None` se cumple. |
| [222](10_Panel_Administrador_Completo.py#L222) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [223](10_Panel_Administrador_Completo.py#L223) | Termina aquí la función y devuelve `False`. |
| [224](10_Panel_Administrador_Completo.py#L224) | Toma esta rama si `archivo is not None` se cumple. |
| [225](10_Panel_Administrador_Completo.py#L225) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [226](10_Panel_Administrador_Completo.py#L226) | Toma esta rama si `totalProductos == 0` se cumple. |
| [227](10_Panel_Administrador_Completo.py#L227) | Imprime `"No hay productos en menu.txt"`. |
| [228](10_Panel_Administrador_Completo.py#L228) | Termina aquí la función y devuelve `False`. |
| [229](10_Panel_Administrador_Completo.py#L229) | Termina aquí la función y devuelve `True`. |

<a id="10-panel-administrador-completo-l231"></a>

| Línea | Qué hace |
|---:|---|
| [231](10_Panel_Administrador_Completo.py#L231) | Define `cargarInventario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [232](10_Panel_Administrador_Completo.py#L232) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [233](10_Panel_Administrador_Completo.py#L233) | Guarda `0` en `existencias[i]`. |
| [234](10_Panel_Administrador_Completo.py#L234) | Guarda `abrir_r("inventario.txt")` en `archivo`. |
| [235](10_Panel_Administrador_Completo.py#L235) | Toma esta rama si `archivo is None` se cumple. |
| [236](10_Panel_Administrador_Completo.py#L236) | Imprime `"No existe inventario.txt: se creara con stock cero."`. |
| [237](10_Panel_Administrador_Completo.py#L237) | Termina aquí la función y devuelve `guardarInventario()`. |
| [238](10_Panel_Administrador_Completo.py#L238) | Guarda `""` en `nombre`. |
| [239](10_Panel_Administrador_Completo.py#L239) | Guarda `0` en `unidades`. |
| [240](10_Panel_Administrador_Completo.py#L240) | Repite el bloque mientras `True` se cumple. |
| [241](10_Panel_Administrador_Completo.py#L241) | Lee una línea completa para `lineaLeida9`. |
| [242](10_Panel_Administrador_Completo.py#L242) | Toma esta rama si `lineaLeida9 is not None` se cumple. |
| [243](10_Panel_Administrador_Completo.py#L243) | Guarda `lineaLeida9` en `nombre`. |
| [244](10_Panel_Administrador_Completo.py#L244) | Toma esta rama si `lineaLeida9 is None` se cumple. |
| [245](10_Panel_Administrador_Completo.py#L245) | Sale del ciclo o de la alternativa actual. |
| [246](10_Panel_Administrador_Completo.py#L246) | Toma esta rama si `nombre == ""` se cumple. |
| [247](10_Panel_Administrador_Completo.py#L247) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [248](10_Panel_Administrador_Completo.py#L248) | Guarda `True` en `datoValido10`. |
| [249](10_Panel_Administrador_Completo.py#L249) | Intenta la operación que puede fallar. |
| [250](10_Panel_Administrador_Completo.py#L250) | Guarda `int(palabra_archivo(archivo))` en `unidades`. |
| [251](10_Panel_Administrador_Completo.py#L251) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [252](10_Panel_Administrador_Completo.py#L252) | Guarda `False` en `datoValido10`. |
| [253](10_Panel_Administrador_Completo.py#L253) | Toma esta rama si `not (datoValido10)) or (unidades < 0` se cumple. |
| [254](10_Panel_Administrador_Completo.py#L254) | Imprime `"Error en los datos de inventario.txt"`. |
| [255](10_Panel_Administrador_Completo.py#L255) | Toma esta rama si `archivo is not None` se cumple. |
| [256](10_Panel_Administrador_Completo.py#L256) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [257](10_Panel_Administrador_Completo.py#L257) | Termina aquí la función y devuelve `False`. |
| [258](10_Panel_Administrador_Completo.py#L258) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [259](10_Panel_Administrador_Completo.py#L259) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [260](10_Panel_Administrador_Completo.py#L260) | Toma esta rama si `nombresPerfumes[i] == nombre` se cumple. |
| [261](10_Panel_Administrador_Completo.py#L261) | Guarda `unidades` en `existencias[i]`. |
| [262](10_Panel_Administrador_Completo.py#L262) | Sale del ciclo o de la alternativa actual. |
| [263](10_Panel_Administrador_Completo.py#L263) | Toma esta rama si `archivo is not None` se cumple. |
| [264](10_Panel_Administrador_Completo.py#L264) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [265](10_Panel_Administrador_Completo.py#L265) | Termina aquí la función y devuelve `True`. |

<a id="10-panel-administrador-completo-l267"></a>

| Línea | Qué hace |
|---:|---|
| [267](10_Panel_Administrador_Completo.py#L267) | Define `guardarInventario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [268](10_Panel_Administrador_Completo.py#L268) | Guarda `abrir_w("inventario.txt")` en `archivo`. |
| [269](10_Panel_Administrador_Completo.py#L269) | Toma esta rama si `archivo is None` se cumple. |
| [270](10_Panel_Administrador_Completo.py#L270) | Imprime `"Error al abrir inventario.txt"`. |
| [271](10_Panel_Administrador_Completo.py#L271) | Termina aquí la función y devuelve `False`. |
| [272](10_Panel_Administrador_Completo.py#L272) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [273](10_Panel_Administrador_Completo.py#L273) | Ejecuta `archivo.write(f"{nombresPerfumes[i]}\n")` con los valores disponibles en este punto. |
| [274](10_Panel_Administrador_Completo.py#L274) | Ejecuta `archivo.write(f"{existencias[i]}\n\n")` con los valores disponibles en este punto. |
| [275](10_Panel_Administrador_Completo.py#L275) | Guarda `archivo is not None` en `correcto`. |
| [276](10_Panel_Administrador_Completo.py#L276) | Toma esta rama si `archivo is not None` se cumple. |
| [277](10_Panel_Administrador_Completo.py#L277) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [278](10_Panel_Administrador_Completo.py#L278) | Termina aquí la función y devuelve `correcto`. |

<a id="10-panel-administrador-completo-l280"></a>

| Línea | Qué hace |
|---:|---|
| [280](10_Panel_Administrador_Completo.py#L280) | Define `guardarMenuArchivo` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [281](10_Panel_Administrador_Completo.py#L281) | Guarda `abrir_w("menu.txt")` en `archivo`. |
| [282](10_Panel_Administrador_Completo.py#L282) | Toma esta rama si `archivo is None` se cumple. |
| [283](10_Panel_Administrador_Completo.py#L283) | Imprime `"Error al abrir menu.txt para guardar"`. |
| [284](10_Panel_Administrador_Completo.py#L284) | Termina aquí la función y devuelve `False`. |
| [285](10_Panel_Administrador_Completo.py#L285) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [286](10_Panel_Administrador_Completo.py#L286) | Ejecuta `archivo.write(f"{nombresPerfumes[i]}\n")` con los valores disponibles en este punto. |
| [287](10_Panel_Administrador_Completo.py#L287) | Ejecuta `archivo.write(f"{preciosPerfumes[i]:.2f}\n")` con los valores disponibles en este punto. |
| [288](10_Panel_Administrador_Completo.py#L288) | Guarda `archivo is not None` en `correcto`. |
| [289](10_Panel_Administrador_Completo.py#L289) | Toma esta rama si `archivo is not None` se cumple. |
| [290](10_Panel_Administrador_Completo.py#L290) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [291](10_Panel_Administrador_Completo.py#L291) | Termina aquí la función y devuelve `correcto`. |

<a id="10-panel-administrador-completo-l293"></a>

| Línea | Qué hace |
|---:|---|
| [293](10_Panel_Administrador_Completo.py#L293) | Define `registrarAccion` con los parámetros `accion`. El cuerpo se ejecuta al invocarla. |
| [294](10_Panel_Administrador_Completo.py#L294) | Guarda `abrir_a("auditoria.txt")` en `archivo`. |
| [295](10_Panel_Administrador_Completo.py#L295) | Toma esta rama si `archivo is not None` se cumple. |
| [296](10_Panel_Administrador_Completo.py#L296) | Ejecuta `archivo.write(f"{obtenerFecha()} \| {usuarioActivo} \| {accion}\n")` con los valores disponibles en este punto. |
| [297](10_Panel_Administrador_Completo.py#L297) | Toma esta rama si `archivo is not None` se cumple. |
| [298](10_Panel_Administrador_Completo.py#L298) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="10-panel-administrador-completo-l300"></a>

| Línea | Qué hace |
|---:|---|
| [300](10_Panel_Administrador_Completo.py#L300) | Define `menuPrincipal` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [301](10_Panel_Administrador_Completo.py#L301) | Guarda `0` en `opcion`. |
| [302](10_Panel_Administrador_Completo.py#L302) | Repite el bloque mientras `True` se cumple. |
| [303](10_Panel_Administrador_Completo.py#L303) | Imprime `"\n============= MENU PRINCIPAL ============="`. |
| [304](10_Panel_Administrador_Completo.py#L304) | Imprime `f"Usuario: {usuarioActivo} \| Perfil: {perfilActivo}"`. |
| [305](10_Panel_Administrador_Completo.py#L305) | Imprime `"1. Realizar una venta"`. |
| [306](10_Panel_Administrador_Completo.py#L306) | Imprime `"2. Ver productos y existencias"`. |
| [307](10_Panel_Administrador_Completo.py#L307) | Toma esta rama si `perfilActivo == "Dueno"` se cumple. |
| [308](10_Panel_Administrador_Completo.py#L308) | Imprime `"3. Administrar productos e inventario"`. |
| [309](10_Panel_Administrador_Completo.py#L309) | Imprime `"4. Administrar usuarios"`. |
| [310](10_Panel_Administrador_Completo.py#L310) | Imprime `"5. Consultar historial de ventas"`. |
| [311](10_Panel_Administrador_Completo.py#L311) | Imprime `"6. Reporte de ventas"`. |
| [312](10_Panel_Administrador_Completo.py#L312) | Imprime `"7. Buscar venta por recibo"`. |
| [313](10_Panel_Administrador_Completo.py#L313) | Imprime `"8. Consultar clientes"`. |
| [314](10_Panel_Administrador_Completo.py#L314) | Imprime `"9. Cambiar mi propia clave"`. |
| [315](10_Panel_Administrador_Completo.py#L315) | Imprime `"0. Cerrar sesion"`. |
| [316](10_Panel_Administrador_Completo.py#L316) | Guarda `leerEntero("Seleccione una opcion: ", 0, 9)` en `opcion`. |
| [317](10_Panel_Administrador_Completo.py#L317) | Toma esta rama si `(opcion >= 3) and (opcion <= 8)) and (perfilActivo != "Dueno"` se cumple. |
| [318](10_Panel_Administrador_Completo.py#L318) | Imprime `"Acceso denegado. Solo el Dueno puede administrar."`. |
| [319](10_Panel_Administrador_Completo.py#L319) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [320](10_Panel_Administrador_Completo.py#L320) | Toma esta rama si `opcion == 1` se cumple. |
| [321](10_Panel_Administrador_Completo.py#L321) | Ejecuta `realizarVenta()` con los valores disponibles en este punto. |
| [322](10_Panel_Administrador_Completo.py#L322) | Toma esta rama si `opcion == 2` se cumple. |
| [323](10_Panel_Administrador_Completo.py#L323) | Ejecuta `mostrarInventario()` con los valores disponibles en este punto. |
| [324](10_Panel_Administrador_Completo.py#L324) | Toma esta rama si `opcion == 3` se cumple. |
| [325](10_Panel_Administrador_Completo.py#L325) | Ejecuta `administrarProductos()` con los valores disponibles en este punto. |
| [326](10_Panel_Administrador_Completo.py#L326) | Toma esta rama si `opcion == 4` se cumple. |
| [327](10_Panel_Administrador_Completo.py#L327) | Ejecuta `administrarUsuarios()` con los valores disponibles en este punto. |
| [328](10_Panel_Administrador_Completo.py#L328) | Toma esta rama si `opcion == 5` se cumple. |
| [329](10_Panel_Administrador_Completo.py#L329) | Ejecuta `consultarVentas()` con los valores disponibles en este punto. |
| [330](10_Panel_Administrador_Completo.py#L330) | Toma esta rama si `opcion == 6` se cumple. |
| [331](10_Panel_Administrador_Completo.py#L331) | Ejecuta `reporteVentas()` con los valores disponibles en este punto. |
| [332](10_Panel_Administrador_Completo.py#L332) | Toma esta rama si `opcion == 7` se cumple. |
| [333](10_Panel_Administrador_Completo.py#L333) | Ejecuta `buscarVenta()` con los valores disponibles en este punto. |
| [334](10_Panel_Administrador_Completo.py#L334) | Toma esta rama si `opcion == 8` se cumple. |
| [335](10_Panel_Administrador_Completo.py#L335) | Ejecuta `consultarClientes()` con los valores disponibles en este punto. |
| [336](10_Panel_Administrador_Completo.py#L336) | Toma esta rama si `opcion == 9` se cumple. |
| [337](10_Panel_Administrador_Completo.py#L337) | Ejecuta `cambiarMiClave()` con los valores disponibles en este punto. |
| [338](10_Panel_Administrador_Completo.py#L338) | Toma esta rama si `opcion == 0` se cumple. |
| [339](10_Panel_Administrador_Completo.py#L339) | Imprime `"Sesion finalizada."`. |
| [340](10_Panel_Administrador_Completo.py#L340) | Toma esta rama si `opcion == 0` se cumple. |
| [341](10_Panel_Administrador_Completo.py#L341) | Sale del ciclo o de la alternativa actual. |

<a id="10-panel-administrador-completo-l343"></a>

| Línea | Qué hace |
|---:|---|
| [343](10_Panel_Administrador_Completo.py#L343) | Define `realizarVenta` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [344](10_Panel_Administrador_Completo.py#L344) | Toma esta rama si `totalProductos == 0` se cumple. |
| [345](10_Panel_Administrador_Completo.py#L345) | Imprime `"No hay productos disponibles."`. |
| [346](10_Panel_Administrador_Completo.py#L346) | Termina aquí la función. |
| [347](10_Panel_Administrador_Completo.py#L347) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [348](10_Panel_Administrador_Completo.py#L348) | Guarda `0` en `opcion`. |
| [349](10_Panel_Administrador_Completo.py#L349) | Guarda `0` en `cantidad`. |
| [350](10_Panel_Administrador_Completo.py#L350) | Repite el bloque mientras `True` se cumple. |
| [351](10_Panel_Administrador_Completo.py#L351) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [352](10_Panel_Administrador_Completo.py#L352) | Guarda `leerEntero("\nSeleccione una opcion: ", 0, totalProductos)` en `opcion`. |
| [353](10_Panel_Administrador_Completo.py#L353) | Toma esta rama si `opcion != 0` se cumple. |
| [354](10_Panel_Administrador_Completo.py#L354) | Guarda `existencias[opcion - 1] - cantidades[opcion - 1]` en `disponible`. |
| [355](10_Panel_Administrador_Completo.py#L355) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [356](10_Panel_Administrador_Completo.py#L356) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [357](10_Panel_Administrador_Completo.py#L357) | Imprime `f"Unidades disponibles: {disponible}"`. |
| [358](10_Panel_Administrador_Completo.py#L358) | Toma esta rama si `disponible == 0` se cumple. |
| [359](10_Panel_Administrador_Completo.py#L359) | Imprime `"No hay suficientes unidades de este producto."`. |
| [360](10_Panel_Administrador_Completo.py#L360) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [361](10_Panel_Administrador_Completo.py#L361) | Guarda `leerEntero("Cantidad que desea comprar: ", 1, disponible)` en `cantidad`. |
| [362](10_Panel_Administrador_Completo.py#L362) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [363](10_Panel_Administrador_Completo.py#L363) | Imprime `"\nProducto agregado a su pedido."`. |
| [364](10_Panel_Administrador_Completo.py#L364) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [365](10_Panel_Administrador_Completo.py#L365) | Toma esta rama si `opcion == 0` se cumple. |
| [366](10_Panel_Administrador_Completo.py#L366) | Sale del ciclo o de la alternativa actual. |
| [367](10_Panel_Administrador_Completo.py#L367) | Guarda `0` en `totalUnidades`. |
| [368](10_Panel_Administrador_Completo.py#L368) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [369](10_Panel_Administrador_Completo.py#L369) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [370](10_Panel_Administrador_Completo.py#L370) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [371](10_Panel_Administrador_Completo.py#L371) | Imprime `"No se realizo ninguna compra."`. |
| [372](10_Panel_Administrador_Completo.py#L372) | Termina aquí la función. |
| [373](10_Panel_Administrador_Completo.py#L373) | Guarda `leerTexto("\nIntroduzca el nombre del cliente: ", 29)` en `nombreCliente`. |
| [374](10_Panel_Administrador_Completo.py#L374) | Guarda `leerTexto("Introduzca el numero de telefono: ", 30)` en `telefonoCliente`. |
| [375](10_Panel_Administrador_Completo.py#L375) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [376](10_Panel_Administrador_Completo.py#L376) | Guarda `obtenerFecha()` en `fecha`. |
| [377](10_Panel_Administrador_Completo.py#L377) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [379](10_Panel_Administrador_Completo.py#L379) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [380](10_Panel_Administrador_Completo.py#L380) | Resta del valor anterior de `existencias[i]` la expresión `cantidades[i]`. |
| [381](10_Panel_Administrador_Completo.py#L381) | Toma esta rama si `not guardarInventario()` se cumple. |
| [382](10_Panel_Administrador_Completo.py#L382) | Imprime `"No se pudo actualizar el inventario. Venta cancelada."`. |
| [383](10_Panel_Administrador_Completo.py#L383) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [384](10_Panel_Administrador_Completo.py#L384) | Añade al valor anterior de `existencias[i]` la expresión `cantidades[i]`. |
| [385](10_Panel_Administrador_Completo.py#L385) | Termina aquí la función. |
| [387](10_Panel_Administrador_Completo.py#L387) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [389](10_Panel_Administrador_Completo.py#L389) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [390](10_Panel_Administrador_Completo.py#L390) | Añade al valor anterior de `existencias[i]` la expresión `cantidades[i]`. |
| [391](10_Panel_Administrador_Completo.py#L391) | Ejecuta `guardarInventario()` con los valores disponibles en este punto. |
| [392](10_Panel_Administrador_Completo.py#L392) | Imprime `"La venta no fue registrada."`. |
| [393](10_Panel_Administrador_Completo.py#L393) | Termina aquí la función. |
| [394](10_Panel_Administrador_Completo.py#L394) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [395](10_Panel_Administrador_Completo.py#L395) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [396](10_Panel_Administrador_Completo.py#L396) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [397](10_Panel_Administrador_Completo.py#L397) | Ejecuta `registrarAccion("Realizo una venta")` con los valores disponibles en este punto. |

<a id="10-panel-administrador-completo-l399"></a>

| Línea | Qué hace |
|---:|---|
| [399](10_Panel_Administrador_Completo.py#L399) | Define `mostrarInventario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [400](10_Panel_Administrador_Completo.py#L400) | Imprime `"\n==================== INVENTARIO ===================="`. |
| [401](10_Panel_Administrador_Completo.py#L401) | Imprime `f"{"Opcion":<7}{"Producto":<40}{"Precio":>12}{"Unidades":>10}"`. |
| [402](10_Panel_Administrador_Completo.py#L402) | Imprime `"---------------------------------------------------------------------"`. |
| [403](10_Panel_Administrador_Completo.py#L403) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [404](10_Panel_Administrador_Completo.py#L404) | Imprime `f"{i + 1:<7}{nombresPerfumes[i]:<40}{preciosPerfumes[i]:>12.2f}{existencias[i]:>10}"`. |

<a id="10-panel-administrador-completo-l406"></a>

| Línea | Qué hace |
|---:|---|
| [406](10_Panel_Administrador_Completo.py#L406) | Define `mostrarExistenciasBajas` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [407](10_Panel_Administrador_Completo.py#L407) | Imprime `"\n===== PRODUCTOS CON POCAS EXISTENCIAS (0 A 3) ====="`. |
| [408](10_Panel_Administrador_Completo.py#L408) | Guarda `False` en `hay`. |
| [409](10_Panel_Administrador_Completo.py#L409) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [410](10_Panel_Administrador_Completo.py#L410) | Toma esta rama si `existencias[i] <= 3` se cumple. |
| [411](10_Panel_Administrador_Completo.py#L411) | Imprime `f"{nombresPerfumes[i]}: {existencias[i]} unidades"`. |
| [412](10_Panel_Administrador_Completo.py#L412) | Guarda `True` en `hay`. |
| [413](10_Panel_Administrador_Completo.py#L413) | Toma esta rama si `not hay` se cumple. |
| [414](10_Panel_Administrador_Completo.py#L414) | Imprime `"No hay productos con existencias bajas."`. |

<a id="10-panel-administrador-completo-l416"></a>

| Línea | Qué hace |
|---:|---|
| [416](10_Panel_Administrador_Completo.py#L416) | Define `mostrarValorInventario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [417](10_Panel_Administrador_Completo.py#L417) | Guarda `0` en `valor`. |
| [418](10_Panel_Administrador_Completo.py#L418) | Guarda `0` en `unidades`. |
| [419](10_Panel_Administrador_Completo.py#L419) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [420](10_Panel_Administrador_Completo.py#L420) | Añade al valor anterior de `valor` la expresión `preciosPerfumes[i] * existencias[i]`. |
| [421](10_Panel_Administrador_Completo.py#L421) | Añade al valor anterior de `unidades` la expresión `existencias[i]`. |
| [422](10_Panel_Administrador_Completo.py#L422) | Imprime `f"\nUnidades en inventario: {unidades}"`. |
| [423](10_Panel_Administrador_Completo.py#L423) | Imprime `f"Valor a precios de venta: RD$ {valor:.2f}"`. |

<a id="10-panel-administrador-completo-l425"></a>

| Línea | Qué hace |
|---:|---|
| [425](10_Panel_Administrador_Completo.py#L425) | Define `administrarProductos` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [426](10_Panel_Administrador_Completo.py#L426) | Las asignaciones actualizan `totalProductos` del módulo y no crean otra variable local. |
| [427](10_Panel_Administrador_Completo.py#L427) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [428](10_Panel_Administrador_Completo.py#L428) | Imprime `"Acceso denegado."`. |
| [429](10_Panel_Administrador_Completo.py#L429) | Termina aquí la función. |
| [430](10_Panel_Administrador_Completo.py#L430) | Guarda `0` en `opcion`. |
| [431](10_Panel_Administrador_Completo.py#L431) | Repite el bloque mientras `True` se cumple. |
| [432](10_Panel_Administrador_Completo.py#L432) | Imprime `"\n========= ADMINISTRAR PRODUCTOS ========="`. |
| [433](10_Panel_Administrador_Completo.py#L433) | Imprime `"1. Ver inventario"`. |
| [434](10_Panel_Administrador_Completo.py#L434) | Imprime `"2. Agregar producto"`. |
| [435](10_Panel_Administrador_Completo.py#L435) | Imprime `"3. Cambiar precio"`. |
| [436](10_Panel_Administrador_Completo.py#L436) | Imprime `"4. Recibir mercancia (sumar existencias)"`. |
| [437](10_Panel_Administrador_Completo.py#L437) | Imprime `"5. Ajustar existencias"`. |
| [438](10_Panel_Administrador_Completo.py#L438) | Imprime `"6. Cambiar nombre de producto"`. |
| [439](10_Panel_Administrador_Completo.py#L439) | Imprime `"7. Eliminar producto sin existencias"`. |
| [440](10_Panel_Administrador_Completo.py#L440) | Imprime `"8. Consultar existencias bajas"`. |
| [441](10_Panel_Administrador_Completo.py#L441) | Imprime `"9. Valor del inventario"`. |
| [442](10_Panel_Administrador_Completo.py#L442) | Imprime `"0. Volver"`. |
| [443](10_Panel_Administrador_Completo.py#L443) | Guarda `leerEntero("Opcion: ", 0, 9)` en `opcion`. |
| [444](10_Panel_Administrador_Completo.py#L444) | Toma esta rama si `opcion == 0` se cumple. |
| [445](10_Panel_Administrador_Completo.py#L445) | Sale del ciclo o de la alternativa actual. |
| [446](10_Panel_Administrador_Completo.py#L446) | Toma esta rama si `opcion == 1` se cumple. |
| [447](10_Panel_Administrador_Completo.py#L447) | Ejecuta `mostrarInventario()` con los valores disponibles en este punto. |
| [448](10_Panel_Administrador_Completo.py#L448) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [449](10_Panel_Administrador_Completo.py#L449) | Toma esta rama si `opcion == 8` se cumple. |
| [450](10_Panel_Administrador_Completo.py#L450) | Ejecuta `mostrarExistenciasBajas()` con los valores disponibles en este punto. |
| [451](10_Panel_Administrador_Completo.py#L451) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [452](10_Panel_Administrador_Completo.py#L452) | Toma esta rama si `opcion == 9` se cumple. |
| [453](10_Panel_Administrador_Completo.py#L453) | Ejecuta `mostrarValorInventario()` con los valores disponibles en este punto. |
| [454](10_Panel_Administrador_Completo.py#L454) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [455](10_Panel_Administrador_Completo.py#L455) | Toma esta rama si `opcion == 2` se cumple. |
| [456](10_Panel_Administrador_Completo.py#L456) | Toma esta rama si `totalProductos >= MAX_PRODUCTOS` se cumple. |
| [457](10_Panel_Administrador_Completo.py#L457) | Imprime `"Limite de productos alcanzado."`. |
| [458](10_Panel_Administrador_Completo.py#L458) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [459](10_Panel_Administrador_Completo.py#L459) | Guarda `leerTexto("Nombre del perfume: ", 40)` en `nombre`. |
| [460](10_Panel_Administrador_Completo.py#L460) | Guarda `False` en `repetido`. |
| [461](10_Panel_Administrador_Completo.py#L461) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [462](10_Panel_Administrador_Completo.py#L462) | Toma esta rama si `nombresPerfumes[i] == nombre` se cumple. |
| [463](10_Panel_Administrador_Completo.py#L463) | Guarda `True` en `repetido`. |
| [464](10_Panel_Administrador_Completo.py#L464) | Toma esta rama si `repetido` se cumple. |
| [465](10_Panel_Administrador_Completo.py#L465) | Imprime `"Ese perfume ya existe."`. |
| [466](10_Panel_Administrador_Completo.py#L466) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [467](10_Panel_Administrador_Completo.py#L467) | Guarda `leerPrecio("Precio: RD$ ")` en `precio`. |
| [468](10_Panel_Administrador_Completo.py#L468) | Guarda `leerEntero("Existencias iniciales: ", 0, 1000000)` en `stock`. |
| [469](10_Panel_Administrador_Completo.py#L469) | Guarda `nombre` en `nombresPerfumes[totalProductos]`. |
| [470](10_Panel_Administrador_Completo.py#L470) | Guarda `precio` en `preciosPerfumes[totalProductos]`. |
| [471](10_Panel_Administrador_Completo.py#L471) | Guarda `stock` en `existencias[totalProductos]`. |
| [472](10_Panel_Administrador_Completo.py#L472) | Añade al valor anterior de `totalProductos` la expresión `1`. |
| [473](10_Panel_Administrador_Completo.py#L473) | Toma esta rama si `guardarMenuArchivo()) and (guardarInventario()` se cumple. |
| [474](10_Panel_Administrador_Completo.py#L474) | Imprime `"Producto agregado y guardado."`. |
| [475](10_Panel_Administrador_Completo.py#L475) | Ejecuta `registrarAccion("Creo producto " + nombre)` con los valores disponibles en este punto. |
| [476](10_Panel_Administrador_Completo.py#L476) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [477](10_Panel_Administrador_Completo.py#L477) | Imprime `"Revise menu.txt e inventario.txt."`. |
| [478](10_Panel_Administrador_Completo.py#L478) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [479](10_Panel_Administrador_Completo.py#L479) | Ejecuta `mostrarInventario()` con los valores disponibles en este punto. |
| [480](10_Panel_Administrador_Completo.py#L480) | Guarda `leerEntero("Numero del producto (0 para cancelar): ", 0, totalProductos)` en `indice`. |
| [481](10_Panel_Administrador_Completo.py#L481) | Toma esta rama si `indice == 0` se cumple. |
| [482](10_Panel_Administrador_Completo.py#L482) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [483](10_Panel_Administrador_Completo.py#L483) | Resta del valor anterior de `indice` la expresión `1`. |
| [484](10_Panel_Administrador_Completo.py#L484) | Toma esta rama si `opcion == 3` se cumple. |
| [485](10_Panel_Administrador_Completo.py#L485) | Guarda `leerPrecio("Nuevo precio: RD$ ")` en `precio`. |
| [486](10_Panel_Administrador_Completo.py#L486) | Guarda `precio` en `preciosPerfumes[indice]`. |
| [487](10_Panel_Administrador_Completo.py#L487) | Toma esta rama si `guardarMenuArchivo()` se cumple. |
| [488](10_Panel_Administrador_Completo.py#L488) | Imprime `"Precio actualizado."`. |
| [489](10_Panel_Administrador_Completo.py#L489) | Ejecuta `registrarAccion("Cambio precio " + nombresPerfumes[indice])` con los valores disponibles en este punto. |
| [490](10_Panel_Administrador_Completo.py#L490) | Toma esta rama si `opcion == 4` se cumple. |
| [491](10_Panel_Administrador_Completo.py#L491) | Guarda `leerEntero("Unidades que entraron: ", 1, 1000000)` en `unidades`. |
| [492](10_Panel_Administrador_Completo.py#L492) | Toma esta rama si `existencias[indice] > 1000000 - unidades` se cumple. |
| [493](10_Panel_Administrador_Completo.py#L493) | Imprime `"Se excede el limite de existencias."`. |
| [494](10_Panel_Administrador_Completo.py#L494) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [495](10_Panel_Administrador_Completo.py#L495) | Añade al valor anterior de `existencias[indice]` la expresión `unidades`. |
| [496](10_Panel_Administrador_Completo.py#L496) | Toma esta rama si `guardarInventario()` se cumple. |
| [497](10_Panel_Administrador_Completo.py#L497) | Imprime `"Existencias actualizadas."`. |
| [498](10_Panel_Administrador_Completo.py#L498) | Ejecuta `registrarAccion("Recibio inventario " + nombresPerfumes[indice])` con los valores disponibles en este punto. |
| [499](10_Panel_Administrador_Completo.py#L499) | Toma esta rama si `opcion == 5` se cumple. |
| [500](10_Panel_Administrador_Completo.py#L500) | Guarda `leerEntero("Nueva cantidad disponible: ", 0, 1000000)` en `nuevo`. |
| [501](10_Panel_Administrador_Completo.py#L501) | Guarda `nuevo` en `existencias[indice]`. |
| [502](10_Panel_Administrador_Completo.py#L502) | Toma esta rama si `guardarInventario()` se cumple. |
| [503](10_Panel_Administrador_Completo.py#L503) | Imprime `"Existencias ajustadas."`. |
| [504](10_Panel_Administrador_Completo.py#L504) | Ejecuta `registrarAccion("Ajusto inventario " + nombresPerfumes[indice])` con los valores disponibles en este punto. |
| [505](10_Panel_Administrador_Completo.py#L505) | Toma esta rama si `opcion == 6` se cumple. |
| [506](10_Panel_Administrador_Completo.py#L506) | Guarda `leerTexto("Nuevo nombre: ", 40)` en `nuevo`. |
| [507](10_Panel_Administrador_Completo.py#L507) | Guarda `False` en `repetido`. |
| [508](10_Panel_Administrador_Completo.py#L508) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [509](10_Panel_Administrador_Completo.py#L509) | Toma esta rama si `i != indice) and (nombresPerfumes[i] == nuevo` se cumple. |
| [510](10_Panel_Administrador_Completo.py#L510) | Guarda `True` en `repetido`. |
| [511](10_Panel_Administrador_Completo.py#L511) | Toma esta rama si `repetido` se cumple. |
| [512](10_Panel_Administrador_Completo.py#L512) | Imprime `"Ya existe un producto con ese nombre."`. |
| [513](10_Panel_Administrador_Completo.py#L513) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [514](10_Panel_Administrador_Completo.py#L514) | Guarda `nombresPerfumes[indice]` en `anterior`. |
| [515](10_Panel_Administrador_Completo.py#L515) | Guarda `nuevo` en `nombresPerfumes[indice]`. |
| [516](10_Panel_Administrador_Completo.py#L516) | Toma esta rama si `guardarMenuArchivo()) and (guardarInventario()` se cumple. |
| [517](10_Panel_Administrador_Completo.py#L517) | Imprime `"Nombre actualizado."`. |
| [518](10_Panel_Administrador_Completo.py#L518) | Ejecuta `registrarAccion("Renombro " + anterior + " a " + nuevo)` con los valores disponibles en este punto. |
| [519](10_Panel_Administrador_Completo.py#L519) | Toma esta rama si `opcion == 7` se cumple. |
| [520](10_Panel_Administrador_Completo.py#L520) | Toma esta rama si `existencias[indice] > 0` se cumple. |
| [521](10_Panel_Administrador_Completo.py#L521) | Imprime `"No se puede eliminar: tiene existencias."`. |
| [522](10_Panel_Administrador_Completo.py#L522) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [523](10_Panel_Administrador_Completo.py#L523) | Toma esta rama si `totalProductos == 1` se cumple. |
| [524](10_Panel_Administrador_Completo.py#L524) | Imprime `"Debe existir al menos un producto."`. |
| [525](10_Panel_Administrador_Completo.py#L525) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [526](10_Panel_Administrador_Completo.py#L526) | Guarda `nombresPerfumes[indice]` en `nombre`. |
| [527](10_Panel_Administrador_Completo.py#L527) | Recorre `i in range(indice, totalProductos - 1)`; el límite final de `range` queda fuera del recorrido. |
| [528](10_Panel_Administrador_Completo.py#L528) | Guarda `nombresPerfumes[i + 1]` en `nombresPerfumes[i]`. |
| [529](10_Panel_Administrador_Completo.py#L529) | Guarda `preciosPerfumes[i + 1]` en `preciosPerfumes[i]`. |
| [530](10_Panel_Administrador_Completo.py#L530) | Guarda `existencias[i + 1]` en `existencias[i]`. |
| [531](10_Panel_Administrador_Completo.py#L531) | Resta del valor anterior de `totalProductos` la expresión `1`. |
| [532](10_Panel_Administrador_Completo.py#L532) | Toma esta rama si `guardarMenuArchivo()) and (guardarInventario()` se cumple. |
| [533](10_Panel_Administrador_Completo.py#L533) | Imprime `"Producto eliminado."`. |
| [534](10_Panel_Administrador_Completo.py#L534) | Ejecuta `registrarAccion("Elimino producto " + nombre)` con los valores disponibles en este punto. |
| [535](10_Panel_Administrador_Completo.py#L535) | Toma esta rama si `opcion == 0` se cumple. |
| [536](10_Panel_Administrador_Completo.py#L536) | Sale del ciclo o de la alternativa actual. |

<a id="10-panel-administrador-completo-l538"></a>

| Línea | Qué hace |
|---:|---|
| [538](10_Panel_Administrador_Completo.py#L538) | Define `listarUsuarios` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [539](10_Panel_Administrador_Completo.py#L539) | Imprime `"\n===== USUARIOS REGISTRADOS ====="`. |
| [540](10_Panel_Administrador_Completo.py#L540) | Recorre `i in range(0, totalUsuarios)`; el límite final de `range` queda fuera del recorrido. |
| [541](10_Panel_Administrador_Completo.py#L541) | Imprime `f"{i + 1}. {nombresUsuarios[i]} - {perfilesUsuarios[i]}"`. |

<a id="10-panel-administrador-completo-l543"></a>

| Línea | Qué hace |
|---:|---|
| [543](10_Panel_Administrador_Completo.py#L543) | Define `administrarUsuarios` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [544](10_Panel_Administrador_Completo.py#L544) | Las asignaciones actualizan `totalUsuarios` del módulo y no crean otra variable local. |
| [545](10_Panel_Administrador_Completo.py#L545) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [546](10_Panel_Administrador_Completo.py#L546) | Imprime `"Acceso denegado."`. |
| [547](10_Panel_Administrador_Completo.py#L547) | Termina aquí la función. |
| [548](10_Panel_Administrador_Completo.py#L548) | Guarda `0` en `opcion`. |
| [549](10_Panel_Administrador_Completo.py#L549) | Repite el bloque mientras `True` se cumple. |
| [550](10_Panel_Administrador_Completo.py#L550) | Imprime `"\n========= ADMINISTRAR USUARIOS ========="`. |
| [551](10_Panel_Administrador_Completo.py#L551) | Imprime `"1. Listar usuarios"`. |
| [552](10_Panel_Administrador_Completo.py#L552) | Imprime `"2. Crear usuario"`. |
| [553](10_Panel_Administrador_Completo.py#L553) | Imprime `"3. Cambiar clave de usuario"`. |
| [554](10_Panel_Administrador_Completo.py#L554) | Imprime `"4. Cambiar perfil (Dueno / Vendedor)"`. |
| [555](10_Panel_Administrador_Completo.py#L555) | Imprime `"5. Eliminar usuario"`. |
| [556](10_Panel_Administrador_Completo.py#L556) | Imprime `"0. Volver"`. |
| [557](10_Panel_Administrador_Completo.py#L557) | Guarda `leerEntero("Opcion: ", 0, 5)` en `opcion`. |
| [558](10_Panel_Administrador_Completo.py#L558) | Toma esta rama si `opcion == 0` se cumple. |
| [559](10_Panel_Administrador_Completo.py#L559) | Sale del ciclo o de la alternativa actual. |
| [560](10_Panel_Administrador_Completo.py#L560) | Toma esta rama si `opcion == 1` se cumple. |
| [561](10_Panel_Administrador_Completo.py#L561) | Ejecuta `listarUsuarios()` con los valores disponibles en este punto. |
| [562](10_Panel_Administrador_Completo.py#L562) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [563](10_Panel_Administrador_Completo.py#L563) | Toma esta rama si `opcion == 2` se cumple. |
| [564](10_Panel_Administrador_Completo.py#L564) | Toma esta rama si `totalUsuarios >= MAX_USUARIOS` se cumple. |
| [565](10_Panel_Administrador_Completo.py#L565) | Imprime `"Limite de usuarios alcanzado."`. |
| [566](10_Panel_Administrador_Completo.py#L566) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [567](10_Panel_Administrador_Completo.py#L567) | Guarda `leerTexto("Nuevo usuario: ", 15)` en `nombre`. |
| [568](10_Panel_Administrador_Completo.py#L568) | Toma esta rama si `buscarUsuario(nombre) != -1` se cumple. |
| [569](10_Panel_Administrador_Completo.py#L569) | Imprime `"Ese nombre de usuario ya existe."`. |
| [570](10_Panel_Administrador_Completo.py#L570) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [571](10_Panel_Administrador_Completo.py#L571) | Guarda `leerTexto("Clave del nuevo usuario: ", 50)` en `clave`. |
| [572](10_Panel_Administrador_Completo.py#L572) | Guarda `leerEntero("Perfil (1 Dueno, 2 Vendedor): ", 1, 2)` en `tipo`. |
| [573](10_Panel_Administrador_Completo.py#L573) | Guarda `nombre` en `nombresUsuarios[totalUsuarios]`. |
| [574](10_Panel_Administrador_Completo.py#L574) | Guarda `clave` en `clavesUsuarios[totalUsuarios]`. |
| [575](10_Panel_Administrador_Completo.py#L575) | Guarda `(("Dueno" if tipo == 1 else "Vendedor"))` en `perfilesUsuarios[totalUsuarios]`. |
| [576](10_Panel_Administrador_Completo.py#L576) | Añade al valor anterior de `totalUsuarios` la expresión `1`. |
| [577](10_Panel_Administrador_Completo.py#L577) | Toma esta rama si `guardarUsuarios()` se cumple. |
| [578](10_Panel_Administrador_Completo.py#L578) | Imprime `"Usuario creado."`. |
| [579](10_Panel_Administrador_Completo.py#L579) | Ejecuta `registrarAccion("Creo usuario " + nombre)` con los valores disponibles en este punto. |
| [580](10_Panel_Administrador_Completo.py#L580) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [581](10_Panel_Administrador_Completo.py#L581) | Ejecuta `listarUsuarios()` con los valores disponibles en este punto. |
| [582](10_Panel_Administrador_Completo.py#L582) | Guarda `leerEntero("Numero de usuario (0 para cancelar): ", 0, totalUsuarios)` en `indice`. |
| [583](10_Panel_Administrador_Completo.py#L583) | Toma esta rama si `indice == 0` se cumple. |
| [584](10_Panel_Administrador_Completo.py#L584) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [585](10_Panel_Administrador_Completo.py#L585) | Resta del valor anterior de `indice` la expresión `1`. |
| [586](10_Panel_Administrador_Completo.py#L586) | Toma esta rama si `opcion == 3` se cumple. |
| [587](10_Panel_Administrador_Completo.py#L587) | Guarda `leerTexto("Nueva clave: ", 50)` en `clave`. |
| [588](10_Panel_Administrador_Completo.py#L588) | Guarda `clave` en `clavesUsuarios[indice]`. |
| [589](10_Panel_Administrador_Completo.py#L589) | Toma esta rama si `guardarUsuarios()` se cumple. |
| [590](10_Panel_Administrador_Completo.py#L590) | Imprime `"Clave actualizada."`. |
| [591](10_Panel_Administrador_Completo.py#L591) | Ejecuta `registrarAccion("Restablecio clave de " + nombresUsuarios[indice])` con los valores disponibles en este punto. |
| [592](10_Panel_Administrador_Completo.py#L592) | Toma esta rama si `opcion == 4` se cumple. |
| [593](10_Panel_Administrador_Completo.py#L593) | Toma esta rama si `nombresUsuarios[indice] == usuarioActivo` se cumple. |
| [594](10_Panel_Administrador_Completo.py#L594) | Imprime `"No puede cambiar su propio perfil mientras esta conectado."`. |
| [595](10_Panel_Administrador_Completo.py#L595) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [596](10_Panel_Administrador_Completo.py#L596) | Guarda `leerEntero("Nuevo perfil (1 Dueno, 2 Vendedor): ", 1, 2)` en `tipo`. |
| [597](10_Panel_Administrador_Completo.py#L597) | Toma esta rama si `(tipo == 2) and (perfilesUsuarios[indice] == "Dueno")) and (contarDuenos() == 1` se cumple. |
| [598](10_Panel_Administrador_Completo.py#L598) | Imprime `"Debe permanecer al menos un Dueno."`. |
| [599](10_Panel_Administrador_Completo.py#L599) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [600](10_Panel_Administrador_Completo.py#L600) | Guarda `(("Dueno" if tipo == 1 else "Vendedor"))` en `perfilesUsuarios[indice]`. |
| [601](10_Panel_Administrador_Completo.py#L601) | Toma esta rama si `guardarUsuarios()` se cumple. |
| [602](10_Panel_Administrador_Completo.py#L602) | Imprime `"Perfil actualizado."`. |
| [603](10_Panel_Administrador_Completo.py#L603) | Ejecuta `registrarAccion("Cambio perfil de " + nombresUsuarios[indice])` con los valores disponibles en este punto. |
| [604](10_Panel_Administrador_Completo.py#L604) | Toma esta rama si `opcion == 5` se cumple. |
| [605](10_Panel_Administrador_Completo.py#L605) | Toma esta rama si `nombresUsuarios[indice] == usuarioActivo` se cumple. |
| [606](10_Panel_Administrador_Completo.py#L606) | Imprime `"No puede eliminar la cuenta conectada."`. |
| [607](10_Panel_Administrador_Completo.py#L607) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [608](10_Panel_Administrador_Completo.py#L608) | Toma esta rama si `perfilesUsuarios[indice] == "Dueno") and (contarDuenos() == 1` se cumple. |
| [609](10_Panel_Administrador_Completo.py#L609) | Imprime `"No puede borrar el ultimo Dueno."`. |
| [610](10_Panel_Administrador_Completo.py#L610) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [611](10_Panel_Administrador_Completo.py#L611) | Guarda `nombresUsuarios[indice]` en `nombre`. |
| [612](10_Panel_Administrador_Completo.py#L612) | Recorre `i in range(indice, totalUsuarios - 1)`; el límite final de `range` queda fuera del recorrido. |
| [613](10_Panel_Administrador_Completo.py#L613) | Guarda `nombresUsuarios[i + 1]` en `nombresUsuarios[i]`. |
| [614](10_Panel_Administrador_Completo.py#L614) | Guarda `clavesUsuarios[i + 1]` en `clavesUsuarios[i]`. |
| [615](10_Panel_Administrador_Completo.py#L615) | Guarda `perfilesUsuarios[i + 1]` en `perfilesUsuarios[i]`. |
| [616](10_Panel_Administrador_Completo.py#L616) | Resta del valor anterior de `totalUsuarios` la expresión `1`. |
| [617](10_Panel_Administrador_Completo.py#L617) | Toma esta rama si `guardarUsuarios()` se cumple. |
| [618](10_Panel_Administrador_Completo.py#L618) | Imprime `"Usuario eliminado."`. |
| [619](10_Panel_Administrador_Completo.py#L619) | Ejecuta `registrarAccion("Elimino usuario " + nombre)` con los valores disponibles en este punto. |
| [620](10_Panel_Administrador_Completo.py#L620) | Toma esta rama si `opcion == 0` se cumple. |
| [621](10_Panel_Administrador_Completo.py#L621) | Sale del ciclo o de la alternativa actual. |

<a id="10-panel-administrador-completo-l623"></a>

| Línea | Qué hace |
|---:|---|
| [623](10_Panel_Administrador_Completo.py#L623) | Define `cambiarMiClave` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [624](10_Panel_Administrador_Completo.py#L624) | Guarda `buscarUsuario(usuarioActivo)` en `indice`. |
| [625](10_Panel_Administrador_Completo.py#L625) | Toma esta rama si `indice == -1` se cumple. |
| [626](10_Panel_Administrador_Completo.py#L626) | Termina aquí la función. |
| [627](10_Panel_Administrador_Completo.py#L627) | Guarda `leerTexto("Clave actual: ", 50)` en `anterior`. |
| [628](10_Panel_Administrador_Completo.py#L628) | Toma esta rama si `anterior != clavesUsuarios[indice]` se cumple. |
| [629](10_Panel_Administrador_Completo.py#L629) | Imprime `"Clave actual incorrecta."`. |
| [630](10_Panel_Administrador_Completo.py#L630) | Termina aquí la función. |
| [631](10_Panel_Administrador_Completo.py#L631) | Guarda `leerTexto("Clave nueva: ", 50)` en `nueva`. |
| [632](10_Panel_Administrador_Completo.py#L632) | Guarda `leerTexto("Repetir clave nueva: ", 50)` en `confirmacion`. |
| [633](10_Panel_Administrador_Completo.py#L633) | Toma esta rama si `nueva != confirmacion` se cumple. |
| [634](10_Panel_Administrador_Completo.py#L634) | Imprime `"Las claves nuevas no coinciden."`. |
| [635](10_Panel_Administrador_Completo.py#L635) | Termina aquí la función. |
| [636](10_Panel_Administrador_Completo.py#L636) | Guarda `nueva` en `clavesUsuarios[indice]`. |
| [637](10_Panel_Administrador_Completo.py#L637) | Toma esta rama si `guardarUsuarios()` se cumple. |
| [638](10_Panel_Administrador_Completo.py#L638) | Imprime `"Clave cambiada correctamente."`. |
| [639](10_Panel_Administrador_Completo.py#L639) | Ejecuta `registrarAccion("Cambio su propia clave")` con los valores disponibles en este punto. |

<a id="10-panel-administrador-completo-l641"></a>

| Línea | Qué hace |
|---:|---|
| [641](10_Panel_Administrador_Completo.py#L641) | Define `consultarVentas` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [642](10_Panel_Administrador_Completo.py#L642) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [643](10_Panel_Administrador_Completo.py#L643) | Imprime `"Acceso denegado."`. |
| [644](10_Panel_Administrador_Completo.py#L644) | Termina aquí la función. |
| [645](10_Panel_Administrador_Completo.py#L645) | Guarda `abrir_r("ventas.txt")` en `archivo`. |
| [646](10_Panel_Administrador_Completo.py#L646) | Toma esta rama si `archivo is None` se cumple. |
| [647](10_Panel_Administrador_Completo.py#L647) | Imprime `"Todavia no hay ventas."`. |
| [648](10_Panel_Administrador_Completo.py#L648) | Termina aquí la función. |
| [649](10_Panel_Administrador_Completo.py#L649) | Guarda `""` en `linea`. |
| [650](10_Panel_Administrador_Completo.py#L650) | Imprime `"\n================ HISTORIAL DE VENTAS ================"`. |
| [651](10_Panel_Administrador_Completo.py#L651) | Repite el bloque mientras `True` se cumple. |
| [652](10_Panel_Administrador_Completo.py#L652) | Lee una línea completa para `lineaLeida11`. |
| [653](10_Panel_Administrador_Completo.py#L653) | Toma esta rama si `lineaLeida11 is not None` se cumple. |
| [654](10_Panel_Administrador_Completo.py#L654) | Guarda `lineaLeida11` en `linea`. |
| [655](10_Panel_Administrador_Completo.py#L655) | Toma esta rama si `lineaLeida11 is None` se cumple. |
| [656](10_Panel_Administrador_Completo.py#L656) | Sale del ciclo o de la alternativa actual. |
| [657](10_Panel_Administrador_Completo.py#L657) | Imprime `f"{linea}"`. |
| [658](10_Panel_Administrador_Completo.py#L658) | Toma esta rama si `archivo is not None` se cumple. |
| [659](10_Panel_Administrador_Completo.py#L659) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="10-panel-administrador-completo-l661"></a>

| Línea | Qué hace |
|---:|---|
| [661](10_Panel_Administrador_Completo.py#L661) | Define `buscarVenta` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [662](10_Panel_Administrador_Completo.py#L662) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [663](10_Panel_Administrador_Completo.py#L663) | Imprime `"Acceso denegado."`. |
| [664](10_Panel_Administrador_Completo.py#L664) | Termina aquí la función. |
| [665](10_Panel_Administrador_Completo.py#L665) | Guarda `leerEntero("Numero de recibo a buscar: ", 1, 100000000)` en `buscado`. |
| [666](10_Panel_Administrador_Completo.py#L666) | Guarda `abrir_r("ventas.txt")` en `archivo`. |
| [667](10_Panel_Administrador_Completo.py#L667) | Toma esta rama si `archivo is None` se cumple. |
| [668](10_Panel_Administrador_Completo.py#L668) | Imprime `"Todavia no hay ventas."`. |
| [669](10_Panel_Administrador_Completo.py#L669) | Termina aquí la función. |
| [670](10_Panel_Administrador_Completo.py#L670) | Guarda `""` en `linea`. |
| [671](10_Panel_Administrador_Completo.py#L671) | Lee una línea completa para `linea`. |
| [672](10_Panel_Administrador_Completo.py#L672) | Lee una línea completa para `linea`. |
| [673](10_Panel_Administrador_Completo.py#L673) | Guarda `0` en `numero`. |
| [674](10_Panel_Administrador_Completo.py#L674) | Guarda `False` en `encontrado`. |
| [675](10_Panel_Administrador_Completo.py#L675) | Repite el bloque mientras `True` se cumple. |
| [676](10_Panel_Administrador_Completo.py#L676) | Guarda `True` en `datoValido12`. |
| [677](10_Panel_Administrador_Completo.py#L677) | Intenta la operación que puede fallar. |
| [678](10_Panel_Administrador_Completo.py#L678) | Guarda `int(palabra_archivo(archivo))` en `numero`. |
| [679](10_Panel_Administrador_Completo.py#L679) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [680](10_Panel_Administrador_Completo.py#L680) | Guarda `False` en `datoValido12`. |
| [681](10_Panel_Administrador_Completo.py#L681) | Toma esta rama si `not datoValido12` se cumple. |
| [682](10_Panel_Administrador_Completo.py#L682) | Sale del ciclo o de la alternativa actual. |
| [683](10_Panel_Administrador_Completo.py#L683) | Lee una línea completa para `linea`. |
| [684](10_Panel_Administrador_Completo.py#L684) | Toma esta rama si `numero == buscado` se cumple. |
| [685](10_Panel_Administrador_Completo.py#L685) | Imprime `f"Recibo: {numero} {linea}"`. |
| [686](10_Panel_Administrador_Completo.py#L686) | Guarda `True` en `encontrado`. |
| [687](10_Panel_Administrador_Completo.py#L687) | Sale del ciclo o de la alternativa actual. |
| [688](10_Panel_Administrador_Completo.py#L688) | Toma esta rama si `not encontrado` se cumple. |
| [689](10_Panel_Administrador_Completo.py#L689) | Imprime `"No existe ese numero de recibo."`. |
| [690](10_Panel_Administrador_Completo.py#L690) | Toma esta rama si `archivo is not None` se cumple. |
| [691](10_Panel_Administrador_Completo.py#L691) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="10-panel-administrador-completo-l693"></a>

| Línea | Qué hace |
|---:|---|
| [693](10_Panel_Administrador_Completo.py#L693) | Define `reporteVentas` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [694](10_Panel_Administrador_Completo.py#L694) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [695](10_Panel_Administrador_Completo.py#L695) | Imprime `"Acceso denegado."`. |
| [696](10_Panel_Administrador_Completo.py#L696) | Termina aquí la función. |
| [697](10_Panel_Administrador_Completo.py#L697) | Guarda `abrir_r("ventas.txt")` en `archivo`. |
| [698](10_Panel_Administrador_Completo.py#L698) | Toma esta rama si `archivo is None` se cumple. |
| [699](10_Panel_Administrador_Completo.py#L699) | Imprime `"Todavia no hay ventas."`. |
| [700](10_Panel_Administrador_Completo.py#L700) | Termina aquí la función. |
| [701](10_Panel_Administrador_Completo.py#L701) | Guarda `""` en `linea`. |
| [702](10_Panel_Administrador_Completo.py#L702) | Lee una línea completa para `linea`. |
| [703](10_Panel_Administrador_Completo.py#L703) | Lee una línea completa para `linea`. |
| [704](10_Panel_Administrador_Completo.py#L704) | Guarda `0` en `numero`. |
| [705](10_Panel_Administrador_Completo.py#L705) | Guarda `0` en `cantidad`. |
| [706](10_Panel_Administrador_Completo.py#L706) | Guarda `0` en `suma`. |
| [707](10_Panel_Administrador_Completo.py#L707) | Repite el bloque mientras `True` se cumple. |
| [708](10_Panel_Administrador_Completo.py#L708) | Guarda `True` en `datoValido13`. |
| [709](10_Panel_Administrador_Completo.py#L709) | Intenta la operación que puede fallar. |
| [710](10_Panel_Administrador_Completo.py#L710) | Guarda `int(palabra_archivo(archivo))` en `numero`. |
| [711](10_Panel_Administrador_Completo.py#L711) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [712](10_Panel_Administrador_Completo.py#L712) | Guarda `False` en `datoValido13`. |
| [713](10_Panel_Administrador_Completo.py#L713) | Toma esta rama si `not datoValido13` se cumple. |
| [714](10_Panel_Administrador_Completo.py#L714) | Sale del ciclo o de la alternativa actual. |
| [715](10_Panel_Administrador_Completo.py#L715) | Lee una línea completa para `linea`. |
| [717](10_Panel_Administrador_Completo.py#L717) | Guarda `linea.rfind(' ')` en `posicion`. |
| [718](10_Panel_Administrador_Completo.py#L718) | Guarda `linea[posicion + 1:]` en `ultimoDato`. |
| [719](10_Panel_Administrador_Completo.py#L719) | Añade al valor anterior de `suma` la expresión `float(ultimoDato)`. |
| [720](10_Panel_Administrador_Completo.py#L720) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [721](10_Panel_Administrador_Completo.py#L721) | Toma esta rama si `archivo is not None` se cumple. |
| [722](10_Panel_Administrador_Completo.py#L722) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [723](10_Panel_Administrador_Completo.py#L723) | Imprime `"\n===== REPORTE DE VENTAS ====="`. |
| [724](10_Panel_Administrador_Completo.py#L724) | Imprime `f"Numero de ventas: {cantidad}"`. |
| [725](10_Panel_Administrador_Completo.py#L725) | Imprime `f"Total recaudado con ITBIS: RD$ {suma:.2f}"`. |

<a id="10-panel-administrador-completo-l727"></a>

| Línea | Qué hace |
|---:|---|
| [727](10_Panel_Administrador_Completo.py#L727) | Define `consultarClientes` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [728](10_Panel_Administrador_Completo.py#L728) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [729](10_Panel_Administrador_Completo.py#L729) | Imprime `"Acceso denegado."`. |
| [730](10_Panel_Administrador_Completo.py#L730) | Termina aquí la función. |
| [731](10_Panel_Administrador_Completo.py#L731) | Guarda `abrir_r("cliente.txt")` en `archivo`. |
| [732](10_Panel_Administrador_Completo.py#L732) | Toma esta rama si `archivo is None` se cumple. |
| [733](10_Panel_Administrador_Completo.py#L733) | Imprime `"Todavia no hay clientes."`. |
| [734](10_Panel_Administrador_Completo.py#L734) | Termina aquí la función. |
| [735](10_Panel_Administrador_Completo.py#L735) | Guarda `""` en `linea`. |
| [736](10_Panel_Administrador_Completo.py#L736) | Imprime `"\n===== CLIENTES REGISTRADOS ====="`. |
| [737](10_Panel_Administrador_Completo.py#L737) | Repite el bloque mientras `True` se cumple. |
| [738](10_Panel_Administrador_Completo.py#L738) | Lee una línea completa para `lineaLeida14`. |
| [739](10_Panel_Administrador_Completo.py#L739) | Toma esta rama si `lineaLeida14 is not None` se cumple. |
| [740](10_Panel_Administrador_Completo.py#L740) | Guarda `lineaLeida14` en `linea`. |
| [741](10_Panel_Administrador_Completo.py#L741) | Toma esta rama si `lineaLeida14 is None` se cumple. |
| [742](10_Panel_Administrador_Completo.py#L742) | Sale del ciclo o de la alternativa actual. |
| [743](10_Panel_Administrador_Completo.py#L743) | Imprime `f"{linea}"`. |
| [744](10_Panel_Administrador_Completo.py#L744) | Toma esta rama si `archivo is not None` se cumple. |
| [745](10_Panel_Administrador_Completo.py#L745) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="10-panel-administrador-completo-l747"></a>

| Línea | Qué hace |
|---:|---|
| [747](10_Panel_Administrador_Completo.py#L747) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [748](10_Panel_Administrador_Completo.py#L748) | Imprime `"==============================================================="`. |
| [749](10_Panel_Administrador_Completo.py#L749) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [750](10_Panel_Administrador_Completo.py#L750) | Imprime `"                     Tu perfumeria preferida"`. |
| [751](10_Panel_Administrador_Completo.py#L751) | Imprime `"==============================================================="`. |

Líneas [753–762](10_Panel_Administrador_Completo.py#L753): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="10-panel-administrador-completo-l763"></a>

| Línea | Qué hace |
|---:|---|
| [763](10_Panel_Administrador_Completo.py#L763) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [764](10_Panel_Administrador_Completo.py#L764) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [765](10_Panel_Administrador_Completo.py#L765) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [766](10_Panel_Administrador_Completo.py#L766) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="10-panel-administrador-completo-l768"></a>

| Línea | Qué hace |
|---:|---|
| [768](10_Panel_Administrador_Completo.py#L768) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [769](10_Panel_Administrador_Completo.py#L769) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [770](10_Panel_Administrador_Completo.py#L770) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [771](10_Panel_Administrador_Completo.py#L771) | Termina aquí la función y devuelve `0`. |

<a id="10-panel-administrador-completo-l773"></a>

| Línea | Qué hace |
|---:|---|
| [773](10_Panel_Administrador_Completo.py#L773) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [774](10_Panel_Administrador_Completo.py#L774) | Guarda `0.0` en `itbis`. |
| [775](10_Panel_Administrador_Completo.py#L775) | Guarda `subtotal * 0.18` en `itbis`. |
| [776](10_Panel_Administrador_Completo.py#L776) | Termina aquí la función y devuelve `itbis`. |

<a id="10-panel-administrador-completo-l778"></a>

| Línea | Qué hace |
|---:|---|
| [778](10_Panel_Administrador_Completo.py#L778) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [779](10_Panel_Administrador_Completo.py#L779) | Guarda `0` en `subtotal`. |
| [780](10_Panel_Administrador_Completo.py#L780) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [781](10_Panel_Administrador_Completo.py#L781) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [782](10_Panel_Administrador_Completo.py#L782) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="10-panel-administrador-completo-l784"></a>

| Línea | Qué hace |
|---:|---|
| [784](10_Panel_Administrador_Completo.py#L784) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [785](10_Panel_Administrador_Completo.py#L785) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

<a id="10-panel-administrador-completo-l787"></a>

| Línea | Qué hace |
|---:|---|
| [787](10_Panel_Administrador_Completo.py#L787) | Define `obtenerNumeroRecibo` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [788](10_Panel_Administrador_Completo.py#L788) | Guarda `abrir_r("ventas.txt")` en `archivo`. |
| [789](10_Panel_Administrador_Completo.py#L789) | Guarda `0` en `ultimoRecibo`. |
| [790](10_Panel_Administrador_Completo.py#L790) | Guarda `0` en `numero`. |
| [791](10_Panel_Administrador_Completo.py#L791) | Guarda `""` en `linea`. |
| [792](10_Panel_Administrador_Completo.py#L792) | Toma esta rama si `archivo is not None` se cumple. |
| [794](10_Panel_Administrador_Completo.py#L794) | Lee una línea completa para `linea`. |
| [795](10_Panel_Administrador_Completo.py#L795) | Lee una línea completa para `linea`. |
| [797](10_Panel_Administrador_Completo.py#L797) | Repite el bloque mientras `True` se cumple. |
| [798](10_Panel_Administrador_Completo.py#L798) | Guarda `True` en `datoValido15`. |
| [799](10_Panel_Administrador_Completo.py#L799) | Intenta la operación que puede fallar. |
| [800](10_Panel_Administrador_Completo.py#L800) | Guarda `int(palabra_archivo(archivo))` en `numero`. |
| [801](10_Panel_Administrador_Completo.py#L801) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [802](10_Panel_Administrador_Completo.py#L802) | Guarda `False` en `datoValido15`. |
| [803](10_Panel_Administrador_Completo.py#L803) | Toma esta rama si `not datoValido15` se cumple. |
| [804](10_Panel_Administrador_Completo.py#L804) | Sale del ciclo o de la alternativa actual. |
| [805](10_Panel_Administrador_Completo.py#L805) | Lee una línea completa para `linea`. |
| [806](10_Panel_Administrador_Completo.py#L806) | Toma esta rama si `numero > ultimoRecibo` se cumple. |
| [807](10_Panel_Administrador_Completo.py#L807) | Guarda `numero` en `ultimoRecibo`. |
| [808](10_Panel_Administrador_Completo.py#L808) | Toma esta rama si `archivo is not None` se cumple. |
| [809](10_Panel_Administrador_Completo.py#L809) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [810](10_Panel_Administrador_Completo.py#L810) | Termina aquí la función y devuelve `ultimoRecibo + 1`. |

<a id="10-panel-administrador-completo-l812"></a>

| Línea | Qué hace |
|---:|---|
| [812](10_Panel_Administrador_Completo.py#L812) | Define `guardarVenta` con los parámetros `numeroRecibo, nombreCliente, fecha, totalVenta`. El cuerpo se ejecuta al invocarla. |
| [813](10_Panel_Administrador_Completo.py#L813) | Guarda `True` en `archivoVacio`. |
| [814](10_Panel_Administrador_Completo.py#L814) | Guarda `""` en `primeraLinea`. |
| [816](10_Panel_Administrador_Completo.py#L816) | Guarda `abrir_r("ventas.txt")` en `lectura`. |
| [817](10_Panel_Administrador_Completo.py#L817) | Toma esta rama si `lectura is not None` se cumple. |
| [818](10_Panel_Administrador_Completo.py#L818) | Lee una línea completa para `lineaLeida16`. |
| [819](10_Panel_Administrador_Completo.py#L819) | Toma esta rama si `lineaLeida16 is not None` se cumple. |
| [820](10_Panel_Administrador_Completo.py#L820) | Guarda `lineaLeida16` en `primeraLinea`. |
| [821](10_Panel_Administrador_Completo.py#L821) | Toma esta rama si `lineaLeida16 is not None` se cumple. |
| [822](10_Panel_Administrador_Completo.py#L822) | Guarda `False` en `archivoVacio`. |
| [823](10_Panel_Administrador_Completo.py#L823) | Toma esta rama si `lectura is not None` se cumple. |
| [824](10_Panel_Administrador_Completo.py#L824) | Ejecuta `lectura.close()` con los valores disponibles en este punto. |
| [826](10_Panel_Administrador_Completo.py#L826) | Guarda `abrir_a("ventas.txt")` en `archivo`. |
| [827](10_Panel_Administrador_Completo.py#L827) | Toma esta rama si `archivo is None` se cumple. |
| [828](10_Panel_Administrador_Completo.py#L828) | Imprime `"Error al abrir el archivo ventas.txt"`. |
| [829](10_Panel_Administrador_Completo.py#L829) | Termina aquí la función y devuelve `False`. |
| [831](10_Panel_Administrador_Completo.py#L831) | Toma esta rama si `archivoVacio` se cumple. |
| [832](10_Panel_Administrador_Completo.py#L832) | Ejecuta `archivo.write(f"{"Recibo":<12}{"Usuario (perfil)":<27}{"Nombre del cliente":<30}{"Fecha":<14}Total con ITBIS\n")` con los valores disponibles en este punto. |
| [833](10_Panel_Administrador_Completo.py#L833) | Ejecuta `archivo.write("------------------------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [835](10_Panel_Administrador_Completo.py#L835) | Guarda `usuarioActivo + " (" + perfilActivo + ")"` en `usuarioPerfil`. |
| [836](10_Panel_Administrador_Completo.py#L836) | Ejecuta `archivo.write(f"{numeroRecibo:<12}{usuarioPerfil:<27}{nombreCliente:<30}{fecha:<14}{totalVenta:.2f}\n")` con los valores disponibles en este punto. |
| [837](10_Panel_Administrador_Completo.py#L837) | Guarda `archivo is not None` en `guardado`. |
| [838](10_Panel_Administrador_Completo.py#L838) | Toma esta rama si `archivo is not None` se cumple. |
| [839](10_Panel_Administrador_Completo.py#L839) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [840](10_Panel_Administrador_Completo.py#L840) | Toma esta rama si `not guardado` se cumple. |
| [841](10_Panel_Administrador_Completo.py#L841) | Imprime `"Error al guardar la venta en ventas.txt"`. |
| [842](10_Panel_Administrador_Completo.py#L842) | Termina aquí la función y devuelve `False`. |
| [843](10_Panel_Administrador_Completo.py#L843) | Imprime `f"\nVenta No. {numeroRecibo} registrada en ventas.txt"`. |
| [844](10_Panel_Administrador_Completo.py#L844) | Termina aquí la función y devuelve `True`. |

Líneas [846–887](10_Panel_Administrador_Completo.py#L846): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [888–940](10_Panel_Administrador_Completo.py#L888): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [941–959](10_Panel_Administrador_Completo.py#L941): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 380](../../../AccMashEtapa6.py#L380); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l380).

Líneas [960–966](10_Panel_Administrador_Completo.py#L960): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [967–974](10_Panel_Administrador_Completo.py#L967): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [975–984](10_Panel_Administrador_Completo.py#L975): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="10-panel-administrador-completo-l985"></a>

| Línea | Qué hace |
|---:|---|
| [985](10_Panel_Administrador_Completo.py#L985) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [986](10_Panel_Administrador_Completo.py#L986) | Guarda `leer_caracter()` en `inicial`. |
| [987](10_Panel_Administrador_Completo.py#L987) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [988](10_Panel_Administrador_Completo.py#L988) | Termina aquí la función y devuelve `""`. |
| [989](10_Panel_Administrador_Completo.py#L989) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="10-panel-administrador-completo-l991"></a>

| Línea | Qué hace |
|---:|---|
| [991](10_Panel_Administrador_Completo.py#L991) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [992](10_Panel_Administrador_Completo.py#L992) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="10-panel-administrador-completo-l994"></a>

| Línea | Qué hace |
|---:|---|
| [994](10_Panel_Administrador_Completo.py#L994) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [995](10_Panel_Administrador_Completo.py#L995) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [996](10_Panel_Administrador_Completo.py#L996) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [998–1012](10_Panel_Administrador_Completo.py#L998): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="10-panel-administrador-completo-l1013"></a>

| Línea | Qué hace |
|---:|---|
| [1013](10_Panel_Administrador_Completo.py#L1013) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [1014](10_Panel_Administrador_Completo.py#L1014) | Intenta la operación que puede fallar. |
| [1015](10_Panel_Administrador_Completo.py#L1015) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [1016](10_Panel_Administrador_Completo.py#L1016) | Define qué ocurre en la ruta `except OSError`. |
| [1017](10_Panel_Administrador_Completo.py#L1017) | Termina aquí la función y devuelve `None`. |

<a id="10-panel-administrador-completo-l1019"></a>

| Línea | Qué hace |
|---:|---|
| [1019](10_Panel_Administrador_Completo.py#L1019) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [1020](10_Panel_Administrador_Completo.py#L1020) | Intenta la operación que puede fallar. |
| [1021](10_Panel_Administrador_Completo.py#L1021) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [1022](10_Panel_Administrador_Completo.py#L1022) | Define qué ocurre en la ruta `except OSError`. |
| [1023](10_Panel_Administrador_Completo.py#L1023) | Termina aquí la función y devuelve `None`. |

<a id="10-panel-administrador-completo-l1025"></a>

| Línea | Qué hace |
|---:|---|
| [1025](10_Panel_Administrador_Completo.py#L1025) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [1026](10_Panel_Administrador_Completo.py#L1026) | Intenta la operación que puede fallar. |
| [1027](10_Panel_Administrador_Completo.py#L1027) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [1028](10_Panel_Administrador_Completo.py#L1028) | Define qué ocurre en la ruta `except OSError`. |
| [1029](10_Panel_Administrador_Completo.py#L1029) | Termina aquí la función y devuelve `None`. |

<a id="10-panel-administrador-completo-l1031"></a>

| Línea | Qué hace |
|---:|---|
| [1031](10_Panel_Administrador_Completo.py#L1031) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [1032](10_Panel_Administrador_Completo.py#L1032) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [GuardarUsuario_Inicial.py](GuardarUsuario_Inicial.py)

Sigue guardarUsuario en el programa y observa la salida «Introduzca su Usuario».
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/GuardarUsuario_Inicial.cpp).

**Prueba:** comparación con C++. Entrada: `practica ↵ solo-demostracion ↵ 2`.

<a id="guardarusuario-inicial-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](GuardarUsuario_Inicial.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

Líneas [4–27](GuardarUsuario_Inicial.py#L4): `def main():`. Las instrucciones se repiten en [GuardarUsuario.py, desde la línea 4](../../../GuardarUsuario.py#L4); [leer la explicación línea por línea](../../../EXPLICACIONES.md#guardarusuario-l4).

Líneas [28–42](GuardarUsuario_Inicial.py#L28): `def guardarUsuario(Usuario, Clave, Perfil):`. Las instrucciones se repiten en [GuardarUsuario.py, desde la línea 28](../../../GuardarUsuario.py#L28); [leer la explicación línea por línea](../../../EXPLICACIONES.md#guardarusuario-l28).

Líneas [43–49](GuardarUsuario_Inicial.py#L43): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [50–57](GuardarUsuario_Inicial.py#L50): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [58–67](GuardarUsuario_Inicial.py#L58): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

Líneas [68–74](GuardarUsuario_Inicial.py#L68): `def leer_linea_consola():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 985](10_Panel_Administrador_Completo.py#L985); [leer la explicación línea por línea](EXPLICACIONES.md#10-panel-administrador-completo-l985).

<a id="guardarusuario-inicial-l75"></a>

| Línea | Qué hace |
|---:|---|
| [75](GuardarUsuario_Inicial.py#L75) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [76](GuardarUsuario_Inicial.py#L76) | Intenta la operación que puede fallar. |
| [77](GuardarUsuario_Inicial.py#L77) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [78](GuardarUsuario_Inicial.py#L78) | Define qué ocurre en la ruta `except OSError`. |
| [79](GuardarUsuario_Inicial.py#L79) | Termina aquí la función y devuelve `None`. |

<a id="guardarusuario-inicial-l81"></a>

| Línea | Qué hace |
|---:|---|
| [81](GuardarUsuario_Inicial.py#L81) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [82](GuardarUsuario_Inicial.py#L82) | Ejecuta el programa principal y entrega su código de salida al sistema. |
