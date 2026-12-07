# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Ej1ProgramaCompleto.cs](Ej1ProgramaCompleto.cs)

Sigue mostrarMenu, registrar, mostrarEstudiantes, calcularEstadisticas, buscarEstudiante en el programa y observa la salida «Seleccione una opcio».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/Ejemplos/Ej1ProgramaCompleto.cpp).

**Prueba:** comparación con C++. Entrada: `1 1 Ana Ruiz 20 75 2 3 4 1 0`.

<a id="ej1programacompleto-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej1ProgramaCompleto.cs#L2) | Habilita los tipos de `System`. |
| [3](Ej1ProgramaCompleto.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](Ej1ProgramaCompleto.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](Ej1ProgramaCompleto.cs#L7) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](Ej1ProgramaCompleto.cs#L9) | Guarda `0` en `matricula`. |
| [10](Ej1ProgramaCompleto.cs#L10) | Guarda `""` en `nombre`. |
| [11](Ej1ProgramaCompleto.cs#L11) | Guarda `""` en `apellido`. |
| [12](Ej1ProgramaCompleto.cs#L12) | Guarda `0` en `edad`. |
| [13](Ej1ProgramaCompleto.cs#L13) | Guarda `0` en `notaFinal`. |
| [14](Ej1ProgramaCompleto.cs#L14) | Al llamar a `Copiar`, evalúa `(Estudiante)MemberwiseClone()`. |

<a id="ej1programacompleto-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](Ej1ProgramaCompleto.cs#L17) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [19](Ej1ProgramaCompleto.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [20](Ej1ProgramaCompleto.cs#L20) | Guarda `new()` en `estudiantes`. |
| [21](Ej1ProgramaCompleto.cs#L21) | Guarda `0` en `opcion`. |
| [22](Ej1ProgramaCompleto.cs#L22) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [24](Ej1ProgramaCompleto.cs#L24) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [25](Ej1ProgramaCompleto.cs#L25) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [26](Ej1ProgramaCompleto.cs#L26) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [27](Ej1ProgramaCompleto.cs#L27) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > 4)` se cumple. |
| [29](Ej1ProgramaCompleto.cs#L29) | Muestra sin cambiar de línea `"Opcion invalida. Intente otra vez: "`. |
| [30](Ej1ProgramaCompleto.cs#L30) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [32](Ej1ProgramaCompleto.cs#L32) | Toma esta rama si `opcion == 1` se cumple. |
| [34](Ej1ProgramaCompleto.cs#L34) | Ejecuta `registrar(estudiantes)` con los valores disponibles en este punto. |
| [36](Ej1ProgramaCompleto.cs#L36) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [38](Ej1ProgramaCompleto.cs#L38) | Ejecuta `mostrarEstudiantes(estudiantes)` con los valores disponibles en este punto. |
| [40](Ej1ProgramaCompleto.cs#L40) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [42](Ej1ProgramaCompleto.cs#L42) | Ejecuta `calcularEstadisticas(estudiantes)` con los valores disponibles en este punto. |
| [44](Ej1ProgramaCompleto.cs#L44) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [46](Ej1ProgramaCompleto.cs#L46) | Ejecuta `buscarEstudiante(estudiantes)` con los valores disponibles en este punto. |
| [48](Ej1ProgramaCompleto.cs#L48) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [50](Ej1ProgramaCompleto.cs#L50) | Imprime `"Programa finalizado."`. |
| [53](Ej1ProgramaCompleto.cs#L53) | Repite el bloque mientras `opcion != 0` se cumple. |
| [54](Ej1ProgramaCompleto.cs#L54) | Termina aquí la función y devuelve `0`. |

<a id="ej1programacompleto-l57"></a>

| Línea | Qué hace |
|---:|---|
| [57](Ej1ProgramaCompleto.cs#L57) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [59](Ej1ProgramaCompleto.cs#L59) | Imprime `"\n===== CONTROL DE ESTUDIANTES ====="`. |
| [60](Ej1ProgramaCompleto.cs#L60) | Imprime `"1. Registrar estudiante"`. |
| [61](Ej1ProgramaCompleto.cs#L61) | Imprime `"2. Mostrar estudiantes"`. |
| [62](Ej1ProgramaCompleto.cs#L62) | Imprime `"3. Calcular estadisticas"`. |
| [63](Ej1ProgramaCompleto.cs#L63) | Imprime `"4. Buscar por matricula"`. |
| [64](Ej1ProgramaCompleto.cs#L64) | Imprime `"0. Salir"`. |

<a id="ej1programacompleto-l67"></a>

| Línea | Qué hace |
|---:|---|
| [67](Ej1ProgramaCompleto.cs#L67) | Define `registrar` con los parámetros `List<Estudiante> estudiantes`. El cuerpo se ejecuta al invocarla. |
| [69](Ej1ProgramaCompleto.cs#L69) | Guarda `new()` en `nuevo`. |
| [70](Ej1ProgramaCompleto.cs#L70) | Guarda `false` en `repetida`. |
| [72](Ej1ProgramaCompleto.cs#L72) | Toma esta rama si `estudiantes.Count >= 5` se cumple. |
| [74](Ej1ProgramaCompleto.cs#L74) | Imprime `"No puede registrar mas estudiantes."`. |
| [75](Ej1ProgramaCompleto.cs#L75) | Termina aquí la función. |
| [77](Ej1ProgramaCompleto.cs#L77) | Imprime `"\nREGISTRO DE ESTUDIANTE"`. |
| [78](Ej1ProgramaCompleto.cs#L78) | Muestra sin cambiar de línea `"Matricula: "`. |
| [79](Ej1ProgramaCompleto.cs#L79) | Lee el siguiente dato y lo convierte a número para `nuevo.matricula`. |
| [81](Ej1ProgramaCompleto.cs#L81) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < estudiantes.Count; i++`. |
| [83](Ej1ProgramaCompleto.cs#L83) | Toma esta rama si `estudiantes[i].matricula == nuevo.matricula` se cumple. |
| [85](Ej1ProgramaCompleto.cs#L85) | Guarda `true` en `repetida`. |
| [88](Ej1ProgramaCompleto.cs#L88) | Toma esta rama si `repetida == true` se cumple. |
| [90](Ej1ProgramaCompleto.cs#L90) | Imprime `"Esta matricula ya esta registrada."`. |
| [91](Ej1ProgramaCompleto.cs#L91) | Termina aquí la función. |
| [93](Ej1ProgramaCompleto.cs#L93) | Muestra sin cambiar de línea `"Nombre: "`. |
| [94](Ej1ProgramaCompleto.cs#L94) | Lee el siguiente dato para `nuevo.nombre`. |
| [95](Ej1ProgramaCompleto.cs#L95) | Muestra sin cambiar de línea `"Apellido: "`. |
| [96](Ej1ProgramaCompleto.cs#L96) | Lee el siguiente dato para `nuevo.apellido`. |
| [97](Ej1ProgramaCompleto.cs#L97) | Muestra sin cambiar de línea `"Edad: "`. |
| [98](Ej1ProgramaCompleto.cs#L98) | Lee el siguiente dato y lo convierte a número para `nuevo.edad`. |
| [99](Ej1ProgramaCompleto.cs#L99) | Repite el bloque mientras `nuevo.edad <= 0` se cumple. |
| [101](Ej1ProgramaCompleto.cs#L101) | Muestra sin cambiar de línea `"Edad invalida. Introduzca otra edad: "`. |
| [102](Ej1ProgramaCompleto.cs#L102) | Lee el siguiente dato y lo convierte a número para `nuevo.edad`. |
| [104](Ej1ProgramaCompleto.cs#L104) | Muestra sin cambiar de línea `"Nota final: "`. |
| [105](Ej1ProgramaCompleto.cs#L105) | Lee el siguiente dato y lo convierte a número para `nuevo.notaFinal`. |
| [106](Ej1ProgramaCompleto.cs#L106) | Repite el bloque mientras `(nuevo.notaFinal < 0) \|\| (nuevo.notaFinal > 100)` se cumple. |
| [108](Ej1ProgramaCompleto.cs#L108) | Muestra sin cambiar de línea `"Nota invalida. Introduzca otra nota: "`. |
| [109](Ej1ProgramaCompleto.cs#L109) | Lee el siguiente dato y lo convierte a número para `nuevo.notaFinal`. |
| [112](Ej1ProgramaCompleto.cs#L112) | Ejecuta `estudiantes.Add(nuevo.Copiar())` con los valores disponibles en este punto. |
| [113](Ej1ProgramaCompleto.cs#L113) | Imprime `"Estudiante registrado correctamente."`. |

<a id="ej1programacompleto-l116"></a>

| Línea | Qué hace |
|---:|---|
| [116](Ej1ProgramaCompleto.cs#L116) | Define `mostrarEstudiantes` con los parámetros `List<Estudiante> estudiantes`. El cuerpo se ejecuta al invocarla. |
| [118](Ej1ProgramaCompleto.cs#L118) | Toma esta rama si `estudiantes.Count == 0` se cumple. |
| [120](Ej1ProgramaCompleto.cs#L120) | Imprime `"No hay estudiantes registrados."`. |
| [121](Ej1ProgramaCompleto.cs#L121) | Termina aquí la función. |
| [123](Ej1ProgramaCompleto.cs#L123) | Imprime `"\nLISTA DE ESTUDIANTES"`. |
| [124](Ej1ProgramaCompleto.cs#L124) | Imprime `$"{"Matricula",-12}{"Nombre",-15}{"Apellido",-15}{"Edad",-8}{"Nota",-10}"`. |
| [125](Ej1ProgramaCompleto.cs#L125) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < estudiantes.Count; i++`. |
| [127](Ej1ProgramaCompleto.cs#L127) | Imprime `$"{estudiantes[i].matricula,-12}{estudiantes[i].nombre,-15}{estudiantes[i].apellido,-15}{estudiantes[i].e…`. |

<a id="ej1programacompleto-l131"></a>

| Línea | Qué hace |
|---:|---|
| [131](Ej1ProgramaCompleto.cs#L131) | Define `calcularEstadisticas` con los parámetros `List<Estudiante> estudiantes`. El cuerpo se ejecuta al invocarla. |
| [133](Ej1ProgramaCompleto.cs#L133) | Toma esta rama si `estudiantes.Count == 0` se cumple. |
| [135](Ej1ProgramaCompleto.cs#L135) | Imprime `"No hay estudiantes registrados."`. |
| [136](Ej1ProgramaCompleto.cs#L136) | Termina aquí la función. |
| [138](Ej1ProgramaCompleto.cs#L138) | Guarda `0` en `suma`. |
| [139](Ej1ProgramaCompleto.cs#L139) | Guarda `0` en `promedio`. |
| [140](Ej1ProgramaCompleto.cs#L140) | Guarda `estudiantes[0].notaFinal` en `mayor`. |
| [141](Ej1ProgramaCompleto.cs#L141) | Guarda `estudiantes[0].notaFinal` en `menor`. |
| [142](Ej1ProgramaCompleto.cs#L142) | Guarda `0` en `aprobados`. |
| [143](Ej1ProgramaCompleto.cs#L143) | Guarda `0` en `reprobados`. |
| [144](Ej1ProgramaCompleto.cs#L144) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < estudiantes.Count; i++`. |
| [147](Ej1ProgramaCompleto.cs#L147) | Añade al valor anterior de `suma` la expresión `estudiantes[i].notaFinal`. |
| [149](Ej1ProgramaCompleto.cs#L149) | Toma esta rama si `estudiantes[i].notaFinal > mayor` se cumple. |
| [151](Ej1ProgramaCompleto.cs#L151) | Guarda `estudiantes[i].notaFinal` en `mayor`. |
| [154](Ej1ProgramaCompleto.cs#L154) | Toma esta rama si `estudiantes[i].notaFinal < menor` se cumple. |
| [156](Ej1ProgramaCompleto.cs#L156) | Guarda `estudiantes[i].notaFinal` en `menor`. |
| [159](Ej1ProgramaCompleto.cs#L159) | Toma esta rama si `estudiantes[i].notaFinal >= 70` se cumple. |
| [161](Ej1ProgramaCompleto.cs#L161) | Incrementa `aprobados` en una unidad. |
| [163](Ej1ProgramaCompleto.cs#L163) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [165](Ej1ProgramaCompleto.cs#L165) | Incrementa `reprobados` en una unidad. |
| [168](Ej1ProgramaCompleto.cs#L168) | Guarda `suma / estudiantes.Count` en `promedio`. |
| [169](Ej1ProgramaCompleto.cs#L169) | Imprime `"\nESTADISTICAS DEL GRUPO"`. |
| [170](Ej1ProgramaCompleto.cs#L170) | Imprime `$"Cantidad: {estudiantes.Count}"`. |
| [171](Ej1ProgramaCompleto.cs#L171) | Imprime `$"Promedio: {promedio:F2}"`. |
| [172](Ej1ProgramaCompleto.cs#L172) | Imprime `$"Nota mayor: {mayor:F2}"`. |
| [173](Ej1ProgramaCompleto.cs#L173) | Imprime `$"Nota menor: {menor:F2}"`. |
| [174](Ej1ProgramaCompleto.cs#L174) | Imprime `$"Aprobados: {aprobados}"`. |
| [175](Ej1ProgramaCompleto.cs#L175) | Imprime `$"Reprobados: {reprobados}"`. |

<a id="ej1programacompleto-l178"></a>

| Línea | Qué hace |
|---:|---|
| [178](Ej1ProgramaCompleto.cs#L178) | Define `buscarEstudiante` con los parámetros `List<Estudiante> estudiantes`. El cuerpo se ejecuta al invocarla. |
| [180](Ej1ProgramaCompleto.cs#L180) | Guarda `0` en `matriculaBuscada`. |
| [181](Ej1ProgramaCompleto.cs#L181) | Guarda `false` en `encontrado`. |
| [182](Ej1ProgramaCompleto.cs#L182) | Toma esta rama si `estudiantes.Count == 0` se cumple. |
| [184](Ej1ProgramaCompleto.cs#L184) | Imprime `"No hay estudiantes registrados."`. |
| [185](Ej1ProgramaCompleto.cs#L185) | Termina aquí la función. |
| [187](Ej1ProgramaCompleto.cs#L187) | Muestra sin cambiar de línea `"Introduzca la matricula a buscar: "`. |
| [188](Ej1ProgramaCompleto.cs#L188) | Lee el siguiente dato y lo convierte a número para `matriculaBuscada`. |
| [189](Ej1ProgramaCompleto.cs#L189) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < estudiantes.Count; i++`. |
| [191](Ej1ProgramaCompleto.cs#L191) | Toma esta rama si `estudiantes[i].matricula == matriculaBuscada` se cumple. |
| [193](Ej1ProgramaCompleto.cs#L193) | Imprime `"\nESTUDIANTE ENCONTRADO"`. |
| [194](Ej1ProgramaCompleto.cs#L194) | Imprime `$"Matricula: {estudiantes[i].matricula}"`. |
| [195](Ej1ProgramaCompleto.cs#L195) | Imprime `$"Nombre: {estudiantes[i].nombre}"`. |
| [196](Ej1ProgramaCompleto.cs#L196) | Imprime `$"Apellido: {estudiantes[i].apellido}"`. |
| [197](Ej1ProgramaCompleto.cs#L197) | Imprime `$"Edad: {estudiantes[i].edad}"`. |
| [198](Ej1ProgramaCompleto.cs#L198) | Imprime `$"Nota: {estudiantes[i].notaFinal:F2}"`. |
| [199](Ej1ProgramaCompleto.cs#L199) | Guarda `true` en `encontrado`. |
| [200](Ej1ProgramaCompleto.cs#L200) | Sale del ciclo o de la alternativa actual. |
| [203](Ej1ProgramaCompleto.cs#L203) | Toma esta rama si `encontrado == false` se cumple. |
| [205](Ej1ProgramaCompleto.cs#L205) | Imprime `"No se encontro esa matricula."`. |

Líneas [209–219](Ej1ProgramaCompleto.cs#L209): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Ej2ProgramaCompleto.cs](Ej2ProgramaCompleto.cs)

Sigue mostrarMenu, calcularVenta en el programa y observa la salida «PRODUCTO».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/Ejemplos/Ej2ProgramaCompleto.cpp).

**Prueba:** comparación con C++. Entrada: `Pan ↵ 20 5 ↵ Agua ↵ 30 3 ↵ Jugo ↵ 50 1 ↵ 1 2 0`.

<a id="ej2programacompleto-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej2ProgramaCompleto.cs#L2) | Habilita los tipos de `System`. |
| [3](Ej2ProgramaCompleto.cs#L3) | Habilita los tipos de `System.Linq`. |
| [5](Ej2ProgramaCompleto.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](Ej2ProgramaCompleto.cs#L7) | Define `class Producto`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](Ej2ProgramaCompleto.cs#L9) | Guarda `""` en `nombre`. |
| [10](Ej2ProgramaCompleto.cs#L10) | Guarda `0` en `precio`. |
| [11](Ej2ProgramaCompleto.cs#L11) | Guarda `0` en `cantidad`. |

<a id="ej2programacompleto-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](Ej2ProgramaCompleto.cs#L14) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](Ej2ProgramaCompleto.cs#L16) | Fija el punto como separador decimal en la lectura y la impresión. |
| [17](Ej2ProgramaCompleto.cs#L17) | Guarda `Enumerable.Range(0, 3).Select(_ => new Producto()).ToArray()` en `productos`. |
| [18](Ej2ProgramaCompleto.cs#L18) | Guarda `0` en `opcion`. |
| [19](Ej2ProgramaCompleto.cs#L19) | Guarda `0` en `totalGeneral`. |
| [21](Ej2ProgramaCompleto.cs#L21) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 3; i++`. |
| [23](Ej2ProgramaCompleto.cs#L23) | Imprime `$"\nPRODUCTO {i + 1}"`. |
| [24](Ej2ProgramaCompleto.cs#L24) | Muestra sin cambiar de línea `"Nombre: "`. |
| [25](Ej2ProgramaCompleto.cs#L25) | Lee el siguiente dato para `productos[i].nombre`. |
| [26](Ej2ProgramaCompleto.cs#L26) | Muestra sin cambiar de línea `"Precio: "`. |
| [27](Ej2ProgramaCompleto.cs#L27) | Lee el siguiente dato y lo convierte a número para `productos[i].precio`. |
| [28](Ej2ProgramaCompleto.cs#L28) | Repite el bloque mientras `productos[i].precio <= 0` se cumple. |
| [30](Ej2ProgramaCompleto.cs#L30) | Muestra sin cambiar de línea `"Precio invalido. Intente otra vez: "`. |
| [31](Ej2ProgramaCompleto.cs#L31) | Lee el siguiente dato y lo convierte a número para `productos[i].precio`. |
| [33](Ej2ProgramaCompleto.cs#L33) | Muestra sin cambiar de línea `"Cantidad vendida: "`. |
| [34](Ej2ProgramaCompleto.cs#L34) | Lee el siguiente dato y lo convierte a número para `productos[i].cantidad`. |
| [35](Ej2ProgramaCompleto.cs#L35) | Repite el bloque mientras `productos[i].cantidad < 0` se cumple. |
| [37](Ej2ProgramaCompleto.cs#L37) | Muestra sin cambiar de línea `"Cantidad invalida. Intente otra vez: "`. |
| [38](Ej2ProgramaCompleto.cs#L38) | Lee el siguiente dato y lo convierte a número para `productos[i].cantidad`. |
| [41](Ej2ProgramaCompleto.cs#L41) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [43](Ej2ProgramaCompleto.cs#L43) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [44](Ej2ProgramaCompleto.cs#L44) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [45](Ej2ProgramaCompleto.cs#L45) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [46](Ej2ProgramaCompleto.cs#L46) | Toma esta rama si `opcion == 1` se cumple. |
| [48](Ej2ProgramaCompleto.cs#L48) | Imprime `"\nLISTA DE PRODUCTOS"`. |
| [49](Ej2ProgramaCompleto.cs#L49) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 3; i++`. |
| [51](Ej2ProgramaCompleto.cs#L51) | Imprime `$"\nProducto: {productos[i].nombre}"`. |
| [52](Ej2ProgramaCompleto.cs#L52) | Imprime `$"Precio: {productos[i].precio:F2}"`. |
| [53](Ej2ProgramaCompleto.cs#L53) | Imprime `$"Cantidad: {productos[i].cantidad}"`. |
| [54](Ej2ProgramaCompleto.cs#L54) | Imprime `$"Total: {calcularVenta(productos[i].precio, productos[i].cantidad):F2}"`. |
| [57](Ej2ProgramaCompleto.cs#L57) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [59](Ej2ProgramaCompleto.cs#L59) | Guarda `0` en `totalGeneral`. |
| [60](Ej2ProgramaCompleto.cs#L60) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 3; i++`. |
| [62](Ej2ProgramaCompleto.cs#L62) | Añade al valor anterior de `totalGeneral` la expresión `calcularVenta(productos[i].precio, productos[i].cantidad)`. |
| [64](Ej2ProgramaCompleto.cs#L64) | Imprime `$"\nTotal general de ventas: {totalGeneral:F2}"`. |
| [66](Ej2ProgramaCompleto.cs#L66) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [68](Ej2ProgramaCompleto.cs#L68) | Imprime `"Programa finalizado."`. |
| [70](Ej2ProgramaCompleto.cs#L70) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [72](Ej2ProgramaCompleto.cs#L72) | Imprime `"Opcion invalida."`. |
| [75](Ej2ProgramaCompleto.cs#L75) | Repite el bloque mientras `opcion != 0` se cumple. |
| [76](Ej2ProgramaCompleto.cs#L76) | Termina aquí la función y devuelve `0`. |

<a id="ej2programacompleto-l79"></a>

| Línea | Qué hace |
|---:|---|
| [79](Ej2ProgramaCompleto.cs#L79) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [81](Ej2ProgramaCompleto.cs#L81) | Imprime `"\n===== SISTEMA DE VENTAS ====="`. |
| [82](Ej2ProgramaCompleto.cs#L82) | Imprime `"1. Mostrar productos"`. |
| [83](Ej2ProgramaCompleto.cs#L83) | Imprime `"2. Calcular total de ventas"`. |
| [84](Ej2ProgramaCompleto.cs#L84) | Imprime `"0. Salir"`. |

<a id="ej2programacompleto-l87"></a>

| Línea | Qué hace |
|---:|---|
| [87](Ej2ProgramaCompleto.cs#L87) | Define `calcularVenta` con los parámetros `double precio, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [89](Ej2ProgramaCompleto.cs#L89) | Guarda `0` en `total`. |
| [90](Ej2ProgramaCompleto.cs#L90) | Guarda `precio * cantidad` en `total`. |
| [91](Ej2ProgramaCompleto.cs#L91) | Termina aquí la función y devuelve `total`. |

Líneas [94–104](Ej2ProgramaCompleto.cs#L94): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Ej3ProgramaCompleto.cs](Ej3ProgramaCompleto.cs)

Sigue mostrarMenu, estaAprobado, obtenerMayor en el programa y observa la salida «ESTUDIANTE».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/Ejemplos/Ej3ProgramaCompleto.cpp).

**Prueba:** comparación con C++. Entrada: `A ↵ 18 70 ↵ B ↵ 18 70 ↵ C ↵ 18 70 ↵ D ↵ 18 70 ↵ E ↵ 18 70 ↵ 1 2 0`.

<a id="ej3programacompleto-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej3ProgramaCompleto.cs#L2) | Habilita los tipos de `System`. |
| [3](Ej3ProgramaCompleto.cs#L3) | Habilita los tipos de `System.Linq`. |
| [5](Ej3ProgramaCompleto.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](Ej3ProgramaCompleto.cs#L7) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](Ej3ProgramaCompleto.cs#L9) | Guarda `""` en `nombre`. |
| [10](Ej3ProgramaCompleto.cs#L10) | Guarda `0` en `edad`. |
| [11](Ej3ProgramaCompleto.cs#L11) | Guarda `0` en `nota`. |

<a id="ej3programacompleto-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](Ej3ProgramaCompleto.cs#L14) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](Ej3ProgramaCompleto.cs#L16) | Fija el punto como separador decimal en la lectura y la impresión. |
| [17](Ej3ProgramaCompleto.cs#L17) | Guarda `Enumerable.Range(0, 5).Select(_ => new Estudiante()).ToArray()` en `estudiantes`. |
| [18](Ej3ProgramaCompleto.cs#L18) | Guarda `0` en `opcion`. |
| [19](Ej3ProgramaCompleto.cs#L19) | Guarda `0` en `aprobados`. |
| [20](Ej3ProgramaCompleto.cs#L20) | Guarda `0` en `suma`. |
| [21](Ej3ProgramaCompleto.cs#L21) | Guarda `0` en `promedio`. |
| [22](Ej3ProgramaCompleto.cs#L22) | Guarda `0` en `mayor`. |
| [24](Ej3ProgramaCompleto.cs#L24) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 5; i++`. |
| [26](Ej3ProgramaCompleto.cs#L26) | Imprime `$"\nESTUDIANTE {i + 1}"`. |
| [27](Ej3ProgramaCompleto.cs#L27) | Muestra sin cambiar de línea `"Nombre: "`. |
| [28](Ej3ProgramaCompleto.cs#L28) | Lee el siguiente dato para `estudiantes[i].nombre`. |
| [29](Ej3ProgramaCompleto.cs#L29) | Muestra sin cambiar de línea `"Edad: "`. |
| [30](Ej3ProgramaCompleto.cs#L30) | Lee el siguiente dato y lo convierte a número para `estudiantes[i].edad`. |
| [31](Ej3ProgramaCompleto.cs#L31) | Repite el bloque mientras `estudiantes[i].edad <= 0` se cumple. |
| [33](Ej3ProgramaCompleto.cs#L33) | Muestra sin cambiar de línea `"Edad invalida. Introduzca otra: "`. |
| [34](Ej3ProgramaCompleto.cs#L34) | Lee el siguiente dato y lo convierte a número para `estudiantes[i].edad`. |
| [36](Ej3ProgramaCompleto.cs#L36) | Muestra sin cambiar de línea `"Nota final: "`. |
| [37](Ej3ProgramaCompleto.cs#L37) | Lee el siguiente dato y lo convierte a número para `estudiantes[i].nota`. |
| [38](Ej3ProgramaCompleto.cs#L38) | Repite el bloque mientras `(estudiantes[i].nota < 0) \|\| (estudiantes[i].nota > 100)` se cumple. |
| [40](Ej3ProgramaCompleto.cs#L40) | Muestra sin cambiar de línea `"Nota invalida. Introduzca otra: "`. |
| [41](Ej3ProgramaCompleto.cs#L41) | Lee el siguiente dato y lo convierte a número para `estudiantes[i].nota`. |
| [44](Ej3ProgramaCompleto.cs#L44) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [46](Ej3ProgramaCompleto.cs#L46) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [47](Ej3ProgramaCompleto.cs#L47) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [48](Ej3ProgramaCompleto.cs#L48) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [49](Ej3ProgramaCompleto.cs#L49) | Toma esta rama si `opcion == 1` se cumple. |
| [51](Ej3ProgramaCompleto.cs#L51) | Imprime `"\nLISTA DE ESTUDIANTES"`. |
| [52](Ej3ProgramaCompleto.cs#L52) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 5; i++`. |
| [54](Ej3ProgramaCompleto.cs#L54) | Imprime `$"\nNombre: {estudiantes[i].nombre}"`. |
| [55](Ej3ProgramaCompleto.cs#L55) | Imprime `$"Edad: {estudiantes[i].edad}"`. |
| [56](Ej3ProgramaCompleto.cs#L56) | Imprime `$"Nota: {estudiantes[i].nota:F2}"`. |
| [57](Ej3ProgramaCompleto.cs#L57) | Toma esta rama si `estaAprobado(estudiantes[i].nota)` se cumple. |
| [59](Ej3ProgramaCompleto.cs#L59) | Imprime `"Estado: Aprobado"`. |
| [61](Ej3ProgramaCompleto.cs#L61) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [63](Ej3ProgramaCompleto.cs#L63) | Imprime `"Estado: Reprobado"`. |
| [67](Ej3ProgramaCompleto.cs#L67) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [69](Ej3ProgramaCompleto.cs#L69) | Guarda `0` en `suma`. |
| [70](Ej3ProgramaCompleto.cs#L70) | Guarda `0` en `aprobados`. |
| [71](Ej3ProgramaCompleto.cs#L71) | Guarda `estudiantes[0].nota` en `mayor`. |
| [72](Ej3ProgramaCompleto.cs#L72) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 5; i++`. |
| [74](Ej3ProgramaCompleto.cs#L74) | Añade al valor anterior de `suma` la expresión `estudiantes[i].nota`. |
| [75](Ej3ProgramaCompleto.cs#L75) | Guarda `obtenerMayor(mayor, estudiantes[i].nota)` en `mayor`. |
| [76](Ej3ProgramaCompleto.cs#L76) | Toma esta rama si `estaAprobado(estudiantes[i].nota)` se cumple. |
| [78](Ej3ProgramaCompleto.cs#L78) | Incrementa `aprobados` en una unidad. |
| [81](Ej3ProgramaCompleto.cs#L81) | Guarda `suma / 5` en `promedio`. |
| [82](Ej3ProgramaCompleto.cs#L82) | Imprime `"\nESTADISTICAS"`. |
| [83](Ej3ProgramaCompleto.cs#L83) | Imprime `$"Promedio: {promedio:F2}"`. |
| [84](Ej3ProgramaCompleto.cs#L84) | Imprime `$"Nota mayor: {mayor:F2}"`. |
| [85](Ej3ProgramaCompleto.cs#L85) | Imprime `$"Aprobados: {aprobados}"`. |
| [86](Ej3ProgramaCompleto.cs#L86) | Imprime `$"Reprobados: {5 - aprobados}"`. |
| [88](Ej3ProgramaCompleto.cs#L88) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [90](Ej3ProgramaCompleto.cs#L90) | Imprime `"Programa finalizado."`. |
| [92](Ej3ProgramaCompleto.cs#L92) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [94](Ej3ProgramaCompleto.cs#L94) | Imprime `"Opcion invalida."`. |
| [97](Ej3ProgramaCompleto.cs#L97) | Repite el bloque mientras `opcion != 0` se cumple. |
| [98](Ej3ProgramaCompleto.cs#L98) | Termina aquí la función y devuelve `0`. |

<a id="ej3programacompleto-l101"></a>

| Línea | Qué hace |
|---:|---|
| [101](Ej3ProgramaCompleto.cs#L101) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [103](Ej3ProgramaCompleto.cs#L103) | Imprime `"\n===== CONTROL DE CALIFICACIONES ====="`. |
| [104](Ej3ProgramaCompleto.cs#L104) | Imprime `"1. Mostrar estudiantes"`. |
| [105](Ej3ProgramaCompleto.cs#L105) | Imprime `"2. Calcular estadisticas"`. |
| [106](Ej3ProgramaCompleto.cs#L106) | Imprime `"0. Salir"`. |

<a id="ej3programacompleto-l109"></a>

| Línea | Qué hace |
|---:|---|
| [109](Ej3ProgramaCompleto.cs#L109) | Define `estaAprobado` con los parámetros `double nota`. El cuerpo se ejecuta al invocarla. |
| [111](Ej3ProgramaCompleto.cs#L111) | Toma esta rama si `nota >= 70` se cumple. |
| [113](Ej3ProgramaCompleto.cs#L113) | Termina aquí la función y devuelve `true`. |
| [115](Ej3ProgramaCompleto.cs#L115) | Termina aquí la función y devuelve `false`. |

<a id="ej3programacompleto-l118"></a>

| Línea | Qué hace |
|---:|---|
| [118](Ej3ProgramaCompleto.cs#L118) | Define `obtenerMayor` con los parámetros `double nota1, double nota2`. El cuerpo se ejecuta al invocarla. |
| [120](Ej3ProgramaCompleto.cs#L120) | Toma esta rama si `nota1 > nota2` se cumple. |
| [122](Ej3ProgramaCompleto.cs#L122) | Termina aquí la función y devuelve `nota1`. |
| [124](Ej3ProgramaCompleto.cs#L124) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [126](Ej3ProgramaCompleto.cs#L126) | Termina aquí la función y devuelve `nota2`. |

Líneas [130–140](Ej3ProgramaCompleto.cs#L130): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Ej4ProgramaCompleto.cs](Ej4ProgramaCompleto.cs)

Sigue mostrarMenu, calcularHoras, calcularSalario, horasValidas en el programa y observa la salida «EMPLEADO».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/Ejemplos/Ej4ProgramaCompleto.cpp).

**Prueba:** comparación con C++. Entrada: `A ↵ 50 1 2 3 4 5 6 7 ↵ B ↵ 50 1 2 3 4 5 6 7 ↵ C ↵ 50 1 2 3 4 5 6 7 ↵ 1 2 3 0`.

<a id="ej4programacompleto-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej4ProgramaCompleto.cs#L2) | Habilita los tipos de `System`. |
| [3](Ej4ProgramaCompleto.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](Ej4ProgramaCompleto.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](Ej4ProgramaCompleto.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](Ej4ProgramaCompleto.cs#L8) | Define `class Empleado`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](Ej4ProgramaCompleto.cs#L10) | Guarda `""` en `nombre`. |
| [11](Ej4ProgramaCompleto.cs#L11) | Guarda `0` en `tarifa`. |
| [12](Ej4ProgramaCompleto.cs#L12) | Guarda `new int[7]` en `horas`. |

<a id="ej4programacompleto-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](Ej4ProgramaCompleto.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](Ej4ProgramaCompleto.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](Ej4ProgramaCompleto.cs#L18) | Guarda `Enumerable.Range(0, 3).Select(_ => new Empleado()).ToList()` en `empleados`. |
| [19](Ej4ProgramaCompleto.cs#L19) | Guarda `0` en `opcion`. |
| [20](Ej4ProgramaCompleto.cs#L20) | Guarda `0` en `totalHoras`. |
| [21](Ej4ProgramaCompleto.cs#L21) | Guarda `0` en `contador`. |
| [22](Ej4ProgramaCompleto.cs#L22) | Guarda `0` en `salario`. |
| [23](Ej4ProgramaCompleto.cs#L23) | Guarda `0` en `totalGeneral`. |
| [24](Ej4ProgramaCompleto.cs#L24) | Guarda `0` en `salarioMayor`. |
| [25](Ej4ProgramaCompleto.cs#L25) | Guarda `""` en `nombreMayor`. |
| [27](Ej4ProgramaCompleto.cs#L27) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < empleados.Count; i++`. |
| [29](Ej4ProgramaCompleto.cs#L29) | Imprime `$"\nEMPLEADO {i + 1}"`. |
| [30](Ej4ProgramaCompleto.cs#L30) | Muestra sin cambiar de línea `"Nombre: "`. |
| [31](Ej4ProgramaCompleto.cs#L31) | Lee el siguiente dato para `empleados[i].nombre`. |
| [32](Ej4ProgramaCompleto.cs#L32) | Muestra sin cambiar de línea `"Tarifa por hora: "`. |
| [33](Ej4ProgramaCompleto.cs#L33) | Lee el siguiente dato y lo convierte a número para `empleados[i].tarifa`. |
| [34](Ej4ProgramaCompleto.cs#L34) | Repite el bloque mientras `empleados[i].tarifa <= 0` se cumple. |
| [36](Ej4ProgramaCompleto.cs#L36) | Muestra sin cambiar de línea `"Tarifa invalida. Intente otra vez: "`. |
| [37](Ej4ProgramaCompleto.cs#L37) | Lee el siguiente dato y lo convierte a número para `empleados[i].tarifa`. |
| [40](Ej4ProgramaCompleto.cs#L40) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < 7; j++`. |
| [42](Ej4ProgramaCompleto.cs#L42) | Muestra sin cambiar de línea `$"Horas del dia {j + 1}: "`. |
| [43](Ej4ProgramaCompleto.cs#L43) | Lee el siguiente dato y lo convierte a número para `empleados[i].horas[j]`. |
| [44](Ej4ProgramaCompleto.cs#L44) | Repite el bloque mientras `!(horasValidas(empleados[i].horas[j]))` se cumple. |
| [46](Ej4ProgramaCompleto.cs#L46) | Muestra sin cambiar de línea `"Horas invalidas (0 a 12): "`. |
| [47](Ej4ProgramaCompleto.cs#L47) | Lee el siguiente dato y lo convierte a número para `empleados[i].horas[j]`. |
| [51](Ej4ProgramaCompleto.cs#L51) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [53](Ej4ProgramaCompleto.cs#L53) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [54](Ej4ProgramaCompleto.cs#L54) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [55](Ej4ProgramaCompleto.cs#L55) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [56](Ej4ProgramaCompleto.cs#L56) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > 3)` se cumple. |
| [58](Ej4ProgramaCompleto.cs#L58) | Muestra sin cambiar de línea `"Opcion invalida: "`. |
| [59](Ej4ProgramaCompleto.cs#L59) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [61](Ej4ProgramaCompleto.cs#L61) | Toma esta rama si `opcion == 1` se cumple. |
| [63](Ej4ProgramaCompleto.cs#L63) | Imprime `"\nREPORTE DE EMPLEADOS"`. |
| [64](Ej4ProgramaCompleto.cs#L64) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < empleados.Count; i++`. |
| [66](Ej4ProgramaCompleto.cs#L66) | Guarda `calcularHoras(empleados[i])` en `totalHoras`. |
| [67](Ej4ProgramaCompleto.cs#L67) | Guarda `calcularSalario(empleados[i])` en `salario`. |
| [68](Ej4ProgramaCompleto.cs#L68) | Imprime `$"\nEmpleado: {empleados[i].nombre}"`. |
| [69](Ej4ProgramaCompleto.cs#L69) | Muestra sin cambiar de línea `"Horas por dia: "`. |
| [70](Ej4ProgramaCompleto.cs#L70) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < 7; j++`. |
| [72](Ej4ProgramaCompleto.cs#L72) | Muestra sin cambiar de línea `$"{empleados[i].horas[j]} "`. |
| [74](Ej4ProgramaCompleto.cs#L74) | Termina la línea de salida. |
| [75](Ej4ProgramaCompleto.cs#L75) | Imprime `$"Total de horas: {totalHoras}"`. |
| [76](Ej4ProgramaCompleto.cs#L76) | Imprime `$"Tarifa: {empleados[i].tarifa:F2}"`. |
| [77](Ej4ProgramaCompleto.cs#L77) | Imprime `$"Salario semanal: {salario:F2}"`. |
| [80](Ej4ProgramaCompleto.cs#L80) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [82](Ej4ProgramaCompleto.cs#L82) | Guarda `0` en `totalGeneral`. |
| [83](Ej4ProgramaCompleto.cs#L83) | Guarda `0` en `contador`. |
| [84](Ej4ProgramaCompleto.cs#L84) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < empleados.Count; i++`. |
| [86](Ej4ProgramaCompleto.cs#L86) | Guarda `calcularSalario(empleados[i])` en `salario`. |
| [87](Ej4ProgramaCompleto.cs#L87) | Añade al valor anterior de `totalGeneral` la expresión `salario`. |
| [88](Ej4ProgramaCompleto.cs#L88) | Toma esta rama si `salario > 3000` se cumple. |
| [90](Ej4ProgramaCompleto.cs#L90) | Incrementa `contador` en una unidad. |
| [93](Ej4ProgramaCompleto.cs#L93) | Imprime `"\nTOTAL DE NOMINA"`. |
| [94](Ej4ProgramaCompleto.cs#L94) | Imprime `$"Total a pagar: {totalGeneral:F2}"`. |
| [95](Ej4ProgramaCompleto.cs#L95) | Imprime `$"Empleados con salario mayor a 3000: {contador}"`. |
| [97](Ej4ProgramaCompleto.cs#L97) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [99](Ej4ProgramaCompleto.cs#L99) | Guarda `calcularSalario(empleados[0])` en `salarioMayor`. |
| [100](Ej4ProgramaCompleto.cs#L100) | Guarda `empleados[0].nombre` en `nombreMayor`. |
| [101](Ej4ProgramaCompleto.cs#L101) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i < empleados.Count; i++`. |
| [103](Ej4ProgramaCompleto.cs#L103) | Guarda `calcularSalario(empleados[i])` en `salario`. |
| [104](Ej4ProgramaCompleto.cs#L104) | Toma esta rama si `salario > salarioMayor` se cumple. |
| [106](Ej4ProgramaCompleto.cs#L106) | Guarda `salario` en `salarioMayor`. |
| [107](Ej4ProgramaCompleto.cs#L107) | Guarda `empleados[i].nombre` en `nombreMayor`. |
| [110](Ej4ProgramaCompleto.cs#L110) | Imprime `"\nEMPLEADO CON MAYOR SALARIO"`. |
| [111](Ej4ProgramaCompleto.cs#L111) | Imprime `$"Nombre: {nombreMayor}"`. |
| [112](Ej4ProgramaCompleto.cs#L112) | Imprime `$"Salario: {salarioMayor:F2}"`. |
| [114](Ej4ProgramaCompleto.cs#L114) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [116](Ej4ProgramaCompleto.cs#L116) | Imprime `"Programa finalizado."`. |
| [119](Ej4ProgramaCompleto.cs#L119) | Repite el bloque mientras `opcion != 0` se cumple. |
| [120](Ej4ProgramaCompleto.cs#L120) | Termina aquí la función y devuelve `0`. |

<a id="ej4programacompleto-l123"></a>

| Línea | Qué hace |
|---:|---|
| [123](Ej4ProgramaCompleto.cs#L123) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [125](Ej4ProgramaCompleto.cs#L125) | Imprime `"\n===== CONTROL DE EMPLEADOS ====="`. |
| [126](Ej4ProgramaCompleto.cs#L126) | Imprime `"1. Mostrar empleados y salarios"`. |
| [127](Ej4ProgramaCompleto.cs#L127) | Imprime `"2. Calcular nomina total"`. |
| [128](Ej4ProgramaCompleto.cs#L128) | Imprime `"3. Mostrar empleado con mayor salario"`. |
| [129](Ej4ProgramaCompleto.cs#L129) | Imprime `"0. Salir"`. |

<a id="ej4programacompleto-l132"></a>

| Línea | Qué hace |
|---:|---|
| [132](Ej4ProgramaCompleto.cs#L132) | Define `calcularHoras` con los parámetros `Empleado empleado`. El cuerpo se ejecuta al invocarla. |
| [134](Ej4ProgramaCompleto.cs#L134) | Guarda `0` en `suma`. |
| [135](Ej4ProgramaCompleto.cs#L135) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 7; i++`. |
| [137](Ej4ProgramaCompleto.cs#L137) | Añade al valor anterior de `suma` la expresión `empleado.horas[i]`. |
| [139](Ej4ProgramaCompleto.cs#L139) | Termina aquí la función y devuelve `suma`. |

<a id="ej4programacompleto-l142"></a>

| Línea | Qué hace |
|---:|---|
| [142](Ej4ProgramaCompleto.cs#L142) | Define `calcularSalario` con los parámetros `Empleado empleado`. El cuerpo se ejecuta al invocarla. |
| [144](Ej4ProgramaCompleto.cs#L144) | Guarda `0` en `horasTotales`. |
| [145](Ej4ProgramaCompleto.cs#L145) | Guarda `0` en `salario`. |
| [146](Ej4ProgramaCompleto.cs#L146) | Guarda `calcularHoras(empleado)` en `horasTotales`. |
| [147](Ej4ProgramaCompleto.cs#L147) | Guarda `horasTotales * empleado.tarifa` en `salario`. |
| [148](Ej4ProgramaCompleto.cs#L148) | Termina aquí la función y devuelve `salario`. |

<a id="ej4programacompleto-l151"></a>

| Línea | Qué hace |
|---:|---|
| [151](Ej4ProgramaCompleto.cs#L151) | Define `horasValidas` con los parámetros `int cantidad`. El cuerpo se ejecuta al invocarla. |
| [153](Ej4ProgramaCompleto.cs#L153) | Toma esta rama si `(cantidad >= 0) && (cantidad <= 12)` se cumple. |
| [155](Ej4ProgramaCompleto.cs#L155) | Termina aquí la función y devuelve `true`. |
| [157](Ej4ProgramaCompleto.cs#L157) | Termina aquí la función y devuelve `false`. |

Líneas [160–170](Ej4ProgramaCompleto.cs#L160): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).
