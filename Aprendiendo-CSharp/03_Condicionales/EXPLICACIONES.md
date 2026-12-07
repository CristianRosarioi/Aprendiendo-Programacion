# Condicionales: lectura de los programas en C#

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [ejemplo_if_else.cs](ejemplos/ejemplo_if_else.cs)

Evalúa primero el intervalo válido y después los umbrales de la nota.
[Original C++](../../Aprendiendo-Cplusplus/03_Condicionales/ejemplos/ejemplo_if_else.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `-1`. Última línea observada: `Ingresa tu nota (0-100): Error: nota invalida`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/ejemplo_if_else.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/ejemplo_if_else.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](ejemplos/ejemplo_if_else.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](ejemplos/ejemplo_if_else.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](ejemplos/ejemplo_if_else.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](ejemplos/ejemplo_if_else.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](ejemplos/ejemplo_if_else.cs#L12) | Lee una línea completa para `linea`. |
| [13](ejemplos/ejemplo_if_else.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](ejemplos/ejemplo_if_else.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](ejemplos/ejemplo_if_else.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](ejemplos/ejemplo_if_else.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](ejemplos/ejemplo_if_else.cs#L21) | Muestra sin cambiar de línea `"Ingresa tu nota (0-100): "`. |
| [22](ejemplos/ejemplo_if_else.cs#L22) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [23](ejemplos/ejemplo_if_else.cs#L23) | Toma esta rama si `nota < 0 \|\| nota > 100` se cumple. |
| [24](ejemplos/ejemplo_if_else.cs#L24) | Imprime `"Error: nota invalida"`. |
| [25](ejemplos/ejemplo_if_else.cs#L25) | Toma esta rama si `if (nota >= 90)` se cumple. |
| [26](ejemplos/ejemplo_if_else.cs#L26) | Imprime `"Excelente (A)"`. |
| [27](ejemplos/ejemplo_if_else.cs#L27) | Toma esta rama si `if (nota >= 70)` se cumple. |
| [28](ejemplos/ejemplo_if_else.cs#L28) | Imprime `"Aprobado (C)"`. |
| [29](ejemplos/ejemplo_if_else.cs#L29) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [30](ejemplos/ejemplo_if_else.cs#L30) | Imprime `"Reprobado (F)"`. |

## [ejemplo_switch_menu.cs](ejemplos/ejemplo_switch_menu.cs)

Ejecuta una sola opción del menú, incluido el caso inválido.
[Original C++](../../Aprendiendo-Cplusplus/03_Condicionales/ejemplos/ejemplo_switch_menu.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `1`. Última línea observada: `Elija una opcion: Mostrando notas...`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/ejemplo_switch_menu.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/ejemplo_switch_menu.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [6](ejemplos/ejemplo_switch_menu.cs#L6) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [7](ejemplos/ejemplo_switch_menu.cs#L7) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](ejemplos/ejemplo_switch_menu.cs#L9) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [11](ejemplos/ejemplo_switch_menu.cs#L11) | Lee una línea completa para `linea`. |
| [12](ejemplos/ejemplo_switch_menu.cs#L12) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [13](ejemplos/ejemplo_switch_menu.cs#L13) | Guarda la palabra al final de la cola para una lectura posterior. |
| [15](ejemplos/ejemplo_switch_menu.cs#L15) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [18](ejemplos/ejemplo_switch_menu.cs#L18) | Imprime `"1. Ver notas"`. |
| [19](ejemplos/ejemplo_switch_menu.cs#L19) | Imprime `"2. Ver horario"`. |
| [20](ejemplos/ejemplo_switch_menu.cs#L20) | Imprime `"3. Salir"`. |
| [21](ejemplos/ejemplo_switch_menu.cs#L21) | Muestra sin cambiar de línea `"Elija una opcion: "`. |
| [22](ejemplos/ejemplo_switch_menu.cs#L22) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [23](ejemplos/ejemplo_switch_menu.cs#L23) | Selecciona `switch (opcion)` dentro de las alternativas del menú o de la clasificación. |
| [25](ejemplos/ejemplo_switch_menu.cs#L25) | Selecciona `case 1` dentro de las alternativas del menú o de la clasificación. |
| [26](ejemplos/ejemplo_switch_menu.cs#L26) | Imprime `"Mostrando notas..."`. |
| [27](ejemplos/ejemplo_switch_menu.cs#L27) | Sale del ciclo o de la alternativa actual. |
| [28](ejemplos/ejemplo_switch_menu.cs#L28) | Selecciona `case 2` dentro de las alternativas del menú o de la clasificación. |
| [29](ejemplos/ejemplo_switch_menu.cs#L29) | Imprime `"Mostrando horario..."`. |
| [30](ejemplos/ejemplo_switch_menu.cs#L30) | Sale del ciclo o de la alternativa actual. |
| [31](ejemplos/ejemplo_switch_menu.cs#L31) | Selecciona `case 3` dentro de las alternativas del menú o de la clasificación. |
| [32](ejemplos/ejemplo_switch_menu.cs#L32) | Imprime `"Hasta luego"`. |
| [33](ejemplos/ejemplo_switch_menu.cs#L33) | Sale del ciclo o de la alternativa actual. |
| [34](ejemplos/ejemplo_switch_menu.cs#L34) | Selecciona `default` dentro de las alternativas del menú o de la clasificación. |
| [35](ejemplos/ejemplo_switch_menu.cs#L35) | Imprime `"Opcion invalida"`. |
| [36](ejemplos/ejemplo_switch_menu.cs#L36) | Sale del ciclo o de la alternativa actual. |

## [ejemplo_ternario.cs](ejemplos/ejemplo_ternario.cs)

Elige entre dos textos con una expresión condicional.
[Original C++](../../Aprendiendo-Cplusplus/03_Condicionales/ejemplos/ejemplo_ternario.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `60`. Última línea observada: `Nota: Estado: Aprobado`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/ejemplo_ternario.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/ejemplo_ternario.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](ejemplos/ejemplo_ternario.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](ejemplos/ejemplo_ternario.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](ejemplos/ejemplo_ternario.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](ejemplos/ejemplo_ternario.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](ejemplos/ejemplo_ternario.cs#L12) | Lee una línea completa para `linea`. |
| [13](ejemplos/ejemplo_ternario.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](ejemplos/ejemplo_ternario.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](ejemplos/ejemplo_ternario.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](ejemplos/ejemplo_ternario.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](ejemplos/ejemplo_ternario.cs#L21) | Muestra sin cambiar de línea `"Nota: "`. |
| [22](ejemplos/ejemplo_ternario.cs#L22) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [23](ejemplos/ejemplo_ternario.cs#L23) | Guarda `nota >= 60 ? "Aprobado" : "Reprobado"` en `estado`. |
| [24](ejemplos/ejemplo_ternario.cs#L24) | Imprime `$"Estado: {estado}"`. |

## [r01_mayor_edad_nota_resuelto.cs](retos/r01_mayor_edad_nota_resuelto.cs)

Evalúa la edad y la calificación antes de imprimir la ficha.
[Original C++](../../Aprendiendo-Cplusplus/03_Condicionales/retos/r01_mayor_edad_nota_resuelto.cpp).

**Enunciado original (C++):**

> Siguiente reto: Toma de decisiones (if / else) Modifiquemos este mismo programa para que analice los datos.
> Añade las siguientes condiciones antes del return 0;:
> Si la persona tiene 18 años o más, imprime: Estado: Mayor de edad. Si no, imprime: Estado: Menor de edad.
> Si su promedio es mayor o igual a 70.0, imprime: Condición académica: Aprobado. Si es menor, imprime: Condición académica: Reprobado..

**Comprobación:** salida cotejada con C++. Entrada: `Ana 18 70`. Última línea observada: `Edad en 5 anios: 23`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r01_mayor_edad_nota_resuelto.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r01_mayor_edad_nota_resuelto.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r01_mayor_edad_nota_resuelto.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r01_mayor_edad_nota_resuelto.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r01_mayor_edad_nota_resuelto.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r01_mayor_edad_nota_resuelto.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r01_mayor_edad_nota_resuelto.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r01_mayor_edad_nota_resuelto.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r01_mayor_edad_nota_resuelto.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r01_mayor_edad_nota_resuelto.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r01_mayor_edad_nota_resuelto.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r01_mayor_edad_nota_resuelto.cs#L21) | Muestra sin cambiar de línea `"Ingrese su nombre: "`. |
| [22](retos/r01_mayor_edad_nota_resuelto.cs#L22) | Lee el siguiente dato para `nombre`. |
| [23](retos/r01_mayor_edad_nota_resuelto.cs#L23) | Muestra sin cambiar de línea `"Ingrese su edad: "`. |
| [24](retos/r01_mayor_edad_nota_resuelto.cs#L24) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [25](retos/r01_mayor_edad_nota_resuelto.cs#L25) | Toma esta rama si `edad >= 18` se cumple. |
| [26](retos/r01_mayor_edad_nota_resuelto.cs#L26) | Imprime `"Estado: Mayor de edad."`. |
| [27](retos/r01_mayor_edad_nota_resuelto.cs#L27) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [28](retos/r01_mayor_edad_nota_resuelto.cs#L28) | Imprime `"Eres menor de edad."`. |
| [29](retos/r01_mayor_edad_nota_resuelto.cs#L29) | Muestra sin cambiar de línea `"Ingrese su promedio acumulado: "`. |
| [30](retos/r01_mayor_edad_nota_resuelto.cs#L30) | Lee el siguiente dato y lo convierte a número para `promedio`. |
| [31](retos/r01_mayor_edad_nota_resuelto.cs#L31) | Toma esta rama si `promedio >= 70` se cumple. |
| [32](retos/r01_mayor_edad_nota_resuelto.cs#L32) | Imprime `"Aprobado."`. |
| [33](retos/r01_mayor_edad_nota_resuelto.cs#L33) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [34](retos/r01_mayor_edad_nota_resuelto.cs#L34) | Imprime `"Reprobado."`. |
| [35](retos/r01_mayor_edad_nota_resuelto.cs#L35) | Imprime `"\nFicha Universitaria Interactiva"`. |
| [36](retos/r01_mayor_edad_nota_resuelto.cs#L36) | Imprime `$"Nombre: {nombre}"`. |
| [37](retos/r01_mayor_edad_nota_resuelto.cs#L37) | Imprime `$"Edad: {edad}"`. |
| [38](retos/r01_mayor_edad_nota_resuelto.cs#L38) | Imprime `$"Promedio acumulado: {promedio:g6}"`. |
| [39](retos/r01_mayor_edad_nota_resuelto.cs#L39) | Imprime `$"Edad en 5 anios: {edad + 5}"`. |

## [r02_rangos_notas_resuelto.cs](retos/r02_rangos_notas_resuelto.cs)

Evalúa la edad y la calificación antes de imprimir la ficha.
[Original C++](../../Aprendiendo-Cplusplus/03_Condicionales/retos/r02_rangos_notas_resuelto.cpp).

**Enunciado original (C++):**

> Siguiente Reto: Rangos y condiciones compuestas (else if, &&)
> 
> En la vida real las notas universitarias no son solo aprobado/reprobado, tienen rangos y validaciones.
> Mejora el bloque del promedio usando else if y operadores lógicos:
> Si el promedio es mayor a 100 o menor a 0, imprime: Error: Promedio invalido.
> Si está entre 90 y 100, imprime: Excelente - Calificacion A. (Usa el operador AND: &&).
> Si está entre 80 y 89.9, imprime: Muy Bueno - Calificacion B.
> Si está entre 70 y 79.9, imprime: Bueno - Calificacion C.
> Si es menor a 70, imprime: Reprobado - Calificacion F.
> Prueba escribir esa estructura if / else if / else cuidando los paréntesis y las minúsculas.

**Comprobación:** salida cotejada con C++. Entrada: `Ana 18 70`. Última línea observada: `Edad en 5 anios: 23`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r02_rangos_notas_resuelto.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r02_rangos_notas_resuelto.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r02_rangos_notas_resuelto.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r02_rangos_notas_resuelto.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r02_rangos_notas_resuelto.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r02_rangos_notas_resuelto.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r02_rangos_notas_resuelto.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r02_rangos_notas_resuelto.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r02_rangos_notas_resuelto.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r02_rangos_notas_resuelto.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r02_rangos_notas_resuelto.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r02_rangos_notas_resuelto.cs#L21) | Muestra sin cambiar de línea `"Ingrese su nombre: "`. |
| [22](retos/r02_rangos_notas_resuelto.cs#L22) | Lee el siguiente dato para `nombre`. |
| [23](retos/r02_rangos_notas_resuelto.cs#L23) | Muestra sin cambiar de línea `"Ingrese su edad: "`. |
| [24](retos/r02_rangos_notas_resuelto.cs#L24) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [25](retos/r02_rangos_notas_resuelto.cs#L25) | Toma esta rama si `edad >= 18` se cumple. |
| [26](retos/r02_rangos_notas_resuelto.cs#L26) | Imprime `"Estado: Mayor de edad."`. |
| [27](retos/r02_rangos_notas_resuelto.cs#L27) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [28](retos/r02_rangos_notas_resuelto.cs#L28) | Imprime `"Eres menor de edad."`. |
| [29](retos/r02_rangos_notas_resuelto.cs#L29) | Muestra sin cambiar de línea `"Ingrese su promedio acumulado: "`. |
| [30](retos/r02_rangos_notas_resuelto.cs#L30) | Lee el siguiente dato y lo convierte a número para `promedio`. |
| [31](retos/r02_rangos_notas_resuelto.cs#L31) | Toma esta rama si `promedio < 0 \|\| promedio > 100` se cumple. |
| [32](retos/r02_rangos_notas_resuelto.cs#L32) | Imprime `"Error: Promedio invalido."`. |
| [33](retos/r02_rangos_notas_resuelto.cs#L33) | Toma esta rama si `if (promedio >= 90)` se cumple. |
| [34](retos/r02_rangos_notas_resuelto.cs#L34) | Imprime `"Excelente - Calificacion A."`. |
| [35](retos/r02_rangos_notas_resuelto.cs#L35) | Toma esta rama si `if (promedio >= 80)` se cumple. |
| [36](retos/r02_rangos_notas_resuelto.cs#L36) | Imprime `"Muy Bueno - Calificacion B."`. |
| [37](retos/r02_rangos_notas_resuelto.cs#L37) | Toma esta rama si `if (promedio >= 70)` se cumple. |
| [38](retos/r02_rangos_notas_resuelto.cs#L38) | Imprime `"Bueno - Calificacion C."`. |
| [39](retos/r02_rangos_notas_resuelto.cs#L39) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [40](retos/r02_rangos_notas_resuelto.cs#L40) | Imprime `"Reprobado - Calificacion F."`. |
| [41](retos/r02_rangos_notas_resuelto.cs#L41) | Imprime `"\nFicha Universitaria Interactiva"`. |
| [42](retos/r02_rangos_notas_resuelto.cs#L42) | Imprime `$"Nombre: {nombre}"`. |
| [43](retos/r02_rangos_notas_resuelto.cs#L43) | Imprime `$"Edad: {edad}"`. |
| [44](retos/r02_rangos_notas_resuelto.cs#L44) | Imprime `$"Promedio acumulado: {promedio:g6}"`. |
| [45](retos/r02_rangos_notas_resuelto.cs#L45) | Imprime `$"Edad en 5 anios: {edad + 5}"`. |

## [r03_dia_semana.cs](retos/r03_dia_semana.cs)

Asocia los números del 1 al 7 con los días de la semana.
[Original C++](../../Aprendiendo-Cplusplus/03_Condicionales/retos/r03_dia_semana.cpp).

**Enunciado original (C++):**

> RETO r03 - "Dia de la semana con switch"
> Escribe un programa que:
> 1. Pida un numero del 1 al 7.
> 2. Use switch para mostrar el dia correspondiente:
> case 1: "Lunes", case 2: "Martes", ... case 7: "Domingo".
> 3. En default muestre "Dia invalido".
> Pistas: recuerda el break en cada case.

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `1`. Última línea observada: `Dia (1-7): Lunes`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r03_dia_semana.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r03_dia_semana.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [6](retos/r03_dia_semana.cs#L6) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [7](retos/r03_dia_semana.cs#L7) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](retos/r03_dia_semana.cs#L9) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [11](retos/r03_dia_semana.cs#L11) | Lee una línea completa para `linea`. |
| [12](retos/r03_dia_semana.cs#L12) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [13](retos/r03_dia_semana.cs#L13) | Guarda la palabra al final de la cola para una lectura posterior. |
| [15](retos/r03_dia_semana.cs#L15) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [18](retos/r03_dia_semana.cs#L18) | Muestra sin cambiar de línea `"Dia (1-7): "`. |
| [19](retos/r03_dia_semana.cs#L19) | Lee el siguiente dato y lo convierte a número para `dia`. |
| [20](retos/r03_dia_semana.cs#L20) | Selecciona `switch (dia)` dentro de las alternativas del menú o de la clasificación. |
| [22](retos/r03_dia_semana.cs#L22) | Selecciona `case 1` dentro de las alternativas del menú o de la clasificación. |
| [23](retos/r03_dia_semana.cs#L23) | Imprime `"Lunes"`. |
| [24](retos/r03_dia_semana.cs#L24) | Sale del ciclo o de la alternativa actual. |
| [25](retos/r03_dia_semana.cs#L25) | Selecciona `case 2` dentro de las alternativas del menú o de la clasificación. |
| [26](retos/r03_dia_semana.cs#L26) | Imprime `"Martes"`. |
| [27](retos/r03_dia_semana.cs#L27) | Sale del ciclo o de la alternativa actual. |
| [28](retos/r03_dia_semana.cs#L28) | Selecciona `case 3` dentro de las alternativas del menú o de la clasificación. |
| [29](retos/r03_dia_semana.cs#L29) | Imprime `"Miercoles"`. |
| [30](retos/r03_dia_semana.cs#L30) | Sale del ciclo o de la alternativa actual. |
| [31](retos/r03_dia_semana.cs#L31) | Selecciona `case 4` dentro de las alternativas del menú o de la clasificación. |
| [32](retos/r03_dia_semana.cs#L32) | Imprime `"Jueves"`. |
| [33](retos/r03_dia_semana.cs#L33) | Sale del ciclo o de la alternativa actual. |
| [34](retos/r03_dia_semana.cs#L34) | Selecciona `case 5` dentro de las alternativas del menú o de la clasificación. |
| [35](retos/r03_dia_semana.cs#L35) | Imprime `"Viernes"`. |
| [36](retos/r03_dia_semana.cs#L36) | Sale del ciclo o de la alternativa actual. |
| [37](retos/r03_dia_semana.cs#L37) | Selecciona `case 6` dentro de las alternativas del menú o de la clasificación. |
| [38](retos/r03_dia_semana.cs#L38) | Imprime `"Sabado"`. |
| [39](retos/r03_dia_semana.cs#L39) | Sale del ciclo o de la alternativa actual. |
| [40](retos/r03_dia_semana.cs#L40) | Selecciona `case 7` dentro de las alternativas del menú o de la clasificación. |
| [41](retos/r03_dia_semana.cs#L41) | Imprime `"Domingo"`. |
| [42](retos/r03_dia_semana.cs#L42) | Sale del ciclo o de la alternativa actual. |
| [43](retos/r03_dia_semana.cs#L43) | Selecciona `default` dentro de las alternativas del menú o de la clasificación. |
| [44](retos/r03_dia_semana.cs#L44) | Imprime `"Dia invalido"`. |
| [45](retos/r03_dia_semana.cs#L45) | Sale del ciclo o de la alternativa actual. |
