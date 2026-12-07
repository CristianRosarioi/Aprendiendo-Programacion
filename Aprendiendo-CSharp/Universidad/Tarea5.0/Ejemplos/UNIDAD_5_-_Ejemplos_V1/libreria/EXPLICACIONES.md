# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [main.cs](main.cs)

Sigue los datos desde el mensaje «El mayor es» hasta «El menor es».
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/libreria/main.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="main-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](main.cs#L2) | Habilita los tipos de `System`. |
| [4](main.cs#L4) | Completa la definición con `partial class Programa`. |

<a id="main-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](main.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](main.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](main.cs#L9) | Guarda `5` en `SIZE`. |
| [10](main.cs#L10) | Guarda `{ 25, 36, 8, 99, 45 }` en `arr`. |
| [11](main.cs#L11) | Imprime `$"El mayor es: {mayor(arr, SIZE)}"`. |
| [12](main.cs#L12) | Imprime `$"El menor es: {menor(arr, SIZE)}"`. |
| [13](main.cs#L13) | Termina aquí la función y devuelve `0`. |

## [mayor.cs](mayor.cs)

Sigue mayor en el programa.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/libreria/mayor.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="mayor-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](mayor.cs#L2) | Habilita los tipos de `System`. |
| [4](mayor.cs#L4) | Completa la definición con `partial class Programa`. |

Líneas [6–18](mayor.cs#L6): `static int mayor(int[] arreglo, int cantidad)`. Las instrucciones se repiten en [u5ej20.cs, desde la línea 15](../u5ej20.cs#L15); [leer la explicación línea por línea](../EXPLICACIONES.md#u5ej20-l15).

## [menor.cs](menor.cs)

Sigue menor en el programa.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/libreria/menor.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="menor-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](menor.cs#L2) | Habilita los tipos de `System`. |
| [4](menor.cs#L4) | Completa la definición con `partial class Programa`. |

<a id="menor-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](menor.cs#L6) | Define `menor` con los parámetros `int[] arreglo, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [8](menor.cs#L8) | Guarda `arreglo[0]` en `menor`. |
| [9](menor.cs#L9) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [11](menor.cs#L11) | Toma esta rama si `arreglo[i] < menor` se cumple. |
| [13](menor.cs#L13) | Guarda `arreglo[i]` en `menor`. |
| [16](menor.cs#L16) | Termina aquí la función y devuelve `menor`. |
