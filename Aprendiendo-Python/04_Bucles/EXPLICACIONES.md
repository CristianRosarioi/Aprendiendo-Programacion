# Bucles: lectura de los programas en Python

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [bucle_do_while_menu.py](ejemplos/bucle_do_while_menu.py)

Muestra el menú al menos una vez y termina solo con la opción 3.
[Original C++](../../Aprendiendo-Cplusplus/04_Bucles/ejemplos/bucle_do_while_menu.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `3`. Última línea observada: `Opcion: Hasta luego`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/bucle_do_while_menu.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ejemplos/bucle_do_while_menu.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](ejemplos/bucle_do_while_menu.py#L7) | Repite el bloque mientras `True` se cumple. |
| [8](ejemplos/bucle_do_while_menu.py#L8) | Imprime `"Menu:"`. |
| [9](ejemplos/bucle_do_while_menu.py#L9) | Imprime `"1. Notas"`. |
| [10](ejemplos/bucle_do_while_menu.py#L10) | Imprime `"2. Horario"`. |
| [11](ejemplos/bucle_do_while_menu.py#L11) | Imprime `"3. Salir"`. |
| [12](ejemplos/bucle_do_while_menu.py#L12) | Muestra sin cambiar de línea `"Opcion: "`. |
| [13](ejemplos/bucle_do_while_menu.py#L13) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [14](ejemplos/bucle_do_while_menu.py#L14) | Toma esta rama si `opcion == 3` se cumple. |
| [15](ejemplos/bucle_do_while_menu.py#L15) | Sale del ciclo o de la alternativa actual. |
| [16](ejemplos/bucle_do_while_menu.py#L16) | Toma esta rama si `opcion < 1 or opcion > 3` se cumple. |
| [17](ejemplos/bucle_do_while_menu.py#L17) | Imprime `"Opcion invalida, intente de nuevo."`. |
| [18](ejemplos/bucle_do_while_menu.py#L18) | Imprime `"Hasta luego"`. |

## [bucle_for.py](ejemplos/bucle_for.py)

Recorre los multiplicadores del 1 al 10, incluidos ambos extremos.
[Original C++](../../Aprendiendo-Cplusplus/04_Bucles/ejemplos/bucle_for.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `7 x 10 = 70`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/bucle_for.py#L2) | Guarda `7` en `numero`. |
| [3](ejemplos/bucle_for.py#L3) | Recorre `i in range(1, 11)`; el límite final de `range` queda fuera del recorrido. |
| [4](ejemplos/bucle_for.py#L4) | Imprime `f"{numero} x {i} = {numero * i}"`. |

## [bucle_while_contador.py](ejemplos/bucle_while_contador.py)

Un contador controla cuántos números se suman.
[Original C++](../../Aprendiendo-Cplusplus/04_Bucles/ejemplos/bucle_while_contador.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `0`. Última línea observada: `Cuantos numeros quiere sumar? Suma total: 0`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/bucle_while_contador.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ejemplos/bucle_while_contador.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](ejemplos/bucle_while_contador.py#L7) | Muestra sin cambiar de línea `"Cuantos numeros quiere sumar? "`. |
| [8](ejemplos/bucle_while_contador.py#L8) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [9](ejemplos/bucle_while_contador.py#L9) | Guarda `0` en `suma`. |
| [10](ejemplos/bucle_while_contador.py#L10) | Guarda `0` en `i`. |
| [11](ejemplos/bucle_while_contador.py#L11) | Repite el bloque mientras `i < cantidad` se cumple. |
| [12](ejemplos/bucle_while_contador.py#L12) | Muestra sin cambiar de línea `f"Numero {i + 1}: "`. |
| [13](ejemplos/bucle_while_contador.py#L13) | Lee el siguiente dato y lo convierte a número para `num`. |
| [14](ejemplos/bucle_while_contador.py#L14) | Añade al valor anterior de `suma` la expresión `num`. |
| [15](ejemplos/bucle_while_contador.py#L15) | Añade al valor anterior de `i` la expresión `1`. |
| [16](ejemplos/bucle_while_contador.py#L16) | Imprime `f"Suma total: {suma}"`. |

## [r01_validar_promedio_resuelto.py](retos/r01_validar_promedio_resuelto.py)

Evalúa la edad y la calificación antes de imprimir la ficha.
[Original C++](../../Aprendiendo-Cplusplus/04_Bucles/retos/r01_validar_promedio_resuelto.cpp).

**Enunciado original (C++):**

> Siguiente Reto: Bucles (while o for)
> 
> El programa actual tiene un límite: pide la información una sola vez y termina. Si cometes un error al ingresar la nota, tienes que volver a correr el binario.
> Para pasar al siguiente nivel de programación imperativa, implementaremos un bucle:
> El objetivo: Que el programa pida el promedio repetidamente dentro de un bucle while hasta que el usuario ingrese una nota válida (entre 0 y 100). Si ingresa un número negativo o mayor a 100, le avisa del error y se lo vuelve a pedir sin cerrar la aplicación.

**Comprobación:** salida cotejada con C++. Entrada: `Ana 18 101 70`. Última línea observada: `--------------------------------`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r01_validar_promedio_resuelto.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r01_validar_promedio_resuelto.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r01_validar_promedio_resuelto.py#L7) | Imprime `"\n--------------------------"`. |
| [8](retos/r01_validar_promedio_resuelto.py#L8) | Muestra sin cambiar de línea `"Ingrese su nombre: "`. |
| [9](retos/r01_validar_promedio_resuelto.py#L9) | Lee el siguiente dato para `nombre`. |
| [10](retos/r01_validar_promedio_resuelto.py#L10) | Muestra sin cambiar de línea `"Ingrese su edad: "`. |
| [11](retos/r01_validar_promedio_resuelto.py#L11) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [12](retos/r01_validar_promedio_resuelto.py#L12) | Toma esta rama si `edad >= 18` se cumple. |
| [13](retos/r01_validar_promedio_resuelto.py#L13) | Imprime `"Estado: Mayor de edad."`. |
| [14](retos/r01_validar_promedio_resuelto.py#L14) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [15](retos/r01_validar_promedio_resuelto.py#L15) | Imprime `"Eres menor de edad."`. |
| [16](retos/r01_validar_promedio_resuelto.py#L16) | Repite el bloque mientras `True` se cumple. |
| [17](retos/r01_validar_promedio_resuelto.py#L17) | Muestra sin cambiar de línea `"Ingrese su promedio acumulado (0-100): "`. |
| [18](retos/r01_validar_promedio_resuelto.py#L18) | Lee el siguiente dato y lo convierte a número para `promedio`. |
| [19](retos/r01_validar_promedio_resuelto.py#L19) | Toma esta rama si `0 <= promedio <= 100` se cumple. |
| [20](retos/r01_validar_promedio_resuelto.py#L20) | Sale del ciclo o de la alternativa actual. |
| [21](retos/r01_validar_promedio_resuelto.py#L21) | Imprime `"Error: Promedio invalido. Por favor, ingrese un valor entre 0 y 100."`. |
| [22](retos/r01_validar_promedio_resuelto.py#L22) | Toma esta rama si `promedio >= 90` se cumple. |
| [23](retos/r01_validar_promedio_resuelto.py#L23) | Imprime `"Excelente - Calificacion A."`. |
| [24](retos/r01_validar_promedio_resuelto.py#L24) | Toma esta rama si `promedio >= 80` se cumple. |
| [25](retos/r01_validar_promedio_resuelto.py#L25) | Imprime `"Muy Bueno - Calificacion B."`. |
| [26](retos/r01_validar_promedio_resuelto.py#L26) | Toma esta rama si `promedio >= 70` se cumple. |
| [27](retos/r01_validar_promedio_resuelto.py#L27) | Imprime `"Bueno - Calificacion C."`. |
| [28](retos/r01_validar_promedio_resuelto.py#L28) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [29](retos/r01_validar_promedio_resuelto.py#L29) | Imprime `"Reprobado - Calificacion F."`. |
| [30](retos/r01_validar_promedio_resuelto.py#L30) | Imprime `"\n--------------------------------"`. |
| [31](retos/r01_validar_promedio_resuelto.py#L31) | Imprime `"\nFicha Universitaria Interactiva"`. |
| [32](retos/r01_validar_promedio_resuelto.py#L32) | Imprime `f"Nombre: {nombre}"`. |
| [33](retos/r01_validar_promedio_resuelto.py#L33) | Imprime `f"Edad: {edad}"`. |
| [34](retos/r01_validar_promedio_resuelto.py#L34) | Imprime `f"Promedio acumulado: {promedio:.6g}"`. |
| [35](retos/r01_validar_promedio_resuelto.py#L35) | Imprime `f"Edad en 5 anios: {edad + 5}"`. |
| [36](retos/r01_validar_promedio_resuelto.py#L36) | Imprime `"\n--------------------------------"`. |

## [r02_tabla_multiplicar.py](retos/r02_tabla_multiplicar.py)

Recorre los multiplicadores del 1 al 10, incluidos ambos extremos.
[Original C++](../../Aprendiendo-Cplusplus/04_Bucles/retos/r02_tabla_multiplicar.cpp).

**Enunciado original (C++):**

> RETO r02 - "Tabla de multiplicar"
> Escribe un programa que:
> 1. Pida un numero entero.
> 2. Use un for para imprimir su tabla de multiplicar del 1 al 10.
> Ejemplo (numero 7):
> 7 x 1 = 7
> 7 x 2 = 14
> ...
> Pista: for (int i = 1; i <= 10; i++) { ... }

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `7`. Última línea observada: `7 x 10 = 70`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r02_tabla_multiplicar.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r02_tabla_multiplicar.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r02_tabla_multiplicar.py#L7) | Muestra sin cambiar de línea `"Numero: "`. |
| [8](retos/r02_tabla_multiplicar.py#L8) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [9](retos/r02_tabla_multiplicar.py#L9) | Recorre `i in range(1, 11)`; el límite final de `range` queda fuera del recorrido. |
| [10](retos/r02_tabla_multiplicar.py#L10) | Imprime `f"{numero} x {i} = {numero * i}"`. |

## [r03_suma_hasta_cero.py](retos/r03_suma_hasta_cero.py)

Usa cero como señal de fin; no cuenta como dato.
[Original C++](../../Aprendiendo-Cplusplus/04_Bucles/retos/r03_suma_hasta_cero.cpp).

**Enunciado original (C++):**

> RETO r03 - "Suma hasta cero"
> Escribe un programa que:
> 1. Use while o do-while para pedir numeros repetidamente.
> 2. Acumule la suma en una variable.
> 3. Termine cuando el usuario ingrese 0.
> 4. Muestre la suma total y cuantos numeros se ingresaron.
> Pista: int num; do { cin >> num; ... } while (num != 0);

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `3 -1 0`. Última línea observada: `Cantidad: 2`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r03_suma_hasta_cero.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r03_suma_hasta_cero.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r03_suma_hasta_cero.py#L7) | Guarda `0` en `suma`. |
| [8](retos/r03_suma_hasta_cero.py#L8) | Guarda `0` en `cantidad`. |
| [9](retos/r03_suma_hasta_cero.py#L9) | Repite el bloque mientras `True` se cumple. |
| [10](retos/r03_suma_hasta_cero.py#L10) | Muestra sin cambiar de línea `"Numero (0 para terminar): "`. |
| [11](retos/r03_suma_hasta_cero.py#L11) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [12](retos/r03_suma_hasta_cero.py#L12) | Toma esta rama si `numero == 0` se cumple. |
| [13](retos/r03_suma_hasta_cero.py#L13) | Sale del ciclo o de la alternativa actual. |
| [14](retos/r03_suma_hasta_cero.py#L14) | Añade al valor anterior de `suma` la expresión `numero`. |
| [15](retos/r03_suma_hasta_cero.py#L15) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [16](retos/r03_suma_hasta_cero.py#L16) | Imprime `f"Suma: {suma}"`. |
| [17](retos/r03_suma_hasta_cero.py#L17) | Imprime `f"Cantidad: {cantidad}"`. |
