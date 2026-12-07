# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [08_Citas_Medicas.py](08_Citas_Medicas.py)

SIMULACRO 08 - AGENDA DE CITAS MEDICAS Agendar, buscar por paciente, listar y cancelar citas. Practica: struct, arrays, switch, funciones, getline y fstream. Ejercicio de almacenamiento; no incluye informacion clinica sensible.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/08_Citas_Medicas/08_Citas_Medicas.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ Luz Paz ↵ Sol Ruiz ↵ 01/02/2026 ↵ 10:00 ↵ 0`.

<a id="08-citas-medicas-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](08_Citas_Medicas.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](08_Citas_Medicas.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](08_Citas_Medicas.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="08-citas-medicas-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](08_Citas_Medicas.py#L6) | Define `class Cita`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](08_Citas_Medicas.py#L7) | Guarda `0` en `int`. |
| [8](08_Citas_Medicas.py#L8) | Guarda `""` en `str`. |
| [9](08_Citas_Medicas.py#L9) | Guarda `""` en `str`. |
| [10](08_Citas_Medicas.py#L10) | Guarda `""` en `str`. |
| [11](08_Citas_Medicas.py#L11) | Guarda `""` en `str`. |
| [13](08_Citas_Medicas.py#L13) | Guarda `60` en `MAX`. |
| [14](08_Citas_Medicas.py#L14) | Guarda `[Cita() for _ in range(MAX)]` en `citas`. |
| [15](08_Citas_Medicas.py#L15) | Guarda `0` en `cantidad`. |

<a id="08-citas-medicas-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](08_Citas_Medicas.py#L17) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](08_Citas_Medicas.py#L18) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [19](08_Citas_Medicas.py#L19) | Guarda `abrir_r("citas.txt")` en `archivo`. |
| [20](08_Citas_Medicas.py#L20) | Toma esta rama si `archivo is None` se cumple. |
| [21](08_Citas_Medicas.py#L21) | Termina aquí la función. |
| [22](08_Citas_Medicas.py#L22) | Repite el bloque mientras `True` se cumple. |
| [23](08_Citas_Medicas.py#L23) | Guarda `cantidad < MAX` en `condicion2`. |
| [24](08_Citas_Medicas.py#L24) | Toma esta rama si `condicion2` se cumple. |
| [25](08_Citas_Medicas.py#L25) | Guarda `True` en `datoValido1`. |
| [26](08_Citas_Medicas.py#L26) | Intenta la operación que puede fallar. |
| [27](08_Citas_Medicas.py#L27) | Guarda `int(palabra_archivo(archivo))` en `citas[cantidad].numero`. |
| [28](08_Citas_Medicas.py#L28) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [29](08_Citas_Medicas.py#L29) | Guarda `False` en `datoValido1`. |
| [30](08_Citas_Medicas.py#L30) | Guarda `datoValido1` en `condicion2`. |
| [31](08_Citas_Medicas.py#L31) | Toma esta rama si `not condicion2` se cumple. |
| [32](08_Citas_Medicas.py#L32) | Sale del ciclo o de la alternativa actual. |
| [33](08_Citas_Medicas.py#L33) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [34](08_Citas_Medicas.py#L34) | Lee una línea completa para `lineaLeida3`. |
| [35](08_Citas_Medicas.py#L35) | Toma esta rama si `lineaLeida3 is not None` se cumple. |
| [36](08_Citas_Medicas.py#L36) | Guarda `lineaLeida3` en `citas[cantidad].paciente`. |
| [37](08_Citas_Medicas.py#L37) | Toma esta rama si `lineaLeida3 is None` se cumple. |
| [38](08_Citas_Medicas.py#L38) | Sale del ciclo o de la alternativa actual. |
| [39](08_Citas_Medicas.py#L39) | Lee una línea completa para `lineaLeida4`. |
| [40](08_Citas_Medicas.py#L40) | Toma esta rama si `lineaLeida4 is not None` se cumple. |
| [41](08_Citas_Medicas.py#L41) | Guarda `lineaLeida4` en `citas[cantidad].medico`. |
| [42](08_Citas_Medicas.py#L42) | Toma esta rama si `lineaLeida4 is None` se cumple. |
| [43](08_Citas_Medicas.py#L43) | Sale del ciclo o de la alternativa actual. |
| [44](08_Citas_Medicas.py#L44) | Lee una línea completa para `lineaLeida5`. |
| [45](08_Citas_Medicas.py#L45) | Toma esta rama si `lineaLeida5 is not None` se cumple. |
| [46](08_Citas_Medicas.py#L46) | Guarda `lineaLeida5` en `citas[cantidad].fecha`. |
| [47](08_Citas_Medicas.py#L47) | Toma esta rama si `lineaLeida5 is None` se cumple. |
| [48](08_Citas_Medicas.py#L48) | Sale del ciclo o de la alternativa actual. |
| [49](08_Citas_Medicas.py#L49) | Lee una línea completa para `lineaLeida6`. |
| [50](08_Citas_Medicas.py#L50) | Toma esta rama si `lineaLeida6 is not None` se cumple. |
| [51](08_Citas_Medicas.py#L51) | Guarda `lineaLeida6` en `citas[cantidad].hora`. |
| [52](08_Citas_Medicas.py#L52) | Toma esta rama si `lineaLeida6 is None` se cumple. |
| [53](08_Citas_Medicas.py#L53) | Sale del ciclo o de la alternativa actual. |
| [54](08_Citas_Medicas.py#L54) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [55](08_Citas_Medicas.py#L55) | Toma esta rama si `archivo is not None` se cumple. |
| [56](08_Citas_Medicas.py#L56) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="08-citas-medicas-l58"></a>

| Línea | Qué hace |
|---:|---|
| [58](08_Citas_Medicas.py#L58) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [59](08_Citas_Medicas.py#L59) | Guarda `abrir_w("citas.txt")` en `archivo`. |
| [60](08_Citas_Medicas.py#L60) | Toma esta rama si `archivo is None` se cumple. |
| [61](08_Citas_Medicas.py#L61) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [62](08_Citas_Medicas.py#L62) | Termina aquí la función. |
| [63](08_Citas_Medicas.py#L63) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [64](08_Citas_Medicas.py#L64) | Ejecuta `archivo.write(f"{citas[i].numero}\n{citas[i].paciente}\n{citas[i].medico}\n{citas[i].fecha}\n{citas[i].hora}\n")` con los valores disponibles en este punto. |
| [65](08_Citas_Medicas.py#L65) | Toma esta rama si `archivo is not None` se cumple. |
| [66](08_Citas_Medicas.py#L66) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="08-citas-medicas-l68"></a>

| Línea | Qué hace |
|---:|---|
| [68](08_Citas_Medicas.py#L68) | Define `listar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [69](08_Citas_Medicas.py#L69) | Toma esta rama si `cantidad == 0` se cumple. |
| [70](08_Citas_Medicas.py#L70) | Muestra sin cambiar de línea `"No hay citas.\n"`. |
| [71](08_Citas_Medicas.py#L71) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [72](08_Citas_Medicas.py#L72) | Imprime `f"#{citas[i].numero} \| {citas[i].paciente} \| Dr(a). {citas[i].medico} \| {citas[i].fecha} {citas[i].hora}"`. |

<a id="08-citas-medicas-l74"></a>

| Línea | Qué hace |
|---:|---|
| [74](08_Citas_Medicas.py#L74) | Define `agendar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [75](08_Citas_Medicas.py#L75) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [76](08_Citas_Medicas.py#L76) | Toma esta rama si `cantidad == MAX` se cumple. |
| [77](08_Citas_Medicas.py#L77) | Muestra sin cambiar de línea `"Agenda llena.\n"`. |
| [78](08_Citas_Medicas.py#L78) | Termina aquí la función. |
| [79](08_Citas_Medicas.py#L79) | Guarda `Cita()` en `c`. |
| [80](08_Citas_Medicas.py#L80) | Guarda `0` en `mayor`. |
| [81](08_Citas_Medicas.py#L81) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [82](08_Citas_Medicas.py#L82) | Toma esta rama si `citas[i].numero > mayor` se cumple. |
| [83](08_Citas_Medicas.py#L83) | Guarda `citas[i].numero` en `mayor`. |
| [84](08_Citas_Medicas.py#L84) | Guarda `mayor + 1` en `c.numero`. |
| [85](08_Citas_Medicas.py#L85) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [86](08_Citas_Medicas.py#L86) | Muestra sin cambiar de línea `"Paciente: "`. |
| [87](08_Citas_Medicas.py#L87) | Lee una línea completa para `c.paciente`. |
| [88](08_Citas_Medicas.py#L88) | Muestra sin cambiar de línea `"Medico: "`. |
| [89](08_Citas_Medicas.py#L89) | Lee una línea completa para `c.medico`. |
| [90](08_Citas_Medicas.py#L90) | Muestra sin cambiar de línea `"Fecha (dd/mm/aaaa): "`. |
| [91](08_Citas_Medicas.py#L91) | Lee una línea completa para `c.fecha`. |
| [92](08_Citas_Medicas.py#L92) | Muestra sin cambiar de línea `"Hora (hh:mm): "`. |
| [93](08_Citas_Medicas.py#L93) | Lee una línea completa para `c.hora`. |
| [94](08_Citas_Medicas.py#L94) | Toma esta rama si `((c.paciente == "") or (c.medico == "")) or (c.fecha == "")) or (c.hora == ""` se cumple. |
| [95](08_Citas_Medicas.py#L95) | Muestra sin cambiar de línea `"Datos incompletos.\n"`. |
| [96](08_Citas_Medicas.py#L96) | Termina aquí la función. |
| [98](08_Citas_Medicas.py#L98) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [99](08_Citas_Medicas.py#L99) | Toma esta rama si `(citas[i].medico == c.medico) and (citas[i].fecha == c.fecha)) and (citas[i].hora == c.hora` se cumple. |
| [100](08_Citas_Medicas.py#L100) | Muestra sin cambiar de línea `"Ese horario esta ocupado.\n"`. |
| [101](08_Citas_Medicas.py#L101) | Termina aquí la función. |
| [102](08_Citas_Medicas.py#L102) | Guarda `c` en `citas[cantidad]`. |
| [103](08_Citas_Medicas.py#L103) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [104](08_Citas_Medicas.py#L104) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [105](08_Citas_Medicas.py#L105) | Muestra sin cambiar de línea `f"Cita #{c.numero} agendada.\n"`. |

<a id="08-citas-medicas-l107"></a>

| Línea | Qué hace |
|---:|---|
| [107](08_Citas_Medicas.py#L107) | Define `buscar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [108](08_Citas_Medicas.py#L108) | Guarda `""` en `nombre`. |
| [109](08_Citas_Medicas.py#L109) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [110](08_Citas_Medicas.py#L110) | Muestra sin cambiar de línea `"Nombre o parte: "`. |
| [111](08_Citas_Medicas.py#L111) | Lee una línea completa para `nombre`. |
| [112](08_Citas_Medicas.py#L112) | Guarda `False` en `encontrada`. |
| [113](08_Citas_Medicas.py#L113) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [114](08_Citas_Medicas.py#L114) | Toma esta rama si `citas[i].paciente.find(nombre) != -1` se cumple. |
| [115](08_Citas_Medicas.py#L115) | Imprime `f"Cita #{citas[i].numero} - {citas[i].paciente} - {citas[i].fecha} {citas[i].hora}"`. |
| [116](08_Citas_Medicas.py#L116) | Guarda `True` en `encontrada`. |
| [117](08_Citas_Medicas.py#L117) | Toma esta rama si `not encontrada` se cumple. |
| [118](08_Citas_Medicas.py#L118) | Muestra sin cambiar de línea `"Sin coincidencias.\n"`. |

<a id="08-citas-medicas-l120"></a>

| Línea | Qué hace |
|---:|---|
| [120](08_Citas_Medicas.py#L120) | Define `cancelar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [121](08_Citas_Medicas.py#L121) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [122](08_Citas_Medicas.py#L122) | Guarda `0` en `numero`. |
| [123](08_Citas_Medicas.py#L123) | Muestra sin cambiar de línea `"Numero de cita: "`. |
| [124](08_Citas_Medicas.py#L124) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [125](08_Citas_Medicas.py#L125) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [126](08_Citas_Medicas.py#L126) | Toma esta rama si `citas[i].numero == numero` se cumple. |
| [127](08_Citas_Medicas.py#L127) | Recorre `j in range(i, cantidad - 1)`; el límite final de `range` queda fuera del recorrido. |
| [128](08_Citas_Medicas.py#L128) | Guarda `citas[j + 1]` en `citas[j]`. |
| [129](08_Citas_Medicas.py#L129) | Resta del valor anterior de `cantidad` la expresión `1`. |
| [130](08_Citas_Medicas.py#L130) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [131](08_Citas_Medicas.py#L131) | Muestra sin cambiar de línea `"Cita cancelada.\n"`. |
| [132](08_Citas_Medicas.py#L132) | Termina aquí la función. |
| [133](08_Citas_Medicas.py#L133) | Muestra sin cambiar de línea `"Cita inexistente.\n"`. |

<a id="08-citas-medicas-l135"></a>

| Línea | Qué hace |
|---:|---|
| [135](08_Citas_Medicas.py#L135) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [136](08_Citas_Medicas.py#L136) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [137](08_Citas_Medicas.py#L137) | Guarda `0` en `opcion`. |
| [138](08_Citas_Medicas.py#L138) | Repite el bloque mientras `True` se cumple. |
| [139](08_Citas_Medicas.py#L139) | Muestra sin cambiar de línea `"\n=== CITAS ===\n1. Agendar\n2. Listar\n3. Buscar paciente\n4. Cancelar\n0. Salir\nOpcion: "`. |
| [140](08_Citas_Medicas.py#L140) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [141](08_Citas_Medicas.py#L141) | Toma esta rama si `opcion == 1` se cumple. |
| [142](08_Citas_Medicas.py#L142) | Ejecuta `agendar()` con los valores disponibles en este punto. |
| [143](08_Citas_Medicas.py#L143) | Toma esta rama si `opcion == 2` se cumple. |
| [144](08_Citas_Medicas.py#L144) | Ejecuta `listar()` con los valores disponibles en este punto. |
| [145](08_Citas_Medicas.py#L145) | Toma esta rama si `opcion == 3` se cumple. |
| [146](08_Citas_Medicas.py#L146) | Ejecuta `buscar()` con los valores disponibles en este punto. |
| [147](08_Citas_Medicas.py#L147) | Toma esta rama si `opcion == 4` se cumple. |
| [148](08_Citas_Medicas.py#L148) | Ejecuta `cancelar()` con los valores disponibles en este punto. |
| [149](08_Citas_Medicas.py#L149) | Toma esta rama si `opcion == 0` se cumple. |
| [150](08_Citas_Medicas.py#L150) | El bloque no necesita otra operación. |
| [151](08_Citas_Medicas.py#L151) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [152](08_Citas_Medicas.py#L152) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [153](08_Citas_Medicas.py#L153) | Toma esta rama si `opcion == 0` se cumple. |
| [154](08_Citas_Medicas.py#L154) | Sale del ciclo o de la alternativa actual. |
| [155](08_Citas_Medicas.py#L155) | Termina aquí la función y devuelve `0`. |
| [158](08_Citas_Medicas.py#L158) | Guarda `""` en `pendiente`. |

Líneas [160–166](08_Citas_Medicas.py#L160): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [167–174](08_Citas_Medicas.py#L167): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [175–184](08_Citas_Medicas.py#L175): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="08-citas-medicas-l185"></a>

| Línea | Qué hace |
|---:|---|
| [185](08_Citas_Medicas.py#L185) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [186](08_Citas_Medicas.py#L186) | Guarda `leer_caracter()` en `inicial`. |
| [187](08_Citas_Medicas.py#L187) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [188](08_Citas_Medicas.py#L188) | Termina aquí la función y devuelve `""`. |
| [189](08_Citas_Medicas.py#L189) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="08-citas-medicas-l191"></a>

| Línea | Qué hace |
|---:|---|
| [191](08_Citas_Medicas.py#L191) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [192](08_Citas_Medicas.py#L192) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="08-citas-medicas-l194"></a>

| Línea | Qué hace |
|---:|---|
| [194](08_Citas_Medicas.py#L194) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [195](08_Citas_Medicas.py#L195) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [196](08_Citas_Medicas.py#L196) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [198–212](08_Citas_Medicas.py#L198): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="08-citas-medicas-l213"></a>

| Línea | Qué hace |
|---:|---|
| [213](08_Citas_Medicas.py#L213) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [214](08_Citas_Medicas.py#L214) | Intenta la operación que puede fallar. |
| [215](08_Citas_Medicas.py#L215) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [216](08_Citas_Medicas.py#L216) | Define qué ocurre en la ruta `except OSError`. |
| [217](08_Citas_Medicas.py#L217) | Termina aquí la función y devuelve `None`. |

<a id="08-citas-medicas-l219"></a>

| Línea | Qué hace |
|---:|---|
| [219](08_Citas_Medicas.py#L219) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [220](08_Citas_Medicas.py#L220) | Intenta la operación que puede fallar. |
| [221](08_Citas_Medicas.py#L221) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [222](08_Citas_Medicas.py#L222) | Define qué ocurre en la ruta `except OSError`. |
| [223](08_Citas_Medicas.py#L223) | Termina aquí la función y devuelve `None`. |

<a id="08-citas-medicas-l225"></a>

| Línea | Qué hace |
|---:|---|
| [225](08_Citas_Medicas.py#L225) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [226](08_Citas_Medicas.py#L226) | Ejecuta el programa principal y entrega su código de salida al sistema. |
