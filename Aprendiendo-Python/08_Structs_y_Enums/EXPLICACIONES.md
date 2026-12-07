# Registros y enumeraciones: lectura de los programas en Python

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [enum_dias.py](ejemplos/enum_dias.py)

Una enumeración relaciona cada nombre de día con un entero que empieza en cero.
[Original C++](../../Aprendiendo-Cplusplus/08_Structs_y_Enums/ejemplos/enum_dias.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Entre semana`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/enum_dias.py#L2) | Carga `from enum import IntEnum` para usar sus funciones o tipos en este archivo. |
| [4](ejemplos/enum_dias.py#L4) | Define `class Dia(IntEnum)`: agrupa los datos o comportamientos que se usarán juntos. |
| [5](ejemplos/enum_dias.py#L5) | Guarda `0` en `LUNES`. |
| [6](ejemplos/enum_dias.py#L6) | Guarda `1` en `MARTES`. |
| [7](ejemplos/enum_dias.py#L7) | Guarda `2` en `MIERCOLES`. |
| [8](ejemplos/enum_dias.py#L8) | Guarda `3` en `JUEVES`. |
| [9](ejemplos/enum_dias.py#L9) | Guarda `4` en `VIERNES`. |
| [10](ejemplos/enum_dias.py#L10) | Guarda `5` en `SABADO`. |
| [11](ejemplos/enum_dias.py#L11) | Guarda `6` en `DOMINGO`. |
| [13](ejemplos/enum_dias.py#L13) | Guarda `Dia.MIERCOLES` en `hoy`. |
| [14](ejemplos/enum_dias.py#L14) | Imprime `f"Valor interno de MIERCOLES: {hoy.value}"`. |
| [15](ejemplos/enum_dias.py#L15) | Toma esta rama si `hoy == Dia.LUNES` se cumple. |
| [16](ejemplos/enum_dias.py#L16) | Imprime `"Uf, lunes"`. |
| [17](ejemplos/enum_dias.py#L17) | Toma esta rama si `hoy >= Dia.SABADO` se cumple. |
| [18](ejemplos/enum_dias.py#L18) | Imprime `"Es fin de semana"`. |
| [19](ejemplos/enum_dias.py#L19) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [20](ejemplos/enum_dias.py#L20) | Imprime `"Entre semana"`. |

## [struct_estudiante.py](ejemplos/struct_estudiante.py)

Agrupa nombre, edad y promedio en un registro para cada estudiante.
[Original C++](../../Aprendiendo-Cplusplus/08_Structs_y_Enums/ejemplos/struct_estudiante.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Estudiante 2: Ana (19 anos, promedio 9.2)`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/struct_estudiante.py#L2) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [4](ejemplos/struct_estudiante.py#L4) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |
| [5](ejemplos/struct_estudiante.py#L5) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](ejemplos/struct_estudiante.py#L6) | Completa la definición con `nombre: str`. |
| [7](ejemplos/struct_estudiante.py#L7) | Completa la definición con `edad: int`. |
| [8](ejemplos/struct_estudiante.py#L8) | Completa la definición con `promedio: float`. |
| [10](ejemplos/struct_estudiante.py#L10) | Guarda `Estudiante("Cristian", 20, 8.5)` en `e1`. |
| [11](ejemplos/struct_estudiante.py#L11) | Guarda `Estudiante("Ana", 19, 9.2)` en `e2`. |
| [12](ejemplos/struct_estudiante.py#L12) | Toma un elemento por vuelta según `for indice, estudiante in enumerate([e1, e2], start=1)`. |
| [13](ejemplos/struct_estudiante.py#L13) | Imprime `f"Estudiante {indice}: {estudiante.nombre} ({estudiante.edad} anos, promedio {estudiante.promedio:.6g})"`. |

## [r01_registro_curso.py](retos/r01_registro_curso.py)

Un curso guarda sus tres datos y se aprueba a partir de 70.
[Original C++](../../Aprendiendo-Cplusplus/08_Structs_y_Enums/retos/r01_registro_curso.cpp).

**Enunciado original (C++):**

> RETO r01 - "Registro de un curso con struct"
> Escribe un programa que:
> 1. Defina un struct Curso { string nombre; int creditos; float nota; }.
> 2. En main, pida los datos de UN curso y guardelos en el struct.
> 3. Muestre los datos y si esta aprobado (nota >= 70).
> Pistas: acceso con punto: curso.nombre = ...;

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `Calculo I ↵ 4 70`. Última línea observada: `Aprobado`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r01_registro_curso.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r01_registro_curso.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r01_registro_curso.py#L7) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [9](retos/r01_registro_curso.py#L9) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |
| [10](retos/r01_registro_curso.py#L10) | Define `class Curso`: agrupa los datos o comportamientos que se usarán juntos. |
| [11](retos/r01_registro_curso.py#L11) | Completa la definición con `nombre: str`. |
| [12](retos/r01_registro_curso.py#L12) | Completa la definición con `creditos: int`. |
| [13](retos/r01_registro_curso.py#L13) | Completa la definición con `nota: float`. |
| [15](retos/r01_registro_curso.py#L15) | Lee una línea completa para `nombre`. |
| [16](retos/r01_registro_curso.py#L16) | Muestra sin cambiar de línea `"Creditos: "`. |
| [17](retos/r01_registro_curso.py#L17) | Lee el siguiente dato y lo convierte a número para `creditos`. |
| [18](retos/r01_registro_curso.py#L18) | Muestra sin cambiar de línea `"Nota: "`. |
| [19](retos/r01_registro_curso.py#L19) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [20](retos/r01_registro_curso.py#L20) | Guarda `Curso(nombre, creditos, nota)` en `curso`. |
| [21](retos/r01_registro_curso.py#L21) | Imprime `f"{curso.nombre} \| Creditos: {curso.creditos} \| Nota: {curso.nota:.6g}"`. |
| [22](retos/r01_registro_curso.py#L22) | Imprime `"Aprobado" if curso.nota >= 70 else "Reprobado"`. |

## [r02_grupo_estudiantes.py](retos/r02_grupo_estudiantes.py)

Tras leer tres estudiantes, conserva el primero en caso de empate en la mayor nota.
[Original C++](../../Aprendiendo-Cplusplus/08_Structs_y_Enums/retos/r02_grupo_estudiantes.cpp).

**Enunciado original (C++):**

> RETO r02 - "Grupo de estudiantes"
> Escribe un programa que:
> 1. Defina un struct Estudiante { string nombre; float nota; }.
> 2. Cree un arreglo de 3 estudiantes.
> 3. Con un for pida el nombre y la nota de cada uno.
> 4. Calcule el promedio del grupo y muestre quien tiene la mayor nota.
> Pistas:
> Estudiante grupo[3];
> for (int i = 0; i < 3; i++) { cin >> grupo[i].nombre >> grupo[i].nota; }

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `Ana 90 Luis 90 Sol 60`. Última línea observada: `Mayor nota: Ana`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r02_grupo_estudiantes.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r02_grupo_estudiantes.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r02_grupo_estudiantes.py#L7) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [9](retos/r02_grupo_estudiantes.py#L9) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |
| [10](retos/r02_grupo_estudiantes.py#L10) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [11](retos/r02_grupo_estudiantes.py#L11) | Completa la definición con `nombre: str`. |
| [12](retos/r02_grupo_estudiantes.py#L12) | Completa la definición con `nota: float`. |
| [14](retos/r02_grupo_estudiantes.py#L14) | Guarda `[]` en `grupo`. |
| [15](retos/r02_grupo_estudiantes.py#L15) | Recorre `i in range(3)`; el límite final de `range` queda fuera del recorrido. |
| [16](retos/r02_grupo_estudiantes.py#L16) | Muestra sin cambiar de línea `"Nombre: "`. |
| [17](retos/r02_grupo_estudiantes.py#L17) | Lee el siguiente dato para `nombre`. |
| [18](retos/r02_grupo_estudiantes.py#L18) | Muestra sin cambiar de línea `"Nota: "`. |
| [19](retos/r02_grupo_estudiantes.py#L19) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [20](retos/r02_grupo_estudiantes.py#L20) | Ejecuta `grupo.append(Estudiante(nombre, nota))` con los valores disponibles en este punto. |
| [21](retos/r02_grupo_estudiantes.py#L21) | Guarda `grupo[0]` en `mayor`. |
| [22](retos/r02_grupo_estudiantes.py#L22) | Guarda `0.0` en `suma`. |
| [23](retos/r02_grupo_estudiantes.py#L23) | Toma un elemento por vuelta según `for estudiante in grupo`. |
| [24](retos/r02_grupo_estudiantes.py#L24) | Añade al valor anterior de `suma` la expresión `estudiante.nota`. |
| [25](retos/r02_grupo_estudiantes.py#L25) | Toma esta rama si `estudiante.nota > mayor.nota` se cumple. |
| [26](retos/r02_grupo_estudiantes.py#L26) | Guarda `estudiante` en `mayor`. |
| [27](retos/r02_grupo_estudiantes.py#L27) | Imprime `f"Promedio: {suma / len(grupo):.6g}"`. |
| [28](retos/r02_grupo_estudiantes.py#L28) | Imprime `f"Mayor nota: {mayor.nombre}"`. |

## [r03_menu_enum.py](retos/r03_menu_enum.py)

Los valores de la enumeración corresponden a las cuatro opciones del menú.
[Original C++](../../Aprendiendo-Cplusplus/08_Structs_y_Enums/retos/r03_menu_enum.cpp).

**Enunciado original (C++):**

> RETO r03 - "Menu con enum"
> Escribe un programa que:
> 1. Defina un enum Opcion { LISTAR, AGREGAR, ELIMINAR, SALIR }.
> 2. En un do-while muestre un menu de 4 opciones numeradas (1-4).
> 3. Lea la opcion, conviertala al enum con un static_cast y muestre un
> mensaje segun el caso (p.ej. case LISTAR: "Mostrando lista...").
> 4. Salga cuando la opcion sea SALIR.
> Pistas:
> switch (opcionEnum) { case LISTAR ... case SALIR return 0; }

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `0 1 2 3 4`. Última línea observada: `Opcion: Hasta luego`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r03_menu_enum.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r03_menu_enum.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r03_menu_enum.py#L7) | Carga `from enum import IntEnum` para usar sus funciones o tipos en este archivo. |
| [9](retos/r03_menu_enum.py#L9) | Define `class Opcion(IntEnum)`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](retos/r03_menu_enum.py#L10) | Guarda `1` en `LISTAR`. |
| [11](retos/r03_menu_enum.py#L11) | Guarda `2` en `AGREGAR`. |
| [12](retos/r03_menu_enum.py#L12) | Guarda `3` en `ELIMINAR`. |
| [13](retos/r03_menu_enum.py#L13) | Guarda `4` en `SALIR`. |
| [15](retos/r03_menu_enum.py#L15) | Repite el bloque mientras `True` se cumple. |
| [16](retos/r03_menu_enum.py#L16) | Imprime `"1. Listar  2. Agregar  3. Eliminar  4. Salir"`. |
| [17](retos/r03_menu_enum.py#L17) | Muestra sin cambiar de línea `"Opcion: "`. |
| [18](retos/r03_menu_enum.py#L18) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [19](retos/r03_menu_enum.py#L19) | Toma esta rama si `numero == Opcion.LISTAR` se cumple. |
| [20](retos/r03_menu_enum.py#L20) | Imprime `"Mostrando lista..."`. |
| [21](retos/r03_menu_enum.py#L21) | Toma esta rama si `numero == Opcion.AGREGAR` se cumple. |
| [22](retos/r03_menu_enum.py#L22) | Imprime `"Agregando..."`. |
| [23](retos/r03_menu_enum.py#L23) | Toma esta rama si `numero == Opcion.ELIMINAR` se cumple. |
| [24](retos/r03_menu_enum.py#L24) | Imprime `"Eliminando..."`. |
| [25](retos/r03_menu_enum.py#L25) | Toma esta rama si `numero == Opcion.SALIR` se cumple. |
| [26](retos/r03_menu_enum.py#L26) | Imprime `"Hasta luego"`. |
| [27](retos/r03_menu_enum.py#L27) | Sale del ciclo o de la alternativa actual. |
| [28](retos/r03_menu_enum.py#L28) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [29](retos/r03_menu_enum.py#L29) | Imprime `"Opcion invalida"`. |
