# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [calc.cs](calc.cs)

Sigue los datos desde el mensaje «Uso: <numero> + <numero>».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/calc.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="calc-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](calc.cs#L2) | Habilita los tipos de `System`. |
| [4](calc.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="calc-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](calc.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](calc.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](calc.cs#L9) | Guarda `4` en `CANT_ARGS_PERMITIDOS`. |
| [10](calc.cs#L10) | Guarda `"+"` en `SUMA`. |
| [11](calc.cs#L11) | Guarda `0` en `num1`. |
| [12](calc.cs#L12) | Guarda `0` en `num2`. |
| [13](calc.cs#L13) | Toma esta rama si `(Environment.GetCommandLineArgs().Length == CANT_ARGS_PERMITIDOS) && (Environment.GetCommandLineArgs()[2] == SUMA)` se cumple. |
| [15](calc.cs#L15) | Guarda `double.Parse(Environment.GetCommandLineArgs()[1])` en `num1`. |
| [16](calc.cs#L16) | Guarda `double.Parse(Environment.GetCommandLineArgs()[3])` en `num2`. |
| [17](calc.cs#L17) | Imprime `$"{num1 + num2:g6}"`. |
| [19](calc.cs#L19) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [21](calc.cs#L21) | Imprime `"Uso: <numero> + <numero>"`. |
| [23](calc.cs#L23) | Termina aquí la función y devuelve `0`. |

## [u5ej01.cs](u5ej01.cs)

Sigue despliegaMensaje, suma en el programa y observa la salida «Bienvenido a nuestra prueba».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej01.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej01-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej01.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej01.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u5ej01-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u5ej01.cs#L6) | Define `despliegaMensaje` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u5ej01.cs#L8) | Muestra sin cambiar de línea `"Bienvenido a nuestra prueba\n"`. |

<a id="u5ej01-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u5ej01.cs#L11) | Define `suma` con los parámetros `int a, int b`. El cuerpo se ejecuta al invocarla. |
| [13](u5ej01.cs#L13) | Termina aquí la función y devuelve `a + b`. |

<a id="u5ej01-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](u5ej01.cs#L16) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](u5ej01.cs#L18) | Fija el punto como separador decimal en la lectura y la impresión. |
| [19](u5ej01.cs#L19) | Ejecuta `despliegaMensaje()` con los valores disponibles en este punto. |
| [20](u5ej01.cs#L20) | Imprime `$"{suma(4, 15)}"`. |
| [21](u5ej01.cs#L21) | Termina aquí la función y devuelve `0`. |

## [u5ej02.cs](u5ej02.cs)

Sigue despliegaMensaje, suma en el programa y observa la salida «Bienvenido a nuestra prueba».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej02.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej02-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej02.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej02.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

Líneas [6–13](u5ej02.cs#L6): `static int Main()`. Las instrucciones se repiten en [u5ej01.cs, desde la línea 16](u5ej01.cs#L16); [leer la explicación línea por línea](EXPLICACIONES.md#u5ej01-l16).

<a id="u5ej02-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u5ej02.cs#L14) | Define `despliegaMensaje` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](u5ej02.cs#L16) | Muestra sin cambiar de línea `"Bienvenido a nuestra prueba\n"`. |

<a id="u5ej02-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](u5ej02.cs#L19) | Define `suma` con los parámetros `int a, int b`. El cuerpo se ejecuta al invocarla. |
| [21](u5ej02.cs#L21) | Termina aquí la función y devuelve `a + b`. |

## [u5ej03.cs](u5ej03.cs)

Sigue los datos desde el mensaje «Me pasaro».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej03.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej03-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej03.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej03.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u5ej03-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u5ej03.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u5ej03.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u5ej03.cs#L9) | Imprime `$"Me pasaron {Environment.GetCommandLineArgs().Length} argumentos."`. |
| [10](u5ej03.cs#L10) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i < Environment.GetCommandLineArgs().Length; i++`. |
| [12](u5ej03.cs#L12) | Imprime `$"{Environment.GetCommandLineArgs()[i]}"`. |
| [14](u5ej03.cs#L14) | Termina aquí la función y devuelve `0`. |

## [u5ej04.cs](u5ej04.cs)

Sigue validaOperador, opera en el programa y observa la salida «Operador incorrecto!».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej04.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej04-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej04.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej04.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](u5ej04.cs#L6) | Guarda `1` en `SUMA`. |
| [7](u5ej04.cs#L7) | Guarda `2` en `RESTA`. |
| [8](u5ej04.cs#L8) | Guarda `3` en `MULTIPLICA`. |
| [9](u5ej04.cs#L9) | Guarda `4` en `DIVIDE`. |
| [10](u5ej04.cs#L10) | Guarda `99` en `ERROR`. |

<a id="u5ej04-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u5ej04.cs#L12) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](u5ej04.cs#L14) | Fija el punto como separador decimal en la lectura y la impresión. |
| [15](u5ej04.cs#L15) | Guarda `4` en `CANT_ARGUMENTOS`. |
| [16](u5ej04.cs#L16) | Guarda `0` en `numA`. |
| [17](u5ej04.cs#L17) | Guarda `0` en `numB`. |
| [18](u5ej04.cs#L18) | Guarda `""` en `operadorStr`. |
| [19](u5ej04.cs#L19) | Guarda `0` en `operador`. |
| [20](u5ej04.cs#L20) | Toma esta rama si `Environment.GetCommandLineArgs().Length == CANT_ARGUMENTOS` se cumple. |
| [22](u5ej04.cs#L22) | Guarda `Environment.GetCommandLineArgs()[2]` en `operadorStr`. |
| [23](u5ej04.cs#L23) | Guarda `validaOperador(operadorStr)` en `operador`. |
| [24](u5ej04.cs#L24) | Toma esta rama si `operador != ERROR` se cumple. |
| [26](u5ej04.cs#L26) | Guarda `double.Parse(Environment.GetCommandLineArgs()[1])` en `numA`. |
| [28](u5ej04.cs#L28) | Guarda `double.Parse(Environment.GetCommandLineArgs()[3])` en `numB`. |
| [30](u5ej04.cs#L30) | Imprime `$"{opera(numA, numB, operador):g6}"`. |
| [32](u5ej04.cs#L32) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [34](u5ej04.cs#L34) | Imprime `"Operador incorrecto!\n\nUso: u5ej02 <numero> + <numero>"`. |
| [37](u5ej04.cs#L37) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [39](u5ej04.cs#L39) | Imprime `"Numero incorrecto de argumentos!\n\nUso: u5ej02 <numero> + <numero>"`. |
| [41](u5ej04.cs#L41) | Termina aquí la función y devuelve `0`. |

<a id="u5ej04-l44"></a>

| Línea | Qué hace |
|---:|---|
| [44](u5ej04.cs#L44) | Define `validaOperador` con los parámetros `string operador`. El cuerpo se ejecuta al invocarla. |
| [46](u5ej04.cs#L46) | Guarda `operador[0]` en `op`. |
| [47](u5ej04.cs#L47) | Guarda `99` en `resultado`. |
| [48](u5ej04.cs#L48) | Toma esta rama si `op == '+'` se cumple. |
| [50](u5ej04.cs#L50) | Guarda `SUMA` en `resultado`. |
| [52](u5ej04.cs#L52) | Toma esta rama si `if (op == '-')` se cumple. |
| [54](u5ej04.cs#L54) | Guarda `RESTA` en `resultado`. |
| [56](u5ej04.cs#L56) | Toma esta rama si `if (op == 'x' \|\| op == 'X')` se cumple. |
| [58](u5ej04.cs#L58) | Guarda `MULTIPLICA` en `resultado`. |
| [60](u5ej04.cs#L60) | Toma esta rama si `if (op == '/')` se cumple. |
| [62](u5ej04.cs#L62) | Guarda `DIVIDE` en `resultado`. |
| [64](u5ej04.cs#L64) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [66](u5ej04.cs#L66) | Guarda `ERROR` en `resultado`. |
| [68](u5ej04.cs#L68) | Termina aquí la función y devuelve `resultado`. |

<a id="u5ej04-l71"></a>

| Línea | Qué hace |
|---:|---|
| [71](u5ej04.cs#L71) | Define `opera` con los parámetros `double a, double b, int operador`. El cuerpo se ejecuta al invocarla. |
| [73](u5ej04.cs#L73) | Guarda `0` en `resultado`. |
| [74](u5ej04.cs#L74) | Toma esta rama si `operador == SUMA` se cumple. |
| [76](u5ej04.cs#L76) | Guarda `a + b` en `resultado`. |
| [78](u5ej04.cs#L78) | Toma esta rama si `if (operador == RESTA)` se cumple. |
| [80](u5ej04.cs#L80) | Guarda `a - b` en `resultado`. |
| [82](u5ej04.cs#L82) | Toma esta rama si `if (operador == MULTIPLICA)` se cumple. |
| [84](u5ej04.cs#L84) | Guarda `a * b` en `resultado`. |
| [86](u5ej04.cs#L86) | Toma esta rama si `if (operador == DIVIDE)` se cumple. |
| [88](u5ej04.cs#L88) | Guarda `a / b` en `resultado`. |
| [90](u5ej04.cs#L90) | Termina aquí la función y devuelve `resultado`. |

## [u5ej05.cs](u5ej05.cs)

Sigue imprimeArreglo en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej05.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej05-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej05.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej05.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](u5ej05.cs#L6) | Guarda `2` en `FILAS`. |
| [7](u5ej05.cs#L7) | Guarda `2` en `COLS`. |

<a id="u5ej05-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](u5ej05.cs#L9) | Define `imprimeArreglo` con los parámetros `int filas, int cols, int[][] num`. El cuerpo se ejecuta al invocarla. |
| [11](u5ej05.cs#L11) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < filas; i++`. |
| [13](u5ej05.cs#L13) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < cols; j++`. |
| [15](u5ej05.cs#L15) | Muestra sin cambiar de línea `$"{num[i][j],10}"`. |
| [17](u5ej05.cs#L17) | Termina la línea de salida. |

<a id="u5ej05-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](u5ej05.cs#L21) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [23](u5ej05.cs#L23) | Fija el punto como separador decimal en la lectura y la impresión. |
| [24](u5ej05.cs#L24) | Guarda `{ new int[] { 1, 5 }, new int[] { 2, 3 } }` en `numeros`. |
| [25](u5ej05.cs#L25) | Ejecuta `imprimeArreglo(FILAS, COLS, numeros)` con los valores disponibles en este punto. |
| [26](u5ej05.cs#L26) | Termina aquí la función y devuelve `0`. |

## [u5ej06.cs](u5ej06.cs)

Sigue suma en el programa y observa la salida «Invocando funcion con 2 parametros».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej06.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej06-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej06.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej06.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u5ej06-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u5ej06.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u5ej06.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u5ej06.cs#L9) | Guarda `3` en `num1`. |
| [10](u5ej06.cs#L10) | Guarda `6` en `num2`. |
| [11](u5ej06.cs#L11) | Imprime `$"Invocando funcion con 2 parametros: {suma(num1, num2)}"`. |
| [12](u5ej06.cs#L12) | Imprime `$"Invocando funcion con 3 parametros: {suma(num1, num2, 1)}"`. |
| [13](u5ej06.cs#L13) | Termina aquí la función y devuelve `0`. |

<a id="u5ej06-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](u5ej06.cs#L16) | Define `suma` con los parámetros `int a, int b, int c = 0`. El cuerpo se ejecuta al invocarla. |
| [18](u5ej06.cs#L18) | Termina aquí la función y devuelve `a + b + c`. |

## [u5ej07.cs](u5ej07.cs)

Sigue calculaArea en el programa y observa la salida «El area del triangulo es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej07.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

Líneas [1–11](u5ej07.cs#L1): `// Sigue calculaArea en el programa y observa la salida «El area del triangulo es».`. Las instrucciones se repiten en [u3ej11.cs, desde la línea 1](../../../Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej11.cs#L1); [leer la explicación línea por línea](../../../Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/EXPLICACIONES.md#u3ej11-l1).

<a id="u5ej07-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u5ej07.cs#L12) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](u5ej07.cs#L14) | Fija el punto como separador decimal en la lectura y la impresión. |
| [16](u5ej07.cs#L16) | Guarda `new()` en `tri`. |
| [21](u5ej07.cs#L21) | Guarda `creaTriangulo(3.5, 8)` en `tri`. |
| [25](u5ej07.cs#L25) | Imprime `$"El area del triangulo es: {calculaArea(tri):g6}"`. |
| [26](u5ej07.cs#L26) | Termina aquí la función y devuelve `0`. |

<a id="u5ej07-l29"></a>

| Línea | Qué hace |
|---:|---|
| [29](u5ej07.cs#L29) | Define `calculaArea` con los parámetros `Triangulo b`. El cuerpo se ejecuta al invocarla. |
| [31](u5ej07.cs#L31) | Termina aquí la función y devuelve `b.baseNumero * b.altura / 2`. |

<a id="u5ej07-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](u5ej07.cs#L34) | Define `creaTriangulo` con los parámetros `double x, double y`. El cuerpo se ejecuta al invocarla. |
| [36](u5ej07.cs#L36) | Guarda `new()` en `t`. |
| [37](u5ej07.cs#L37) | Guarda `x` en `t.baseNumero`. |
| [38](u5ej07.cs#L38) | Guarda `y` en `t.altura`. |
| [39](u5ej07.cs#L39) | Termina aquí la función y devuelve `t`. |

## [u5ej08.cs](u5ej08.cs)

Sigue imprimeVector en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej08.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej08-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej08.cs#L2) | Habilita los tipos de `System`. |
| [3](u5ej08.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](u5ej08.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u5ej08-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u5ej08.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u5ej08.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u5ej08.cs#L10) | Guarda `creaVector(10, 50)` en `numeros`. |
| [11](u5ej08.cs#L11) | Ejecuta `imprimeVector(numeros)` con los valores disponibles en este punto. |
| [12](u5ej08.cs#L12) | Termina aquí la función y devuelve `0`. |

<a id="u5ej08-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u5ej08.cs#L15) | Ejecuta `static List<int> creaVector(int cantidad, int limite)` con los valores disponibles en este punto. |
| [18](u5ej08.cs#L18) | Guarda `new()` en `temp`. |
| [19](u5ej08.cs#L19) | Guarda `0` en `numero`. |
| [20](u5ej08.cs#L20) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [22](u5ej08.cs#L22) | Guarda `Random.Shared.Next() % limite + 1` en `numero`. |
| [23](u5ej08.cs#L23) | Ejecuta `temp.Add(numero)` con los valores disponibles en este punto. |
| [25](u5ej08.cs#L25) | Termina aquí la función y devuelve `temp`. |

<a id="u5ej08-l28"></a>

| Línea | Qué hace |
|---:|---|
| [28](u5ej08.cs#L28) | Define `imprimeVector` con los parámetros `List<int> v`. El cuerpo se ejecuta al invocarla. |
| [30](u5ej08.cs#L30) | Guarda `0` en `ite`. |
| [31](u5ej08.cs#L31) | Repite el bloque mientras `ite != v.Count` se cumple. |
| [33](u5ej08.cs#L33) | Imprime `$"{v[ite]}"`. |
| [34](u5ej08.cs#L34) | Incrementa `ite` en una unidad. |

## [u5ej09.cs](u5ej09.cs)

Sigue imprimeRectangulos, dibujaRectangulo en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej09.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej09-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej09.cs#L2) | Habilita los tipos de `System`. |
| [3](u5ej09.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](u5ej09.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u5ej09.cs#L7) | Define `class Rectangulo`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](u5ej09.cs#L9) | Guarda `0` en `ancho`. |
| [10](u5ej09.cs#L10) | Guarda `0` en `altura`. |
| [11](u5ej09.cs#L11) | Al llamar a `Copiar`, evalúa `(Rectangulo)MemberwiseClone()`. |

<a id="u5ej09-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u5ej09.cs#L14) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](u5ej09.cs#L16) | Fija el punto como separador decimal en la lectura y la impresión. |
| [17](u5ej09.cs#L17) | Guarda `creaRectangulos(5)` en `rectangulos`. |
| [18](u5ej09.cs#L18) | Ejecuta `imprimeRectangulos(rectangulos)` con los valores disponibles en este punto. |
| [19](u5ej09.cs#L19) | Termina aquí la función y devuelve `0`. |

<a id="u5ej09-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](u5ej09.cs#L22) | Ejecuta `static List<Rectangulo> creaRectangulos(int cantidad)` con los valores disponibles en este punto. |
| [24](u5ej09.cs#L24) | Guarda `new()` en `temp`. |
| [25](u5ej09.cs#L25) | Guarda `new()` en `r`. |
| [27](u5ej09.cs#L27) | Guarda `40` en `ANCHO`. |
| [28](u5ej09.cs#L28) | Guarda `15` en `ALTURA`. |
| [29](u5ej09.cs#L29) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [31](u5ej09.cs#L31) | Guarda `Random.Shared.Next() % ANCHO + 1` en `r.ancho`. |
| [32](u5ej09.cs#L32) | Guarda `Random.Shared.Next() % ALTURA + 1` en `r.altura`. |
| [33](u5ej09.cs#L33) | Ejecuta `temp.Add(r.Copiar())` con los valores disponibles en este punto. |
| [35](u5ej09.cs#L35) | Termina aquí la función y devuelve `temp`. |

<a id="u5ej09-l38"></a>

| Línea | Qué hace |
|---:|---|
| [38](u5ej09.cs#L38) | Define `imprimeRectangulos` con los parámetros `List<Rectangulo> rects`. El cuerpo se ejecuta al invocarla. |
| [40](u5ej09.cs#L40) | Guarda `{ '#', '$', '@', '*', '&', '~' }` en `caracteres`. |
| [42](u5ej09.cs#L42) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < rects.Count; i++`. |
| [44](u5ej09.cs#L44) | Ejecuta `dibujaRectangulo(rects[i], caracteres[Random.Shared.Next() % 6])` con los valores disponibles en este punto. |

<a id="u5ej09-l48"></a>

| Línea | Qué hace |
|---:|---|
| [48](u5ej09.cs#L48) | Define `dibujaRectangulo` con los parámetros `Rectangulo r, char letra`. El cuerpo se ejecuta al invocarla. |
| [50](u5ej09.cs#L50) | Controla el índice con inicialización, condición de continuación y actualización: `int fila = 0; fila < r.altura; fila++`. |
| [52](u5ej09.cs#L52) | Controla el índice con inicialización, condición de continuación y actualización: `int columna = 0; columna < r.ancho; columna++`. |
| [54](u5ej09.cs#L54) | Muestra sin cambiar de línea `$"{letra}"`. |
| [56](u5ej09.cs#L56) | Termina la línea de salida. |
| [58](u5ej09.cs#L58) | Imprime `"\n"`. |

## [u5ej10.cs](u5ej10.cs)

Sigue imprimePostre en el programa y observa la salida «Postre 1».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej10.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej10-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej10.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej10.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u5ej10-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u5ej10.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u5ej10.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u5ej10.cs#L9) | Ejecuta `imprimePostre("Chocolate")` con los valores disponibles en este punto. |
| [10](u5ej10.cs#L10) | Termina aquí la función y devuelve `0`. |

<a id="u5ej10-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](u5ej10.cs#L13) | Define `imprimePostre` con los parámetros `string a = "Brownie", string b = "Tres leche", string c = "Frape de Macadamia"`. El cuerpo se ejecuta al invocarla. |
| [15](u5ej10.cs#L15) | Imprime `$"Postre 1: {a}"`. |
| [16](u5ej10.cs#L16) | Imprime `$"Postre 2: {b}"`. |
| [17](u5ej10.cs#L17) | Imprime `$"Postre 3: {c}"`. |

## [u5ej11.cs](u5ej11.cs)

Sigue cambiaNumero en el programa y observa la salida «El valor de numero es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej11.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej11-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej11.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej11.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u5ej11-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u5ej11.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u5ej11.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u5ej11.cs#L9) | Guarda `new int[] { 5 }` en `numero`. |
| [10](u5ej11.cs#L10) | Imprime `$"El valor de numero es: {numero[0]}"`. |
| [11](u5ej11.cs#L11) | Imprime `$"Numero esta en la siguiente direccion de RAM: numero[{0}]"`. |
| [12](u5ej11.cs#L12) | Ejecuta `cambiaNumero(ref numero[0])` con los valores disponibles en este punto. |
| [13](u5ej11.cs#L13) | Imprime `$"Dentro de main: {numero[0]}"`. |
| [14](u5ej11.cs#L14) | Termina aquí la función y devuelve `0`. |

<a id="u5ej11-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](u5ej11.cs#L17) | Define `cambiaNumero` con los parámetros `ref int valor`. El cuerpo se ejecuta al invocarla. |
| [19](u5ej11.cs#L19) | Añade al valor anterior de `valor` la expresión `2`. |
| [20](u5ej11.cs#L20) | Imprime `$"Estoy dentro de la funcion: {valor}"`. |

## [u5ej12.cs](u5ej12.cs)

Sigue calcAreaFigura, calcAreaFigura en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej12.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej12-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej12.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej12.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](u5ej12.cs#L6) | Define `class Rectangulo`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](u5ej12.cs#L8) | Guarda `0` en `ancho`. |
| [9](u5ej12.cs#L9) | Guarda `0` en `altura`. |
| [12](u5ej12.cs#L12) | Define `class Triangulo`: agrupa los datos o comportamientos que se usarán juntos. |
| [14](u5ej12.cs#L14) | Guarda `0` en `baseNumero`. |
| [15](u5ej12.cs#L15) | Guarda `0` en `altura`. |

<a id="u5ej12-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u5ej12.cs#L18) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [20](u5ej12.cs#L20) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](u5ej12.cs#L21) | Guarda `new Triangulo { baseNumero = 10.0, altura = 15.0 }` en `tri`. |
| [22](u5ej12.cs#L22) | Guarda `new Rectangulo { ancho = 15.5, altura = 21.3 }` en `rec`. |
| [23](u5ej12.cs#L23) | Imprime `$"{areaTriangulo(tri):g6}"`. |
| [24](u5ej12.cs#L24) | Imprime `$"{areaRectangulo(rec):g6}"`. |
| [25](u5ej12.cs#L25) | Termina aquí la función y devuelve `0`. |

<a id="u5ej12-l28"></a>

| Línea | Qué hace |
|---:|---|
| [28](u5ej12.cs#L28) | Define `areaTriangulo` con los parámetros `Triangulo t`. El cuerpo se ejecuta al invocarla. |
| [30](u5ej12.cs#L30) | Termina aquí la función y devuelve `t.baseNumero * t.altura / 2`. |

<a id="u5ej12-l33"></a>

| Línea | Qué hace |
|---:|---|
| [33](u5ej12.cs#L33) | Define `areaRectangulo` con los parámetros `Rectangulo r`. El cuerpo se ejecuta al invocarla. |
| [35](u5ej12.cs#L35) | Termina aquí la función y devuelve `r.ancho * r.altura`. |

## [u5ej13.cs](u5ej13.cs)

Sigue cambia en el programa y observa la salida «En main()».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej13.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej13-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej13.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej13.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u5ej13-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u5ej13.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u5ej13.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u5ej13.cs#L9) | Guarda `5` en `numero`. |
| [10](u5ej13.cs#L10) | Ejecuta `cambia(numero)` con los valores disponibles en este punto. |
| [11](u5ej13.cs#L11) | Imprime `$"En main() = {numero}"`. |
| [12](u5ej13.cs#L12) | Termina aquí la función y devuelve `0`. |

<a id="u5ej13-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u5ej13.cs#L15) | Define `cambia` con los parámetros `int valor`. El cuerpo se ejecuta al invocarla. |
| [17](u5ej13.cs#L17) | Añade al valor anterior de `valor` la expresión `8`. |
| [18](u5ej13.cs#L18) | Imprime `$"En cambia() = {valor}"`. |

## [u5ej14.cs](u5ej14.cs)

Sigue cambia en el programa y observa la salida «En main()».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej14.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej14-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej14.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej14.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u5ej14-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u5ej14.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u5ej14.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u5ej14.cs#L9) | Guarda `5` en `numero`. |
| [10](u5ej14.cs#L10) | Ejecuta `cambia(ref numero)` con los valores disponibles en este punto. |
| [11](u5ej14.cs#L11) | Imprime `$"En main() = {numero}"`. |
| [12](u5ej14.cs#L12) | Termina aquí la función y devuelve `0`. |

<a id="u5ej14-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u5ej14.cs#L15) | Define `cambia` con los parámetros `ref int valor`. El cuerpo se ejecuta al invocarla. |
| [17](u5ej14.cs#L17) | Añade al valor anterior de `valor` la expresión `8`. |
| [18](u5ej14.cs#L18) | Imprime `$"En cambia() = {valor}"`. |

## [u5ej15.cs](u5ej15.cs)

Sigue suma, suma en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej15.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej15-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej15.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej15.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u5ej15-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u5ej15.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u5ej15.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u5ej15.cs#L9) | Imprime `$"{suma(4, 5)}"`. |
| [10](u5ej15.cs#L10) | Imprime `$"{sumaDecimal(3.5, 4.0):g6}"`. |
| [11](u5ej15.cs#L11) | Termina aquí la función y devuelve `0`. |

<a id="u5ej15-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u5ej15.cs#L14) | Define `suma` con los parámetros `int a, int b`. El cuerpo se ejecuta al invocarla. |
| [16](u5ej15.cs#L16) | Termina aquí la función y devuelve `a + b`. |

<a id="u5ej15-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](u5ej15.cs#L19) | Define `sumaDecimal` con los parámetros `double a, double b`. El cuerpo se ejecuta al invocarla. |
| [21](u5ej15.cs#L21) | Termina aquí la función y devuelve `a + b`. |

## [u5ej16.cs](u5ej16.cs)

Sigue suma, suma en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej16.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej16-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej16.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej16.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u5ej16-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u5ej16.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u5ej16.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u5ej16.cs#L9) | Guarda `{ 23, 4, 56, 1, -9 }` en `arreglo`. |
| [10](u5ej16.cs#L10) | Imprime `$"{suma(4, 5)}"`. |
| [11](u5ej16.cs#L11) | Imprime `$"{sumaArreglo(arreglo, 5)}"`. |
| [12](u5ej16.cs#L12) | Termina aquí la función y devuelve `0`. |

<a id="u5ej16-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u5ej16.cs#L15) | Define `suma` con los parámetros `int a, int b`. El cuerpo se ejecuta al invocarla. |
| [17](u5ej16.cs#L17) | Termina aquí la función y devuelve `a + b`. |

<a id="u5ej16-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](u5ej16.cs#L20) | Define `sumaArreglo` con los parámetros `int[] arr, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [22](u5ej16.cs#L22) | Guarda `0` en `total`. |
| [23](u5ej16.cs#L23) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [25](u5ej16.cs#L25) | Añade al valor anterior de `total` la expresión `arr[i]`. |
| [27](u5ej16.cs#L27) | Termina aquí la función y devuelve `total`. |

## [u5ej17.cs](u5ej17.cs)

Sigue printMessage en el programa y observa la salida «Cantidad de veces que me han llamado».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej17.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej17-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej17.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej17.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](u5ej17.cs#L6) | Guarda `0` en `cantidadDeLlamadas`. |

<a id="u5ej17-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](u5ej17.cs#L8) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](u5ej17.cs#L10) | Fija el punto como separador decimal en la lectura y la impresión. |
| [11](u5ej17.cs#L11) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 10; i++`. |
| [13](u5ej17.cs#L13) | Ejecuta `printMessage()` con los valores disponibles en este punto. |
| [15](u5ej17.cs#L15) | Termina aquí la función y devuelve `0`. |

<a id="u5ej17-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u5ej17.cs#L18) | Define `printMessage` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [20](u5ej17.cs#L20) | Incrementa `cantidadDeLlamadas` en una unidad. |
| [21](u5ej17.cs#L21) | Imprime `$"Cantidad de veces que me han llamado: {cantidadDeLlamadas}"`. |

## [u5ej18.cs](u5ej18.cs)

Sigue suma, suma, suma en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej18.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej18-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej18.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej18.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u5ej18-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u5ej18.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u5ej18.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u5ej18.cs#L9) | Imprime `$"{suma(3, 4)}"`. |
| [10](u5ej18.cs#L10) | Imprime `$"{sumaCuatro(8, 7, 92, 1)}"`. |
| [11](u5ej18.cs#L11) | Imprime `$"{sumaDecimal(3.2f, 4.5f):g6}"`. |
| [12](u5ej18.cs#L12) | Termina aquí la función y devuelve `0`. |

<a id="u5ej18-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u5ej18.cs#L15) | Define `suma` con los parámetros `int a, int b`. El cuerpo se ejecuta al invocarla. |
| [17](u5ej18.cs#L17) | Termina aquí la función y devuelve `a + b`. |

<a id="u5ej18-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](u5ej18.cs#L20) | Define `sumaCuatro` con los parámetros `int a, int b, int c, int d`. El cuerpo se ejecuta al invocarla. |
| [22](u5ej18.cs#L22) | Termina aquí la función y devuelve `a + b + c + d`. |

<a id="u5ej18-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](u5ej18.cs#L25) | Define `sumaDecimal` con los parámetros `float a, float b`. El cuerpo se ejecuta al invocarla. |
| [27](u5ej18.cs#L27) | Termina aquí la función y devuelve `a + b`. |

## [u5ej19.cs](u5ej19.cs)

Sigue imprimeTriangulo en el programa y observa la salida «Altura».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej19.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

Líneas [1–11](u5ej19.cs#L1): `// Sigue imprimeTriangulo en el programa y observa la salida «Altura».`. Las instrucciones se repiten en [u3ej11.cs, desde la línea 1](../../../Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej11.cs#L1); [leer la explicación línea por línea](../../../Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/EXPLICACIONES.md#u3ej11-l1).

<a id="u5ej19-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u5ej19.cs#L12) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](u5ej19.cs#L14) | Fija el punto como separador decimal en la lectura y la impresión. |
| [15](u5ej19.cs#L15) | Guarda `new Triangulo { baseNumero = 2.5, altura = 4.8 }` en `tri1`. |
| [16](u5ej19.cs#L16) | Guarda `new Triangulo { baseNumero = 6.3, altura = 9.2 }` en `tri2`. |
| [17](u5ej19.cs#L17) | Ejecuta `imprimeTriangulo(tri1)` con los valores disponibles en este punto. |
| [18](u5ej19.cs#L18) | Ejecuta `imprimeTriangulo(tri2)` con los valores disponibles en este punto. |
| [19](u5ej19.cs#L19) | Termina aquí la función y devuelve `0`. |

<a id="u5ej19-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](u5ej19.cs#L22) | Define `areaTriangulo` con los parámetros `Triangulo triangulo`. El cuerpo se ejecuta al invocarla. |
| [24](u5ej19.cs#L24) | Termina aquí la función y devuelve `triangulo.baseNumero * triangulo.altura / 2`. |

<a id="u5ej19-l27"></a>

| Línea | Qué hace |
|---:|---|
| [27](u5ej19.cs#L27) | Define `imprimeTriangulo` con los parámetros `Triangulo t`. El cuerpo se ejecuta al invocarla. |
| [29](u5ej19.cs#L29) | Muestra sin cambiar de línea `$"\nBase  : {t.baseNumero:g6}"`. |
| [30](u5ej19.cs#L30) | Muestra sin cambiar de línea `$"\nAltura: {t.altura:g6}"`. |
| [31](u5ej19.cs#L31) | Imprime `$"\nArea  : {areaTriangulo(t):g6}"`. |

## [u5ej20.cs](u5ej20.cs)

Sigue mayor en el programa y observa la salida «El mayor es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej20.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej20-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej20.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej20.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u5ej20-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u5ej20.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u5ej20.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u5ej20.cs#L9) | Guarda `6` en `CANTIDAD`. |
| [10](u5ej20.cs#L10) | Guarda `{ 25, 9, 93, 33, 28, 55 }` en `numeros`. |
| [11](u5ej20.cs#L11) | Imprime `$"El mayor es: {mayor(numeros, CANTIDAD)}"`. |
| [12](u5ej20.cs#L12) | Termina aquí la función y devuelve `0`. |

<a id="u5ej20-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u5ej20.cs#L15) | Define `mayor` con los parámetros `int[] arreglo, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [17](u5ej20.cs#L17) | Guarda `arreglo[0]` en `mayor`. |
| [18](u5ej20.cs#L18) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [20](u5ej20.cs#L20) | Toma esta rama si `arreglo[i] > mayor` se cumple. |
| [22](u5ej20.cs#L22) | Guarda `arreglo[i]` en `mayor`. |
| [25](u5ej20.cs#L25) | Termina aquí la función y devuelve `mayor`. |

## [u5ej21.cs](u5ej21.cs)

Sigue imprimeTriangulo en el programa y observa la salida «Altura».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej21.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

Líneas [1–11](u5ej21.cs#L1): `// Sigue imprimeTriangulo en el programa y observa la salida «Altura».`. Las instrucciones se repiten en [u3ej11.cs, desde la línea 1](../../../Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej11.cs#L1); [leer la explicación línea por línea](../../../Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/EXPLICACIONES.md#u3ej11-l1).

<a id="u5ej21-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u5ej21.cs#L12) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](u5ej21.cs#L14) | Fija el punto como separador decimal en la lectura y la impresión. |
| [15](u5ej21.cs#L15) | Guarda `creaTriangulo(2.5, 4.8)` en `tri1`. |
| [16](u5ej21.cs#L16) | Guarda `creaTrianguloAleatorio()` en `tri2`. |
| [17](u5ej21.cs#L17) | Ejecuta `imprimeTriangulo(tri1)` con los valores disponibles en este punto. |
| [18](u5ej21.cs#L18) | Ejecuta `imprimeTriangulo(tri2)` con los valores disponibles en este punto. |
| [19](u5ej21.cs#L19) | Termina aquí la función y devuelve `0`. |

<a id="u5ej21-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](u5ej21.cs#L22) | Define `areaTriangulo` con los parámetros `Triangulo triangulo`. El cuerpo se ejecuta al invocarla. |
| [24](u5ej21.cs#L24) | Termina aquí la función y devuelve `triangulo.baseNumero * triangulo.altura / 2`. |

Líneas [27–33](u5ej21.cs#L27): `static void imprimeTriangulo(Triangulo t)`. Las instrucciones se repiten en [u5ej19.cs, desde la línea 27](u5ej19.cs#L27); [leer la explicación línea por línea](EXPLICACIONES.md#u5ej19-l27).

<a id="u5ej21-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](u5ej21.cs#L34) | Define `creaTrianguloAleatorio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [37](u5ej21.cs#L37) | Guarda `Random.Shared.Next() % 10 + 1` en `baseNumero`. |
| [38](u5ej21.cs#L38) | Guarda `Random.Shared.Next() % 15 + 1` en `altura`. |
| [39](u5ej21.cs#L39) | Guarda `new Triangulo { baseNumero = baseNumero, altura = altura }` en `t`. |
| [40](u5ej21.cs#L40) | Termina aquí la función y devuelve `t`. |

<a id="u5ej21-l43"></a>

| Línea | Qué hace |
|---:|---|
| [43](u5ej21.cs#L43) | Define `creaTriangulo` con los parámetros `double baseNumero, double altura`. El cuerpo se ejecuta al invocarla. |
| [45](u5ej21.cs#L45) | Guarda `new Triangulo { baseNumero = baseNumero, altura = altura }` en `t`. |
| [46](u5ej21.cs#L46) | Termina aquí la función y devuelve `t`. |

## [u5ej22.cs](u5ej22.cs)

Sigue mayor en el programa y observa la salida «El mayor es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej22.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej22-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej22.cs#L2) | Habilita los tipos de `System`. |
| [3](u5ej22.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](u5ej22.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u5ej22-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u5ej22.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u5ej22.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u5ej22.cs#L10) | Guarda `new()` en `numeros`. |
| [11](u5ej22.cs#L11) | Ejecuta `numeros.Add(34)` con los valores disponibles en este punto. |
| [12](u5ej22.cs#L12) | Ejecuta `numeros.Add(55)` con los valores disponibles en este punto. |
| [13](u5ej22.cs#L13) | Ejecuta `numeros.Add(47)` con los valores disponibles en este punto. |
| [14](u5ej22.cs#L14) | Imprime `$"El mayor es: {mayor(numeros)}"`. |
| [15](u5ej22.cs#L15) | Termina aquí la función y devuelve `0`. |

<a id="u5ej22-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u5ej22.cs#L18) | Define `mayor` con los parámetros `List<int> arreglo`. El cuerpo se ejecuta al invocarla. |
| [20](u5ej22.cs#L20) | Guarda `arreglo[0]` en `mayor`. |
| [21](u5ej22.cs#L21) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < arreglo.Count; i++`. |
| [23](u5ej22.cs#L23) | Toma esta rama si `arreglo[i] > mayor` se cumple. |
| [25](u5ej22.cs#L25) | Guarda `arreglo[i]` en `mayor`. |
| [28](u5ej22.cs#L28) | Termina aquí la función y devuelve `mayor`. |

## [u5ej23.cs](u5ej23.cs)

Sigue imprimeVector en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej23.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej23-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej23.cs#L2) | Habilita los tipos de `System`. |
| [3](u5ej23.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](u5ej23.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u5ej23-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u5ej23.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u5ej23.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u5ej23.cs#L10) | Guarda `new()` en `numeros`. |
| [11](u5ej23.cs#L11) | Guarda `new List<int>(creaVector(5))` en `numeros`. |
| [12](u5ej23.cs#L12) | Ejecuta `imprimeVector(numeros)` con los valores disponibles en este punto. |
| [13](u5ej23.cs#L13) | Termina aquí la función y devuelve `0`. |

<a id="u5ej23-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](u5ej23.cs#L16) | Ejecuta `static List<int> creaVector(int cantidad)` con los valores disponibles en este punto. |
| [19](u5ej23.cs#L19) | Guarda `0` en `numero`. |
| [20](u5ej23.cs#L20) | Guarda `new()` en `arreglo`. |
| [21](u5ej23.cs#L21) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [23](u5ej23.cs#L23) | Guarda `Random.Shared.Next() % 100 + 1` en `numero`. |
| [24](u5ej23.cs#L24) | Ejecuta `arreglo.Add(numero)` con los valores disponibles en este punto. |
| [26](u5ej23.cs#L26) | Termina aquí la función y devuelve `arreglo`. |

<a id="u5ej23-l29"></a>

| Línea | Qué hace |
|---:|---|
| [29](u5ej23.cs#L29) | Define `imprimeVector` con los parámetros `List<int> arr`. El cuerpo se ejecuta al invocarla. |
| [31](u5ej23.cs#L31) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < arr.Count; i++`. |
| [33](u5ej23.cs#L33) | Imprime `$"{arr[i]}"`. |

## [u5ej24.cs](u5ej24.cs)

Sigue los datos desde el mensaje «Direccion argv» hasta «Argumento [».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/u5ej24.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u5ej24-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u5ej24.cs#L2) | Habilita los tipos de `System`. |
| [4](u5ej24.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u5ej24-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u5ej24.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u5ej24.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u5ej24.cs#L9) | Imprime `$"Direccion argv: Environment.GetCommandLineArgs()[{0}]\n"`. |
| [10](u5ej24.cs#L10) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < Environment.GetCommandLineArgs().Length; i++`. |
| [12](u5ej24.cs#L12) | Imprime `$"Argumento [{i}] (Environment.GetCommandLineArgs()[{i}]): {Environment.GetCommandLineArgs()[i]}"`. |
| [14](u5ej24.cs#L14) | Termina aquí la función y devuelve `0`. |
