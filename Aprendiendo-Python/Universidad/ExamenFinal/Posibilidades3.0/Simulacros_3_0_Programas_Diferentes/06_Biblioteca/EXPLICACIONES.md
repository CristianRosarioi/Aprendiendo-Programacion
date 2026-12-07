# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [06_Biblioteca.py](06_Biblioteca.py)

SIMULACRO 06 - PRESTAMOS DE BIBLIOTECA Registrar libros, prestar ejemplares, devolverlos y buscar titulos. Practica: struct, arrays, funciones, switch, getline, fstream.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/06_Biblioteca/06_Biblioteca.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ L1 ↵ Luna ↵ Sol Paz ↵ 2 3 ↵ L1 ↵ 0`.

<a id="06-biblioteca-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](06_Biblioteca.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](06_Biblioteca.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](06_Biblioteca.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="06-biblioteca-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](06_Biblioteca.py#L6) | Define `class Libro`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](06_Biblioteca.py#L7) | Guarda `""` en `str`. |
| [8](06_Biblioteca.py#L8) | Guarda `""` en `str`. |
| [9](06_Biblioteca.py#L9) | Guarda `""` en `str`. |
| [10](06_Biblioteca.py#L10) | Guarda `0` en `int`. |
| [11](06_Biblioteca.py#L11) | Guarda `0` en `int`. |
| [13](06_Biblioteca.py#L13) | Guarda `40` en `MAX`. |
| [14](06_Biblioteca.py#L14) | Guarda `[Libro() for _ in range(MAX)]` en `libros`. |
| [15](06_Biblioteca.py#L15) | Guarda `0` en `cantidad`. |

<a id="06-biblioteca-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](06_Biblioteca.py#L17) | Define `buscarCodigo` con los parámetros `codigo`. El cuerpo se ejecuta al invocarla. |
| [18](06_Biblioteca.py#L18) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [19](06_Biblioteca.py#L19) | Toma esta rama si `libros[i].codigo == codigo` se cumple. |
| [20](06_Biblioteca.py#L20) | Termina aquí la función y devuelve `i`. |
| [21](06_Biblioteca.py#L21) | Termina aquí la función y devuelve `-1`. |

<a id="06-biblioteca-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](06_Biblioteca.py#L23) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [24](06_Biblioteca.py#L24) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [25](06_Biblioteca.py#L25) | Guarda `abrir_r("biblioteca.txt")` en `archivo`. |
| [26](06_Biblioteca.py#L26) | Toma esta rama si `archivo is None` se cumple. |
| [27](06_Biblioteca.py#L27) | Termina aquí la función. |
| [28](06_Biblioteca.py#L28) | Repite el bloque mientras `True` se cumple. |
| [29](06_Biblioteca.py#L29) | Guarda `cantidad < MAX` en `condicion2`. |
| [30](06_Biblioteca.py#L30) | Toma esta rama si `condicion2` se cumple. |
| [31](06_Biblioteca.py#L31) | Lee una línea completa para `lineaLeida1`. |
| [32](06_Biblioteca.py#L32) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [33](06_Biblioteca.py#L33) | Guarda `lineaLeida1` en `libros[cantidad].codigo`. |
| [34](06_Biblioteca.py#L34) | Guarda `lineaLeida1 is not None` en `condicion2`. |
| [35](06_Biblioteca.py#L35) | Toma esta rama si `not condicion2` se cumple. |
| [36](06_Biblioteca.py#L36) | Sale del ciclo o de la alternativa actual. |
| [37](06_Biblioteca.py#L37) | Toma esta rama si `libros[cantidad].codigo == ""` se cumple. |
| [38](06_Biblioteca.py#L38) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [39](06_Biblioteca.py#L39) | Lee una línea completa para `lineaLeida3`. |
| [40](06_Biblioteca.py#L40) | Toma esta rama si `lineaLeida3 is not None` se cumple. |
| [41](06_Biblioteca.py#L41) | Guarda `lineaLeida3` en `libros[cantidad].titulo`. |
| [42](06_Biblioteca.py#L42) | Toma esta rama si `lineaLeida3 is None` se cumple. |
| [43](06_Biblioteca.py#L43) | Sale del ciclo o de la alternativa actual. |
| [44](06_Biblioteca.py#L44) | Lee una línea completa para `lineaLeida4`. |
| [45](06_Biblioteca.py#L45) | Toma esta rama si `lineaLeida4 is not None` se cumple. |
| [46](06_Biblioteca.py#L46) | Guarda `lineaLeida4` en `libros[cantidad].autor`. |
| [47](06_Biblioteca.py#L47) | Toma esta rama si `lineaLeida4 is None` se cumple. |
| [48](06_Biblioteca.py#L48) | Sale del ciclo o de la alternativa actual. |
| [49](06_Biblioteca.py#L49) | Guarda `True` en `datoValido5`. |
| [50](06_Biblioteca.py#L50) | Intenta la operación que puede fallar. |
| [51](06_Biblioteca.py#L51) | Guarda `int(palabra_archivo(archivo))` en `libros[cantidad].disponibles`. |
| [52](06_Biblioteca.py#L52) | Guarda `int(palabra_archivo(archivo))` en `libros[cantidad].prestados`. |
| [53](06_Biblioteca.py#L53) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [54](06_Biblioteca.py#L54) | Guarda `False` en `datoValido5`. |
| [55](06_Biblioteca.py#L55) | Toma esta rama si `not datoValido5` se cumple. |
| [56](06_Biblioteca.py#L56) | Sale del ciclo o de la alternativa actual. |
| [57](06_Biblioteca.py#L57) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [58](06_Biblioteca.py#L58) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [59](06_Biblioteca.py#L59) | Toma esta rama si `archivo is not None` se cumple. |
| [60](06_Biblioteca.py#L60) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="06-biblioteca-l62"></a>

| Línea | Qué hace |
|---:|---|
| [62](06_Biblioteca.py#L62) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [63](06_Biblioteca.py#L63) | Guarda `abrir_w("biblioteca.txt")` en `archivo`. |
| [64](06_Biblioteca.py#L64) | Toma esta rama si `archivo is None` se cumple. |
| [65](06_Biblioteca.py#L65) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [66](06_Biblioteca.py#L66) | Termina aquí la función. |
| [67](06_Biblioteca.py#L67) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [68](06_Biblioteca.py#L68) | Ejecuta `archivo.write(f"{libros[i].codigo}\n{libros[i].titulo}\n{libros[i].autor}\n{libros[i].disponibles} {libros[i].prestados}\n")` con los valores disponibles en este punto. |
| [69](06_Biblioteca.py#L69) | Toma esta rama si `archivo is not None` se cumple. |
| [70](06_Biblioteca.py#L70) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="06-biblioteca-l72"></a>

| Línea | Qué hace |
|---:|---|
| [72](06_Biblioteca.py#L72) | Define `listar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [73](06_Biblioteca.py#L73) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [74](06_Biblioteca.py#L74) | Imprime `f"{libros[i].codigo} \| {libros[i].titulo} \| {libros[i].autor} \| Libres: {libros[i].disponibles} \| Prestad…`. |
| [75](06_Biblioteca.py#L75) | Toma esta rama si `cantidad == 0` se cumple. |
| [76](06_Biblioteca.py#L76) | Muestra sin cambiar de línea `"No hay libros.\n"`. |

<a id="06-biblioteca-l78"></a>

| Línea | Qué hace |
|---:|---|
| [78](06_Biblioteca.py#L78) | Define `registrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [79](06_Biblioteca.py#L79) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [80](06_Biblioteca.py#L80) | Toma esta rama si `cantidad == MAX` se cumple. |
| [81](06_Biblioteca.py#L81) | Muestra sin cambiar de línea `"Catalogo lleno.\n"`. |
| [82](06_Biblioteca.py#L82) | Termina aquí la función. |
| [83](06_Biblioteca.py#L83) | Guarda `Libro()` en `libro`. |
| [84](06_Biblioteca.py#L84) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [85](06_Biblioteca.py#L85) | Muestra sin cambiar de línea `"Codigo: "`. |
| [86](06_Biblioteca.py#L86) | Lee una línea completa para `libro.codigo`. |
| [87](06_Biblioteca.py#L87) | Toma esta rama si `libro.codigo == "") or (buscarCodigo(libro.codigo) != -1` se cumple. |
| [88](06_Biblioteca.py#L88) | Muestra sin cambiar de línea `"Codigo invalido o repetido.\n"`. |
| [89](06_Biblioteca.py#L89) | Termina aquí la función. |
| [90](06_Biblioteca.py#L90) | Muestra sin cambiar de línea `"Titulo: "`. |
| [91](06_Biblioteca.py#L91) | Lee una línea completa para `libro.titulo`. |
| [92](06_Biblioteca.py#L92) | Muestra sin cambiar de línea `"Autor: "`. |
| [93](06_Biblioteca.py#L93) | Lee una línea completa para `libro.autor`. |
| [94](06_Biblioteca.py#L94) | Muestra sin cambiar de línea `"Ejemplares: "`. |
| [95](06_Biblioteca.py#L95) | Lee el siguiente dato y lo convierte a número para `libro.disponibles`. |
| [96](06_Biblioteca.py#L96) | Toma esta rama si `libro.titulo == "") or (libro.disponibles < 0` se cumple. |
| [97](06_Biblioteca.py#L97) | Muestra sin cambiar de línea `"Datos invalidos.\n"`. |
| [98](06_Biblioteca.py#L98) | Termina aquí la función. |
| [99](06_Biblioteca.py#L99) | Guarda `0` en `libro.prestados`. |
| [100](06_Biblioteca.py#L100) | Guarda `libro` en `libros[cantidad]`. |
| [101](06_Biblioteca.py#L101) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [102](06_Biblioteca.py#L102) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [103](06_Biblioteca.py#L103) | Muestra sin cambiar de línea `"Libro registrado.\n"`. |

<a id="06-biblioteca-l105"></a>

| Línea | Qué hace |
|---:|---|
| [105](06_Biblioteca.py#L105) | Define `movimiento` con los parámetros `prestar`. El cuerpo se ejecuta al invocarla. |
| [106](06_Biblioteca.py#L106) | Guarda `""` en `codigo`. |
| [107](06_Biblioteca.py#L107) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [108](06_Biblioteca.py#L108) | Muestra sin cambiar de línea `"Codigo: "`. |
| [109](06_Biblioteca.py#L109) | Lee una línea completa para `codigo`. |
| [110](06_Biblioteca.py#L110) | Guarda `buscarCodigo(codigo)` en `i`. |
| [111](06_Biblioteca.py#L111) | Toma esta rama si `i == -1` se cumple. |
| [112](06_Biblioteca.py#L112) | Muestra sin cambiar de línea `"Libro no encontrado.\n"`. |
| [113](06_Biblioteca.py#L113) | Termina aquí la función. |
| [114](06_Biblioteca.py#L114) | Toma esta rama si `prestar` se cumple. |
| [115](06_Biblioteca.py#L115) | Toma esta rama si `libros[i].disponibles == 0` se cumple. |
| [116](06_Biblioteca.py#L116) | Muestra sin cambiar de línea `"Sin ejemplares disponibles.\n"`. |
| [117](06_Biblioteca.py#L117) | Termina aquí la función. |
| [118](06_Biblioteca.py#L118) | Resta del valor anterior de `libros[i].disponibles` la expresión `1`. |
| [119](06_Biblioteca.py#L119) | Añade al valor anterior de `libros[i].prestados` la expresión `1`. |
| [120](06_Biblioteca.py#L120) | Muestra sin cambiar de línea `"Prestamo registrado.\n"`. |
| [121](06_Biblioteca.py#L121) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [122](06_Biblioteca.py#L122) | Toma esta rama si `libros[i].prestados == 0` se cumple. |
| [123](06_Biblioteca.py#L123) | Muestra sin cambiar de línea `"No hay prestamos pendientes.\n"`. |
| [124](06_Biblioteca.py#L124) | Termina aquí la función. |
| [125](06_Biblioteca.py#L125) | Resta del valor anterior de `libros[i].prestados` la expresión `1`. |
| [126](06_Biblioteca.py#L126) | Añade al valor anterior de `libros[i].disponibles` la expresión `1`. |
| [127](06_Biblioteca.py#L127) | Muestra sin cambiar de línea `"Devolucion registrada.\n"`. |
| [128](06_Biblioteca.py#L128) | Ejecuta `guardar()` con los valores disponibles en este punto. |

<a id="06-biblioteca-l130"></a>

| Línea | Qué hace |
|---:|---|
| [130](06_Biblioteca.py#L130) | Define `buscarTitulo` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [131](06_Biblioteca.py#L131) | Guarda `""` en `texto`. |
| [132](06_Biblioteca.py#L132) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [133](06_Biblioteca.py#L133) | Muestra sin cambiar de línea `"Parte del titulo: "`. |
| [134](06_Biblioteca.py#L134) | Lee una línea completa para `texto`. |
| [135](06_Biblioteca.py#L135) | Guarda `False` en `hay`. |
| [136](06_Biblioteca.py#L136) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [137](06_Biblioteca.py#L137) | Toma esta rama si `libros[i].titulo.find(texto) != -1` se cumple. |
| [138](06_Biblioteca.py#L138) | Muestra sin cambiar de línea `f"{libros[i].codigo} - {libros[i].titulo} ({libros[i].disponibles} libres)\n"`. |
| [139](06_Biblioteca.py#L139) | Guarda `True` en `hay`. |
| [140](06_Biblioteca.py#L140) | Toma esta rama si `not hay` se cumple. |
| [141](06_Biblioteca.py#L141) | Muestra sin cambiar de línea `"Sin resultados.\n"`. |

<a id="06-biblioteca-l143"></a>

| Línea | Qué hace |
|---:|---|
| [143](06_Biblioteca.py#L143) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [144](06_Biblioteca.py#L144) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [145](06_Biblioteca.py#L145) | Guarda `0` en `opcion`. |
| [146](06_Biblioteca.py#L146) | Repite el bloque mientras `True` se cumple. |
| [147](06_Biblioteca.py#L147) | Muestra sin cambiar de línea `"\n=== BIBLIOTECA ===\n1. Registrar libro\n2. Listar\n3. Prestar\n4. Devolver\n5. Buscar titulo\n0. Salir…`. |
| [148](06_Biblioteca.py#L148) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [149](06_Biblioteca.py#L149) | Toma esta rama si `opcion == 1` se cumple. |
| [150](06_Biblioteca.py#L150) | Ejecuta `registrar()` con los valores disponibles en este punto. |
| [151](06_Biblioteca.py#L151) | Toma esta rama si `opcion == 2` se cumple. |
| [152](06_Biblioteca.py#L152) | Ejecuta `listar()` con los valores disponibles en este punto. |
| [153](06_Biblioteca.py#L153) | Toma esta rama si `opcion == 3` se cumple. |
| [154](06_Biblioteca.py#L154) | Ejecuta `movimiento(True)` con los valores disponibles en este punto. |
| [155](06_Biblioteca.py#L155) | Toma esta rama si `opcion == 4` se cumple. |
| [156](06_Biblioteca.py#L156) | Ejecuta `movimiento(False)` con los valores disponibles en este punto. |
| [157](06_Biblioteca.py#L157) | Toma esta rama si `opcion == 5` se cumple. |
| [158](06_Biblioteca.py#L158) | Ejecuta `buscarTitulo()` con los valores disponibles en este punto. |
| [159](06_Biblioteca.py#L159) | Toma esta rama si `opcion == 0` se cumple. |
| [160](06_Biblioteca.py#L160) | El bloque no necesita otra operación. |
| [161](06_Biblioteca.py#L161) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [162](06_Biblioteca.py#L162) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [163](06_Biblioteca.py#L163) | Toma esta rama si `opcion == 0` se cumple. |
| [164](06_Biblioteca.py#L164) | Sale del ciclo o de la alternativa actual. |
| [165](06_Biblioteca.py#L165) | Termina aquí la función y devuelve `0`. |
| [168](06_Biblioteca.py#L168) | Guarda `""` en `pendiente`. |

Líneas [170–176](06_Biblioteca.py#L170): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [177–184](06_Biblioteca.py#L177): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [185–194](06_Biblioteca.py#L185): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="06-biblioteca-l195"></a>

| Línea | Qué hace |
|---:|---|
| [195](06_Biblioteca.py#L195) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [196](06_Biblioteca.py#L196) | Guarda `leer_caracter()` en `inicial`. |
| [197](06_Biblioteca.py#L197) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [198](06_Biblioteca.py#L198) | Termina aquí la función y devuelve `""`. |
| [199](06_Biblioteca.py#L199) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="06-biblioteca-l201"></a>

| Línea | Qué hace |
|---:|---|
| [201](06_Biblioteca.py#L201) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [202](06_Biblioteca.py#L202) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="06-biblioteca-l204"></a>

| Línea | Qué hace |
|---:|---|
| [204](06_Biblioteca.py#L204) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [205](06_Biblioteca.py#L205) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [206](06_Biblioteca.py#L206) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [208–222](06_Biblioteca.py#L208): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="06-biblioteca-l223"></a>

| Línea | Qué hace |
|---:|---|
| [223](06_Biblioteca.py#L223) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [224](06_Biblioteca.py#L224) | Intenta la operación que puede fallar. |
| [225](06_Biblioteca.py#L225) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [226](06_Biblioteca.py#L226) | Define qué ocurre en la ruta `except OSError`. |
| [227](06_Biblioteca.py#L227) | Termina aquí la función y devuelve `None`. |

<a id="06-biblioteca-l229"></a>

| Línea | Qué hace |
|---:|---|
| [229](06_Biblioteca.py#L229) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [230](06_Biblioteca.py#L230) | Intenta la operación que puede fallar. |
| [231](06_Biblioteca.py#L231) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [232](06_Biblioteca.py#L232) | Define qué ocurre en la ruta `except OSError`. |
| [233](06_Biblioteca.py#L233) | Termina aquí la función y devuelve `None`. |

<a id="06-biblioteca-l235"></a>

| Línea | Qué hace |
|---:|---|
| [235](06_Biblioteca.py#L235) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [236](06_Biblioteca.py#L236) | Ejecuta el programa principal y entrega su código de salida al sistema. |
