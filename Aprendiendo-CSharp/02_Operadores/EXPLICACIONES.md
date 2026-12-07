# Operadores: lectura de los programas en C#

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [area_triangulo.cs](ejemplos/area_triangulo.cs)

Multiplica las dos dimensiones y divide entre dos.
[Original C++](../../Aprendiendo-Cplusplus/02_Operadores/ejemplos/area_triangulo.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `3 4`. Última línea observada: `El area del triangulo es: 6`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/area_triangulo.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/area_triangulo.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](ejemplos/area_triangulo.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](ejemplos/area_triangulo.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](ejemplos/area_triangulo.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](ejemplos/area_triangulo.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](ejemplos/area_triangulo.cs#L12) | Lee una línea completa para `linea`. |
| [13](ejemplos/area_triangulo.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](ejemplos/area_triangulo.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](ejemplos/area_triangulo.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](ejemplos/area_triangulo.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](ejemplos/area_triangulo.cs#L21) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [22](ejemplos/area_triangulo.cs#L22) | Muestra sin cambiar de línea `"Base  : "`. |
| [23](ejemplos/area_triangulo.cs#L23) | Lee el siguiente dato y lo convierte a número para `baseTriangulo`. |
| [24](ejemplos/area_triangulo.cs#L24) | Muestra sin cambiar de línea `"Altura: "`. |
| [25](ejemplos/area_triangulo.cs#L25) | Lee el siguiente dato y lo convierte a número para `altura`. |
| [26](ejemplos/area_triangulo.cs#L26) | Guarda `baseTriangulo * altura / 2` en `area`. |
| [27](ejemplos/area_triangulo.cs#L27) | Imprime `$"\n\nEl area del triangulo es: {area:g6}"`. |

## [area_triangulo_cin_multiple.cs](ejemplos/area_triangulo_cin_multiple.cs)

Multiplica las dos dimensiones y divide entre dos.
[Original C++](../../Aprendiendo-Cplusplus/02_Operadores/ejemplos/area_triangulo_cin_multiple.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `3 4`. Última línea observada: `El area del triangulo es: 6`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/area_triangulo_cin_multiple.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/area_triangulo_cin_multiple.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](ejemplos/area_triangulo_cin_multiple.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](ejemplos/area_triangulo_cin_multiple.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](ejemplos/area_triangulo_cin_multiple.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](ejemplos/area_triangulo_cin_multiple.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](ejemplos/area_triangulo_cin_multiple.cs#L12) | Lee una línea completa para `linea`. |
| [13](ejemplos/area_triangulo_cin_multiple.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](ejemplos/area_triangulo_cin_multiple.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](ejemplos/area_triangulo_cin_multiple.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](ejemplos/area_triangulo_cin_multiple.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](ejemplos/area_triangulo_cin_multiple.cs#L21) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS (base, altura)\n"`. |
| [22](ejemplos/area_triangulo_cin_multiple.cs#L22) | Lee el siguiente dato y lo convierte a número para `baseTriangulo`. |
| [23](ejemplos/area_triangulo_cin_multiple.cs#L23) | Lee el siguiente dato y lo convierte a número para `altura`. |
| [24](ejemplos/area_triangulo_cin_multiple.cs#L24) | Guarda `baseTriangulo * altura / 2` en `area`. |
| [25](ejemplos/area_triangulo_cin_multiple.cs#L25) | Imprime `$"\n\nEl area del triangulo es: {area:g6}"`. |

## [division_int_vs_double.cs](ejemplos/division_int_vs_double.cs)

La división entera y la decimal producen resultados distintos.
[Original C++](../../Aprendiendo-Cplusplus/02_Operadores/ejemplos/division_int_vs_double.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `7 / (double)2 = 3.5`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/division_int_vs_double.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/division_int_vs_double.cs#L3) | Habilita los tipos de `System.Globalization`. |
| [5](ejemplos/division_int_vs_double.cs#L5) | Fija el punto como separador decimal en la lectura y la impresión. |
| [7](ejemplos/division_int_vs_double.cs#L7) | Guarda `7` en `a`. |
| [8](ejemplos/division_int_vs_double.cs#L8) | Guarda `2` en `b`. |
| [9](ejemplos/division_int_vs_double.cs#L9) | Imprime `$"7 / 2 (int)   = {a / b}"`. |
| [10](ejemplos/division_int_vs_double.cs#L10) | Imprime `$"7 % 2 (int)   = {a % b}"`. |
| [11](ejemplos/division_int_vs_double.cs#L11) | Imprime `$"7.0 / 2.0     = {7.0 / 2.0}"`. |
| [12](ejemplos/division_int_vs_double.cs#L12) | Guarda `a / (double)b` en `resultado`. |
| [13](ejemplos/division_int_vs_double.cs#L13) | Imprime `$"7 / (double)2 = {resultado}"`. |

## [r01_celsius_fahrenheit.cs](retos/r01_celsius_fahrenheit.cs)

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
| [2](retos/r01_celsius_fahrenheit.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r01_celsius_fahrenheit.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r01_celsius_fahrenheit.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r01_celsius_fahrenheit.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r01_celsius_fahrenheit.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r01_celsius_fahrenheit.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r01_celsius_fahrenheit.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r01_celsius_fahrenheit.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r01_celsius_fahrenheit.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r01_celsius_fahrenheit.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r01_celsius_fahrenheit.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r01_celsius_fahrenheit.cs#L21) | Muestra sin cambiar de línea `"Grados Celsius: "`. |
| [22](retos/r01_celsius_fahrenheit.cs#L22) | Lee el siguiente dato y lo convierte a número para `celsius`. |
| [23](retos/r01_celsius_fahrenheit.cs#L23) | Guarda `celsius * 9 / 5 + 32` en `fahrenheit`. |
| [24](retos/r01_celsius_fahrenheit.cs#L24) | Imprime `$"Fahrenheit: {fahrenheit:g6}"`. |

## [r02_promedio_y_residuo.cs](retos/r02_promedio_y_residuo.cs)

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
| [2](retos/r02_promedio_y_residuo.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r02_promedio_y_residuo.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r02_promedio_y_residuo.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r02_promedio_y_residuo.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r02_promedio_y_residuo.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r02_promedio_y_residuo.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r02_promedio_y_residuo.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r02_promedio_y_residuo.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r02_promedio_y_residuo.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r02_promedio_y_residuo.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r02_promedio_y_residuo.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r02_promedio_y_residuo.cs#L21) | Muestra sin cambiar de línea `"Tres notas: "`. |
| [22](retos/r02_promedio_y_residuo.cs#L22) | Lee el siguiente dato y lo convierte a número para `primera`. |
| [23](retos/r02_promedio_y_residuo.cs#L23) | Lee el siguiente dato y lo convierte a número para `segunda`. |
| [24](retos/r02_promedio_y_residuo.cs#L24) | Lee el siguiente dato y lo convierte a número para `tercera`. |
| [25](retos/r02_promedio_y_residuo.cs#L25) | Guarda `(primera + segunda + tercera) / 3.0` en `promedio`. |
| [26](retos/r02_promedio_y_residuo.cs#L26) | Imprime `$"Promedio: {promedio:g6}"`. |
| [27](retos/r02_promedio_y_residuo.cs#L27) | Toma esta rama si `segunda == 0` se cumple. |
| [28](retos/r02_promedio_y_residuo.cs#L28) | Imprime `"No hay residuo al dividir entre cero"`. |
| [29](retos/r02_promedio_y_residuo.cs#L29) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [30](retos/r02_promedio_y_residuo.cs#L30) | Imprime `$"Residuo: {primera % segunda}"`. |

## [r03_compra_iva.cs](retos/r03_compra_iva.cs)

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
| [2](retos/r03_compra_iva.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r03_compra_iva.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r03_compra_iva.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r03_compra_iva.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r03_compra_iva.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r03_compra_iva.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r03_compra_iva.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r03_compra_iva.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r03_compra_iva.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r03_compra_iva.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r03_compra_iva.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r03_compra_iva.cs#L21) | Guarda `0.18` en `ITBIS`. |
| [22](retos/r03_compra_iva.cs#L22) | Muestra sin cambiar de línea `"Precio: "`. |
| [23](retos/r03_compra_iva.cs#L23) | Lee el siguiente dato y lo convierte a número para `precio`. |
| [24](retos/r03_compra_iva.cs#L24) | Muestra sin cambiar de línea `"Cantidad: "`. |
| [25](retos/r03_compra_iva.cs#L25) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [26](retos/r03_compra_iva.cs#L26) | Guarda `precio * cantidad` en `subtotal`. |
| [27](retos/r03_compra_iva.cs#L27) | Guarda `subtotal * ITBIS` en `impuesto`. |
| [28](retos/r03_compra_iva.cs#L28) | Imprime `$"Subtotal: {subtotal:g6}"`. |
| [29](retos/r03_compra_iva.cs#L29) | Imprime `$"ITBIS: {impuesto:g6}"`. |
| [30](retos/r03_compra_iva.cs#L30) | Imprime `$"Total: {subtotal + impuesto:g6}"`. |
