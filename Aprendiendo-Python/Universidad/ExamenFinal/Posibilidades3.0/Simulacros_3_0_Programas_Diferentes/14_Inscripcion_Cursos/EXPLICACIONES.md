# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [14_Inscripcion_Cursos.py](14_Inscripcion_Cursos.py)

SIMULACRO 14 - SISTEMA DE INSCRIPCION A CURSOS Cursos con cupos limitados, inscribir estudiantes y consultar inscritos. Practica: arreglos de struct, funciones, switch, ciclos y archivos.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/14_Inscripcion_Cursos/14_Inscripcion_Cursos.cpp).

**Prueba:** comparación con C++. Entrada: `2 ↵ A1 ↵ Ana Ruiz ↵ 1 0`.

<a id="14-inscripcion-cursos-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](14_Inscripcion_Cursos.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](14_Inscripcion_Cursos.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](14_Inscripcion_Cursos.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="14-inscripcion-cursos-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](14_Inscripcion_Cursos.py#L6) | Define `class Curso`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](14_Inscripcion_Cursos.py#L7) | Guarda `""` en `str`. |
| [8](14_Inscripcion_Cursos.py#L8) | Guarda `0` en `int`. |
| [9](14_Inscripcion_Cursos.py#L9) | Guarda `0` en `int`. |
| [11](14_Inscripcion_Cursos.py#L11) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="14-inscripcion-cursos-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](14_Inscripcion_Cursos.py#L12) | Define `class Inscripcion`: agrupa los datos o comportamientos que se usarán juntos. |
| [13](14_Inscripcion_Cursos.py#L13) | Guarda `""` en `str`. |
| [14](14_Inscripcion_Cursos.py#L14) | Guarda `""` en `str`. |
| [15](14_Inscripcion_Cursos.py#L15) | Guarda `0` en `int`. |
| [17](14_Inscripcion_Cursos.py#L17) | Guarda `4` en `CURSOS`. |
| [18](14_Inscripcion_Cursos.py#L18) | Guarda `60` en `MAX_INSCRITOS`. |
| [19](14_Inscripcion_Cursos.py#L19) | Guarda `[Curso() for _ in range(CURSOS)]` en `cursos`. |
| [20](14_Inscripcion_Cursos.py#L20) | Guarda `[Inscripcion() for _ in range(MAX_INSCRITOS)]` en `registro`. |
| [21](14_Inscripcion_Cursos.py#L21) | Guarda `0` en `cantidad`. |

<a id="14-inscripcion-cursos-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](14_Inscripcion_Cursos.py#L23) | Define `iniciar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [24](14_Inscripcion_Cursos.py#L24) | Guarda `"Programacion I"` en `cursos[0].nombre`. |
| [25](14_Inscripcion_Cursos.py#L25) | Guarda `3` en `cursos[0].cupo`. |
| [26](14_Inscripcion_Cursos.py#L26) | Guarda `0` en `cursos[0].inscritos`. |
| [27](14_Inscripcion_Cursos.py#L27) | Guarda `"Matematica I"` en `cursos[1].nombre`. |
| [28](14_Inscripcion_Cursos.py#L28) | Guarda `4` en `cursos[1].cupo`. |
| [29](14_Inscripcion_Cursos.py#L29) | Guarda `0` en `cursos[1].inscritos`. |
| [30](14_Inscripcion_Cursos.py#L30) | Guarda `"Fisica I"` en `cursos[2].nombre`. |
| [31](14_Inscripcion_Cursos.py#L31) | Guarda `3` en `cursos[2].cupo`. |
| [32](14_Inscripcion_Cursos.py#L32) | Guarda `0` en `cursos[2].inscritos`. |
| [33](14_Inscripcion_Cursos.py#L33) | Guarda `"Ingles I"` en `cursos[3].nombre`. |
| [34](14_Inscripcion_Cursos.py#L34) | Guarda `4` en `cursos[3].cupo`. |
| [35](14_Inscripcion_Cursos.py#L35) | Guarda `0` en `cursos[3].inscritos`. |

<a id="14-inscripcion-cursos-l37"></a>

| Línea | Qué hace |
|---:|---|
| [37](14_Inscripcion_Cursos.py#L37) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [38](14_Inscripcion_Cursos.py#L38) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [39](14_Inscripcion_Cursos.py#L39) | Guarda `abrir_r("inscripciones.txt")` en `archivo`. |
| [40](14_Inscripcion_Cursos.py#L40) | Toma esta rama si `archivo is None` se cumple. |
| [41](14_Inscripcion_Cursos.py#L41) | Termina aquí la función. |
| [42](14_Inscripcion_Cursos.py#L42) | Guarda `Inscripcion()` en `r`. |
| [43](14_Inscripcion_Cursos.py#L43) | Repite el bloque mientras `True` se cumple. |
| [44](14_Inscripcion_Cursos.py#L44) | Guarda `cantidad < MAX_INSCRITOS` en `condicion2`. |
| [45](14_Inscripcion_Cursos.py#L45) | Toma esta rama si `condicion2` se cumple. |
| [46](14_Inscripcion_Cursos.py#L46) | Lee una línea completa para `lineaLeida1`. |
| [47](14_Inscripcion_Cursos.py#L47) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [48](14_Inscripcion_Cursos.py#L48) | Guarda `lineaLeida1` en `r.matricula`. |
| [49](14_Inscripcion_Cursos.py#L49) | Guarda `lineaLeida1 is not None` en `condicion2`. |
| [50](14_Inscripcion_Cursos.py#L50) | Toma esta rama si `not condicion2` se cumple. |
| [51](14_Inscripcion_Cursos.py#L51) | Sale del ciclo o de la alternativa actual. |
| [52](14_Inscripcion_Cursos.py#L52) | Toma esta rama si `r.matricula == ""` se cumple. |
| [53](14_Inscripcion_Cursos.py#L53) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [54](14_Inscripcion_Cursos.py#L54) | Lee una línea completa para `lineaLeida3`. |
| [55](14_Inscripcion_Cursos.py#L55) | Toma esta rama si `lineaLeida3 is not None` se cumple. |
| [56](14_Inscripcion_Cursos.py#L56) | Guarda `lineaLeida3` en `r.estudiante`. |
| [57](14_Inscripcion_Cursos.py#L57) | Toma esta rama si `lineaLeida3 is None` se cumple. |
| [58](14_Inscripcion_Cursos.py#L58) | Sale del ciclo o de la alternativa actual. |
| [59](14_Inscripcion_Cursos.py#L59) | Guarda `True` en `datoValido4`. |
| [60](14_Inscripcion_Cursos.py#L60) | Intenta la operación que puede fallar. |
| [61](14_Inscripcion_Cursos.py#L61) | Guarda `int(palabra_archivo(archivo))` en `r.curso`. |
| [62](14_Inscripcion_Cursos.py#L62) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [63](14_Inscripcion_Cursos.py#L63) | Guarda `False` en `datoValido4`. |
| [64](14_Inscripcion_Cursos.py#L64) | Toma esta rama si `not datoValido4` se cumple. |
| [65](14_Inscripcion_Cursos.py#L65) | Sale del ciclo o de la alternativa actual. |
| [66](14_Inscripcion_Cursos.py#L66) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [67](14_Inscripcion_Cursos.py#L67) | Toma esta rama si `(r.curso < 0) or (r.curso >= CURSOS)) or (cursos[r.curso].inscritos >= cursos[r.curso].cupo` se cumple. |
| [68](14_Inscripcion_Cursos.py#L68) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [69](14_Inscripcion_Cursos.py#L69) | Guarda `r` en `registro[cantidad]`. |
| [70](14_Inscripcion_Cursos.py#L70) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [71](14_Inscripcion_Cursos.py#L71) | Añade al valor anterior de `cursos[r.curso].inscritos` la expresión `1`. |
| [72](14_Inscripcion_Cursos.py#L72) | Toma esta rama si `archivo is not None` se cumple. |
| [73](14_Inscripcion_Cursos.py#L73) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="14-inscripcion-cursos-l75"></a>

| Línea | Qué hace |
|---:|---|
| [75](14_Inscripcion_Cursos.py#L75) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [76](14_Inscripcion_Cursos.py#L76) | Guarda `abrir_w("inscripciones.txt")` en `archivo`. |
| [77](14_Inscripcion_Cursos.py#L77) | Toma esta rama si `archivo is None` se cumple. |
| [78](14_Inscripcion_Cursos.py#L78) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [79](14_Inscripcion_Cursos.py#L79) | Termina aquí la función. |
| [80](14_Inscripcion_Cursos.py#L80) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [81](14_Inscripcion_Cursos.py#L81) | Ejecuta `archivo.write(f"{registro[i].matricula}\n{registro[i].estudiante}\n{registro[i].curso}\n")` con los valores disponibles en este punto. |
| [82](14_Inscripcion_Cursos.py#L82) | Toma esta rama si `archivo is not None` se cumple. |
| [83](14_Inscripcion_Cursos.py#L83) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="14-inscripcion-cursos-l85"></a>

| Línea | Qué hace |
|---:|---|
| [85](14_Inscripcion_Cursos.py#L85) | Define `mostrarCursos` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [86](14_Inscripcion_Cursos.py#L86) | Recorre `i in range(0, CURSOS)`; el límite final de `range` queda fuera del recorrido. |
| [87](14_Inscripcion_Cursos.py#L87) | Imprime `f"{i + 1}. {cursos[i].nombre} \| Disponibles: {cursos[i].cupo - cursos[i].inscritos}"`. |

<a id="14-inscripcion-cursos-l89"></a>

| Línea | Qué hace |
|---:|---|
| [89](14_Inscripcion_Cursos.py#L89) | Define `inscribir` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [90](14_Inscripcion_Cursos.py#L90) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [91](14_Inscripcion_Cursos.py#L91) | Toma esta rama si `cantidad >= MAX_INSCRITOS` se cumple. |
| [92](14_Inscripcion_Cursos.py#L92) | Muestra sin cambiar de línea `"Limite general alcanzado.\n"`. |
| [93](14_Inscripcion_Cursos.py#L93) | Termina aquí la función. |
| [94](14_Inscripcion_Cursos.py#L94) | Guarda `Inscripcion()` en `r`. |
| [95](14_Inscripcion_Cursos.py#L95) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [96](14_Inscripcion_Cursos.py#L96) | Muestra sin cambiar de línea `"Matricula: "`. |
| [97](14_Inscripcion_Cursos.py#L97) | Lee una línea completa para `r.matricula`. |
| [98](14_Inscripcion_Cursos.py#L98) | Muestra sin cambiar de línea `"Nombre: "`. |
| [99](14_Inscripcion_Cursos.py#L99) | Lee una línea completa para `r.estudiante`. |
| [100](14_Inscripcion_Cursos.py#L100) | Ejecuta `mostrarCursos()` con los valores disponibles en este punto. |
| [101](14_Inscripcion_Cursos.py#L101) | Muestra sin cambiar de línea `"Numero de curso: "`. |
| [102](14_Inscripcion_Cursos.py#L102) | Lee el siguiente dato y lo convierte a número para `r.curso`. |
| [103](14_Inscripcion_Cursos.py#L103) | Resta del valor anterior de `r.curso` la expresión `1`. |
| [104](14_Inscripcion_Cursos.py#L104) | Toma esta rama si `((r.matricula == "") or (r.estudiante == "")) or (r.curso < 0)) or (r.curso >= CURSOS` se cumple. |
| [105](14_Inscripcion_Cursos.py#L105) | Muestra sin cambiar de línea `"Datos invalidos.\n"`. |
| [106](14_Inscripcion_Cursos.py#L106) | Termina aquí la función. |
| [107](14_Inscripcion_Cursos.py#L107) | Toma esta rama si `cursos[r.curso].inscritos >= cursos[r.curso].cupo` se cumple. |
| [108](14_Inscripcion_Cursos.py#L108) | Muestra sin cambiar de línea `"Curso lleno.\n"`. |
| [109](14_Inscripcion_Cursos.py#L109) | Termina aquí la función. |
| [110](14_Inscripcion_Cursos.py#L110) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [111](14_Inscripcion_Cursos.py#L111) | Toma esta rama si `registro[i].matricula == r.matricula) and (registro[i].curso == r.curso` se cumple. |
| [112](14_Inscripcion_Cursos.py#L112) | Muestra sin cambiar de línea `"Ya inscrito en este curso.\n"`. |
| [113](14_Inscripcion_Cursos.py#L113) | Termina aquí la función. |
| [114](14_Inscripcion_Cursos.py#L114) | Guarda `r` en `registro[cantidad]`. |
| [115](14_Inscripcion_Cursos.py#L115) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [116](14_Inscripcion_Cursos.py#L116) | Añade al valor anterior de `cursos[r.curso].inscritos` la expresión `1`. |
| [117](14_Inscripcion_Cursos.py#L117) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [118](14_Inscripcion_Cursos.py#L118) | Muestra sin cambiar de línea `"Inscripcion completada.\n"`. |

<a id="14-inscripcion-cursos-l120"></a>

| Línea | Qué hace |
|---:|---|
| [120](14_Inscripcion_Cursos.py#L120) | Define `consultar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [121](14_Inscripcion_Cursos.py#L121) | Guarda `""` en `matricula`. |
| [122](14_Inscripcion_Cursos.py#L122) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [123](14_Inscripcion_Cursos.py#L123) | Muestra sin cambiar de línea `"Matricula a consultar: "`. |
| [124](14_Inscripcion_Cursos.py#L124) | Lee una línea completa para `matricula`. |
| [125](14_Inscripcion_Cursos.py#L125) | Guarda `False` en `existe`. |
| [126](14_Inscripcion_Cursos.py#L126) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [127](14_Inscripcion_Cursos.py#L127) | Toma esta rama si `registro[i].matricula == matricula` se cumple. |
| [128](14_Inscripcion_Cursos.py#L128) | Imprime `f"{registro[i].estudiante} \| {cursos[registro[i].curso].nombre}"`. |
| [129](14_Inscripcion_Cursos.py#L129) | Guarda `True` en `existe`. |
| [130](14_Inscripcion_Cursos.py#L130) | Toma esta rama si `not existe` se cumple. |
| [131](14_Inscripcion_Cursos.py#L131) | Muestra sin cambiar de línea `"Sin inscripciones.\n"`. |

<a id="14-inscripcion-cursos-l133"></a>

| Línea | Qué hace |
|---:|---|
| [133](14_Inscripcion_Cursos.py#L133) | Define `retirar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [134](14_Inscripcion_Cursos.py#L134) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [135](14_Inscripcion_Cursos.py#L135) | Guarda `""` en `matricula`. |
| [136](14_Inscripcion_Cursos.py#L136) | Guarda `0` en `curso`. |
| [137](14_Inscripcion_Cursos.py#L137) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [138](14_Inscripcion_Cursos.py#L138) | Muestra sin cambiar de línea `"Matricula: "`. |
| [139](14_Inscripcion_Cursos.py#L139) | Lee una línea completa para `matricula`. |
| [140](14_Inscripcion_Cursos.py#L140) | Ejecuta `mostrarCursos()` con los valores disponibles en este punto. |
| [141](14_Inscripcion_Cursos.py#L141) | Muestra sin cambiar de línea `"Numero de curso a retirar: "`. |
| [142](14_Inscripcion_Cursos.py#L142) | Lee el siguiente dato y lo convierte a número para `curso`. |
| [143](14_Inscripcion_Cursos.py#L143) | Resta del valor anterior de `curso` la expresión `1`. |
| [144](14_Inscripcion_Cursos.py#L144) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [145](14_Inscripcion_Cursos.py#L145) | Toma esta rama si `registro[i].matricula == matricula) and (registro[i].curso == curso` se cumple. |
| [146](14_Inscripcion_Cursos.py#L146) | Resta del valor anterior de `cursos[curso].inscritos` la expresión `1`. |
| [147](14_Inscripcion_Cursos.py#L147) | Recorre `j in range(i, cantidad - 1)`; el límite final de `range` queda fuera del recorrido. |
| [148](14_Inscripcion_Cursos.py#L148) | Guarda `registro[j + 1]` en `registro[j]`. |
| [149](14_Inscripcion_Cursos.py#L149) | Resta del valor anterior de `cantidad` la expresión `1`. |
| [150](14_Inscripcion_Cursos.py#L150) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [151](14_Inscripcion_Cursos.py#L151) | Muestra sin cambiar de línea `"Curso retirado.\n"`. |
| [152](14_Inscripcion_Cursos.py#L152) | Termina aquí la función. |
| [153](14_Inscripcion_Cursos.py#L153) | Muestra sin cambiar de línea `"Inscripcion no encontrada.\n"`. |

<a id="14-inscripcion-cursos-l155"></a>

| Línea | Qué hace |
|---:|---|
| [155](14_Inscripcion_Cursos.py#L155) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [156](14_Inscripcion_Cursos.py#L156) | Ejecuta `iniciar()` con los valores disponibles en este punto. |
| [157](14_Inscripcion_Cursos.py#L157) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [158](14_Inscripcion_Cursos.py#L158) | Guarda `0` en `opcion`. |
| [159](14_Inscripcion_Cursos.py#L159) | Repite el bloque mientras `True` se cumple. |
| [160](14_Inscripcion_Cursos.py#L160) | Muestra sin cambiar de línea `"\n=== INSCRIPCIONES ===\n1. Ver cursos\n2. Inscribir\n3. Consultar estudiante\n4. Retirar curso\n0. Sali…`. |
| [161](14_Inscripcion_Cursos.py#L161) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [162](14_Inscripcion_Cursos.py#L162) | Toma esta rama si `opcion == 1` se cumple. |
| [163](14_Inscripcion_Cursos.py#L163) | Ejecuta `mostrarCursos()` con los valores disponibles en este punto. |
| [164](14_Inscripcion_Cursos.py#L164) | Toma esta rama si `opcion == 2` se cumple. |
| [165](14_Inscripcion_Cursos.py#L165) | Ejecuta `inscribir()` con los valores disponibles en este punto. |
| [166](14_Inscripcion_Cursos.py#L166) | Toma esta rama si `opcion == 3` se cumple. |
| [167](14_Inscripcion_Cursos.py#L167) | Ejecuta `consultar()` con los valores disponibles en este punto. |
| [168](14_Inscripcion_Cursos.py#L168) | Toma esta rama si `opcion == 4` se cumple. |
| [169](14_Inscripcion_Cursos.py#L169) | Ejecuta `retirar()` con los valores disponibles en este punto. |
| [170](14_Inscripcion_Cursos.py#L170) | Toma esta rama si `opcion == 0` se cumple. |
| [171](14_Inscripcion_Cursos.py#L171) | El bloque no necesita otra operación. |
| [172](14_Inscripcion_Cursos.py#L172) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [173](14_Inscripcion_Cursos.py#L173) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [174](14_Inscripcion_Cursos.py#L174) | Toma esta rama si `opcion == 0` se cumple. |
| [175](14_Inscripcion_Cursos.py#L175) | Sale del ciclo o de la alternativa actual. |
| [176](14_Inscripcion_Cursos.py#L176) | Termina aquí la función y devuelve `0`. |
| [179](14_Inscripcion_Cursos.py#L179) | Guarda `""` en `pendiente`. |

Líneas [181–187](14_Inscripcion_Cursos.py#L181): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [188–195](14_Inscripcion_Cursos.py#L188): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [196–205](14_Inscripcion_Cursos.py#L196): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="14-inscripcion-cursos-l206"></a>

| Línea | Qué hace |
|---:|---|
| [206](14_Inscripcion_Cursos.py#L206) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [207](14_Inscripcion_Cursos.py#L207) | Guarda `leer_caracter()` en `inicial`. |
| [208](14_Inscripcion_Cursos.py#L208) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [209](14_Inscripcion_Cursos.py#L209) | Termina aquí la función y devuelve `""`. |
| [210](14_Inscripcion_Cursos.py#L210) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="14-inscripcion-cursos-l212"></a>

| Línea | Qué hace |
|---:|---|
| [212](14_Inscripcion_Cursos.py#L212) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [213](14_Inscripcion_Cursos.py#L213) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="14-inscripcion-cursos-l215"></a>

| Línea | Qué hace |
|---:|---|
| [215](14_Inscripcion_Cursos.py#L215) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [216](14_Inscripcion_Cursos.py#L216) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [217](14_Inscripcion_Cursos.py#L217) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [219–233](14_Inscripcion_Cursos.py#L219): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="14-inscripcion-cursos-l234"></a>

| Línea | Qué hace |
|---:|---|
| [234](14_Inscripcion_Cursos.py#L234) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [235](14_Inscripcion_Cursos.py#L235) | Intenta la operación que puede fallar. |
| [236](14_Inscripcion_Cursos.py#L236) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [237](14_Inscripcion_Cursos.py#L237) | Define qué ocurre en la ruta `except OSError`. |
| [238](14_Inscripcion_Cursos.py#L238) | Termina aquí la función y devuelve `None`. |

<a id="14-inscripcion-cursos-l240"></a>

| Línea | Qué hace |
|---:|---|
| [240](14_Inscripcion_Cursos.py#L240) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [241](14_Inscripcion_Cursos.py#L241) | Intenta la operación que puede fallar. |
| [242](14_Inscripcion_Cursos.py#L242) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [243](14_Inscripcion_Cursos.py#L243) | Define qué ocurre en la ruta `except OSError`. |
| [244](14_Inscripcion_Cursos.py#L244) | Termina aquí la función y devuelve `None`. |

<a id="14-inscripcion-cursos-l246"></a>

| Línea | Qué hace |
|---:|---|
| [246](14_Inscripcion_Cursos.py#L246) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [247](14_Inscripcion_Cursos.py#L247) | Ejecuta el programa principal y entrega su código de salida al sistema. |
