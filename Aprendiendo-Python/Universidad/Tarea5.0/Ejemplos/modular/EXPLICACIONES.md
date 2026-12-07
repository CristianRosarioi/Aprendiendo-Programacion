# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [entrada.py](entrada.py)

Elementos compartidos por los módulos de este ejercicio.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/modular/princi.cpp).

**Prueba:** comparación con C++. Entrada: `4`.

<a id="entrada-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](entrada.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="entrada-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](entrada.py#L4) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](entrada.py#L5) | Termina aquí la función y devuelve `next(palabras)`. |
| [7](entrada.py#L7) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

## [mod1.py](mod1.py)

Práctica mod1: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/modular/mod1.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="mod1-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](mod1.py#L2) | Define `factorial` con los parámetros `n`. El cuerpo se ejecuta al invocarla. |
| [4](mod1.py#L4) | Guarda `1` en `prod`. |
| [5](mod1.py#L5) | Recorre `i in range(1, n + 1)`; el límite final de `range` queda fuera del recorrido. |
| [6](mod1.py#L6) | Guarda `prod * i` en `prod`. |
| [7](mod1.py#L7) | Termina aquí la función y devuelve `prod`. |

## [mod2.py](mod2.py)

Sigue f2 en el programa y observa la salida «Entre un numero entero positivo [0, 16]».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/modular/mod2.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="mod2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](mod2.py#L2) | Carga `from entrada import leer_palabra` para usar sus funciones o tipos en este archivo. |
| [3](mod2.py#L3) | Carga `from mod1 import factorial` para usar sus funciones o tipos en este archivo. |

<a id="mod2-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](mod2.py#L5) | Define `f2` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](mod2.py#L6) | Guarda `0` en `x`. |
| [7](mod2.py#L7) | Muestra sin cambiar de línea `"\n\nEntre un numero entero positivo [0, 16]: "`. |
| [8](mod2.py#L8) | Lee el siguiente dato y lo convierte a número para `x`. |
| [9](mod2.py#L9) | Imprime `f"\n\nEl factorial de x = {x}  es {factorial(x)}"`. |

## [mod3.py](mod3.py)

Sigue uso en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/modular/mod3.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="mod3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](mod3.py#L2) | Carga `from mod2 import f2` para usar sus funciones o tipos en este archivo. |

<a id="mod3-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](mod3.py#L4) | Define `uso` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](mod3.py#L5) | Ejecuta `f2()` con los valores disponibles en este punto. |

## [princi.py](princi.py)

Práctica princi: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/modular/princi.cpp).

**Prueba:** comparación con C++. Entrada: `4`.

<a id="princi-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](princi.py#L2) | Carga `from mod3 import uso` para usar sus funciones o tipos en este archivo. |

<a id="princi-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](princi.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](princi.py#L5) | Ejecuta `uso()` con los valores disponibles en este punto. |
| [6](princi.py#L6) | Termina aquí la función y devuelve `0`. |

<a id="princi-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](princi.py#L8) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [9](princi.py#L9) | Ejecuta el programa principal y entrega su código de salida al sistema. |
