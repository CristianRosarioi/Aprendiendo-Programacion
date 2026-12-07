# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [func8.py](func8.py)

Comparar dos salidas consecutivas en el programa principal.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosFunciones.txt).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="func8-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](func8.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [4](func8.py#L4) | Toma esta rama si `sys.stdout.isatty()` se cumple. |
| [5](func8.py#L5) | Muestra sin cambiar de línea `"\033[2J\033[H"`. |
| [6](func8.py#L6) | Muestra sin cambiar de línea `"\n\n=> Haiti se le empeorara la situacion\n\n"`. |
| [7](func8.py#L7) | Muestra sin cambiar de línea `"\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n"`. |

## [func8a.py](func8a.py)

Separar presentación y mensajes en funciones sin retorno.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosFunciones.txt).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="func8a-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](func8a.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="func8a-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](func8a.py#L4) | Define `f1` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](func8a.py#L5) | Toma esta rama si `sys.stdout.isatty()` se cumple. |
| [6](func8a.py#L6) | Muestra sin cambiar de línea `"\033[2J\033[H"`. |

<a id="func8a-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](func8a.py#L9) | Define `f2` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](func8a.py#L10) | Muestra sin cambiar de línea `"\n\n=> Haiti se le empeorara la situacion\n\n"`. |

<a id="func8a-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](func8a.py#L13) | Define `f3` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](func8a.py#L14) | Muestra sin cambiar de línea `"\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n"`. |

<a id="func8a-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](func8a.py#L17) | Define `uso` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](func8a.py#L18) | Ejecuta `f1()` con los valores disponibles en este punto. |
| [19](func8a.py#L19) | Ejecuta `f2()` con los valores disponibles en este punto. |
| [20](func8a.py#L20) | Ejecuta `f3()` con los valores disponibles en este punto. |

<a id="func8a-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](func8a.py#L23) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [24](func8a.py#L24) | Ejecuta `uso()` con los valores disponibles en este punto. |

## [func8b.py](func8b.py)

Invocar las mismas funciones aunque sus definiciones estén en otro orden.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosFunciones.txt).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="func8b-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](func8b.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="func8b-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](func8b.py#L4) | Define `uso` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](func8b.py#L5) | Ejecuta `f1()` con los valores disponibles en este punto. |
| [6](func8b.py#L6) | Ejecuta `f2()` con los valores disponibles en este punto. |
| [7](func8b.py#L7) | Ejecuta `f3()` con los valores disponibles en este punto. |

<a id="func8b-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](func8b.py#L10) | Define `f1` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [11](func8b.py#L11) | Toma esta rama si `sys.stdout.isatty()` se cumple. |
| [12](func8b.py#L12) | Muestra sin cambiar de línea `"\033[2J\033[H"`. |

<a id="func8b-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](func8b.py#L15) | Define `f2` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](func8b.py#L16) | Muestra sin cambiar de línea `"\n\n=> Haiti se le empeorara la situacion\n\n"`. |

<a id="func8b-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](func8b.py#L19) | Define `f3` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [20](func8b.py#L20) | Muestra sin cambiar de línea `"\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n"`. |

<a id="func8b-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](func8b.py#L23) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [24](func8b.py#L24) | Ejecuta `uso()` con los valores disponibles en este punto. |

## [func8c.py](func8c.py)

Distinguir devolver el texto de mostrarlo.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosFunciones.txt).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="func8c-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](func8c.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="func8c-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](func8c.py#L4) | Define `f1` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](func8c.py#L5) | Toma esta rama si `sys.stdout.isatty()` se cumple. |
| [6](func8c.py#L6) | Muestra sin cambiar de línea `"\033[2J\033[H"`. |

<a id="func8c-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](func8c.py#L9) | Define `f2` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](func8c.py#L10) | Termina aquí la función y devuelve `"\n\n=> Haiti se le empeorara la situacion\n\n"`. |

<a id="func8c-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](func8c.py#L13) | Define `f3` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](func8c.py#L14) | Termina aquí la función y devuelve `"\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n"`. |

<a id="func8c-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](func8c.py#L17) | Define `uso` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](func8c.py#L18) | Ejecuta `f1()` con los valores disponibles en este punto. |
| [19](func8c.py#L19) | Muestra sin cambiar de línea `f2()`. |
| [20](func8c.py#L20) | Muestra sin cambiar de línea `f3()`. |

<a id="func8c-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](func8c.py#L23) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [24](func8c.py#L24) | Ejecuta `uso()` con los valores disponibles en este punto. |

## [func8d.py](func8d.py)

Pasar cadenas como argumentos y recibir el resultado.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosFunciones.txt).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="func8d-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](func8d.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="func8d-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](func8d.py#L4) | Define `f1` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](func8d.py#L5) | Toma esta rama si `sys.stdout.isatty()` se cumple. |
| [6](func8d.py#L6) | Muestra sin cambiar de línea `"\033[2J\033[H"`. |

<a id="func8d-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](func8d.py#L9) | Define `f2` con los parámetros `texto`. El cuerpo se ejecuta al invocarla. |
| [10](func8d.py#L10) | Termina aquí la función y devuelve `texto`. |

<a id="func8d-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](func8d.py#L13) | Define `f3` con los parámetros `texto`. El cuerpo se ejecuta al invocarla. |
| [14](func8d.py#L14) | Termina aquí la función y devuelve `texto`. |

<a id="func8d-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](func8d.py#L17) | Define `uso` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](func8d.py#L18) | Guarda `"\n\n=> Haiti se le empeorara la situacion\n\n"` en `primero`. |
| [19](func8d.py#L19) | Guarda `"\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n"` en `segundo`. |
| [20](func8d.py#L20) | Ejecuta `f1()` con los valores disponibles en este punto. |
| [21](func8d.py#L21) | Muestra sin cambiar de línea `f2(primero)`. |
| [22](func8d.py#L22) | Muestra sin cambiar de línea `f3(segundo)`. |

<a id="func8d-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](func8d.py#L25) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [26](func8d.py#L26) | Ejecuta `uso()` con los valores disponibles en este punto. |

## [func8e.py](func8e.py)

Comparar las cadenas antes y después del cambio realizado por las funciones.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosFunciones.txt).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="func8e-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](func8e.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="func8e-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](func8e.py#L4) | Define `f1` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](func8e.py#L5) | Toma esta rama si `sys.stdout.isatty()` se cumple. |
| [6](func8e.py#L6) | Muestra sin cambiar de línea `"\033[2J\033[H"`. |

<a id="func8e-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](func8e.py#L9) | Define `f2` con los parámetros `texto`. El cuerpo se ejecuta al invocarla. |
| [10](func8e.py#L10) | Termina aquí la función y devuelve `texto + "  me se ocurre"`. |

<a id="func8e-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](func8e.py#L13) | Define `f3` con los parámetros `texto`. El cuerpo se ejecuta al invocarla. |
| [14](func8e.py#L14) | Termina aquí la función y devuelve `texto + " Jonas se quedo igual, 50%\n\n"`. |

<a id="func8e-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](func8e.py#L17) | Define `uso` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](func8e.py#L18) | Guarda `"\n\n=> Haiti se le empeorara la situacion\n\n"` en `primero`. |
| [19](func8e.py#L19) | Guarda `"\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n"` en `segundo`. |
| [20](func8e.py#L20) | Ejecuta `f1()` con los valores disponibles en este punto. |
| [21](func8e.py#L21) | Muestra sin cambiar de línea `primero`. |
| [22](func8e.py#L22) | Muestra sin cambiar de línea `segundo`. |
| [24](func8e.py#L24) | Guarda `f2(primero)` en `primero`. |
| [25](func8e.py#L25) | Guarda `f3(segundo)` en `segundo`. |
| [26](func8e.py#L26) | Muestra sin cambiar de línea `primero`. |
| [27](func8e.py#L27) | Muestra sin cambiar de línea `segundo`. |

<a id="func8e-l30"></a>

| Línea | Qué hace |
|---:|---|
| [30](func8e.py#L30) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [31](func8e.py#L31) | Ejecuta `uso()` con los valores disponibles en este punto. |
