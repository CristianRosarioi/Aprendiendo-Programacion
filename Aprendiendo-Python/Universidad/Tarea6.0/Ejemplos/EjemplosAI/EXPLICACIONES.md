# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Ej1.py](Ej1.py)

Sigue los datos desde el mensaje «Valor de numero» hasta «Direccion de numero». Las ubicaciones se muestran como etiquetas de variable e índice.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej1.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ej1-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej1.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](Ej1.py#L3) | Guarda `[25]` en `numero`. |
| [4](Ej1.py#L4) | Imprime `f"Valor de numero: {numero[0]}"`. |
| [5](Ej1.py#L5) | Imprime `f"Direccion de numero: numero[{0}]"`. |
| [6](Ej1.py#L6) | Termina aquí la función y devuelve `0`. |

<a id="ej1-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](Ej1.py#L8) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [9](Ej1.py#L9) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej10.py](Ej10.py)

Sigue los datos desde el mensaje «Nombre» hasta «Estado: Reprobado».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej10.cpp).

**Prueba:** comparación con C++. Entrada: `Ana 18 75`.

<a id="ej10-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej10.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](Ej10.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](Ej10.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="ej10-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej10.py#L6) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](Ej10.py#L7) | Guarda `""` en `str`. |
| [8](Ej10.py#L8) | Guarda `0` en `int`. |
| [9](Ej10.py#L9) | Guarda `0.0` en `float`. |

<a id="ej10-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](Ej10.py#L11) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [12](Ej10.py#L12) | Guarda `[Estudiante()]` en `alumno`. |
| [14](Ej10.py#L14) | Guarda `alumno` en `ptr`. |
| [16](Ej10.py#L16) | Muestra sin cambiar de línea `"Nombre: "`. |
| [17](Ej10.py#L17) | Lee el siguiente dato para `ptr[0].nombre`. |
| [18](Ej10.py#L18) | Muestra sin cambiar de línea `"Edad: "`. |
| [19](Ej10.py#L19) | Lee el siguiente dato y lo convierte a número para `ptr[0].edad`. |
| [20](Ej10.py#L20) | Muestra sin cambiar de línea `"Nota: "`. |
| [21](Ej10.py#L21) | Lee el siguiente dato y lo convierte a número para `ptr[0].nota`. |
| [23](Ej10.py#L23) | Imprime `"\nDATOS DEL ESTUDIANTE"`. |
| [24](Ej10.py#L24) | Imprime `f"Nombre: {ptr[0].nombre}"`. |
| [25](Ej10.py#L25) | Imprime `f"Edad: {ptr[0].edad}"`. |
| [26](Ej10.py#L26) | Imprime `f"Nota: {ptr[0].nota:.6g}"`. |
| [28](Ej10.py#L28) | Toma esta rama si `ptr[0].nota >= 70` se cumple. |
| [29](Ej10.py#L29) | Imprime `"Estado: Aprobado"`. |
| [30](Ej10.py#L30) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [31](Ej10.py#L31) | Imprime `"Estado: Reprobado"`. |
| [32](Ej10.py#L32) | Termina aquí la función y devuelve `0`. |

<a id="ej10-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](Ej10.py#L34) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [35](Ej10.py#L35) | Termina aquí la función y devuelve `next(palabras)`. |
| [37](Ej10.py#L37) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej10-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](Ej10.py#L39) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [40](Ej10.py#L40) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej2.py](Ej2.py)

Sigue los datos desde el mensaje «Direccion de edad» hasta «Valor apuntado por ptr». Las ubicaciones se muestran como etiquetas de variable e índice.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej2.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ej2-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej2.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](Ej2.py#L3) | Guarda `[20]` en `edad`. |
| [4](Ej2.py#L4) | Guarda `edad` en `ptr`. |
| [5](Ej2.py#L5) | Imprime `f"Edad: {edad[0]}"`. |
| [6](Ej2.py#L6) | Imprime `f"Direccion de edad: edad[{0}]"`. |
| [7](Ej2.py#L7) | Imprime `f"Contenido de ptr: edad[{0}]"`. |
| [8](Ej2.py#L8) | Imprime `f"Valor apuntado por ptr: {ptr[0]}"`. |
| [9](Ej2.py#L9) | Termina aquí la función y devuelve `0`. |

<a id="ej2-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](Ej2.py#L11) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [12](Ej2.py#L12) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej3.py](Ej3.py)

Sigue los datos desde el mensaje «Valor original» hasta «Valor final».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej3.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="ej3-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej3.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](Ej3.py#L3) | Guarda `[10]` en `numero`. |
| [4](Ej3.py#L4) | Guarda `numero` en `ptr`. |
| [5](Ej3.py#L5) | Imprime `f"Valor original: {numero[0]}"`. |
| [6](Ej3.py#L6) | Guarda `50` en `ptr[0]`. |
| [7](Ej3.py#L7) | Imprime `f"Nuevo valor: {numero[0]}"`. |
| [8](Ej3.py#L8) | Añade al valor anterior de `ptr[0]` la expresión `10`. |
| [9](Ej3.py#L9) | Imprime `f"Valor final: {numero[0]}"`. |
| [10](Ej3.py#L10) | Termina aquí la función y devuelve `0`. |

<a id="ej3-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](Ej3.py#L12) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [13](Ej3.py#L13) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej4.py](Ej4.py)

Sigue los datos desde el mensaje «NUMEROS DEL ARREGLO».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej4.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="ej4-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej4.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](Ej4.py#L3) | Guarda `[10, 20, 30, 40, 50]` en `numeros`. |
| [4](Ej4.py#L4) | Guarda `numeros` en `ptr`. |
| [5](Ej4.py#L5) | Imprime `"NUMEROS DEL ARREGLO"`. |
| [6](Ej4.py#L6) | Recorre `i in range(0, 5)`; el límite final de `range` queda fuera del recorrido. |
| [7](Ej4.py#L7) | Imprime `f"{ptr[i]}"`. |
| [8](Ej4.py#L8) | Termina aquí la función y devuelve `0`. |

<a id="ej4-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](Ej4.py#L10) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [11](Ej4.py#L11) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej5.py](Ej5.py)

Sigue los datos desde el mensaje «Primer valor» hasta «Arreglo completo».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej5.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="ej5-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej5.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](Ej5.py#L3) | Guarda `[10, 20, 30]` en `numeros`. |
| [4](Ej5.py#L4) | Guarda `numeros` en `ptr`. |
| [5](Ej5.py#L5) | Guarda `0` en `indicePtr`. |
| [6](Ej5.py#L6) | Imprime `f"Primer valor: {ptr[indicePtr]}"`. |
| [8](Ej5.py#L8) | Añade al valor anterior de `indicePtr` la expresión `1`. |
| [9](Ej5.py#L9) | Imprime `f"Segundo valor: {ptr[indicePtr]}"`. |
| [11](Ej5.py#L11) | Añade al valor anterior de `ptr[indicePtr]` la expresión `1`. |
| [12](Ej5.py#L12) | Imprime `f"Segundo valor aumentado: {ptr[indicePtr]}"`. |
| [13](Ej5.py#L13) | Imprime `"Arreglo completo: "`. |
| [14](Ej5.py#L14) | Recorre `i in range(0, 3)`; el límite final de `range` queda fuera del recorrido. |
| [15](Ej5.py#L15) | Muestra sin cambiar de línea `f"{numeros[i]} "`. |
| [16](Ej5.py#L16) | Termina la línea de salida. |
| [17](Ej5.py#L17) | Termina aquí la función y devuelve `0`. |

<a id="ej5-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](Ej5.py#L19) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [20](Ej5.py#L20) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej6.py](Ej6.py)

Sigue duplicarNumero en el programa y observa la salida «Introduzca un numero».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej6.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="ej6-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej6.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="ej6-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Ej6.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Ej6.py#L5) | Guarda `[0]` en `valor`. |
| [6](Ej6.py#L6) | Muestra sin cambiar de línea `"Introduzca un numero: "`. |
| [7](Ej6.py#L7) | Lee el siguiente dato y lo convierte a número para `valor[0]`. |
| [8](Ej6.py#L8) | Imprime `f"Antes: {valor[0]}"`. |
| [9](Ej6.py#L9) | Ejecuta `duplicarNumero(valor)` con los valores disponibles en este punto. |
| [10](Ej6.py#L10) | Imprime `f"Despues: {valor[0]}"`. |
| [11](Ej6.py#L11) | Termina aquí la función y devuelve `0`. |

<a id="ej6-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](Ej6.py#L13) | Define `duplicarNumero` con los parámetros `numero`. El cuerpo se ejecuta al invocarla. |
| [14](Ej6.py#L14) | Guarda `numero[0] * 2` en `numero[0]`. |

<a id="ej6-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](Ej6.py#L16) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](Ej6.py#L17) | Termina aquí la función y devuelve `next(palabras)`. |
| [19](Ej6.py#L19) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej6-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](Ej6.py#L21) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [22](Ej6.py#L22) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej7.py](Ej7.py)

Sigue intercambiar en el programa y observa la salida «ANTES DEL INTERCAMBIO».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej7.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="ej7-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej7.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](Ej7.py#L3) | Guarda `[10]` en `numero1`. |
| [4](Ej7.py#L4) | Guarda `[20]` en `numero2`. |
| [5](Ej7.py#L5) | Imprime `"ANTES DEL INTERCAMBIO"`. |
| [6](Ej7.py#L6) | Imprime `f"Numero 1: {numero1[0]}"`. |
| [7](Ej7.py#L7) | Imprime `f"Numero 2: {numero2[0]}"`. |
| [8](Ej7.py#L8) | Ejecuta `intercambiar(numero1, numero2)` con los valores disponibles en este punto. |
| [9](Ej7.py#L9) | Imprime `"\nDESPUES DEL INTERCAMBIO"`. |
| [10](Ej7.py#L10) | Imprime `f"Numero 1: {numero1[0]}"`. |
| [11](Ej7.py#L11) | Imprime `f"Numero 2: {numero2[0]}"`. |
| [12](Ej7.py#L12) | Termina aquí la función y devuelve `0`. |

<a id="ej7-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](Ej7.py#L14) | Define `intercambiar` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [15](Ej7.py#L15) | Guarda `0` en `temporal`. |
| [16](Ej7.py#L16) | Guarda `a[0]` en `temporal`. |
| [17](Ej7.py#L17) | Guarda `b[0]` en `a[0]`. |
| [18](Ej7.py#L18) | Guarda `temporal` en `b[0]`. |

<a id="ej7-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](Ej7.py#L20) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [21](Ej7.py#L21) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej8.py](Ej8.py)

Sigue los datos desde el mensaje «Valor almacenado» hasta «Nuevo valor».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej8.cpp).

**Prueba:** comparación con C++. Entrada: `9`.

<a id="ej8-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej8.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](Ej8.py#L3) | Guarda `[]` en `numero`. |
| [5](Ej8.py#L5) | Guarda `[0] * (1)` en `numero`. |
| [7](Ej8.py#L7) | Guarda `100` en `numero[0]`. |
| [8](Ej8.py#L8) | Imprime `f"Valor almacenado: {numero[0]}"`. |
| [10](Ej8.py#L10) | Guarda `250` en `numero[0]`. |
| [11](Ej8.py#L11) | Imprime `f"Nuevo valor: {numero[0]}"`. |
| [14](Ej8.py#L14) | Guarda `[]` en `numero`. |
| [15](Ej8.py#L15) | Termina aquí la función y devuelve `0`. |

<a id="ej8-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](Ej8.py#L17) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [18](Ej8.py#L18) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej9.py](Ej9.py)

Sigue calcularPromedio en el programa y observa la salida «Cuantos estudiantes desea registrar?».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej9.cpp).

**Prueba:** comparación con C++. Entrada: `3 90 80 70`.

<a id="ej9-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej9.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="ej9-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Ej9.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Ej9.py#L5) | Guarda `0` en `cantidad`. |
| [6](Ej9.py#L6) | Guarda `0.0` en `promedio`. |
| [7](Ej9.py#L7) | Guarda `[]` en `notas`. |
| [8](Ej9.py#L8) | Muestra sin cambiar de línea `"Cuantos estudiantes desea registrar? "`. |
| [9](Ej9.py#L9) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [10](Ej9.py#L10) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [11](Ej9.py#L11) | Muestra sin cambiar de línea `"Cantidad invalida: "`. |
| [12](Ej9.py#L12) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [14](Ej9.py#L14) | Guarda `[0.0] * (cantidad)` en `notas`. |
| [16](Ej9.py#L16) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [17](Ej9.py#L17) | Muestra sin cambiar de línea `f"Introduzca la nota {i + 1}: "`. |
| [18](Ej9.py#L18) | Lee el siguiente dato y lo convierte a número para `notas[i]`. |
| [20](Ej9.py#L20) | Guarda `calcularPromedio(notas, cantidad)` en `promedio`. |
| [21](Ej9.py#L21) | Imprime `f"\nPromedio general: {promedio:.2f}"`. |
| [24](Ej9.py#L24) | Guarda `[]` en `notas`. |
| [25](Ej9.py#L25) | Termina aquí la función y devuelve `0`. |

<a id="ej9-l27"></a>

| Línea | Qué hace |
|---:|---|
| [27](Ej9.py#L27) | Define `calcularPromedio` con los parámetros `notas, cantidad`. El cuerpo se ejecuta al invocarla. |
| [28](Ej9.py#L28) | Guarda `0` en `suma`. |
| [29](Ej9.py#L29) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [30](Ej9.py#L30) | Añade al valor anterior de `suma` la expresión `notas[i]`. |
| [31](Ej9.py#L31) | Termina aquí la función y devuelve `suma / cantidad`. |

<a id="ej9-l33"></a>

| Línea | Qué hace |
|---:|---|
| [33](Ej9.py#L33) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [34](Ej9.py#L34) | Termina aquí la función y devuelve `next(palabras)`. |
| [36](Ej9.py#L36) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej9-l38"></a>

| Línea | Qué hace |
|---:|---|
| [38](Ej9.py#L38) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [39](Ej9.py#L39) | Ejecuta el programa principal y entrega su código de salida al sistema. |
