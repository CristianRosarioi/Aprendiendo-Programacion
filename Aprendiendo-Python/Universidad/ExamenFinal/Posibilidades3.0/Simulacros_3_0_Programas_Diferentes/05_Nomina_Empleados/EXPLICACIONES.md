# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [05_Nomina_Empleados.py](05_Nomina_Empleados.py)

SIMULACRO 05 - CALCULO DE NOMINA Registrar empleados, horas trabajadas, horas extra y pago neto. Practica: struct, arreglos, funciones, switch, calculos y archivos. Las tasas son supuestos del ejercicio, no reglas laborales oficiales.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/05_Nomina_Empleados/05_Nomina_Empleados.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ E1 ↵ Ana Ruiz ↵ 100 42 2 ↵ E1 ↵ 45 3 0`.

<a id="05-nomina-empleados-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](05_Nomina_Empleados.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](05_Nomina_Empleados.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](05_Nomina_Empleados.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="05-nomina-empleados-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](05_Nomina_Empleados.py#L6) | Define `class Empleado`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](05_Nomina_Empleados.py#L7) | Guarda `""` en `str`. |
| [8](05_Nomina_Empleados.py#L8) | Guarda `""` en `str`. |
| [9](05_Nomina_Empleados.py#L9) | Guarda `0.0` en `float`. |
| [10](05_Nomina_Empleados.py#L10) | Guarda `0.0` en `float`. |
| [12](05_Nomina_Empleados.py#L12) | Guarda `50` en `MAX`. |
| [13](05_Nomina_Empleados.py#L13) | Guarda `[Empleado() for _ in range(MAX)]` en `empleados`. |
| [14](05_Nomina_Empleados.py#L14) | Guarda `0` en `cantidad`. |

<a id="05-nomina-empleados-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](05_Nomina_Empleados.py#L16) | Define `sueldoBruto` con los parámetros `e`. El cuerpo se ejecuta al invocarla. |
| [17](05_Nomina_Empleados.py#L17) | Toma esta rama si `e.horas <= 40` se cumple. |
| [18](05_Nomina_Empleados.py#L18) | Termina aquí la función y devuelve `e.horas * e.tarifa`. |
| [19](05_Nomina_Empleados.py#L19) | Termina aquí la función y devuelve `40 * e.tarifa + (e.horas - 40) * e.tarifa * 1.5`. |

<a id="05-nomina-empleados-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](05_Nomina_Empleados.py#L21) | Define `descuento` con los parámetros `e`. El cuerpo se ejecuta al invocarla. |
| [22](05_Nomina_Empleados.py#L22) | Termina aquí la función y devuelve `sueldoBruto(e) * 0.05`. |

<a id="05-nomina-empleados-l24"></a>

| Línea | Qué hace |
|---:|---|
| [24](05_Nomina_Empleados.py#L24) | Define `sueldoNeto` con los parámetros `e`. El cuerpo se ejecuta al invocarla. |
| [25](05_Nomina_Empleados.py#L25) | Termina aquí la función y devuelve `sueldoBruto(e) - descuento(e)`. |

<a id="05-nomina-empleados-l27"></a>

| Línea | Qué hace |
|---:|---|
| [27](05_Nomina_Empleados.py#L27) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [28](05_Nomina_Empleados.py#L28) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [29](05_Nomina_Empleados.py#L29) | Guarda `abrir_r("nomina.txt")` en `archivo`. |
| [30](05_Nomina_Empleados.py#L30) | Toma esta rama si `archivo is None` se cumple. |
| [31](05_Nomina_Empleados.py#L31) | Termina aquí la función. |
| [32](05_Nomina_Empleados.py#L32) | Repite el bloque mientras `True` se cumple. |
| [33](05_Nomina_Empleados.py#L33) | Guarda `cantidad < MAX` en `condicion2`. |
| [34](05_Nomina_Empleados.py#L34) | Toma esta rama si `condicion2` se cumple. |
| [35](05_Nomina_Empleados.py#L35) | Lee una línea completa para `lineaLeida1`. |
| [36](05_Nomina_Empleados.py#L36) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [37](05_Nomina_Empleados.py#L37) | Guarda `lineaLeida1` en `empleados[cantidad].codigo`. |
| [38](05_Nomina_Empleados.py#L38) | Guarda `lineaLeida1 is not None` en `condicion2`. |
| [39](05_Nomina_Empleados.py#L39) | Toma esta rama si `not condicion2` se cumple. |
| [40](05_Nomina_Empleados.py#L40) | Sale del ciclo o de la alternativa actual. |
| [41](05_Nomina_Empleados.py#L41) | Toma esta rama si `empleados[cantidad].codigo == ""` se cumple. |
| [42](05_Nomina_Empleados.py#L42) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [43](05_Nomina_Empleados.py#L43) | Lee una línea completa para `lineaLeida3`. |
| [44](05_Nomina_Empleados.py#L44) | Toma esta rama si `lineaLeida3 is not None` se cumple. |
| [45](05_Nomina_Empleados.py#L45) | Guarda `lineaLeida3` en `empleados[cantidad].nombre`. |
| [46](05_Nomina_Empleados.py#L46) | Toma esta rama si `lineaLeida3 is None` se cumple. |
| [47](05_Nomina_Empleados.py#L47) | Sale del ciclo o de la alternativa actual. |
| [48](05_Nomina_Empleados.py#L48) | Guarda `True` en `datoValido4`. |
| [49](05_Nomina_Empleados.py#L49) | Intenta la operación que puede fallar. |
| [50](05_Nomina_Empleados.py#L50) | Guarda `float(palabra_archivo(archivo))` en `empleados[cantidad].tarifa`. |
| [51](05_Nomina_Empleados.py#L51) | Guarda `float(palabra_archivo(archivo))` en `empleados[cantidad].horas`. |
| [52](05_Nomina_Empleados.py#L52) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [53](05_Nomina_Empleados.py#L53) | Guarda `False` en `datoValido4`. |
| [54](05_Nomina_Empleados.py#L54) | Toma esta rama si `not datoValido4` se cumple. |
| [55](05_Nomina_Empleados.py#L55) | Sale del ciclo o de la alternativa actual. |
| [56](05_Nomina_Empleados.py#L56) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [57](05_Nomina_Empleados.py#L57) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [58](05_Nomina_Empleados.py#L58) | Toma esta rama si `archivo is not None` se cumple. |
| [59](05_Nomina_Empleados.py#L59) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="05-nomina-empleados-l61"></a>

| Línea | Qué hace |
|---:|---|
| [61](05_Nomina_Empleados.py#L61) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [62](05_Nomina_Empleados.py#L62) | Guarda `abrir_w("nomina.txt")` en `archivo`. |
| [63](05_Nomina_Empleados.py#L63) | Toma esta rama si `archivo is None` se cumple. |
| [64](05_Nomina_Empleados.py#L64) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [65](05_Nomina_Empleados.py#L65) | Termina aquí la función. |
| [66](05_Nomina_Empleados.py#L66) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [67](05_Nomina_Empleados.py#L67) | Ejecuta `archivo.write(f"{empleados[i].codigo}\n{empleados[i].nombre}\n{empleados[i].tarifa:.6g} {empleados[i].horas:.6g}\n")` con los valores disponibles en este punto. |
| [68](05_Nomina_Empleados.py#L68) | Toma esta rama si `archivo is not None` se cumple. |
| [69](05_Nomina_Empleados.py#L69) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="05-nomina-empleados-l71"></a>

| Línea | Qué hace |
|---:|---|
| [71](05_Nomina_Empleados.py#L71) | Define `registrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [72](05_Nomina_Empleados.py#L72) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [73](05_Nomina_Empleados.py#L73) | Toma esta rama si `cantidad == MAX` se cumple. |
| [74](05_Nomina_Empleados.py#L74) | Muestra sin cambiar de línea `"Limite alcanzado.\n"`. |
| [75](05_Nomina_Empleados.py#L75) | Termina aquí la función. |
| [76](05_Nomina_Empleados.py#L76) | Guarda `Empleado()` en `e`. |
| [77](05_Nomina_Empleados.py#L77) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [78](05_Nomina_Empleados.py#L78) | Muestra sin cambiar de línea `"Codigo: "`. |
| [79](05_Nomina_Empleados.py#L79) | Lee una línea completa para `e.codigo`. |
| [80](05_Nomina_Empleados.py#L80) | Muestra sin cambiar de línea `"Nombre: "`. |
| [81](05_Nomina_Empleados.py#L81) | Lee una línea completa para `e.nombre`. |
| [82](05_Nomina_Empleados.py#L82) | Muestra sin cambiar de línea `"Pago por hora: "`. |
| [83](05_Nomina_Empleados.py#L83) | Lee el siguiente dato y lo convierte a número para `e.tarifa`. |
| [84](05_Nomina_Empleados.py#L84) | Muestra sin cambiar de línea `"Horas de la semana: "`. |
| [85](05_Nomina_Empleados.py#L85) | Lee el siguiente dato y lo convierte a número para `e.horas`. |
| [86](05_Nomina_Empleados.py#L86) | Toma esta rama si `((e.codigo == "") or (e.nombre == "")) or (e.tarifa <= 0)) or (e.horas < 0` se cumple. |
| [87](05_Nomina_Empleados.py#L87) | Muestra sin cambiar de línea `"Datos invalidos.\n"`. |
| [88](05_Nomina_Empleados.py#L88) | Termina aquí la función. |
| [89](05_Nomina_Empleados.py#L89) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [90](05_Nomina_Empleados.py#L90) | Toma esta rama si `empleados[i].codigo == e.codigo` se cumple. |
| [91](05_Nomina_Empleados.py#L91) | Muestra sin cambiar de línea `"Codigo repetido.\n"`. |
| [92](05_Nomina_Empleados.py#L92) | Termina aquí la función. |
| [93](05_Nomina_Empleados.py#L93) | Guarda `e` en `empleados[cantidad]`. |
| [94](05_Nomina_Empleados.py#L94) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [95](05_Nomina_Empleados.py#L95) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [96](05_Nomina_Empleados.py#L96) | Muestra sin cambiar de línea `"Empleado agregado.\n"`. |

<a id="05-nomina-empleados-l98"></a>

| Línea | Qué hace |
|---:|---|
| [98](05_Nomina_Empleados.py#L98) | Define `reporte` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [99](05_Nomina_Empleados.py#L99) | Guarda `0` en `total`. |
| [100](05_Nomina_Empleados.py#L100) | Imprime `f"{"Empleado":<23}{"Bruto":>12}{"Descuento":>12}{"Neto":>12}"`. |
| [101](05_Nomina_Empleados.py#L101) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [102](05_Nomina_Empleados.py#L102) | Imprime `f"{empleados[i].nombre:<23}{sueldoBruto(empleados[i]):>12.2f}{descuento(empleados[i]):>12.2f}{sueldoNeto(…`. |
| [103](05_Nomina_Empleados.py#L103) | Añade al valor anterior de `total` la expresión `sueldoNeto(empleados[i])`. |
| [104](05_Nomina_Empleados.py#L104) | Imprime `f"TOTAL A PAGAR: RD$ {total:.2f}"`. |

<a id="05-nomina-empleados-l106"></a>

| Línea | Qué hace |
|---:|---|
| [106](05_Nomina_Empleados.py#L106) | Define `actualizarHoras` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [107](05_Nomina_Empleados.py#L107) | Guarda `""` en `codigo`. |
| [108](05_Nomina_Empleados.py#L108) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [109](05_Nomina_Empleados.py#L109) | Muestra sin cambiar de línea `"Codigo del empleado: "`. |
| [110](05_Nomina_Empleados.py#L110) | Lee una línea completa para `codigo`. |
| [111](05_Nomina_Empleados.py#L111) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [112](05_Nomina_Empleados.py#L112) | Toma esta rama si `empleados[i].codigo == codigo` se cumple. |
| [113](05_Nomina_Empleados.py#L113) | Guarda `0.0` en `horas`. |
| [114](05_Nomina_Empleados.py#L114) | Muestra sin cambiar de línea `"Nuevas horas: "`. |
| [115](05_Nomina_Empleados.py#L115) | Lee el siguiente dato y lo convierte a número para `horas`. |
| [116](05_Nomina_Empleados.py#L116) | Toma esta rama si `horas < 0` se cumple. |
| [117](05_Nomina_Empleados.py#L117) | Muestra sin cambiar de línea `"Horas invalidas.\n"`. |
| [118](05_Nomina_Empleados.py#L118) | Termina aquí la función. |
| [119](05_Nomina_Empleados.py#L119) | Guarda `horas` en `empleados[i].horas`. |
| [120](05_Nomina_Empleados.py#L120) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [121](05_Nomina_Empleados.py#L121) | Muestra sin cambiar de línea `"Horas actualizadas.\n"`. |
| [122](05_Nomina_Empleados.py#L122) | Termina aquí la función. |
| [123](05_Nomina_Empleados.py#L123) | Muestra sin cambiar de línea `"No encontrado.\n"`. |

<a id="05-nomina-empleados-l125"></a>

| Línea | Qué hace |
|---:|---|
| [125](05_Nomina_Empleados.py#L125) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [126](05_Nomina_Empleados.py#L126) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [127](05_Nomina_Empleados.py#L127) | Guarda `0` en `opcion`. |
| [128](05_Nomina_Empleados.py#L128) | Repite el bloque mientras `True` se cumple. |
| [129](05_Nomina_Empleados.py#L129) | Muestra sin cambiar de línea `"\n=== NOMINA SEMANAL ===\n1. Registrar empleado\n2. Cambiar horas\n3. Ver nomina\n0. Salir\nOpcion: "`. |
| [130](05_Nomina_Empleados.py#L130) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [131](05_Nomina_Empleados.py#L131) | Toma esta rama si `opcion == 1` se cumple. |
| [132](05_Nomina_Empleados.py#L132) | Ejecuta `registrar()` con los valores disponibles en este punto. |
| [133](05_Nomina_Empleados.py#L133) | Toma esta rama si `opcion == 2` se cumple. |
| [134](05_Nomina_Empleados.py#L134) | Ejecuta `actualizarHoras()` con los valores disponibles en este punto. |
| [135](05_Nomina_Empleados.py#L135) | Toma esta rama si `opcion == 3` se cumple. |
| [136](05_Nomina_Empleados.py#L136) | Ejecuta `reporte()` con los valores disponibles en este punto. |
| [137](05_Nomina_Empleados.py#L137) | Toma esta rama si `opcion == 0` se cumple. |
| [138](05_Nomina_Empleados.py#L138) | El bloque no necesita otra operación. |
| [139](05_Nomina_Empleados.py#L139) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [140](05_Nomina_Empleados.py#L140) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [141](05_Nomina_Empleados.py#L141) | Toma esta rama si `opcion == 0` se cumple. |
| [142](05_Nomina_Empleados.py#L142) | Sale del ciclo o de la alternativa actual. |
| [143](05_Nomina_Empleados.py#L143) | Termina aquí la función y devuelve `0`. |
| [146](05_Nomina_Empleados.py#L146) | Guarda `""` en `pendiente`. |

Líneas [148–154](05_Nomina_Empleados.py#L148): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [155–162](05_Nomina_Empleados.py#L155): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [163–172](05_Nomina_Empleados.py#L163): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="05-nomina-empleados-l173"></a>

| Línea | Qué hace |
|---:|---|
| [173](05_Nomina_Empleados.py#L173) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [174](05_Nomina_Empleados.py#L174) | Guarda `leer_caracter()` en `inicial`. |
| [175](05_Nomina_Empleados.py#L175) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [176](05_Nomina_Empleados.py#L176) | Termina aquí la función y devuelve `""`. |
| [177](05_Nomina_Empleados.py#L177) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="05-nomina-empleados-l179"></a>

| Línea | Qué hace |
|---:|---|
| [179](05_Nomina_Empleados.py#L179) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [180](05_Nomina_Empleados.py#L180) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="05-nomina-empleados-l182"></a>

| Línea | Qué hace |
|---:|---|
| [182](05_Nomina_Empleados.py#L182) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [183](05_Nomina_Empleados.py#L183) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [184](05_Nomina_Empleados.py#L184) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [186–200](05_Nomina_Empleados.py#L186): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="05-nomina-empleados-l201"></a>

| Línea | Qué hace |
|---:|---|
| [201](05_Nomina_Empleados.py#L201) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [202](05_Nomina_Empleados.py#L202) | Intenta la operación que puede fallar. |
| [203](05_Nomina_Empleados.py#L203) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [204](05_Nomina_Empleados.py#L204) | Define qué ocurre en la ruta `except OSError`. |
| [205](05_Nomina_Empleados.py#L205) | Termina aquí la función y devuelve `None`. |

<a id="05-nomina-empleados-l207"></a>

| Línea | Qué hace |
|---:|---|
| [207](05_Nomina_Empleados.py#L207) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [208](05_Nomina_Empleados.py#L208) | Intenta la operación que puede fallar. |
| [209](05_Nomina_Empleados.py#L209) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [210](05_Nomina_Empleados.py#L210) | Define qué ocurre en la ruta `except OSError`. |
| [211](05_Nomina_Empleados.py#L211) | Termina aquí la función y devuelve `None`. |

<a id="05-nomina-empleados-l213"></a>

| Línea | Qué hace |
|---:|---|
| [213](05_Nomina_Empleados.py#L213) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [214](05_Nomina_Empleados.py#L214) | Ejecuta el programa principal y entrega su código de salida al sistema. |
