# Operadores: lectura de los programas en Python

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [area_triangulo.py](ejemplos/area_triangulo.py)

Multiplica las dos dimensiones y divide entre dos.
[Original C++](../../Aprendiendo-Cplusplus/02_Operadores/ejemplos/area_triangulo.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `3 4`. Última línea observada: `El area del triangulo es: 6`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/area_triangulo.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ejemplos/area_triangulo.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](ejemplos/area_triangulo.py#L7) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [8](ejemplos/area_triangulo.py#L8) | Muestra sin cambiar de línea `"Base  : "`. |
| [9](ejemplos/area_triangulo.py#L9) | Lee el siguiente dato y lo convierte a número para `baseTriangulo`. |
| [10](ejemplos/area_triangulo.py#L10) | Muestra sin cambiar de línea `"Altura: "`. |
| [11](ejemplos/area_triangulo.py#L11) | Lee el siguiente dato y lo convierte a número para `altura`. |
| [12](ejemplos/area_triangulo.py#L12) | Guarda `baseTriangulo * altura / 2` en `area`. |
| [13](ejemplos/area_triangulo.py#L13) | Imprime `f"\n\nEl area del triangulo es: {area:.6g}"`. |

## [area_triangulo_cin_multiple.py](ejemplos/area_triangulo_cin_multiple.py)

Multiplica las dos dimensiones y divide entre dos.
[Original C++](../../Aprendiendo-Cplusplus/02_Operadores/ejemplos/area_triangulo_cin_multiple.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `3 4`. Última línea observada: `El area del triangulo es: 6`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/area_triangulo_cin_multiple.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ejemplos/area_triangulo_cin_multiple.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](ejemplos/area_triangulo_cin_multiple.py#L7) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS (base, altura)\n"`. |
| [8](ejemplos/area_triangulo_cin_multiple.py#L8) | Lee el siguiente dato y lo convierte a número para `baseTriangulo`. |
| [9](ejemplos/area_triangulo_cin_multiple.py#L9) | Lee el siguiente dato y lo convierte a número para `altura`. |
| [10](ejemplos/area_triangulo_cin_multiple.py#L10) | Guarda `baseTriangulo * altura / 2` en `area`. |
| [11](ejemplos/area_triangulo_cin_multiple.py#L11) | Imprime `f"\n\nEl area del triangulo es: {area:.6g}"`. |

## [division_int_vs_double.py](ejemplos/division_int_vs_double.py)

La división entera y la decimal producen resultados distintos.
[Original C++](../../Aprendiendo-Cplusplus/02_Operadores/ejemplos/division_int_vs_double.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `7 / (double)2 = 3.5`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/division_int_vs_double.py#L2) | Guarda `7` en `a`. |
| [3](ejemplos/division_int_vs_double.py#L3) | Guarda `2` en `b`. |
| [4](ejemplos/division_int_vs_double.py#L4) | Imprime `f"7 / 2 (int)   = {a // b}"`. |
| [5](ejemplos/division_int_vs_double.py#L5) | Imprime `f"7 % 2 (int)   = {a % b}"`. |
| [6](ejemplos/division_int_vs_double.py#L6) | Imprime `f"7.0 / 2.0     = {7.0 / 2.0}"`. |
| [7](ejemplos/division_int_vs_double.py#L7) | Guarda `a / float(b)` en `resultado`. |
| [8](ejemplos/division_int_vs_double.py#L8) | Imprime `f"7 / (double)2 = {resultado}"`. |

## [r01_celsius_fahrenheit.py](retos/r01_celsius_fahrenheit.py)

Convierte Celsius a Fahrenheit sin truncar los decimales.
[Original C++](../../Aprendiendo-Cplusplus/02_Operadores/retos/r01_celsius_fahrenheit.cpp).

**Enunciado original (C++):**

> RETO r01 - "Celsius a Fahrenheit"
> Escribe un programa que:
> 1. Pida una temperatura en grados Celsius (double).
> 2. La convierta a Fahrenheit con la formula:  F = (C * 9 / 5) + 32.
> 3. Muestre el resultado.
> Pistas: el resultado de la conversion debe ser double.

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `-40`. Última línea observada: `Grados Celsius: Fahrenheit: -40`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r01_celsius_fahrenheit.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r01_celsius_fahrenheit.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r01_celsius_fahrenheit.py#L7) | Muestra sin cambiar de línea `"Grados Celsius: "`. |
| [8](retos/r01_celsius_fahrenheit.py#L8) | Lee el siguiente dato y lo convierte a número para `celsius`. |
| [9](retos/r01_celsius_fahrenheit.py#L9) | Guarda `celsius * 9 / 5 + 32` en `fahrenheit`. |
| [10](retos/r01_celsius_fahrenheit.py#L10) | Imprime `f"Fahrenheit: {fahrenheit:.6g}"`. |

## [r02_promedio_y_residuo.py](retos/r02_promedio_y_residuo.py)

Promedia tres notas enteras y calcula el residuo de las dos primeras.
[Original C++](../../Aprendiendo-Cplusplus/02_Operadores/retos/r02_promedio_y_residuo.cpp).

**Enunciado original (C++):**

> RETO r02 - "Promedio y residuo"
> Escribe un programa que:
> 1. Pida 3 notas enteras (int).
> 2. Muestre el promedio de las 3 (usa double para no truncar).
> 3. Muestre el residuo de la division de la primera nota entre la segunda.
> Pistas: promedio = (n1 + n2 + n3) / 3.0;  residuo = n1 % n2;

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `8 3 7`. Última línea observada: `Residuo: 2`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r02_promedio_y_residuo.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r02_promedio_y_residuo.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r02_promedio_y_residuo.py#L7) | Muestra sin cambiar de línea `"Tres notas: "`. |
| [8](retos/r02_promedio_y_residuo.py#L8) | Lee el siguiente dato y lo convierte a número para `primera`. |
| [9](retos/r02_promedio_y_residuo.py#L9) | Lee el siguiente dato y lo convierte a número para `segunda`. |
| [10](retos/r02_promedio_y_residuo.py#L10) | Lee el siguiente dato y lo convierte a número para `tercera`. |
| [11](retos/r02_promedio_y_residuo.py#L11) | Guarda `(primera + segunda + tercera) / 3` en `promedio`. |
| [12](retos/r02_promedio_y_residuo.py#L12) | Imprime `f"Promedio: {promedio:.6g}"`. |
| [13](retos/r02_promedio_y_residuo.py#L13) | Toma esta rama si `segunda == 0` se cumple. |
| [14](retos/r02_promedio_y_residuo.py#L14) | Imprime `"No hay residuo al dividir entre cero"`. |
| [15](retos/r02_promedio_y_residuo.py#L15) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [17](retos/r02_promedio_y_residuo.py#L17) | Guarda `abs(primera) % abs(segunda)` en `residuo`. |
| [18](retos/r02_promedio_y_residuo.py#L18) | Toma esta rama si `primera < 0` se cumple. |
| [19](retos/r02_promedio_y_residuo.py#L19) | Guarda `-residuo` en `residuo`. |
| [20](retos/r02_promedio_y_residuo.py#L20) | Imprime `f"Residuo: {residuo}"`. |

## [r03_compra_iva.py](retos/r03_compra_iva.py)

Calcula el ITBIS del 18 % sobre el subtotal de la compra.
[Original C++](../../Aprendiendo-Cplusplus/02_Operadores/retos/r03_compra_iva.cpp).

**Enunciado original (C++):**

> RETO r03 - "Compra con IVA"
> Escribe un programa que:
> 1. Pida el precio de un articulo (double).
> 2. Pida la cantidad de articulos (int).
> 3. Calcule el subtotal = precio * cantidad.
> 4. Calcule el ITBIS (18%):  subtotal * 0.18.
> 5. Muestre subtotal, ITBIS y total (subtotal + ITBIS).
> Pista: usa una constante: const double ITBIS = 0.18;

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `50 2`. Última línea observada: `Total: 118`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r03_compra_iva.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r03_compra_iva.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r03_compra_iva.py#L7) | Guarda `0.18` en `ITBIS`. |
| [8](retos/r03_compra_iva.py#L8) | Muestra sin cambiar de línea `"Precio: "`. |
| [9](retos/r03_compra_iva.py#L9) | Lee el siguiente dato y lo convierte a número para `precio`. |
| [10](retos/r03_compra_iva.py#L10) | Muestra sin cambiar de línea `"Cantidad: "`. |
| [11](retos/r03_compra_iva.py#L11) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [12](retos/r03_compra_iva.py#L12) | Guarda `precio * cantidad` en `subtotal`. |
| [13](retos/r03_compra_iva.py#L13) | Guarda `subtotal * ITBIS` en `impuesto`. |
| [14](retos/r03_compra_iva.py#L14) | Imprime `f"Subtotal: {subtotal:.6g}"`. |
| [15](retos/r03_compra_iva.py#L15) | Imprime `f"ITBIS: {impuesto:.6g}"`. |
| [16](retos/r03_compra_iva.py#L16) | Imprime `f"Total: {subtotal + impuesto:.6g}"`. |
