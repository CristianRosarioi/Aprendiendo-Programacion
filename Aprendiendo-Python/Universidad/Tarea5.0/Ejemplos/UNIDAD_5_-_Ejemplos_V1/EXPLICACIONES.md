# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [calc.py](calc.py)

Sigue los datos desde el mensaje «Uso: <numero> + <numero>».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/calc.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="calc-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](calc.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="calc-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](calc.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](calc.py#L5) | Guarda `4` en `CANT_ARGS_PERMITIDOS`. |
| [6](calc.py#L6) | Guarda `"+"` en `SUMA`. |
| [7](calc.py#L7) | Guarda `0` en `num1`. |
| [8](calc.py#L8) | Guarda `0` en `num2`. |
| [9](calc.py#L9) | Toma esta rama si `len(sys.argv) == CANT_ARGS_PERMITIDOS) and (sys.argv[2] == SUMA` se cumple. |
| [10](calc.py#L10) | Guarda `float(sys.argv[1])` en `num1`. |
| [11](calc.py#L11) | Guarda `float(sys.argv[3])` en `num2`. |
| [12](calc.py#L12) | Imprime `f"{num1 + num2:.6g}"`. |
| [13](calc.py#L13) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [14](calc.py#L14) | Imprime `"Uso: <numero> + <numero>"`. |
| [15](calc.py#L15) | Termina aquí la función y devuelve `0`. |

<a id="calc-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](calc.py#L17) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [18](calc.py#L18) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej01.py](u5ej01.py)

Sigue despliegaMensaje, suma en el programa y observa la salida «Bienvenido a nuestra prueba».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej01.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej01-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej01.py#L2) | Define `despliegaMensaje` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u5ej01.py#L3) | Muestra sin cambiar de línea `"Bienvenido a nuestra prueba\n"`. |

<a id="u5ej01-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](u5ej01.py#L5) | Define `suma` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [6](u5ej01.py#L6) | Termina aquí la función y devuelve `a + b`. |

<a id="u5ej01-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](u5ej01.py#L8) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u5ej01.py#L9) | Ejecuta `despliegaMensaje()` con los valores disponibles en este punto. |
| [10](u5ej01.py#L10) | Imprime `f"{suma(4, 15)}"`. |
| [11](u5ej01.py#L11) | Termina aquí la función y devuelve `0`. |

<a id="u5ej01-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](u5ej01.py#L13) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [14](u5ej01.py#L14) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej02.py](u5ej02.py)

Sigue despliegaMensaje, suma en el programa y observa la salida «Bienvenido a nuestra prueba».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej02.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej02-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej02.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u5ej02.py#L3) | Ejecuta `despliegaMensaje()` con los valores disponibles en este punto. |
| [4](u5ej02.py#L4) | Imprime `f"{suma(4, 15)}"`. |
| [5](u5ej02.py#L5) | Termina aquí la función y devuelve `0`. |

<a id="u5ej02-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u5ej02.py#L7) | Define `despliegaMensaje` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u5ej02.py#L8) | Muestra sin cambiar de línea `"Bienvenido a nuestra prueba\n"`. |

<a id="u5ej02-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](u5ej02.py#L10) | Define `suma` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [11](u5ej02.py#L11) | Termina aquí la función y devuelve `a + b`. |

<a id="u5ej02-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](u5ej02.py#L13) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [14](u5ej02.py#L14) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej03.py](u5ej03.py)

Sigue los datos desde el mensaje «Me pasaro».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej03.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej03-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej03.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u5ej03-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u5ej03.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u5ej03.py#L5) | Imprime `f"Me pasaron {len(sys.argv)} argumentos."`. |
| [6](u5ej03.py#L6) | Recorre `i in range(1, len(sys.argv))`; el límite final de `range` queda fuera del recorrido. |
| [7](u5ej03.py#L7) | Imprime `f"{sys.argv[i]}"`. |
| [8](u5ej03.py#L8) | Termina aquí la función y devuelve `0`. |

<a id="u5ej03-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](u5ej03.py#L10) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [11](u5ej03.py#L11) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej04.py](u5ej04.py)

Sigue validaOperador, opera en el programa y observa la salida «Operador incorrecto!».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej04.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej04-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej04.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [4](u5ej04.py#L4) | Guarda `1` en `SUMA`. |
| [5](u5ej04.py#L5) | Guarda `2` en `RESTA`. |
| [6](u5ej04.py#L6) | Guarda `3` en `MULTIPLICA`. |
| [7](u5ej04.py#L7) | Guarda `4` en `DIVIDE`. |
| [8](u5ej04.py#L8) | Guarda `99` en `ERROR`. |

<a id="u5ej04-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](u5ej04.py#L10) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [11](u5ej04.py#L11) | Guarda `4` en `CANT_ARGUMENTOS`. |
| [12](u5ej04.py#L12) | Guarda `0.0` en `numA`. |
| [13](u5ej04.py#L13) | Guarda `0.0` en `numB`. |
| [14](u5ej04.py#L14) | Guarda `""` en `operadorStr`. |
| [15](u5ej04.py#L15) | Guarda `0` en `operador`. |
| [16](u5ej04.py#L16) | Toma esta rama si `len(sys.argv) == CANT_ARGUMENTOS` se cumple. |
| [17](u5ej04.py#L17) | Guarda `sys.argv[2]` en `operadorStr`. |
| [18](u5ej04.py#L18) | Guarda `validaOperador(operadorStr)` en `operador`. |
| [19](u5ej04.py#L19) | Toma esta rama si `operador != ERROR` se cumple. |
| [20](u5ej04.py#L20) | Guarda `float(sys.argv[1])` en `numA`. |
| [22](u5ej04.py#L22) | Guarda `float(sys.argv[3])` en `numB`. |
| [24](u5ej04.py#L24) | Imprime `f"{opera(numA, numB, operador):.6g}"`. |
| [25](u5ej04.py#L25) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [26](u5ej04.py#L26) | Imprime `"Operador incorrecto!\n\nUso: u5ej02 <numero> + <numero>"`. |
| [27](u5ej04.py#L27) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [28](u5ej04.py#L28) | Imprime `"Numero incorrecto de argumentos!\n\nUso: u5ej02 <numero> + <numero>"`. |
| [29](u5ej04.py#L29) | Termina aquí la función y devuelve `0`. |

<a id="u5ej04-l31"></a>

| Línea | Qué hace |
|---:|---|
| [31](u5ej04.py#L31) | Define `validaOperador` con los parámetros `operador`. El cuerpo se ejecuta al invocarla. |
| [32](u5ej04.py#L32) | Guarda `operador[0]` en `op`. |
| [33](u5ej04.py#L33) | Guarda `99` en `resultado`. |
| [34](u5ej04.py#L34) | Toma esta rama si `op == '+'` se cumple. |
| [35](u5ej04.py#L35) | Guarda `SUMA` en `resultado`. |
| [36](u5ej04.py#L36) | Toma esta rama si `op == '-'` se cumple. |
| [37](u5ej04.py#L37) | Guarda `RESTA` en `resultado`. |
| [38](u5ej04.py#L38) | Toma esta rama si `op == 'x' or op == 'X'` se cumple. |
| [39](u5ej04.py#L39) | Guarda `MULTIPLICA` en `resultado`. |
| [40](u5ej04.py#L40) | Toma esta rama si `op == '/'` se cumple. |
| [41](u5ej04.py#L41) | Guarda `DIVIDE` en `resultado`. |
| [42](u5ej04.py#L42) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [43](u5ej04.py#L43) | Guarda `ERROR` en `resultado`. |
| [44](u5ej04.py#L44) | Termina aquí la función y devuelve `resultado`. |

<a id="u5ej04-l46"></a>

| Línea | Qué hace |
|---:|---|
| [46](u5ej04.py#L46) | Define `opera` con los parámetros `a, b, operador`. El cuerpo se ejecuta al invocarla. |
| [47](u5ej04.py#L47) | Guarda `0` en `resultado`. |
| [48](u5ej04.py#L48) | Toma esta rama si `operador == SUMA` se cumple. |
| [49](u5ej04.py#L49) | Guarda `a + b` en `resultado`. |
| [50](u5ej04.py#L50) | Toma esta rama si `operador == RESTA` se cumple. |
| [51](u5ej04.py#L51) | Guarda `a - b` en `resultado`. |
| [52](u5ej04.py#L52) | Toma esta rama si `operador == MULTIPLICA` se cumple. |
| [53](u5ej04.py#L53) | Guarda `a * b` en `resultado`. |
| [54](u5ej04.py#L54) | Toma esta rama si `operador == DIVIDE` se cumple. |
| [55](u5ej04.py#L55) | Guarda `a / b` en `resultado`. |
| [56](u5ej04.py#L56) | Termina aquí la función y devuelve `resultado`. |

<a id="u5ej04-l58"></a>

| Línea | Qué hace |
|---:|---|
| [58](u5ej04.py#L58) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [59](u5ej04.py#L59) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej05.py](u5ej05.py)

Sigue imprimeArreglo en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej05.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej05-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej05.py#L2) | Guarda `2` en `FILAS`. |
| [3](u5ej05.py#L3) | Guarda `2` en `COLS`. |

<a id="u5ej05-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](u5ej05.py#L5) | Define `imprimeArreglo` con los parámetros `filas, cols, num`. El cuerpo se ejecuta al invocarla. |
| [6](u5ej05.py#L6) | Recorre `i in range(0, filas)`; el límite final de `range` queda fuera del recorrido. |
| [7](u5ej05.py#L7) | Recorre `j in range(0, cols)`; el límite final de `range` queda fuera del recorrido. |
| [8](u5ej05.py#L8) | Muestra sin cambiar de línea `f"{num[i][j]:>10}"`. |
| [9](u5ej05.py#L9) | Termina la línea de salida. |

<a id="u5ej05-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u5ej05.py#L11) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [12](u5ej05.py#L12) | Guarda `[[1, 5], [2, 3]]` en `numeros`. |
| [13](u5ej05.py#L13) | Ejecuta `imprimeArreglo(FILAS, COLS, numeros)` con los valores disponibles en este punto. |
| [14](u5ej05.py#L14) | Termina aquí la función y devuelve `0`. |

<a id="u5ej05-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](u5ej05.py#L16) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [17](u5ej05.py#L17) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej06.py](u5ej06.py)

Sigue suma en el programa y observa la salida «Invocando funcion con 2 parametros».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej06.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej06-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej06.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u5ej06.py#L3) | Guarda `3` en `num1`. |
| [4](u5ej06.py#L4) | Guarda `6` en `num2`. |
| [5](u5ej06.py#L5) | Imprime `f"Invocando funcion con 2 parametros: {suma(num1, num2)}"`. |
| [6](u5ej06.py#L6) | Imprime `f"Invocando funcion con 3 parametros: {suma(num1, num2, 1)}"`. |
| [7](u5ej06.py#L7) | Termina aquí la función y devuelve `0`. |

<a id="u5ej06-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](u5ej06.py#L9) | Define `suma` con los parámetros `a, b, c = 0`. El cuerpo se ejecuta al invocarla. |
| [10](u5ej06.py#L10) | Termina aquí la función y devuelve `a + b + c`. |

<a id="u5ej06-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u5ej06.py#L12) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [13](u5ej06.py#L13) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej07.py](u5ej07.py)

Sigue calculaArea en el programa y observa la salida «El area del triangulo es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej07.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej07-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej07.py#L2) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [4](u5ej07.py#L4) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u5ej07-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](u5ej07.py#L5) | Define `class Triangulo`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](u5ej07.py#L6) | Guarda `0.0` en `float`. |
| [7](u5ej07.py#L7) | Guarda `0.0` en `float`. |

<a id="u5ej07-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](u5ej07.py#L9) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [11](u5ej07.py#L11) | Guarda `Triangulo()` en `tri`. |
| [16](u5ej07.py#L16) | Guarda `creaTriangulo(3.5, 8)` en `tri`. |
| [20](u5ej07.py#L20) | Imprime `f"El area del triangulo es: {calculaArea(tri):.6g}"`. |
| [21](u5ej07.py#L21) | Termina aquí la función y devuelve `0`. |

<a id="u5ej07-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](u5ej07.py#L23) | Define `calculaArea` con los parámetros `b`. El cuerpo se ejecuta al invocarla. |
| [24](u5ej07.py#L24) | Termina aquí la función y devuelve `b.baseNumero * b.altura / 2`. |

<a id="u5ej07-l26"></a>

| Línea | Qué hace |
|---:|---|
| [26](u5ej07.py#L26) | Define `creaTriangulo` con los parámetros `x, y`. El cuerpo se ejecuta al invocarla. |
| [27](u5ej07.py#L27) | Guarda `Triangulo()` en `t`. |
| [28](u5ej07.py#L28) | Guarda `x` en `t.baseNumero`. |
| [29](u5ej07.py#L29) | Guarda `y` en `t.altura`. |
| [30](u5ej07.py#L30) | Termina aquí la función y devuelve `t`. |

<a id="u5ej07-l32"></a>

| Línea | Qué hace |
|---:|---|
| [32](u5ej07.py#L32) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [33](u5ej07.py#L33) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej08.py](u5ej08.py)

Sigue imprimeVector en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej08.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej08-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej08.py#L2) | Carga `import random` para usar sus funciones o tipos en este archivo. |

<a id="u5ej08-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u5ej08.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u5ej08.py#L5) | Guarda `creaVector(10, 50)` en `numeros`. |
| [6](u5ej08.py#L6) | Ejecuta `imprimeVector(numeros)` con los valores disponibles en este punto. |
| [7](u5ej08.py#L7) | Termina aquí la función y devuelve `0`. |

<a id="u5ej08-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](u5ej08.py#L9) | Define `creaVector` con los parámetros `cantidad, limite`. El cuerpo se ejecuta al invocarla. |
| [11](u5ej08.py#L11) | Guarda `[]` en `temp`. |
| [12](u5ej08.py#L12) | Guarda `0` en `numero`. |
| [13](u5ej08.py#L13) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [14](u5ej08.py#L14) | Guarda `residuo(random.randrange(2147483648), limite) + 1` en `numero`. |
| [15](u5ej08.py#L15) | Ejecuta `temp.append(numero)` con los valores disponibles en este punto. |
| [16](u5ej08.py#L16) | Termina aquí la función y devuelve `temp`. |

<a id="u5ej08-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u5ej08.py#L18) | Define `imprimeVector` con los parámetros `v`. El cuerpo se ejecuta al invocarla. |
| [19](u5ej08.py#L19) | Guarda `0` en `ite`. |
| [20](u5ej08.py#L20) | Repite el bloque mientras `ite != len(v)` se cumple. |
| [21](u5ej08.py#L21) | Imprime `f"{v[ite]}"`. |
| [22](u5ej08.py#L22) | Añade al valor anterior de `ite` la expresión `1`. |

<a id="u5ej08-l24"></a>

| Línea | Qué hace |
|---:|---|
| [24](u5ej08.py#L24) | Define `residuo` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [26](u5ej08.py#L26) | Guarda `abs(a) % abs(b)` en `resto`. |
| [27](u5ej08.py#L27) | Termina aquí la función y devuelve `-resto if a < 0 else resto`. |

<a id="u5ej08-l29"></a>

| Línea | Qué hace |
|---:|---|
| [29](u5ej08.py#L29) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [30](u5ej08.py#L30) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej09.py](u5ej09.py)

Sigue imprimeRectangulos, dibujaRectangulo en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej09.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej09-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej09.py#L2) | Carga `import random` para usar sus funciones o tipos en este archivo. |
| [3](u5ej09.py#L3) | Carga `import copy` para usar sus funciones o tipos en este archivo. |
| [4](u5ej09.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](u5ej09.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u5ej09-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u5ej09.py#L7) | Define `class Rectangulo`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](u5ej09.py#L8) | Guarda `0` en `int`. |
| [9](u5ej09.py#L9) | Guarda `0` en `int`. |

<a id="u5ej09-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u5ej09.py#L11) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [12](u5ej09.py#L12) | Guarda `creaRectangulos(5)` en `rectangulos`. |
| [13](u5ej09.py#L13) | Ejecuta `imprimeRectangulos(rectangulos)` con los valores disponibles en este punto. |
| [14](u5ej09.py#L14) | Termina aquí la función y devuelve `0`. |

<a id="u5ej09-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](u5ej09.py#L16) | Define `creaRectangulos` con los parámetros `cantidad`. El cuerpo se ejecuta al invocarla. |
| [17](u5ej09.py#L17) | Guarda `[]` en `temp`. |
| [18](u5ej09.py#L18) | Guarda `Rectangulo()` en `r`. |
| [20](u5ej09.py#L20) | Guarda `40` en `ANCHO`. |
| [21](u5ej09.py#L21) | Guarda `15` en `ALTURA`. |
| [22](u5ej09.py#L22) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [23](u5ej09.py#L23) | Guarda `residuo(random.randrange(2147483648), ANCHO) + 1` en `r.ancho`. |
| [24](u5ej09.py#L24) | Guarda `residuo(random.randrange(2147483648), ALTURA) + 1` en `r.altura`. |
| [25](u5ej09.py#L25) | Ejecuta `temp.append(copy.deepcopy(r))` con los valores disponibles en este punto. |
| [26](u5ej09.py#L26) | Termina aquí la función y devuelve `temp`. |

<a id="u5ej09-l28"></a>

| Línea | Qué hace |
|---:|---|
| [28](u5ej09.py#L28) | Define `imprimeRectangulos` con los parámetros `rects`. El cuerpo se ejecuta al invocarla. |
| [29](u5ej09.py#L29) | Guarda `['#', '$', '@', '*', '&', '~']` en `caracteres`. |
| [31](u5ej09.py#L31) | Recorre `i in range(0, len(rects))`; el límite final de `range` queda fuera del recorrido. |
| [32](u5ej09.py#L32) | Ejecuta `dibujaRectangulo(rects[i], caracteres[random.randrange(2147483648) % 6])` con los valores disponibles en este punto. |

<a id="u5ej09-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](u5ej09.py#L34) | Define `dibujaRectangulo` con los parámetros `r, letra`. El cuerpo se ejecuta al invocarla. |
| [35](u5ej09.py#L35) | Recorre `fila in range(0, r.altura)`; el límite final de `range` queda fuera del recorrido. |
| [36](u5ej09.py#L36) | Recorre `columna in range(0, r.ancho)`; el límite final de `range` queda fuera del recorrido. |
| [37](u5ej09.py#L37) | Muestra sin cambiar de línea `f"{letra}"`. |
| [38](u5ej09.py#L38) | Termina la línea de salida. |
| [39](u5ej09.py#L39) | Imprime `"\n"`. |

<a id="u5ej09-l41"></a>

| Línea | Qué hace |
|---:|---|
| [41](u5ej09.py#L41) | Define `residuo` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [43](u5ej09.py#L43) | Guarda `abs(a) % abs(b)` en `resto`. |
| [44](u5ej09.py#L44) | Termina aquí la función y devuelve `-resto if a < 0 else resto`. |

<a id="u5ej09-l46"></a>

| Línea | Qué hace |
|---:|---|
| [46](u5ej09.py#L46) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [47](u5ej09.py#L47) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej10.py](u5ej10.py)

Sigue imprimePostre en el programa y observa la salida «Postre 1».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej10.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej10-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej10.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u5ej10.py#L3) | Ejecuta `imprimePostre("Chocolate")` con los valores disponibles en este punto. |
| [4](u5ej10.py#L4) | Termina aquí la función y devuelve `0`. |

<a id="u5ej10-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u5ej10.py#L6) | Define `imprimePostre` con los parámetros `a = "Brownie", b = "Tres leche", c = "Frape de Macadamia"`. El cuerpo se ejecuta al invocarla. |
| [7](u5ej10.py#L7) | Imprime `f"Postre 1: {a}"`. |
| [8](u5ej10.py#L8) | Imprime `f"Postre 2: {b}"`. |
| [9](u5ej10.py#L9) | Imprime `f"Postre 3: {c}"`. |

<a id="u5ej10-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u5ej10.py#L11) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [12](u5ej10.py#L12) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej11.py](u5ej11.py)

Sigue cambiaNumero en el programa y observa la salida «El valor de numero es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej11.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej11-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej11.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u5ej11.py#L3) | Guarda `[5]` en `numero`. |
| [4](u5ej11.py#L4) | Imprime `f"El valor de numero es: {numero[0]}"`. |
| [5](u5ej11.py#L5) | Imprime `f"Numero esta en la siguiente direccion de RAM: numero[{0}]"`. |
| [6](u5ej11.py#L6) | Guarda `cambiaNumero(numero[0])` en `numero[0]`. |
| [7](u5ej11.py#L7) | Imprime `f"Dentro de main: {numero[0]}"`. |
| [8](u5ej11.py#L8) | Termina aquí la función y devuelve `0`. |

<a id="u5ej11-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](u5ej11.py#L10) | Define `cambiaNumero` con los parámetros `valor`. El cuerpo se ejecuta al invocarla. |
| [11](u5ej11.py#L11) | Añade al valor anterior de `valor` la expresión `2`. |
| [12](u5ej11.py#L12) | Imprime `f"Estoy dentro de la funcion: {valor}"`. |
| [13](u5ej11.py#L13) | Termina aquí la función y devuelve `valor`. |

<a id="u5ej11-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u5ej11.py#L15) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [16](u5ej11.py#L16) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej12.py](u5ej12.py)

Sigue calcAreaFigura, calcAreaFigura en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej12.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej12-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej12.py#L2) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [4](u5ej12.py#L4) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u5ej12-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](u5ej12.py#L5) | Define `class Rectangulo`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](u5ej12.py#L6) | Guarda `0.0` en `float`. |
| [7](u5ej12.py#L7) | Guarda `0.0` en `float`. |
| [9](u5ej12.py#L9) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u5ej12-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](u5ej12.py#L10) | Define `class Triangulo`: agrupa los datos o comportamientos que se usarán juntos. |
| [11](u5ej12.py#L11) | Guarda `0.0` en `float`. |
| [12](u5ej12.py#L12) | Guarda `0.0` en `float`. |

<a id="u5ej12-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u5ej12.py#L14) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](u5ej12.py#L15) | Guarda `Triangulo(10.0, 15.0)` en `tri`. |
| [16](u5ej12.py#L16) | Guarda `Rectangulo(15.5, 21.3)` en `rec`. |
| [17](u5ej12.py#L17) | Imprime `f"{areaTriangulo(tri):.6g}"`. |
| [18](u5ej12.py#L18) | Imprime `f"{areaRectangulo(rec):.6g}"`. |
| [19](u5ej12.py#L19) | Termina aquí la función y devuelve `0`. |

<a id="u5ej12-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](u5ej12.py#L21) | Define `areaTriangulo` con los parámetros `t`. El cuerpo se ejecuta al invocarla. |
| [22](u5ej12.py#L22) | Termina aquí la función y devuelve `t.baseNumero * t.altura / 2`. |

<a id="u5ej12-l24"></a>

| Línea | Qué hace |
|---:|---|
| [24](u5ej12.py#L24) | Define `areaRectangulo` con los parámetros `r`. El cuerpo se ejecuta al invocarla. |
| [25](u5ej12.py#L25) | Termina aquí la función y devuelve `r.ancho * r.altura`. |

<a id="u5ej12-l27"></a>

| Línea | Qué hace |
|---:|---|
| [27](u5ej12.py#L27) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [28](u5ej12.py#L28) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej13.py](u5ej13.py)

Sigue cambia en el programa y observa la salida «En main()».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej13.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej13-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej13.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u5ej13.py#L3) | Guarda `5` en `numero`. |
| [4](u5ej13.py#L4) | Ejecuta `cambia(numero)` con los valores disponibles en este punto. |
| [5](u5ej13.py#L5) | Imprime `f"En main() = {numero}"`. |
| [6](u5ej13.py#L6) | Termina aquí la función y devuelve `0`. |

<a id="u5ej13-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](u5ej13.py#L8) | Define `cambia` con los parámetros `valor`. El cuerpo se ejecuta al invocarla. |
| [9](u5ej13.py#L9) | Añade al valor anterior de `valor` la expresión `8`. |
| [10](u5ej13.py#L10) | Imprime `f"En cambia() = {valor}"`. |

<a id="u5ej13-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u5ej13.py#L12) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [13](u5ej13.py#L13) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej14.py](u5ej14.py)

Sigue cambia en el programa y observa la salida «En main()».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej14.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej14-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej14.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u5ej14.py#L3) | Guarda `5` en `numero`. |
| [4](u5ej14.py#L4) | Guarda `cambia(numero)` en `numero`. |
| [5](u5ej14.py#L5) | Imprime `f"En main() = {numero}"`. |
| [6](u5ej14.py#L6) | Termina aquí la función y devuelve `0`. |

<a id="u5ej14-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](u5ej14.py#L8) | Define `cambia` con los parámetros `valor`. El cuerpo se ejecuta al invocarla. |
| [9](u5ej14.py#L9) | Añade al valor anterior de `valor` la expresión `8`. |
| [10](u5ej14.py#L10) | Imprime `f"En cambia() = {valor}"`. |
| [11](u5ej14.py#L11) | Termina aquí la función y devuelve `valor`. |

<a id="u5ej14-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](u5ej14.py#L13) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [14](u5ej14.py#L14) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej15.py](u5ej15.py)

Sigue suma, suma en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej15.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej15-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej15.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u5ej15.py#L3) | Imprime `f"{suma(4, 5)}"`. |
| [4](u5ej15.py#L4) | Imprime `f"{sumaDecimal(3.5, 4.0):.6g}"`. |
| [5](u5ej15.py#L5) | Termina aquí la función y devuelve `0`. |

<a id="u5ej15-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u5ej15.py#L7) | Define `suma` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [8](u5ej15.py#L8) | Termina aquí la función y devuelve `a + b`. |

<a id="u5ej15-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](u5ej15.py#L10) | Define `sumaDecimal` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [11](u5ej15.py#L11) | Termina aquí la función y devuelve `a + b`. |

<a id="u5ej15-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](u5ej15.py#L13) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [14](u5ej15.py#L14) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej16.py](u5ej16.py)

Sigue suma, suma en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej16.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej16-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej16.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u5ej16.py#L3) | Guarda `[23, 4, 56, 1, -9]` en `arreglo`. |
| [4](u5ej16.py#L4) | Imprime `f"{suma(4, 5)}"`. |
| [5](u5ej16.py#L5) | Imprime `f"{sumaArreglo(arreglo, 5)}"`. |
| [6](u5ej16.py#L6) | Termina aquí la función y devuelve `0`. |

<a id="u5ej16-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](u5ej16.py#L8) | Define `suma` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [9](u5ej16.py#L9) | Termina aquí la función y devuelve `a + b`. |

<a id="u5ej16-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u5ej16.py#L11) | Define `sumaArreglo` con los parámetros `arr, cantidad`. El cuerpo se ejecuta al invocarla. |
| [12](u5ej16.py#L12) | Guarda `0` en `total`. |
| [13](u5ej16.py#L13) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [14](u5ej16.py#L14) | Añade al valor anterior de `total` la expresión `arr[i]`. |
| [15](u5ej16.py#L15) | Termina aquí la función y devuelve `total`. |

<a id="u5ej16-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](u5ej16.py#L17) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [18](u5ej16.py#L18) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej17.py](u5ej17.py)

Sigue printMessage en el programa y observa la salida «Cantidad de veces que me han llamado».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej17.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej17-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej17.py#L2) | Guarda `0` en `cantidadDeLlamadas`. |

<a id="u5ej17-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u5ej17.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u5ej17.py#L5) | Recorre `i in range(0, 10)`; el límite final de `range` queda fuera del recorrido. |
| [6](u5ej17.py#L6) | Ejecuta `printMessage()` con los valores disponibles en este punto. |
| [7](u5ej17.py#L7) | Termina aquí la función y devuelve `0`. |

<a id="u5ej17-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](u5ej17.py#L9) | Define `printMessage` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](u5ej17.py#L10) | Las asignaciones actualizan `cantidadDeLlamadas` del módulo y no crean otra variable local. |
| [11](u5ej17.py#L11) | Añade al valor anterior de `cantidadDeLlamadas` la expresión `1`. |
| [12](u5ej17.py#L12) | Imprime `f"Cantidad de veces que me han llamado: {cantidadDeLlamadas}"`. |

<a id="u5ej17-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u5ej17.py#L14) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [15](u5ej17.py#L15) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej18.py](u5ej18.py)

Sigue suma, suma, suma en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej18.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej18-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej18.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u5ej18.py#L3) | Imprime `f"{suma(3, 4)}"`. |
| [4](u5ej18.py#L4) | Imprime `f"{sumaCuatro(8, 7, 92, 1)}"`. |
| [5](u5ej18.py#L5) | Imprime `f"{sumaDecimal(3.2, 4.5):.6g}"`. |
| [6](u5ej18.py#L6) | Termina aquí la función y devuelve `0`. |

<a id="u5ej18-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](u5ej18.py#L8) | Define `suma` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [9](u5ej18.py#L9) | Termina aquí la función y devuelve `a + b`. |

<a id="u5ej18-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u5ej18.py#L11) | Define `sumaCuatro` con los parámetros `a, b, c, d`. El cuerpo se ejecuta al invocarla. |
| [12](u5ej18.py#L12) | Termina aquí la función y devuelve `a + b + c + d`. |

<a id="u5ej18-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u5ej18.py#L14) | Define `sumaDecimal` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [15](u5ej18.py#L15) | Termina aquí la función y devuelve `a + b`. |

<a id="u5ej18-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](u5ej18.py#L17) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [18](u5ej18.py#L18) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej19.py](u5ej19.py)

Sigue imprimeTriangulo en el programa y observa la salida «Altura».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej19.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej19-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej19.py#L2) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [4](u5ej19.py#L4) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u5ej19-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](u5ej19.py#L5) | Define `class Triangulo`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](u5ej19.py#L6) | Guarda `0.0` en `float`. |
| [7](u5ej19.py#L7) | Guarda `0.0` en `float`. |

<a id="u5ej19-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](u5ej19.py#L9) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](u5ej19.py#L10) | Guarda `Triangulo(2.5, 4.8)` en `tri1`. |
| [11](u5ej19.py#L11) | Guarda `Triangulo(6.3, 9.2)` en `tri2`. |
| [12](u5ej19.py#L12) | Ejecuta `imprimeTriangulo(tri1)` con los valores disponibles en este punto. |
| [13](u5ej19.py#L13) | Ejecuta `imprimeTriangulo(tri2)` con los valores disponibles en este punto. |
| [14](u5ej19.py#L14) | Termina aquí la función y devuelve `0`. |

<a id="u5ej19-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](u5ej19.py#L16) | Define `areaTriangulo` con los parámetros `triangulo`. El cuerpo se ejecuta al invocarla. |
| [17](u5ej19.py#L17) | Termina aquí la función y devuelve `triangulo.baseNumero * triangulo.altura / 2`. |

<a id="u5ej19-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](u5ej19.py#L19) | Define `imprimeTriangulo` con los parámetros `t`. El cuerpo se ejecuta al invocarla. |
| [20](u5ej19.py#L20) | Muestra sin cambiar de línea `f"\nBase  : {t.baseNumero:.6g}"`. |
| [21](u5ej19.py#L21) | Muestra sin cambiar de línea `f"\nAltura: {t.altura:.6g}"`. |
| [22](u5ej19.py#L22) | Imprime `f"\nArea  : {areaTriangulo(t):.6g}"`. |

<a id="u5ej19-l24"></a>

| Línea | Qué hace |
|---:|---|
| [24](u5ej19.py#L24) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [25](u5ej19.py#L25) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej20.py](u5ej20.py)

Sigue mayor en el programa y observa la salida «El mayor es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej20.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej20-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej20.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u5ej20.py#L3) | Guarda `6` en `CANTIDAD`. |
| [4](u5ej20.py#L4) | Guarda `[25, 9, 93, 33, 28, 55]` en `numeros`. |
| [5](u5ej20.py#L5) | Imprime `f"El mayor es: {mayor(numeros, CANTIDAD)}"`. |
| [6](u5ej20.py#L6) | Termina aquí la función y devuelve `0`. |

<a id="u5ej20-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](u5ej20.py#L8) | Define `mayor` con los parámetros `arreglo, cantidad`. El cuerpo se ejecuta al invocarla. |
| [9](u5ej20.py#L9) | Guarda `arreglo[0]` en `mayor`. |
| [10](u5ej20.py#L10) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [11](u5ej20.py#L11) | Toma esta rama si `arreglo[i] > mayor` se cumple. |
| [12](u5ej20.py#L12) | Guarda `arreglo[i]` en `mayor`. |
| [13](u5ej20.py#L13) | Termina aquí la función y devuelve `mayor`. |

<a id="u5ej20-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u5ej20.py#L15) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [16](u5ej20.py#L16) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej21.py](u5ej21.py)

Sigue imprimeTriangulo en el programa y observa la salida «Altura».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej21.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej21-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej21.py#L2) | Carga `import random` para usar sus funciones o tipos en este archivo. |
| [3](u5ej21.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](u5ej21.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u5ej21-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u5ej21.py#L6) | Define `class Triangulo`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u5ej21.py#L7) | Guarda `0.0` en `float`. |
| [8](u5ej21.py#L8) | Guarda `0.0` en `float`. |

<a id="u5ej21-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](u5ej21.py#L10) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [11](u5ej21.py#L11) | Guarda `creaTriangulo(2.5, 4.8)` en `tri1`. |
| [12](u5ej21.py#L12) | Guarda `creaTrianguloAleatorio()` en `tri2`. |
| [13](u5ej21.py#L13) | Ejecuta `imprimeTriangulo(tri1)` con los valores disponibles en este punto. |
| [14](u5ej21.py#L14) | Ejecuta `imprimeTriangulo(tri2)` con los valores disponibles en este punto. |
| [15](u5ej21.py#L15) | Termina aquí la función y devuelve `0`. |

<a id="u5ej21-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](u5ej21.py#L17) | Define `areaTriangulo` con los parámetros `triangulo`. El cuerpo se ejecuta al invocarla. |
| [18](u5ej21.py#L18) | Termina aquí la función y devuelve `triangulo.baseNumero * triangulo.altura / 2`. |

<a id="u5ej21-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](u5ej21.py#L20) | Define `imprimeTriangulo` con los parámetros `t`. El cuerpo se ejecuta al invocarla. |
| [21](u5ej21.py#L21) | Muestra sin cambiar de línea `f"\nBase  : {t.baseNumero:.6g}"`. |
| [22](u5ej21.py#L22) | Muestra sin cambiar de línea `f"\nAltura: {t.altura:.6g}"`. |
| [23](u5ej21.py#L23) | Imprime `f"\nArea  : {areaTriangulo(t):.6g}"`. |

<a id="u5ej21-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](u5ej21.py#L25) | Define `creaTrianguloAleatorio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [27](u5ej21.py#L27) | Guarda `random.randrange(2147483648) % 10 + 1` en `baseNumero`. |
| [28](u5ej21.py#L28) | Guarda `random.randrange(2147483648) % 15 + 1` en `altura`. |
| [29](u5ej21.py#L29) | Guarda `Triangulo(baseNumero, altura)` en `t`. |
| [30](u5ej21.py#L30) | Termina aquí la función y devuelve `t`. |

<a id="u5ej21-l32"></a>

| Línea | Qué hace |
|---:|---|
| [32](u5ej21.py#L32) | Define `creaTriangulo` con los parámetros `baseNumero, altura`. El cuerpo se ejecuta al invocarla. |
| [33](u5ej21.py#L33) | Guarda `Triangulo(baseNumero, altura)` en `t`. |
| [34](u5ej21.py#L34) | Termina aquí la función y devuelve `t`. |

<a id="u5ej21-l36"></a>

| Línea | Qué hace |
|---:|---|
| [36](u5ej21.py#L36) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [37](u5ej21.py#L37) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej22.py](u5ej22.py)

Sigue mayor en el programa y observa la salida «El mayor es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej22.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej22-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej22.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u5ej22.py#L3) | Guarda `[]` en `numeros`. |
| [4](u5ej22.py#L4) | Ejecuta `numeros.append(34)` con los valores disponibles en este punto. |
| [5](u5ej22.py#L5) | Ejecuta `numeros.append(55)` con los valores disponibles en este punto. |
| [6](u5ej22.py#L6) | Ejecuta `numeros.append(47)` con los valores disponibles en este punto. |
| [7](u5ej22.py#L7) | Imprime `f"El mayor es: {mayor(numeros)}"`. |
| [8](u5ej22.py#L8) | Termina aquí la función y devuelve `0`. |

<a id="u5ej22-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](u5ej22.py#L10) | Define `mayor` con los parámetros `arreglo`. El cuerpo se ejecuta al invocarla. |
| [11](u5ej22.py#L11) | Guarda `arreglo[0]` en `mayor`. |
| [12](u5ej22.py#L12) | Recorre `i in range(0, len(arreglo))`; el límite final de `range` queda fuera del recorrido. |
| [13](u5ej22.py#L13) | Toma esta rama si `arreglo[i] > mayor` se cumple. |
| [14](u5ej22.py#L14) | Guarda `arreglo[i]` en `mayor`. |
| [15](u5ej22.py#L15) | Termina aquí la función y devuelve `mayor`. |

<a id="u5ej22-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](u5ej22.py#L17) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [18](u5ej22.py#L18) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej23.py](u5ej23.py)

Sigue imprimeVector en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej23.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej23-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej23.py#L2) | Carga `import random` para usar sus funciones o tipos en este archivo. |

<a id="u5ej23-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u5ej23.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u5ej23.py#L5) | Guarda `[]` en `numeros`. |
| [6](u5ej23.py#L6) | Guarda `creaVector(5).copy()` en `numeros`. |
| [7](u5ej23.py#L7) | Ejecuta `imprimeVector(numeros)` con los valores disponibles en este punto. |
| [8](u5ej23.py#L8) | Termina aquí la función y devuelve `0`. |

<a id="u5ej23-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](u5ej23.py#L10) | Define `creaVector` con los parámetros `cantidad`. El cuerpo se ejecuta al invocarla. |
| [12](u5ej23.py#L12) | Guarda `0` en `numero`. |
| [13](u5ej23.py#L13) | Guarda `[]` en `arreglo`. |
| [14](u5ej23.py#L14) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [15](u5ej23.py#L15) | Guarda `random.randrange(2147483648) % 100 + 1` en `numero`. |
| [16](u5ej23.py#L16) | Ejecuta `arreglo.append(numero)` con los valores disponibles en este punto. |
| [17](u5ej23.py#L17) | Termina aquí la función y devuelve `arreglo`. |

<a id="u5ej23-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](u5ej23.py#L19) | Define `imprimeVector` con los parámetros `arr`. El cuerpo se ejecuta al invocarla. |
| [20](u5ej23.py#L20) | Recorre `i in range(0, len(arr))`; el límite final de `range` queda fuera del recorrido. |
| [21](u5ej23.py#L21) | Imprime `f"{arr[i]}"`. |

<a id="u5ej23-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](u5ej23.py#L23) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [24](u5ej23.py#L24) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u5ej24.py](u5ej24.py)

Sigue los datos desde el mensaje «Direccion argv» hasta «Argumento [».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej24.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej24-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej24.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u5ej24-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u5ej24.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u5ej24.py#L5) | Imprime `f"Direccion argv: sys.argv[{0}]\n"`. |
| [6](u5ej24.py#L6) | Recorre `i in range(0, len(sys.argv))`; el límite final de `range` queda fuera del recorrido. |
| [7](u5ej24.py#L7) | Imprime `f"Argumento [{i}] (sys.argv[{i}]): {sys.argv[i]}"`. |
| [8](u5ej24.py#L8) | Termina aquí la función y devuelve `0`. |

<a id="u5ej24-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](u5ej24.py#L10) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [11](u5ej24.py#L11) | Ejecuta el programa principal y entrega su código de salida al sistema. |
