# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Ej1.cs](Ej1.cs)

Sigue saludar en el programa y observa la salida «Bienvenido al programa de C».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej1.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ej1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej1.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej1.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej1-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej1.cs#L6) | Define `saludar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Ej1.cs#L8) | Imprime `"Bienvenido al programa de C++"`. |

<a id="ej1-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](Ej1.cs#L11) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](Ej1.cs#L13) | Fija el punto como separador decimal en la lectura y la impresión. |
| [14](Ej1.cs#L14) | Ejecuta `saludar()` con los valores disponibles en este punto. |
| [15](Ej1.cs#L15) | Termina aquí la función y devuelve `0`. |

## [Ej10.cs](Ej10.cs)

Sigue mostrarMenu, sumar, restar, multiplicar, dividir en el programa y observa la salida «Seleccione una opcio».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej10.cpp).

**Prueba:** comparación con C++. Entrada: `1 7 4 0`.

<a id="ej10-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej10.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej10.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej10-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej10.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Ej10.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Ej10.cs#L9) | Guarda `0` en `opcion`. |
| [10](Ej10.cs#L10) | Guarda `0` en `numero1`. |
| [11](Ej10.cs#L11) | Guarda `0` en `numero2`. |
| [12](Ej10.cs#L12) | Guarda `0` en `resultado`. |
| [13](Ej10.cs#L13) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [15](Ej10.cs#L15) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [16](Ej10.cs#L16) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [17](Ej10.cs#L17) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [18](Ej10.cs#L18) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > 4)` se cumple. |
| [20](Ej10.cs#L20) | Muestra sin cambiar de línea `"Opcion invalida: "`. |
| [21](Ej10.cs#L21) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [23](Ej10.cs#L23) | Toma esta rama si `opcion != 0` se cumple. |
| [25](Ej10.cs#L25) | Muestra sin cambiar de línea `"Introduzca el primer numero: "`. |
| [26](Ej10.cs#L26) | Lee el siguiente dato y lo convierte a número para `numero1`. |
| [27](Ej10.cs#L27) | Muestra sin cambiar de línea `"Introduzca el segundo numero: "`. |
| [28](Ej10.cs#L28) | Lee el siguiente dato y lo convierte a número para `numero2`. |
| [29](Ej10.cs#L29) | Toma esta rama si `opcion == 1` se cumple. |
| [31](Ej10.cs#L31) | Guarda `sumar(numero1, numero2)` en `resultado`. |
| [33](Ej10.cs#L33) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [35](Ej10.cs#L35) | Guarda `restar(numero1, numero2)` en `resultado`. |
| [37](Ej10.cs#L37) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [39](Ej10.cs#L39) | Guarda `multiplicar(numero1, numero2)` en `resultado`. |
| [41](Ej10.cs#L41) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [43](Ej10.cs#L43) | Repite el bloque mientras `numero2 == 0` se cumple. |
| [45](Ej10.cs#L45) | Imprime `"No se puede dividir entre cero."`. |
| [46](Ej10.cs#L46) | Muestra sin cambiar de línea `"Introduzca otro divisor: "`. |
| [47](Ej10.cs#L47) | Lee el siguiente dato y lo convierte a número para `numero2`. |
| [49](Ej10.cs#L49) | Guarda `dividir(numero1, numero2)` en `resultado`. |
| [51](Ej10.cs#L51) | Imprime `$"Resultado: {resultado:g6}"`. |
| [54](Ej10.cs#L54) | Repite el bloque mientras `opcion != 0` se cumple. |
| [55](Ej10.cs#L55) | Imprime `"Programa finalizado."`. |
| [56](Ej10.cs#L56) | Termina aquí la función y devuelve `0`. |

<a id="ej10-l59"></a>

| Línea | Qué hace |
|---:|---|
| [59](Ej10.cs#L59) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [61](Ej10.cs#L61) | Imprime `"\nCALCULADORA"`. |
| [62](Ej10.cs#L62) | Imprime `"1. Sumar"`. |
| [63](Ej10.cs#L63) | Imprime `"2. Restar"`. |
| [64](Ej10.cs#L64) | Imprime `"3. Multiplicar"`. |
| [65](Ej10.cs#L65) | Imprime `"4. Dividir"`. |
| [66](Ej10.cs#L66) | Imprime `"0. Salir"`. |

<a id="ej10-l69"></a>

| Línea | Qué hace |
|---:|---|
| [69](Ej10.cs#L69) | Define `sumar` con los parámetros `double a, double b`. El cuerpo se ejecuta al invocarla. |
| [71](Ej10.cs#L71) | Termina aquí la función y devuelve `a + b`. |

<a id="ej10-l74"></a>

| Línea | Qué hace |
|---:|---|
| [74](Ej10.cs#L74) | Define `restar` con los parámetros `double a, double b`. El cuerpo se ejecuta al invocarla. |
| [76](Ej10.cs#L76) | Termina aquí la función y devuelve `a - b`. |

<a id="ej10-l79"></a>

| Línea | Qué hace |
|---:|---|
| [79](Ej10.cs#L79) | Define `multiplicar` con los parámetros `double a, double b`. El cuerpo se ejecuta al invocarla. |
| [81](Ej10.cs#L81) | Termina aquí la función y devuelve `a * b`. |

<a id="ej10-l84"></a>

| Línea | Qué hace |
|---:|---|
| [84](Ej10.cs#L84) | Define `dividir` con los parámetros `double a, double b`. El cuerpo se ejecuta al invocarla. |
| [86](Ej10.cs#L86) | Termina aquí la función y devuelve `a / b`. |

Líneas [89–99](Ej10.cs#L89): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Ej2.cs](Ej2.cs)

Sigue mostrarEdad en el programa y observa la salida «Su edad es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej2.cpp).

**Prueba:** comparación con C++. Entrada: `18`.

<a id="ej2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej2.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej2.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej2-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej2.cs#L6) | Define `mostrarEdad` con los parámetros `int edad`. El cuerpo se ejecuta al invocarla. |
| [8](Ej2.cs#L8) | Imprime `$"Su edad es: {edad}"`. |

<a id="ej2-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](Ej2.cs#L11) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](Ej2.cs#L13) | Fija el punto como separador decimal en la lectura y la impresión. |
| [14](Ej2.cs#L14) | Guarda `0` en `edadUsuario`. |
| [15](Ej2.cs#L15) | Muestra sin cambiar de línea `"Introduzca su edad: "`. |
| [16](Ej2.cs#L16) | Lee el siguiente dato y lo convierte a número para `edadUsuario`. |
| [17](Ej2.cs#L17) | Ejecuta `mostrarEdad(edadUsuario)` con los valores disponibles en este punto. |
| [18](Ej2.cs#L18) | Termina aquí la función y devuelve `0`. |

Líneas [21–31](Ej2.cs#L21): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Ej3.cs](Ej3.cs)

Sigue sumar en el programa y observa la salida «Primer numero».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej3.cpp).

**Prueba:** comparación con C++. Entrada: `4 7`.

<a id="ej3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej3.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej3.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej3-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej3.cs#L6) | Define `sumar` con los parámetros `int a, int b`. El cuerpo se ejecuta al invocarla. |
| [8](Ej3.cs#L8) | Guarda `0` en `resultado`. |
| [9](Ej3.cs#L9) | Guarda `a + b` en `resultado`. |
| [10](Ej3.cs#L10) | Termina aquí la función y devuelve `resultado`. |

<a id="ej3-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](Ej3.cs#L13) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](Ej3.cs#L15) | Fija el punto como separador decimal en la lectura y la impresión. |
| [16](Ej3.cs#L16) | Guarda `0` en `numero1`. |
| [17](Ej3.cs#L17) | Guarda `0` en `numero2`. |
| [18](Ej3.cs#L18) | Guarda `0` en `total`. |
| [19](Ej3.cs#L19) | Muestra sin cambiar de línea `"Primer numero: "`. |
| [20](Ej3.cs#L20) | Lee el siguiente dato y lo convierte a número para `numero1`. |
| [21](Ej3.cs#L21) | Muestra sin cambiar de línea `"Segundo numero: "`. |
| [22](Ej3.cs#L22) | Lee el siguiente dato y lo convierte a número para `numero2`. |
| [23](Ej3.cs#L23) | Guarda `sumar(numero1, numero2)` en `total`. |
| [24](Ej3.cs#L24) | Imprime `$"La suma es: {total}"`. |
| [25](Ej3.cs#L25) | Termina aquí la función y devuelve `0`. |

Líneas [28–38](Ej3.cs#L28): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Ej4.cs](Ej4.cs)

Sigue calcularPromedio en el programa y observa la salida «Introduzca la primera nota».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej4.cpp).

**Prueba:** comparación con C++. Entrada: `60 80 100`.

<a id="ej4-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej4.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej4.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej4-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej4.cs#L6) | Define `calcularPromedio` con los parámetros `double n1, double n2, double n3`. El cuerpo se ejecuta al invocarla. |
| [8](Ej4.cs#L8) | Guarda `0` en `promedio`. |
| [9](Ej4.cs#L9) | Guarda `(n1 + n2 + n3) / 3.0` en `promedio`. |
| [10](Ej4.cs#L10) | Termina aquí la función y devuelve `promedio`. |

<a id="ej4-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](Ej4.cs#L13) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](Ej4.cs#L15) | Fija el punto como separador decimal en la lectura y la impresión. |
| [16](Ej4.cs#L16) | Guarda `0` en `nota1`. |
| [17](Ej4.cs#L17) | Guarda `0` en `nota2`. |
| [18](Ej4.cs#L18) | Guarda `0` en `nota3`. |
| [19](Ej4.cs#L19) | Guarda `0` en `promedioFinal`. |
| [20](Ej4.cs#L20) | Muestra sin cambiar de línea `"Introduzca la primera nota: "`. |
| [21](Ej4.cs#L21) | Lee el siguiente dato y lo convierte a número para `nota1`. |
| [22](Ej4.cs#L22) | Muestra sin cambiar de línea `"Introduzca la segunda nota: "`. |
| [23](Ej4.cs#L23) | Lee el siguiente dato y lo convierte a número para `nota2`. |
| [24](Ej4.cs#L24) | Muestra sin cambiar de línea `"Introduzca la tercera nota: "`. |
| [25](Ej4.cs#L25) | Lee el siguiente dato y lo convierte a número para `nota3`. |
| [26](Ej4.cs#L26) | Guarda `calcularPromedio(nota1, nota2, nota3)` en `promedioFinal`. |
| [27](Ej4.cs#L27) | Imprime `$"Promedio final: {promedioFinal:F2}"`. |
| [28](Ej4.cs#L28) | Termina aquí la función y devuelve `0`. |

Líneas [31–41](Ej4.cs#L31): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Ej5.cs](Ej5.cs)

Sigue notaValida en el programa y observa la salida «Introduzca una nota de 0 a 100».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej5.cpp).

**Prueba:** comparación con C++. Entrada: `-1 90`.

<a id="ej5-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej5.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej5.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej5-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej5.cs#L6) | Define `notaValida` con los parámetros `double nota`. El cuerpo se ejecuta al invocarla. |
| [8](Ej5.cs#L8) | Toma esta rama si `(nota >= 0) && (nota <= 100)` se cumple. |
| [10](Ej5.cs#L10) | Termina aquí la función y devuelve `true`. |
| [12](Ej5.cs#L12) | Termina aquí la función y devuelve `false`. |

<a id="ej5-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](Ej5.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](Ej5.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](Ej5.cs#L18) | Guarda `0` en `nota`. |
| [19](Ej5.cs#L19) | Muestra sin cambiar de línea `"Introduzca una nota de 0 a 100: "`. |
| [20](Ej5.cs#L20) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [21](Ej5.cs#L21) | Repite el bloque mientras `!(notaValida(nota))` se cumple. |
| [23](Ej5.cs#L23) | Muestra sin cambiar de línea `"Nota invalida. Intente otra vez: "`. |
| [24](Ej5.cs#L24) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [26](Ej5.cs#L26) | Imprime `"La nota introducida es valida."`. |
| [27](Ej5.cs#L27) | Termina aquí la función y devuelve `0`. |

Líneas [30–40](Ej5.cs#L30): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Ej6.cs](Ej6.cs)

Sigue mostrarTabla en el programa y observa la salida «Introduzca un numero».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej6.cpp).

**Prueba:** comparación con C++. Entrada: `7`.

<a id="ej6-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej6.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej6.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej6-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej6.cs#L6) | Define `mostrarTabla` con los parámetros `int numero`. El cuerpo se ejecuta al invocarla. |
| [8](Ej6.cs#L8) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i <= 12; i++`. |
| [10](Ej6.cs#L10) | Imprime `$"{numero} x {i} = {numero * i}"`. |

<a id="ej6-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](Ej6.cs#L14) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](Ej6.cs#L16) | Fija el punto como separador decimal en la lectura y la impresión. |
| [17](Ej6.cs#L17) | Guarda `0` en `numero`. |
| [18](Ej6.cs#L18) | Muestra sin cambiar de línea `"Introduzca un numero: "`. |
| [19](Ej6.cs#L19) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [20](Ej6.cs#L20) | Ejecuta `mostrarTabla(numero)` con los valores disponibles en este punto. |
| [21](Ej6.cs#L21) | Termina aquí la función y devuelve `0`. |

Líneas [24–34](Ej6.cs#L24): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Ej7.cs](Ej7.cs)

Sigue calcularPromedio en el programa y observa la salida «Introduzca la nota».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej7.cpp).

**Prueba:** comparación con C++. Entrada: `75 80 95 60 70 85`.

Líneas [1–7](Ej7.cs#L1): `// Sigue calcularPromedio en el programa y observa la salida «Introduzca la nota».`. Las instrucciones se repiten en [Tarea2.cs, desde la línea 1](../../../Tarea4.0/Tarea2.cs#L1); [leer la explicación línea por línea](../../../Tarea4.0/EXPLICACIONES.md#tarea2-l1).

<a id="ej7-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](Ej7.cs#L8) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](Ej7.cs#L10) | Fija el punto como separador decimal en la lectura y la impresión. |
| [11](Ej7.cs#L11) | Guarda `Enumerable.Repeat((double)(0), 5).ToList()` en `notas`. |
| [12](Ej7.cs#L12) | Guarda `0` en `promedio`. |
| [13](Ej7.cs#L13) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < notas.Count; i++`. |
| [15](Ej7.cs#L15) | Muestra sin cambiar de línea `$"Introduzca la nota {i + 1}: "`. |
| [16](Ej7.cs#L16) | Lee el siguiente dato y lo convierte a número para `notas[i]`. |
| [18](Ej7.cs#L18) | Guarda `calcularPromedio(notas)` en `promedio`. |
| [19](Ej7.cs#L19) | Imprime `$"El promedio es: {promedio:g6}"`. |
| [20](Ej7.cs#L20) | Termina aquí la función y devuelve `0`. |

<a id="ej7-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](Ej7.cs#L23) | Define `calcularPromedio` con los parámetros `List<double> notas`. El cuerpo se ejecuta al invocarla. |
| [25](Ej7.cs#L25) | Guarda `0` en `suma`. |
| [26](Ej7.cs#L26) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < notas.Count; i++`. |
| [28](Ej7.cs#L28) | Añade al valor anterior de `suma` la expresión `notas[i]`. |
| [30](Ej7.cs#L30) | Termina aquí la función y devuelve `suma / notas.Count`. |

Líneas [33–43](Ej7.cs#L33): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Ej8.cs](Ej8.cs)

Sigue mostrarEstudiante en el programa y observa la salida «Nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej8.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz ↵ 18 ↵ 75`.

<a id="ej8-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej8.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej8.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](Ej8.cs#L6) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](Ej8.cs#L8) | Guarda `""` en `nombre`. |
| [9](Ej8.cs#L9) | Guarda `0` en `edad`. |
| [10](Ej8.cs#L10) | Guarda `0` en `nota`. |

<a id="ej8-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](Ej8.cs#L13) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](Ej8.cs#L15) | Fija el punto como separador decimal en la lectura y la impresión. |
| [16](Ej8.cs#L16) | Guarda `new()` en `estudiante1`. |
| [17](Ej8.cs#L17) | Muestra sin cambiar de línea `"Nombre: "`. |
| [18](Ej8.cs#L18) | Lee una línea completa para `estudiante1.nombre`. |
| [19](Ej8.cs#L19) | Muestra sin cambiar de línea `"Edad: "`. |
| [20](Ej8.cs#L20) | Lee el siguiente dato y lo convierte a número para `estudiante1.edad`. |
| [21](Ej8.cs#L21) | Muestra sin cambiar de línea `"Nota: "`. |
| [22](Ej8.cs#L22) | Lee el siguiente dato y lo convierte a número para `estudiante1.nota`. |
| [23](Ej8.cs#L23) | Ejecuta `mostrarEstudiante(estudiante1)` con los valores disponibles en este punto. |
| [24](Ej8.cs#L24) | Termina aquí la función y devuelve `0`. |

<a id="ej8-l27"></a>

| Línea | Qué hace |
|---:|---|
| [27](Ej8.cs#L27) | Define `mostrarEstudiante` con los parámetros `Estudiante alumno`. El cuerpo se ejecuta al invocarla. |
| [29](Ej8.cs#L29) | Imprime `"\nDATOS DEL ESTUDIANTE"`. |
| [30](Ej8.cs#L30) | Imprime `$"Nombre: {alumno.nombre}"`. |
| [31](Ej8.cs#L31) | Imprime `$"Edad: {alumno.edad}"`. |
| [32](Ej8.cs#L32) | Imprime `$"Nota: {alumno.nota:g6}"`. |

Líneas [35–45](Ej8.cs#L35): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Ej9.cs](Ej9.cs)

Sigue cambiarPorValor, cambiarPorReferencia en el programa y observa la salida «Edad inicial».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej9.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ej9-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej9.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej9.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej9-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej9.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Ej9.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Ej9.cs#L9) | Guarda `20` en `edad`. |
| [10](Ej9.cs#L10) | Imprime `$"Edad inicial: {edad}"`. |
| [11](Ej9.cs#L11) | Ejecuta `cambiarPorValor(edad)` con los valores disponibles en este punto. |
| [12](Ej9.cs#L12) | Imprime `$"Despues de pasar por valor: {edad}"`. |
| [13](Ej9.cs#L13) | Ejecuta `cambiarPorReferencia(ref edad)` con los valores disponibles en este punto. |
| [14](Ej9.cs#L14) | Imprime `$"Despues de pasar por referencia: {edad}"`. |
| [15](Ej9.cs#L15) | Termina aquí la función y devuelve `0`. |

<a id="ej9-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](Ej9.cs#L18) | Define `cambiarPorValor` con los parámetros `int numero`. El cuerpo se ejecuta al invocarla. |
| [20](Ej9.cs#L20) | Guarda `30` en `numero`. |

<a id="ej9-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](Ej9.cs#L23) | Define `cambiarPorReferencia` con los parámetros `ref int numero`. El cuerpo se ejecuta al invocarla. |
| [25](Ej9.cs#L25) | Guarda `40` en `numero`. |
