# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [PrimerParcial.cs](PrimerParcial.cs)

Sigue los datos desde el mensaje «Lista de los estudiantes» hasta «LA NOTA MAYOR ES».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/PrimerParcial.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="primerparcial-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](PrimerParcial.cs#L2) | Habilita los tipos de `System`. |
| [4](PrimerParcial.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](PrimerParcial.cs#L6) | Define `class Estudiantes`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](PrimerParcial.cs#L8) | Guarda `""` en `matricula`. |
| [9](PrimerParcial.cs#L9) | Guarda `""` en `primernombre`. |
| [10](PrimerParcial.cs#L10) | Guarda `""` en `primerapellido`. |
| [11](PrimerParcial.cs#L11) | Guarda `0` en `edad`. |
| [12](PrimerParcial.cs#L12) | Guarda `'\0'` en `sexo`. |
| [13](PrimerParcial.cs#L13) | Guarda `0` en `notafinal`. |
| [16](PrimerParcial.cs#L16) | Guarda `0` en `notamayor`. |
| [17](PrimerParcial.cs#L17) | Guarda `new()` en `estudiante1`. |
| [18](PrimerParcial.cs#L18) | Guarda `new()` en `estudiante2`. |
| [19](PrimerParcial.cs#L19) | Guarda `new()` en `estudiante3`. |
| [20](PrimerParcial.cs#L20) | Guarda `new()` en `estudiante4`. |

<a id="primerparcial-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](PrimerParcial.cs#L22) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [24](PrimerParcial.cs#L24) | Fija el punto como separador decimal en la lectura y la impresión. |
| [25](PrimerParcial.cs#L25) | Guarda `new Estudiantes { matricula = "121128", primernombre = "Cristian", primerapellido = "Rosario", edad = 29, sexo = 'M', notafinal = 84 }` en `estudiante1`. |
| [26](PrimerParcial.cs#L26) | Guarda `new Estudiantes { matricula = "212321", primernombre = "Manuel", primerapellido = "martinez", edad = 36, sexo = 'M', notafinal = 93 }` en `estudiante2`. |
| [27](PrimerParcial.cs#L27) | Guarda `new Estudiantes { matricula = "323651", primernombre = "Madelin", primerapellido = "Baez", edad = 19, sexo = 'F', notafinal = 78 }` en `estudiante3`. |
| [28](PrimerParcial.cs#L28) | Guarda `new Estudiantes { matricula = "214659", primernombre = "Esther", primerapellido = "Beltre", edad = 18, sexo = 'F', notafinal = 71 }` en `estudiante4`. |
| [29](PrimerParcial.cs#L29) | Imprime `"\nLista de los estudiantes:"`. |
| [30](PrimerParcial.cs#L30) | Imprime `"Matricula \| Nombre \| Apellido \| Edad \| Sexo \| Nota"`. |
| [31](PrimerParcial.cs#L31) | Imprime `"------------------------------------------------"`. |
| [32](PrimerParcial.cs#L32) | Imprime `$"{estudiante1.matricula} \| {estudiante1.primernombre} \| {estudiante1.primerapellido} \| {estudiante1.edad…`. |
| [33](PrimerParcial.cs#L33) | Imprime `$"{estudiante2.matricula} \| {estudiante2.primernombre} \| {estudiante2.primerapellido} \| {estudiante2.edad…`. |
| [34](PrimerParcial.cs#L34) | Imprime `$"{estudiante3.matricula} \| {estudiante3.primernombre} \| {estudiante3.primerapellido} \| {estudiante3.edad…`. |
| [35](PrimerParcial.cs#L35) | Imprime `$"{estudiante4.matricula} \| {estudiante4.primernombre} \| {estudiante4.primerapellido} \| {estudiante4.edad…`. |
| [36](PrimerParcial.cs#L36) | Toma esta rama si `((estudiante1.notafinal >= estudiante2.notafinal) && (estudiante1.notafinal >= estudiante3.notafinal)) && (estudiante1.notafinal >= estudiante4.notafinal)` se cumple. |
| [38](PrimerParcial.cs#L38) | Guarda `estudiante1.notafinal` en `notamayor`. |
| [40](PrimerParcial.cs#L40) | Toma esta rama si `if (((estudiante2.notafinal >= estudiante1.notafinal) && (estudiante2.notafinal >= estudiante3.notafinal)) && (estudiante2.notafinal >= estudiante4.notafinal))` se cumple. |
| [42](PrimerParcial.cs#L42) | Guarda `estudiante2.notafinal` en `notamayor`. |
| [44](PrimerParcial.cs#L44) | Toma esta rama si `if (((estudiante3.notafinal >= estudiante1.notafinal) && (estudiante3.notafinal >= estudiante2.notafinal)) && (estudiante3.notafinal >= estudiante4.notafinal))` se cumple. |
| [46](PrimerParcial.cs#L46) | Guarda `estudiante3.notafinal` en `notamayor`. |
| [48](PrimerParcial.cs#L48) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [50](PrimerParcial.cs#L50) | Guarda `estudiante4.notafinal` en `notamayor`. |
| [52](PrimerParcial.cs#L52) | Imprime `$"\nLA NOTA MAYOR ES: {notamayor:g6}"`. |
| [53](PrimerParcial.cs#L53) | Termina aquí la función y devuelve `0`. |

## [PrimerParcial3.0.cs](PrimerParcial3.0.cs)

Sigue los datos desde el mensaje «Lista de los estudiantes» hasta «LA NOTA MAYOR ES».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/PrimerParcial3.0.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="primerparcial30-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](PrimerParcial3.0.cs#L2) | Habilita los tipos de `System`. |
| [4](PrimerParcial3.0.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](PrimerParcial3.0.cs#L6) | Define `class Estudiantes`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](PrimerParcial3.0.cs#L8) | Guarda `""` en `matricula`. |
| [9](PrimerParcial3.0.cs#L9) | Guarda `""` en `primernombre`. |
| [10](PrimerParcial3.0.cs#L10) | Guarda `""` en `primerapellido`. |
| [11](PrimerParcial3.0.cs#L11) | Guarda `0` en `edad`. |
| [12](PrimerParcial3.0.cs#L12) | Guarda `'\0'` en `sexo`. |
| [13](PrimerParcial3.0.cs#L13) | Guarda `0` en `notafinal`. |

<a id="primerparcial30-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](PrimerParcial3.0.cs#L16) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](PrimerParcial3.0.cs#L18) | Fija el punto como separador decimal en la lectura y la impresión. |
| [19](PrimerParcial3.0.cs#L19) | Guarda `new Estudiantes { matricula = "121128", primernombre = "Cristian", primerapellido = "Rosario", edad = 29, sexo = 'M', notafinal = 84 }` en `estudiante1`. |
| [20](PrimerParcial3.0.cs#L20) | Guarda `new Estudiantes { matricula = "212321", primernombre = "Manuel", primerapellido = "Martinez", edad = 36, sexo = 'M', notafinal = 93 }` en `estudiante2`. |
| [21](PrimerParcial3.0.cs#L21) | Guarda `new Estudiantes { matricula = "323651", primernombre = "Madelin", primerapellido = "Baez", edad = 19, sexo = 'F', notafinal = 78 }` en `estudiante3`. |
| [22](PrimerParcial3.0.cs#L22) | Guarda `new Estudiantes { matricula = "214659", primernombre = "Esther", primerapellido = "Beltre", edad = 18, sexo = 'F', notafinal = 71 }` en `estudiante4`. |
| [23](PrimerParcial3.0.cs#L23) | Guarda `0` en `notamayor`. |
| [24](PrimerParcial3.0.cs#L24) | Imprime `"\nLista de los estudiantes:\n"`. |
| [25](PrimerParcial3.0.cs#L25) | Imprime `"+------------+---------------+---------------+--------+--------+----------+"`. |
| [26](PrimerParcial3.0.cs#L26) | Imprime `$"\| {"Matricula",-10} \| {"Nombre",-13} \| {"Apellido",-13} \| {"Edad",-6} \| {"Sexo",-6} \| {"Nota",-8} \|"`. |
| [27](PrimerParcial3.0.cs#L27) | Imprime `"+------------+---------------+---------------+--------+--------+----------+"`. |
| [28](PrimerParcial3.0.cs#L28) | Imprime `$"\| {estudiante1.matricula,-10} \| {estudiante1.primernombre,-13} \| {estudiante1.primerapellido,-13} \| {es…`. |
| [29](PrimerParcial3.0.cs#L29) | Imprime `$"\| {estudiante2.matricula,-10} \| {estudiante2.primernombre,-13} \| {estudiante2.primerapellido,-13} \| {es…`. |
| [30](PrimerParcial3.0.cs#L30) | Imprime `$"\| {estudiante3.matricula,-10} \| {estudiante3.primernombre,-13} \| {estudiante3.primerapellido,-13} \| {es…`. |
| [31](PrimerParcial3.0.cs#L31) | Imprime `$"\| {estudiante4.matricula,-10} \| {estudiante4.primernombre,-13} \| {estudiante4.primerapellido,-13} \| {es…`. |
| [32](PrimerParcial3.0.cs#L32) | Imprime `"+------------+---------------+---------------+--------+--------+----------+"`. |
| [33](PrimerParcial3.0.cs#L33) | Toma esta rama si `((estudiante1.notafinal >= estudiante2.notafinal) && (estudiante1.notafinal >= estudiante3.notafinal)) && (estudiante1.notafinal >= estudiante4.notafinal)` se cumple. |
| [35](PrimerParcial3.0.cs#L35) | Guarda `estudiante1.notafinal` en `notamayor`. |
| [37](PrimerParcial3.0.cs#L37) | Toma esta rama si `if (((estudiante2.notafinal >= estudiante1.notafinal) && (estudiante2.notafinal >= estudiante3.notafinal)) && (estudiante2.notafinal >= estudiante4.notafinal))` se cumple. |
| [39](PrimerParcial3.0.cs#L39) | Guarda `estudiante2.notafinal` en `notamayor`. |
| [41](PrimerParcial3.0.cs#L41) | Toma esta rama si `if (((estudiante3.notafinal >= estudiante1.notafinal) && (estudiante3.notafinal >= estudiante2.notafinal)) && (estudiante3.notafinal >= estudiante4.notafinal))` se cumple. |
| [43](PrimerParcial3.0.cs#L43) | Guarda `estudiante3.notafinal` en `notamayor`. |
| [45](PrimerParcial3.0.cs#L45) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [47](PrimerParcial3.0.cs#L47) | Guarda `estudiante4.notafinal` en `notamayor`. |
| [49](PrimerParcial3.0.cs#L49) | Imprime `$"\nLA NOTA MAYOR ES: {notamayor:F2}"`. |
| [50](PrimerParcial3.0.cs#L50) | Termina aquí la función y devuelve `0`. |

## [UsoArreglos.cs](UsoArreglos.cs)

Sigue los datos desde el mensaje «Lista de los estudiantes» hasta «LA NOTA MAYOR ES».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/UsoArreglos.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="usoarreglos-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](UsoArreglos.cs#L2) | Habilita los tipos de `System`. |
| [3](UsoArreglos.cs#L3) | Habilita los tipos de `System.Linq`. |
| [5](UsoArreglos.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](UsoArreglos.cs#L7) | Define `class Estudiantes`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](UsoArreglos.cs#L9) | Guarda `""` en `matricula`. |
| [10](UsoArreglos.cs#L10) | Guarda `""` en `primernombre`. |
| [11](UsoArreglos.cs#L11) | Guarda `""` en `primerapellido`. |
| [12](UsoArreglos.cs#L12) | Guarda `0` en `edad`. |
| [13](UsoArreglos.cs#L13) | Guarda `'\0'` en `sexo`. |
| [14](UsoArreglos.cs#L14) | Guarda `0` en `notafinal`. |

<a id="usoarreglos-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](UsoArreglos.cs#L17) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [19](UsoArreglos.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [20](UsoArreglos.cs#L20) | Guarda `Enumerable.Range(0, 4).Select(_ => new Estudiantes()).ToArray()` en `estudiantes`. |
| [22](UsoArreglos.cs#L22) | Guarda `"121128"` en `estudiantes[0].matricula`. |
| [23](UsoArreglos.cs#L23) | Guarda `"Cristian"` en `estudiantes[0].primernombre`. |
| [24](UsoArreglos.cs#L24) | Guarda `"Rosario"` en `estudiantes[0].primerapellido`. |
| [25](UsoArreglos.cs#L25) | Guarda `29` en `estudiantes[0].edad`. |
| [26](UsoArreglos.cs#L26) | Guarda `'M'` en `estudiantes[0].sexo`. |
| [27](UsoArreglos.cs#L27) | Guarda `84` en `estudiantes[0].notafinal`. |
| [29](UsoArreglos.cs#L29) | Guarda `"212321"` en `estudiantes[1].matricula`. |
| [30](UsoArreglos.cs#L30) | Guarda `"Manuel"` en `estudiantes[1].primernombre`. |
| [31](UsoArreglos.cs#L31) | Guarda `"martinez"` en `estudiantes[1].primerapellido`. |
| [32](UsoArreglos.cs#L32) | Guarda `36` en `estudiantes[1].edad`. |
| [33](UsoArreglos.cs#L33) | Guarda `'M'` en `estudiantes[1].sexo`. |
| [34](UsoArreglos.cs#L34) | Guarda `93` en `estudiantes[1].notafinal`. |
| [36](UsoArreglos.cs#L36) | Guarda `"323651"` en `estudiantes[2].matricula`. |
| [37](UsoArreglos.cs#L37) | Guarda `"Madelin"` en `estudiantes[2].primernombre`. |
| [38](UsoArreglos.cs#L38) | Guarda `"Baez"` en `estudiantes[2].primerapellido`. |
| [39](UsoArreglos.cs#L39) | Guarda `19` en `estudiantes[2].edad`. |
| [40](UsoArreglos.cs#L40) | Guarda `'F'` en `estudiantes[2].sexo`. |
| [41](UsoArreglos.cs#L41) | Guarda `78` en `estudiantes[2].notafinal`. |
| [43](UsoArreglos.cs#L43) | Guarda `"214659"` en `estudiantes[3].matricula`. |
| [44](UsoArreglos.cs#L44) | Guarda `"Esther"` en `estudiantes[3].primernombre`. |
| [45](UsoArreglos.cs#L45) | Guarda `"Beltre"` en `estudiantes[3].primerapellido`. |
| [46](UsoArreglos.cs#L46) | Guarda `18` en `estudiantes[3].edad`. |
| [47](UsoArreglos.cs#L47) | Guarda `'F'` en `estudiantes[3].sexo`. |
| [48](UsoArreglos.cs#L48) | Guarda `71` en `estudiantes[3].notafinal`. |
| [49](UsoArreglos.cs#L49) | Imprime `"\nLista de los estudiantes:"`. |
| [50](UsoArreglos.cs#L50) | Imprime `"Matricula \| Nombre \| Apellido \| Edad \| Sexo \| Nota"`. |
| [51](UsoArreglos.cs#L51) | Imprime `"------------------------------------------------"`. |
| [52](UsoArreglos.cs#L52) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 4; i++`. |
| [54](UsoArreglos.cs#L54) | Imprime `$"{estudiantes[i].matricula} \| {estudiantes[i].primernombre} \| {estudiantes[i].primerapellido} \| {estudia…`. |
| [56](UsoArreglos.cs#L56) | Guarda `estudiantes[0].notafinal` en `notamayor`. |
| [57](UsoArreglos.cs#L57) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i < 4; i++`. |
| [59](UsoArreglos.cs#L59) | Toma esta rama si `estudiantes[i].notafinal > notamayor` se cumple. |
| [61](UsoArreglos.cs#L61) | Guarda `estudiantes[i].notafinal` en `notamayor`. |
| [64](UsoArreglos.cs#L64) | Imprime `$"\nLA NOTA MAYOR ES: {notamayor:g6}"`. |
| [65](UsoArreglos.cs#L65) | Termina aquí la función y devuelve `0`. |

## [UsoArrelos2.cs](UsoArrelos2.cs)

Sigue los datos desde el mensaje «DATOS DEL ESTUDIANTE 1» hasta «LA NOTA MAYOR ES».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/UsoArrelos2.cpp).

**Prueba:** comparación con C++. Entrada: `0 ↵ Ana ↵ Ruiz ↵ 20 F 70 ↵ 1 ↵ Ana ↵ Ruiz ↵ 20 F 71 ↵ 2 ↵ Ana ↵ Ruiz ↵ 20 F 72 ↵ 3 ↵ Ana ↵ Ruiz ↵ 20 F 73`.

<a id="usoarrelos2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](UsoArrelos2.cs#L2) | Habilita los tipos de `System`. |
| [3](UsoArrelos2.cs#L3) | Habilita los tipos de `System.Linq`. |
| [5](UsoArrelos2.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](UsoArrelos2.cs#L7) | Define `class Estudiantes`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](UsoArrelos2.cs#L9) | Guarda `""` en `matricula`. |
| [10](UsoArrelos2.cs#L10) | Guarda `""` en `primernombre`. |
| [11](UsoArrelos2.cs#L11) | Guarda `""` en `primerapellido`. |
| [12](UsoArrelos2.cs#L12) | Guarda `0` en `edad`. |
| [13](UsoArrelos2.cs#L13) | Guarda `'\0'` en `sexo`. |
| [14](UsoArrelos2.cs#L14) | Guarda `0` en `notafinal`. |
| [17](UsoArrelos2.cs#L17) | Guarda `Enumerable.Range(0, 4).Select(_ => new Estudiantes()).ToArray()` en `estudiantes`. |

<a id="usoarrelos2-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](UsoArrelos2.cs#L19) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [21](UsoArrelos2.cs#L21) | Fija el punto como separador decimal en la lectura y la impresión. |
| [22](UsoArrelos2.cs#L22) | Imprime `"DATOS DEL ESTUDIANTE 1"`. |
| [23](UsoArrelos2.cs#L23) | Muestra sin cambiar de línea `"Matricula: "`. |
| [24](UsoArrelos2.cs#L24) | Lee una línea completa para `estudiantes[0].matricula`. |
| [25](UsoArrelos2.cs#L25) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [26](UsoArrelos2.cs#L26) | Lee una línea completa para `estudiantes[0].primernombre`. |
| [27](UsoArrelos2.cs#L27) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [28](UsoArrelos2.cs#L28) | Lee una línea completa para `estudiantes[0].primerapellido`. |
| [29](UsoArrelos2.cs#L29) | Muestra sin cambiar de línea `"Edad: "`. |
| [30](UsoArrelos2.cs#L30) | Lee el siguiente dato y lo convierte a número para `estudiantes[0].edad`. |
| [31](UsoArrelos2.cs#L31) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [32](UsoArrelos2.cs#L32) | Guarda `LeerLetra()` en `estudiantes[0].sexo`. |
| [33](UsoArrelos2.cs#L33) | Muestra sin cambiar de línea `"Nota final: "`. |
| [34](UsoArrelos2.cs#L34) | Lee el siguiente dato y lo convierte a número para `estudiantes[0].notafinal`. |
| [35](UsoArrelos2.cs#L35) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [36](UsoArrelos2.cs#L36) | Imprime `"\nDATOS DEL ESTUDIANTE 2"`. |
| [37](UsoArrelos2.cs#L37) | Muestra sin cambiar de línea `"Matricula: "`. |
| [38](UsoArrelos2.cs#L38) | Lee una línea completa para `estudiantes[1].matricula`. |
| [39](UsoArrelos2.cs#L39) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [40](UsoArrelos2.cs#L40) | Lee una línea completa para `estudiantes[1].primernombre`. |
| [41](UsoArrelos2.cs#L41) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [42](UsoArrelos2.cs#L42) | Lee una línea completa para `estudiantes[1].primerapellido`. |
| [43](UsoArrelos2.cs#L43) | Muestra sin cambiar de línea `"Edad: "`. |
| [44](UsoArrelos2.cs#L44) | Lee el siguiente dato y lo convierte a número para `estudiantes[1].edad`. |
| [45](UsoArrelos2.cs#L45) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [46](UsoArrelos2.cs#L46) | Guarda `LeerLetra()` en `estudiantes[1].sexo`. |
| [47](UsoArrelos2.cs#L47) | Muestra sin cambiar de línea `"Nota final: "`. |
| [48](UsoArrelos2.cs#L48) | Lee el siguiente dato y lo convierte a número para `estudiantes[1].notafinal`. |
| [49](UsoArrelos2.cs#L49) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [50](UsoArrelos2.cs#L50) | Imprime `"\nDATOS DEL ESTUDIANTE 3"`. |
| [51](UsoArrelos2.cs#L51) | Muestra sin cambiar de línea `"Matricula: "`. |
| [52](UsoArrelos2.cs#L52) | Lee una línea completa para `estudiantes[2].matricula`. |
| [53](UsoArrelos2.cs#L53) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [54](UsoArrelos2.cs#L54) | Lee una línea completa para `estudiantes[2].primernombre`. |
| [55](UsoArrelos2.cs#L55) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [56](UsoArrelos2.cs#L56) | Lee una línea completa para `estudiantes[2].primerapellido`. |
| [57](UsoArrelos2.cs#L57) | Muestra sin cambiar de línea `"Edad: "`. |
| [58](UsoArrelos2.cs#L58) | Lee el siguiente dato y lo convierte a número para `estudiantes[2].edad`. |
| [59](UsoArrelos2.cs#L59) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [60](UsoArrelos2.cs#L60) | Guarda `LeerLetra()` en `estudiantes[2].sexo`. |
| [61](UsoArrelos2.cs#L61) | Muestra sin cambiar de línea `"Nota final: "`. |
| [62](UsoArrelos2.cs#L62) | Lee el siguiente dato y lo convierte a número para `estudiantes[2].notafinal`. |
| [63](UsoArrelos2.cs#L63) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [64](UsoArrelos2.cs#L64) | Imprime `"\nDATOS DEL ESTUDIANTE 4"`. |
| [65](UsoArrelos2.cs#L65) | Muestra sin cambiar de línea `"Matricula: "`. |
| [66](UsoArrelos2.cs#L66) | Lee una línea completa para `estudiantes[3].matricula`. |
| [67](UsoArrelos2.cs#L67) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [68](UsoArrelos2.cs#L68) | Lee una línea completa para `estudiantes[3].primernombre`. |
| [69](UsoArrelos2.cs#L69) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [70](UsoArrelos2.cs#L70) | Lee una línea completa para `estudiantes[3].primerapellido`. |
| [71](UsoArrelos2.cs#L71) | Muestra sin cambiar de línea `"Edad: "`. |
| [72](UsoArrelos2.cs#L72) | Lee el siguiente dato y lo convierte a número para `estudiantes[3].edad`. |
| [73](UsoArrelos2.cs#L73) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [74](UsoArrelos2.cs#L74) | Guarda `LeerLetra()` en `estudiantes[3].sexo`. |
| [75](UsoArrelos2.cs#L75) | Muestra sin cambiar de línea `"Nota final: "`. |
| [76](UsoArrelos2.cs#L76) | Lee el siguiente dato y lo convierte a número para `estudiantes[3].notafinal`. |
| [77](UsoArrelos2.cs#L77) | Imprime `"\nLista de los estudiantes:"`. |
| [78](UsoArrelos2.cs#L78) | Imprime `"Matricula \| Nombre \| Apellido \| Edad \| Sexo \| Nota"`. |
| [79](UsoArrelos2.cs#L79) | Imprime `"------------------------------------------------"`. |
| [80](UsoArrelos2.cs#L80) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 4; i++`. |
| [82](UsoArrelos2.cs#L82) | Imprime `$"{estudiantes[i].matricula} \| {estudiantes[i].primernombre} \| {estudiantes[i].primerapellido} \| {estudia…`. |
| [84](UsoArrelos2.cs#L84) | Guarda `estudiantes[0].notafinal` en `notamayor`. |
| [85](UsoArrelos2.cs#L85) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i < 4; i++`. |
| [87](UsoArrelos2.cs#L87) | Toma esta rama si `estudiantes[i].notafinal > notamayor` se cumple. |
| [89](UsoArrelos2.cs#L89) | Guarda `estudiantes[i].notafinal` en `notamayor`. |
| [92](UsoArrelos2.cs#L92) | Imprime `$"\nLA NOTA MAYOR ES: {notamayor:g6}"`. |
| [93](UsoArrelos2.cs#L93) | Termina aquí la función y devuelve `0`. |

Líneas [96–105](UsoArrelos2.cs#L96): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="usoarrelos2-l106"></a>

| Línea | Qué hace |
|---:|---|
| [106](UsoArrelos2.cs#L106) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [108](UsoArrelos2.cs#L108) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [109](UsoArrelos2.cs#L109) | Termina aquí la función y devuelve `(char)Console.Read()`. |

## [UsoVectores.cs](UsoVectores.cs)

Sigue los datos desde el mensaje «Lista de los estudiantes» hasta «LA NOTA MAYOR ES».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/UsoVectores.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="usovectores-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](UsoVectores.cs#L2) | Habilita los tipos de `System`. |
| [3](UsoVectores.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](UsoVectores.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](UsoVectores.cs#L7) | Define `class Estudiantes`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](UsoVectores.cs#L9) | Guarda `""` en `matricula`. |
| [10](UsoVectores.cs#L10) | Guarda `""` en `primernombre`. |
| [11](UsoVectores.cs#L11) | Guarda `""` en `primerapellido`. |
| [12](UsoVectores.cs#L12) | Guarda `0` en `edad`. |
| [13](UsoVectores.cs#L13) | Guarda `'\0'` en `sexo`. |
| [14](UsoVectores.cs#L14) | Guarda `0` en `notafinal`. |
| [15](UsoVectores.cs#L15) | Al llamar a `Copiar`, evalúa `(Estudiantes)MemberwiseClone()`. |

<a id="usovectores-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](UsoVectores.cs#L18) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [20](UsoVectores.cs#L20) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](UsoVectores.cs#L21) | Guarda `new()` en `estudiantes`. |
| [22](UsoVectores.cs#L22) | Guarda `new()` en `estudiante`. |
| [23](UsoVectores.cs#L23) | Guarda `0` en `i`. |
| [25](UsoVectores.cs#L25) | Guarda `"121128"` en `estudiante.matricula`. |
| [26](UsoVectores.cs#L26) | Guarda `"Cristian"` en `estudiante.primernombre`. |
| [27](UsoVectores.cs#L27) | Guarda `"Rosario"` en `estudiante.primerapellido`. |
| [28](UsoVectores.cs#L28) | Guarda `29` en `estudiante.edad`. |
| [29](UsoVectores.cs#L29) | Guarda `'M'` en `estudiante.sexo`. |
| [30](UsoVectores.cs#L30) | Guarda `84` en `estudiante.notafinal`. |
| [31](UsoVectores.cs#L31) | Ejecuta `estudiantes.Add(estudiante.Copiar())` con los valores disponibles en este punto. |
| [33](UsoVectores.cs#L33) | Guarda `"212321"` en `estudiante.matricula`. |
| [34](UsoVectores.cs#L34) | Guarda `"Manuel"` en `estudiante.primernombre`. |
| [35](UsoVectores.cs#L35) | Guarda `"martinez"` en `estudiante.primerapellido`. |
| [36](UsoVectores.cs#L36) | Guarda `36` en `estudiante.edad`. |
| [37](UsoVectores.cs#L37) | Guarda `'M'` en `estudiante.sexo`. |
| [38](UsoVectores.cs#L38) | Guarda `93` en `estudiante.notafinal`. |
| [39](UsoVectores.cs#L39) | Ejecuta `estudiantes.Add(estudiante.Copiar())` con los valores disponibles en este punto. |
| [41](UsoVectores.cs#L41) | Guarda `"323651"` en `estudiante.matricula`. |
| [42](UsoVectores.cs#L42) | Guarda `"Madelin"` en `estudiante.primernombre`. |
| [43](UsoVectores.cs#L43) | Guarda `"Baez"` en `estudiante.primerapellido`. |
| [44](UsoVectores.cs#L44) | Guarda `19` en `estudiante.edad`. |
| [45](UsoVectores.cs#L45) | Guarda `'F'` en `estudiante.sexo`. |
| [46](UsoVectores.cs#L46) | Guarda `78` en `estudiante.notafinal`. |
| [47](UsoVectores.cs#L47) | Ejecuta `estudiantes.Add(estudiante.Copiar())` con los valores disponibles en este punto. |
| [49](UsoVectores.cs#L49) | Guarda `"214659"` en `estudiante.matricula`. |
| [50](UsoVectores.cs#L50) | Guarda `"Esther"` en `estudiante.primernombre`. |
| [51](UsoVectores.cs#L51) | Guarda `"Beltre"` en `estudiante.primerapellido`. |
| [52](UsoVectores.cs#L52) | Guarda `18` en `estudiante.edad`. |
| [53](UsoVectores.cs#L53) | Guarda `'F'` en `estudiante.sexo`. |
| [54](UsoVectores.cs#L54) | Guarda `71` en `estudiante.notafinal`. |
| [55](UsoVectores.cs#L55) | Ejecuta `estudiantes.Add(estudiante.Copiar())` con los valores disponibles en este punto. |
| [56](UsoVectores.cs#L56) | Imprime `"\nLista de los estudiantes:"`. |
| [57](UsoVectores.cs#L57) | Imprime `"Matricula \| Nombre \| Apellido \| Edad \| Sexo \| Nota"`. |
| [58](UsoVectores.cs#L58) | Imprime `"------------------------------------------------"`. |
| [59](UsoVectores.cs#L59) | Guarda `0` en `i`. |
| [60](UsoVectores.cs#L60) | Repite el bloque mientras `i < estudiantes.Count` se cumple. |
| [62](UsoVectores.cs#L62) | Imprime `$"{estudiantes[i].matricula} \| {estudiantes[i].primernombre} \| {estudiantes[i].primerapellido} \| {estudia…`. |
| [63](UsoVectores.cs#L63) | Incrementa `i` en una unidad. |
| [65](UsoVectores.cs#L65) | Guarda `estudiantes[0].notafinal` en `notamayor`. |
| [66](UsoVectores.cs#L66) | Guarda `1` en `i`. |
| [67](UsoVectores.cs#L67) | Repite el bloque mientras `i < estudiantes.Count` se cumple. |
| [69](UsoVectores.cs#L69) | Toma esta rama si `estudiantes[i].notafinal > notamayor` se cumple. |
| [71](UsoVectores.cs#L71) | Guarda `estudiantes[i].notafinal` en `notamayor`. |
| [73](UsoVectores.cs#L73) | Incrementa `i` en una unidad. |
| [75](UsoVectores.cs#L75) | Imprime `$"\nLA NOTA MAYOR ES: {notamayor:g6}"`. |
| [76](UsoVectores.cs#L76) | Termina aquí la función y devuelve `0`. |

## [UsoVectores2.cs](UsoVectores2.cs)

Sigue los datos desde el mensaje «DATOS DEL ESTUDIANTE» hasta «LA NOTA MAYOR ES».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/UsoVectores2.cpp).

**Prueba:** comparación con C++. Entrada: `0 ↵ Ana ↵ Ruiz ↵ 20 F 70 ↵ 1 ↵ Ana ↵ Ruiz ↵ 20 F 71 ↵ 2 ↵ Ana ↵ Ruiz ↵ 20 F 72 ↵ 3 ↵ Ana ↵ Ruiz ↵ 20 F 73`.

Líneas [1–17](UsoVectores2.cs#L1): `// Sigue los datos desde el mensaje «DATOS DEL ESTUDIANTE» hasta «LA NOTA MAYOR ES».`. Las instrucciones se repiten en [UsoVectores.cs, desde la línea 1](UsoVectores.cs#L1); [leer la explicación línea por línea](EXPLICACIONES.md#usovectores-l1).

<a id="usovectores2-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](UsoVectores2.cs#L18) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [20](UsoVectores2.cs#L20) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](UsoVectores2.cs#L21) | Guarda `new()` en `estudiantes`. |
| [22](UsoVectores2.cs#L22) | Guarda `new()` en `estudiante`. |
| [23](UsoVectores2.cs#L23) | Guarda `4` en `CANTIDAD`. |
| [24](UsoVectores2.cs#L24) | Guarda `0` en `numero`. |
| [25](UsoVectores2.cs#L25) | Guarda `0` en `i`. |
| [26](UsoVectores2.cs#L26) | Guarda `0` en `numero`. |
| [27](UsoVectores2.cs#L27) | Repite el bloque mientras `numero < CANTIDAD` se cumple. |
| [29](UsoVectores2.cs#L29) | Imprime `$"\nDATOS DEL ESTUDIANTE {numero + 1}"`. |
| [30](UsoVectores2.cs#L30) | Muestra sin cambiar de línea `"Matricula: "`. |
| [31](UsoVectores2.cs#L31) | Lee una línea completa para `estudiante.matricula`. |
| [32](UsoVectores2.cs#L32) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [33](UsoVectores2.cs#L33) | Lee una línea completa para `estudiante.primernombre`. |
| [34](UsoVectores2.cs#L34) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [35](UsoVectores2.cs#L35) | Lee una línea completa para `estudiante.primerapellido`. |
| [36](UsoVectores2.cs#L36) | Muestra sin cambiar de línea `"Edad: "`. |
| [37](UsoVectores2.cs#L37) | Lee el siguiente dato y lo convierte a número para `estudiante.edad`. |
| [38](UsoVectores2.cs#L38) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [39](UsoVectores2.cs#L39) | Guarda `LeerLetra()` en `estudiante.sexo`. |
| [40](UsoVectores2.cs#L40) | Muestra sin cambiar de línea `"Nota final: "`. |
| [41](UsoVectores2.cs#L41) | Lee el siguiente dato y lo convierte a número para `estudiante.notafinal`. |
| [42](UsoVectores2.cs#L42) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [43](UsoVectores2.cs#L43) | Ejecuta `estudiantes.Add(estudiante.Copiar())` con los valores disponibles en este punto. |
| [44](UsoVectores2.cs#L44) | Incrementa `numero` en una unidad. |
| [46](UsoVectores2.cs#L46) | Imprime `"\nLista de los estudiantes:"`. |
| [47](UsoVectores2.cs#L47) | Imprime `"Matricula \| Nombre \| Apellido \| Edad \| Sexo \| Nota"`. |
| [48](UsoVectores2.cs#L48) | Imprime `"------------------------------------------------"`. |
| [49](UsoVectores2.cs#L49) | Guarda `0` en `i`. |
| [50](UsoVectores2.cs#L50) | Repite el bloque mientras `i < estudiantes.Count` se cumple. |
| [52](UsoVectores2.cs#L52) | Imprime `$"{estudiantes[i].matricula} \| {estudiantes[i].primernombre} \| {estudiantes[i].primerapellido} \| {estudia…`. |
| [53](UsoVectores2.cs#L53) | Incrementa `i` en una unidad. |
| [55](UsoVectores2.cs#L55) | Guarda `estudiantes[0].notafinal` en `notamayor`. |
| [56](UsoVectores2.cs#L56) | Guarda `1` en `i`. |
| [57](UsoVectores2.cs#L57) | Repite el bloque mientras `i < estudiantes.Count` se cumple. |
| [59](UsoVectores2.cs#L59) | Toma esta rama si `estudiantes[i].notafinal > notamayor` se cumple. |
| [61](UsoVectores2.cs#L61) | Guarda `estudiantes[i].notafinal` en `notamayor`. |
| [63](UsoVectores2.cs#L63) | Incrementa `i` en una unidad. |
| [65](UsoVectores2.cs#L65) | Imprime `$"\nLA NOTA MAYOR ES: {notamayor:g6}"`. |
| [66](UsoVectores2.cs#L66) | Termina aquí la función y devuelve `0`. |

Líneas [69–78](UsoVectores2.cs#L69): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="usovectores2-l79"></a>

| Línea | Qué hace |
|---:|---|
| [79](UsoVectores2.cs#L79) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [81](UsoVectores2.cs#L81) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [82](UsoVectores2.cs#L82) | Termina aquí la función y devuelve `(char)Console.Read()`. |

## [ej-vector.cs](ej-vector.cs)

Práctica ej-vector: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/ej-vector.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ej-vector-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej-vector.cs#L2) | Habilita los tipos de `System`. |
| [3](ej-vector.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](ej-vector.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej-vector-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](ej-vector.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](ej-vector.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](ej-vector.cs#L10) | Guarda `new()` en `edades`. |
| [12](ej-vector.cs#L12) | Guarda `0` en `numero`. |
| [15](ej-vector.cs#L15) | Guarda `25` en `numero`. |
| [17](ej-vector.cs#L17) | Ejecuta `edades.Add(numero)` con los valores disponibles en este punto. |
| [20](ej-vector.cs#L20) | Guarda `30` en `numero`. |
| [21](ej-vector.cs#L21) | Ejecuta `edades.Add(numero)` con los valores disponibles en este punto. |
| [24](ej-vector.cs#L24) | Ejecuta `edades.Add(18)` con los valores disponibles en este punto. |
| [26](ej-vector.cs#L26) | Termina aquí la función y devuelve `0`. |

## [primerparcial2.0.cs](primerparcial2.0.cs)

Sigue los datos desde el mensaje «DATOS DEL ESTUDIANTE 1» hasta «LA NOTA MAYOR ES».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/primerparcial2.0.cpp).

**Prueba:** comparación con C++. Entrada: `0 ↵ Ana ↵ Ruiz ↵ 20 F 70 ↵ 1 ↵ Ana ↵ Ruiz ↵ 20 F 71 ↵ 2 ↵ Ana ↵ Ruiz ↵ 20 F 72 ↵ 3 ↵ Ana ↵ Ruiz ↵ 20 F 73`.

<a id="primerparcial20-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](primerparcial2.0.cs#L2) | Habilita los tipos de `System`. |
| [4](primerparcial2.0.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](primerparcial2.0.cs#L6) | Define `class Estudiantes`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](primerparcial2.0.cs#L8) | Guarda `""` en `matricula`. |
| [9](primerparcial2.0.cs#L9) | Guarda `""` en `primernombre`. |
| [10](primerparcial2.0.cs#L10) | Guarda `""` en `primerapellido`. |
| [11](primerparcial2.0.cs#L11) | Guarda `0` en `edad`. |
| [12](primerparcial2.0.cs#L12) | Guarda `'\0'` en `sexo`. |
| [13](primerparcial2.0.cs#L13) | Guarda `0` en `notafinal`. |
| [16](primerparcial2.0.cs#L16) | Guarda `new()` en `estudiante1`. |
| [17](primerparcial2.0.cs#L17) | Guarda `new()` en `estudiante2`. |
| [18](primerparcial2.0.cs#L18) | Guarda `new()` en `estudiante3`. |
| [19](primerparcial2.0.cs#L19) | Guarda `new()` en `estudiante4`. |
| [20](primerparcial2.0.cs#L20) | Guarda `0` en `notamayor`. |

<a id="primerparcial20-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](primerparcial2.0.cs#L22) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [24](primerparcial2.0.cs#L24) | Fija el punto como separador decimal en la lectura y la impresión. |
| [25](primerparcial2.0.cs#L25) | Imprime `"DATOS DEL ESTUDIANTE 1"`. |
| [26](primerparcial2.0.cs#L26) | Muestra sin cambiar de línea `"Matricula: "`. |
| [27](primerparcial2.0.cs#L27) | Lee una línea completa para `estudiante1.matricula`. |
| [28](primerparcial2.0.cs#L28) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [29](primerparcial2.0.cs#L29) | Lee una línea completa para `estudiante1.primernombre`. |
| [30](primerparcial2.0.cs#L30) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [31](primerparcial2.0.cs#L31) | Lee una línea completa para `estudiante1.primerapellido`. |
| [32](primerparcial2.0.cs#L32) | Muestra sin cambiar de línea `"Edad: "`. |
| [33](primerparcial2.0.cs#L33) | Lee el siguiente dato y lo convierte a número para `estudiante1.edad`. |
| [34](primerparcial2.0.cs#L34) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [35](primerparcial2.0.cs#L35) | Guarda `LeerLetra()` en `estudiante1.sexo`. |
| [36](primerparcial2.0.cs#L36) | Muestra sin cambiar de línea `"Nota final: "`. |
| [37](primerparcial2.0.cs#L37) | Lee el siguiente dato y lo convierte a número para `estudiante1.notafinal`. |
| [38](primerparcial2.0.cs#L38) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [39](primerparcial2.0.cs#L39) | Imprime `"\nDATOS DEL ESTUDIANTE 2"`. |
| [40](primerparcial2.0.cs#L40) | Muestra sin cambiar de línea `"Matricula: "`. |
| [41](primerparcial2.0.cs#L41) | Lee una línea completa para `estudiante2.matricula`. |
| [42](primerparcial2.0.cs#L42) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [43](primerparcial2.0.cs#L43) | Lee una línea completa para `estudiante2.primernombre`. |
| [44](primerparcial2.0.cs#L44) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [45](primerparcial2.0.cs#L45) | Lee una línea completa para `estudiante2.primerapellido`. |
| [46](primerparcial2.0.cs#L46) | Muestra sin cambiar de línea `"Edad: "`. |
| [47](primerparcial2.0.cs#L47) | Lee el siguiente dato y lo convierte a número para `estudiante2.edad`. |
| [48](primerparcial2.0.cs#L48) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [49](primerparcial2.0.cs#L49) | Guarda `LeerLetra()` en `estudiante2.sexo`. |
| [50](primerparcial2.0.cs#L50) | Muestra sin cambiar de línea `"Nota final: "`. |
| [51](primerparcial2.0.cs#L51) | Lee el siguiente dato y lo convierte a número para `estudiante2.notafinal`. |
| [52](primerparcial2.0.cs#L52) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [53](primerparcial2.0.cs#L53) | Imprime `"\nDATOS DEL ESTUDIANTE 3"`. |
| [54](primerparcial2.0.cs#L54) | Muestra sin cambiar de línea `"Matricula: "`. |
| [55](primerparcial2.0.cs#L55) | Lee una línea completa para `estudiante3.matricula`. |
| [56](primerparcial2.0.cs#L56) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [57](primerparcial2.0.cs#L57) | Lee una línea completa para `estudiante3.primernombre`. |
| [58](primerparcial2.0.cs#L58) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [59](primerparcial2.0.cs#L59) | Lee una línea completa para `estudiante3.primerapellido`. |
| [60](primerparcial2.0.cs#L60) | Muestra sin cambiar de línea `"Edad: "`. |
| [61](primerparcial2.0.cs#L61) | Lee el siguiente dato y lo convierte a número para `estudiante3.edad`. |
| [62](primerparcial2.0.cs#L62) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [63](primerparcial2.0.cs#L63) | Guarda `LeerLetra()` en `estudiante3.sexo`. |
| [64](primerparcial2.0.cs#L64) | Muestra sin cambiar de línea `"Nota final: "`. |
| [65](primerparcial2.0.cs#L65) | Lee el siguiente dato y lo convierte a número para `estudiante3.notafinal`. |
| [66](primerparcial2.0.cs#L66) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [67](primerparcial2.0.cs#L67) | Imprime `"\nDATOS DEL ESTUDIANTE 4"`. |
| [68](primerparcial2.0.cs#L68) | Muestra sin cambiar de línea `"Matricula: "`. |
| [69](primerparcial2.0.cs#L69) | Lee una línea completa para `estudiante4.matricula`. |
| [70](primerparcial2.0.cs#L70) | Muestra sin cambiar de línea `"Primer nombre: "`. |
| [71](primerparcial2.0.cs#L71) | Lee una línea completa para `estudiante4.primernombre`. |
| [72](primerparcial2.0.cs#L72) | Muestra sin cambiar de línea `"Primer apellido: "`. |
| [73](primerparcial2.0.cs#L73) | Lee una línea completa para `estudiante4.primerapellido`. |
| [74](primerparcial2.0.cs#L74) | Muestra sin cambiar de línea `"Edad: "`. |
| [75](primerparcial2.0.cs#L75) | Lee el siguiente dato y lo convierte a número para `estudiante4.edad`. |
| [76](primerparcial2.0.cs#L76) | Muestra sin cambiar de línea `"Sexo (F o M): "`. |
| [77](primerparcial2.0.cs#L77) | Guarda `LeerLetra()` en `estudiante4.sexo`. |
| [78](primerparcial2.0.cs#L78) | Muestra sin cambiar de línea `"Nota final: "`. |
| [79](primerparcial2.0.cs#L79) | Lee el siguiente dato y lo convierte a número para `estudiante4.notafinal`. |
| [80](primerparcial2.0.cs#L80) | Imprime `"\nLista de los estudiantes:"`. |
| [81](primerparcial2.0.cs#L81) | Imprime `"Matricula \| Nombre \| Apellido \| Edad \| Sexo \| Nota"`. |
| [82](primerparcial2.0.cs#L82) | Imprime `"------------------------------------------------"`. |
| [83](primerparcial2.0.cs#L83) | Imprime `$"{estudiante1.matricula} \| {estudiante1.primernombre} \| {estudiante1.primerapellido} \| {estudiante1.edad…`. |
| [84](primerparcial2.0.cs#L84) | Imprime `$"{estudiante2.matricula} \| {estudiante2.primernombre} \| {estudiante2.primerapellido} \| {estudiante2.edad…`. |
| [85](primerparcial2.0.cs#L85) | Imprime `$"{estudiante3.matricula} \| {estudiante3.primernombre} \| {estudiante3.primerapellido} \| {estudiante3.edad…`. |
| [86](primerparcial2.0.cs#L86) | Imprime `$"{estudiante4.matricula} \| {estudiante4.primernombre} \| {estudiante4.primerapellido} \| {estudiante4.edad…`. |
| [87](primerparcial2.0.cs#L87) | Toma esta rama si `((estudiante1.notafinal >= estudiante2.notafinal) && (estudiante1.notafinal >= estudiante3.notafinal)) && (estudiante1.notafinal >= estudiante4.notafinal)` se cumple. |
| [89](primerparcial2.0.cs#L89) | Guarda `estudiante1.notafinal` en `notamayor`. |
| [91](primerparcial2.0.cs#L91) | Toma esta rama si `if (((estudiante2.notafinal >= estudiante1.notafinal) && (estudiante2.notafinal >= estudiante3.notafinal)) && (estudiante2.notafinal >= estudiante4.notafinal))` se cumple. |
| [93](primerparcial2.0.cs#L93) | Guarda `estudiante2.notafinal` en `notamayor`. |
| [95](primerparcial2.0.cs#L95) | Toma esta rama si `if (((estudiante3.notafinal >= estudiante1.notafinal) && (estudiante3.notafinal >= estudiante2.notafinal)) && (estudiante3.notafinal >= estudiante4.notafinal))` se cumple. |
| [97](primerparcial2.0.cs#L97) | Guarda `estudiante3.notafinal` en `notamayor`. |
| [99](primerparcial2.0.cs#L99) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [101](primerparcial2.0.cs#L101) | Guarda `estudiante4.notafinal` en `notamayor`. |
| [103](primerparcial2.0.cs#L103) | Imprime `$"\nLA NOTA MAYOR ES: {notamayor:g6}"`. |
| [104](primerparcial2.0.cs#L104) | Termina aquí la función y devuelve `0`. |

Líneas [107–116](primerparcial2.0.cs#L107): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="primerparcial20-l117"></a>

| Línea | Qué hace |
|---:|---|
| [117](primerparcial2.0.cs#L117) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [119](primerparcial2.0.cs#L119) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [120](primerparcial2.0.cs#L120) | Termina aquí la función y devuelve `(char)Console.Read()`. |
