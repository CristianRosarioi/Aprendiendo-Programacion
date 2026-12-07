# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [PrimerParcial.py](PrimerParcial.py)

Sigue los datos desde el mensaje «Lista de los estudiantes» hasta «LA NOTA MAYOR ES».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/PrimerParcial.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="primerparcial-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](PrimerParcial.py#L2) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [4](PrimerParcial.py#L4) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="primerparcial-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](PrimerParcial.py#L5) | Define `class Estudiantes`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](PrimerParcial.py#L6) | Guarda `""` en `str`. |
| [7](PrimerParcial.py#L7) | Guarda `""` en `str`. |
| [8](PrimerParcial.py#L8) | Guarda `""` en `str`. |
| [9](PrimerParcial.py#L9) | Guarda `0` en `int`. |
| [10](PrimerParcial.py#L10) | Guarda `""` en `str`. |
| [11](PrimerParcial.py#L11) | Guarda `0.0` en `float`. |
| [13](PrimerParcial.py#L13) | Guarda `0.0` en `notamayor`. |
| [14](PrimerParcial.py#L14) | Guarda `Estudiantes()` en `estudiante1`. |
| [15](PrimerParcial.py#L15) | Guarda `Estudiantes()` en `estudiante2`. |
| [16](PrimerParcial.py#L16) | Guarda `Estudiantes()` en `estudiante3`. |
| [17](PrimerParcial.py#L17) | Guarda `Estudiantes()` en `estudiante4`. |

<a id="primerparcial-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](PrimerParcial.py#L19) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [20](PrimerParcial.py#L20) | Las asignaciones actualizan `notamayor` del módulo y no crean otra variable local. |
| [21](PrimerParcial.py#L21) | Guarda `Estudiantes("121128", "Cristian", "Rosario", 29, 'M', 84)` en `estudiante1`. |
| [22](PrimerParcial.py#L22) | Guarda `Estudiantes("212321", "Manuel", "martinez", 36, 'M', 93)` en `estudiante2`. |
| [23](PrimerParcial.py#L23) | Guarda `Estudiantes("323651", "Madelin", "Baez", 19, 'F', 78)` en `estudiante3`. |
| [24](PrimerParcial.py#L24) | Guarda `Estudiantes("214659", "Esther", "Beltre", 18, 'F', 71)` en `estudiante4`. |
| [25](PrimerParcial.py#L25) | Imprime `"\nLista de los estudiantes:"`. |
| [26](PrimerParcial.py#L26) | Imprime `"Matricula \| Nombre \| Apellido \| Edad \| Sexo \| Nota"`. |
| [27](PrimerParcial.py#L27) | Imprime `"------------------------------------------------"`. |
| [28](PrimerParcial.py#L28) | Imprime `f"{estudiante1.matricula} \| {estudiante1.primernombre} \| {estudiante1.primerapellido} \| {estudiante1.edad…`. |
| [29](PrimerParcial.py#L29) | Imprime `f"{estudiante2.matricula} \| {estudiante2.primernombre} \| {estudiante2.primerapellido} \| {estudiante2.edad…`. |
| [30](PrimerParcial.py#L30) | Imprime `f"{estudiante3.matricula} \| {estudiante3.primernombre} \| {estudiante3.primerapellido} \| {estudiante3.edad…`. |
| [31](PrimerParcial.py#L31) | Imprime `f"{estudiante4.matricula} \| {estudiante4.primernombre} \| {estudiante4.primerapellido} \| {estudiante4.edad…`. |
| [32](PrimerParcial.py#L32) | Toma esta rama si `(estudiante1.notafinal >= estudiante2.notafinal) and (estudiante1.notafinal >= estudiante3.notafinal)) and (estudiante1.notafinal >= estudiante4.notafinal` se cumple. |
| [33](PrimerParcial.py#L33) | Guarda `estudiante1.notafinal` en `notamayor`. |
| [34](PrimerParcial.py#L34) | Toma esta rama si `(estudiante2.notafinal >= estudiante1.notafinal) and (estudiante2.notafinal >= estudiante3.notafinal)) and (estudiante2.notafinal >= estudiante4.notafinal` se cumple. |
| [35](PrimerParcial.py#L35) | Guarda `estudiante2.notafinal` en `notamayor`. |
| [36](PrimerParcial.py#L36) | Toma esta rama si `(estudiante3.notafinal >= estudiante1.notafinal) and (estudiante3.notafinal >= estudiante2.notafinal)) and (estudiante3.notafinal >= estudiante4.notafinal` se cumple. |
| [37](PrimerParcial.py#L37) | Guarda `estudiante3.notafinal` en `notamayor`. |
| [38](PrimerParcial.py#L38) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [39](PrimerParcial.py#L39) | Guarda `estudiante4.notafinal` en `notamayor`. |
| [40](PrimerParcial.py#L40) | Imprime `f"\nLA NOTA MAYOR ES: {notamayor:.6g}"`. |
| [41](PrimerParcial.py#L41) | Termina aquí la función y devuelve `0`. |

<a id="primerparcial-l43"></a>

| Línea | Qué hace |
|---:|---|
| [43](PrimerParcial.py#L43) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [44](PrimerParcial.py#L44) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [PrimerParcial3.0.py](PrimerParcial3.0.py)

Sigue los datos desde el mensaje «Lista de los estudiantes» hasta «LA NOTA MAYOR ES».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/PrimerParcial3.0.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="primerparcial30-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](PrimerParcial3.0.py#L2) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [4](PrimerParcial3.0.py#L4) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="primerparcial30-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](PrimerParcial3.0.py#L5) | Define `class Estudiantes`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](PrimerParcial3.0.py#L6) | Guarda `""` en `str`. |
| [7](PrimerParcial3.0.py#L7) | Guarda `""` en `str`. |
| [8](PrimerParcial3.0.py#L8) | Guarda `""` en `str`. |
| [9](PrimerParcial3.0.py#L9) | Guarda `0` en `int`. |
| [10](PrimerParcial3.0.py#L10) | Guarda `""` en `str`. |
| [11](PrimerParcial3.0.py#L11) | Guarda `0.0` en `float`. |

<a id="primerparcial30-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](PrimerParcial3.0.py#L13) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](PrimerParcial3.0.py#L14) | Guarda `Estudiantes("121128", "Cristian", "Rosario", 29, 'M', 84)` en `estudiante1`. |
| [15](PrimerParcial3.0.py#L15) | Guarda `Estudiantes("212321", "Manuel", "Martinez", 36, 'M', 93)` en `estudiante2`. |
| [16](PrimerParcial3.0.py#L16) | Guarda `Estudiantes("323651", "Madelin", "Baez", 19, 'F', 78)` en `estudiante3`. |
| [17](PrimerParcial3.0.py#L17) | Guarda `Estudiantes("214659", "Esther", "Beltre", 18, 'F', 71)` en `estudiante4`. |
| [18](PrimerParcial3.0.py#L18) | Guarda `0.0` en `notamayor`. |
| [19](PrimerParcial3.0.py#L19) | Imprime `"\nLista de los estudiantes:\n"`. |
| [20](PrimerParcial3.0.py#L20) | Imprime `"+------------+---------------+---------------+--------+--------+----------+"`. |
| [21](PrimerParcial3.0.py#L21) | Imprime `f"\| {"Matricula":<10} \| {"Nombre":<13} \| {"Apellido":<13} \| {"Edad":<6} \| {"Sexo":<6} \| {"Nota":<8} \|"`. |
| [22](PrimerParcial3.0.py#L22) | Imprime `"+------------+---------------+---------------+--------+--------+----------+"`. |
| [23](PrimerParcial3.0.py#L23) | Imprime `f"\| {estudiante1.matricula:<10} \| {estudiante1.primernombre:<13} \| {estudiante1.primerapellido:<13} \| {es…`. |
| [24](PrimerParcial3.0.py#L24) | Imprime `f"\| {estudiante2.matricula:<10} \| {estudiante2.primernombre:<13} \| {estudiante2.primerapellido:<13} \| {es…`. |
| [25](PrimerParcial3.0.py#L25) | Imprime `f"\| {estudiante3.matricula:<10} \| {estudiante3.primernombre:<13} \| {estudiante3.primerapellido:<13} \| {es…`. |
| [26](PrimerParcial3.0.py#L26) | Imprime `f"\| {estudiante4.matricula:<10} \| {estudiante4.primernombre:<13} \| {estudiante4.primerapellido:<13} \| {es…`. |
| [27](PrimerParcial3.0.py#L27) | Imprime `"+------------+---------------+---------------+--------+--------+----------+"`. |
| [28](PrimerParcial3.0.py#L28) | Toma esta rama si `(estudiante1.notafinal >= estudiante2.notafinal) and (estudiante1.notafinal >= estudiante3.notafinal)) and (estudiante1.notafinal >= estudiante4.notafinal` se cumple. |
| [29](PrimerParcial3.0.py#L29) | Guarda `estudiante1.notafinal` en `notamayor`. |
| [30](PrimerParcial3.0.py#L30) | Toma esta rama si `(estudiante2.notafinal >= estudiante1.notafinal) and (estudiante2.notafinal >= estudiante3.notafinal)) and (estudiante2.notafinal >= estudiante4.notafinal` se cumple. |
| [31](PrimerParcial3.0.py#L31) | Guarda `estudiante2.notafinal` en `notamayor`. |
| [32](PrimerParcial3.0.py#L32) | Toma esta rama si `(estudiante3.notafinal >= estudiante1.notafinal) and (estudiante3.notafinal >= estudiante2.notafinal)) and (estudiante3.notafinal >= estudiante4.notafinal` se cumple. |
| [33](PrimerParcial3.0.py#L33) | Guarda `estudiante3.notafinal` en `notamayor`. |
| [34](PrimerParcial3.0.py#L34) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [35](PrimerParcial3.0.py#L35) | Guarda `estudiante4.notafinal` en `notamayor`. |
| [36](PrimerParcial3.0.py#L36) | Imprime `f"\nLA NOTA MAYOR ES: {notamayor:.2f}"`. |
| [37](PrimerParcial3.0.py#L37) | Termina aquí la función y devuelve `0`. |

<a id="primerparcial30-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](PrimerParcial3.0.py#L39) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [40](PrimerParcial3.0.py#L40) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [UsoArreglos.py](UsoArreglos.py)

Sigue los datos desde el mensaje «Lista de los estudiantes» hasta «LA NOTA MAYOR ES».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/UsoArreglos.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="usoarreglos-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](UsoArreglos.py#L2) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [4](UsoArreglos.py#L4) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

Líneas [5–12](UsoArreglos.py#L5): `class Estudiantes:`. Las instrucciones se repiten en [PrimerParcial3.0.py, desde la línea 5](PrimerParcial3.0.py#L5); [leer la explicación línea por línea](EXPLICACIONES.md#primerparcial30-l5).

<a id="usoarreglos-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](UsoArreglos.py#L13) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](UsoArreglos.py#L14) | Guarda `[Estudiantes() for _ in range(4)]` en `estudiantes`. |
| [16](UsoArreglos.py#L16) | Guarda `"121128"` en `estudiantes[0].matricula`. |
| [17](UsoArreglos.py#L17) | Guarda `"Cristian"` en `estudiantes[0].primernombre`. |
| [18](UsoArreglos.py#L18) | Guarda `"Rosario"` en `estudiantes[0].primerapellido`. |
| [19](UsoArreglos.py#L19) | Guarda `29` en `estudiantes[0].edad`. |
| [20](UsoArreglos.py#L20) | Guarda `'M'` en `estudiantes[0].sexo`. |
| [21](UsoArreglos.py#L21) | Guarda `84` en `estudiantes[0].notafinal`. |
| [23](UsoArreglos.py#L23) | Guarda `"212321"` en `estudiantes[1].matricula`. |
| [24](UsoArreglos.py#L24) | Guarda `"Manuel"` en `estudiantes[1].primernombre`. |
| [25](UsoArreglos.py#L25) | Guarda `"martinez"` en `estudiantes[1].primerapellido`. |
| [26](UsoArreglos.py#L26) | Guarda `36` en `estudiantes[1].edad`. |
| [27](UsoArreglos.py#L27) | Guarda `'M'` en `estudiantes[1].sexo`. |
| [28](UsoArreglos.py#L28) | Guarda `93` en `estudiantes[1].notafinal`. |
| [30](UsoArreglos.py#L30) | Guarda `"323651"` en `estudiantes[2].matricula`. |
| [31](UsoArreglos.py#L31) | Guarda `"Madelin"` en `estudiantes[2].primernombre`. |
| [32](UsoArreglos.py#L32) | Guarda `"Baez"` en `estudiantes[2].primerapellido`. |
| [33](UsoArreglos.py#L33) | Guarda `19` en `estudiantes[2].edad`. |
| [34](UsoArreglos.py#L34) | Guarda `'F'` en `estudiantes[2].sexo`. |
| [35](UsoArreglos.py#L35) | Guarda `78` en `estudiantes[2].notafinal`. |
| [37](UsoArreglos.py#L37) | Guarda `"214659"` en `estudiantes[3].matricula`. |
| [38](UsoArreglos.py#L38) | Guarda `"Esther"` en `estudiantes[3].primernombre`. |
| [39](UsoArreglos.py#L39) | Guarda `"Beltre"` en `estudiantes[3].primerapellido`. |
| [40](UsoArreglos.py#L40) | Guarda `18` en `estudiantes[3].edad`. |
| [41](UsoArreglos.py#L41) | Guarda `'F'` en `estudiantes[3].sexo`. |
| [42](UsoArreglos.py#L42) | Guarda `71` en `estudiantes[3].notafinal`. |
| [43](UsoArreglos.py#L43) | Imprime `"\nLista de los estudiantes:"`. |
| [44](UsoArreglos.py#L44) | Imprime `"Matricula \| Nombre \| Apellido \| Edad \| Sexo \| Nota"`. |
| [45](UsoArreglos.py#L45) | Imprime `"------------------------------------------------"`. |
| [46](UsoArreglos.py#L46) | Recorre `i in range(0, 4)`; el límite final de `range` queda fuera del recorrido. |
| [47](UsoArreglos.py#L47) | Imprime `f"{estudiantes[i].matricula} \| {estudiantes[i].primernombre} \| {estudiantes[i].primerapellido} \| {estudia…`. |
| [48](UsoArreglos.py#L48) | Guarda `estudiantes[0].notafinal` en `notamayor`. |
| [49](UsoArreglos.py#L49) | Recorre `i in range(1, 4)`; el límite final de `range` queda fuera del recorrido. |
| [50](UsoArreglos.py#L50) | Toma esta rama si `estudiantes[i].notafinal > notamayor` se cumple. |
| [51](UsoArreglos.py#L51) | Guarda `estudiantes[i].notafinal` en `notamayor`. |
| [52](UsoArreglos.py#L52) | Imprime `f"\nLA NOTA MAYOR ES: {notamayor:.6g}"`. |
| [53](UsoArreglos.py#L53) | Termina aquí la función y devuelve `0`. |

<a id="usoarreglos-l55"></a>

| Línea | Qué hace |
|---:|---|
| [55](UsoArreglos.py#L55) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [56](UsoArreglos.py#L56) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [UsoArrelos2.py](UsoArrelos2.py)

Sigue los datos desde el mensaje «DATOS DEL ESTUDIANTE 1» hasta «LA NOTA MAYOR ES».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/UsoArrelos2.cpp).

**Prueba:** comparación con C++. Entrada: `0 ↵ Ana ↵ Ruiz ↵ 20 F 70 ↵ 1 ↵ Ana ↵ Ruiz ↵ 20 F 71 ↵ 2 ↵ Ana ↵ Ruiz ↵ 20 F 72 ↵ 3 ↵ Ana ↵ Ruiz ↵ 20 F 73`.

<a id="usoarrelos2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](UsoArrelos2.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](UsoArrelos2.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](UsoArrelos2.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="usoarrelos2-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](UsoArrelos2.py#L6) | Define `class Estudiantes`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](UsoArrelos2.py#L7) | Guarda `""` en `str`. |
| [8](UsoArrelos2.py#L8) | Guarda `""` en `str`. |
| [9](UsoArrelos2.py#L9) | Guarda `""` en `str`. |
| [10](UsoArrelos2.py#L10) | Guarda `0` en `int`. |
| [11](UsoArrelos2.py#L11) | Guarda `""` en `str`. |
| [12](UsoArrelos2.py#L12) | Guarda `0.0` en `float`. |
| [14](UsoArrelos2.py#L14) | Guarda `[Estudiantes() for _ in range(4)]` en `estudiantes`. |

<a id="usoarrelos2-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](UsoArrelos2.py#L16) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](UsoArrelos2.py#L17) | Imprime `"DATOS DEL ESTUDIANTE 1"`. |
| [18](UsoArrelos2.py#L18) | Muestra sin cambiar de línea `"Matricula: "`. |
| [19](UsoArrelos2.py#L19) | Lee una línea completa para `estudiantes[0].matricula`. |
| [20](UsoArrelos2.py#L20) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [21](UsoArrelos2.py#L21) | Lee una línea completa para `estudiantes[0].primernombre`. |
| [22](UsoArrelos2.py#L22) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [23](UsoArrelos2.py#L23) | Lee una línea completa para `estudiantes[0].primerapellido`. |
| [24](UsoArrelos2.py#L24) | Muestra sin cambiar de línea `"Edad: "`. |
| [25](UsoArrelos2.py#L25) | Lee el siguiente dato y lo convierte a número para `estudiantes[0].edad`. |
| [26](UsoArrelos2.py#L26) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [27](UsoArrelos2.py#L27) | Lee el siguiente dato para `estudiantes[0].sexo`. |
| [28](UsoArrelos2.py#L28) | Muestra sin cambiar de línea `"Nota final: "`. |
| [29](UsoArrelos2.py#L29) | Lee el siguiente dato y lo convierte a número para `estudiantes[0].notafinal`. |
| [30](UsoArrelos2.py#L30) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [31](UsoArrelos2.py#L31) | Imprime `"\nDATOS DEL ESTUDIANTE 2"`. |
| [32](UsoArrelos2.py#L32) | Muestra sin cambiar de línea `"Matricula: "`. |
| [33](UsoArrelos2.py#L33) | Lee una línea completa para `estudiantes[1].matricula`. |
| [34](UsoArrelos2.py#L34) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [35](UsoArrelos2.py#L35) | Lee una línea completa para `estudiantes[1].primernombre`. |
| [36](UsoArrelos2.py#L36) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [37](UsoArrelos2.py#L37) | Lee una línea completa para `estudiantes[1].primerapellido`. |
| [38](UsoArrelos2.py#L38) | Muestra sin cambiar de línea `"Edad: "`. |
| [39](UsoArrelos2.py#L39) | Lee el siguiente dato y lo convierte a número para `estudiantes[1].edad`. |
| [40](UsoArrelos2.py#L40) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [41](UsoArrelos2.py#L41) | Lee el siguiente dato para `estudiantes[1].sexo`. |
| [42](UsoArrelos2.py#L42) | Muestra sin cambiar de línea `"Nota final: "`. |
| [43](UsoArrelos2.py#L43) | Lee el siguiente dato y lo convierte a número para `estudiantes[1].notafinal`. |
| [44](UsoArrelos2.py#L44) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [45](UsoArrelos2.py#L45) | Imprime `"\nDATOS DEL ESTUDIANTE 3"`. |
| [46](UsoArrelos2.py#L46) | Muestra sin cambiar de línea `"Matricula: "`. |
| [47](UsoArrelos2.py#L47) | Lee una línea completa para `estudiantes[2].matricula`. |
| [48](UsoArrelos2.py#L48) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [49](UsoArrelos2.py#L49) | Lee una línea completa para `estudiantes[2].primernombre`. |
| [50](UsoArrelos2.py#L50) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [51](UsoArrelos2.py#L51) | Lee una línea completa para `estudiantes[2].primerapellido`. |
| [52](UsoArrelos2.py#L52) | Muestra sin cambiar de línea `"Edad: "`. |
| [53](UsoArrelos2.py#L53) | Lee el siguiente dato y lo convierte a número para `estudiantes[2].edad`. |
| [54](UsoArrelos2.py#L54) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [55](UsoArrelos2.py#L55) | Lee el siguiente dato para `estudiantes[2].sexo`. |
| [56](UsoArrelos2.py#L56) | Muestra sin cambiar de línea `"Nota final: "`. |
| [57](UsoArrelos2.py#L57) | Lee el siguiente dato y lo convierte a número para `estudiantes[2].notafinal`. |
| [58](UsoArrelos2.py#L58) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [59](UsoArrelos2.py#L59) | Imprime `"\nDATOS DEL ESTUDIANTE 4"`. |
| [60](UsoArrelos2.py#L60) | Muestra sin cambiar de línea `"Matricula: "`. |
| [61](UsoArrelos2.py#L61) | Lee una línea completa para `estudiantes[3].matricula`. |
| [62](UsoArrelos2.py#L62) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [63](UsoArrelos2.py#L63) | Lee una línea completa para `estudiantes[3].primernombre`. |
| [64](UsoArrelos2.py#L64) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [65](UsoArrelos2.py#L65) | Lee una línea completa para `estudiantes[3].primerapellido`. |
| [66](UsoArrelos2.py#L66) | Muestra sin cambiar de línea `"Edad: "`. |
| [67](UsoArrelos2.py#L67) | Lee el siguiente dato y lo convierte a número para `estudiantes[3].edad`. |
| [68](UsoArrelos2.py#L68) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [69](UsoArrelos2.py#L69) | Lee el siguiente dato para `estudiantes[3].sexo`. |
| [70](UsoArrelos2.py#L70) | Muestra sin cambiar de línea `"Nota final: "`. |
| [71](UsoArrelos2.py#L71) | Lee el siguiente dato y lo convierte a número para `estudiantes[3].notafinal`. |
| [72](UsoArrelos2.py#L72) | Imprime `"\nLista de los estudiantes:"`. |
| [73](UsoArrelos2.py#L73) | Imprime `"Matricula \| Nombre \| Apellido \| Edad \| Sexo \| Nota"`. |
| [74](UsoArrelos2.py#L74) | Imprime `"------------------------------------------------"`. |
| [75](UsoArrelos2.py#L75) | Recorre `i in range(0, 4)`; el límite final de `range` queda fuera del recorrido. |
| [76](UsoArrelos2.py#L76) | Imprime `f"{estudiantes[i].matricula} \| {estudiantes[i].primernombre} \| {estudiantes[i].primerapellido} \| {estudia…`. |
| [77](UsoArrelos2.py#L77) | Guarda `estudiantes[0].notafinal` en `notamayor`. |
| [78](UsoArrelos2.py#L78) | Recorre `i in range(1, 4)`; el límite final de `range` queda fuera del recorrido. |
| [79](UsoArrelos2.py#L79) | Toma esta rama si `estudiantes[i].notafinal > notamayor` se cumple. |
| [80](UsoArrelos2.py#L80) | Guarda `estudiantes[i].notafinal` en `notamayor`. |
| [81](UsoArrelos2.py#L81) | Imprime `f"\nLA NOTA MAYOR ES: {notamayor:.6g}"`. |
| [82](UsoArrelos2.py#L82) | Termina aquí la función y devuelve `0`. |
| [85](UsoArrelos2.py#L85) | Guarda `""` en `pendiente`. |

Líneas [87–93](UsoArrelos2.py#L87): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [94–101](UsoArrelos2.py#L94): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [102–111](UsoArrelos2.py#L102): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [112–118](UsoArrelos2.py#L112): `def leer_linea_consola():`. Las instrucciones se repiten en [ej0.py, desde la línea 236](../ExamenFinal/ej0.py#L236); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#ej0-l236).

<a id="usoarrelos2-l119"></a>

| Línea | Qué hace |
|---:|---|
| [119](UsoArrelos2.py#L119) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [120](UsoArrelos2.py#L120) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [UsoVectores.py](UsoVectores.py)

Sigue los datos desde el mensaje «Lista de los estudiantes» hasta «LA NOTA MAYOR ES».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/UsoVectores.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="usovectores-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](UsoVectores.py#L2) | Carga `import copy` para usar sus funciones o tipos en este archivo. |
| [3](UsoVectores.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](UsoVectores.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

Líneas [6–13](UsoVectores.py#L6): `class Estudiantes:`. Las instrucciones se repiten en [PrimerParcial3.0.py, desde la línea 5](PrimerParcial3.0.py#L5); [leer la explicación línea por línea](EXPLICACIONES.md#primerparcial30-l5).

<a id="usovectores-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](UsoVectores.py#L14) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](UsoVectores.py#L15) | Guarda `[]` en `estudiantes`. |
| [16](UsoVectores.py#L16) | Guarda `Estudiantes()` en `estudiante`. |
| [17](UsoVectores.py#L17) | Guarda `0` en `i`. |
| [19](UsoVectores.py#L19) | Guarda `"121128"` en `estudiante.matricula`. |
| [20](UsoVectores.py#L20) | Guarda `"Cristian"` en `estudiante.primernombre`. |
| [21](UsoVectores.py#L21) | Guarda `"Rosario"` en `estudiante.primerapellido`. |
| [22](UsoVectores.py#L22) | Guarda `29` en `estudiante.edad`. |
| [23](UsoVectores.py#L23) | Guarda `'M'` en `estudiante.sexo`. |
| [24](UsoVectores.py#L24) | Guarda `84` en `estudiante.notafinal`. |
| [25](UsoVectores.py#L25) | Ejecuta `estudiantes.append(copy.deepcopy(estudiante))` con los valores disponibles en este punto. |
| [27](UsoVectores.py#L27) | Guarda `"212321"` en `estudiante.matricula`. |
| [28](UsoVectores.py#L28) | Guarda `"Manuel"` en `estudiante.primernombre`. |
| [29](UsoVectores.py#L29) | Guarda `"martinez"` en `estudiante.primerapellido`. |
| [30](UsoVectores.py#L30) | Guarda `36` en `estudiante.edad`. |
| [31](UsoVectores.py#L31) | Guarda `'M'` en `estudiante.sexo`. |
| [32](UsoVectores.py#L32) | Guarda `93` en `estudiante.notafinal`. |
| [33](UsoVectores.py#L33) | Ejecuta `estudiantes.append(copy.deepcopy(estudiante))` con los valores disponibles en este punto. |
| [35](UsoVectores.py#L35) | Guarda `"323651"` en `estudiante.matricula`. |
| [36](UsoVectores.py#L36) | Guarda `"Madelin"` en `estudiante.primernombre`. |
| [37](UsoVectores.py#L37) | Guarda `"Baez"` en `estudiante.primerapellido`. |
| [38](UsoVectores.py#L38) | Guarda `19` en `estudiante.edad`. |
| [39](UsoVectores.py#L39) | Guarda `'F'` en `estudiante.sexo`. |
| [40](UsoVectores.py#L40) | Guarda `78` en `estudiante.notafinal`. |
| [41](UsoVectores.py#L41) | Ejecuta `estudiantes.append(copy.deepcopy(estudiante))` con los valores disponibles en este punto. |
| [43](UsoVectores.py#L43) | Guarda `"214659"` en `estudiante.matricula`. |
| [44](UsoVectores.py#L44) | Guarda `"Esther"` en `estudiante.primernombre`. |
| [45](UsoVectores.py#L45) | Guarda `"Beltre"` en `estudiante.primerapellido`. |
| [46](UsoVectores.py#L46) | Guarda `18` en `estudiante.edad`. |
| [47](UsoVectores.py#L47) | Guarda `'F'` en `estudiante.sexo`. |
| [48](UsoVectores.py#L48) | Guarda `71` en `estudiante.notafinal`. |
| [49](UsoVectores.py#L49) | Ejecuta `estudiantes.append(copy.deepcopy(estudiante))` con los valores disponibles en este punto. |
| [50](UsoVectores.py#L50) | Imprime `"\nLista de los estudiantes:"`. |
| [51](UsoVectores.py#L51) | Imprime `"Matricula \| Nombre \| Apellido \| Edad \| Sexo \| Nota"`. |
| [52](UsoVectores.py#L52) | Imprime `"------------------------------------------------"`. |
| [53](UsoVectores.py#L53) | Guarda `0` en `i`. |
| [54](UsoVectores.py#L54) | Repite el bloque mientras `i < len(estudiantes)` se cumple. |
| [55](UsoVectores.py#L55) | Imprime `f"{estudiantes[i].matricula} \| {estudiantes[i].primernombre} \| {estudiantes[i].primerapellido} \| {estudia…`. |
| [56](UsoVectores.py#L56) | Añade al valor anterior de `i` la expresión `1`. |
| [57](UsoVectores.py#L57) | Guarda `estudiantes[0].notafinal` en `notamayor`. |
| [58](UsoVectores.py#L58) | Guarda `1` en `i`. |
| [59](UsoVectores.py#L59) | Repite el bloque mientras `i < len(estudiantes)` se cumple. |
| [60](UsoVectores.py#L60) | Toma esta rama si `estudiantes[i].notafinal > notamayor` se cumple. |
| [61](UsoVectores.py#L61) | Guarda `estudiantes[i].notafinal` en `notamayor`. |
| [62](UsoVectores.py#L62) | Añade al valor anterior de `i` la expresión `1`. |
| [63](UsoVectores.py#L63) | Imprime `f"\nLA NOTA MAYOR ES: {notamayor:.6g}"`. |
| [64](UsoVectores.py#L64) | Termina aquí la función y devuelve `0`. |

<a id="usovectores-l66"></a>

| Línea | Qué hace |
|---:|---|
| [66](UsoVectores.py#L66) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [67](UsoVectores.py#L67) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [UsoVectores2.py](UsoVectores2.py)

Sigue los datos desde el mensaje «DATOS DEL ESTUDIANTE» hasta «LA NOTA MAYOR ES».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/UsoVectores2.cpp).

**Prueba:** comparación con C++. Entrada: `0 ↵ Ana ↵ Ruiz ↵ 20 F 70 ↵ 1 ↵ Ana ↵ Ruiz ↵ 20 F 71 ↵ 2 ↵ Ana ↵ Ruiz ↵ 20 F 72 ↵ 3 ↵ Ana ↵ Ruiz ↵ 20 F 73`.

<a id="usovectores2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](UsoVectores2.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](UsoVectores2.py#L3) | Carga `import copy` para usar sus funciones o tipos en este archivo. |
| [4](UsoVectores2.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](UsoVectores2.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

Líneas [7–14](UsoVectores2.py#L7): `class Estudiantes:`. Las instrucciones se repiten en [PrimerParcial3.0.py, desde la línea 5](PrimerParcial3.0.py#L5); [leer la explicación línea por línea](EXPLICACIONES.md#primerparcial30-l5).

<a id="usovectores2-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](UsoVectores2.py#L15) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](UsoVectores2.py#L16) | Guarda `[]` en `estudiantes`. |
| [17](UsoVectores2.py#L17) | Guarda `Estudiantes()` en `estudiante`. |
| [18](UsoVectores2.py#L18) | Guarda `4` en `CANTIDAD`. |
| [19](UsoVectores2.py#L19) | Guarda `0` en `numero`. |
| [20](UsoVectores2.py#L20) | Guarda `0` en `i`. |
| [21](UsoVectores2.py#L21) | Guarda `0` en `numero`. |
| [22](UsoVectores2.py#L22) | Repite el bloque mientras `numero < CANTIDAD` se cumple. |
| [23](UsoVectores2.py#L23) | Imprime `f"\nDATOS DEL ESTUDIANTE {numero + 1}"`. |
| [24](UsoVectores2.py#L24) | Muestra sin cambiar de línea `"Matricula: "`. |
| [25](UsoVectores2.py#L25) | Lee una línea completa para `estudiante.matricula`. |
| [26](UsoVectores2.py#L26) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [27](UsoVectores2.py#L27) | Lee una línea completa para `estudiante.primernombre`. |
| [28](UsoVectores2.py#L28) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [29](UsoVectores2.py#L29) | Lee una línea completa para `estudiante.primerapellido`. |
| [30](UsoVectores2.py#L30) | Muestra sin cambiar de línea `"Edad: "`. |
| [31](UsoVectores2.py#L31) | Lee el siguiente dato y lo convierte a número para `estudiante.edad`. |
| [32](UsoVectores2.py#L32) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [33](UsoVectores2.py#L33) | Lee el siguiente dato para `estudiante.sexo`. |
| [34](UsoVectores2.py#L34) | Muestra sin cambiar de línea `"Nota final: "`. |
| [35](UsoVectores2.py#L35) | Lee el siguiente dato y lo convierte a número para `estudiante.notafinal`. |
| [36](UsoVectores2.py#L36) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [37](UsoVectores2.py#L37) | Ejecuta `estudiantes.append(copy.deepcopy(estudiante))` con los valores disponibles en este punto. |
| [38](UsoVectores2.py#L38) | Añade al valor anterior de `numero` la expresión `1`. |
| [39](UsoVectores2.py#L39) | Imprime `"\nLista de los estudiantes:"`. |
| [40](UsoVectores2.py#L40) | Imprime `"Matricula \| Nombre \| Apellido \| Edad \| Sexo \| Nota"`. |
| [41](UsoVectores2.py#L41) | Imprime `"------------------------------------------------"`. |
| [42](UsoVectores2.py#L42) | Guarda `0` en `i`. |
| [43](UsoVectores2.py#L43) | Repite el bloque mientras `i < len(estudiantes)` se cumple. |
| [44](UsoVectores2.py#L44) | Imprime `f"{estudiantes[i].matricula} \| {estudiantes[i].primernombre} \| {estudiantes[i].primerapellido} \| {estudia…`. |
| [45](UsoVectores2.py#L45) | Añade al valor anterior de `i` la expresión `1`. |
| [46](UsoVectores2.py#L46) | Guarda `estudiantes[0].notafinal` en `notamayor`. |
| [47](UsoVectores2.py#L47) | Guarda `1` en `i`. |
| [48](UsoVectores2.py#L48) | Repite el bloque mientras `i < len(estudiantes)` se cumple. |
| [49](UsoVectores2.py#L49) | Toma esta rama si `estudiantes[i].notafinal > notamayor` se cumple. |
| [50](UsoVectores2.py#L50) | Guarda `estudiantes[i].notafinal` en `notamayor`. |
| [51](UsoVectores2.py#L51) | Añade al valor anterior de `i` la expresión `1`. |
| [52](UsoVectores2.py#L52) | Imprime `f"\nLA NOTA MAYOR ES: {notamayor:.6g}"`. |
| [53](UsoVectores2.py#L53) | Termina aquí la función y devuelve `0`. |
| [56](UsoVectores2.py#L56) | Guarda `""` en `pendiente`. |

Líneas [58–64](UsoVectores2.py#L58): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [65–72](UsoVectores2.py#L65): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [73–82](UsoVectores2.py#L73): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [83–89](UsoVectores2.py#L83): `def leer_linea_consola():`. Las instrucciones se repiten en [ej0.py, desde la línea 236](../ExamenFinal/ej0.py#L236); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#ej0-l236).

<a id="usovectores2-l90"></a>

| Línea | Qué hace |
|---:|---|
| [90](UsoVectores2.py#L90) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [91](UsoVectores2.py#L91) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [ej-vector.py](ej-vector.py)

Práctica ej-vector: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/ej-vector.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ej-vector-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej-vector.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](ej-vector.py#L3) | Guarda `[]` en `edades`. |
| [5](ej-vector.py#L5) | Guarda `0` en `numero`. |
| [8](ej-vector.py#L8) | Guarda `25` en `numero`. |
| [10](ej-vector.py#L10) | Ejecuta `edades.append(numero)` con los valores disponibles en este punto. |
| [13](ej-vector.py#L13) | Guarda `30` en `numero`. |
| [14](ej-vector.py#L14) | Ejecuta `edades.append(numero)` con los valores disponibles en este punto. |
| [17](ej-vector.py#L17) | Ejecuta `edades.append(18)` con los valores disponibles en este punto. |
| [19](ej-vector.py#L19) | Termina aquí la función y devuelve `0`. |

<a id="ej-vector-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](ej-vector.py#L21) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [22](ej-vector.py#L22) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [primerparcial2.0.py](primerparcial2.0.py)

Sigue los datos desde el mensaje «DATOS DEL ESTUDIANTE 1» hasta «LA NOTA MAYOR ES».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/primerparcial2.0.cpp).

**Prueba:** comparación con C++. Entrada: `0 ↵ Ana ↵ Ruiz ↵ 20 F 70 ↵ 1 ↵ Ana ↵ Ruiz ↵ 20 F 71 ↵ 2 ↵ Ana ↵ Ruiz ↵ 20 F 72 ↵ 3 ↵ Ana ↵ Ruiz ↵ 20 F 73`.

<a id="primerparcial20-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](primerparcial2.0.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](primerparcial2.0.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](primerparcial2.0.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="primerparcial20-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](primerparcial2.0.py#L6) | Define `class Estudiantes`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](primerparcial2.0.py#L7) | Guarda `""` en `str`. |
| [8](primerparcial2.0.py#L8) | Guarda `""` en `str`. |
| [9](primerparcial2.0.py#L9) | Guarda `""` en `str`. |
| [10](primerparcial2.0.py#L10) | Guarda `0` en `int`. |
| [11](primerparcial2.0.py#L11) | Guarda `""` en `str`. |
| [12](primerparcial2.0.py#L12) | Guarda `0.0` en `float`. |
| [14](primerparcial2.0.py#L14) | Guarda `Estudiantes()` en `estudiante1`. |
| [15](primerparcial2.0.py#L15) | Guarda `Estudiantes()` en `estudiante2`. |
| [16](primerparcial2.0.py#L16) | Guarda `Estudiantes()` en `estudiante3`. |
| [17](primerparcial2.0.py#L17) | Guarda `Estudiantes()` en `estudiante4`. |
| [18](primerparcial2.0.py#L18) | Guarda `0.0` en `notamayor`. |

<a id="primerparcial20-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](primerparcial2.0.py#L20) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [21](primerparcial2.0.py#L21) | Las asignaciones actualizan `notamayor` del módulo y no crean otra variable local. |
| [22](primerparcial2.0.py#L22) | Imprime `"DATOS DEL ESTUDIANTE 1"`. |
| [23](primerparcial2.0.py#L23) | Muestra sin cambiar de línea `"Matricula: "`. |
| [24](primerparcial2.0.py#L24) | Lee una línea completa para `estudiante1.matricula`. |
| [25](primerparcial2.0.py#L25) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [26](primerparcial2.0.py#L26) | Lee una línea completa para `estudiante1.primernombre`. |
| [27](primerparcial2.0.py#L27) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [28](primerparcial2.0.py#L28) | Lee una línea completa para `estudiante1.primerapellido`. |
| [29](primerparcial2.0.py#L29) | Muestra sin cambiar de línea `"Edad: "`. |
| [30](primerparcial2.0.py#L30) | Lee el siguiente dato y lo convierte a número para `estudiante1.edad`. |
| [31](primerparcial2.0.py#L31) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [32](primerparcial2.0.py#L32) | Lee el siguiente dato para `estudiante1.sexo`. |
| [33](primerparcial2.0.py#L33) | Muestra sin cambiar de línea `"Nota final: "`. |
| [34](primerparcial2.0.py#L34) | Lee el siguiente dato y lo convierte a número para `estudiante1.notafinal`. |
| [35](primerparcial2.0.py#L35) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [36](primerparcial2.0.py#L36) | Imprime `"\nDATOS DEL ESTUDIANTE 2"`. |
| [37](primerparcial2.0.py#L37) | Muestra sin cambiar de línea `"Matricula: "`. |
| [38](primerparcial2.0.py#L38) | Lee una línea completa para `estudiante2.matricula`. |
| [39](primerparcial2.0.py#L39) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [40](primerparcial2.0.py#L40) | Lee una línea completa para `estudiante2.primernombre`. |
| [41](primerparcial2.0.py#L41) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [42](primerparcial2.0.py#L42) | Lee una línea completa para `estudiante2.primerapellido`. |
| [43](primerparcial2.0.py#L43) | Muestra sin cambiar de línea `"Edad: "`. |
| [44](primerparcial2.0.py#L44) | Lee el siguiente dato y lo convierte a número para `estudiante2.edad`. |
| [45](primerparcial2.0.py#L45) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [46](primerparcial2.0.py#L46) | Lee el siguiente dato para `estudiante2.sexo`. |
| [47](primerparcial2.0.py#L47) | Muestra sin cambiar de línea `"Nota final: "`. |
| [48](primerparcial2.0.py#L48) | Lee el siguiente dato y lo convierte a número para `estudiante2.notafinal`. |
| [49](primerparcial2.0.py#L49) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [50](primerparcial2.0.py#L50) | Imprime `"\nDATOS DEL ESTUDIANTE 3"`. |
| [51](primerparcial2.0.py#L51) | Muestra sin cambiar de línea `"Matricula: "`. |
| [52](primerparcial2.0.py#L52) | Lee una línea completa para `estudiante3.matricula`. |
| [53](primerparcial2.0.py#L53) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [54](primerparcial2.0.py#L54) | Lee una línea completa para `estudiante3.primernombre`. |
| [55](primerparcial2.0.py#L55) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [56](primerparcial2.0.py#L56) | Lee una línea completa para `estudiante3.primerapellido`. |
| [57](primerparcial2.0.py#L57) | Muestra sin cambiar de línea `"Edad: "`. |
| [58](primerparcial2.0.py#L58) | Lee el siguiente dato y lo convierte a número para `estudiante3.edad`. |
| [59](primerparcial2.0.py#L59) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [60](primerparcial2.0.py#L60) | Lee el siguiente dato para `estudiante3.sexo`. |
| [61](primerparcial2.0.py#L61) | Muestra sin cambiar de línea `"Nota final: "`. |
| [62](primerparcial2.0.py#L62) | Lee el siguiente dato y lo convierte a número para `estudiante3.notafinal`. |
| [63](primerparcial2.0.py#L63) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [64](primerparcial2.0.py#L64) | Imprime `"\nDATOS DEL ESTUDIANTE 4"`. |
| [65](primerparcial2.0.py#L65) | Muestra sin cambiar de línea `"Matricula: "`. |
| [66](primerparcial2.0.py#L66) | Lee una línea completa para `estudiante4.matricula`. |
| [67](primerparcial2.0.py#L67) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [68](primerparcial2.0.py#L68) | Lee una línea completa para `estudiante4.primernombre`. |
| [69](primerparcial2.0.py#L69) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [70](primerparcial2.0.py#L70) | Lee una línea completa para `estudiante4.primerapellido`. |
| [71](primerparcial2.0.py#L71) | Muestra sin cambiar de línea `"Edad: "`. |
| [72](primerparcial2.0.py#L72) | Lee el siguiente dato y lo convierte a número para `estudiante4.edad`. |
| [73](primerparcial2.0.py#L73) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [74](primerparcial2.0.py#L74) | Lee el siguiente dato para `estudiante4.sexo`. |
| [75](primerparcial2.0.py#L75) | Muestra sin cambiar de línea `"Nota final: "`. |
| [76](primerparcial2.0.py#L76) | Lee el siguiente dato y lo convierte a número para `estudiante4.notafinal`. |
| [77](primerparcial2.0.py#L77) | Imprime `"\nLista de los estudiantes:"`. |
| [78](primerparcial2.0.py#L78) | Imprime `"Matricula \| Nombre \| Apellido \| Edad \| Sexo \| Nota"`. |
| [79](primerparcial2.0.py#L79) | Imprime `"------------------------------------------------"`. |
| [80](primerparcial2.0.py#L80) | Imprime `f"{estudiante1.matricula} \| {estudiante1.primernombre} \| {estudiante1.primerapellido} \| {estudiante1.edad…`. |
| [81](primerparcial2.0.py#L81) | Imprime `f"{estudiante2.matricula} \| {estudiante2.primernombre} \| {estudiante2.primerapellido} \| {estudiante2.edad…`. |
| [82](primerparcial2.0.py#L82) | Imprime `f"{estudiante3.matricula} \| {estudiante3.primernombre} \| {estudiante3.primerapellido} \| {estudiante3.edad…`. |
| [83](primerparcial2.0.py#L83) | Imprime `f"{estudiante4.matricula} \| {estudiante4.primernombre} \| {estudiante4.primerapellido} \| {estudiante4.edad…`. |
| [84](primerparcial2.0.py#L84) | Toma esta rama si `(estudiante1.notafinal >= estudiante2.notafinal) and (estudiante1.notafinal >= estudiante3.notafinal)) and (estudiante1.notafinal >= estudiante4.notafinal` se cumple. |
| [85](primerparcial2.0.py#L85) | Guarda `estudiante1.notafinal` en `notamayor`. |
| [86](primerparcial2.0.py#L86) | Toma esta rama si `(estudiante2.notafinal >= estudiante1.notafinal) and (estudiante2.notafinal >= estudiante3.notafinal)) and (estudiante2.notafinal >= estudiante4.notafinal` se cumple. |
| [87](primerparcial2.0.py#L87) | Guarda `estudiante2.notafinal` en `notamayor`. |
| [88](primerparcial2.0.py#L88) | Toma esta rama si `(estudiante3.notafinal >= estudiante1.notafinal) and (estudiante3.notafinal >= estudiante2.notafinal)) and (estudiante3.notafinal >= estudiante4.notafinal` se cumple. |
| [89](primerparcial2.0.py#L89) | Guarda `estudiante3.notafinal` en `notamayor`. |
| [90](primerparcial2.0.py#L90) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [91](primerparcial2.0.py#L91) | Guarda `estudiante4.notafinal` en `notamayor`. |
| [92](primerparcial2.0.py#L92) | Imprime `f"\nLA NOTA MAYOR ES: {notamayor:.6g}"`. |
| [93](primerparcial2.0.py#L93) | Termina aquí la función y devuelve `0`. |
| [96](primerparcial2.0.py#L96) | Guarda `""` en `pendiente`. |

Líneas [98–104](primerparcial2.0.py#L98): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [105–112](primerparcial2.0.py#L105): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [113–122](primerparcial2.0.py#L113): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [123–129](primerparcial2.0.py#L123): `def leer_linea_consola():`. Las instrucciones se repiten en [ej0.py, desde la línea 236](../ExamenFinal/ej0.py#L236); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#ej0-l236).

<a id="primerparcial20-l130"></a>

| Línea | Qué hace |
|---:|---|
| [130](primerparcial2.0.py#L130) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [131](primerparcial2.0.py#L131) | Ejecuta el programa principal y entrega su código de salida al sistema. |
