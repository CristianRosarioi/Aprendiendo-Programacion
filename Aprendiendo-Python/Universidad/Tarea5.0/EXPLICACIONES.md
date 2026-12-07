# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Tarea1Fibonacci.py](Tarea1Fibonacci.py)

Sucesion de Fibonacci
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Tarea1Fibonacci.cpp).

**Prueba:** comparación con C++. Entrada: `0 8`.

<a id="tarea1fibonacci-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea1Fibonacci.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="tarea1fibonacci-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Tarea1Fibonacci.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Tarea1Fibonacci.py#L5) | Guarda `0` en `terminoBuscado`. |
| [6](Tarea1Fibonacci.py#L6) | Guarda `0` en `cantidad`. |
| [7](Tarea1Fibonacci.py#L7) | Muestra sin cambiar de línea `"Ingrese el termino de Fibonacci: "`. |
| [8](Tarea1Fibonacci.py#L8) | Lee el siguiente dato y lo convierte a número para `terminoBuscado`. |
| [10](Tarea1Fibonacci.py#L10) | Repite el bloque mientras `terminoBuscado <= 0` se cumple. |
| [11](Tarea1Fibonacci.py#L11) | Muestra sin cambiar de línea `"El termino debe ser mayor que cero: "`. |
| [12](Tarea1Fibonacci.py#L12) | Lee el siguiente dato y lo convierte a número para `terminoBuscado`. |
| [14](Tarea1Fibonacci.py#L14) | Guarda `fibonacci(terminoBuscado)` en `cantidad`. |
| [15](Tarea1Fibonacci.py#L15) | Imprime `f"Cantidad: {cantidad}"`. |
| [16](Tarea1Fibonacci.py#L16) | Termina aquí la función y devuelve `0`. |

<a id="tarea1fibonacci-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](Tarea1Fibonacci.py#L18) | Define `fibonacci` con los parámetros `n`. El cuerpo se ejecuta al invocarla. |
| [19](Tarea1Fibonacci.py#L19) | Guarda `0` en `anterior`. |
| [20](Tarea1Fibonacci.py#L20) | Guarda `1` en `actual`. |
| [21](Tarea1Fibonacci.py#L21) | Guarda `0` en `siguiente`. |
| [22](Tarea1Fibonacci.py#L22) | Toma esta rama si `n == 1` se cumple. |
| [23](Tarea1Fibonacci.py#L23) | Termina aquí la función y devuelve `anterior`. |
| [24](Tarea1Fibonacci.py#L24) | Toma esta rama si `n == 2` se cumple. |
| [25](Tarea1Fibonacci.py#L25) | Termina aquí la función y devuelve `actual`. |
| [26](Tarea1Fibonacci.py#L26) | Recorre `i in range(3, n + 1)`; el límite final de `range` queda fuera del recorrido. |
| [27](Tarea1Fibonacci.py#L27) | Guarda `anterior + actual` en `siguiente`. |
| [28](Tarea1Fibonacci.py#L28) | Guarda `actual` en `anterior`. |
| [29](Tarea1Fibonacci.py#L29) | Guarda `siguiente` en `actual`. |
| [30](Tarea1Fibonacci.py#L30) | Termina aquí la función y devuelve `actual`. |

<a id="tarea1fibonacci-l32"></a>

| Línea | Qué hace |
|---:|---|
| [32](Tarea1Fibonacci.py#L32) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [33](Tarea1Fibonacci.py#L33) | Termina aquí la función y devuelve `next(palabras)`. |
| [35](Tarea1Fibonacci.py#L35) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="tarea1fibonacci-l37"></a>

| Línea | Qué hace |
|---:|---|
| [37](Tarea1Fibonacci.py#L37) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [38](Tarea1Fibonacci.py#L38) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Tarea2PiedraPP.py](Tarea2PiedraPP.py)

Juego: Piedra, Papel o Tijera
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Tarea2PiedraPP.cpp).

**Prueba:** comparación con C++. Entrada: `X S`.

<a id="tarea2piedrapp-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea2PiedraPP.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](Tarea2PiedraPP.py#L3) | Carga `import random` para usar sus funciones o tipos en este archivo. |
| [5](Tarea2PiedraPP.py#L5) | Guarda `'P'` en `PIEDRA`. |
| [6](Tarea2PiedraPP.py#L6) | Guarda `'A'` en `PAPEL`. |
| [7](Tarea2PiedraPP.py#L7) | Guarda `'T'` en `TIJERA`. |
| [8](Tarea2PiedraPP.py#L8) | Guarda `'S'` en `SALIR`. |

<a id="tarea2piedrapp-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](Tarea2PiedraPP.py#L10) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [11](Tarea2PiedraPP.py#L11) | Guarda `""` en `opcionUsuario`. |
| [12](Tarea2PiedraPP.py#L12) | Guarda `""` en `opcionComputadora`. |
| [13](Tarea2PiedraPP.py#L13) | Guarda `""` en `resultado`. |
| [16](Tarea2PiedraPP.py#L16) | Repite el bloque mientras `True` se cumple. |
| [17](Tarea2PiedraPP.py#L17) | Ejecuta `displayMenu()` con los valores disponibles en este punto. |
| [18](Tarea2PiedraPP.py#L18) | Lee el siguiente dato para `opcionUsuario`. |
| [20](Tarea2PiedraPP.py#L20) | Guarda `opcionUsuario.upper()` en `opcionUsuario`. |
| [22](Tarea2PiedraPP.py#L22) | Repite el bloque mientras `not (inputOK(opcionUsuario))` se cumple. |
| [23](Tarea2PiedraPP.py#L23) | Muestra sin cambiar de línea `"Opcion no valida. Intente de nuevo: "`. |
| [24](Tarea2PiedraPP.py#L24) | Lee el siguiente dato para `opcionUsuario`. |
| [25](Tarea2PiedraPP.py#L25) | Guarda `opcionUsuario.upper()` en `opcionUsuario`. |
| [26](Tarea2PiedraPP.py#L26) | Toma esta rama si `opcionUsuario != SALIR` se cumple. |
| [28](Tarea2PiedraPP.py#L28) | Guarda `getComputerOption()` en `opcionComputadora`. |
| [30](Tarea2PiedraPP.py#L30) | Muestra sin cambiar de línea `"Usted eligio: "`. |
| [31](Tarea2PiedraPP.py#L31) | Toma esta rama si `opcionUsuario == PIEDRA` se cumple. |
| [32](Tarea2PiedraPP.py#L32) | Imprime `"Piedra"`. |
| [33](Tarea2PiedraPP.py#L33) | Toma esta rama si `opcionUsuario == PAPEL` se cumple. |
| [34](Tarea2PiedraPP.py#L34) | Imprime `"Papel"`. |
| [35](Tarea2PiedraPP.py#L35) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [36](Tarea2PiedraPP.py#L36) | Imprime `"Tijera"`. |
| [37](Tarea2PiedraPP.py#L37) | Muestra sin cambiar de línea `"La computadora eligio: "`. |
| [38](Tarea2PiedraPP.py#L38) | Toma esta rama si `opcionComputadora == PIEDRA` se cumple. |
| [39](Tarea2PiedraPP.py#L39) | Imprime `"Piedra"`. |
| [40](Tarea2PiedraPP.py#L40) | Toma esta rama si `opcionComputadora == PAPEL` se cumple. |
| [41](Tarea2PiedraPP.py#L41) | Imprime `"Papel"`. |
| [42](Tarea2PiedraPP.py#L42) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [43](Tarea2PiedraPP.py#L43) | Imprime `"Tijera"`. |
| [45](Tarea2PiedraPP.py#L45) | Guarda `checkOptions(opcionUsuario, opcionComputadora)` en `resultado`. |
| [46](Tarea2PiedraPP.py#L46) | Imprime `f"Resultado: {resultado}"`. |
| [47](Tarea2PiedraPP.py#L47) | Termina la línea de salida. |
| [48](Tarea2PiedraPP.py#L48) | Toma esta rama si `opcionUsuario == SALIR` se cumple. |
| [49](Tarea2PiedraPP.py#L49) | Sale del ciclo o de la alternativa actual. |
| [50](Tarea2PiedraPP.py#L50) | Imprime `"Gracias por jugar."`. |
| [51](Tarea2PiedraPP.py#L51) | Termina aquí la función y devuelve `0`. |

<a id="tarea2piedrapp-l53"></a>

| Línea | Qué hace |
|---:|---|
| [53](Tarea2PiedraPP.py#L53) | Define `displayMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [54](Tarea2PiedraPP.py#L54) | Imprime `"===== PIEDRA, PAPEL O TIJERA ====="`. |
| [55](Tarea2PiedraPP.py#L55) | Imprime `"P - Piedra"`. |
| [56](Tarea2PiedraPP.py#L56) | Imprime `"A - Papel"`. |
| [57](Tarea2PiedraPP.py#L57) | Imprime `"T - Tijera"`. |
| [58](Tarea2PiedraPP.py#L58) | Imprime `"S - Salir"`. |
| [59](Tarea2PiedraPP.py#L59) | Muestra sin cambiar de línea `"Opcion: "`. |

<a id="tarea2piedrapp-l61"></a>

| Línea | Qué hace |
|---:|---|
| [61](Tarea2PiedraPP.py#L61) | Define `getComputerOption` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [62](Tarea2PiedraPP.py#L62) | Guarda `random.randrange(2147483648) % 3` en `numero`. |
| [63](Tarea2PiedraPP.py#L63) | Toma esta rama si `numero == 0` se cumple. |
| [64](Tarea2PiedraPP.py#L64) | Termina aquí la función y devuelve `PIEDRA`. |
| [65](Tarea2PiedraPP.py#L65) | Toma esta rama si `numero == 1` se cumple. |
| [66](Tarea2PiedraPP.py#L66) | Termina aquí la función y devuelve `PAPEL`. |
| [67](Tarea2PiedraPP.py#L67) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [68](Tarea2PiedraPP.py#L68) | Termina aquí la función y devuelve `TIJERA`. |

<a id="tarea2piedrapp-l70"></a>

| Línea | Qué hace |
|---:|---|
| [70](Tarea2PiedraPP.py#L70) | Define `checkOptions` con los parámetros `usuario, computadora`. El cuerpo se ejecuta al invocarla. |
| [71](Tarea2PiedraPP.py#L71) | Toma esta rama si `usuario == computadora` se cumple. |
| [72](Tarea2PiedraPP.py#L72) | Termina aquí la función y devuelve `"Empate :\|"`. |
| [73](Tarea2PiedraPP.py#L73) | Toma esta rama si `((usuario == PIEDRA) and (computadora == TIJERA)) or ((usuario == TIJERA) and (computadora == PAPEL))) or ((usuario == PAPEL) and (computadora == PIEDRA)` se cumple. |
| [74](Tarea2PiedraPP.py#L74) | Termina aquí la función y devuelve `"Gano! :)"`. |
| [75](Tarea2PiedraPP.py#L75) | Termina aquí la función y devuelve `"Perdio :("`. |

<a id="tarea2piedrapp-l77"></a>

| Línea | Qué hace |
|---:|---|
| [77](Tarea2PiedraPP.py#L77) | Define `inputOK` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [78](Tarea2PiedraPP.py#L78) | Toma esta rama si `((opcion == PIEDRA) or (opcion == PAPEL)) or (opcion == TIJERA)) or (opcion == SALIR` se cumple. |
| [79](Tarea2PiedraPP.py#L79) | Termina aquí la función y devuelve `True`. |
| [80](Tarea2PiedraPP.py#L80) | Termina aquí la función y devuelve `False`. |
| [83](Tarea2PiedraPP.py#L83) | Guarda `""` en `pendiente`. |

Líneas [85–91](Tarea2PiedraPP.py#L85): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [92–100](Tarea2PiedraPP.py#L92): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

<a id="tarea2piedrapp-l101"></a>

| Línea | Qué hace |
|---:|---|
| [101](Tarea2PiedraPP.py#L101) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [102](Tarea2PiedraPP.py#L102) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Tarea3Calc.py](Tarea3Calc.py)

Calculadora con argumentos de linea de comandos
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Tarea3Calc.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="tarea3calc-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea3Calc.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="tarea3calc-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Tarea3Calc.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Tarea3Calc.py#L5) | Guarda `0.0` en `numero1`. |
| [6](Tarea3Calc.py#L6) | Guarda `0.0` en `numero2`. |
| [7](Tarea3Calc.py#L7) | Guarda `0.0` en `resultado`. |
| [8](Tarea3Calc.py#L8) | Guarda `""` en `operacion`. |
| [10](Tarea3Calc.py#L10) | Toma esta rama si `len(sys.argv) != 4` se cumple. |
| [11](Tarea3Calc.py#L11) | Imprime `"Uso: calculadora numero1 operacion numero2"`. |
| [12](Tarea3Calc.py#L12) | Termina aquí la función y devuelve `1`. |
| [14](Tarea3Calc.py#L14) | Guarda `float(sys.argv[1])` en `numero1`. |
| [15](Tarea3Calc.py#L15) | Guarda `sys.argv[2][0]` en `operacion`. |
| [16](Tarea3Calc.py#L16) | Guarda `float(sys.argv[3])` en `numero2`. |
| [18](Tarea3Calc.py#L18) | Toma esta rama si `operacion == '+'` se cumple. |
| [19](Tarea3Calc.py#L19) | Guarda `sumar(numero1, numero2)` en `resultado`. |
| [20](Tarea3Calc.py#L20) | Toma esta rama si `operacion == '-'` se cumple. |
| [21](Tarea3Calc.py#L21) | Guarda `restar(numero1, numero2)` en `resultado`. |
| [22](Tarea3Calc.py#L22) | Toma esta rama si `operacion == '*'` se cumple. |
| [23](Tarea3Calc.py#L23) | Guarda `multiplicar(numero1, numero2)` en `resultado`. |
| [24](Tarea3Calc.py#L24) | Toma esta rama si `operacion == '/'` se cumple. |
| [25](Tarea3Calc.py#L25) | Toma esta rama si `numero2 == 0` se cumple. |
| [26](Tarea3Calc.py#L26) | Imprime `"Error: division entre cero."`. |
| [27](Tarea3Calc.py#L27) | Termina aquí la función y devuelve `1`. |
| [28](Tarea3Calc.py#L28) | Guarda `dividir(numero1, numero2)` en `resultado`. |
| [29](Tarea3Calc.py#L29) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [30](Tarea3Calc.py#L30) | Imprime `"Operacion no valida."`. |
| [31](Tarea3Calc.py#L31) | Termina aquí la función y devuelve `1`. |
| [32](Tarea3Calc.py#L32) | Imprime `f"Resultado: {resultado:.6g}"`. |
| [33](Tarea3Calc.py#L33) | Termina aquí la función y devuelve `0`. |

<a id="tarea3calc-l35"></a>

| Línea | Qué hace |
|---:|---|
| [35](Tarea3Calc.py#L35) | Define `sumar` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [36](Tarea3Calc.py#L36) | Termina aquí la función y devuelve `a + b`. |

<a id="tarea3calc-l38"></a>

| Línea | Qué hace |
|---:|---|
| [38](Tarea3Calc.py#L38) | Define `restar` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [39](Tarea3Calc.py#L39) | Termina aquí la función y devuelve `a - b`. |

<a id="tarea3calc-l41"></a>

| Línea | Qué hace |
|---:|---|
| [41](Tarea3Calc.py#L41) | Define `multiplicar` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [42](Tarea3Calc.py#L42) | Termina aquí la función y devuelve `a * b`. |

<a id="tarea3calc-l44"></a>

| Línea | Qué hace |
|---:|---|
| [44](Tarea3Calc.py#L44) | Define `dividir` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [45](Tarea3Calc.py#L45) | Termina aquí la función y devuelve `a / b`. |

<a id="tarea3calc-l47"></a>

| Línea | Qué hace |
|---:|---|
| [47](Tarea3Calc.py#L47) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [48](Tarea3Calc.py#L48) | Ejecuta el programa principal y entrega su código de salida al sistema. |
