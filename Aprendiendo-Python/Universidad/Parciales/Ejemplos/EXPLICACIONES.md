# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Ej1ProgramaCompleto.py](Ej1ProgramaCompleto.py)

Sigue mostrarMenu, registrar, mostrarEstudiantes, calcularEstadisticas, buscarEstudiante en el programa y observa la salida «Seleccione una opcio».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/Ejemplos/Ej1ProgramaCompleto.cpp).

**Prueba:** comparación con C++. Entrada: `1 1 Ana Ruiz 20 75 2 3 4 1 0`.

<a id="ej1programacompleto-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej1ProgramaCompleto.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](Ej1ProgramaCompleto.py#L3) | Carga `import copy` para usar sus funciones o tipos en este archivo. |
| [4](Ej1ProgramaCompleto.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](Ej1ProgramaCompleto.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="ej1programacompleto-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](Ej1ProgramaCompleto.py#L7) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](Ej1ProgramaCompleto.py#L8) | Guarda `0` en `int`. |
| [9](Ej1ProgramaCompleto.py#L9) | Guarda `""` en `str`. |
| [10](Ej1ProgramaCompleto.py#L10) | Guarda `""` en `str`. |
| [11](Ej1ProgramaCompleto.py#L11) | Guarda `0` en `int`. |
| [12](Ej1ProgramaCompleto.py#L12) | Guarda `0.0` en `float`. |

<a id="ej1programacompleto-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](Ej1ProgramaCompleto.py#L14) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](Ej1ProgramaCompleto.py#L15) | Guarda `[]` en `estudiantes`. |
| [16](Ej1ProgramaCompleto.py#L16) | Guarda `0` en `opcion`. |
| [17](Ej1ProgramaCompleto.py#L17) | Repite el bloque mientras `True` se cumple. |
| [18](Ej1ProgramaCompleto.py#L18) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [19](Ej1ProgramaCompleto.py#L19) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [20](Ej1ProgramaCompleto.py#L20) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [21](Ej1ProgramaCompleto.py#L21) | Repite el bloque mientras `opcion < 0) or (opcion > 4` se cumple. |
| [22](Ej1ProgramaCompleto.py#L22) | Muestra sin cambiar de línea `"Opcion invalida. Intente otra vez: "`. |
| [23](Ej1ProgramaCompleto.py#L23) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [24](Ej1ProgramaCompleto.py#L24) | Toma esta rama si `opcion == 1` se cumple. |
| [25](Ej1ProgramaCompleto.py#L25) | Ejecuta `registrar(estudiantes)` con los valores disponibles en este punto. |
| [26](Ej1ProgramaCompleto.py#L26) | Toma esta rama si `opcion == 2` se cumple. |
| [27](Ej1ProgramaCompleto.py#L27) | Ejecuta `mostrarEstudiantes(estudiantes)` con los valores disponibles en este punto. |
| [28](Ej1ProgramaCompleto.py#L28) | Toma esta rama si `opcion == 3` se cumple. |
| [29](Ej1ProgramaCompleto.py#L29) | Ejecuta `calcularEstadisticas(estudiantes)` con los valores disponibles en este punto. |
| [30](Ej1ProgramaCompleto.py#L30) | Toma esta rama si `opcion == 4` se cumple. |
| [31](Ej1ProgramaCompleto.py#L31) | Ejecuta `buscarEstudiante(estudiantes)` con los valores disponibles en este punto. |
| [32](Ej1ProgramaCompleto.py#L32) | Toma esta rama si `opcion == 0` se cumple. |
| [33](Ej1ProgramaCompleto.py#L33) | Imprime `"Programa finalizado."`. |
| [34](Ej1ProgramaCompleto.py#L34) | Toma esta rama si `opcion == 0` se cumple. |
| [35](Ej1ProgramaCompleto.py#L35) | Sale del ciclo o de la alternativa actual. |
| [36](Ej1ProgramaCompleto.py#L36) | Termina aquí la función y devuelve `0`. |

<a id="ej1programacompleto-l38"></a>

| Línea | Qué hace |
|---:|---|
| [38](Ej1ProgramaCompleto.py#L38) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [39](Ej1ProgramaCompleto.py#L39) | Imprime `"\n===== CONTROL DE ESTUDIANTES ====="`. |
| [40](Ej1ProgramaCompleto.py#L40) | Imprime `"1. Registrar estudiante"`. |
| [41](Ej1ProgramaCompleto.py#L41) | Imprime `"2. Mostrar estudiantes"`. |
| [42](Ej1ProgramaCompleto.py#L42) | Imprime `"3. Calcular estadisticas"`. |
| [43](Ej1ProgramaCompleto.py#L43) | Imprime `"4. Buscar por matricula"`. |
| [44](Ej1ProgramaCompleto.py#L44) | Imprime `"0. Salir"`. |

<a id="ej1programacompleto-l46"></a>

| Línea | Qué hace |
|---:|---|
| [46](Ej1ProgramaCompleto.py#L46) | Define `registrar` con los parámetros `estudiantes`. El cuerpo se ejecuta al invocarla. |
| [47](Ej1ProgramaCompleto.py#L47) | Guarda `Estudiante()` en `nuevo`. |
| [48](Ej1ProgramaCompleto.py#L48) | Guarda `False` en `repetida`. |
| [50](Ej1ProgramaCompleto.py#L50) | Toma esta rama si `len(estudiantes) >= 5` se cumple. |
| [51](Ej1ProgramaCompleto.py#L51) | Imprime `"No puede registrar mas estudiantes."`. |
| [52](Ej1ProgramaCompleto.py#L52) | Termina aquí la función. |
| [53](Ej1ProgramaCompleto.py#L53) | Imprime `"\nREGISTRO DE ESTUDIANTE"`. |
| [54](Ej1ProgramaCompleto.py#L54) | Muestra sin cambiar de línea `"Matricula: "`. |
| [55](Ej1ProgramaCompleto.py#L55) | Lee el siguiente dato y lo convierte a número para `nuevo.matricula`. |
| [57](Ej1ProgramaCompleto.py#L57) | Recorre `i in range(0, len(estudiantes))`; el límite final de `range` queda fuera del recorrido. |
| [58](Ej1ProgramaCompleto.py#L58) | Toma esta rama si `estudiantes[i].matricula == nuevo.matricula` se cumple. |
| [59](Ej1ProgramaCompleto.py#L59) | Guarda `True` en `repetida`. |
| [60](Ej1ProgramaCompleto.py#L60) | Toma esta rama si `repetida == True` se cumple. |
| [61](Ej1ProgramaCompleto.py#L61) | Imprime `"Esta matricula ya esta registrada."`. |
| [62](Ej1ProgramaCompleto.py#L62) | Termina aquí la función. |
| [63](Ej1ProgramaCompleto.py#L63) | Muestra sin cambiar de línea `"Nombre: "`. |
| [64](Ej1ProgramaCompleto.py#L64) | Lee el siguiente dato para `nuevo.nombre`. |
| [65](Ej1ProgramaCompleto.py#L65) | Muestra sin cambiar de línea `"Apellido: "`. |
| [66](Ej1ProgramaCompleto.py#L66) | Lee el siguiente dato para `nuevo.apellido`. |
| [67](Ej1ProgramaCompleto.py#L67) | Muestra sin cambiar de línea `"Edad: "`. |
| [68](Ej1ProgramaCompleto.py#L68) | Lee el siguiente dato y lo convierte a número para `nuevo.edad`. |
| [69](Ej1ProgramaCompleto.py#L69) | Repite el bloque mientras `nuevo.edad <= 0` se cumple. |
| [70](Ej1ProgramaCompleto.py#L70) | Muestra sin cambiar de línea `"Edad invalida. Introduzca otra edad: "`. |
| [71](Ej1ProgramaCompleto.py#L71) | Lee el siguiente dato y lo convierte a número para `nuevo.edad`. |
| [72](Ej1ProgramaCompleto.py#L72) | Muestra sin cambiar de línea `"Nota final: "`. |
| [73](Ej1ProgramaCompleto.py#L73) | Lee el siguiente dato y lo convierte a número para `nuevo.notaFinal`. |
| [74](Ej1ProgramaCompleto.py#L74) | Repite el bloque mientras `nuevo.notaFinal < 0) or (nuevo.notaFinal > 100` se cumple. |
| [75](Ej1ProgramaCompleto.py#L75) | Muestra sin cambiar de línea `"Nota invalida. Introduzca otra nota: "`. |
| [76](Ej1ProgramaCompleto.py#L76) | Lee el siguiente dato y lo convierte a número para `nuevo.notaFinal`. |
| [78](Ej1ProgramaCompleto.py#L78) | Ejecuta `estudiantes.append(copy.deepcopy(nuevo))` con los valores disponibles en este punto. |
| [79](Ej1ProgramaCompleto.py#L79) | Imprime `"Estudiante registrado correctamente."`. |

<a id="ej1programacompleto-l81"></a>

| Línea | Qué hace |
|---:|---|
| [81](Ej1ProgramaCompleto.py#L81) | Define `mostrarEstudiantes` con los parámetros `estudiantes`. El cuerpo se ejecuta al invocarla. |
| [82](Ej1ProgramaCompleto.py#L82) | Toma esta rama si `len(estudiantes) == 0` se cumple. |
| [83](Ej1ProgramaCompleto.py#L83) | Imprime `"No hay estudiantes registrados."`. |
| [84](Ej1ProgramaCompleto.py#L84) | Termina aquí la función. |
| [85](Ej1ProgramaCompleto.py#L85) | Imprime `"\nLISTA DE ESTUDIANTES"`. |
| [86](Ej1ProgramaCompleto.py#L86) | Imprime `f"{"Matricula":<12}{"Nombre":<15}{"Apellido":<15}{"Edad":<8}{"Nota":<10}"`. |
| [87](Ej1ProgramaCompleto.py#L87) | Recorre `i in range(0, len(estudiantes))`; el límite final de `range` queda fuera del recorrido. |
| [88](Ej1ProgramaCompleto.py#L88) | Imprime `f"{estudiantes[i].matricula:<12}{estudiantes[i].nombre:<15}{estudiantes[i].apellido:<15}{estudiantes[i].e…`. |

<a id="ej1programacompleto-l90"></a>

| Línea | Qué hace |
|---:|---|
| [90](Ej1ProgramaCompleto.py#L90) | Define `calcularEstadisticas` con los parámetros `estudiantes`. El cuerpo se ejecuta al invocarla. |
| [91](Ej1ProgramaCompleto.py#L91) | Toma esta rama si `len(estudiantes) == 0` se cumple. |
| [92](Ej1ProgramaCompleto.py#L92) | Imprime `"No hay estudiantes registrados."`. |
| [93](Ej1ProgramaCompleto.py#L93) | Termina aquí la función. |
| [94](Ej1ProgramaCompleto.py#L94) | Guarda `0` en `suma`. |
| [95](Ej1ProgramaCompleto.py#L95) | Guarda `0.0` en `promedio`. |
| [96](Ej1ProgramaCompleto.py#L96) | Guarda `estudiantes[0].notaFinal` en `mayor`. |
| [97](Ej1ProgramaCompleto.py#L97) | Guarda `estudiantes[0].notaFinal` en `menor`. |
| [98](Ej1ProgramaCompleto.py#L98) | Guarda `0` en `aprobados`. |
| [99](Ej1ProgramaCompleto.py#L99) | Guarda `0` en `reprobados`. |
| [100](Ej1ProgramaCompleto.py#L100) | Recorre `i in range(0, len(estudiantes))`; el límite final de `range` queda fuera del recorrido. |
| [102](Ej1ProgramaCompleto.py#L102) | Añade al valor anterior de `suma` la expresión `estudiantes[i].notaFinal`. |
| [104](Ej1ProgramaCompleto.py#L104) | Toma esta rama si `estudiantes[i].notaFinal > mayor` se cumple. |
| [105](Ej1ProgramaCompleto.py#L105) | Guarda `estudiantes[i].notaFinal` en `mayor`. |
| [107](Ej1ProgramaCompleto.py#L107) | Toma esta rama si `estudiantes[i].notaFinal < menor` se cumple. |
| [108](Ej1ProgramaCompleto.py#L108) | Guarda `estudiantes[i].notaFinal` en `menor`. |
| [110](Ej1ProgramaCompleto.py#L110) | Toma esta rama si `estudiantes[i].notaFinal >= 70` se cumple. |
| [111](Ej1ProgramaCompleto.py#L111) | Añade al valor anterior de `aprobados` la expresión `1`. |
| [112](Ej1ProgramaCompleto.py#L112) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [113](Ej1ProgramaCompleto.py#L113) | Añade al valor anterior de `reprobados` la expresión `1`. |
| [114](Ej1ProgramaCompleto.py#L114) | Guarda `suma / len(estudiantes)` en `promedio`. |
| [115](Ej1ProgramaCompleto.py#L115) | Imprime `"\nESTADISTICAS DEL GRUPO"`. |
| [116](Ej1ProgramaCompleto.py#L116) | Imprime `f"Cantidad: {len(estudiantes)}"`. |
| [117](Ej1ProgramaCompleto.py#L117) | Imprime `f"Promedio: {promedio:.2f}"`. |
| [118](Ej1ProgramaCompleto.py#L118) | Imprime `f"Nota mayor: {mayor:.2f}"`. |
| [119](Ej1ProgramaCompleto.py#L119) | Imprime `f"Nota menor: {menor:.2f}"`. |
| [120](Ej1ProgramaCompleto.py#L120) | Imprime `f"Aprobados: {aprobados}"`. |
| [121](Ej1ProgramaCompleto.py#L121) | Imprime `f"Reprobados: {reprobados}"`. |

<a id="ej1programacompleto-l123"></a>

| Línea | Qué hace |
|---:|---|
| [123](Ej1ProgramaCompleto.py#L123) | Define `buscarEstudiante` con los parámetros `estudiantes`. El cuerpo se ejecuta al invocarla. |
| [124](Ej1ProgramaCompleto.py#L124) | Guarda `0` en `matriculaBuscada`. |
| [125](Ej1ProgramaCompleto.py#L125) | Guarda `False` en `encontrado`. |
| [126](Ej1ProgramaCompleto.py#L126) | Toma esta rama si `len(estudiantes) == 0` se cumple. |
| [127](Ej1ProgramaCompleto.py#L127) | Imprime `"No hay estudiantes registrados."`. |
| [128](Ej1ProgramaCompleto.py#L128) | Termina aquí la función. |
| [129](Ej1ProgramaCompleto.py#L129) | Muestra sin cambiar de línea `"Introduzca la matricula a buscar: "`. |
| [130](Ej1ProgramaCompleto.py#L130) | Lee el siguiente dato y lo convierte a número para `matriculaBuscada`. |
| [131](Ej1ProgramaCompleto.py#L131) | Recorre `i in range(0, len(estudiantes))`; el límite final de `range` queda fuera del recorrido. |
| [132](Ej1ProgramaCompleto.py#L132) | Toma esta rama si `estudiantes[i].matricula == matriculaBuscada` se cumple. |
| [133](Ej1ProgramaCompleto.py#L133) | Imprime `"\nESTUDIANTE ENCONTRADO"`. |
| [134](Ej1ProgramaCompleto.py#L134) | Imprime `f"Matricula: {estudiantes[i].matricula}"`. |
| [135](Ej1ProgramaCompleto.py#L135) | Imprime `f"Nombre: {estudiantes[i].nombre}"`. |
| [136](Ej1ProgramaCompleto.py#L136) | Imprime `f"Apellido: {estudiantes[i].apellido}"`. |
| [137](Ej1ProgramaCompleto.py#L137) | Imprime `f"Edad: {estudiantes[i].edad}"`. |
| [138](Ej1ProgramaCompleto.py#L138) | Imprime `f"Nota: {estudiantes[i].notaFinal:.2f}"`. |
| [139](Ej1ProgramaCompleto.py#L139) | Guarda `True` en `encontrado`. |
| [140](Ej1ProgramaCompleto.py#L140) | Sale del ciclo o de la alternativa actual. |
| [141](Ej1ProgramaCompleto.py#L141) | Toma esta rama si `encontrado == False` se cumple. |
| [142](Ej1ProgramaCompleto.py#L142) | Imprime `"No se encontro esa matricula."`. |

<a id="ej1programacompleto-l144"></a>

| Línea | Qué hace |
|---:|---|
| [144](Ej1ProgramaCompleto.py#L144) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [145](Ej1ProgramaCompleto.py#L145) | Termina aquí la función y devuelve `next(palabras)`. |
| [147](Ej1ProgramaCompleto.py#L147) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej1programacompleto-l149"></a>

| Línea | Qué hace |
|---:|---|
| [149](Ej1ProgramaCompleto.py#L149) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [150](Ej1ProgramaCompleto.py#L150) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej2ProgramaCompleto.py](Ej2ProgramaCompleto.py)

Sigue mostrarMenu, calcularVenta en el programa y observa la salida «PRODUCTO».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/Ejemplos/Ej2ProgramaCompleto.cpp).

**Prueba:** comparación con C++. Entrada: `Pan ↵ 20 5 ↵ Agua ↵ 30 3 ↵ Jugo ↵ 50 1 ↵ 1 2 0`.

<a id="ej2programacompleto-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej2ProgramaCompleto.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](Ej2ProgramaCompleto.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](Ej2ProgramaCompleto.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="ej2programacompleto-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej2ProgramaCompleto.py#L6) | Define `class Producto`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](Ej2ProgramaCompleto.py#L7) | Guarda `""` en `str`. |
| [8](Ej2ProgramaCompleto.py#L8) | Guarda `0.0` en `float`. |
| [9](Ej2ProgramaCompleto.py#L9) | Guarda `0` en `int`. |

<a id="ej2programacompleto-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](Ej2ProgramaCompleto.py#L11) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [12](Ej2ProgramaCompleto.py#L12) | Guarda `[Producto() for _ in range(3)]` en `productos`. |
| [13](Ej2ProgramaCompleto.py#L13) | Guarda `0` en `opcion`. |
| [14](Ej2ProgramaCompleto.py#L14) | Guarda `0.0` en `totalGeneral`. |
| [16](Ej2ProgramaCompleto.py#L16) | Recorre `i in range(0, 3)`; el límite final de `range` queda fuera del recorrido. |
| [17](Ej2ProgramaCompleto.py#L17) | Imprime `f"\nPRODUCTO {i + 1}"`. |
| [18](Ej2ProgramaCompleto.py#L18) | Muestra sin cambiar de línea `"Nombre: "`. |
| [19](Ej2ProgramaCompleto.py#L19) | Lee el siguiente dato para `productos[i].nombre`. |
| [20](Ej2ProgramaCompleto.py#L20) | Muestra sin cambiar de línea `"Precio: "`. |
| [21](Ej2ProgramaCompleto.py#L21) | Lee el siguiente dato y lo convierte a número para `productos[i].precio`. |
| [22](Ej2ProgramaCompleto.py#L22) | Repite el bloque mientras `productos[i].precio <= 0` se cumple. |
| [23](Ej2ProgramaCompleto.py#L23) | Muestra sin cambiar de línea `"Precio invalido. Intente otra vez: "`. |
| [24](Ej2ProgramaCompleto.py#L24) | Lee el siguiente dato y lo convierte a número para `productos[i].precio`. |
| [25](Ej2ProgramaCompleto.py#L25) | Muestra sin cambiar de línea `"Cantidad vendida: "`. |
| [26](Ej2ProgramaCompleto.py#L26) | Lee el siguiente dato y lo convierte a número para `productos[i].cantidad`. |
| [27](Ej2ProgramaCompleto.py#L27) | Repite el bloque mientras `productos[i].cantidad < 0` se cumple. |
| [28](Ej2ProgramaCompleto.py#L28) | Muestra sin cambiar de línea `"Cantidad invalida. Intente otra vez: "`. |
| [29](Ej2ProgramaCompleto.py#L29) | Lee el siguiente dato y lo convierte a número para `productos[i].cantidad`. |
| [30](Ej2ProgramaCompleto.py#L30) | Repite el bloque mientras `True` se cumple. |
| [31](Ej2ProgramaCompleto.py#L31) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [32](Ej2ProgramaCompleto.py#L32) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [33](Ej2ProgramaCompleto.py#L33) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [34](Ej2ProgramaCompleto.py#L34) | Toma esta rama si `opcion == 1` se cumple. |
| [35](Ej2ProgramaCompleto.py#L35) | Imprime `"\nLISTA DE PRODUCTOS"`. |
| [36](Ej2ProgramaCompleto.py#L36) | Recorre `i in range(0, 3)`; el límite final de `range` queda fuera del recorrido. |
| [37](Ej2ProgramaCompleto.py#L37) | Imprime `f"\nProducto: {productos[i].nombre}"`. |
| [38](Ej2ProgramaCompleto.py#L38) | Imprime `f"Precio: {productos[i].precio:.2f}"`. |
| [39](Ej2ProgramaCompleto.py#L39) | Imprime `f"Cantidad: {productos[i].cantidad}"`. |
| [40](Ej2ProgramaCompleto.py#L40) | Imprime `f"Total: {calcularVenta(productos[i].precio, productos[i].cantidad):.2f}"`. |
| [41](Ej2ProgramaCompleto.py#L41) | Toma esta rama si `opcion == 2` se cumple. |
| [42](Ej2ProgramaCompleto.py#L42) | Guarda `0` en `totalGeneral`. |
| [43](Ej2ProgramaCompleto.py#L43) | Recorre `i in range(0, 3)`; el límite final de `range` queda fuera del recorrido. |
| [44](Ej2ProgramaCompleto.py#L44) | Añade al valor anterior de `totalGeneral` la expresión `calcularVenta(productos[i].precio, productos[i].cantidad)`. |
| [45](Ej2ProgramaCompleto.py#L45) | Imprime `f"\nTotal general de ventas: {totalGeneral:.2f}"`. |
| [46](Ej2ProgramaCompleto.py#L46) | Toma esta rama si `opcion == 0` se cumple. |
| [47](Ej2ProgramaCompleto.py#L47) | Imprime `"Programa finalizado."`. |
| [48](Ej2ProgramaCompleto.py#L48) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [49](Ej2ProgramaCompleto.py#L49) | Imprime `"Opcion invalida."`. |
| [50](Ej2ProgramaCompleto.py#L50) | Toma esta rama si `opcion == 0` se cumple. |
| [51](Ej2ProgramaCompleto.py#L51) | Sale del ciclo o de la alternativa actual. |
| [52](Ej2ProgramaCompleto.py#L52) | Termina aquí la función y devuelve `0`. |

<a id="ej2programacompleto-l54"></a>

| Línea | Qué hace |
|---:|---|
| [54](Ej2ProgramaCompleto.py#L54) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [55](Ej2ProgramaCompleto.py#L55) | Imprime `"\n===== SISTEMA DE VENTAS ====="`. |
| [56](Ej2ProgramaCompleto.py#L56) | Imprime `"1. Mostrar productos"`. |
| [57](Ej2ProgramaCompleto.py#L57) | Imprime `"2. Calcular total de ventas"`. |
| [58](Ej2ProgramaCompleto.py#L58) | Imprime `"0. Salir"`. |

<a id="ej2programacompleto-l60"></a>

| Línea | Qué hace |
|---:|---|
| [60](Ej2ProgramaCompleto.py#L60) | Define `calcularVenta` con los parámetros `precio, cantidad`. El cuerpo se ejecuta al invocarla. |
| [61](Ej2ProgramaCompleto.py#L61) | Guarda `0.0` en `total`. |
| [62](Ej2ProgramaCompleto.py#L62) | Guarda `precio * cantidad` en `total`. |
| [63](Ej2ProgramaCompleto.py#L63) | Termina aquí la función y devuelve `total`. |

<a id="ej2programacompleto-l65"></a>

| Línea | Qué hace |
|---:|---|
| [65](Ej2ProgramaCompleto.py#L65) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [66](Ej2ProgramaCompleto.py#L66) | Termina aquí la función y devuelve `next(palabras)`. |
| [68](Ej2ProgramaCompleto.py#L68) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej2programacompleto-l70"></a>

| Línea | Qué hace |
|---:|---|
| [70](Ej2ProgramaCompleto.py#L70) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [71](Ej2ProgramaCompleto.py#L71) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej3ProgramaCompleto.py](Ej3ProgramaCompleto.py)

Sigue mostrarMenu, estaAprobado, obtenerMayor en el programa y observa la salida «ESTUDIANTE».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/Ejemplos/Ej3ProgramaCompleto.cpp).

**Prueba:** comparación con C++. Entrada: `A ↵ 18 70 ↵ B ↵ 18 70 ↵ C ↵ 18 70 ↵ D ↵ 18 70 ↵ E ↵ 18 70 ↵ 1 2 0`.

<a id="ej3programacompleto-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej3ProgramaCompleto.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](Ej3ProgramaCompleto.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](Ej3ProgramaCompleto.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="ej3programacompleto-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej3ProgramaCompleto.py#L6) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](Ej3ProgramaCompleto.py#L7) | Guarda `""` en `str`. |
| [8](Ej3ProgramaCompleto.py#L8) | Guarda `0` en `int`. |
| [9](Ej3ProgramaCompleto.py#L9) | Guarda `0.0` en `float`. |

<a id="ej3programacompleto-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](Ej3ProgramaCompleto.py#L11) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [12](Ej3ProgramaCompleto.py#L12) | Guarda `[Estudiante() for _ in range(5)]` en `estudiantes`. |
| [13](Ej3ProgramaCompleto.py#L13) | Guarda `0` en `opcion`. |
| [14](Ej3ProgramaCompleto.py#L14) | Guarda `0` en `aprobados`. |
| [15](Ej3ProgramaCompleto.py#L15) | Guarda `0.0` en `suma`. |
| [16](Ej3ProgramaCompleto.py#L16) | Guarda `0.0` en `promedio`. |
| [17](Ej3ProgramaCompleto.py#L17) | Guarda `0.0` en `mayor`. |
| [19](Ej3ProgramaCompleto.py#L19) | Recorre `i in range(0, 5)`; el límite final de `range` queda fuera del recorrido. |
| [20](Ej3ProgramaCompleto.py#L20) | Imprime `f"\nESTUDIANTE {i + 1}"`. |
| [21](Ej3ProgramaCompleto.py#L21) | Muestra sin cambiar de línea `"Nombre: "`. |
| [22](Ej3ProgramaCompleto.py#L22) | Lee el siguiente dato para `estudiantes[i].nombre`. |
| [23](Ej3ProgramaCompleto.py#L23) | Muestra sin cambiar de línea `"Edad: "`. |
| [24](Ej3ProgramaCompleto.py#L24) | Lee el siguiente dato y lo convierte a número para `estudiantes[i].edad`. |
| [25](Ej3ProgramaCompleto.py#L25) | Repite el bloque mientras `estudiantes[i].edad <= 0` se cumple. |
| [26](Ej3ProgramaCompleto.py#L26) | Muestra sin cambiar de línea `"Edad invalida. Introduzca otra: "`. |
| [27](Ej3ProgramaCompleto.py#L27) | Lee el siguiente dato y lo convierte a número para `estudiantes[i].edad`. |
| [28](Ej3ProgramaCompleto.py#L28) | Muestra sin cambiar de línea `"Nota final: "`. |
| [29](Ej3ProgramaCompleto.py#L29) | Lee el siguiente dato y lo convierte a número para `estudiantes[i].nota`. |
| [30](Ej3ProgramaCompleto.py#L30) | Repite el bloque mientras `estudiantes[i].nota < 0) or (estudiantes[i].nota > 100` se cumple. |
| [31](Ej3ProgramaCompleto.py#L31) | Muestra sin cambiar de línea `"Nota invalida. Introduzca otra: "`. |
| [32](Ej3ProgramaCompleto.py#L32) | Lee el siguiente dato y lo convierte a número para `estudiantes[i].nota`. |
| [33](Ej3ProgramaCompleto.py#L33) | Repite el bloque mientras `True` se cumple. |
| [34](Ej3ProgramaCompleto.py#L34) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [35](Ej3ProgramaCompleto.py#L35) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [36](Ej3ProgramaCompleto.py#L36) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [37](Ej3ProgramaCompleto.py#L37) | Toma esta rama si `opcion == 1` se cumple. |
| [38](Ej3ProgramaCompleto.py#L38) | Imprime `"\nLISTA DE ESTUDIANTES"`. |
| [39](Ej3ProgramaCompleto.py#L39) | Recorre `i in range(0, 5)`; el límite final de `range` queda fuera del recorrido. |
| [40](Ej3ProgramaCompleto.py#L40) | Imprime `f"\nNombre: {estudiantes[i].nombre}"`. |
| [41](Ej3ProgramaCompleto.py#L41) | Imprime `f"Edad: {estudiantes[i].edad}"`. |
| [42](Ej3ProgramaCompleto.py#L42) | Imprime `f"Nota: {estudiantes[i].nota:.2f}"`. |
| [43](Ej3ProgramaCompleto.py#L43) | Toma esta rama si `estaAprobado(estudiantes[i].nota)` se cumple. |
| [44](Ej3ProgramaCompleto.py#L44) | Imprime `"Estado: Aprobado"`. |
| [45](Ej3ProgramaCompleto.py#L45) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [46](Ej3ProgramaCompleto.py#L46) | Imprime `"Estado: Reprobado"`. |
| [47](Ej3ProgramaCompleto.py#L47) | Toma esta rama si `opcion == 2` se cumple. |
| [48](Ej3ProgramaCompleto.py#L48) | Guarda `0` en `suma`. |
| [49](Ej3ProgramaCompleto.py#L49) | Guarda `0` en `aprobados`. |
| [50](Ej3ProgramaCompleto.py#L50) | Guarda `estudiantes[0].nota` en `mayor`. |
| [51](Ej3ProgramaCompleto.py#L51) | Recorre `i in range(0, 5)`; el límite final de `range` queda fuera del recorrido. |
| [52](Ej3ProgramaCompleto.py#L52) | Añade al valor anterior de `suma` la expresión `estudiantes[i].nota`. |
| [53](Ej3ProgramaCompleto.py#L53) | Guarda `obtenerMayor(mayor, estudiantes[i].nota)` en `mayor`. |
| [54](Ej3ProgramaCompleto.py#L54) | Toma esta rama si `estaAprobado(estudiantes[i].nota)` se cumple. |
| [55](Ej3ProgramaCompleto.py#L55) | Añade al valor anterior de `aprobados` la expresión `1`. |
| [56](Ej3ProgramaCompleto.py#L56) | Guarda `suma / 5` en `promedio`. |
| [57](Ej3ProgramaCompleto.py#L57) | Imprime `"\nESTADISTICAS"`. |
| [58](Ej3ProgramaCompleto.py#L58) | Imprime `f"Promedio: {promedio:.2f}"`. |
| [59](Ej3ProgramaCompleto.py#L59) | Imprime `f"Nota mayor: {mayor:.2f}"`. |
| [60](Ej3ProgramaCompleto.py#L60) | Imprime `f"Aprobados: {aprobados}"`. |
| [61](Ej3ProgramaCompleto.py#L61) | Imprime `f"Reprobados: {5 - aprobados}"`. |
| [62](Ej3ProgramaCompleto.py#L62) | Toma esta rama si `opcion == 0` se cumple. |
| [63](Ej3ProgramaCompleto.py#L63) | Imprime `"Programa finalizado."`. |
| [64](Ej3ProgramaCompleto.py#L64) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [65](Ej3ProgramaCompleto.py#L65) | Imprime `"Opcion invalida."`. |
| [66](Ej3ProgramaCompleto.py#L66) | Toma esta rama si `opcion == 0` se cumple. |
| [67](Ej3ProgramaCompleto.py#L67) | Sale del ciclo o de la alternativa actual. |
| [68](Ej3ProgramaCompleto.py#L68) | Termina aquí la función y devuelve `0`. |

<a id="ej3programacompleto-l70"></a>

| Línea | Qué hace |
|---:|---|
| [70](Ej3ProgramaCompleto.py#L70) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [71](Ej3ProgramaCompleto.py#L71) | Imprime `"\n===== CONTROL DE CALIFICACIONES ====="`. |
| [72](Ej3ProgramaCompleto.py#L72) | Imprime `"1. Mostrar estudiantes"`. |
| [73](Ej3ProgramaCompleto.py#L73) | Imprime `"2. Calcular estadisticas"`. |
| [74](Ej3ProgramaCompleto.py#L74) | Imprime `"0. Salir"`. |

<a id="ej3programacompleto-l76"></a>

| Línea | Qué hace |
|---:|---|
| [76](Ej3ProgramaCompleto.py#L76) | Define `estaAprobado` con los parámetros `nota`. El cuerpo se ejecuta al invocarla. |
| [77](Ej3ProgramaCompleto.py#L77) | Toma esta rama si `nota >= 70` se cumple. |
| [78](Ej3ProgramaCompleto.py#L78) | Termina aquí la función y devuelve `True`. |
| [79](Ej3ProgramaCompleto.py#L79) | Termina aquí la función y devuelve `False`. |

<a id="ej3programacompleto-l81"></a>

| Línea | Qué hace |
|---:|---|
| [81](Ej3ProgramaCompleto.py#L81) | Define `obtenerMayor` con los parámetros `nota1, nota2`. El cuerpo se ejecuta al invocarla. |
| [82](Ej3ProgramaCompleto.py#L82) | Toma esta rama si `nota1 > nota2` se cumple. |
| [83](Ej3ProgramaCompleto.py#L83) | Termina aquí la función y devuelve `nota1`. |
| [84](Ej3ProgramaCompleto.py#L84) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [85](Ej3ProgramaCompleto.py#L85) | Termina aquí la función y devuelve `nota2`. |

<a id="ej3programacompleto-l87"></a>

| Línea | Qué hace |
|---:|---|
| [87](Ej3ProgramaCompleto.py#L87) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [88](Ej3ProgramaCompleto.py#L88) | Termina aquí la función y devuelve `next(palabras)`. |
| [90](Ej3ProgramaCompleto.py#L90) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej3programacompleto-l92"></a>

| Línea | Qué hace |
|---:|---|
| [92](Ej3ProgramaCompleto.py#L92) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [93](Ej3ProgramaCompleto.py#L93) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Ej4ProgramaCompleto.py](Ej4ProgramaCompleto.py)

Sigue mostrarMenu, calcularHoras, calcularSalario, horasValidas en el programa y observa la salida «EMPLEADO».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/Ejemplos/Ej4ProgramaCompleto.cpp).

**Prueba:** comparación con C++. Entrada: `A ↵ 50 1 2 3 4 5 6 7 ↵ B ↵ 50 1 2 3 4 5 6 7 ↵ C ↵ 50 1 2 3 4 5 6 7 ↵ 1 2 3 0`.

<a id="ej4programacompleto-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej4ProgramaCompleto.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](Ej4ProgramaCompleto.py#L3) | Carga `from dataclasses import dataclass, field` para usar sus funciones o tipos en este archivo. |
| [5](Ej4ProgramaCompleto.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="ej4programacompleto-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej4ProgramaCompleto.py#L6) | Define `class Empleado`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](Ej4ProgramaCompleto.py#L7) | Guarda `""` en `str`. |
| [8](Ej4ProgramaCompleto.py#L8) | Guarda `0.0` en `float`. |
| [9](Ej4ProgramaCompleto.py#L9) | Guarda `field(default_factory=lambda: [0] * 7)` en `list`. |

<a id="ej4programacompleto-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](Ej4ProgramaCompleto.py#L11) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [12](Ej4ProgramaCompleto.py#L12) | Guarda `[Empleado() for _ in range(3)]` en `empleados`. |
| [13](Ej4ProgramaCompleto.py#L13) | Guarda `0` en `opcion`. |
| [14](Ej4ProgramaCompleto.py#L14) | Guarda `0` en `totalHoras`. |
| [15](Ej4ProgramaCompleto.py#L15) | Guarda `0` en `contador`. |
| [16](Ej4ProgramaCompleto.py#L16) | Guarda `0.0` en `salario`. |
| [17](Ej4ProgramaCompleto.py#L17) | Guarda `0.0` en `totalGeneral`. |
| [18](Ej4ProgramaCompleto.py#L18) | Guarda `0.0` en `salarioMayor`. |
| [19](Ej4ProgramaCompleto.py#L19) | Guarda `""` en `nombreMayor`. |
| [21](Ej4ProgramaCompleto.py#L21) | Recorre `i in range(0, len(empleados))`; el límite final de `range` queda fuera del recorrido. |
| [22](Ej4ProgramaCompleto.py#L22) | Imprime `f"\nEMPLEADO {i + 1}"`. |
| [23](Ej4ProgramaCompleto.py#L23) | Muestra sin cambiar de línea `"Nombre: "`. |
| [24](Ej4ProgramaCompleto.py#L24) | Lee el siguiente dato para `empleados[i].nombre`. |
| [25](Ej4ProgramaCompleto.py#L25) | Muestra sin cambiar de línea `"Tarifa por hora: "`. |
| [26](Ej4ProgramaCompleto.py#L26) | Lee el siguiente dato y lo convierte a número para `empleados[i].tarifa`. |
| [27](Ej4ProgramaCompleto.py#L27) | Repite el bloque mientras `empleados[i].tarifa <= 0` se cumple. |
| [28](Ej4ProgramaCompleto.py#L28) | Muestra sin cambiar de línea `"Tarifa invalida. Intente otra vez: "`. |
| [29](Ej4ProgramaCompleto.py#L29) | Lee el siguiente dato y lo convierte a número para `empleados[i].tarifa`. |
| [31](Ej4ProgramaCompleto.py#L31) | Recorre `j in range(0, 7)`; el límite final de `range` queda fuera del recorrido. |
| [32](Ej4ProgramaCompleto.py#L32) | Muestra sin cambiar de línea `f"Horas del dia {j + 1}: "`. |
| [33](Ej4ProgramaCompleto.py#L33) | Lee el siguiente dato y lo convierte a número para `empleados[i].horas[j]`. |
| [34](Ej4ProgramaCompleto.py#L34) | Repite el bloque mientras `not (horasValidas(empleados[i].horas[j]))` se cumple. |
| [35](Ej4ProgramaCompleto.py#L35) | Muestra sin cambiar de línea `"Horas invalidas (0 a 12): "`. |
| [36](Ej4ProgramaCompleto.py#L36) | Lee el siguiente dato y lo convierte a número para `empleados[i].horas[j]`. |
| [37](Ej4ProgramaCompleto.py#L37) | Repite el bloque mientras `True` se cumple. |
| [38](Ej4ProgramaCompleto.py#L38) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [39](Ej4ProgramaCompleto.py#L39) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [40](Ej4ProgramaCompleto.py#L40) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [41](Ej4ProgramaCompleto.py#L41) | Repite el bloque mientras `opcion < 0) or (opcion > 3` se cumple. |
| [42](Ej4ProgramaCompleto.py#L42) | Muestra sin cambiar de línea `"Opcion invalida: "`. |
| [43](Ej4ProgramaCompleto.py#L43) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [44](Ej4ProgramaCompleto.py#L44) | Toma esta rama si `opcion == 1` se cumple. |
| [45](Ej4ProgramaCompleto.py#L45) | Imprime `"\nREPORTE DE EMPLEADOS"`. |
| [46](Ej4ProgramaCompleto.py#L46) | Recorre `i in range(0, len(empleados))`; el límite final de `range` queda fuera del recorrido. |
| [47](Ej4ProgramaCompleto.py#L47) | Guarda `calcularHoras(empleados[i])` en `totalHoras`. |
| [48](Ej4ProgramaCompleto.py#L48) | Guarda `calcularSalario(empleados[i])` en `salario`. |
| [49](Ej4ProgramaCompleto.py#L49) | Imprime `f"\nEmpleado: {empleados[i].nombre}"`. |
| [50](Ej4ProgramaCompleto.py#L50) | Muestra sin cambiar de línea `"Horas por dia: "`. |
| [51](Ej4ProgramaCompleto.py#L51) | Recorre `j in range(0, 7)`; el límite final de `range` queda fuera del recorrido. |
| [52](Ej4ProgramaCompleto.py#L52) | Muestra sin cambiar de línea `f"{empleados[i].horas[j]} "`. |
| [53](Ej4ProgramaCompleto.py#L53) | Termina la línea de salida. |
| [54](Ej4ProgramaCompleto.py#L54) | Imprime `f"Total de horas: {totalHoras}"`. |
| [55](Ej4ProgramaCompleto.py#L55) | Imprime `f"Tarifa: {empleados[i].tarifa:.2f}"`. |
| [56](Ej4ProgramaCompleto.py#L56) | Imprime `f"Salario semanal: {salario:.2f}"`. |
| [57](Ej4ProgramaCompleto.py#L57) | Toma esta rama si `opcion == 2` se cumple. |
| [58](Ej4ProgramaCompleto.py#L58) | Guarda `0` en `totalGeneral`. |
| [59](Ej4ProgramaCompleto.py#L59) | Guarda `0` en `contador`. |
| [60](Ej4ProgramaCompleto.py#L60) | Recorre `i in range(0, len(empleados))`; el límite final de `range` queda fuera del recorrido. |
| [61](Ej4ProgramaCompleto.py#L61) | Guarda `calcularSalario(empleados[i])` en `salario`. |
| [62](Ej4ProgramaCompleto.py#L62) | Añade al valor anterior de `totalGeneral` la expresión `salario`. |
| [63](Ej4ProgramaCompleto.py#L63) | Toma esta rama si `salario > 3000` se cumple. |
| [64](Ej4ProgramaCompleto.py#L64) | Añade al valor anterior de `contador` la expresión `1`. |
| [65](Ej4ProgramaCompleto.py#L65) | Imprime `"\nTOTAL DE NOMINA"`. |
| [66](Ej4ProgramaCompleto.py#L66) | Imprime `f"Total a pagar: {totalGeneral:.2f}"`. |
| [67](Ej4ProgramaCompleto.py#L67) | Imprime `f"Empleados con salario mayor a 3000: {contador}"`. |
| [68](Ej4ProgramaCompleto.py#L68) | Toma esta rama si `opcion == 3` se cumple. |
| [69](Ej4ProgramaCompleto.py#L69) | Guarda `calcularSalario(empleados[0])` en `salarioMayor`. |
| [70](Ej4ProgramaCompleto.py#L70) | Guarda `empleados[0].nombre` en `nombreMayor`. |
| [71](Ej4ProgramaCompleto.py#L71) | Recorre `i in range(1, len(empleados))`; el límite final de `range` queda fuera del recorrido. |
| [72](Ej4ProgramaCompleto.py#L72) | Guarda `calcularSalario(empleados[i])` en `salario`. |
| [73](Ej4ProgramaCompleto.py#L73) | Toma esta rama si `salario > salarioMayor` se cumple. |
| [74](Ej4ProgramaCompleto.py#L74) | Guarda `salario` en `salarioMayor`. |
| [75](Ej4ProgramaCompleto.py#L75) | Guarda `empleados[i].nombre` en `nombreMayor`. |
| [76](Ej4ProgramaCompleto.py#L76) | Imprime `"\nEMPLEADO CON MAYOR SALARIO"`. |
| [77](Ej4ProgramaCompleto.py#L77) | Imprime `f"Nombre: {nombreMayor}"`. |
| [78](Ej4ProgramaCompleto.py#L78) | Imprime `f"Salario: {salarioMayor:.2f}"`. |
| [79](Ej4ProgramaCompleto.py#L79) | Toma esta rama si `opcion == 0` se cumple. |
| [80](Ej4ProgramaCompleto.py#L80) | Imprime `"Programa finalizado."`. |
| [81](Ej4ProgramaCompleto.py#L81) | Toma esta rama si `opcion == 0` se cumple. |
| [82](Ej4ProgramaCompleto.py#L82) | Sale del ciclo o de la alternativa actual. |
| [83](Ej4ProgramaCompleto.py#L83) | Termina aquí la función y devuelve `0`. |

<a id="ej4programacompleto-l85"></a>

| Línea | Qué hace |
|---:|---|
| [85](Ej4ProgramaCompleto.py#L85) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [86](Ej4ProgramaCompleto.py#L86) | Imprime `"\n===== CONTROL DE EMPLEADOS ====="`. |
| [87](Ej4ProgramaCompleto.py#L87) | Imprime `"1. Mostrar empleados y salarios"`. |
| [88](Ej4ProgramaCompleto.py#L88) | Imprime `"2. Calcular nomina total"`. |
| [89](Ej4ProgramaCompleto.py#L89) | Imprime `"3. Mostrar empleado con mayor salario"`. |
| [90](Ej4ProgramaCompleto.py#L90) | Imprime `"0. Salir"`. |

<a id="ej4programacompleto-l92"></a>

| Línea | Qué hace |
|---:|---|
| [92](Ej4ProgramaCompleto.py#L92) | Define `calcularHoras` con los parámetros `empleado`. El cuerpo se ejecuta al invocarla. |
| [93](Ej4ProgramaCompleto.py#L93) | Guarda `0` en `suma`. |
| [94](Ej4ProgramaCompleto.py#L94) | Recorre `i in range(0, 7)`; el límite final de `range` queda fuera del recorrido. |
| [95](Ej4ProgramaCompleto.py#L95) | Añade al valor anterior de `suma` la expresión `empleado.horas[i]`. |
| [96](Ej4ProgramaCompleto.py#L96) | Termina aquí la función y devuelve `suma`. |

<a id="ej4programacompleto-l98"></a>

| Línea | Qué hace |
|---:|---|
| [98](Ej4ProgramaCompleto.py#L98) | Define `calcularSalario` con los parámetros `empleado`. El cuerpo se ejecuta al invocarla. |
| [99](Ej4ProgramaCompleto.py#L99) | Guarda `0` en `horasTotales`. |
| [100](Ej4ProgramaCompleto.py#L100) | Guarda `0.0` en `salario`. |
| [101](Ej4ProgramaCompleto.py#L101) | Guarda `calcularHoras(empleado)` en `horasTotales`. |
| [102](Ej4ProgramaCompleto.py#L102) | Guarda `horasTotales * empleado.tarifa` en `salario`. |
| [103](Ej4ProgramaCompleto.py#L103) | Termina aquí la función y devuelve `salario`. |

<a id="ej4programacompleto-l105"></a>

| Línea | Qué hace |
|---:|---|
| [105](Ej4ProgramaCompleto.py#L105) | Define `horasValidas` con los parámetros `cantidad`. El cuerpo se ejecuta al invocarla. |
| [106](Ej4ProgramaCompleto.py#L106) | Toma esta rama si `cantidad >= 0) and (cantidad <= 12` se cumple. |
| [107](Ej4ProgramaCompleto.py#L107) | Termina aquí la función y devuelve `True`. |
| [108](Ej4ProgramaCompleto.py#L108) | Termina aquí la función y devuelve `False`. |

<a id="ej4programacompleto-l110"></a>

| Línea | Qué hace |
|---:|---|
| [110](Ej4ProgramaCompleto.py#L110) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [111](Ej4ProgramaCompleto.py#L111) | Termina aquí la función y devuelve `next(palabras)`. |
| [113](Ej4ProgramaCompleto.py#L113) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej4programacompleto-l115"></a>

| Línea | Qué hace |
|---:|---|
| [115](Ej4ProgramaCompleto.py#L115) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [116](Ej4ProgramaCompleto.py#L116) | Ejecuta el programa principal y entrega su código de salida al sistema. |
