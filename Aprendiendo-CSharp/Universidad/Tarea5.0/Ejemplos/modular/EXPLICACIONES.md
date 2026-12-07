# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [entrada.cs](entrada.cs)

Elementos compartidos por los módulos de este ejercicio.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/modular/princi.cpp).

**Prueba:** comparación con C++. Entrada: `4`.

<a id="entrada-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](entrada.cs#L2) | Habilita los tipos de `System`. |
| [4](entrada.cs#L4) | Completa la definición con `partial class Programa`. |

Líneas [6–15](entrada.cs#L6): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [mod1.cs](mod1.cs)

Práctica mod1: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/modular/mod1.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="mod1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](mod1.cs#L2) | Habilita los tipos de `System`. |
| [4](mod1.cs#L4) | Completa la definición con `partial class Programa`. |

<a id="mod1-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](mod1.cs#L6) | Define `factorial` con los parámetros `int n`. El cuerpo se ejecuta al invocarla. |
| [9](mod1.cs#L9) | Guarda `1` en `prod`. |
| [10](mod1.cs#L10) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i <= n; i++`. |
| [12](mod1.cs#L12) | Guarda `prod * i` en `prod`. |
| [14](mod1.cs#L14) | Termina aquí la función y devuelve `prod`. |

## [mod2.cs](mod2.cs)

Sigue f2 en el programa y observa la salida «Entre un numero entero positivo [0, 16]».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/modular/mod2.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="mod2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](mod2.cs#L2) | Habilita los tipos de `System`. |
| [4](mod2.cs#L4) | Completa la definición con `partial class Programa`. |

<a id="mod2-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](mod2.cs#L6) | Define `f2` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](mod2.cs#L8) | Guarda `0` en `x`. |
| [9](mod2.cs#L9) | Muestra sin cambiar de línea `"\n\nEntre un numero entero positivo [0, 16]: "`. |
| [10](mod2.cs#L10) | Lee el siguiente dato y lo convierte a número para `x`. |
| [11](mod2.cs#L11) | Imprime `$"\n\nEl factorial de x = {x}  es {factorial(x)}"`. |

## [mod3.cs](mod3.cs)

Sigue uso en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/modular/mod3.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="mod3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](mod3.cs#L2) | Habilita los tipos de `System`. |
| [4](mod3.cs#L4) | Completa la definición con `partial class Programa`. |

<a id="mod3-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](mod3.cs#L6) | Define `uso` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](mod3.cs#L8) | Ejecuta `f2()` con los valores disponibles en este punto. |

## [princi.cs](princi.cs)

Práctica princi: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/modular/princi.cpp).

**Prueba:** comparación con C++. Entrada: `4`.

<a id="princi-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](princi.cs#L2) | Habilita los tipos de `System`. |
| [4](princi.cs#L4) | Completa la definición con `partial class Programa`. |

<a id="princi-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](princi.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](princi.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](princi.cs#L9) | Ejecuta `uso()` con los valores disponibles en este punto. |
| [10](princi.cs#L10) | Termina aquí la función y devuelve `0`. |
