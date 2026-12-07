# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Ej1.py](Ej1.py)

Sigue saludar en el programa y observa la salida «Bienvenido al programa de C».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej1.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ej1-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej1.py#L2) | Define `saludar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](Ej1.py#L3) | Imprime `"Bienvenido al programa de C++"`. |

<a id="ej1-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](Ej1.py#L5) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](Ej1.py#L6) | Ejecuta `saludar()` con los valores disponibles en este punto. |
| [7](Ej1.py#L7) | Termina aquí la función y devuelve `0`. |

<a id="ej1-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](Ej1.py#L9) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [10](Ej1.py#L10) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej10.py](Ej10.py)

Sigue mostrarMenu, sumar, restar, multiplicar, dividir en el programa y observa la salida «Seleccione una opcio».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej10.cpp).

**Prueba:** comparación con C++. Entrada: `1 7 4 0`.

<a id="ej10-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej10.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="ej10-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Ej10.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Ej10.py#L5) | Guarda `0` en `opcion`. |
| [6](Ej10.py#L6) | Guarda `0.0` en `numero1`. |
| [7](Ej10.py#L7) | Guarda `0.0` en `numero2`. |
| [8](Ej10.py#L8) | Guarda `0.0` en `resultado`. |
| [9](Ej10.py#L9) | Repite el bloque mientras `True` se cumple. |
| [10](Ej10.py#L10) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [11](Ej10.py#L11) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [12](Ej10.py#L12) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [13](Ej10.py#L13) | Repite el bloque mientras `opcion < 0) or (opcion > 4` se cumple. |
| [14](Ej10.py#L14) | Muestra sin cambiar de línea `"Opcion invalida: "`. |
| [15](Ej10.py#L15) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [16](Ej10.py#L16) | Toma esta rama si `opcion != 0` se cumple. |
| [17](Ej10.py#L17) | Muestra sin cambiar de línea `"Introduzca el primer numero: "`. |
| [18](Ej10.py#L18) | Lee el siguiente dato y lo convierte a número para `numero1`. |
| [19](Ej10.py#L19) | Muestra sin cambiar de línea `"Introduzca el segundo numero: "`. |
| [20](Ej10.py#L20) | Lee el siguiente dato y lo convierte a número para `numero2`. |
| [21](Ej10.py#L21) | Toma esta rama si `opcion == 1` se cumple. |
| [22](Ej10.py#L22) | Guarda `sumar(numero1, numero2)` en `resultado`. |
| [23](Ej10.py#L23) | Toma esta rama si `opcion == 2` se cumple. |
| [24](Ej10.py#L24) | Guarda `restar(numero1, numero2)` en `resultado`. |
| [25](Ej10.py#L25) | Toma esta rama si `opcion == 3` se cumple. |
| [26](Ej10.py#L26) | Guarda `multiplicar(numero1, numero2)` en `resultado`. |
| [27](Ej10.py#L27) | Toma esta rama si `opcion == 4` se cumple. |
| [28](Ej10.py#L28) | Repite el bloque mientras `numero2 == 0` se cumple. |
| [29](Ej10.py#L29) | Imprime `"No se puede dividir entre cero."`. |
| [30](Ej10.py#L30) | Muestra sin cambiar de línea `"Introduzca otro divisor: "`. |
| [31](Ej10.py#L31) | Lee el siguiente dato y lo convierte a número para `numero2`. |
| [32](Ej10.py#L32) | Guarda `dividir(numero1, numero2)` en `resultado`. |
| [33](Ej10.py#L33) | Imprime `f"Resultado: {resultado:.6g}"`. |
| [34](Ej10.py#L34) | Toma esta rama si `opcion == 0` se cumple. |
| [35](Ej10.py#L35) | Sale del ciclo o de la alternativa actual. |
| [36](Ej10.py#L36) | Imprime `"Programa finalizado."`. |
| [37](Ej10.py#L37) | Termina aquí la función y devuelve `0`. |

<a id="ej10-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](Ej10.py#L39) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [40](Ej10.py#L40) | Imprime `"\nCALCULADORA"`. |
| [41](Ej10.py#L41) | Imprime `"1. Sumar"`. |
| [42](Ej10.py#L42) | Imprime `"2. Restar"`. |
| [43](Ej10.py#L43) | Imprime `"3. Multiplicar"`. |
| [44](Ej10.py#L44) | Imprime `"4. Dividir"`. |
| [45](Ej10.py#L45) | Imprime `"0. Salir"`. |

<a id="ej10-l47"></a>

| Línea | Qué hace |
|---:|---|
| [47](Ej10.py#L47) | Define `sumar` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [48](Ej10.py#L48) | Termina aquí la función y devuelve `a + b`. |

<a id="ej10-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](Ej10.py#L50) | Define `restar` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [51](Ej10.py#L51) | Termina aquí la función y devuelve `a - b`. |

<a id="ej10-l53"></a>

| Línea | Qué hace |
|---:|---|
| [53](Ej10.py#L53) | Define `multiplicar` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [54](Ej10.py#L54) | Termina aquí la función y devuelve `a * b`. |

<a id="ej10-l56"></a>

| Línea | Qué hace |
|---:|---|
| [56](Ej10.py#L56) | Define `dividir` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [57](Ej10.py#L57) | Termina aquí la función y devuelve `a / b`. |

<a id="ej10-l59"></a>

| Línea | Qué hace |
|---:|---|
| [59](Ej10.py#L59) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [60](Ej10.py#L60) | Termina aquí la función y devuelve `next(palabras)`. |
| [62](Ej10.py#L62) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej10-l64"></a>

| Línea | Qué hace |
|---:|---|
| [64](Ej10.py#L64) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [65](Ej10.py#L65) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej2.py](Ej2.py)

Sigue mostrarEdad en el programa y observa la salida «Su edad es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej2.cpp).

**Prueba:** comparación con C++. Entrada: `18`.

<a id="ej2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej2.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="ej2-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Ej2.py#L4) | Define `mostrarEdad` con los parámetros `edad`. El cuerpo se ejecuta al invocarla. |
| [5](Ej2.py#L5) | Imprime `f"Su edad es: {edad}"`. |

<a id="ej2-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](Ej2.py#L7) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Ej2.py#L8) | Guarda `0` en `edadUsuario`. |
| [9](Ej2.py#L9) | Muestra sin cambiar de línea `"Introduzca su edad: "`. |
| [10](Ej2.py#L10) | Lee el siguiente dato y lo convierte a número para `edadUsuario`. |
| [11](Ej2.py#L11) | Ejecuta `mostrarEdad(edadUsuario)` con los valores disponibles en este punto. |
| [12](Ej2.py#L12) | Termina aquí la función y devuelve `0`. |

<a id="ej2-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](Ej2.py#L14) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](Ej2.py#L15) | Termina aquí la función y devuelve `next(palabras)`. |
| [17](Ej2.py#L17) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej2-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](Ej2.py#L19) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [20](Ej2.py#L20) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej3.py](Ej3.py)

Sigue sumar en el programa y observa la salida «Primer numero».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej3.cpp).

**Prueba:** comparación con C++. Entrada: `4 7`.

<a id="ej3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej3.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="ej3-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Ej3.py#L4) | Define `sumar` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [5](Ej3.py#L5) | Guarda `0` en `resultado`. |
| [6](Ej3.py#L6) | Guarda `a + b` en `resultado`. |
| [7](Ej3.py#L7) | Termina aquí la función y devuelve `resultado`. |

<a id="ej3-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](Ej3.py#L9) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](Ej3.py#L10) | Guarda `0` en `numero1`. |
| [11](Ej3.py#L11) | Guarda `0` en `numero2`. |
| [12](Ej3.py#L12) | Guarda `0` en `total`. |
| [13](Ej3.py#L13) | Muestra sin cambiar de línea `"Primer numero: "`. |
| [14](Ej3.py#L14) | Lee el siguiente dato y lo convierte a número para `numero1`. |
| [15](Ej3.py#L15) | Muestra sin cambiar de línea `"Segundo numero: "`. |
| [16](Ej3.py#L16) | Lee el siguiente dato y lo convierte a número para `numero2`. |
| [17](Ej3.py#L17) | Guarda `sumar(numero1, numero2)` en `total`. |
| [18](Ej3.py#L18) | Imprime `f"La suma es: {total}"`. |
| [19](Ej3.py#L19) | Termina aquí la función y devuelve `0`. |

<a id="ej3-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](Ej3.py#L21) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [22](Ej3.py#L22) | Termina aquí la función y devuelve `next(palabras)`. |
| [24](Ej3.py#L24) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej3-l26"></a>

| Línea | Qué hace |
|---:|---|
| [26](Ej3.py#L26) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [27](Ej3.py#L27) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej4.py](Ej4.py)

Sigue calcularPromedio en el programa y observa la salida «Introduzca la primera nota».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej4.cpp).

**Prueba:** comparación con C++. Entrada: `60 80 100`.

<a id="ej4-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej4.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="ej4-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Ej4.py#L4) | Define `calcularPromedio` con los parámetros `n1, n2, n3`. El cuerpo se ejecuta al invocarla. |
| [5](Ej4.py#L5) | Guarda `0.0` en `promedio`. |
| [6](Ej4.py#L6) | Guarda `(n1 + n2 + n3) / 3.0` en `promedio`. |
| [7](Ej4.py#L7) | Termina aquí la función y devuelve `promedio`. |

<a id="ej4-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](Ej4.py#L9) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](Ej4.py#L10) | Guarda `0.0` en `nota1`. |
| [11](Ej4.py#L11) | Guarda `0.0` en `nota2`. |
| [12](Ej4.py#L12) | Guarda `0.0` en `nota3`. |
| [13](Ej4.py#L13) | Guarda `0.0` en `promedioFinal`. |
| [14](Ej4.py#L14) | Muestra sin cambiar de línea `"Introduzca la primera nota: "`. |
| [15](Ej4.py#L15) | Lee el siguiente dato y lo convierte a número para `nota1`. |
| [16](Ej4.py#L16) | Muestra sin cambiar de línea `"Introduzca la segunda nota: "`. |
| [17](Ej4.py#L17) | Lee el siguiente dato y lo convierte a número para `nota2`. |
| [18](Ej4.py#L18) | Muestra sin cambiar de línea `"Introduzca la tercera nota: "`. |
| [19](Ej4.py#L19) | Lee el siguiente dato y lo convierte a número para `nota3`. |
| [20](Ej4.py#L20) | Guarda `calcularPromedio(nota1, nota2, nota3)` en `promedioFinal`. |
| [21](Ej4.py#L21) | Imprime `f"Promedio final: {promedioFinal:.2f}"`. |
| [22](Ej4.py#L22) | Termina aquí la función y devuelve `0`. |

<a id="ej4-l24"></a>

| Línea | Qué hace |
|---:|---|
| [24](Ej4.py#L24) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [25](Ej4.py#L25) | Termina aquí la función y devuelve `next(palabras)`. |
| [27](Ej4.py#L27) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej4-l29"></a>

| Línea | Qué hace |
|---:|---|
| [29](Ej4.py#L29) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [30](Ej4.py#L30) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej5.py](Ej5.py)

Sigue notaValida en el programa y observa la salida «Introduzca una nota de 0 a 100».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej5.cpp).

**Prueba:** comparación con C++. Entrada: `-1 90`.

<a id="ej5-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej5.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="ej5-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Ej5.py#L4) | Define `notaValida` con los parámetros `nota`. El cuerpo se ejecuta al invocarla. |
| [5](Ej5.py#L5) | Toma esta rama si `nota >= 0) and (nota <= 100` se cumple. |
| [6](Ej5.py#L6) | Termina aquí la función y devuelve `True`. |
| [7](Ej5.py#L7) | Termina aquí la función y devuelve `False`. |

<a id="ej5-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](Ej5.py#L9) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](Ej5.py#L10) | Guarda `0.0` en `nota`. |
| [11](Ej5.py#L11) | Muestra sin cambiar de línea `"Introduzca una nota de 0 a 100: "`. |
| [12](Ej5.py#L12) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [13](Ej5.py#L13) | Repite el bloque mientras `not (notaValida(nota))` se cumple. |
| [14](Ej5.py#L14) | Muestra sin cambiar de línea `"Nota invalida. Intente otra vez: "`. |
| [15](Ej5.py#L15) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [16](Ej5.py#L16) | Imprime `"La nota introducida es valida."`. |
| [17](Ej5.py#L17) | Termina aquí la función y devuelve `0`. |

<a id="ej5-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](Ej5.py#L19) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [20](Ej5.py#L20) | Termina aquí la función y devuelve `next(palabras)`. |
| [22](Ej5.py#L22) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej5-l24"></a>

| Línea | Qué hace |
|---:|---|
| [24](Ej5.py#L24) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [25](Ej5.py#L25) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej6.py](Ej6.py)

Sigue mostrarTabla en el programa y observa la salida «Introduzca un numero».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej6.cpp).

**Prueba:** comparación con C++. Entrada: `7`.

<a id="ej6-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej6.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="ej6-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Ej6.py#L4) | Define `mostrarTabla` con los parámetros `numero`. El cuerpo se ejecuta al invocarla. |
| [5](Ej6.py#L5) | Recorre `i in range(1, 12 + 1)`; el límite final de `range` queda fuera del recorrido. |
| [6](Ej6.py#L6) | Imprime `f"{numero} x {i} = {numero * i}"`. |

<a id="ej6-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](Ej6.py#L8) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](Ej6.py#L9) | Guarda `0` en `numero`. |
| [10](Ej6.py#L10) | Muestra sin cambiar de línea `"Introduzca un numero: "`. |
| [11](Ej6.py#L11) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [12](Ej6.py#L12) | Ejecuta `mostrarTabla(numero)` con los valores disponibles en este punto. |
| [13](Ej6.py#L13) | Termina aquí la función y devuelve `0`. |

<a id="ej6-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](Ej6.py#L15) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](Ej6.py#L16) | Termina aquí la función y devuelve `next(palabras)`. |
| [18](Ej6.py#L18) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej6-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](Ej6.py#L20) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [21](Ej6.py#L21) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej7.py](Ej7.py)

Sigue calcularPromedio en el programa y observa la salida «Introduzca la nota».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej7.cpp).

**Prueba:** comparación con C++. Entrada: `75 80 95 60 70 85`.

<a id="ej7-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej7.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="ej7-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Ej7.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Ej7.py#L5) | Guarda `[0.0] * 5` en `notas`. |
| [6](Ej7.py#L6) | Guarda `0.0` en `promedio`. |
| [7](Ej7.py#L7) | Recorre `i in range(0, len(notas))`; el límite final de `range` queda fuera del recorrido. |
| [8](Ej7.py#L8) | Muestra sin cambiar de línea `f"Introduzca la nota {i + 1}: "`. |
| [9](Ej7.py#L9) | Lee el siguiente dato y lo convierte a número para `notas[i]`. |
| [10](Ej7.py#L10) | Guarda `calcularPromedio(notas)` en `promedio`. |
| [11](Ej7.py#L11) | Imprime `f"El promedio es: {promedio:.6g}"`. |
| [12](Ej7.py#L12) | Termina aquí la función y devuelve `0`. |

<a id="ej7-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](Ej7.py#L14) | Define `calcularPromedio` con los parámetros `notas`. El cuerpo se ejecuta al invocarla. |
| [15](Ej7.py#L15) | Guarda `0` en `suma`. |
| [16](Ej7.py#L16) | Recorre `i in range(0, len(notas))`; el límite final de `range` queda fuera del recorrido. |
| [17](Ej7.py#L17) | Añade al valor anterior de `suma` la expresión `notas[i]`. |
| [18](Ej7.py#L18) | Termina aquí la función y devuelve `suma / len(notas)`. |

<a id="ej7-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](Ej7.py#L20) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [21](Ej7.py#L21) | Termina aquí la función y devuelve `next(palabras)`. |
| [23](Ej7.py#L23) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej7-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](Ej7.py#L25) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [26](Ej7.py#L26) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej8.py](Ej8.py)

Sigue mostrarEstudiante en el programa y observa la salida «Nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej8.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz ↵ 18 ↵ 75`.

<a id="ej8-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej8.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](Ej8.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](Ej8.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="ej8-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej8.py#L6) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](Ej8.py#L7) | Guarda `""` en `str`. |
| [8](Ej8.py#L8) | Guarda `0` en `int`. |
| [9](Ej8.py#L9) | Guarda `0.0` en `float`. |

<a id="ej8-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](Ej8.py#L11) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [12](Ej8.py#L12) | Guarda `Estudiante()` en `estudiante1`. |
| [13](Ej8.py#L13) | Muestra sin cambiar de línea `"Nombre: "`. |
| [14](Ej8.py#L14) | Lee una línea completa para `estudiante1.nombre`. |
| [15](Ej8.py#L15) | Muestra sin cambiar de línea `"Edad: "`. |
| [16](Ej8.py#L16) | Lee el siguiente dato y lo convierte a número para `estudiante1.edad`. |
| [17](Ej8.py#L17) | Muestra sin cambiar de línea `"Nota: "`. |
| [18](Ej8.py#L18) | Lee el siguiente dato y lo convierte a número para `estudiante1.nota`. |
| [19](Ej8.py#L19) | Ejecuta `mostrarEstudiante(estudiante1)` con los valores disponibles en este punto. |
| [20](Ej8.py#L20) | Termina aquí la función y devuelve `0`. |

<a id="ej8-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](Ej8.py#L22) | Define `mostrarEstudiante` con los parámetros `alumno`. El cuerpo se ejecuta al invocarla. |
| [23](Ej8.py#L23) | Imprime `"\nDATOS DEL ESTUDIANTE"`. |
| [24](Ej8.py#L24) | Imprime `f"Nombre: {alumno.nombre}"`. |
| [25](Ej8.py#L25) | Imprime `f"Edad: {alumno.edad}"`. |
| [26](Ej8.py#L26) | Imprime `f"Nota: {alumno.nota:.6g}"`. |
| [29](Ej8.py#L29) | Guarda `""` en `pendiente`. |

Líneas [31–37](Ej8.py#L31): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [38–45](Ej8.py#L38): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [46–55](Ej8.py#L46): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [56–62](Ej8.py#L56): `def leer_linea_consola():`. Las instrucciones se repiten en [vect9.py, desde la línea 135](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/vect9.py#L135); [leer la explicación línea por línea](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/EXPLICACIONES.md#vect9-l135).

<a id="ej8-l63"></a>

| Línea | Qué hace |
|---:|---|
| [63](Ej8.py#L63) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [64](Ej8.py#L64) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej9.py](Ej9.py)

Sigue cambiarPorValor, cambiarPorReferencia en el programa y observa la salida «Edad inicial».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosAI/Ej9.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ej9-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej9.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](Ej9.py#L3) | Guarda `20` en `edad`. |
| [4](Ej9.py#L4) | Imprime `f"Edad inicial: {edad}"`. |
| [5](Ej9.py#L5) | Ejecuta `cambiarPorValor(edad)` con los valores disponibles en este punto. |
| [6](Ej9.py#L6) | Imprime `f"Despues de pasar por valor: {edad}"`. |
| [7](Ej9.py#L7) | Guarda `cambiarPorReferencia(edad)` en `edad`. |
| [8](Ej9.py#L8) | Imprime `f"Despues de pasar por referencia: {edad}"`. |
| [9](Ej9.py#L9) | Termina aquí la función y devuelve `0`. |

<a id="ej9-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](Ej9.py#L11) | Define `cambiarPorValor` con los parámetros `numero`. El cuerpo se ejecuta al invocarla. |
| [12](Ej9.py#L12) | Guarda `30` en `numero`. |

<a id="ej9-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](Ej9.py#L14) | Define `cambiarPorReferencia` con los parámetros `numero`. El cuerpo se ejecuta al invocarla. |
| [15](Ej9.py#L15) | Guarda `40` en `numero`. |
| [16](Ej9.py#L16) | Termina aquí la función y devuelve `numero`. |

<a id="ej9-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](Ej9.py#L18) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [19](Ej9.py#L19) | Ejecuta el programa principal y entrega su código de salida al sistema. |
