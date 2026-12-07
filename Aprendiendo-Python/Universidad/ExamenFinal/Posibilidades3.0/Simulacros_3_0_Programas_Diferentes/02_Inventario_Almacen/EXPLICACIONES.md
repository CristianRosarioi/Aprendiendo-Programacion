# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [02_Inventario_Almacen.py](02_Inventario_Almacen.py)

SIMULACRO 02 - INVENTARIO DE ALMACEN Sistema nuevo: registrar articulos, reponer, despachar, cambiar precio. Practica: struct, arreglos, funciones, switch, persistencia en .txt.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/02_Inventario_Almacen/02_Inventario_Almacen.cpp).

**Prueba:** comparación con C++. Entrada: `2 ↵ P1 ↵ Taza ↵ 10 5 3 ↵ P1 ↵ 3 4 ↵ P1 ↵ 2 5 ↵ P1 ↵ 12.5 0`.

<a id="02-inventario-almacen-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](02_Inventario_Almacen.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](02_Inventario_Almacen.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](02_Inventario_Almacen.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="02-inventario-almacen-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](02_Inventario_Almacen.py#L6) | Define `class Producto`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](02_Inventario_Almacen.py#L7) | Guarda `""` en `str`. |
| [8](02_Inventario_Almacen.py#L8) | Guarda `""` en `str`. |
| [9](02_Inventario_Almacen.py#L9) | Guarda `0.0` en `float`. |
| [10](02_Inventario_Almacen.py#L10) | Guarda `0` en `int`. |
| [12](02_Inventario_Almacen.py#L12) | Guarda `40` en `MAX`. |
| [13](02_Inventario_Almacen.py#L13) | Guarda `[Producto() for _ in range(MAX)]` en `productos`. |
| [14](02_Inventario_Almacen.py#L14) | Guarda `0` en `cantidad`. |

<a id="02-inventario-almacen-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](02_Inventario_Almacen.py#L16) | Define `posicion` con los parámetros `codigo`. El cuerpo se ejecuta al invocarla. |
| [17](02_Inventario_Almacen.py#L17) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [18](02_Inventario_Almacen.py#L18) | Toma esta rama si `productos[i].codigo == codigo` se cumple. |
| [19](02_Inventario_Almacen.py#L19) | Termina aquí la función y devuelve `i`. |
| [20](02_Inventario_Almacen.py#L20) | Termina aquí la función y devuelve `-1`. |

<a id="02-inventario-almacen-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](02_Inventario_Almacen.py#L22) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [23](02_Inventario_Almacen.py#L23) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [24](02_Inventario_Almacen.py#L24) | Guarda `abrir_r("almacen.txt")` en `archivo`. |
| [25](02_Inventario_Almacen.py#L25) | Toma esta rama si `archivo is None` se cumple. |
| [26](02_Inventario_Almacen.py#L26) | Termina aquí la función. |
| [27](02_Inventario_Almacen.py#L27) | Repite el bloque mientras `True` se cumple. |
| [28](02_Inventario_Almacen.py#L28) | Guarda `cantidad < MAX` en `condicion2`. |
| [29](02_Inventario_Almacen.py#L29) | Toma esta rama si `condicion2` se cumple. |
| [30](02_Inventario_Almacen.py#L30) | Lee una línea completa para `lineaLeida1`. |
| [31](02_Inventario_Almacen.py#L31) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [32](02_Inventario_Almacen.py#L32) | Guarda `lineaLeida1` en `productos[cantidad].codigo`. |
| [33](02_Inventario_Almacen.py#L33) | Guarda `lineaLeida1 is not None` en `condicion2`. |
| [34](02_Inventario_Almacen.py#L34) | Toma esta rama si `not condicion2` se cumple. |
| [35](02_Inventario_Almacen.py#L35) | Sale del ciclo o de la alternativa actual. |
| [36](02_Inventario_Almacen.py#L36) | Toma esta rama si `productos[cantidad].codigo == ""` se cumple. |
| [37](02_Inventario_Almacen.py#L37) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [38](02_Inventario_Almacen.py#L38) | Lee una línea completa para `lineaLeida3`. |
| [39](02_Inventario_Almacen.py#L39) | Toma esta rama si `lineaLeida3 is not None` se cumple. |
| [40](02_Inventario_Almacen.py#L40) | Guarda `lineaLeida3` en `productos[cantidad].nombre`. |
| [41](02_Inventario_Almacen.py#L41) | Toma esta rama si `lineaLeida3 is None` se cumple. |
| [42](02_Inventario_Almacen.py#L42) | Sale del ciclo o de la alternativa actual. |
| [43](02_Inventario_Almacen.py#L43) | Guarda `True` en `datoValido4`. |
| [44](02_Inventario_Almacen.py#L44) | Intenta la operación que puede fallar. |
| [45](02_Inventario_Almacen.py#L45) | Guarda `float(palabra_archivo(archivo))` en `productos[cantidad].precio`. |
| [46](02_Inventario_Almacen.py#L46) | Guarda `int(palabra_archivo(archivo))` en `productos[cantidad].stock`. |
| [47](02_Inventario_Almacen.py#L47) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [48](02_Inventario_Almacen.py#L48) | Guarda `False` en `datoValido4`. |
| [49](02_Inventario_Almacen.py#L49) | Toma esta rama si `not datoValido4` se cumple. |
| [50](02_Inventario_Almacen.py#L50) | Sale del ciclo o de la alternativa actual. |
| [51](02_Inventario_Almacen.py#L51) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [52](02_Inventario_Almacen.py#L52) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [53](02_Inventario_Almacen.py#L53) | Toma esta rama si `archivo is not None` se cumple. |
| [54](02_Inventario_Almacen.py#L54) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="02-inventario-almacen-l56"></a>

| Línea | Qué hace |
|---:|---|
| [56](02_Inventario_Almacen.py#L56) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [57](02_Inventario_Almacen.py#L57) | Guarda `abrir_w("almacen.txt")` en `archivo`. |
| [58](02_Inventario_Almacen.py#L58) | Toma esta rama si `archivo is None` se cumple. |
| [59](02_Inventario_Almacen.py#L59) | Muestra sin cambiar de línea `"No se pudo guardar el inventario.\n"`. |
| [60](02_Inventario_Almacen.py#L60) | Termina aquí la función. |
| [61](02_Inventario_Almacen.py#L61) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [62](02_Inventario_Almacen.py#L62) | Ejecuta `archivo.write(f"{productos[i].codigo}\n{productos[i].nombre}\n{productos[i].precio:.6g} {productos[i].stock}\n")` con los valores disponibles en este punto. |
| [63](02_Inventario_Almacen.py#L63) | Toma esta rama si `archivo is not None` se cumple. |
| [64](02_Inventario_Almacen.py#L64) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="02-inventario-almacen-l66"></a>

| Línea | Qué hace |
|---:|---|
| [66](02_Inventario_Almacen.py#L66) | Define `listar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [67](02_Inventario_Almacen.py#L67) | Muestra sin cambiar de línea `f"{"Codigo":<9}{"Producto":<25}{"Precio":<12}Stock\n"`. |
| [68](02_Inventario_Almacen.py#L68) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [69](02_Inventario_Almacen.py#L69) | Imprime `f"{productos[i].codigo:<9}{productos[i].nombre:<25}{productos[i].precio:<12.2f}{productos[i].stock}"`. |

<a id="02-inventario-almacen-l71"></a>

| Línea | Qué hace |
|---:|---|
| [71](02_Inventario_Almacen.py#L71) | Define `agregar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [72](02_Inventario_Almacen.py#L72) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [73](02_Inventario_Almacen.py#L73) | Toma esta rama si `cantidad >= MAX` se cumple. |
| [74](02_Inventario_Almacen.py#L74) | Muestra sin cambiar de línea `"Inventario lleno.\n"`. |
| [75](02_Inventario_Almacen.py#L75) | Termina aquí la función. |
| [76](02_Inventario_Almacen.py#L76) | Guarda `Producto()` en `p`. |
| [77](02_Inventario_Almacen.py#L77) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [78](02_Inventario_Almacen.py#L78) | Muestra sin cambiar de línea `"Codigo: "`. |
| [79](02_Inventario_Almacen.py#L79) | Lee una línea completa para `p.codigo`. |
| [80](02_Inventario_Almacen.py#L80) | Toma esta rama si `p.codigo == "") or (posicion(p.codigo) != -1` se cumple. |
| [81](02_Inventario_Almacen.py#L81) | Muestra sin cambiar de línea `"Codigo vacio o repetido.\n"`. |
| [82](02_Inventario_Almacen.py#L82) | Termina aquí la función. |
| [83](02_Inventario_Almacen.py#L83) | Muestra sin cambiar de línea `"Nombre: "`. |
| [84](02_Inventario_Almacen.py#L84) | Lee una línea completa para `p.nombre`. |
| [85](02_Inventario_Almacen.py#L85) | Muestra sin cambiar de línea `"Precio: "`. |
| [86](02_Inventario_Almacen.py#L86) | Lee el siguiente dato y lo convierte a número para `p.precio`. |
| [87](02_Inventario_Almacen.py#L87) | Muestra sin cambiar de línea `"Existencia inicial: "`. |
| [88](02_Inventario_Almacen.py#L88) | Lee el siguiente dato y lo convierte a número para `p.stock`. |
| [89](02_Inventario_Almacen.py#L89) | Toma esta rama si `(p.precio <= 0) or (p.stock < 0)) or (p.nombre == ""` se cumple. |
| [90](02_Inventario_Almacen.py#L90) | Muestra sin cambiar de línea `"Datos invalidos.\n"`. |
| [91](02_Inventario_Almacen.py#L91) | Termina aquí la función. |
| [92](02_Inventario_Almacen.py#L92) | Guarda `p` en `productos[cantidad]`. |
| [93](02_Inventario_Almacen.py#L93) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [94](02_Inventario_Almacen.py#L94) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [95](02_Inventario_Almacen.py#L95) | Muestra sin cambiar de línea `"Producto agregado.\n"`. |

<a id="02-inventario-almacen-l97"></a>

| Línea | Qué hace |
|---:|---|
| [97](02_Inventario_Almacen.py#L97) | Define `movimiento` con los parámetros `tipo`. El cuerpo se ejecuta al invocarla. |
| [98](02_Inventario_Almacen.py#L98) | Guarda `""` en `codigo`. |
| [99](02_Inventario_Almacen.py#L99) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [100](02_Inventario_Almacen.py#L100) | Muestra sin cambiar de línea `"Codigo del producto: "`. |
| [101](02_Inventario_Almacen.py#L101) | Lee una línea completa para `codigo`. |
| [102](02_Inventario_Almacen.py#L102) | Guarda `posicion(codigo)` en `i`. |
| [103](02_Inventario_Almacen.py#L103) | Toma esta rama si `i == -1` se cumple. |
| [104](02_Inventario_Almacen.py#L104) | Muestra sin cambiar de línea `"Producto inexistente.\n"`. |
| [105](02_Inventario_Almacen.py#L105) | Termina aquí la función. |
| [106](02_Inventario_Almacen.py#L106) | Toma esta rama si `tipo == 3` se cumple. |
| [107](02_Inventario_Almacen.py#L107) | Guarda `0.0` en `nuevo`. |
| [108](02_Inventario_Almacen.py#L108) | Muestra sin cambiar de línea `"Nuevo precio: "`. |
| [109](02_Inventario_Almacen.py#L109) | Lee el siguiente dato y lo convierte a número para `nuevo`. |
| [110](02_Inventario_Almacen.py#L110) | Toma esta rama si `nuevo <= 0` se cumple. |
| [111](02_Inventario_Almacen.py#L111) | Muestra sin cambiar de línea `"Precio invalido.\n"`. |
| [112](02_Inventario_Almacen.py#L112) | Termina aquí la función. |
| [113](02_Inventario_Almacen.py#L113) | Guarda `nuevo` en `productos[i].precio`. |
| [114](02_Inventario_Almacen.py#L114) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [115](02_Inventario_Almacen.py#L115) | Guarda `0` en `unidades`. |
| [116](02_Inventario_Almacen.py#L116) | Muestra sin cambiar de línea `"Cantidad de unidades: "`. |
| [117](02_Inventario_Almacen.py#L117) | Lee el siguiente dato y lo convierte a número para `unidades`. |
| [118](02_Inventario_Almacen.py#L118) | Toma esta rama si `unidades <= 0` se cumple. |
| [119](02_Inventario_Almacen.py#L119) | Muestra sin cambiar de línea `"Cantidad invalida.\n"`. |
| [120](02_Inventario_Almacen.py#L120) | Termina aquí la función. |
| [121](02_Inventario_Almacen.py#L121) | Toma esta rama si `tipo == 1` se cumple. |
| [122](02_Inventario_Almacen.py#L122) | Añade al valor anterior de `productos[i].stock` la expresión `unidades`. |
| [123](02_Inventario_Almacen.py#L123) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [124](02_Inventario_Almacen.py#L124) | Toma esta rama si `unidades > productos[i].stock` se cumple. |
| [125](02_Inventario_Almacen.py#L125) | Muestra sin cambiar de línea `"No hay suficientes unidades.\n"`. |
| [126](02_Inventario_Almacen.py#L126) | Termina aquí la función. |
| [127](02_Inventario_Almacen.py#L127) | Resta del valor anterior de `productos[i].stock` la expresión `unidades`. |
| [128](02_Inventario_Almacen.py#L128) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [129](02_Inventario_Almacen.py#L129) | Muestra sin cambiar de línea `"Inventario actualizado.\n"`. |

<a id="02-inventario-almacen-l131"></a>

| Línea | Qué hace |
|---:|---|
| [131](02_Inventario_Almacen.py#L131) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [132](02_Inventario_Almacen.py#L132) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [133](02_Inventario_Almacen.py#L133) | Guarda `0` en `opcion`. |
| [134](02_Inventario_Almacen.py#L134) | Repite el bloque mientras `True` se cumple. |
| [135](02_Inventario_Almacen.py#L135) | Muestra sin cambiar de línea `"\n=== ALMACEN ===\n1. Ver articulos\n2. Nuevo articulo\n3. Reponer unidades\n4. Despachar unidades\n5. C…`. |
| [136](02_Inventario_Almacen.py#L136) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [137](02_Inventario_Almacen.py#L137) | Toma esta rama si `opcion == 1` se cumple. |
| [138](02_Inventario_Almacen.py#L138) | Ejecuta `listar()` con los valores disponibles en este punto. |
| [139](02_Inventario_Almacen.py#L139) | Toma esta rama si `opcion == 2` se cumple. |
| [140](02_Inventario_Almacen.py#L140) | Ejecuta `agregar()` con los valores disponibles en este punto. |
| [141](02_Inventario_Almacen.py#L141) | Toma esta rama si `opcion == 3` se cumple. |
| [142](02_Inventario_Almacen.py#L142) | Ejecuta `movimiento(1)` con los valores disponibles en este punto. |
| [143](02_Inventario_Almacen.py#L143) | Toma esta rama si `opcion == 4` se cumple. |
| [144](02_Inventario_Almacen.py#L144) | Ejecuta `movimiento(2)` con los valores disponibles en este punto. |
| [145](02_Inventario_Almacen.py#L145) | Toma esta rama si `opcion == 5` se cumple. |
| [146](02_Inventario_Almacen.py#L146) | Ejecuta `movimiento(3)` con los valores disponibles en este punto. |
| [147](02_Inventario_Almacen.py#L147) | Toma esta rama si `opcion == 0` se cumple. |
| [148](02_Inventario_Almacen.py#L148) | El bloque no necesita otra operación. |
| [149](02_Inventario_Almacen.py#L149) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [150](02_Inventario_Almacen.py#L150) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [151](02_Inventario_Almacen.py#L151) | Toma esta rama si `opcion == 0` se cumple. |
| [152](02_Inventario_Almacen.py#L152) | Sale del ciclo o de la alternativa actual. |
| [153](02_Inventario_Almacen.py#L153) | Termina aquí la función y devuelve `0`. |
| [156](02_Inventario_Almacen.py#L156) | Guarda `""` en `pendiente`. |

Líneas [158–164](02_Inventario_Almacen.py#L158): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [165–172](02_Inventario_Almacen.py#L165): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [173–182](02_Inventario_Almacen.py#L173): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="02-inventario-almacen-l183"></a>

| Línea | Qué hace |
|---:|---|
| [183](02_Inventario_Almacen.py#L183) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [184](02_Inventario_Almacen.py#L184) | Guarda `leer_caracter()` en `inicial`. |
| [185](02_Inventario_Almacen.py#L185) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [186](02_Inventario_Almacen.py#L186) | Termina aquí la función y devuelve `""`. |
| [187](02_Inventario_Almacen.py#L187) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="02-inventario-almacen-l189"></a>

| Línea | Qué hace |
|---:|---|
| [189](02_Inventario_Almacen.py#L189) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [190](02_Inventario_Almacen.py#L190) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="02-inventario-almacen-l192"></a>

| Línea | Qué hace |
|---:|---|
| [192](02_Inventario_Almacen.py#L192) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [193](02_Inventario_Almacen.py#L193) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [194](02_Inventario_Almacen.py#L194) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [196–210](02_Inventario_Almacen.py#L196): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="02-inventario-almacen-l211"></a>

| Línea | Qué hace |
|---:|---|
| [211](02_Inventario_Almacen.py#L211) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [212](02_Inventario_Almacen.py#L212) | Intenta la operación que puede fallar. |
| [213](02_Inventario_Almacen.py#L213) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [214](02_Inventario_Almacen.py#L214) | Define qué ocurre en la ruta `except OSError`. |
| [215](02_Inventario_Almacen.py#L215) | Termina aquí la función y devuelve `None`. |

<a id="02-inventario-almacen-l217"></a>

| Línea | Qué hace |
|---:|---|
| [217](02_Inventario_Almacen.py#L217) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [218](02_Inventario_Almacen.py#L218) | Intenta la operación que puede fallar. |
| [219](02_Inventario_Almacen.py#L219) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [220](02_Inventario_Almacen.py#L220) | Define qué ocurre en la ruta `except OSError`. |
| [221](02_Inventario_Almacen.py#L221) | Termina aquí la función y devuelve `None`. |

<a id="02-inventario-almacen-l223"></a>

| Línea | Qué hace |
|---:|---|
| [223](02_Inventario_Almacen.py#L223) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [224](02_Inventario_Almacen.py#L224) | Ejecuta el programa principal y entrega su código de salida al sistema. |
