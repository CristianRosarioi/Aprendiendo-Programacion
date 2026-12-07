# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [01_Estudiantes_Notas.py](01_Estudiantes_Notas.py)

SIMULACRO 01 - SISTEMA DE ESTUDIANTES Y CALIFICACIONES Programa independiente: registrar, consultar, listar y calcular promedios. Practica: struct, arreglos, funciones, switch, ciclos y fstream.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/01_Estudiantes_Notas/01_Estudiantes_Notas.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ A1 ↵ Ana Ruiz ↵ 80 90 100 2 3 ↵ A1 ↵ 4 0`.

<a id="01-estudiantes-notas-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](01_Estudiantes_Notas.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](01_Estudiantes_Notas.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](01_Estudiantes_Notas.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="01-estudiantes-notas-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](01_Estudiantes_Notas.py#L6) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](01_Estudiantes_Notas.py#L7) | Guarda `""` en `str`. |
| [8](01_Estudiantes_Notas.py#L8) | Guarda `""` en `str`. |
| [9](01_Estudiantes_Notas.py#L9) | Guarda `0.0` en `float`. |
| [10](01_Estudiantes_Notas.py#L10) | Guarda `0.0` en `float`. |
| [11](01_Estudiantes_Notas.py#L11) | Guarda `0.0` en `float`. |
| [13](01_Estudiantes_Notas.py#L13) | Guarda `50` en `MAX`. |
| [14](01_Estudiantes_Notas.py#L14) | Guarda `[Estudiante() for _ in range(MAX)]` en `estudiantes`. |
| [15](01_Estudiantes_Notas.py#L15) | Guarda `0` en `cantidad`. |

<a id="01-estudiantes-notas-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](01_Estudiantes_Notas.py#L17) | Define `promedio` con los parámetros `e`. El cuerpo se ejecuta al invocarla. |
| [18](01_Estudiantes_Notas.py#L18) | Termina aquí la función y devuelve `(e.nota1 + e.nota2 + e.nota3) / 3.0`. |

<a id="01-estudiantes-notas-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](01_Estudiantes_Notas.py#L20) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [21](01_Estudiantes_Notas.py#L21) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [22](01_Estudiantes_Notas.py#L22) | Guarda `abrir_r("estudiantes.txt")` en `archivo`. |
| [23](01_Estudiantes_Notas.py#L23) | Toma esta rama si `archivo is None` se cumple. |
| [24](01_Estudiantes_Notas.py#L24) | Termina aquí la función. |
| [25](01_Estudiantes_Notas.py#L25) | Repite el bloque mientras `True` se cumple. |
| [26](01_Estudiantes_Notas.py#L26) | Guarda `cantidad < MAX` en `condicion2`. |
| [27](01_Estudiantes_Notas.py#L27) | Toma esta rama si `condicion2` se cumple. |
| [28](01_Estudiantes_Notas.py#L28) | Lee una línea completa para `lineaLeida1`. |
| [29](01_Estudiantes_Notas.py#L29) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [30](01_Estudiantes_Notas.py#L30) | Guarda `lineaLeida1` en `estudiantes[cantidad].matricula`. |
| [31](01_Estudiantes_Notas.py#L31) | Guarda `lineaLeida1 is not None` en `condicion2`. |
| [32](01_Estudiantes_Notas.py#L32) | Toma esta rama si `not condicion2` se cumple. |
| [33](01_Estudiantes_Notas.py#L33) | Sale del ciclo o de la alternativa actual. |
| [34](01_Estudiantes_Notas.py#L34) | Toma esta rama si `estudiantes[cantidad].matricula == ""` se cumple. |
| [35](01_Estudiantes_Notas.py#L35) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [36](01_Estudiantes_Notas.py#L36) | Lee una línea completa para `lineaLeida3`. |
| [37](01_Estudiantes_Notas.py#L37) | Toma esta rama si `lineaLeida3 is not None` se cumple. |
| [38](01_Estudiantes_Notas.py#L38) | Guarda `lineaLeida3` en `estudiantes[cantidad].nombre`. |
| [39](01_Estudiantes_Notas.py#L39) | Toma esta rama si `lineaLeida3 is None` se cumple. |
| [40](01_Estudiantes_Notas.py#L40) | Sale del ciclo o de la alternativa actual. |
| [41](01_Estudiantes_Notas.py#L41) | Guarda `True` en `datoValido4`. |
| [42](01_Estudiantes_Notas.py#L42) | Intenta la operación que puede fallar. |
| [43](01_Estudiantes_Notas.py#L43) | Guarda `float(palabra_archivo(archivo))` en `estudiantes[cantidad].nota1`. |
| [44](01_Estudiantes_Notas.py#L44) | Guarda `float(palabra_archivo(archivo))` en `estudiantes[cantidad].nota2`. |
| [45](01_Estudiantes_Notas.py#L45) | Guarda `float(palabra_archivo(archivo))` en `estudiantes[cantidad].nota3`. |
| [46](01_Estudiantes_Notas.py#L46) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [47](01_Estudiantes_Notas.py#L47) | Guarda `False` en `datoValido4`. |
| [48](01_Estudiantes_Notas.py#L48) | Toma esta rama si `not datoValido4` se cumple. |
| [49](01_Estudiantes_Notas.py#L49) | Sale del ciclo o de la alternativa actual. |
| [50](01_Estudiantes_Notas.py#L50) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [51](01_Estudiantes_Notas.py#L51) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [52](01_Estudiantes_Notas.py#L52) | Toma esta rama si `archivo is not None` se cumple. |
| [53](01_Estudiantes_Notas.py#L53) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="01-estudiantes-notas-l55"></a>

| Línea | Qué hace |
|---:|---|
| [55](01_Estudiantes_Notas.py#L55) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [56](01_Estudiantes_Notas.py#L56) | Guarda `abrir_w("estudiantes.txt")` en `archivo`. |
| [57](01_Estudiantes_Notas.py#L57) | Toma esta rama si `archivo is None` se cumple. |
| [58](01_Estudiantes_Notas.py#L58) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [59](01_Estudiantes_Notas.py#L59) | Termina aquí la función. |
| [60](01_Estudiantes_Notas.py#L60) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [61](01_Estudiantes_Notas.py#L61) | Ejecuta `archivo.write(f"{estudiantes[i].matricula}\n{estudiantes[i].nombre}\n")` con los valores disponibles en este punto. |
| [62](01_Estudiantes_Notas.py#L62) | Ejecuta `archivo.write(f"{estudiantes[i].nota1:.6g} {estudiantes[i].nota2:.6g} {estudiantes[i].nota3:.6g}\n")` con los valores disponibles en este punto. |
| [63](01_Estudiantes_Notas.py#L63) | Toma esta rama si `archivo is not None` se cumple. |
| [64](01_Estudiantes_Notas.py#L64) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="01-estudiantes-notas-l66"></a>

| Línea | Qué hace |
|---:|---|
| [66](01_Estudiantes_Notas.py#L66) | Define `registrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [67](01_Estudiantes_Notas.py#L67) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [68](01_Estudiantes_Notas.py#L68) | Toma esta rama si `cantidad == MAX` se cumple. |
| [69](01_Estudiantes_Notas.py#L69) | Muestra sin cambiar de línea `"No hay espacio para mas estudiantes.\n"`. |
| [70](01_Estudiantes_Notas.py#L70) | Termina aquí la función. |
| [71](01_Estudiantes_Notas.py#L71) | Guarda `Estudiante()` en `e`. |
| [72](01_Estudiantes_Notas.py#L72) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [73](01_Estudiantes_Notas.py#L73) | Muestra sin cambiar de línea `"Matricula: "`. |
| [74](01_Estudiantes_Notas.py#L74) | Lee una línea completa para `e.matricula`. |
| [75](01_Estudiantes_Notas.py#L75) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [76](01_Estudiantes_Notas.py#L76) | Toma esta rama si `estudiantes[i].matricula == e.matricula` se cumple. |
| [77](01_Estudiantes_Notas.py#L77) | Muestra sin cambiar de línea `"Matricula ya registrada.\n"`. |
| [78](01_Estudiantes_Notas.py#L78) | Termina aquí la función. |
| [79](01_Estudiantes_Notas.py#L79) | Muestra sin cambiar de línea `"Nombre completo: "`. |
| [80](01_Estudiantes_Notas.py#L80) | Lee una línea completa para `e.nombre`. |
| [81](01_Estudiantes_Notas.py#L81) | Muestra sin cambiar de línea `"Nota 1 (0-100): "`. |
| [82](01_Estudiantes_Notas.py#L82) | Lee el siguiente dato y lo convierte a número para `e.nota1`. |
| [83](01_Estudiantes_Notas.py#L83) | Muestra sin cambiar de línea `"Nota 2 (0-100): "`. |
| [84](01_Estudiantes_Notas.py#L84) | Lee el siguiente dato y lo convierte a número para `e.nota2`. |
| [85](01_Estudiantes_Notas.py#L85) | Muestra sin cambiar de línea `"Nota 3 (0-100): "`. |
| [86](01_Estudiantes_Notas.py#L86) | Lee el siguiente dato y lo convierte a número para `e.nota3`. |
| [87](01_Estudiantes_Notas.py#L87) | Toma esta rama si `((((e.nota1 < 0) or (e.nota1 > 100)) or (e.nota2 < 0)) or (e.nota2 > 100)) or (e.nota3 < 0)) or (e.nota3 > 100` se cumple. |
| [88](01_Estudiantes_Notas.py#L88) | Muestra sin cambiar de línea `"Notas fuera de rango.\n"`. |
| [89](01_Estudiantes_Notas.py#L89) | Termina aquí la función. |
| [90](01_Estudiantes_Notas.py#L90) | Guarda `e` en `estudiantes[cantidad]`. |
| [91](01_Estudiantes_Notas.py#L91) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [92](01_Estudiantes_Notas.py#L92) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [93](01_Estudiantes_Notas.py#L93) | Muestra sin cambiar de línea `"Estudiante registrado.\n"`. |

<a id="01-estudiantes-notas-l95"></a>

| Línea | Qué hace |
|---:|---|
| [95](01_Estudiantes_Notas.py#L95) | Define `mostrarUno` con los parámetros `e`. El cuerpo se ejecuta al invocarla. |
| [96](01_Estudiantes_Notas.py#L96) | Muestra sin cambiar de línea `f"{e.matricula} \| {e.nombre} \| Promedio: {promedio(e):.2f}"`. |
| [97](01_Estudiantes_Notas.py#L97) | Toma esta rama si `promedio(e) >= 70` se cumple. |
| [98](01_Estudiantes_Notas.py#L98) | Muestra sin cambiar de línea `" \| Aprobado\n"`. |
| [99](01_Estudiantes_Notas.py#L99) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [100](01_Estudiantes_Notas.py#L100) | Muestra sin cambiar de línea `" \| Reprobado\n"`. |

<a id="01-estudiantes-notas-l102"></a>

| Línea | Qué hace |
|---:|---|
| [102](01_Estudiantes_Notas.py#L102) | Define `listar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [103](01_Estudiantes_Notas.py#L103) | Toma esta rama si `cantidad == 0` se cumple. |
| [104](01_Estudiantes_Notas.py#L104) | Muestra sin cambiar de línea `"No hay estudiantes.\n"`. |
| [105](01_Estudiantes_Notas.py#L105) | Termina aquí la función. |
| [106](01_Estudiantes_Notas.py#L106) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [107](01_Estudiantes_Notas.py#L107) | Ejecuta `mostrarUno(estudiantes[i])` con los valores disponibles en este punto. |

<a id="01-estudiantes-notas-l109"></a>

| Línea | Qué hace |
|---:|---|
| [109](01_Estudiantes_Notas.py#L109) | Define `buscar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [110](01_Estudiantes_Notas.py#L110) | Guarda `""` en `matricula`. |
| [111](01_Estudiantes_Notas.py#L111) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [112](01_Estudiantes_Notas.py#L112) | Muestra sin cambiar de línea `"Matricula a consultar: "`. |
| [113](01_Estudiantes_Notas.py#L113) | Lee una línea completa para `matricula`. |
| [114](01_Estudiantes_Notas.py#L114) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [115](01_Estudiantes_Notas.py#L115) | Toma esta rama si `estudiantes[i].matricula == matricula` se cumple. |
| [116](01_Estudiantes_Notas.py#L116) | Ejecuta `mostrarUno(estudiantes[i])` con los valores disponibles en este punto. |
| [117](01_Estudiantes_Notas.py#L117) | Termina aquí la función. |
| [118](01_Estudiantes_Notas.py#L118) | Muestra sin cambiar de línea `"Estudiante no encontrado.\n"`. |

<a id="01-estudiantes-notas-l120"></a>

| Línea | Qué hace |
|---:|---|
| [120](01_Estudiantes_Notas.py#L120) | Define `promedioGrupo` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [121](01_Estudiantes_Notas.py#L121) | Toma esta rama si `cantidad == 0` se cumple. |
| [122](01_Estudiantes_Notas.py#L122) | Muestra sin cambiar de línea `"No hay estudiantes.\n"`. |
| [123](01_Estudiantes_Notas.py#L123) | Termina aquí la función. |
| [124](01_Estudiantes_Notas.py#L124) | Guarda `0` en `suma`. |
| [125](01_Estudiantes_Notas.py#L125) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [126](01_Estudiantes_Notas.py#L126) | Añade al valor anterior de `suma` la expresión `promedio(estudiantes[i])`. |
| [127](01_Estudiantes_Notas.py#L127) | Imprime `f"Promedio del grupo: {suma / cantidad:.2f}"`. |

<a id="01-estudiantes-notas-l129"></a>

| Línea | Qué hace |
|---:|---|
| [129](01_Estudiantes_Notas.py#L129) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [130](01_Estudiantes_Notas.py#L130) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [131](01_Estudiantes_Notas.py#L131) | Guarda `0` en `opcion`. |
| [132](01_Estudiantes_Notas.py#L132) | Repite el bloque mientras `True` se cumple. |
| [133](01_Estudiantes_Notas.py#L133) | Muestra sin cambiar de línea `"\n=== CONTROL DE ESTUDIANTES ===\n1. Registrar\n2. Listar\n3. Buscar matricula\n4. Promedio del grupo\n0…`. |
| [134](01_Estudiantes_Notas.py#L134) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [135](01_Estudiantes_Notas.py#L135) | Toma esta rama si `opcion == 1` se cumple. |
| [136](01_Estudiantes_Notas.py#L136) | Ejecuta `registrar()` con los valores disponibles en este punto. |
| [137](01_Estudiantes_Notas.py#L137) | Toma esta rama si `opcion == 2` se cumple. |
| [138](01_Estudiantes_Notas.py#L138) | Ejecuta `listar()` con los valores disponibles en este punto. |
| [139](01_Estudiantes_Notas.py#L139) | Toma esta rama si `opcion == 3` se cumple. |
| [140](01_Estudiantes_Notas.py#L140) | Ejecuta `buscar()` con los valores disponibles en este punto. |
| [141](01_Estudiantes_Notas.py#L141) | Toma esta rama si `opcion == 4` se cumple. |
| [142](01_Estudiantes_Notas.py#L142) | Ejecuta `promedioGrupo()` con los valores disponibles en este punto. |
| [143](01_Estudiantes_Notas.py#L143) | Toma esta rama si `opcion == 0` se cumple. |
| [144](01_Estudiantes_Notas.py#L144) | Muestra sin cambiar de línea `"Fin del programa.\n"`. |
| [145](01_Estudiantes_Notas.py#L145) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [146](01_Estudiantes_Notas.py#L146) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [147](01_Estudiantes_Notas.py#L147) | Toma esta rama si `opcion == 0` se cumple. |
| [148](01_Estudiantes_Notas.py#L148) | Sale del ciclo o de la alternativa actual. |
| [149](01_Estudiantes_Notas.py#L149) | Termina aquí la función y devuelve `0`. |
| [152](01_Estudiantes_Notas.py#L152) | Guarda `""` en `pendiente`. |

Líneas [154–160](01_Estudiantes_Notas.py#L154): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [161–168](01_Estudiantes_Notas.py#L161): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [169–178](01_Estudiantes_Notas.py#L169): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="01-estudiantes-notas-l179"></a>

| Línea | Qué hace |
|---:|---|
| [179](01_Estudiantes_Notas.py#L179) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [180](01_Estudiantes_Notas.py#L180) | Guarda `leer_caracter()` en `inicial`. |
| [181](01_Estudiantes_Notas.py#L181) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [182](01_Estudiantes_Notas.py#L182) | Termina aquí la función y devuelve `""`. |
| [183](01_Estudiantes_Notas.py#L183) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="01-estudiantes-notas-l185"></a>

| Línea | Qué hace |
|---:|---|
| [185](01_Estudiantes_Notas.py#L185) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [186](01_Estudiantes_Notas.py#L186) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="01-estudiantes-notas-l188"></a>

| Línea | Qué hace |
|---:|---|
| [188](01_Estudiantes_Notas.py#L188) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [189](01_Estudiantes_Notas.py#L189) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [190](01_Estudiantes_Notas.py#L190) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [192–206](01_Estudiantes_Notas.py#L192): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="01-estudiantes-notas-l207"></a>

| Línea | Qué hace |
|---:|---|
| [207](01_Estudiantes_Notas.py#L207) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [208](01_Estudiantes_Notas.py#L208) | Intenta la operación que puede fallar. |
| [209](01_Estudiantes_Notas.py#L209) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [210](01_Estudiantes_Notas.py#L210) | Define qué ocurre en la ruta `except OSError`. |
| [211](01_Estudiantes_Notas.py#L211) | Termina aquí la función y devuelve `None`. |

<a id="01-estudiantes-notas-l213"></a>

| Línea | Qué hace |
|---:|---|
| [213](01_Estudiantes_Notas.py#L213) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [214](01_Estudiantes_Notas.py#L214) | Intenta la operación que puede fallar. |
| [215](01_Estudiantes_Notas.py#L215) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [216](01_Estudiantes_Notas.py#L216) | Define qué ocurre en la ruta `except OSError`. |
| [217](01_Estudiantes_Notas.py#L217) | Termina aquí la función y devuelve `None`. |

<a id="01-estudiantes-notas-l219"></a>

| Línea | Qué hace |
|---:|---|
| [219](01_Estudiantes_Notas.py#L219) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [220](01_Estudiantes_Notas.py#L220) | Ejecuta el programa principal y entrega su código de salida al sistema. |
