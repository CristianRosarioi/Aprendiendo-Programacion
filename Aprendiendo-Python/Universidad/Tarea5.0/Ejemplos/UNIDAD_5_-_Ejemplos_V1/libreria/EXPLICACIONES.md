# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [main.py](main.py)

Sigue los datos desde el mensaje «El mayor es» hasta «El menor es».
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/libreria/main.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="main-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](main.py#L2) | Carga `from mayor import mayor` para usar sus funciones o tipos en este archivo. |
| [3](main.py#L3) | Carga `from menor import menor` para usar sus funciones o tipos en este archivo. |

<a id="main-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](main.py#L5) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](main.py#L6) | Guarda `5` en `SIZE`. |
| [7](main.py#L7) | Guarda `[25, 36, 8, 99, 45]` en `arr`. |
| [8](main.py#L8) | Imprime `f"El mayor es: {mayor(arr, SIZE)}"`. |
| [9](main.py#L9) | Imprime `f"El menor es: {menor(arr, SIZE)}"`. |
| [10](main.py#L10) | Termina aquí la función y devuelve `0`. |

<a id="main-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](main.py#L12) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [13](main.py#L13) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [mayor.py](mayor.py)

Sigue mayor en el programa.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/libreria/mayor.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="mayor-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](mayor.py#L2) | Define `mayor` con los parámetros `arreglo, cantidad`. El cuerpo se ejecuta al invocarla. |
| [3](mayor.py#L3) | Guarda `arreglo[0]` en `mayor`. |
| [4](mayor.py#L4) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [5](mayor.py#L5) | Toma esta rama si `arreglo[i] > mayor` se cumple. |
| [6](mayor.py#L6) | Guarda `arreglo[i]` en `mayor`. |
| [7](mayor.py#L7) | Termina aquí la función y devuelve `mayor`. |

## [menor.py](menor.py)

Sigue menor en el programa.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Ejemplos/UNIDAD_5_-_Ejemplos_V1/libreria/menor.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="menor-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](menor.py#L2) | Define `menor` con los parámetros `arreglo, cantidad`. El cuerpo se ejecuta al invocarla. |
| [3](menor.py#L3) | Guarda `arreglo[0]` en `menor`. |
| [4](menor.py#L4) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [5](menor.py#L5) | Toma esta rama si `arreglo[i] < menor` se cumple. |
| [6](menor.py#L6) | Guarda `arreglo[i]` en `menor`. |
| [7](menor.py#L7) | Termina aquí la función y devuelve `menor`. |
