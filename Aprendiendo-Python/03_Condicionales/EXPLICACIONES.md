# Condicionales: lectura de los programas en Python

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [ejemplo_if_else.py](ejemplos/ejemplo_if_else.py)

Evalúa primero el intervalo válido y después los umbrales de la nota.
[Original C++](../../Aprendiendo-Cplusplus/03_Condicionales/ejemplos/ejemplo_if_else.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `-1`. Última línea observada: `Ingresa tu nota (0-100): Error: nota invalida`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/ejemplo_if_else.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ejemplos/ejemplo_if_else.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](ejemplos/ejemplo_if_else.py#L7) | Muestra sin cambiar de línea `"Ingresa tu nota (0-100): "`. |
| [8](ejemplos/ejemplo_if_else.py#L8) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [9](ejemplos/ejemplo_if_else.py#L9) | Toma esta rama si `not 0 <= nota <= 100` se cumple. |
| [10](ejemplos/ejemplo_if_else.py#L10) | Imprime `"Error: nota invalida"`. |
| [11](ejemplos/ejemplo_if_else.py#L11) | Toma esta rama si `nota >= 90` se cumple. |
| [12](ejemplos/ejemplo_if_else.py#L12) | Imprime `"Excelente (A)"`. |
| [13](ejemplos/ejemplo_if_else.py#L13) | Toma esta rama si `nota >= 70` se cumple. |
| [14](ejemplos/ejemplo_if_else.py#L14) | Imprime `"Aprobado (C)"`. |
| [15](ejemplos/ejemplo_if_else.py#L15) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [16](ejemplos/ejemplo_if_else.py#L16) | Imprime `"Reprobado (F)"`. |

## [ejemplo_switch_menu.py](ejemplos/ejemplo_switch_menu.py)

Ejecuta una sola opción del menú, incluido el caso inválido.
[Original C++](../../Aprendiendo-Cplusplus/03_Condicionales/ejemplos/ejemplo_switch_menu.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `1`. Última línea observada: `Elija una opcion: Mostrando notas...`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/ejemplo_switch_menu.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ejemplos/ejemplo_switch_menu.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](ejemplos/ejemplo_switch_menu.py#L7) | Imprime `"1. Ver notas"`. |
| [8](ejemplos/ejemplo_switch_menu.py#L8) | Imprime `"2. Ver horario"`. |
| [9](ejemplos/ejemplo_switch_menu.py#L9) | Imprime `"3. Salir"`. |
| [10](ejemplos/ejemplo_switch_menu.py#L10) | Muestra sin cambiar de línea `"Elija una opcion: "`. |
| [11](ejemplos/ejemplo_switch_menu.py#L11) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [12](ejemplos/ejemplo_switch_menu.py#L12) | Selecciona `match opcion` dentro de las alternativas del menú o de la clasificación. |
| [13](ejemplos/ejemplo_switch_menu.py#L13) | Selecciona `case 1` dentro de las alternativas del menú o de la clasificación. |
| [14](ejemplos/ejemplo_switch_menu.py#L14) | Imprime `"Mostrando notas..."`. |
| [15](ejemplos/ejemplo_switch_menu.py#L15) | Selecciona `case 2` dentro de las alternativas del menú o de la clasificación. |
| [16](ejemplos/ejemplo_switch_menu.py#L16) | Imprime `"Mostrando horario..."`. |
| [17](ejemplos/ejemplo_switch_menu.py#L17) | Selecciona `case 3` dentro de las alternativas del menú o de la clasificación. |
| [18](ejemplos/ejemplo_switch_menu.py#L18) | Imprime `"Hasta luego"`. |
| [19](ejemplos/ejemplo_switch_menu.py#L19) | Selecciona `case _` dentro de las alternativas del menú o de la clasificación. |
| [20](ejemplos/ejemplo_switch_menu.py#L20) | Imprime `"Opcion invalida"`. |

## [ejemplo_ternario.py](ejemplos/ejemplo_ternario.py)

Elige entre dos textos con una expresión condicional.
[Original C++](../../Aprendiendo-Cplusplus/03_Condicionales/ejemplos/ejemplo_ternario.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `60`. Última línea observada: `Nota: Estado: Aprobado`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/ejemplo_ternario.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ejemplos/ejemplo_ternario.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](ejemplos/ejemplo_ternario.py#L7) | Muestra sin cambiar de línea `"Nota: "`. |
| [8](ejemplos/ejemplo_ternario.py#L8) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [9](ejemplos/ejemplo_ternario.py#L9) | Guarda `"Aprobado" if nota >= 60 else "Reprobado"` en `estado`. |
| [10](ejemplos/ejemplo_ternario.py#L10) | Imprime `f"Estado: {estado}"`. |

## [r01_mayor_edad_nota_resuelto.py](retos/r01_mayor_edad_nota_resuelto.py)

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
| [2](retos/r01_mayor_edad_nota_resuelto.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r01_mayor_edad_nota_resuelto.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r01_mayor_edad_nota_resuelto.py#L7) | Muestra sin cambiar de línea `"Ingrese su nombre: "`. |
| [8](retos/r01_mayor_edad_nota_resuelto.py#L8) | Lee el siguiente dato para `nombre`. |
| [9](retos/r01_mayor_edad_nota_resuelto.py#L9) | Muestra sin cambiar de línea `"Ingrese su edad: "`. |
| [10](retos/r01_mayor_edad_nota_resuelto.py#L10) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [11](retos/r01_mayor_edad_nota_resuelto.py#L11) | Toma esta rama si `edad >= 18` se cumple. |
| [12](retos/r01_mayor_edad_nota_resuelto.py#L12) | Imprime `"Estado: Mayor de edad."`. |
| [13](retos/r01_mayor_edad_nota_resuelto.py#L13) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [14](retos/r01_mayor_edad_nota_resuelto.py#L14) | Imprime `"Eres menor de edad."`. |
| [15](retos/r01_mayor_edad_nota_resuelto.py#L15) | Muestra sin cambiar de línea `"Ingrese su promedio acumulado: "`. |
| [16](retos/r01_mayor_edad_nota_resuelto.py#L16) | Lee el siguiente dato y lo convierte a número para `promedio`. |
| [17](retos/r01_mayor_edad_nota_resuelto.py#L17) | Toma esta rama si `promedio >= 70` se cumple. |
| [18](retos/r01_mayor_edad_nota_resuelto.py#L18) | Imprime `"Aprobado."`. |
| [19](retos/r01_mayor_edad_nota_resuelto.py#L19) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [20](retos/r01_mayor_edad_nota_resuelto.py#L20) | Imprime `"Reprobado."`. |
| [21](retos/r01_mayor_edad_nota_resuelto.py#L21) | Imprime `"\nFicha Universitaria Interactiva"`. |
| [22](retos/r01_mayor_edad_nota_resuelto.py#L22) | Imprime `f"Nombre: {nombre}"`. |
| [23](retos/r01_mayor_edad_nota_resuelto.py#L23) | Imprime `f"Edad: {edad}"`. |
| [24](retos/r01_mayor_edad_nota_resuelto.py#L24) | Imprime `f"Promedio acumulado: {promedio:.6g}"`. |
| [25](retos/r01_mayor_edad_nota_resuelto.py#L25) | Imprime `f"Edad en 5 anios: {edad + 5}"`. |

## [r02_rangos_notas_resuelto.py](retos/r02_rangos_notas_resuelto.py)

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
| [2](retos/r02_rangos_notas_resuelto.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r02_rangos_notas_resuelto.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r02_rangos_notas_resuelto.py#L7) | Muestra sin cambiar de línea `"Ingrese su nombre: "`. |
| [8](retos/r02_rangos_notas_resuelto.py#L8) | Lee el siguiente dato para `nombre`. |
| [9](retos/r02_rangos_notas_resuelto.py#L9) | Muestra sin cambiar de línea `"Ingrese su edad: "`. |
| [10](retos/r02_rangos_notas_resuelto.py#L10) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [11](retos/r02_rangos_notas_resuelto.py#L11) | Toma esta rama si `edad >= 18` se cumple. |
| [12](retos/r02_rangos_notas_resuelto.py#L12) | Imprime `"Estado: Mayor de edad."`. |
| [13](retos/r02_rangos_notas_resuelto.py#L13) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [14](retos/r02_rangos_notas_resuelto.py#L14) | Imprime `"Eres menor de edad."`. |
| [15](retos/r02_rangos_notas_resuelto.py#L15) | Muestra sin cambiar de línea `"Ingrese su promedio acumulado: "`. |
| [16](retos/r02_rangos_notas_resuelto.py#L16) | Lee el siguiente dato y lo convierte a número para `promedio`. |
| [17](retos/r02_rangos_notas_resuelto.py#L17) | Toma esta rama si `promedio < 0 or promedio > 100` se cumple. |
| [18](retos/r02_rangos_notas_resuelto.py#L18) | Imprime `"Error: Promedio invalido."`. |
| [19](retos/r02_rangos_notas_resuelto.py#L19) | Toma esta rama si `promedio >= 90` se cumple. |
| [20](retos/r02_rangos_notas_resuelto.py#L20) | Imprime `"Excelente - Calificacion A."`. |
| [21](retos/r02_rangos_notas_resuelto.py#L21) | Toma esta rama si `promedio >= 80` se cumple. |
| [22](retos/r02_rangos_notas_resuelto.py#L22) | Imprime `"Muy Bueno - Calificacion B."`. |
| [23](retos/r02_rangos_notas_resuelto.py#L23) | Toma esta rama si `promedio >= 70` se cumple. |
| [24](retos/r02_rangos_notas_resuelto.py#L24) | Imprime `"Bueno - Calificacion C."`. |
| [25](retos/r02_rangos_notas_resuelto.py#L25) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [26](retos/r02_rangos_notas_resuelto.py#L26) | Imprime `"Reprobado - Calificacion F."`. |
| [27](retos/r02_rangos_notas_resuelto.py#L27) | Imprime `"\nFicha Universitaria Interactiva"`. |
| [28](retos/r02_rangos_notas_resuelto.py#L28) | Imprime `f"Nombre: {nombre}"`. |
| [29](retos/r02_rangos_notas_resuelto.py#L29) | Imprime `f"Edad: {edad}"`. |
| [30](retos/r02_rangos_notas_resuelto.py#L30) | Imprime `f"Promedio acumulado: {promedio:.6g}"`. |
| [31](retos/r02_rangos_notas_resuelto.py#L31) | Imprime `f"Edad en 5 anios: {edad + 5}"`. |

## [r03_dia_semana.py](retos/r03_dia_semana.py)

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
| [2](retos/r03_dia_semana.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r03_dia_semana.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r03_dia_semana.py#L7) | Muestra sin cambiar de línea `"Dia (1-7): "`. |
| [8](retos/r03_dia_semana.py#L8) | Lee el siguiente dato y lo convierte a número para `dia`. |
| [9](retos/r03_dia_semana.py#L9) | Selecciona `match dia` dentro de las alternativas del menú o de la clasificación. |
| [10](retos/r03_dia_semana.py#L10) | Selecciona `case 1` dentro de las alternativas del menú o de la clasificación. |
| [11](retos/r03_dia_semana.py#L11) | Imprime `"Lunes"`. |
| [12](retos/r03_dia_semana.py#L12) | Selecciona `case 2` dentro de las alternativas del menú o de la clasificación. |
| [13](retos/r03_dia_semana.py#L13) | Imprime `"Martes"`. |
| [14](retos/r03_dia_semana.py#L14) | Selecciona `case 3` dentro de las alternativas del menú o de la clasificación. |
| [15](retos/r03_dia_semana.py#L15) | Imprime `"Miercoles"`. |
| [16](retos/r03_dia_semana.py#L16) | Selecciona `case 4` dentro de las alternativas del menú o de la clasificación. |
| [17](retos/r03_dia_semana.py#L17) | Imprime `"Jueves"`. |
| [18](retos/r03_dia_semana.py#L18) | Selecciona `case 5` dentro de las alternativas del menú o de la clasificación. |
| [19](retos/r03_dia_semana.py#L19) | Imprime `"Viernes"`. |
| [20](retos/r03_dia_semana.py#L20) | Selecciona `case 6` dentro de las alternativas del menú o de la clasificación. |
| [21](retos/r03_dia_semana.py#L21) | Imprime `"Sabado"`. |
| [22](retos/r03_dia_semana.py#L22) | Selecciona `case 7` dentro de las alternativas del menú o de la clasificación. |
| [23](retos/r03_dia_semana.py#L23) | Imprime `"Domingo"`. |
| [24](retos/r03_dia_semana.py#L24) | Selecciona `case _` dentro de las alternativas del menú o de la clasificación. |
| [25](retos/r03_dia_semana.py#L25) | Imprime `"Dia invalido"`. |
