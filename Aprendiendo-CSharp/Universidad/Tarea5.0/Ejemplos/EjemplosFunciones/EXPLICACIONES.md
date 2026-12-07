# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [func8.cs](func8.cs)

Comparar dos salidas consecutivas en el programa principal.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosFunciones.txt).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="func8-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](func8.cs#L2) | Habilita los tipos de `System`. |
| [4](func8.cs#L4) | Toma esta rama si `!Console.IsOutputRedirected) Console.Clear(` se cumple. |
| [5](func8.cs#L5) | Muestra sin cambiar de línea `"\n\n=> Haiti se le empeorara la situacion\n\n"`. |
| [6](func8.cs#L6) | Muestra sin cambiar de línea `"\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n"`. |

## [func8a.cs](func8a.cs)

Separar presentación y mensajes en funciones sin retorno.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosFunciones.txt).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="func8a-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](func8a.cs#L2) | Habilita los tipos de `System`. |
| [4](func8a.cs#L4) | Define `F1` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](func8a.cs#L6) | Toma esta rama si `!Console.IsOutputRedirected) Console.Clear(` se cumple. |
| [9](func8a.cs#L9) | Define `F2` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [11](func8a.cs#L11) | Muestra sin cambiar de línea `"\n\n=> Haiti se le empeorara la situacion\n\n"`. |
| [14](func8a.cs#L14) | Define `F3` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](func8a.cs#L16) | Muestra sin cambiar de línea `"\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n"`. |
| [19](func8a.cs#L19) | Define `Uso` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [21](func8a.cs#L21) | Ejecuta `F1()` con los valores disponibles en este punto. |
| [22](func8a.cs#L22) | Ejecuta `F2()` con los valores disponibles en este punto. |
| [23](func8a.cs#L23) | Ejecuta `F3()` con los valores disponibles en este punto. |
| [26](func8a.cs#L26) | Ejecuta `Uso()` con los valores disponibles en este punto. |

## [func8b.cs](func8b.cs)

Invocar las mismas funciones aunque sus definiciones estén en otro orden.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosFunciones.txt).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="func8b-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](func8b.cs#L2) | Habilita los tipos de `System`. |
| [4](func8b.cs#L4) | Ejecuta `Uso()` con los valores disponibles en este punto. |
| [6](func8b.cs#L6) | Define `Uso` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](func8b.cs#L8) | Ejecuta `F1()` con los valores disponibles en este punto. |
| [9](func8b.cs#L9) | Ejecuta `F2()` con los valores disponibles en este punto. |
| [10](func8b.cs#L10) | Ejecuta `F3()` con los valores disponibles en este punto. |
| [13](func8b.cs#L13) | Define `F1` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](func8b.cs#L15) | Toma esta rama si `!Console.IsOutputRedirected) Console.Clear(` se cumple. |
| [18](func8b.cs#L18) | Define `F2` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [20](func8b.cs#L20) | Muestra sin cambiar de línea `"\n\n=> Haiti se le empeorara la situacion\n\n"`. |
| [23](func8b.cs#L23) | Define `F3` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [25](func8b.cs#L25) | Muestra sin cambiar de línea `"\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n"`. |

## [func8c.cs](func8c.cs)

Distinguir devolver el texto de mostrarlo.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosFunciones.txt).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="func8c-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](func8c.cs#L2) | Habilita los tipos de `System`. |
| [4](func8c.cs#L4) | Define `F1` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](func8c.cs#L6) | Toma esta rama si `!Console.IsOutputRedirected) Console.Clear(` se cumple. |
| [9](func8c.cs#L9) | Al llamar a `F2`, evalúa `"\n\n=> Haiti se le empeorara la situacion\n\n"`. |
| [11](func8c.cs#L11) | Al llamar a `F3`, evalúa `"\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n"`. |
| [13](func8c.cs#L13) | Define `Uso` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](func8c.cs#L15) | Ejecuta `F1()` con los valores disponibles en este punto. |
| [16](func8c.cs#L16) | Muestra sin cambiar de línea `F2()`. |
| [17](func8c.cs#L17) | Muestra sin cambiar de línea `F3()`. |
| [20](func8c.cs#L20) | Ejecuta `Uso()` con los valores disponibles en este punto. |

## [func8d.cs](func8d.cs)

Pasar cadenas como argumentos y recibir el resultado.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosFunciones.txt).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="func8d-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](func8d.cs#L2) | Habilita los tipos de `System`. |
| [4](func8d.cs#L4) | Define `F1` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](func8d.cs#L6) | Toma esta rama si `!Console.IsOutputRedirected) Console.Clear(` se cumple. |
| [9](func8d.cs#L9) | Al llamar a `F2`, evalúa `texto`. |
| [11](func8d.cs#L11) | Al llamar a `F3`, evalúa `texto`. |
| [13](func8d.cs#L13) | Define `Uso` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](func8d.cs#L15) | Guarda `"\n\n=> Haiti se le empeorara la situacion\n\n"` en `primero`. |
| [16](func8d.cs#L16) | Guarda `"\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n"` en `segundo`. |
| [17](func8d.cs#L17) | Ejecuta `F1()` con los valores disponibles en este punto. |
| [18](func8d.cs#L18) | Muestra sin cambiar de línea `F2(primero)`. |
| [19](func8d.cs#L19) | Muestra sin cambiar de línea `F3(segundo)`. |
| [22](func8d.cs#L22) | Ejecuta `Uso()` con los valores disponibles en este punto. |

## [func8e.cs](func8e.cs)

Comparar las cadenas antes y después del cambio realizado por las funciones.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/EjemplosFunciones.txt).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="func8e-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](func8e.cs#L2) | Habilita los tipos de `System`. |
| [4](func8e.cs#L4) | Define `F1` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](func8e.cs#L6) | Toma esta rama si `!Console.IsOutputRedirected) Console.Clear(` se cumple. |
| [9](func8e.cs#L9) | Define `F2` con los parámetros `ref string texto`. El cuerpo se ejecuta al invocarla. |
| [11](func8e.cs#L11) | Añade al valor anterior de `texto` la expresión `"  me se ocurre"`. |
| [14](func8e.cs#L14) | Define `F3` con los parámetros `ref string texto`. El cuerpo se ejecuta al invocarla. |
| [16](func8e.cs#L16) | Añade al valor anterior de `texto` la expresión `" Jonas se quedo igual, 50%\n\n"`. |
| [19](func8e.cs#L19) | Define `Uso` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [21](func8e.cs#L21) | Guarda `"\n\n=> Haiti se le empeorara la situacion\n\n"` en `primero`. |
| [22](func8e.cs#L22) | Guarda `"\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n"` en `segundo`. |
| [23](func8e.cs#L23) | Ejecuta `F1()` con los valores disponibles en este punto. |
| [24](func8e.cs#L24) | Muestra sin cambiar de línea `primero`. |
| [25](func8e.cs#L25) | Muestra sin cambiar de línea `segundo`. |
| [26](func8e.cs#L26) | Ejecuta `F2(ref primero)` con los valores disponibles en este punto. |
| [27](func8e.cs#L27) | Ejecuta `F3(ref segundo)` con los valores disponibles en este punto. |
| [28](func8e.cs#L28) | Muestra sin cambiar de línea `primero`. |
| [29](func8e.cs#L29) | Muestra sin cambiar de línea `segundo`. |
| [32](func8e.cs#L32) | Ejecuta `Uso()` con los valores disponibles en este punto. |
