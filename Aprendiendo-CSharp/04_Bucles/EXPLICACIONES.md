# Bucles: lectura de los programas en C#

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [bucle_do_while_menu.cs](ejemplos/bucle_do_while_menu.cs)

Muestra el menú al menos una vez y termina solo con la opción 3.
[Original C++](../../Aprendiendo-Cplusplus/04_Bucles/ejemplos/bucle_do_while_menu.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `3`. Última línea observada: `Opcion: Hasta luego`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/bucle_do_while_menu.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/bucle_do_while_menu.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [6](ejemplos/bucle_do_while_menu.cs#L6) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [7](ejemplos/bucle_do_while_menu.cs#L7) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](ejemplos/bucle_do_while_menu.cs#L9) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [11](ejemplos/bucle_do_while_menu.cs#L11) | Lee una línea completa para `linea`. |
| [12](ejemplos/bucle_do_while_menu.cs#L12) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [13](ejemplos/bucle_do_while_menu.cs#L13) | Guarda la palabra al final de la cola para una lectura posterior. |
| [15](ejemplos/bucle_do_while_menu.cs#L15) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [18](ejemplos/bucle_do_while_menu.cs#L18) | Declara `int opcion` para usar ese dato con el tipo indicado. |
| [19](ejemplos/bucle_do_while_menu.cs#L19) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [21](ejemplos/bucle_do_while_menu.cs#L21) | Imprime `"Menu:"`. |
| [22](ejemplos/bucle_do_while_menu.cs#L22) | Imprime `"1. Notas"`. |
| [23](ejemplos/bucle_do_while_menu.cs#L23) | Imprime `"2. Horario"`. |
| [24](ejemplos/bucle_do_while_menu.cs#L24) | Imprime `"3. Salir"`. |
| [25](ejemplos/bucle_do_while_menu.cs#L25) | Muestra sin cambiar de línea `"Opcion: "`. |
| [26](ejemplos/bucle_do_while_menu.cs#L26) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [27](ejemplos/bucle_do_while_menu.cs#L27) | Toma esta rama si `opcion < 1 \|\| opcion > 3` se cumple. |
| [28](ejemplos/bucle_do_while_menu.cs#L28) | Imprime `"Opcion invalida, intente de nuevo."`. |
| [29](ejemplos/bucle_do_while_menu.cs#L29) | Guarda `3)` en `!`. |
| [30](ejemplos/bucle_do_while_menu.cs#L30) | Imprime `"Hasta luego"`. |

## [bucle_for.cs](ejemplos/bucle_for.cs)

Recorre los multiplicadores del 1 al 10, incluidos ambos extremos.
[Original C++](../../Aprendiendo-Cplusplus/04_Bucles/ejemplos/bucle_for.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `7 x 10 = 70`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/bucle_for.cs#L2) | Habilita los tipos de `System`. |
| [4](ejemplos/bucle_for.cs#L4) | Guarda `7` en `numero`. |
| [5](ejemplos/bucle_for.cs#L5) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i <= 10; i++`. |
| [7](ejemplos/bucle_for.cs#L7) | Imprime `$"{numero} x {i} = {numero * i}"`. |

## [bucle_while_contador.cs](ejemplos/bucle_while_contador.cs)

Un contador controla cuántos números se suman.
[Original C++](../../Aprendiendo-Cplusplus/04_Bucles/ejemplos/bucle_while_contador.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `0`. Última línea observada: `Cuantos numeros quiere sumar? Suma total: 0`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/bucle_while_contador.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/bucle_while_contador.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [6](ejemplos/bucle_while_contador.cs#L6) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [7](ejemplos/bucle_while_contador.cs#L7) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](ejemplos/bucle_while_contador.cs#L9) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [11](ejemplos/bucle_while_contador.cs#L11) | Lee una línea completa para `linea`. |
| [12](ejemplos/bucle_while_contador.cs#L12) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [13](ejemplos/bucle_while_contador.cs#L13) | Guarda la palabra al final de la cola para una lectura posterior. |
| [15](ejemplos/bucle_while_contador.cs#L15) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [18](ejemplos/bucle_while_contador.cs#L18) | Muestra sin cambiar de línea `"Cuantos numeros quiere sumar? "`. |
| [19](ejemplos/bucle_while_contador.cs#L19) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [20](ejemplos/bucle_while_contador.cs#L20) | Guarda `0` en `suma`. |
| [21](ejemplos/bucle_while_contador.cs#L21) | Guarda `0` en `i`. |
| [22](ejemplos/bucle_while_contador.cs#L22) | Repite el bloque mientras `i < cantidad` se cumple. |
| [24](ejemplos/bucle_while_contador.cs#L24) | Muestra sin cambiar de línea `$"Numero {i + 1}: "`. |
| [25](ejemplos/bucle_while_contador.cs#L25) | Lee el siguiente dato y lo convierte a número para `num`. |
| [26](ejemplos/bucle_while_contador.cs#L26) | Añade al valor anterior de `suma` la expresión `num`. |
| [27](ejemplos/bucle_while_contador.cs#L27) | Incrementa `i` en una unidad. |
| [29](ejemplos/bucle_while_contador.cs#L29) | Imprime `$"Suma total: {suma}"`. |

## [r01_validar_promedio_resuelto.cs](retos/r01_validar_promedio_resuelto.cs)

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
| [2](retos/r01_validar_promedio_resuelto.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r01_validar_promedio_resuelto.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r01_validar_promedio_resuelto.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r01_validar_promedio_resuelto.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r01_validar_promedio_resuelto.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r01_validar_promedio_resuelto.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r01_validar_promedio_resuelto.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r01_validar_promedio_resuelto.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r01_validar_promedio_resuelto.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r01_validar_promedio_resuelto.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r01_validar_promedio_resuelto.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r01_validar_promedio_resuelto.cs#L21) | Imprime `"\n--------------------------"`. |
| [22](retos/r01_validar_promedio_resuelto.cs#L22) | Muestra sin cambiar de línea `"Ingrese su nombre: "`. |
| [23](retos/r01_validar_promedio_resuelto.cs#L23) | Lee el siguiente dato para `nombre`. |
| [24](retos/r01_validar_promedio_resuelto.cs#L24) | Muestra sin cambiar de línea `"Ingrese su edad: "`. |
| [25](retos/r01_validar_promedio_resuelto.cs#L25) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [26](retos/r01_validar_promedio_resuelto.cs#L26) | Toma esta rama si `edad >= 18` se cumple. |
| [27](retos/r01_validar_promedio_resuelto.cs#L27) | Imprime `"Estado: Mayor de edad."`. |
| [28](retos/r01_validar_promedio_resuelto.cs#L28) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [29](retos/r01_validar_promedio_resuelto.cs#L29) | Imprime `"Eres menor de edad."`. |
| [30](retos/r01_validar_promedio_resuelto.cs#L30) | Declara `float promedio` para usar ese dato con el tipo indicado. |
| [31](retos/r01_validar_promedio_resuelto.cs#L31) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [33](retos/r01_validar_promedio_resuelto.cs#L33) | Muestra sin cambiar de línea `"Ingrese su promedio acumulado (0-100): "`. |
| [34](retos/r01_validar_promedio_resuelto.cs#L34) | Lee el siguiente dato y lo convierte a número para `promedio`. |
| [35](retos/r01_validar_promedio_resuelto.cs#L35) | Toma esta rama si `promedio < 0 \|\| promedio > 100` se cumple. |
| [36](retos/r01_validar_promedio_resuelto.cs#L36) | Imprime `"Error: Promedio invalido. Por favor, ingrese un valor entre 0 y 100."`. |
| [37](retos/r01_validar_promedio_resuelto.cs#L37) | Ejecuta `} while (promedio < 0 \|\| promedio > 100)` con los valores disponibles en este punto. |
| [38](retos/r01_validar_promedio_resuelto.cs#L38) | Toma esta rama si `promedio >= 90` se cumple. |
| [39](retos/r01_validar_promedio_resuelto.cs#L39) | Imprime `"Excelente - Calificacion A."`. |
| [40](retos/r01_validar_promedio_resuelto.cs#L40) | Toma esta rama si `if (promedio >= 80)` se cumple. |
| [41](retos/r01_validar_promedio_resuelto.cs#L41) | Imprime `"Muy Bueno - Calificacion B."`. |
| [42](retos/r01_validar_promedio_resuelto.cs#L42) | Toma esta rama si `if (promedio >= 70)` se cumple. |
| [43](retos/r01_validar_promedio_resuelto.cs#L43) | Imprime `"Bueno - Calificacion C."`. |
| [44](retos/r01_validar_promedio_resuelto.cs#L44) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [45](retos/r01_validar_promedio_resuelto.cs#L45) | Imprime `"Reprobado - Calificacion F."`. |
| [46](retos/r01_validar_promedio_resuelto.cs#L46) | Imprime `"\n--------------------------------"`. |
| [47](retos/r01_validar_promedio_resuelto.cs#L47) | Imprime `"\nFicha Universitaria Interactiva"`. |
| [48](retos/r01_validar_promedio_resuelto.cs#L48) | Imprime `$"Nombre: {nombre}"`. |
| [49](retos/r01_validar_promedio_resuelto.cs#L49) | Imprime `$"Edad: {edad}"`. |
| [50](retos/r01_validar_promedio_resuelto.cs#L50) | Imprime `$"Promedio acumulado: {promedio:g6}"`. |
| [51](retos/r01_validar_promedio_resuelto.cs#L51) | Imprime `$"Edad en 5 anios: {edad + 5}"`. |
| [52](retos/r01_validar_promedio_resuelto.cs#L52) | Imprime `"\n--------------------------------"`. |

## [r02_tabla_multiplicar.cs](retos/r02_tabla_multiplicar.cs)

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
| [2](retos/r02_tabla_multiplicar.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r02_tabla_multiplicar.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [6](retos/r02_tabla_multiplicar.cs#L6) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [7](retos/r02_tabla_multiplicar.cs#L7) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](retos/r02_tabla_multiplicar.cs#L9) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [11](retos/r02_tabla_multiplicar.cs#L11) | Lee una línea completa para `linea`. |
| [12](retos/r02_tabla_multiplicar.cs#L12) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [13](retos/r02_tabla_multiplicar.cs#L13) | Guarda la palabra al final de la cola para una lectura posterior. |
| [15](retos/r02_tabla_multiplicar.cs#L15) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [18](retos/r02_tabla_multiplicar.cs#L18) | Muestra sin cambiar de línea `"Numero: "`. |
| [19](retos/r02_tabla_multiplicar.cs#L19) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [20](retos/r02_tabla_multiplicar.cs#L20) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i <= 10; i++`. |
| [22](retos/r02_tabla_multiplicar.cs#L22) | Imprime `$"{numero} x {i} = {numero * i}"`. |

## [r03_suma_hasta_cero.cs](retos/r03_suma_hasta_cero.cs)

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
| [2](retos/r03_suma_hasta_cero.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r03_suma_hasta_cero.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [6](retos/r03_suma_hasta_cero.cs#L6) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [7](retos/r03_suma_hasta_cero.cs#L7) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](retos/r03_suma_hasta_cero.cs#L9) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [11](retos/r03_suma_hasta_cero.cs#L11) | Lee una línea completa para `linea`. |
| [12](retos/r03_suma_hasta_cero.cs#L12) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [13](retos/r03_suma_hasta_cero.cs#L13) | Guarda la palabra al final de la cola para una lectura posterior. |
| [15](retos/r03_suma_hasta_cero.cs#L15) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [18](retos/r03_suma_hasta_cero.cs#L18) | Guarda `0` en `suma`. |
| [19](retos/r03_suma_hasta_cero.cs#L19) | Guarda `0` en `cantidad`. |
| [20](retos/r03_suma_hasta_cero.cs#L20) | Repite el bloque mientras `true` se cumple. |
| [22](retos/r03_suma_hasta_cero.cs#L22) | Muestra sin cambiar de línea `"Numero (0 para terminar): "`. |
| [23](retos/r03_suma_hasta_cero.cs#L23) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [24](retos/r03_suma_hasta_cero.cs#L24) | Toma esta rama si `numero == 0` se cumple. |
| [25](retos/r03_suma_hasta_cero.cs#L25) | Sale del ciclo o de la alternativa actual. |
| [26](retos/r03_suma_hasta_cero.cs#L26) | Añade al valor anterior de `suma` la expresión `numero`. |
| [27](retos/r03_suma_hasta_cero.cs#L27) | Incrementa `cantidad` en una unidad. |
| [29](retos/r03_suma_hasta_cero.cs#L29) | Imprime `$"Suma: {suma}"`. |
| [30](retos/r03_suma_hasta_cero.cs#L30) | Imprime `$"Cantidad: {cantidad}"`. |
