# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [10_Control_Parqueo.py](10_Control_Parqueo.py)

SIMULACRO 10 - CONTROL DE PARQUEO Registrar entradas por placa, salidas con cobro y espacios disponibles. Practica: struct, arreglos, funciones, while, switch y fstream. Las horas se introducen manualmente para practicar calculos.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/10_Control_Parqueo/10_Control_Parqueo.cpp).

**Prueba:** comparación con C++. Entrada: `2 ↵ ABC000 ↵ 8 1 0`.

<a id="10-control-parqueo-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](10_Control_Parqueo.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](10_Control_Parqueo.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](10_Control_Parqueo.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="10-control-parqueo-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](10_Control_Parqueo.py#L6) | Define `class Vehiculo`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](10_Control_Parqueo.py#L7) | Guarda `""` en `str`. |
| [8](10_Control_Parqueo.py#L8) | Guarda `0` en `int`. |
| [9](10_Control_Parqueo.py#L9) | Guarda `False` en `bool`. |
| [11](10_Control_Parqueo.py#L11) | Guarda `12` en `ESPACIOS`. |
| [12](10_Control_Parqueo.py#L12) | Guarda `80` en `TARIFA_HORA`. |
| [13](10_Control_Parqueo.py#L13) | Guarda `[Vehiculo() for _ in range(ESPACIOS)]` en `espacios`. |
| [14](10_Control_Parqueo.py#L14) | Guarda `0` en `totalCobrado`. |

<a id="10-control-parqueo-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](10_Control_Parqueo.py#L16) | Define `inicializar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](10_Control_Parqueo.py#L17) | Recorre `i in range(0, ESPACIOS)`; el límite final de `range` queda fuera del recorrido. |
| [18](10_Control_Parqueo.py#L18) | Guarda `""` en `espacios[i].placa`. |
| [19](10_Control_Parqueo.py#L19) | Guarda `0` en `espacios[i].horaEntrada`. |
| [20](10_Control_Parqueo.py#L20) | Guarda `False` en `espacios[i].ocupado`. |

<a id="10-control-parqueo-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](10_Control_Parqueo.py#L22) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [23](10_Control_Parqueo.py#L23) | Las asignaciones actualizan `totalCobrado` del módulo y no crean otra variable local. |
| [24](10_Control_Parqueo.py#L24) | Guarda `abrir_r("parqueo.txt")` en `archivo`. |
| [25](10_Control_Parqueo.py#L25) | Toma esta rama si `archivo is None` se cumple. |
| [26](10_Control_Parqueo.py#L26) | Termina aquí la función. |
| [27](10_Control_Parqueo.py#L27) | Guarda `True` en `datoValido1`. |
| [28](10_Control_Parqueo.py#L28) | Intenta la operación que puede fallar. |
| [29](10_Control_Parqueo.py#L29) | Guarda `float(palabra_archivo(archivo))` en `totalCobrado`. |
| [30](10_Control_Parqueo.py#L30) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [31](10_Control_Parqueo.py#L31) | Guarda `False` en `datoValido1`. |
| [32](10_Control_Parqueo.py#L32) | Toma esta rama si `not datoValido1` se cumple. |
| [33](10_Control_Parqueo.py#L33) | Toma esta rama si `archivo is not None` se cumple. |
| [34](10_Control_Parqueo.py#L34) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [35](10_Control_Parqueo.py#L35) | Termina aquí la función. |
| [36](10_Control_Parqueo.py#L36) | Recorre `i in range(0, ESPACIOS)`; el límite final de `range` queda fuera del recorrido. |
| [37](10_Control_Parqueo.py#L37) | Guarda `0` en `ocupado`. |
| [38](10_Control_Parqueo.py#L38) | Guarda `True` en `datoValido2`. |
| [39](10_Control_Parqueo.py#L39) | Intenta la operación que puede fallar. |
| [40](10_Control_Parqueo.py#L40) | Guarda `int(palabra_archivo(archivo))` en `ocupado`. |
| [41](10_Control_Parqueo.py#L41) | Guarda `int(palabra_archivo(archivo))` en `espacios[i].horaEntrada`. |
| [42](10_Control_Parqueo.py#L42) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [43](10_Control_Parqueo.py#L43) | Guarda `False` en `datoValido2`. |
| [44](10_Control_Parqueo.py#L44) | Toma esta rama si `not datoValido2` se cumple. |
| [45](10_Control_Parqueo.py#L45) | Sale del ciclo o de la alternativa actual. |
| [46](10_Control_Parqueo.py#L46) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [47](10_Control_Parqueo.py#L47) | Lee una línea completa para `lineaLeida3`. |
| [48](10_Control_Parqueo.py#L48) | Toma esta rama si `lineaLeida3 is not None` se cumple. |
| [49](10_Control_Parqueo.py#L49) | Guarda `lineaLeida3` en `espacios[i].placa`. |
| [50](10_Control_Parqueo.py#L50) | Toma esta rama si `lineaLeida3 is None` se cumple. |
| [51](10_Control_Parqueo.py#L51) | Sale del ciclo o de la alternativa actual. |
| [52](10_Control_Parqueo.py#L52) | Guarda `ocupado == 1` en `espacios[i].ocupado`. |
| [53](10_Control_Parqueo.py#L53) | Toma esta rama si `archivo is not None` se cumple. |
| [54](10_Control_Parqueo.py#L54) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="10-control-parqueo-l56"></a>

| Línea | Qué hace |
|---:|---|
| [56](10_Control_Parqueo.py#L56) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [57](10_Control_Parqueo.py#L57) | Guarda `abrir_w("parqueo.txt")` en `archivo`. |
| [58](10_Control_Parqueo.py#L58) | Toma esta rama si `archivo is None` se cumple. |
| [59](10_Control_Parqueo.py#L59) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [60](10_Control_Parqueo.py#L60) | Termina aquí la función. |
| [61](10_Control_Parqueo.py#L61) | Ejecuta `archivo.write(f"{totalCobrado:.6g}\n")` con los valores disponibles en este punto. |
| [62](10_Control_Parqueo.py#L62) | Recorre `i in range(0, ESPACIOS)`; el límite final de `range` queda fuera del recorrido. |
| [63](10_Control_Parqueo.py#L63) | Ejecuta `archivo.write(f"{int(espacios[i].ocupado)} {espacios[i].horaEntrada}\n{espacios[i].placa}\n")` con los valores disponibles en este punto. |
| [64](10_Control_Parqueo.py#L64) | Toma esta rama si `archivo is not None` se cumple. |
| [65](10_Control_Parqueo.py#L65) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="10-control-parqueo-l67"></a>

| Línea | Qué hace |
|---:|---|
| [67](10_Control_Parqueo.py#L67) | Define `buscarPlaca` con los parámetros `placa`. El cuerpo se ejecuta al invocarla. |
| [68](10_Control_Parqueo.py#L68) | Recorre `i in range(0, ESPACIOS)`; el límite final de `range` queda fuera del recorrido. |
| [69](10_Control_Parqueo.py#L69) | Toma esta rama si `espacios[i].ocupado) and (espacios[i].placa == placa` se cumple. |
| [70](10_Control_Parqueo.py#L70) | Termina aquí la función y devuelve `i`. |
| [71](10_Control_Parqueo.py#L71) | Termina aquí la función y devuelve `-1`. |

<a id="10-control-parqueo-l73"></a>

| Línea | Qué hace |
|---:|---|
| [73](10_Control_Parqueo.py#L73) | Define `mostrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [74](10_Control_Parqueo.py#L74) | Guarda `0` en `libres`. |
| [75](10_Control_Parqueo.py#L75) | Recorre `i in range(0, ESPACIOS)`; el límite final de `range` queda fuera del recorrido. |
| [76](10_Control_Parqueo.py#L76) | Muestra sin cambiar de línea `f"Espacio {i + 1}: "`. |
| [77](10_Control_Parqueo.py#L77) | Toma esta rama si `espacios[i].ocupado` se cumple. |
| [78](10_Control_Parqueo.py#L78) | Muestra sin cambiar de línea `f"{espacios[i].placa} (hora {espacios[i].horaEntrada})\n"`. |
| [79](10_Control_Parqueo.py#L79) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [80](10_Control_Parqueo.py#L80) | Muestra sin cambiar de línea `"Libre\n"`. |
| [81](10_Control_Parqueo.py#L81) | Añade al valor anterior de `libres` la expresión `1`. |
| [82](10_Control_Parqueo.py#L82) | Imprime `f"Espacios disponibles: {libres}"`. |

<a id="10-control-parqueo-l84"></a>

| Línea | Qué hace |
|---:|---|
| [84](10_Control_Parqueo.py#L84) | Define `entrada` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [85](10_Control_Parqueo.py#L85) | Guarda `""` en `placa`. |
| [86](10_Control_Parqueo.py#L86) | Guarda `0` en `hora`. |
| [87](10_Control_Parqueo.py#L87) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [88](10_Control_Parqueo.py#L88) | Muestra sin cambiar de línea `"Placa: "`. |
| [89](10_Control_Parqueo.py#L89) | Lee una línea completa para `placa`. |
| [90](10_Control_Parqueo.py#L90) | Toma esta rama si `placa == "") or (buscarPlaca(placa) != -1` se cumple. |
| [91](10_Control_Parqueo.py#L91) | Muestra sin cambiar de línea `"Placa invalida o ya estacionada.\n"`. |
| [92](10_Control_Parqueo.py#L92) | Termina aquí la función. |
| [93](10_Control_Parqueo.py#L93) | Muestra sin cambiar de línea `"Hora de entrada (0-23): "`. |
| [94](10_Control_Parqueo.py#L94) | Lee el siguiente dato y lo convierte a número para `hora`. |
| [95](10_Control_Parqueo.py#L95) | Toma esta rama si `hora < 0) or (hora > 23` se cumple. |
| [96](10_Control_Parqueo.py#L96) | Muestra sin cambiar de línea `"Hora invalida.\n"`. |
| [97](10_Control_Parqueo.py#L97) | Termina aquí la función. |
| [98](10_Control_Parqueo.py#L98) | Recorre `i in range(0, ESPACIOS)`; el límite final de `range` queda fuera del recorrido. |
| [99](10_Control_Parqueo.py#L99) | Toma esta rama si `not (espacios[i].ocupado)` se cumple. |
| [100](10_Control_Parqueo.py#L100) | Guarda `placa` en `espacios[i].placa`. |
| [101](10_Control_Parqueo.py#L101) | Guarda `hora` en `espacios[i].horaEntrada`. |
| [102](10_Control_Parqueo.py#L102) | Guarda `True` en `espacios[i].ocupado`. |
| [103](10_Control_Parqueo.py#L103) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [104](10_Control_Parqueo.py#L104) | Imprime `f"Entrada registrada en espacio {i + 1}"`. |
| [105](10_Control_Parqueo.py#L105) | Termina aquí la función. |
| [106](10_Control_Parqueo.py#L106) | Muestra sin cambiar de línea `"Parqueo lleno.\n"`. |

<a id="10-control-parqueo-l108"></a>

| Línea | Qué hace |
|---:|---|
| [108](10_Control_Parqueo.py#L108) | Define `salida` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [109](10_Control_Parqueo.py#L109) | Las asignaciones actualizan `totalCobrado` del módulo y no crean otra variable local. |
| [110](10_Control_Parqueo.py#L110) | Guarda `""` en `placa`. |
| [111](10_Control_Parqueo.py#L111) | Guarda `0` en `horaSalida`. |
| [112](10_Control_Parqueo.py#L112) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [113](10_Control_Parqueo.py#L113) | Muestra sin cambiar de línea `"Placa: "`. |
| [114](10_Control_Parqueo.py#L114) | Lee una línea completa para `placa`. |
| [115](10_Control_Parqueo.py#L115) | Guarda `buscarPlaca(placa)` en `i`. |
| [116](10_Control_Parqueo.py#L116) | Toma esta rama si `i == -1` se cumple. |
| [117](10_Control_Parqueo.py#L117) | Muestra sin cambiar de línea `"Vehiculo no encontrado.\n"`. |
| [118](10_Control_Parqueo.py#L118) | Termina aquí la función. |
| [119](10_Control_Parqueo.py#L119) | Muestra sin cambiar de línea `"Hora de salida (0-23): "`. |
| [120](10_Control_Parqueo.py#L120) | Lee el siguiente dato y lo convierte a número para `horaSalida`. |
| [121](10_Control_Parqueo.py#L121) | Toma esta rama si `horaSalida < 0) or (horaSalida > 23` se cumple. |
| [122](10_Control_Parqueo.py#L122) | Muestra sin cambiar de línea `"Hora invalida.\n"`. |
| [123](10_Control_Parqueo.py#L123) | Termina aquí la función. |
| [124](10_Control_Parqueo.py#L124) | Guarda `horaSalida - espacios[i].horaEntrada` en `horas`. |
| [125](10_Control_Parqueo.py#L125) | Toma esta rama si `horas < 0` se cumple. |
| [126](10_Control_Parqueo.py#L126) | Añade al valor anterior de `horas` la expresión `24`. |
| [128](10_Control_Parqueo.py#L128) | Toma esta rama si `horas == 0` se cumple. |
| [129](10_Control_Parqueo.py#L129) | Guarda `1` en `horas`. |
| [131](10_Control_Parqueo.py#L131) | Guarda `horas * TARIFA_HORA` en `cobro`. |
| [132](10_Control_Parqueo.py#L132) | Imprime `f"Horas: {horas} \| Total RD$ {cobro:.2f}"`. |
| [133](10_Control_Parqueo.py#L133) | Añade al valor anterior de `totalCobrado` la expresión `cobro`. |
| [134](10_Control_Parqueo.py#L134) | Guarda `""` en `espacios[i].placa`. |
| [135](10_Control_Parqueo.py#L135) | Guarda `0` en `espacios[i].horaEntrada`. |
| [136](10_Control_Parqueo.py#L136) | Guarda `False` en `espacios[i].ocupado`. |
| [137](10_Control_Parqueo.py#L137) | Ejecuta `guardar()` con los valores disponibles en este punto. |

<a id="10-control-parqueo-l139"></a>

| Línea | Qué hace |
|---:|---|
| [139](10_Control_Parqueo.py#L139) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [140](10_Control_Parqueo.py#L140) | Ejecuta `inicializar()` con los valores disponibles en este punto. |
| [141](10_Control_Parqueo.py#L141) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [142](10_Control_Parqueo.py#L142) | Guarda `0` en `opcion`. |
| [143](10_Control_Parqueo.py#L143) | Repite el bloque mientras `True` se cumple. |
| [144](10_Control_Parqueo.py#L144) | Muestra sin cambiar de línea `"\n=== PARQUEO ===\n1. Ver espacios\n2. Registrar entrada\n3. Registrar salida\n4. Total cobrado\n0. Sali…`. |
| [145](10_Control_Parqueo.py#L145) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [146](10_Control_Parqueo.py#L146) | Toma esta rama si `opcion == 1` se cumple. |
| [147](10_Control_Parqueo.py#L147) | Ejecuta `mostrar()` con los valores disponibles en este punto. |
| [148](10_Control_Parqueo.py#L148) | Toma esta rama si `opcion == 2` se cumple. |
| [149](10_Control_Parqueo.py#L149) | Ejecuta `entrada()` con los valores disponibles en este punto. |
| [150](10_Control_Parqueo.py#L150) | Toma esta rama si `opcion == 3` se cumple. |
| [151](10_Control_Parqueo.py#L151) | Ejecuta `salida()` con los valores disponibles en este punto. |
| [152](10_Control_Parqueo.py#L152) | Toma esta rama si `opcion == 4` se cumple. |
| [153](10_Control_Parqueo.py#L153) | Imprime `f"RD$ {totalCobrado:.2f}"`. |
| [154](10_Control_Parqueo.py#L154) | Toma esta rama si `opcion == 0` se cumple. |
| [155](10_Control_Parqueo.py#L155) | El bloque no necesita otra operación. |
| [156](10_Control_Parqueo.py#L156) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [157](10_Control_Parqueo.py#L157) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [158](10_Control_Parqueo.py#L158) | Toma esta rama si `opcion == 0` se cumple. |
| [159](10_Control_Parqueo.py#L159) | Sale del ciclo o de la alternativa actual. |
| [160](10_Control_Parqueo.py#L160) | Termina aquí la función y devuelve `0`. |
| [163](10_Control_Parqueo.py#L163) | Guarda `""` en `pendiente`. |

Líneas [165–171](10_Control_Parqueo.py#L165): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [172–179](10_Control_Parqueo.py#L172): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [180–189](10_Control_Parqueo.py#L180): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="10-control-parqueo-l190"></a>

| Línea | Qué hace |
|---:|---|
| [190](10_Control_Parqueo.py#L190) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [191](10_Control_Parqueo.py#L191) | Guarda `leer_caracter()` en `inicial`. |
| [192](10_Control_Parqueo.py#L192) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [193](10_Control_Parqueo.py#L193) | Termina aquí la función y devuelve `""`. |
| [194](10_Control_Parqueo.py#L194) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="10-control-parqueo-l196"></a>

| Línea | Qué hace |
|---:|---|
| [196](10_Control_Parqueo.py#L196) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [197](10_Control_Parqueo.py#L197) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="10-control-parqueo-l199"></a>

| Línea | Qué hace |
|---:|---|
| [199](10_Control_Parqueo.py#L199) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [200](10_Control_Parqueo.py#L200) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [201](10_Control_Parqueo.py#L201) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [203–217](10_Control_Parqueo.py#L203): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="10-control-parqueo-l218"></a>

| Línea | Qué hace |
|---:|---|
| [218](10_Control_Parqueo.py#L218) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [219](10_Control_Parqueo.py#L219) | Intenta la operación que puede fallar. |
| [220](10_Control_Parqueo.py#L220) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [221](10_Control_Parqueo.py#L221) | Define qué ocurre en la ruta `except OSError`. |
| [222](10_Control_Parqueo.py#L222) | Termina aquí la función y devuelve `None`. |

<a id="10-control-parqueo-l224"></a>

| Línea | Qué hace |
|---:|---|
| [224](10_Control_Parqueo.py#L224) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [225](10_Control_Parqueo.py#L225) | Intenta la operación que puede fallar. |
| [226](10_Control_Parqueo.py#L226) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [227](10_Control_Parqueo.py#L227) | Define qué ocurre en la ruta `except OSError`. |
| [228](10_Control_Parqueo.py#L228) | Termina aquí la función y devuelve `None`. |

<a id="10-control-parqueo-l230"></a>

| Línea | Qué hace |
|---:|---|
| [230](10_Control_Parqueo.py#L230) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [231](10_Control_Parqueo.py#L231) | Ejecuta el programa principal y entrega su código de salida al sistema. |
