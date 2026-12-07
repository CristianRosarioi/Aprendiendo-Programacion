# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [07_Reservas_Hotel.py](07_Reservas_Hotel.py)

SIMULACRO 07 - RECEPCION DE HOTEL Reservar habitaciones, calcular estadia y liberar habitaciones. Practica: arreglos, struct, switch, funciones, validacion, archivos. Modelo sencillo: no se gestionan fechas reales ni reservas futuras.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/07_Reservas_Hotel/07_Reservas_Hotel.cpp).

**Prueba:** comparación con C++. Entrada: `2 101 ↵ Ana Ruiz ↵ 3 0`.

<a id="07-reservas-hotel-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](07_Reservas_Hotel.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](07_Reservas_Hotel.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](07_Reservas_Hotel.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="07-reservas-hotel-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](07_Reservas_Hotel.py#L6) | Define `class Habitacion`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](07_Reservas_Hotel.py#L7) | Guarda `""` en `str`. |
| [8](07_Reservas_Hotel.py#L8) | Guarda `0` en `int`. |
| [9](07_Reservas_Hotel.py#L9) | Guarda `False` en `bool`. |
| [10](07_Reservas_Hotel.py#L10) | Guarda `0.0` en `float`. |
| [12](07_Reservas_Hotel.py#L12) | Guarda `8` en `HAB`. |
| [13](07_Reservas_Hotel.py#L13) | Guarda `[Habitacion() for _ in range(HAB)]` en `habitaciones`. |

<a id="07-reservas-hotel-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](07_Reservas_Hotel.py#L15) | Define `iniciarTarifas` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](07_Reservas_Hotel.py#L16) | Recorre `i in range(0, HAB)`; el límite final de `range` queda fuera del recorrido. |
| [17](07_Reservas_Hotel.py#L17) | Guarda `""` en `habitaciones[i].cliente`. |
| [18](07_Reservas_Hotel.py#L18) | Guarda `0` en `habitaciones[i].noches`. |
| [19](07_Reservas_Hotel.py#L19) | Guarda `False` en `habitaciones[i].ocupada`. |
| [20](07_Reservas_Hotel.py#L20) | Guarda `(1800.0 if i < 4 else 2700.0)` en `habitaciones[i].tarifa`. |

<a id="07-reservas-hotel-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](07_Reservas_Hotel.py#L22) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [23](07_Reservas_Hotel.py#L23) | Guarda `abrir_r("habitaciones.txt")` en `archivo`. |
| [24](07_Reservas_Hotel.py#L24) | Toma esta rama si `archivo is None` se cumple. |
| [25](07_Reservas_Hotel.py#L25) | Termina aquí la función. |
| [26](07_Reservas_Hotel.py#L26) | Guarda `0` en `ocupada`. |
| [27](07_Reservas_Hotel.py#L27) | Guarda `0` en `noches`. |
| [28](07_Reservas_Hotel.py#L28) | Guarda `""` en `nombre`. |
| [29](07_Reservas_Hotel.py#L29) | Recorre `i in range(0, HAB)`; el límite final de `range` queda fuera del recorrido. |
| [30](07_Reservas_Hotel.py#L30) | Guarda `True` en `datoValido1`. |
| [31](07_Reservas_Hotel.py#L31) | Intenta la operación que puede fallar. |
| [32](07_Reservas_Hotel.py#L32) | Guarda `int(palabra_archivo(archivo))` en `ocupada`. |
| [33](07_Reservas_Hotel.py#L33) | Guarda `int(palabra_archivo(archivo))` en `noches`. |
| [34](07_Reservas_Hotel.py#L34) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [35](07_Reservas_Hotel.py#L35) | Guarda `False` en `datoValido1`. |
| [36](07_Reservas_Hotel.py#L36) | Toma esta rama si `not datoValido1` se cumple. |
| [37](07_Reservas_Hotel.py#L37) | Sale del ciclo o de la alternativa actual. |
| [38](07_Reservas_Hotel.py#L38) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [39](07_Reservas_Hotel.py#L39) | Lee una línea completa para `lineaLeida2`. |
| [40](07_Reservas_Hotel.py#L40) | Toma esta rama si `lineaLeida2 is not None` se cumple. |
| [41](07_Reservas_Hotel.py#L41) | Guarda `lineaLeida2` en `nombre`. |
| [42](07_Reservas_Hotel.py#L42) | Toma esta rama si `lineaLeida2 is None` se cumple. |
| [43](07_Reservas_Hotel.py#L43) | Sale del ciclo o de la alternativa actual. |
| [44](07_Reservas_Hotel.py#L44) | Guarda `ocupada == 1` en `habitaciones[i].ocupada`. |
| [45](07_Reservas_Hotel.py#L45) | Guarda `noches` en `habitaciones[i].noches`. |
| [46](07_Reservas_Hotel.py#L46) | Guarda `nombre` en `habitaciones[i].cliente`. |
| [47](07_Reservas_Hotel.py#L47) | Toma esta rama si `archivo is not None` se cumple. |
| [48](07_Reservas_Hotel.py#L48) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="07-reservas-hotel-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](07_Reservas_Hotel.py#L50) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [51](07_Reservas_Hotel.py#L51) | Guarda `abrir_w("habitaciones.txt")` en `archivo`. |
| [52](07_Reservas_Hotel.py#L52) | Toma esta rama si `archivo is None` se cumple. |
| [53](07_Reservas_Hotel.py#L53) | Muestra sin cambiar de línea `"No se guardaron los datos.\n"`. |
| [54](07_Reservas_Hotel.py#L54) | Termina aquí la función. |
| [55](07_Reservas_Hotel.py#L55) | Recorre `i in range(0, HAB)`; el límite final de `range` queda fuera del recorrido. |
| [56](07_Reservas_Hotel.py#L56) | Ejecuta `archivo.write(f"{int(habitaciones[i].ocupada)} {habitaciones[i].noches}\n{habitaciones[i].cliente}\n")` con los valores disponibles en este punto. |
| [57](07_Reservas_Hotel.py#L57) | Toma esta rama si `archivo is not None` se cumple. |
| [58](07_Reservas_Hotel.py#L58) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="07-reservas-hotel-l60"></a>

| Línea | Qué hace |
|---:|---|
| [60](07_Reservas_Hotel.py#L60) | Define `listar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [61](07_Reservas_Hotel.py#L61) | Recorre `i in range(0, HAB)`; el límite final de `range` queda fuera del recorrido. |
| [62](07_Reservas_Hotel.py#L62) | Muestra sin cambiar de línea `f"Habitacion {i + 101} \| RD$ {habitaciones[i].tarifa:.2f} \| "`. |
| [63](07_Reservas_Hotel.py#L63) | Toma esta rama si `habitaciones[i].ocupada` se cumple. |
| [64](07_Reservas_Hotel.py#L64) | Imprime `f"Ocupada: {habitaciones[i].cliente}"`. |
| [65](07_Reservas_Hotel.py#L65) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [66](07_Reservas_Hotel.py#L66) | Muestra sin cambiar de línea `"Disponible\n"`. |

<a id="07-reservas-hotel-l68"></a>

| Línea | Qué hace |
|---:|---|
| [68](07_Reservas_Hotel.py#L68) | Define `reservar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [69](07_Reservas_Hotel.py#L69) | Guarda `0` en `numero`. |
| [70](07_Reservas_Hotel.py#L70) | Guarda `0` en `noches`. |
| [71](07_Reservas_Hotel.py#L71) | Muestra sin cambiar de línea `"Habitacion (101-108): "`. |
| [72](07_Reservas_Hotel.py#L72) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [73](07_Reservas_Hotel.py#L73) | Guarda `numero - 101` en `i`. |
| [74](07_Reservas_Hotel.py#L74) | Toma esta rama si `(i < 0) or (i >= HAB)) or (habitaciones[i].ocupada` se cumple. |
| [75](07_Reservas_Hotel.py#L75) | Muestra sin cambiar de línea `"Habitacion invalida u ocupada.\n"`. |
| [76](07_Reservas_Hotel.py#L76) | Termina aquí la función. |
| [77](07_Reservas_Hotel.py#L77) | Guarda `""` en `nombre`. |
| [78](07_Reservas_Hotel.py#L78) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [79](07_Reservas_Hotel.py#L79) | Muestra sin cambiar de línea `"Nombre del huesped: "`. |
| [80](07_Reservas_Hotel.py#L80) | Lee una línea completa para `nombre`. |
| [81](07_Reservas_Hotel.py#L81) | Muestra sin cambiar de línea `"Noches: "`. |
| [82](07_Reservas_Hotel.py#L82) | Lee el siguiente dato y lo convierte a número para `noches`. |
| [83](07_Reservas_Hotel.py#L83) | Toma esta rama si `nombre == "") or (noches <= 0` se cumple. |
| [84](07_Reservas_Hotel.py#L84) | Muestra sin cambiar de línea `"Datos invalidos.\n"`. |
| [85](07_Reservas_Hotel.py#L85) | Termina aquí la función. |
| [86](07_Reservas_Hotel.py#L86) | Guarda `nombre` en `habitaciones[i].cliente`. |
| [87](07_Reservas_Hotel.py#L87) | Guarda `noches` en `habitaciones[i].noches`. |
| [88](07_Reservas_Hotel.py#L88) | Guarda `True` en `habitaciones[i].ocupada`. |
| [89](07_Reservas_Hotel.py#L89) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [90](07_Reservas_Hotel.py#L90) | Imprime `f"Reserva registrada. Total RD$ {noches * habitaciones[i].tarifa:.2f}"`. |

<a id="07-reservas-hotel-l92"></a>

| Línea | Qué hace |
|---:|---|
| [92](07_Reservas_Hotel.py#L92) | Define `salida` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [93](07_Reservas_Hotel.py#L93) | Guarda `0` en `numero`. |
| [94](07_Reservas_Hotel.py#L94) | Muestra sin cambiar de línea `"Habitacion para salida: "`. |
| [95](07_Reservas_Hotel.py#L95) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [96](07_Reservas_Hotel.py#L96) | Guarda `numero - 101` en `i`. |
| [97](07_Reservas_Hotel.py#L97) | Toma esta rama si `(i < 0) or (i >= HAB)) or (not (habitaciones[i].ocupada)` se cumple. |
| [98](07_Reservas_Hotel.py#L98) | Muestra sin cambiar de línea `"No hay huesped en esa habitacion.\n"`. |
| [99](07_Reservas_Hotel.py#L99) | Termina aquí la función. |
| [100](07_Reservas_Hotel.py#L100) | Imprime `f"Salida de {habitaciones[i].cliente}. Total RD$ {habitaciones[i].noches * habitaciones[i].tarifa:.2f}"`. |
| [101](07_Reservas_Hotel.py#L101) | Guarda `""` en `habitaciones[i].cliente`. |
| [102](07_Reservas_Hotel.py#L102) | Guarda `0` en `habitaciones[i].noches`. |
| [103](07_Reservas_Hotel.py#L103) | Guarda `False` en `habitaciones[i].ocupada`. |
| [104](07_Reservas_Hotel.py#L104) | Ejecuta `guardar()` con los valores disponibles en este punto. |

<a id="07-reservas-hotel-l106"></a>

| Línea | Qué hace |
|---:|---|
| [106](07_Reservas_Hotel.py#L106) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [107](07_Reservas_Hotel.py#L107) | Ejecuta `iniciarTarifas()` con los valores disponibles en este punto. |
| [108](07_Reservas_Hotel.py#L108) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [109](07_Reservas_Hotel.py#L109) | Guarda `0` en `opcion`. |
| [110](07_Reservas_Hotel.py#L110) | Repite el bloque mientras `True` se cumple. |
| [111](07_Reservas_Hotel.py#L111) | Muestra sin cambiar de línea `"\n=== HOTEL ===\n1. Ver habitaciones\n2. Registrar entrada\n3. Registrar salida\n0. Salir\nOpcion: "`. |
| [112](07_Reservas_Hotel.py#L112) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [113](07_Reservas_Hotel.py#L113) | Toma esta rama si `opcion == 1` se cumple. |
| [114](07_Reservas_Hotel.py#L114) | Ejecuta `listar()` con los valores disponibles en este punto. |
| [115](07_Reservas_Hotel.py#L115) | Toma esta rama si `opcion == 2` se cumple. |
| [116](07_Reservas_Hotel.py#L116) | Ejecuta `reservar()` con los valores disponibles en este punto. |
| [117](07_Reservas_Hotel.py#L117) | Toma esta rama si `opcion == 3` se cumple. |
| [118](07_Reservas_Hotel.py#L118) | Ejecuta `salida()` con los valores disponibles en este punto. |
| [119](07_Reservas_Hotel.py#L119) | Toma esta rama si `opcion == 0` se cumple. |
| [120](07_Reservas_Hotel.py#L120) | El bloque no necesita otra operación. |
| [121](07_Reservas_Hotel.py#L121) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [122](07_Reservas_Hotel.py#L122) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [123](07_Reservas_Hotel.py#L123) | Toma esta rama si `opcion == 0` se cumple. |
| [124](07_Reservas_Hotel.py#L124) | Sale del ciclo o de la alternativa actual. |
| [125](07_Reservas_Hotel.py#L125) | Termina aquí la función y devuelve `0`. |
| [128](07_Reservas_Hotel.py#L128) | Guarda `""` en `pendiente`. |

Líneas [130–136](07_Reservas_Hotel.py#L130): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [137–144](07_Reservas_Hotel.py#L137): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [145–154](07_Reservas_Hotel.py#L145): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="07-reservas-hotel-l155"></a>

| Línea | Qué hace |
|---:|---|
| [155](07_Reservas_Hotel.py#L155) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [156](07_Reservas_Hotel.py#L156) | Guarda `leer_caracter()` en `inicial`. |
| [157](07_Reservas_Hotel.py#L157) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [158](07_Reservas_Hotel.py#L158) | Termina aquí la función y devuelve `""`. |
| [159](07_Reservas_Hotel.py#L159) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="07-reservas-hotel-l161"></a>

| Línea | Qué hace |
|---:|---|
| [161](07_Reservas_Hotel.py#L161) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [162](07_Reservas_Hotel.py#L162) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="07-reservas-hotel-l164"></a>

| Línea | Qué hace |
|---:|---|
| [164](07_Reservas_Hotel.py#L164) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [165](07_Reservas_Hotel.py#L165) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [166](07_Reservas_Hotel.py#L166) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [168–182](07_Reservas_Hotel.py#L168): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="07-reservas-hotel-l183"></a>

| Línea | Qué hace |
|---:|---|
| [183](07_Reservas_Hotel.py#L183) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [184](07_Reservas_Hotel.py#L184) | Intenta la operación que puede fallar. |
| [185](07_Reservas_Hotel.py#L185) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [186](07_Reservas_Hotel.py#L186) | Define qué ocurre en la ruta `except OSError`. |
| [187](07_Reservas_Hotel.py#L187) | Termina aquí la función y devuelve `None`. |

<a id="07-reservas-hotel-l189"></a>

| Línea | Qué hace |
|---:|---|
| [189](07_Reservas_Hotel.py#L189) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [190](07_Reservas_Hotel.py#L190) | Intenta la operación que puede fallar. |
| [191](07_Reservas_Hotel.py#L191) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [192](07_Reservas_Hotel.py#L192) | Define qué ocurre en la ruta `except OSError`. |
| [193](07_Reservas_Hotel.py#L193) | Termina aquí la función y devuelve `None`. |

<a id="07-reservas-hotel-l195"></a>

| Línea | Qué hace |
|---:|---|
| [195](07_Reservas_Hotel.py#L195) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [196](07_Reservas_Hotel.py#L196) | Ejecuta el programa principal y entrega su código de salida al sistema. |
