# Registros y enumeraciones: lectura de los programas en C#

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [enum_dias.cs](ejemplos/enum_dias.cs)

Una enumeración relaciona cada nombre de día con un entero que empieza en cero.
[Original C++](../../Aprendiendo-Cplusplus/08_Structs_y_Enums/ejemplos/enum_dias.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Entre semana`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/enum_dias.cs#L2) | Habilita los tipos de `System`. |
| [4](ejemplos/enum_dias.cs#L4) | Guarda `Dia.Miercoles` en `hoy`. |
| [5](ejemplos/enum_dias.cs#L5) | Imprime `$"Valor interno de MIERCOLES: {(int)hoy}"`. |
| [6](ejemplos/enum_dias.cs#L6) | Toma esta rama si `hoy == Dia.Lunes` se cumple. |
| [7](ejemplos/enum_dias.cs#L7) | Imprime `"Uf, lunes"`. |
| [8](ejemplos/enum_dias.cs#L8) | Toma esta rama si `if (hoy >= Dia.Sabado)` se cumple. |
| [9](ejemplos/enum_dias.cs#L9) | Imprime `"Es fin de semana"`. |
| [10](ejemplos/enum_dias.cs#L10) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [11](ejemplos/enum_dias.cs#L11) | Imprime `"Entre semana"`. |
| [13](ejemplos/enum_dias.cs#L13) | Asigna nombres a las opciones numéricas para compararlas sin memorizar sus valores. |

## [struct_estudiante.cs](ejemplos/struct_estudiante.cs)

Agrupa nombre, edad y promedio en un registro para cada estudiante.
[Original C++](../../Aprendiendo-Cplusplus/08_Structs_y_Enums/ejemplos/struct_estudiante.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Estudiante 2: Ana (19 anos, promedio 9.2)`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/struct_estudiante.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/struct_estudiante.cs#L3) | Habilita los tipos de `System.Globalization`. |
| [5](ejemplos/struct_estudiante.cs#L5) | Fija el punto como separador decimal en la lectura y la impresión. |
| [7](ejemplos/struct_estudiante.cs#L7) | Guarda `new Estudiante("Cristian", 20, 8.5f)` en `e1`. |
| [8](ejemplos/struct_estudiante.cs#L8) | Guarda `new Estudiante("Ana", 19, 9.2f)` en `e2`. |
| [9](ejemplos/struct_estudiante.cs#L9) | Imprime `$"Estudiante 1: {e1.Nombre} ({e1.Edad} anos, promedio {e1.Promedio:g6})"`. |
| [10](ejemplos/struct_estudiante.cs#L10) | Imprime `$"Estudiante 2: {e2.Nombre} ({e2.Edad} anos, promedio {e2.Promedio:g6})"`. |
| [12](ejemplos/struct_estudiante.cs#L12) | Define `record struct Estudiante(string Nombre, int Edad, float Promedio)`: agrupa los datos o comportamientos que se usarán juntos. |

## [r01_registro_curso.cs](retos/r01_registro_curso.cs)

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
| [2](retos/r01_registro_curso.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r01_registro_curso.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r01_registro_curso.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r01_registro_curso.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r01_registro_curso.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r01_registro_curso.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r01_registro_curso.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r01_registro_curso.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r01_registro_curso.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r01_registro_curso.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r01_registro_curso.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r01_registro_curso.cs#L21) | Muestra sin cambiar de línea `"Curso: "`. |
| [22](retos/r01_registro_curso.cs#L22) | Lee una línea completa para `nombre`. |
| [23](retos/r01_registro_curso.cs#L23) | Muestra sin cambiar de línea `"Creditos: "`. |
| [24](retos/r01_registro_curso.cs#L24) | Lee el siguiente dato y lo convierte a número para `creditos`. |
| [25](retos/r01_registro_curso.cs#L25) | Muestra sin cambiar de línea `"Nota: "`. |
| [26](retos/r01_registro_curso.cs#L26) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [27](retos/r01_registro_curso.cs#L27) | Guarda `new Curso(nombre, creditos, nota)` en `curso`. |
| [28](retos/r01_registro_curso.cs#L28) | Imprime `$"{curso.Nombre} \| Creditos: {curso.Creditos} \| Nota: {curso.Nota:g6}"`. |
| [29](retos/r01_registro_curso.cs#L29) | Imprime `curso.Nota >= 70 ? "Aprobado" : "Reprobado"`. |
| [31](retos/r01_registro_curso.cs#L31) | Define `record struct Curso(string Nombre, int Creditos, float Nota)`: agrupa los datos o comportamientos que se usarán juntos. |

## [r02_grupo_estudiantes.cs](retos/r02_grupo_estudiantes.cs)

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
| [2](retos/r02_grupo_estudiantes.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r02_grupo_estudiantes.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r02_grupo_estudiantes.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r02_grupo_estudiantes.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r02_grupo_estudiantes.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r02_grupo_estudiantes.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r02_grupo_estudiantes.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r02_grupo_estudiantes.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r02_grupo_estudiantes.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r02_grupo_estudiantes.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r02_grupo_estudiantes.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r02_grupo_estudiantes.cs#L21) | Guarda `new Estudiante[3]` en `grupo`. |
| [22](retos/r02_grupo_estudiantes.cs#L22) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < grupo.Length; i++`. |
| [24](retos/r02_grupo_estudiantes.cs#L24) | Muestra sin cambiar de línea `"Nombre: "`. |
| [25](retos/r02_grupo_estudiantes.cs#L25) | Lee el siguiente dato para `nombre`. |
| [26](retos/r02_grupo_estudiantes.cs#L26) | Muestra sin cambiar de línea `"Nota: "`. |
| [27](retos/r02_grupo_estudiantes.cs#L27) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [28](retos/r02_grupo_estudiantes.cs#L28) | Guarda `new Estudiante(nombre, nota)` en `grupo[i]`. |
| [30](retos/r02_grupo_estudiantes.cs#L30) | Guarda `grupo[0]` en `mayor`. |
| [31](retos/r02_grupo_estudiantes.cs#L31) | Guarda `0` en `suma`. |
| [32](retos/r02_grupo_estudiantes.cs#L32) | Toma un elemento por vuelta según `foreach (Estudiante estudiante in grupo)`. |
| [34](retos/r02_grupo_estudiantes.cs#L34) | Añade al valor anterior de `suma` la expresión `estudiante.Nota`. |
| [35](retos/r02_grupo_estudiantes.cs#L35) | Toma esta rama si `(estudiante.Nota > mayor.Nota) mayor = estudiante` se cumple. |
| [37](retos/r02_grupo_estudiantes.cs#L37) | Imprime `$"Promedio: {suma / grupo.Length:g6}"`. |
| [38](retos/r02_grupo_estudiantes.cs#L38) | Imprime `$"Mayor nota: {mayor.Nombre}"`. |
| [40](retos/r02_grupo_estudiantes.cs#L40) | Define `record struct Estudiante(string Nombre, float Nota)`: agrupa los datos o comportamientos que se usarán juntos. |

## [r03_menu_enum.cs](retos/r03_menu_enum.cs)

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
| [2](retos/r03_menu_enum.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r03_menu_enum.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [6](retos/r03_menu_enum.cs#L6) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [7](retos/r03_menu_enum.cs#L7) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](retos/r03_menu_enum.cs#L9) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [11](retos/r03_menu_enum.cs#L11) | Lee una línea completa para `linea`. |
| [12](retos/r03_menu_enum.cs#L12) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [13](retos/r03_menu_enum.cs#L13) | Guarda la palabra al final de la cola para una lectura posterior. |
| [15](retos/r03_menu_enum.cs#L15) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [18](retos/r03_menu_enum.cs#L18) | Completa la definición con `Opcion opcion`. |
| [19](retos/r03_menu_enum.cs#L19) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [21](retos/r03_menu_enum.cs#L21) | Imprime `"1. Listar  2. Agregar  3. Eliminar  4. Salir"`. |
| [22](retos/r03_menu_enum.cs#L22) | Muestra sin cambiar de línea `"Opcion: "`. |
| [23](retos/r03_menu_enum.cs#L23) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [24](retos/r03_menu_enum.cs#L24) | Guarda `(Opcion)numero` en `opcion`. |
| [25](retos/r03_menu_enum.cs#L25) | Selecciona `switch (opcion)` dentro de las alternativas del menú o de la clasificación. |
| [27](retos/r03_menu_enum.cs#L27) | Selecciona `case Opcion.Listar: Console.WriteLine("Mostrando lista..."); break` dentro de las alternativas del menú o de la clasificación. |
| [28](retos/r03_menu_enum.cs#L28) | Selecciona `case Opcion.Agregar: Console.WriteLine("Agregando..."); break` dentro de las alternativas del menú o de la clasificación. |
| [29](retos/r03_menu_enum.cs#L29) | Selecciona `case Opcion.Eliminar: Console.WriteLine("Eliminando..."); break` dentro de las alternativas del menú o de la clasificación. |
| [30](retos/r03_menu_enum.cs#L30) | Selecciona `case Opcion.Salir: Console.WriteLine("Hasta luego"); break` dentro de las alternativas del menú o de la clasificación. |
| [31](retos/r03_menu_enum.cs#L31) | Selecciona `default: Console.WriteLine("Opcion invalida"); break` dentro de las alternativas del menú o de la clasificación. |
| [33](retos/r03_menu_enum.cs#L33) | Guarda `Opcion.Salir)` en `!`. |
| [35](retos/r03_menu_enum.cs#L35) | Asigna nombres a las opciones numéricas para compararlas sin memorizar sus valores. |
