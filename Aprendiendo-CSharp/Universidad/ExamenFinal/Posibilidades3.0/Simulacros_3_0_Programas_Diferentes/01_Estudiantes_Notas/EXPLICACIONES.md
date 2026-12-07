# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [01_Estudiantes_Notas.cs](01_Estudiantes_Notas.cs)

SIMULACRO 01 - SISTEMA DE ESTUDIANTES Y CALIFICACIONES Programa independiente: registrar, consultar, listar y calcular promedios. Practica: struct, arreglos, funciones, switch, ciclos y fstream.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/01_Estudiantes_Notas/01_Estudiantes_Notas.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ A1 ↵ Ana Ruiz ↵ 80 90 100 2 3 ↵ A1 ↵ 4 0`.

<a id="01-estudiantes-notas-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](01_Estudiantes_Notas.cs#L2) | Habilita los tipos de `System`. |
| [3](01_Estudiantes_Notas.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](01_Estudiantes_Notas.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](01_Estudiantes_Notas.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](01_Estudiantes_Notas.cs#L8) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](01_Estudiantes_Notas.cs#L10) | Guarda `""` en `matricula`. |
| [11](01_Estudiantes_Notas.cs#L11) | Guarda `""` en `nombre`. |
| [12](01_Estudiantes_Notas.cs#L12) | Guarda `0` en `nota1`. |
| [13](01_Estudiantes_Notas.cs#L13) | Guarda `0` en `nota2`. |
| [14](01_Estudiantes_Notas.cs#L14) | Guarda `0` en `nota3`. |
| [17](01_Estudiantes_Notas.cs#L17) | Guarda `50` en `MAX`. |
| [18](01_Estudiantes_Notas.cs#L18) | Guarda `Enumerable.Range(0, MAX).Select(_ => new Estudiante()).ToArray()` en `estudiantes`. |
| [19](01_Estudiantes_Notas.cs#L19) | Guarda `0` en `cantidad`. |

<a id="01-estudiantes-notas-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](01_Estudiantes_Notas.cs#L21) | Define `promedio` con los parámetros `Estudiante e`. El cuerpo se ejecuta al invocarla. |
| [23](01_Estudiantes_Notas.cs#L23) | Termina aquí la función y devuelve `(e.nota1 + e.nota2 + e.nota3) / 3.0`. |

<a id="01-estudiantes-notas-l26"></a>

| Línea | Qué hace |
|---:|---|
| [26](01_Estudiantes_Notas.cs#L26) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [28](01_Estudiantes_Notas.cs#L28) | Guarda `Abrir_r("estudiantes.txt")` en `archivo`. |
| [29](01_Estudiantes_Notas.cs#L29) | Toma esta rama si `archivo == null` se cumple. |
| [31](01_Estudiantes_Notas.cs#L31) | Termina aquí la función. |
| [33](01_Estudiantes_Notas.cs#L33) | Repite el bloque mientras `true` se cumple. |
| [35](01_Estudiantes_Notas.cs#L35) | Guarda `cantidad < MAX` en `condicion2`. |
| [36](01_Estudiantes_Notas.cs#L36) | Toma esta rama si `condicion2` se cumple. |
| [38](01_Estudiantes_Notas.cs#L38) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [39](01_Estudiantes_Notas.cs#L39) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [41](01_Estudiantes_Notas.cs#L41) | Guarda `lineaLeida1` en `estudiantes[cantidad].matricula`. |
| [43](01_Estudiantes_Notas.cs#L43) | Guarda `lineaLeida1 != null` en `condicion2`. |
| [45](01_Estudiantes_Notas.cs#L45) | Toma esta rama si `!(condicion2)` se cumple. |
| [47](01_Estudiantes_Notas.cs#L47) | Sale del ciclo o de la alternativa actual. |
| [49](01_Estudiantes_Notas.cs#L49) | Toma esta rama si `estudiantes[cantidad].matricula == ""` se cumple. |
| [51](01_Estudiantes_Notas.cs#L51) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [53](01_Estudiantes_Notas.cs#L53) | Guarda `archivo?.ReadLine()` en `lineaLeida3`. |
| [54](01_Estudiantes_Notas.cs#L54) | Toma esta rama si `lineaLeida3 != null` se cumple. |
| [56](01_Estudiantes_Notas.cs#L56) | Guarda `lineaLeida3` en `estudiantes[cantidad].nombre`. |
| [58](01_Estudiantes_Notas.cs#L58) | Toma esta rama si `lineaLeida3 == null` se cumple. |
| [60](01_Estudiantes_Notas.cs#L60) | Sale del ciclo o de la alternativa actual. |
| [62](01_Estudiantes_Notas.cs#L62) | Guarda `true` en `datoValido4`. |
| [63](01_Estudiantes_Notas.cs#L63) | Intenta la operación que puede fallar. |
| [65](01_Estudiantes_Notas.cs#L65) | Guarda `double.Parse(PalabraArchivo(archivo))` en `estudiantes[cantidad].nota1`. |
| [66](01_Estudiantes_Notas.cs#L66) | Guarda `double.Parse(PalabraArchivo(archivo))` en `estudiantes[cantidad].nota2`. |
| [67](01_Estudiantes_Notas.cs#L67) | Guarda `double.Parse(PalabraArchivo(archivo))` en `estudiantes[cantidad].nota3`. |
| [69](01_Estudiantes_Notas.cs#L69) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [71](01_Estudiantes_Notas.cs#L71) | Guarda `false` en `datoValido4`. |
| [73](01_Estudiantes_Notas.cs#L73) | Toma esta rama si `!(datoValido4)` se cumple. |
| [75](01_Estudiantes_Notas.cs#L75) | Sale del ciclo o de la alternativa actual. |
| [77](01_Estudiantes_Notas.cs#L77) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [78](01_Estudiantes_Notas.cs#L78) | Incrementa `cantidad` en una unidad. |
| [80](01_Estudiantes_Notas.cs#L80) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="01-estudiantes-notas-l83"></a>

| Línea | Qué hace |
|---:|---|
| [83](01_Estudiantes_Notas.cs#L83) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [85](01_Estudiantes_Notas.cs#L85) | Guarda `Abrir_w("estudiantes.txt")` en `archivo`. |
| [86](01_Estudiantes_Notas.cs#L86) | Toma esta rama si `archivo == null` se cumple. |
| [88](01_Estudiantes_Notas.cs#L88) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [89](01_Estudiantes_Notas.cs#L89) | Termina aquí la función. |
| [91](01_Estudiantes_Notas.cs#L91) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [93](01_Estudiantes_Notas.cs#L93) | Ejecuta `archivo!.Write($"{estudiantes[i].matricula}\n{estudiantes[i].nombre}\n")` con los valores disponibles en este punto. |
| [94](01_Estudiantes_Notas.cs#L94) | Ejecuta `archivo!.Write($"{estudiantes[i].nota1:g6} {estudiantes[i].nota2:g6} {estudiantes[i].nota3:g6}\n")` con los valores disponibles en este punto. |
| [96](01_Estudiantes_Notas.cs#L96) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="01-estudiantes-notas-l99"></a>

| Línea | Qué hace |
|---:|---|
| [99](01_Estudiantes_Notas.cs#L99) | Define `registrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [101](01_Estudiantes_Notas.cs#L101) | Toma esta rama si `cantidad == MAX` se cumple. |
| [103](01_Estudiantes_Notas.cs#L103) | Muestra sin cambiar de línea `"No hay espacio para mas estudiantes.\n"`. |
| [104](01_Estudiantes_Notas.cs#L104) | Termina aquí la función. |
| [106](01_Estudiantes_Notas.cs#L106) | Guarda `new()` en `e`. |
| [107](01_Estudiantes_Notas.cs#L107) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [108](01_Estudiantes_Notas.cs#L108) | Muestra sin cambiar de línea `"Matricula: "`. |
| [109](01_Estudiantes_Notas.cs#L109) | Lee una línea completa para `e.matricula`. |
| [110](01_Estudiantes_Notas.cs#L110) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [112](01_Estudiantes_Notas.cs#L112) | Toma esta rama si `estudiantes[i].matricula == e.matricula` se cumple. |
| [114](01_Estudiantes_Notas.cs#L114) | Muestra sin cambiar de línea `"Matricula ya registrada.\n"`. |
| [115](01_Estudiantes_Notas.cs#L115) | Termina aquí la función. |
| [118](01_Estudiantes_Notas.cs#L118) | Muestra sin cambiar de línea `"Nombre completo: "`. |
| [119](01_Estudiantes_Notas.cs#L119) | Lee una línea completa para `e.nombre`. |
| [120](01_Estudiantes_Notas.cs#L120) | Muestra sin cambiar de línea `"Nota 1 (0-100): "`. |
| [121](01_Estudiantes_Notas.cs#L121) | Lee el siguiente dato y lo convierte a número para `e.nota1`. |
| [122](01_Estudiantes_Notas.cs#L122) | Muestra sin cambiar de línea `"Nota 2 (0-100): "`. |
| [123](01_Estudiantes_Notas.cs#L123) | Lee el siguiente dato y lo convierte a número para `e.nota2`. |
| [124](01_Estudiantes_Notas.cs#L124) | Muestra sin cambiar de línea `"Nota 3 (0-100): "`. |
| [125](01_Estudiantes_Notas.cs#L125) | Lee el siguiente dato y lo convierte a número para `e.nota3`. |
| [126](01_Estudiantes_Notas.cs#L126) | Toma esta rama si `(((((e.nota1 < 0) \|\| (e.nota1 > 100)) \|\| (e.nota2 < 0)) \|\| (e.nota2 > 100)) \|\| (e.nota3 < 0)) \|\| (e.nota3 > 100)` se cumple. |
| [128](01_Estudiantes_Notas.cs#L128) | Muestra sin cambiar de línea `"Notas fuera de rango.\n"`. |
| [129](01_Estudiantes_Notas.cs#L129) | Termina aquí la función. |
| [131](01_Estudiantes_Notas.cs#L131) | Guarda `e` en `estudiantes[cantidad]`. |
| [132](01_Estudiantes_Notas.cs#L132) | Incrementa `cantidad` en una unidad. |
| [133](01_Estudiantes_Notas.cs#L133) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [134](01_Estudiantes_Notas.cs#L134) | Muestra sin cambiar de línea `"Estudiante registrado.\n"`. |

<a id="01-estudiantes-notas-l137"></a>

| Línea | Qué hace |
|---:|---|
| [137](01_Estudiantes_Notas.cs#L137) | Define `mostrarUno` con los parámetros `Estudiante e`. El cuerpo se ejecuta al invocarla. |
| [139](01_Estudiantes_Notas.cs#L139) | Muestra sin cambiar de línea `$"{e.matricula} \| {e.nombre} \| Promedio: {promedio(e):F2}"`. |
| [140](01_Estudiantes_Notas.cs#L140) | Toma esta rama si `promedio(e) >= 70` se cumple. |
| [142](01_Estudiantes_Notas.cs#L142) | Muestra sin cambiar de línea `" \| Aprobado\n"`. |
| [144](01_Estudiantes_Notas.cs#L144) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [146](01_Estudiantes_Notas.cs#L146) | Muestra sin cambiar de línea `" \| Reprobado\n"`. |

<a id="01-estudiantes-notas-l150"></a>

| Línea | Qué hace |
|---:|---|
| [150](01_Estudiantes_Notas.cs#L150) | Define `listar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [152](01_Estudiantes_Notas.cs#L152) | Toma esta rama si `cantidad == 0` se cumple. |
| [154](01_Estudiantes_Notas.cs#L154) | Muestra sin cambiar de línea `"No hay estudiantes.\n"`. |
| [155](01_Estudiantes_Notas.cs#L155) | Termina aquí la función. |
| [157](01_Estudiantes_Notas.cs#L157) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [159](01_Estudiantes_Notas.cs#L159) | Ejecuta `mostrarUno(estudiantes[i])` con los valores disponibles en este punto. |

<a id="01-estudiantes-notas-l163"></a>

| Línea | Qué hace |
|---:|---|
| [163](01_Estudiantes_Notas.cs#L163) | Define `buscar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [165](01_Estudiantes_Notas.cs#L165) | Guarda `""` en `matricula`. |
| [166](01_Estudiantes_Notas.cs#L166) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [167](01_Estudiantes_Notas.cs#L167) | Muestra sin cambiar de línea `"Matricula a consultar: "`. |
| [168](01_Estudiantes_Notas.cs#L168) | Lee una línea completa para `matricula`. |
| [169](01_Estudiantes_Notas.cs#L169) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [171](01_Estudiantes_Notas.cs#L171) | Toma esta rama si `estudiantes[i].matricula == matricula` se cumple. |
| [173](01_Estudiantes_Notas.cs#L173) | Ejecuta `mostrarUno(estudiantes[i])` con los valores disponibles en este punto. |
| [174](01_Estudiantes_Notas.cs#L174) | Termina aquí la función. |
| [177](01_Estudiantes_Notas.cs#L177) | Muestra sin cambiar de línea `"Estudiante no encontrado.\n"`. |

<a id="01-estudiantes-notas-l180"></a>

| Línea | Qué hace |
|---:|---|
| [180](01_Estudiantes_Notas.cs#L180) | Define `promedioGrupo` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [182](01_Estudiantes_Notas.cs#L182) | Toma esta rama si `cantidad == 0` se cumple. |
| [184](01_Estudiantes_Notas.cs#L184) | Muestra sin cambiar de línea `"No hay estudiantes.\n"`. |
| [185](01_Estudiantes_Notas.cs#L185) | Termina aquí la función. |
| [187](01_Estudiantes_Notas.cs#L187) | Guarda `0` en `suma`. |
| [188](01_Estudiantes_Notas.cs#L188) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [190](01_Estudiantes_Notas.cs#L190) | Añade al valor anterior de `suma` la expresión `promedio(estudiantes[i])`. |
| [192](01_Estudiantes_Notas.cs#L192) | Imprime `$"Promedio del grupo: {suma / cantidad:F2}"`. |

<a id="01-estudiantes-notas-l195"></a>

| Línea | Qué hace |
|---:|---|
| [195](01_Estudiantes_Notas.cs#L195) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [197](01_Estudiantes_Notas.cs#L197) | Fija el punto como separador decimal en la lectura y la impresión. |
| [198](01_Estudiantes_Notas.cs#L198) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [199](01_Estudiantes_Notas.cs#L199) | Guarda `0` en `opcion`. |
| [200](01_Estudiantes_Notas.cs#L200) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [202](01_Estudiantes_Notas.cs#L202) | Muestra sin cambiar de línea `"\n=== CONTROL DE ESTUDIANTES ===\n1. Registrar\n2. Listar\n3. Buscar matricula\n4. Promedio del grupo\n0…`. |
| [203](01_Estudiantes_Notas.cs#L203) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [204](01_Estudiantes_Notas.cs#L204) | Toma esta rama si `opcion == 1` se cumple. |
| [206](01_Estudiantes_Notas.cs#L206) | Ejecuta `registrar()` con los valores disponibles en este punto. |
| [208](01_Estudiantes_Notas.cs#L208) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [210](01_Estudiantes_Notas.cs#L210) | Ejecuta `listar()` con los valores disponibles en este punto. |
| [212](01_Estudiantes_Notas.cs#L212) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [214](01_Estudiantes_Notas.cs#L214) | Ejecuta `buscar()` con los valores disponibles en este punto. |
| [216](01_Estudiantes_Notas.cs#L216) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [218](01_Estudiantes_Notas.cs#L218) | Ejecuta `promedioGrupo()` con los valores disponibles en este punto. |
| [220](01_Estudiantes_Notas.cs#L220) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [222](01_Estudiantes_Notas.cs#L222) | Muestra sin cambiar de línea `"Fin del programa.\n"`. |
| [224](01_Estudiantes_Notas.cs#L224) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [226](01_Estudiantes_Notas.cs#L226) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [229](01_Estudiantes_Notas.cs#L229) | Repite el bloque mientras `opcion != 0` se cumple. |
| [230](01_Estudiantes_Notas.cs#L230) | Termina aquí la función y devuelve `0`. |

Líneas [233–242](01_Estudiantes_Notas.cs#L233): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="01-estudiantes-notas-l243"></a>

| Línea | Qué hace |
|---:|---|
| [243](01_Estudiantes_Notas.cs#L243) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [244–253](01_Estudiantes_Notas.cs#L244): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="01-estudiantes-notas-l254"></a>

| Línea | Qué hace |
|---:|---|
| [254](01_Estudiantes_Notas.cs#L254) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [256](01_Estudiantes_Notas.cs#L256) | Intenta la operación que puede fallar. |
| [257](01_Estudiantes_Notas.cs#L257) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="01-estudiantes-notas-l259"></a>

| Línea | Qué hace |
|---:|---|
| [259](01_Estudiantes_Notas.cs#L259) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [261](01_Estudiantes_Notas.cs#L261) | Intenta la operación que puede fallar. |
| [262](01_Estudiantes_Notas.cs#L262) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
