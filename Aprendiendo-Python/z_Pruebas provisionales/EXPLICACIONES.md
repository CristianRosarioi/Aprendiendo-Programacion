# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Ej1.py](Ej1.py)

Sigue los datos desde el mensaje «Total de argumentos» hasta «Primer argumento pasado».
[Fuente de referencia](../../Aprendiendo-Cplusplus/z_Pruebas%20provisionales/Ej1.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ej1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej1.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="ej1-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Ej1.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Ej1.py#L5) | Imprime `f"Total de argumentos: {len(sys.argv)}"`. |
| [6](Ej1.py#L6) | Imprime `f"Nombre del programa: {sys.argv[0]}"`. |
| [7](Ej1.py#L7) | Toma esta rama si `len(sys.argv) > 1` se cumple. |
| [8](Ej1.py#L8) | Imprime `f"Primer argumento pasado: {sys.argv[1]}"`. |
| [9](Ej1.py#L9) | Termina aquí la función y devuelve `0`. |

<a id="ej1-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](Ej1.py#L11) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [12](Ej1.py#L12) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [ej2.py](ej2.py)

Sigue los datos desde el mensaje «Cantidad de comida del dia» hasta «Mayor cantidad de comida».
[Fuente de referencia](../../Aprendiendo-Cplusplus/z_Pruebas%20provisionales/ej2.cpp).

**Prueba:** comparación con C++. Entrada: `-1 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 21`.

<a id="ej2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej2.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="ej2-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](ej2.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](ej2.py#L5) | Guarda `[[0.0] * 7 for _ in range(3)]` en `comida`. |
| [6](ej2.py#L6) | Guarda `0` en `total`. |
| [7](ej2.py#L7) | Guarda `0.0` en `menor`. |
| [8](ej2.py#L8) | Guarda `0.0` en `mayor`. |
| [9](ej2.py#L9) | Recorre `mono in range(0, 3)`; el límite final de `range` queda fuera del recorrido. |
| [10](ej2.py#L10) | Imprime `f"\nMONO {mono + 1}"`. |
| [11](ej2.py#L11) | Recorre `dia in range(0, 7)`; el límite final de `range` queda fuera del recorrido. |
| [12](ej2.py#L12) | Repite el bloque mientras `True` se cumple. |
| [13](ej2.py#L13) | Muestra sin cambiar de línea `f"Cantidad de comida del dia {dia + 1}: "`. |
| [14](ej2.py#L14) | Lee el siguiente dato y lo convierte a número para `comida[mono][dia]`. |
| [15](ej2.py#L15) | Toma esta rama si `comida[mono][dia] < 0` se cumple. |
| [16](ej2.py#L16) | Imprime `"La cantidad no puede ser negativa."`. |
| [17](ej2.py#L17) | Toma esta rama si `not (comida[mono][dia] < 0)` se cumple. |
| [18](ej2.py#L18) | Sale del ciclo o de la alternativa actual. |
| [19](ej2.py#L19) | Guarda `total + comida[mono][dia]` en `total`. |
| [20](ej2.py#L20) | Toma esta rama si `mono == 0) and (dia == 0` se cumple. |
| [21](ej2.py#L21) | Guarda `comida[mono][dia]` en `menor`. |
| [22](ej2.py#L22) | Guarda `comida[mono][dia]` en `mayor`. |
| [23](ej2.py#L23) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [24](ej2.py#L24) | Toma esta rama si `comida[mono][dia] < menor` se cumple. |
| [25](ej2.py#L25) | Guarda `comida[mono][dia]` en `menor`. |
| [26](ej2.py#L26) | Toma esta rama si `comida[mono][dia] > mayor` se cumple. |
| [27](ej2.py#L27) | Guarda `comida[mono][dia]` en `mayor`. |
| [28](ej2.py#L28) | Imprime `"\nREPORTE SEMANAL"`. |
| [29](ej2.py#L29) | Imprime `f"Promedio diario de los tres monos: {total / 7:.6g} libras"`. |
| [30](ej2.py#L30) | Imprime `f"Menor cantidad de comida: {menor:.6g} libras"`. |
| [31](ej2.py#L31) | Imprime `f"Mayor cantidad de comida: {mayor:.6g} libras"`. |
| [32](ej2.py#L32) | Termina aquí la función y devuelve `0`. |

<a id="ej2-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](ej2.py#L34) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [35](ej2.py#L35) | Termina aquí la función y devuelve `next(palabras)`. |
| [37](ej2.py#L37) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej2-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](ej2.py#L39) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [40](ej2.py#L40) | Ejecuta el programa principal y entrega su código de salida al sistema. |
