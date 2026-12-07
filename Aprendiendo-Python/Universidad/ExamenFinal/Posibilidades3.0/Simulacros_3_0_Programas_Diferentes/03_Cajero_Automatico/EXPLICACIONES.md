# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [03_Cajero_Automatico.py](03_Cajero_Automatico.py)

SIMULACRO 03 - CAJERO AUTOMATICO Programa distinto: inicio de sesion, saldo, depositos, retiros y transferencias. Practica: funciones, struct, arreglos, while, switch, fstream. Solo simulacion escolar: no guardar contrasenas reales en texto plano.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/03_Cajero_Automatico/03_Cajero_Automatico.cpp).

**Prueba:** comparación con C++. Entrada: `demo prueba 1 2 100 3 25 4 sol 50 0`.

<a id="03-cajero-automatico-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](03_Cajero_Automatico.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](03_Cajero_Automatico.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](03_Cajero_Automatico.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="03-cajero-automatico-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](03_Cajero_Automatico.py#L6) | Define `class Cuenta`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](03_Cajero_Automatico.py#L7) | Guarda `""` en `str`. |
| [8](03_Cajero_Automatico.py#L8) | Guarda `""` en `str`. |
| [9](03_Cajero_Automatico.py#L9) | Guarda `0.0` en `float`. |
| [11](03_Cajero_Automatico.py#L11) | Guarda `20` en `MAX`. |
| [12](03_Cajero_Automatico.py#L12) | Guarda `[Cuenta() for _ in range(MAX)]` en `cuentas`. |
| [13](03_Cajero_Automatico.py#L13) | Guarda `0` en `cantidad`. |

<a id="03-cajero-automatico-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](03_Cajero_Automatico.py#L15) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](03_Cajero_Automatico.py#L16) | Las asignaciones actualizan `cantidad` del módulo y no crean otra variable local. |
| [17](03_Cajero_Automatico.py#L17) | Guarda `abrir_r("cuentas.txt")` en `archivo`. |
| [18](03_Cajero_Automatico.py#L18) | Toma esta rama si `archivo is None` se cumple. |
| [20](03_Cajero_Automatico.py#L20) | Guarda `"ana"` en `cuentas[0].usuario`. |
| [21](03_Cajero_Automatico.py#L21) | Guarda `"1111"` en `cuentas[0].clave`. |
| [22](03_Cajero_Automatico.py#L22) | Guarda `10000` en `cuentas[0].saldo`. |
| [23](03_Cajero_Automatico.py#L23) | Guarda `"luis"` en `cuentas[1].usuario`. |
| [24](03_Cajero_Automatico.py#L24) | Guarda `"2222"` en `cuentas[1].clave`. |
| [25](03_Cajero_Automatico.py#L25) | Guarda `5000` en `cuentas[1].saldo`. |
| [26](03_Cajero_Automatico.py#L26) | Guarda `2` en `cantidad`. |
| [27](03_Cajero_Automatico.py#L27) | Termina aquí la función. |
| [28](03_Cajero_Automatico.py#L28) | Repite el bloque mientras `True` se cumple. |
| [29](03_Cajero_Automatico.py#L29) | Guarda `cantidad < MAX` en `condicion2`. |
| [30](03_Cajero_Automatico.py#L30) | Toma esta rama si `condicion2` se cumple. |
| [31](03_Cajero_Automatico.py#L31) | Lee una línea completa para `lineaLeida1`. |
| [32](03_Cajero_Automatico.py#L32) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [33](03_Cajero_Automatico.py#L33) | Guarda `lineaLeida1` en `cuentas[cantidad].usuario`. |
| [34](03_Cajero_Automatico.py#L34) | Guarda `lineaLeida1 is not None` en `condicion2`. |
| [35](03_Cajero_Automatico.py#L35) | Toma esta rama si `not condicion2` se cumple. |
| [36](03_Cajero_Automatico.py#L36) | Sale del ciclo o de la alternativa actual. |
| [37](03_Cajero_Automatico.py#L37) | Toma esta rama si `cuentas[cantidad].usuario == ""` se cumple. |
| [38](03_Cajero_Automatico.py#L38) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [39](03_Cajero_Automatico.py#L39) | Lee una línea completa para `lineaLeida3`. |
| [40](03_Cajero_Automatico.py#L40) | Toma esta rama si `lineaLeida3 is not None` se cumple. |
| [41](03_Cajero_Automatico.py#L41) | Guarda `lineaLeida3` en `cuentas[cantidad].clave`. |
| [42](03_Cajero_Automatico.py#L42) | Toma esta rama si `lineaLeida3 is None` se cumple. |
| [43](03_Cajero_Automatico.py#L43) | Sale del ciclo o de la alternativa actual. |
| [44](03_Cajero_Automatico.py#L44) | Guarda `True` en `datoValido4`. |
| [45](03_Cajero_Automatico.py#L45) | Intenta la operación que puede fallar. |
| [46](03_Cajero_Automatico.py#L46) | Guarda `float(palabra_archivo(archivo))` en `cuentas[cantidad].saldo`. |
| [47](03_Cajero_Automatico.py#L47) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [48](03_Cajero_Automatico.py#L48) | Guarda `False` en `datoValido4`. |
| [49](03_Cajero_Automatico.py#L49) | Toma esta rama si `not datoValido4` se cumple. |
| [50](03_Cajero_Automatico.py#L50) | Sale del ciclo o de la alternativa actual. |
| [51](03_Cajero_Automatico.py#L51) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [52](03_Cajero_Automatico.py#L52) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [53](03_Cajero_Automatico.py#L53) | Toma esta rama si `archivo is not None` se cumple. |
| [54](03_Cajero_Automatico.py#L54) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="03-cajero-automatico-l56"></a>

| Línea | Qué hace |
|---:|---|
| [56](03_Cajero_Automatico.py#L56) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [57](03_Cajero_Automatico.py#L57) | Guarda `abrir_w("cuentas.txt")` en `archivo`. |
| [58](03_Cajero_Automatico.py#L58) | Toma esta rama si `archivo is None` se cumple. |
| [59](03_Cajero_Automatico.py#L59) | Muestra sin cambiar de línea `"No se pudo guardar cuentas.txt\n"`. |
| [60](03_Cajero_Automatico.py#L60) | Termina aquí la función. |
| [61](03_Cajero_Automatico.py#L61) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [62](03_Cajero_Automatico.py#L62) | Ejecuta `archivo.write(f"{cuentas[i].usuario}\n{cuentas[i].clave}\n{cuentas[i].saldo:.6g}\n")` con los valores disponibles en este punto. |
| [63](03_Cajero_Automatico.py#L63) | Toma esta rama si `archivo is not None` se cumple. |
| [64](03_Cajero_Automatico.py#L64) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="03-cajero-automatico-l66"></a>

| Línea | Qué hace |
|---:|---|
| [66](03_Cajero_Automatico.py#L66) | Define `iniciarSesion` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [67](03_Cajero_Automatico.py#L67) | Guarda `""` en `usuario`. |
| [68](03_Cajero_Automatico.py#L68) | Guarda `""` en `clave`. |
| [69](03_Cajero_Automatico.py#L69) | Recorre `intento in range(1, 3 + 1)`; el límite final de `range` queda fuera del recorrido. |
| [70](03_Cajero_Automatico.py#L70) | Muestra sin cambiar de línea `"Usuario: "`. |
| [71](03_Cajero_Automatico.py#L71) | Lee el siguiente dato para `usuario`. |
| [72](03_Cajero_Automatico.py#L72) | Muestra sin cambiar de línea `"Clave: "`. |
| [73](03_Cajero_Automatico.py#L73) | Lee el siguiente dato para `clave`. |
| [74](03_Cajero_Automatico.py#L74) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [75](03_Cajero_Automatico.py#L75) | Toma esta rama si `cuentas[i].usuario == usuario) and (cuentas[i].clave == clave` se cumple. |
| [76](03_Cajero_Automatico.py#L76) | Termina aquí la función y devuelve `i`. |
| [77](03_Cajero_Automatico.py#L77) | Muestra sin cambiar de línea `f"Datos incorrectos. Intento {intento} de 3.\n"`. |
| [78](03_Cajero_Automatico.py#L78) | Termina aquí la función y devuelve `-1`. |

<a id="03-cajero-automatico-l80"></a>

| Línea | Qué hace |
|---:|---|
| [80](03_Cajero_Automatico.py#L80) | Define `depositar` con los parámetros `i`. El cuerpo se ejecuta al invocarla. |
| [81](03_Cajero_Automatico.py#L81) | Guarda `0.0` en `monto`. |
| [82](03_Cajero_Automatico.py#L82) | Muestra sin cambiar de línea `"Monto a depositar: "`. |
| [83](03_Cajero_Automatico.py#L83) | Lee el siguiente dato y lo convierte a número para `monto`. |
| [84](03_Cajero_Automatico.py#L84) | Toma esta rama si `monto <= 0` se cumple. |
| [85](03_Cajero_Automatico.py#L85) | Muestra sin cambiar de línea `"Monto invalido.\n"`. |
| [86](03_Cajero_Automatico.py#L86) | Termina aquí la función. |
| [87](03_Cajero_Automatico.py#L87) | Añade al valor anterior de `cuentas[i].saldo` la expresión `monto`. |
| [88](03_Cajero_Automatico.py#L88) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [89](03_Cajero_Automatico.py#L89) | Muestra sin cambiar de línea `"Deposito realizado.\n"`. |

<a id="03-cajero-automatico-l91"></a>

| Línea | Qué hace |
|---:|---|
| [91](03_Cajero_Automatico.py#L91) | Define `retirar` con los parámetros `i`. El cuerpo se ejecuta al invocarla. |
| [92](03_Cajero_Automatico.py#L92) | Guarda `0.0` en `monto`. |
| [93](03_Cajero_Automatico.py#L93) | Muestra sin cambiar de línea `"Monto a retirar: "`. |
| [94](03_Cajero_Automatico.py#L94) | Lee el siguiente dato y lo convierte a número para `monto`. |
| [95](03_Cajero_Automatico.py#L95) | Toma esta rama si `monto <= 0) or (monto > cuentas[i].saldo` se cumple. |
| [96](03_Cajero_Automatico.py#L96) | Muestra sin cambiar de línea `"Monto invalido o saldo insuficiente.\n"`. |
| [97](03_Cajero_Automatico.py#L97) | Termina aquí la función. |
| [98](03_Cajero_Automatico.py#L98) | Resta del valor anterior de `cuentas[i].saldo` la expresión `monto`. |
| [99](03_Cajero_Automatico.py#L99) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [100](03_Cajero_Automatico.py#L100) | Muestra sin cambiar de línea `"Retiro realizado.\n"`. |

<a id="03-cajero-automatico-l102"></a>

| Línea | Qué hace |
|---:|---|
| [102](03_Cajero_Automatico.py#L102) | Define `transferir` con los parámetros `i`. El cuerpo se ejecuta al invocarla. |
| [103](03_Cajero_Automatico.py#L103) | Guarda `""` en `destinatario`. |
| [104](03_Cajero_Automatico.py#L104) | Guarda `0.0` en `monto`. |
| [105](03_Cajero_Automatico.py#L105) | Guarda `-1` en `destino`. |
| [106](03_Cajero_Automatico.py#L106) | Muestra sin cambiar de línea `"Usuario destinatario: "`. |
| [107](03_Cajero_Automatico.py#L107) | Lee el siguiente dato para `destinatario`. |
| [108](03_Cajero_Automatico.py#L108) | Recorre `j in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [109](03_Cajero_Automatico.py#L109) | Toma esta rama si `cuentas[j].usuario == destinatario` se cumple. |
| [110](03_Cajero_Automatico.py#L110) | Guarda `j` en `destino`. |
| [111](03_Cajero_Automatico.py#L111) | Toma esta rama si `destino == -1) or (destino == i` se cumple. |
| [112](03_Cajero_Automatico.py#L112) | Muestra sin cambiar de línea `"Destinatario invalido.\n"`. |
| [113](03_Cajero_Automatico.py#L113) | Termina aquí la función. |
| [114](03_Cajero_Automatico.py#L114) | Muestra sin cambiar de línea `"Monto: "`. |
| [115](03_Cajero_Automatico.py#L115) | Lee el siguiente dato y lo convierte a número para `monto`. |
| [116](03_Cajero_Automatico.py#L116) | Toma esta rama si `monto <= 0) or (monto > cuentas[i].saldo` se cumple. |
| [117](03_Cajero_Automatico.py#L117) | Muestra sin cambiar de línea `"Saldo insuficiente o monto invalido.\n"`. |
| [118](03_Cajero_Automatico.py#L118) | Termina aquí la función. |
| [119](03_Cajero_Automatico.py#L119) | Resta del valor anterior de `cuentas[i].saldo` la expresión `monto`. |
| [120](03_Cajero_Automatico.py#L120) | Añade al valor anterior de `cuentas[destino].saldo` la expresión `monto`. |
| [121](03_Cajero_Automatico.py#L121) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [122](03_Cajero_Automatico.py#L122) | Muestra sin cambiar de línea `"Transferencia realizada.\n"`. |

<a id="03-cajero-automatico-l124"></a>

| Línea | Qué hace |
|---:|---|
| [124](03_Cajero_Automatico.py#L124) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [125](03_Cajero_Automatico.py#L125) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [126](03_Cajero_Automatico.py#L126) | Toma esta rama si `cantidad == 0` se cumple. |
| [127](03_Cajero_Automatico.py#L127) | Muestra sin cambiar de línea `"No hay cuentas registradas.\n"`. |
| [128](03_Cajero_Automatico.py#L128) | Termina aquí la función y devuelve `0`. |
| [129](03_Cajero_Automatico.py#L129) | Guarda `iniciarSesion()` en `i`. |
| [130](03_Cajero_Automatico.py#L130) | Toma esta rama si `i == -1` se cumple. |
| [131](03_Cajero_Automatico.py#L131) | Muestra sin cambiar de línea `"Acceso bloqueado.\n"`. |
| [132](03_Cajero_Automatico.py#L132) | Termina aquí la función y devuelve `0`. |
| [133](03_Cajero_Automatico.py#L133) | Guarda `0` en `opcion`. |
| [134](03_Cajero_Automatico.py#L134) | Repite el bloque mientras `True` se cumple. |
| [135](03_Cajero_Automatico.py#L135) | Muestra sin cambiar de línea `f"\n=== CAJERO: {cuentas[i].usuario} ===\n1. Ver saldo\n2. Depositar\n3. Retirar\n4. Transferir\n0. Salir…`. |
| [136](03_Cajero_Automatico.py#L136) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [137](03_Cajero_Automatico.py#L137) | Toma esta rama si `opcion == 1` se cumple. |
| [138](03_Cajero_Automatico.py#L138) | Imprime `f"Saldo: RD$ {cuentas[i].saldo:.2f}"`. |
| [139](03_Cajero_Automatico.py#L139) | Toma esta rama si `opcion == 2` se cumple. |
| [140](03_Cajero_Automatico.py#L140) | Ejecuta `depositar(i)` con los valores disponibles en este punto. |
| [141](03_Cajero_Automatico.py#L141) | Toma esta rama si `opcion == 3` se cumple. |
| [142](03_Cajero_Automatico.py#L142) | Ejecuta `retirar(i)` con los valores disponibles en este punto. |
| [143](03_Cajero_Automatico.py#L143) | Toma esta rama si `opcion == 4` se cumple. |
| [144](03_Cajero_Automatico.py#L144) | Ejecuta `transferir(i)` con los valores disponibles en este punto. |
| [145](03_Cajero_Automatico.py#L145) | Toma esta rama si `opcion == 0` se cumple. |
| [146](03_Cajero_Automatico.py#L146) | Muestra sin cambiar de línea `"Sesion terminada.\n"`. |
| [147](03_Cajero_Automatico.py#L147) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [148](03_Cajero_Automatico.py#L148) | Muestra sin cambiar de línea `"Opcion incorrecta.\n"`. |
| [149](03_Cajero_Automatico.py#L149) | Toma esta rama si `opcion == 0` se cumple. |
| [150](03_Cajero_Automatico.py#L150) | Sale del ciclo o de la alternativa actual. |
| [151](03_Cajero_Automatico.py#L151) | Termina aquí la función y devuelve `0`. |

<a id="03-cajero-automatico-l153"></a>

| Línea | Qué hace |
|---:|---|
| [153](03_Cajero_Automatico.py#L153) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [154](03_Cajero_Automatico.py#L154) | Termina aquí la función y devuelve `next(palabras)`. |
| [156](03_Cajero_Automatico.py#L156) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="03-cajero-automatico-l158"></a>

| Línea | Qué hace |
|---:|---|
| [158](03_Cajero_Automatico.py#L158) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [159](03_Cajero_Automatico.py#L159) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [160](03_Cajero_Automatico.py#L160) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [162–176](03_Cajero_Automatico.py#L162): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="03-cajero-automatico-l177"></a>

| Línea | Qué hace |
|---:|---|
| [177](03_Cajero_Automatico.py#L177) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [178](03_Cajero_Automatico.py#L178) | Intenta la operación que puede fallar. |
| [179](03_Cajero_Automatico.py#L179) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [180](03_Cajero_Automatico.py#L180) | Define qué ocurre en la ruta `except OSError`. |
| [181](03_Cajero_Automatico.py#L181) | Termina aquí la función y devuelve `None`. |

<a id="03-cajero-automatico-l183"></a>

| Línea | Qué hace |
|---:|---|
| [183](03_Cajero_Automatico.py#L183) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [184](03_Cajero_Automatico.py#L184) | Intenta la operación que puede fallar. |
| [185](03_Cajero_Automatico.py#L185) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [186](03_Cajero_Automatico.py#L186) | Define qué ocurre en la ruta `except OSError`. |
| [187](03_Cajero_Automatico.py#L187) | Termina aquí la función y devuelve `None`. |

<a id="03-cajero-automatico-l189"></a>

| Línea | Qué hace |
|---:|---|
| [189](03_Cajero_Automatico.py#L189) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [190](03_Cajero_Automatico.py#L190) | Ejecuta el programa principal y entrega su código de salida al sistema. |
