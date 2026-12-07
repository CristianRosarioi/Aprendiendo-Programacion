# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Tarea1Fibonacci.cs](Tarea1Fibonacci.cs)

Sucesion de Fibonacci
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Tarea1Fibonacci.cpp).

**Prueba:** comparación con C++. Entrada: `0 8`.

<a id="tarea1fibonacci-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea1Fibonacci.cs#L2) | Habilita los tipos de `System`. |
| [4](Tarea1Fibonacci.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="tarea1fibonacci-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Tarea1Fibonacci.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Tarea1Fibonacci.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Tarea1Fibonacci.cs#L9) | Guarda `0` en `terminoBuscado`. |
| [10](Tarea1Fibonacci.cs#L10) | Guarda `0` en `cantidad`. |
| [11](Tarea1Fibonacci.cs#L11) | Muestra sin cambiar de línea `"Ingrese el termino de Fibonacci: "`. |
| [12](Tarea1Fibonacci.cs#L12) | Lee el siguiente dato y lo convierte a número para `terminoBuscado`. |
| [14](Tarea1Fibonacci.cs#L14) | Repite el bloque mientras `terminoBuscado <= 0` se cumple. |
| [16](Tarea1Fibonacci.cs#L16) | Muestra sin cambiar de línea `"El termino debe ser mayor que cero: "`. |
| [17](Tarea1Fibonacci.cs#L17) | Lee el siguiente dato y lo convierte a número para `terminoBuscado`. |
| [20](Tarea1Fibonacci.cs#L20) | Guarda `fibonacci(terminoBuscado)` en `cantidad`. |
| [21](Tarea1Fibonacci.cs#L21) | Imprime `$"Cantidad: {cantidad}"`. |
| [22](Tarea1Fibonacci.cs#L22) | Termina aquí la función y devuelve `0`. |

<a id="tarea1fibonacci-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](Tarea1Fibonacci.cs#L25) | Define `fibonacci` con los parámetros `long n`. El cuerpo se ejecuta al invocarla. |
| [27](Tarea1Fibonacci.cs#L27) | Guarda `0` en `anterior`. |
| [28](Tarea1Fibonacci.cs#L28) | Guarda `1` en `actual`. |
| [29](Tarea1Fibonacci.cs#L29) | Guarda `0` en `siguiente`. |
| [30](Tarea1Fibonacci.cs#L30) | Toma esta rama si `n == 1` se cumple. |
| [32](Tarea1Fibonacci.cs#L32) | Termina aquí la función y devuelve `anterior`. |
| [34](Tarea1Fibonacci.cs#L34) | Toma esta rama si `n == 2` se cumple. |
| [36](Tarea1Fibonacci.cs#L36) | Termina aquí la función y devuelve `actual`. |
| [38](Tarea1Fibonacci.cs#L38) | Controla el índice con inicialización, condición de continuación y actualización: `long i = 3; i <= n; i++`. |
| [40](Tarea1Fibonacci.cs#L40) | Guarda `anterior + actual` en `siguiente`. |
| [41](Tarea1Fibonacci.cs#L41) | Guarda `actual` en `anterior`. |
| [42](Tarea1Fibonacci.cs#L42) | Guarda `siguiente` en `actual`. |
| [44](Tarea1Fibonacci.cs#L44) | Termina aquí la función y devuelve `actual`. |

Líneas [47–57](Tarea1Fibonacci.cs#L47): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Tarea2PiedraPP.cs](Tarea2PiedraPP.cs)

Juego: Piedra, Papel o Tijera
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Tarea2PiedraPP.cpp).

**Prueba:** comparación con C++. Entrada: `X S`.

<a id="tarea2piedrapp-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea2PiedraPP.cs#L2) | Habilita los tipos de `System`. |
| [4](Tarea2PiedraPP.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](Tarea2PiedraPP.cs#L6) | Guarda `'P'` en `PIEDRA`. |
| [7](Tarea2PiedraPP.cs#L7) | Guarda `'A'` en `PAPEL`. |
| [8](Tarea2PiedraPP.cs#L8) | Guarda `'T'` en `TIJERA`. |
| [9](Tarea2PiedraPP.cs#L9) | Guarda `'S'` en `SALIR`. |

<a id="tarea2piedrapp-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](Tarea2PiedraPP.cs#L11) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](Tarea2PiedraPP.cs#L13) | Fija el punto como separador decimal en la lectura y la impresión. |
| [14](Tarea2PiedraPP.cs#L14) | Guarda `'\0'` en `opcionUsuario`. |
| [15](Tarea2PiedraPP.cs#L15) | Guarda `'\0'` en `opcionComputadora`. |
| [16](Tarea2PiedraPP.cs#L16) | Guarda `""` en `resultado`. |
| [19](Tarea2PiedraPP.cs#L19) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [21](Tarea2PiedraPP.cs#L21) | Ejecuta `displayMenu()` con los valores disponibles en este punto. |
| [22](Tarea2PiedraPP.cs#L22) | Guarda `LeerLetra()` en `opcionUsuario`. |
| [24](Tarea2PiedraPP.cs#L24) | Guarda `char.ToUpperInvariant(opcionUsuario)` en `opcionUsuario`. |
| [26](Tarea2PiedraPP.cs#L26) | Repite el bloque mientras `!(inputOK(opcionUsuario))` se cumple. |
| [28](Tarea2PiedraPP.cs#L28) | Muestra sin cambiar de línea `"Opcion no valida. Intente de nuevo: "`. |
| [29](Tarea2PiedraPP.cs#L29) | Guarda `LeerLetra()` en `opcionUsuario`. |
| [30](Tarea2PiedraPP.cs#L30) | Guarda `char.ToUpperInvariant(opcionUsuario)` en `opcionUsuario`. |
| [32](Tarea2PiedraPP.cs#L32) | Toma esta rama si `opcionUsuario != SALIR` se cumple. |
| [35](Tarea2PiedraPP.cs#L35) | Guarda `getComputerOption()` en `opcionComputadora`. |
| [37](Tarea2PiedraPP.cs#L37) | Muestra sin cambiar de línea `"Usted eligio: "`. |
| [38](Tarea2PiedraPP.cs#L38) | Toma esta rama si `opcionUsuario == PIEDRA` se cumple. |
| [40](Tarea2PiedraPP.cs#L40) | Imprime `"Piedra"`. |
| [42](Tarea2PiedraPP.cs#L42) | Toma esta rama si `if (opcionUsuario == PAPEL)` se cumple. |
| [44](Tarea2PiedraPP.cs#L44) | Imprime `"Papel"`. |
| [46](Tarea2PiedraPP.cs#L46) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [48](Tarea2PiedraPP.cs#L48) | Imprime `"Tijera"`. |
| [50](Tarea2PiedraPP.cs#L50) | Muestra sin cambiar de línea `"La computadora eligio: "`. |
| [51](Tarea2PiedraPP.cs#L51) | Toma esta rama si `opcionComputadora == PIEDRA` se cumple. |
| [53](Tarea2PiedraPP.cs#L53) | Imprime `"Piedra"`. |
| [55](Tarea2PiedraPP.cs#L55) | Toma esta rama si `if (opcionComputadora == PAPEL)` se cumple. |
| [57](Tarea2PiedraPP.cs#L57) | Imprime `"Papel"`. |
| [59](Tarea2PiedraPP.cs#L59) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [61](Tarea2PiedraPP.cs#L61) | Imprime `"Tijera"`. |
| [64](Tarea2PiedraPP.cs#L64) | Guarda `checkOptions(opcionUsuario, opcionComputadora)` en `resultado`. |
| [65](Tarea2PiedraPP.cs#L65) | Imprime `$"Resultado: {resultado}"`. |
| [66](Tarea2PiedraPP.cs#L66) | Termina la línea de salida. |
| [69](Tarea2PiedraPP.cs#L69) | Repite el bloque mientras `opcionUsuario != SALIR` se cumple. |
| [70](Tarea2PiedraPP.cs#L70) | Imprime `"Gracias por jugar."`. |
| [71](Tarea2PiedraPP.cs#L71) | Termina aquí la función y devuelve `0`. |

<a id="tarea2piedrapp-l74"></a>

| Línea | Qué hace |
|---:|---|
| [74](Tarea2PiedraPP.cs#L74) | Define `displayMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [76](Tarea2PiedraPP.cs#L76) | Imprime `"===== PIEDRA, PAPEL O TIJERA ====="`. |
| [77](Tarea2PiedraPP.cs#L77) | Imprime `"P - Piedra"`. |
| [78](Tarea2PiedraPP.cs#L78) | Imprime `"A - Papel"`. |
| [79](Tarea2PiedraPP.cs#L79) | Imprime `"T - Tijera"`. |
| [80](Tarea2PiedraPP.cs#L80) | Imprime `"S - Salir"`. |
| [81](Tarea2PiedraPP.cs#L81) | Muestra sin cambiar de línea `"Opcion: "`. |

<a id="tarea2piedrapp-l84"></a>

| Línea | Qué hace |
|---:|---|
| [84](Tarea2PiedraPP.cs#L84) | Define `getComputerOption` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [86](Tarea2PiedraPP.cs#L86) | Guarda `Random.Shared.Next() % 3` en `numero`. |
| [87](Tarea2PiedraPP.cs#L87) | Toma esta rama si `numero == 0` se cumple. |
| [89](Tarea2PiedraPP.cs#L89) | Termina aquí la función y devuelve `PIEDRA`. |
| [91](Tarea2PiedraPP.cs#L91) | Toma esta rama si `if (numero == 1)` se cumple. |
| [93](Tarea2PiedraPP.cs#L93) | Termina aquí la función y devuelve `PAPEL`. |
| [95](Tarea2PiedraPP.cs#L95) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [97](Tarea2PiedraPP.cs#L97) | Termina aquí la función y devuelve `TIJERA`. |

<a id="tarea2piedrapp-l101"></a>

| Línea | Qué hace |
|---:|---|
| [101](Tarea2PiedraPP.cs#L101) | Define `checkOptions` con los parámetros `char usuario, char computadora`. El cuerpo se ejecuta al invocarla. |
| [103](Tarea2PiedraPP.cs#L103) | Toma esta rama si `usuario == computadora` se cumple. |
| [105](Tarea2PiedraPP.cs#L105) | Termina aquí la función y devuelve `"Empate :\|"`. |
| [107](Tarea2PiedraPP.cs#L107) | Toma esta rama si `(((usuario == PIEDRA) && (computadora == TIJERA)) \|\| ((usuario == TIJERA) && (computadora == PAPEL))) \|\| ((usuario == PAPEL) && (computadora == PIEDRA))` se cumple. |
| [109](Tarea2PiedraPP.cs#L109) | Termina aquí la función y devuelve `"Gano! :)"`. |
| [111](Tarea2PiedraPP.cs#L111) | Termina aquí la función y devuelve `"Perdio :("`. |

<a id="tarea2piedrapp-l114"></a>

| Línea | Qué hace |
|---:|---|
| [114](Tarea2PiedraPP.cs#L114) | Define `inputOK` con los parámetros `char opcion`. El cuerpo se ejecuta al invocarla. |
| [116](Tarea2PiedraPP.cs#L116) | Toma esta rama si `(((opcion == PIEDRA) \|\| (opcion == PAPEL)) \|\| (opcion == TIJERA)) \|\| (opcion == SALIR)` se cumple. |
| [118](Tarea2PiedraPP.cs#L118) | Termina aquí la función y devuelve `true`. |
| [120](Tarea2PiedraPP.cs#L120) | Termina aquí la función y devuelve `false`. |

Líneas [123–132](Tarea2PiedraPP.cs#L123): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="tarea2piedrapp-l133"></a>

| Línea | Qué hace |
|---:|---|
| [133](Tarea2PiedraPP.cs#L133) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [135](Tarea2PiedraPP.cs#L135) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [136](Tarea2PiedraPP.cs#L136) | Termina aquí la función y devuelve `(char)Console.Read()`. |

## [Tarea3Calc.cs](Tarea3Calc.cs)

Calculadora con argumentos de linea de comandos
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Tarea3Calc.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="tarea3calc-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea3Calc.cs#L2) | Habilita los tipos de `System`. |
| [4](Tarea3Calc.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="tarea3calc-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Tarea3Calc.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Tarea3Calc.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Tarea3Calc.cs#L9) | Guarda `0` en `numero1`. |
| [10](Tarea3Calc.cs#L10) | Guarda `0` en `numero2`. |
| [11](Tarea3Calc.cs#L11) | Guarda `0` en `resultado`. |
| [12](Tarea3Calc.cs#L12) | Guarda `'\0'` en `operacion`. |
| [14](Tarea3Calc.cs#L14) | Toma esta rama si `Environment.GetCommandLineArgs().Length != 4` se cumple. |
| [16](Tarea3Calc.cs#L16) | Imprime `"Uso: calculadora numero1 operacion numero2"`. |
| [17](Tarea3Calc.cs#L17) | Termina aquí la función y devuelve `1`. |
| [20](Tarea3Calc.cs#L20) | Guarda `double.Parse(Environment.GetCommandLineArgs()[1])` en `numero1`. |
| [21](Tarea3Calc.cs#L21) | Guarda `Environment.GetCommandLineArgs()[2][0]` en `operacion`. |
| [22](Tarea3Calc.cs#L22) | Guarda `double.Parse(Environment.GetCommandLineArgs()[3])` en `numero2`. |
| [24](Tarea3Calc.cs#L24) | Toma esta rama si `operacion == '+'` se cumple. |
| [26](Tarea3Calc.cs#L26) | Guarda `sumar(numero1, numero2)` en `resultado`. |
| [28](Tarea3Calc.cs#L28) | Toma esta rama si `if (operacion == '-')` se cumple. |
| [30](Tarea3Calc.cs#L30) | Guarda `restar(numero1, numero2)` en `resultado`. |
| [32](Tarea3Calc.cs#L32) | Toma esta rama si `if (operacion == '*')` se cumple. |
| [34](Tarea3Calc.cs#L34) | Guarda `multiplicar(numero1, numero2)` en `resultado`. |
| [36](Tarea3Calc.cs#L36) | Toma esta rama si `if (operacion == '/')` se cumple. |
| [38](Tarea3Calc.cs#L38) | Toma esta rama si `numero2 == 0` se cumple. |
| [40](Tarea3Calc.cs#L40) | Imprime `"Error: division entre cero."`. |
| [41](Tarea3Calc.cs#L41) | Termina aquí la función y devuelve `1`. |
| [43](Tarea3Calc.cs#L43) | Guarda `dividir(numero1, numero2)` en `resultado`. |
| [45](Tarea3Calc.cs#L45) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [47](Tarea3Calc.cs#L47) | Imprime `"Operacion no valida."`. |
| [48](Tarea3Calc.cs#L48) | Termina aquí la función y devuelve `1`. |
| [50](Tarea3Calc.cs#L50) | Imprime `$"Resultado: {resultado:g6}"`. |
| [51](Tarea3Calc.cs#L51) | Termina aquí la función y devuelve `0`. |

<a id="tarea3calc-l54"></a>

| Línea | Qué hace |
|---:|---|
| [54](Tarea3Calc.cs#L54) | Define `sumar` con los parámetros `double a, double b`. El cuerpo se ejecuta al invocarla. |
| [56](Tarea3Calc.cs#L56) | Termina aquí la función y devuelve `a + b`. |

<a id="tarea3calc-l59"></a>

| Línea | Qué hace |
|---:|---|
| [59](Tarea3Calc.cs#L59) | Define `restar` con los parámetros `double a, double b`. El cuerpo se ejecuta al invocarla. |
| [61](Tarea3Calc.cs#L61) | Termina aquí la función y devuelve `a - b`. |

<a id="tarea3calc-l64"></a>

| Línea | Qué hace |
|---:|---|
| [64](Tarea3Calc.cs#L64) | Define `multiplicar` con los parámetros `double a, double b`. El cuerpo se ejecuta al invocarla. |
| [66](Tarea3Calc.cs#L66) | Termina aquí la función y devuelve `a * b`. |

<a id="tarea3calc-l69"></a>

| Línea | Qué hace |
|---:|---|
| [69](Tarea3Calc.cs#L69) | Define `dividir` con los parámetros `double a, double b`. El cuerpo se ejecuta al invocarla. |
| [71](Tarea3Calc.cs#L71) | Termina aquí la función y devuelve `a / b`. |
