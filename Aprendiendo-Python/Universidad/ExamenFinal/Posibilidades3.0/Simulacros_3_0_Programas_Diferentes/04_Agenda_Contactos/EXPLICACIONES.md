# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [04_Agenda_Contactos.py](04_Agenda_Contactos.py)

SIMULACRO 04 - AGENDA DE CONTACTOS Permite registrar, buscar, eliminar y listar contactos desde contactos.txt. Practica: struct, arreglos, getline, for, switch y fstream.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/04_Agenda_Contactos/04_Agenda_Contactos.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ Ana Ruiz ↵ 000 ↵ ana@example.invalid ↵ 3 ↵ Ruiz ↵ 0`.

<a id="04-agenda-contactos-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](04_Agenda_Contactos.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](04_Agenda_Contactos.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](04_Agenda_Contactos.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="04-agenda-contactos-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](04_Agenda_Contactos.py#L6) | Define `class Contacto`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](04_Agenda_Contactos.py#L7) | Guarda `""` en `str`. |
| [8](04_Agenda_Contactos.py#L8) | Guarda `""` en `str`. |
| [9](04_Agenda_Contactos.py#L9) | Guarda `""` en `str`. |
| [11](04_Agenda_Contactos.py#L11) | Guarda `100` en `MAX`. |
| [12](04_Agenda_Contactos.py#L12) | Guarda `[Contacto() for _ in range(MAX)]` en `contactos`. |
| [13](04_Agenda_Contactos.py#L13) | Guarda `0` en `cantidad`. |

<a id="04-agenda-contactos-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](04_Agenda_Contactos.py#L15) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](04_Agenda_Contactos.py#L16) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [17](04_Agenda_Contactos.py#L17) | Guarda `abrir_r("contactos.txt")` en `archivo`. |
| [18](04_Agenda_Contactos.py#L18) | Toma esta rama si `archivo is None` se cumple. |
| [19](04_Agenda_Contactos.py#L19) | Termina aquí la función. |
| [20](04_Agenda_Contactos.py#L20) | Repite el bloque mientras `True` se cumple. |
| [21](04_Agenda_Contactos.py#L21) | Guarda `cantidad < MAX` en `condicion2`. |
| [22](04_Agenda_Contactos.py#L22) | Toma esta rama si `condicion2` se cumple. |
| [23](04_Agenda_Contactos.py#L23) | Lee una línea completa para `lineaLeida1`. |
| [24](04_Agenda_Contactos.py#L24) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [25](04_Agenda_Contactos.py#L25) | Guarda `lineaLeida1` en `contactos[cantidad].nombre`. |
| [26](04_Agenda_Contactos.py#L26) | Guarda `lineaLeida1 is not None` en `condicion2`. |
| [27](04_Agenda_Contactos.py#L27) | Toma esta rama si `not condicion2` se cumple. |
| [28](04_Agenda_Contactos.py#L28) | Sale del ciclo o de la alternativa actual. |
| [29](04_Agenda_Contactos.py#L29) | Toma esta rama si `contactos[cantidad].nombre == ""` se cumple. |
| [30](04_Agenda_Contactos.py#L30) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [31](04_Agenda_Contactos.py#L31) | Lee una línea completa para `lineaLeida3`. |
| [32](04_Agenda_Contactos.py#L32) | Toma esta rama si `lineaLeida3 is not None` se cumple. |
| [33](04_Agenda_Contactos.py#L33) | Guarda `lineaLeida3` en `contactos[cantidad].telefono`. |
| [34](04_Agenda_Contactos.py#L34) | Toma esta rama si `lineaLeida3 is None` se cumple. |
| [35](04_Agenda_Contactos.py#L35) | Sale del ciclo o de la alternativa actual. |
| [36](04_Agenda_Contactos.py#L36) | Lee una línea completa para `lineaLeida4`. |
| [37](04_Agenda_Contactos.py#L37) | Toma esta rama si `lineaLeida4 is not None` se cumple. |
| [38](04_Agenda_Contactos.py#L38) | Guarda `lineaLeida4` en `contactos[cantidad].correo`. |
| [39](04_Agenda_Contactos.py#L39) | Toma esta rama si `lineaLeida4 is None` se cumple. |
| [40](04_Agenda_Contactos.py#L40) | Sale del ciclo o de la alternativa actual. |
| [41](04_Agenda_Contactos.py#L41) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [42](04_Agenda_Contactos.py#L42) | Toma esta rama si `archivo is not None` se cumple. |
| [43](04_Agenda_Contactos.py#L43) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="04-agenda-contactos-l45"></a>

| Línea | Qué hace |
|---:|---|
| [45](04_Agenda_Contactos.py#L45) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [46](04_Agenda_Contactos.py#L46) | Guarda `abrir_w("contactos.txt")` en `archivo`. |
| [47](04_Agenda_Contactos.py#L47) | Toma esta rama si `archivo is None` se cumple. |
| [48](04_Agenda_Contactos.py#L48) | Muestra sin cambiar de línea `"Error de escritura.\n"`. |
| [49](04_Agenda_Contactos.py#L49) | Termina aquí la función. |
| [50](04_Agenda_Contactos.py#L50) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [51](04_Agenda_Contactos.py#L51) | Ejecuta `archivo.write(f"{contactos[i].nombre}\n{contactos[i].telefono}\n{contactos[i].correo}\n")` con los valores disponibles en este punto. |
| [52](04_Agenda_Contactos.py#L52) | Toma esta rama si `archivo is not None` se cumple. |
| [53](04_Agenda_Contactos.py#L53) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="04-agenda-contactos-l55"></a>

| Línea | Qué hace |
|---:|---|
| [55](04_Agenda_Contactos.py#L55) | Define `registrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [56](04_Agenda_Contactos.py#L56) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [57](04_Agenda_Contactos.py#L57) | Toma esta rama si `cantidad == MAX` se cumple. |
| [58](04_Agenda_Contactos.py#L58) | Muestra sin cambiar de línea `"Agenda llena.\n"`. |
| [59](04_Agenda_Contactos.py#L59) | Termina aquí la función. |
| [60](04_Agenda_Contactos.py#L60) | Guarda `Contacto()` en `c`. |
| [61](04_Agenda_Contactos.py#L61) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [62](04_Agenda_Contactos.py#L62) | Muestra sin cambiar de línea `"Nombre: "`. |
| [63](04_Agenda_Contactos.py#L63) | Lee una línea completa para `c.nombre`. |
| [64](04_Agenda_Contactos.py#L64) | Muestra sin cambiar de línea `"Telefono: "`. |
| [65](04_Agenda_Contactos.py#L65) | Lee una línea completa para `c.telefono`. |
| [66](04_Agenda_Contactos.py#L66) | Muestra sin cambiar de línea `"Correo: "`. |
| [67](04_Agenda_Contactos.py#L67) | Lee una línea completa para `c.correo`. |
| [68](04_Agenda_Contactos.py#L68) | Toma esta rama si `c.nombre == "") or (c.telefono == ""` se cumple. |
| [69](04_Agenda_Contactos.py#L69) | Muestra sin cambiar de línea `"Faltan datos obligatorios.\n"`. |
| [70](04_Agenda_Contactos.py#L70) | Termina aquí la función. |
| [71](04_Agenda_Contactos.py#L71) | Guarda `c` en `contactos[cantidad]`. |
| [72](04_Agenda_Contactos.py#L72) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [73](04_Agenda_Contactos.py#L73) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [74](04_Agenda_Contactos.py#L74) | Muestra sin cambiar de línea `"Contacto guardado.\n"`. |

<a id="04-agenda-contactos-l76"></a>

| Línea | Qué hace |
|---:|---|
| [76](04_Agenda_Contactos.py#L76) | Define `listar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [77](04_Agenda_Contactos.py#L77) | Toma esta rama si `cantidad == 0` se cumple. |
| [78](04_Agenda_Contactos.py#L78) | Muestra sin cambiar de línea `"Agenda vacia.\n"`. |
| [79](04_Agenda_Contactos.py#L79) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [80](04_Agenda_Contactos.py#L80) | Imprime `f"{i + 1}. {contactos[i].nombre} \| {contactos[i].telefono} \| {contactos[i].correo}"`. |

<a id="04-agenda-contactos-l82"></a>

| Línea | Qué hace |
|---:|---|
| [82](04_Agenda_Contactos.py#L82) | Define `buscar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [83](04_Agenda_Contactos.py#L83) | Guarda `""` en `texto`. |
| [84](04_Agenda_Contactos.py#L84) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [85](04_Agenda_Contactos.py#L85) | Muestra sin cambiar de línea `"Nombre o parte del nombre: "`. |
| [86](04_Agenda_Contactos.py#L86) | Lee una línea completa para `texto`. |
| [87](04_Agenda_Contactos.py#L87) | Guarda `False` en `encontrado`. |
| [88](04_Agenda_Contactos.py#L88) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [89](04_Agenda_Contactos.py#L89) | Toma esta rama si `contactos[i].nombre.find(texto) != -1` se cumple. |
| [90](04_Agenda_Contactos.py#L90) | Imprime `f"{contactos[i].nombre} \| {contactos[i].telefono} \| {contactos[i].correo}"`. |
| [91](04_Agenda_Contactos.py#L91) | Guarda `True` en `encontrado`. |
| [92](04_Agenda_Contactos.py#L92) | Toma esta rama si `not encontrado` se cumple. |
| [93](04_Agenda_Contactos.py#L93) | Muestra sin cambiar de línea `"No hay coincidencias.\n"`. |

<a id="04-agenda-contactos-l95"></a>

| Línea | Qué hace |
|---:|---|
| [95](04_Agenda_Contactos.py#L95) | Define `eliminar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [96](04_Agenda_Contactos.py#L96) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [97](04_Agenda_Contactos.py#L97) | Guarda `0` en `numero`. |
| [98](04_Agenda_Contactos.py#L98) | Ejecuta `listar()` con los valores disponibles en este punto. |
| [99](04_Agenda_Contactos.py#L99) | Muestra sin cambiar de línea `"Numero de contacto a eliminar: "`. |
| [100](04_Agenda_Contactos.py#L100) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [101](04_Agenda_Contactos.py#L101) | Toma esta rama si `numero < 1) or (numero > cantidad` se cumple. |
| [102](04_Agenda_Contactos.py#L102) | Muestra sin cambiar de línea `"Numero invalido.\n"`. |
| [103](04_Agenda_Contactos.py#L103) | Termina aquí la función. |
| [104](04_Agenda_Contactos.py#L104) | Recorre `i in range(numero - 1, cantidad - 1)`; el límite final de `range` queda fuera del recorrido. |
| [105](04_Agenda_Contactos.py#L105) | Guarda `contactos[i + 1]` en `contactos[i]`. |
| [106](04_Agenda_Contactos.py#L106) | Resta del valor anterior de `cantidad` la expresión `1`. |
| [107](04_Agenda_Contactos.py#L107) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [108](04_Agenda_Contactos.py#L108) | Muestra sin cambiar de línea `"Contacto eliminado.\n"`. |

<a id="04-agenda-contactos-l110"></a>

| Línea | Qué hace |
|---:|---|
| [110](04_Agenda_Contactos.py#L110) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [111](04_Agenda_Contactos.py#L111) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [112](04_Agenda_Contactos.py#L112) | Guarda `0` en `opcion`. |
| [113](04_Agenda_Contactos.py#L113) | Repite el bloque mientras `True` se cumple. |
| [114](04_Agenda_Contactos.py#L114) | Muestra sin cambiar de línea `"\n=== AGENDA ===\n1. Registrar\n2. Listar\n3. Buscar\n4. Eliminar\n0. Salir\nOpcion: "`. |
| [115](04_Agenda_Contactos.py#L115) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [116](04_Agenda_Contactos.py#L116) | Toma esta rama si `opcion == 1` se cumple. |
| [117](04_Agenda_Contactos.py#L117) | Ejecuta `registrar()` con los valores disponibles en este punto. |
| [118](04_Agenda_Contactos.py#L118) | Toma esta rama si `opcion == 2` se cumple. |
| [119](04_Agenda_Contactos.py#L119) | Ejecuta `listar()` con los valores disponibles en este punto. |
| [120](04_Agenda_Contactos.py#L120) | Toma esta rama si `opcion == 3` se cumple. |
| [121](04_Agenda_Contactos.py#L121) | Ejecuta `buscar()` con los valores disponibles en este punto. |
| [122](04_Agenda_Contactos.py#L122) | Toma esta rama si `opcion == 4` se cumple. |
| [123](04_Agenda_Contactos.py#L123) | Ejecuta `eliminar()` con los valores disponibles en este punto. |
| [124](04_Agenda_Contactos.py#L124) | Toma esta rama si `opcion == 0` se cumple. |
| [125](04_Agenda_Contactos.py#L125) | El bloque no necesita otra operación. |
| [126](04_Agenda_Contactos.py#L126) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [127](04_Agenda_Contactos.py#L127) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [128](04_Agenda_Contactos.py#L128) | Toma esta rama si `opcion == 0` se cumple. |
| [129](04_Agenda_Contactos.py#L129) | Sale del ciclo o de la alternativa actual. |
| [130](04_Agenda_Contactos.py#L130) | Termina aquí la función y devuelve `0`. |
| [133](04_Agenda_Contactos.py#L133) | Guarda `""` en `pendiente`. |

Líneas [135–141](04_Agenda_Contactos.py#L135): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [142–149](04_Agenda_Contactos.py#L142): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [150–159](04_Agenda_Contactos.py#L150): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="04-agenda-contactos-l160"></a>

| Línea | Qué hace |
|---:|---|
| [160](04_Agenda_Contactos.py#L160) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [161](04_Agenda_Contactos.py#L161) | Guarda `leer_caracter()` en `inicial`. |
| [162](04_Agenda_Contactos.py#L162) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [163](04_Agenda_Contactos.py#L163) | Termina aquí la función y devuelve `""`. |
| [164](04_Agenda_Contactos.py#L164) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="04-agenda-contactos-l166"></a>

| Línea | Qué hace |
|---:|---|
| [166](04_Agenda_Contactos.py#L166) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [167](04_Agenda_Contactos.py#L167) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="04-agenda-contactos-l169"></a>

| Línea | Qué hace |
|---:|---|
| [169](04_Agenda_Contactos.py#L169) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [170](04_Agenda_Contactos.py#L170) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [171](04_Agenda_Contactos.py#L171) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

<a id="04-agenda-contactos-l173"></a>

| Línea | Qué hace |
|---:|---|
| [173](04_Agenda_Contactos.py#L173) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [174](04_Agenda_Contactos.py#L174) | Intenta la operación que puede fallar. |
| [175](04_Agenda_Contactos.py#L175) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [176](04_Agenda_Contactos.py#L176) | Define qué ocurre en la ruta `except OSError`. |
| [177](04_Agenda_Contactos.py#L177) | Termina aquí la función y devuelve `None`. |

<a id="04-agenda-contactos-l179"></a>

| Línea | Qué hace |
|---:|---|
| [179](04_Agenda_Contactos.py#L179) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [180](04_Agenda_Contactos.py#L180) | Intenta la operación que puede fallar. |
| [181](04_Agenda_Contactos.py#L181) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [182](04_Agenda_Contactos.py#L182) | Define qué ocurre en la ruta `except OSError`. |
| [183](04_Agenda_Contactos.py#L183) | Termina aquí la función y devuelve `None`. |

<a id="04-agenda-contactos-l185"></a>

| Línea | Qué hace |
|---:|---|
| [185](04_Agenda_Contactos.py#L185) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [186](04_Agenda_Contactos.py#L186) | Ejecuta el programa principal y entrega su código de salida al sistema. |
