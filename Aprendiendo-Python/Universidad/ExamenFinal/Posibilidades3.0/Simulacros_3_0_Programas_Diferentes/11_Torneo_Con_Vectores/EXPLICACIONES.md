# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [11_Torneo_Con_Vectores.py](11_Torneo_Con_Vectores.py)

SIMULACRO 11 - TORNEO DE JUGADORES CON VECTOR Registrar jugadores, sumar puntos, ordenar resultados y guardar torneo. Practica: vector, struct, funciones, ciclos, bubble sort, fstream.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/11_Torneo_Con_Vectores/11_Torneo_Con_Vectores.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ Ana Ruiz ↵ 1 ↵ Sol Paz ↵ 2 ↵ Sol Paz ↵ 7 0`.

<a id="11-torneo-con-vectores-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](11_Torneo_Con_Vectores.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](11_Torneo_Con_Vectores.py#L3) | Carga `import copy` para usar sus funciones o tipos en este archivo. |
| [4](11_Torneo_Con_Vectores.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](11_Torneo_Con_Vectores.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="11-torneo-con-vectores-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](11_Torneo_Con_Vectores.py#L7) | Define `class Jugador`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](11_Torneo_Con_Vectores.py#L8) | Guarda `""` en `str`. |
| [9](11_Torneo_Con_Vectores.py#L9) | Guarda `0` en `int`. |
| [11](11_Torneo_Con_Vectores.py#L11) | Guarda `[]` en `jugadores`. |

<a id="11-torneo-con-vectores-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](11_Torneo_Con_Vectores.py#L13) | Define `buscar` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [14](11_Torneo_Con_Vectores.py#L14) | Recorre `i in range(0, int(len(jugadores)))`; el límite final de `range` queda fuera del recorrido. |
| [15](11_Torneo_Con_Vectores.py#L15) | Toma esta rama si `jugadores[i].nombre == nombre` se cumple. |
| [16](11_Torneo_Con_Vectores.py#L16) | Termina aquí la función y devuelve `i`. |
| [17](11_Torneo_Con_Vectores.py#L17) | Termina aquí la función y devuelve `-1`. |

<a id="11-torneo-con-vectores-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](11_Torneo_Con_Vectores.py#L19) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [20](11_Torneo_Con_Vectores.py#L20) | Guarda `abrir_r("torneo.txt")` en `archivo`. |
| [21](11_Torneo_Con_Vectores.py#L21) | Toma esta rama si `archivo is None` se cumple. |
| [22](11_Torneo_Con_Vectores.py#L22) | Termina aquí la función. |
| [23](11_Torneo_Con_Vectores.py#L23) | Guarda `Jugador()` en `j`. |
| [24](11_Torneo_Con_Vectores.py#L24) | Repite el bloque mientras `True` se cumple. |
| [25](11_Torneo_Con_Vectores.py#L25) | Lee una línea completa para `lineaLeida1`. |
| [26](11_Torneo_Con_Vectores.py#L26) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [27](11_Torneo_Con_Vectores.py#L27) | Guarda `lineaLeida1` en `j.nombre`. |
| [28](11_Torneo_Con_Vectores.py#L28) | Toma esta rama si `lineaLeida1 is None` se cumple. |
| [29](11_Torneo_Con_Vectores.py#L29) | Sale del ciclo o de la alternativa actual. |
| [30](11_Torneo_Con_Vectores.py#L30) | Toma esta rama si `j.nombre == ""` se cumple. |
| [31](11_Torneo_Con_Vectores.py#L31) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [32](11_Torneo_Con_Vectores.py#L32) | Guarda `True` en `datoValido2`. |
| [33](11_Torneo_Con_Vectores.py#L33) | Intenta la operación que puede fallar. |
| [34](11_Torneo_Con_Vectores.py#L34) | Guarda `int(palabra_archivo(archivo))` en `j.puntos`. |
| [35](11_Torneo_Con_Vectores.py#L35) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [36](11_Torneo_Con_Vectores.py#L36) | Guarda `False` en `datoValido2`. |
| [37](11_Torneo_Con_Vectores.py#L37) | Toma esta rama si `not datoValido2` se cumple. |
| [38](11_Torneo_Con_Vectores.py#L38) | Sale del ciclo o de la alternativa actual. |
| [39](11_Torneo_Con_Vectores.py#L39) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [40](11_Torneo_Con_Vectores.py#L40) | Ejecuta `jugadores.append(copy.deepcopy(j))` con los valores disponibles en este punto. |
| [41](11_Torneo_Con_Vectores.py#L41) | Toma esta rama si `archivo is not None` se cumple. |
| [42](11_Torneo_Con_Vectores.py#L42) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="11-torneo-con-vectores-l44"></a>

| Línea | Qué hace |
|---:|---|
| [44](11_Torneo_Con_Vectores.py#L44) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [45](11_Torneo_Con_Vectores.py#L45) | Guarda `abrir_w("torneo.txt")` en `archivo`. |
| [46](11_Torneo_Con_Vectores.py#L46) | Toma esta rama si `archivo is None` se cumple. |
| [47](11_Torneo_Con_Vectores.py#L47) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [48](11_Torneo_Con_Vectores.py#L48) | Termina aquí la función. |
| [49](11_Torneo_Con_Vectores.py#L49) | Recorre `i in range(0, int(len(jugadores)))`; el límite final de `range` queda fuera del recorrido. |
| [50](11_Torneo_Con_Vectores.py#L50) | Ejecuta `archivo.write(f"{jugadores[i].nombre}\n{jugadores[i].puntos}\n")` con los valores disponibles en este punto. |
| [51](11_Torneo_Con_Vectores.py#L51) | Toma esta rama si `archivo is not None` se cumple. |
| [52](11_Torneo_Con_Vectores.py#L52) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="11-torneo-con-vectores-l54"></a>

| Línea | Qué hace |
|---:|---|
| [54](11_Torneo_Con_Vectores.py#L54) | Define `registrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [55](11_Torneo_Con_Vectores.py#L55) | Guarda `Jugador()` en `j`. |
| [56](11_Torneo_Con_Vectores.py#L56) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [57](11_Torneo_Con_Vectores.py#L57) | Muestra sin cambiar de línea `"Nombre del jugador: "`. |
| [58](11_Torneo_Con_Vectores.py#L58) | Lee una línea completa para `j.nombre`. |
| [59](11_Torneo_Con_Vectores.py#L59) | Toma esta rama si `j.nombre == "") or (buscar(j.nombre) != -1` se cumple. |
| [60](11_Torneo_Con_Vectores.py#L60) | Muestra sin cambiar de línea `"Nombre vacio o repetido.\n"`. |
| [61](11_Torneo_Con_Vectores.py#L61) | Termina aquí la función. |
| [62](11_Torneo_Con_Vectores.py#L62) | Guarda `0` en `j.puntos`. |
| [63](11_Torneo_Con_Vectores.py#L63) | Ejecuta `jugadores.append(copy.deepcopy(j))` con los valores disponibles en este punto. |
| [64](11_Torneo_Con_Vectores.py#L64) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [65](11_Torneo_Con_Vectores.py#L65) | Muestra sin cambiar de línea `"Jugador registrado.\n"`. |

<a id="11-torneo-con-vectores-l67"></a>

| Línea | Qué hace |
|---:|---|
| [67](11_Torneo_Con_Vectores.py#L67) | Define `sumarPuntos` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [68](11_Torneo_Con_Vectores.py#L68) | Guarda `""` en `nombre`. |
| [69](11_Torneo_Con_Vectores.py#L69) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [70](11_Torneo_Con_Vectores.py#L70) | Muestra sin cambiar de línea `"Nombre: "`. |
| [71](11_Torneo_Con_Vectores.py#L71) | Lee una línea completa para `nombre`. |
| [72](11_Torneo_Con_Vectores.py#L72) | Guarda `buscar(nombre)` en `i`. |
| [73](11_Torneo_Con_Vectores.py#L73) | Toma esta rama si `i == -1` se cumple. |
| [74](11_Torneo_Con_Vectores.py#L74) | Muestra sin cambiar de línea `"No existe.\n"`. |
| [75](11_Torneo_Con_Vectores.py#L75) | Termina aquí la función. |
| [76](11_Torneo_Con_Vectores.py#L76) | Guarda `0` en `puntos`. |
| [77](11_Torneo_Con_Vectores.py#L77) | Muestra sin cambiar de línea `"Puntos ganados (positivos): "`. |
| [78](11_Torneo_Con_Vectores.py#L78) | Lee el siguiente dato y lo convierte a número para `puntos`. |
| [79](11_Torneo_Con_Vectores.py#L79) | Toma esta rama si `puntos <= 0` se cumple. |
| [80](11_Torneo_Con_Vectores.py#L80) | Muestra sin cambiar de línea `"Puntos invalidos.\n"`. |
| [81](11_Torneo_Con_Vectores.py#L81) | Termina aquí la función. |
| [82](11_Torneo_Con_Vectores.py#L82) | Añade al valor anterior de `jugadores[i].puntos` la expresión `puntos`. |
| [83](11_Torneo_Con_Vectores.py#L83) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [84](11_Torneo_Con_Vectores.py#L84) | Muestra sin cambiar de línea `"Puntuacion actualizada.\n"`. |

<a id="11-torneo-con-vectores-l86"></a>

| Línea | Qué hace |
|---:|---|
| [86](11_Torneo_Con_Vectores.py#L86) | Define `clasificacion` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [88](11_Torneo_Con_Vectores.py#L88) | Guarda `jugadores` en `ordenados`. |
| [89](11_Torneo_Con_Vectores.py#L89) | Recorre `i in range(0, int(len(ordenados)))`; el límite final de `range` queda fuera del recorrido. |
| [90](11_Torneo_Con_Vectores.py#L90) | Guarda `0` en `j`. |
| [91](11_Torneo_Con_Vectores.py#L91) | Repite el bloque mientras `j + 1 < int(len(ordenados)) - i` se cumple. |
| [92](11_Torneo_Con_Vectores.py#L92) | Toma esta rama si `ordenados[j].puntos < ordenados[j + 1].puntos` se cumple. |
| [93](11_Torneo_Con_Vectores.py#L93) | Guarda `ordenados[j]` en `temp`. |
| [94](11_Torneo_Con_Vectores.py#L94) | Guarda `ordenados[j + 1]` en `ordenados[j]`. |
| [95](11_Torneo_Con_Vectores.py#L95) | Guarda `temp` en `1]`. |
| [96](11_Torneo_Con_Vectores.py#L96) | Añade al valor anterior de `j` la expresión `1`. |
| [97](11_Torneo_Con_Vectores.py#L97) | Toma esta rama si `len(ordenados) == 0` se cumple. |
| [98](11_Torneo_Con_Vectores.py#L98) | Muestra sin cambiar de línea `"Sin jugadores.\n"`. |
| [99](11_Torneo_Con_Vectores.py#L99) | Recorre `i in range(0, int(len(ordenados)))`; el límite final de `range` queda fuera del recorrido. |
| [100](11_Torneo_Con_Vectores.py#L100) | Muestra sin cambiar de línea `f"{i + 1}. {ordenados[i].nombre} - {ordenados[i].puntos} puntos\n"`. |

<a id="11-torneo-con-vectores-l102"></a>

| Línea | Qué hace |
|---:|---|
| [102](11_Torneo_Con_Vectores.py#L102) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [103](11_Torneo_Con_Vectores.py#L103) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [104](11_Torneo_Con_Vectores.py#L104) | Guarda `0` en `opcion`. |
| [105](11_Torneo_Con_Vectores.py#L105) | Repite el bloque mientras `True` se cumple. |
| [106](11_Torneo_Con_Vectores.py#L106) | Muestra sin cambiar de línea `"\n=== TORNEO ===\n1. Registrar jugador\n2. Sumar puntos\n3. Clasificacion\n0. Salir\nOpcion: "`. |
| [107](11_Torneo_Con_Vectores.py#L107) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [108](11_Torneo_Con_Vectores.py#L108) | Toma esta rama si `opcion == 1` se cumple. |
| [109](11_Torneo_Con_Vectores.py#L109) | Ejecuta `registrar()` con los valores disponibles en este punto. |
| [110](11_Torneo_Con_Vectores.py#L110) | Toma esta rama si `opcion == 2` se cumple. |
| [111](11_Torneo_Con_Vectores.py#L111) | Ejecuta `sumarPuntos()` con los valores disponibles en este punto. |
| [112](11_Torneo_Con_Vectores.py#L112) | Toma esta rama si `opcion == 3` se cumple. |
| [113](11_Torneo_Con_Vectores.py#L113) | Ejecuta `clasificacion()` con los valores disponibles en este punto. |
| [114](11_Torneo_Con_Vectores.py#L114) | Toma esta rama si `opcion == 0` se cumple. |
| [115](11_Torneo_Con_Vectores.py#L115) | El bloque no necesita otra operación. |
| [116](11_Torneo_Con_Vectores.py#L116) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [117](11_Torneo_Con_Vectores.py#L117) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [118](11_Torneo_Con_Vectores.py#L118) | Toma esta rama si `opcion == 0` se cumple. |
| [119](11_Torneo_Con_Vectores.py#L119) | Sale del ciclo o de la alternativa actual. |
| [120](11_Torneo_Con_Vectores.py#L120) | Termina aquí la función y devuelve `0`. |
| [123](11_Torneo_Con_Vectores.py#L123) | Guarda `""` en `pendiente`. |

Líneas [125–131](11_Torneo_Con_Vectores.py#L125): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [132–139](11_Torneo_Con_Vectores.py#L132): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [140–149](11_Torneo_Con_Vectores.py#L140): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="11-torneo-con-vectores-l150"></a>

| Línea | Qué hace |
|---:|---|
| [150](11_Torneo_Con_Vectores.py#L150) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [151](11_Torneo_Con_Vectores.py#L151) | Guarda `leer_caracter()` en `inicial`. |
| [152](11_Torneo_Con_Vectores.py#L152) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [153](11_Torneo_Con_Vectores.py#L153) | Termina aquí la función y devuelve `""`. |
| [154](11_Torneo_Con_Vectores.py#L154) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="11-torneo-con-vectores-l156"></a>

| Línea | Qué hace |
|---:|---|
| [156](11_Torneo_Con_Vectores.py#L156) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [157](11_Torneo_Con_Vectores.py#L157) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="11-torneo-con-vectores-l159"></a>

| Línea | Qué hace |
|---:|---|
| [159](11_Torneo_Con_Vectores.py#L159) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [160](11_Torneo_Con_Vectores.py#L160) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [161](11_Torneo_Con_Vectores.py#L161) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [163–177](11_Torneo_Con_Vectores.py#L163): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="11-torneo-con-vectores-l178"></a>

| Línea | Qué hace |
|---:|---|
| [178](11_Torneo_Con_Vectores.py#L178) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [179](11_Torneo_Con_Vectores.py#L179) | Intenta la operación que puede fallar. |
| [180](11_Torneo_Con_Vectores.py#L180) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [181](11_Torneo_Con_Vectores.py#L181) | Define qué ocurre en la ruta `except OSError`. |
| [182](11_Torneo_Con_Vectores.py#L182) | Termina aquí la función y devuelve `None`. |

<a id="11-torneo-con-vectores-l184"></a>

| Línea | Qué hace |
|---:|---|
| [184](11_Torneo_Con_Vectores.py#L184) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [185](11_Torneo_Con_Vectores.py#L185) | Intenta la operación que puede fallar. |
| [186](11_Torneo_Con_Vectores.py#L186) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [187](11_Torneo_Con_Vectores.py#L187) | Define qué ocurre en la ruta `except OSError`. |
| [188](11_Torneo_Con_Vectores.py#L188) | Termina aquí la función y devuelve `None`. |

<a id="11-torneo-con-vectores-l190"></a>

| Línea | Qué hace |
|---:|---|
| [190](11_Torneo_Con_Vectores.py#L190) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [191](11_Torneo_Con_Vectores.py#L191) | Ejecuta el programa principal y entrega su código de salida al sistema. |
