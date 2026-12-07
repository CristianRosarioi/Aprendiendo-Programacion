# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [14_Inscripcion_Cursos.cs](14_Inscripcion_Cursos.cs)

SIMULACRO 14 - SISTEMA DE INSCRIPCION A CURSOS Cursos con cupos limitados, inscribir estudiantes y consultar inscritos. Practica: arreglos de struct, funciones, switch, ciclos y archivos.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/14_Inscripcion_Cursos/14_Inscripcion_Cursos.cpp).

**Prueba:** comparación con C++. Entrada: `2 ↵ A1 ↵ Ana Ruiz ↵ 1 0`.

<a id="14-inscripcion-cursos-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](14_Inscripcion_Cursos.cs#L2) | Habilita los tipos de `System`. |
| [3](14_Inscripcion_Cursos.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](14_Inscripcion_Cursos.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](14_Inscripcion_Cursos.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](14_Inscripcion_Cursos.cs#L8) | Define `class Curso`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](14_Inscripcion_Cursos.cs#L10) | Guarda `""` en `nombre`. |
| [11](14_Inscripcion_Cursos.cs#L11) | Guarda `0` en `cupo`. |
| [12](14_Inscripcion_Cursos.cs#L12) | Guarda `0` en `inscritos`. |
| [15](14_Inscripcion_Cursos.cs#L15) | Define `class Inscripcion`: agrupa los datos o comportamientos que se usarán juntos. |
| [17](14_Inscripcion_Cursos.cs#L17) | Guarda `""` en `matricula`. |
| [18](14_Inscripcion_Cursos.cs#L18) | Guarda `""` en `estudiante`. |
| [19](14_Inscripcion_Cursos.cs#L19) | Guarda `0` en `curso`. |
| [22](14_Inscripcion_Cursos.cs#L22) | Guarda `4` en `CURSOS`. |
| [23](14_Inscripcion_Cursos.cs#L23) | Guarda `60` en `MAX_INSCRITOS`. |
| [24](14_Inscripcion_Cursos.cs#L24) | Guarda `Enumerable.Range(0, CURSOS).Select(_ => new Curso()).ToArray()` en `cursos`. |
| [25](14_Inscripcion_Cursos.cs#L25) | Guarda `Enumerable.Range(0, MAX_INSCRITOS).Select(_ => new Inscripcion()).ToArray()` en `registro`. |
| [26](14_Inscripcion_Cursos.cs#L26) | Guarda `0` en `cantidad`. |

<a id="14-inscripcion-cursos-l28"></a>

| Línea | Qué hace |
|---:|---|
| [28](14_Inscripcion_Cursos.cs#L28) | Define `iniciar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [30](14_Inscripcion_Cursos.cs#L30) | Guarda `"Programacion I"` en `cursos[0].nombre`. |
| [31](14_Inscripcion_Cursos.cs#L31) | Guarda `3` en `cursos[0].cupo`. |
| [32](14_Inscripcion_Cursos.cs#L32) | Guarda `0` en `cursos[0].inscritos`. |
| [33](14_Inscripcion_Cursos.cs#L33) | Guarda `"Matematica I"` en `cursos[1].nombre`. |
| [34](14_Inscripcion_Cursos.cs#L34) | Guarda `4` en `cursos[1].cupo`. |
| [35](14_Inscripcion_Cursos.cs#L35) | Guarda `0` en `cursos[1].inscritos`. |
| [36](14_Inscripcion_Cursos.cs#L36) | Guarda `"Fisica I"` en `cursos[2].nombre`. |
| [37](14_Inscripcion_Cursos.cs#L37) | Guarda `3` en `cursos[2].cupo`. |
| [38](14_Inscripcion_Cursos.cs#L38) | Guarda `0` en `cursos[2].inscritos`. |
| [39](14_Inscripcion_Cursos.cs#L39) | Guarda `"Ingles I"` en `cursos[3].nombre`. |
| [40](14_Inscripcion_Cursos.cs#L40) | Guarda `4` en `cursos[3].cupo`. |
| [41](14_Inscripcion_Cursos.cs#L41) | Guarda `0` en `cursos[3].inscritos`. |

<a id="14-inscripcion-cursos-l44"></a>

| Línea | Qué hace |
|---:|---|
| [44](14_Inscripcion_Cursos.cs#L44) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [46](14_Inscripcion_Cursos.cs#L46) | Guarda `Abrir_r("inscripciones.txt")` en `archivo`. |
| [47](14_Inscripcion_Cursos.cs#L47) | Toma esta rama si `archivo == null` se cumple. |
| [49](14_Inscripcion_Cursos.cs#L49) | Termina aquí la función. |
| [51](14_Inscripcion_Cursos.cs#L51) | Guarda `new()` en `r`. |
| [52](14_Inscripcion_Cursos.cs#L52) | Repite el bloque mientras `true` se cumple. |
| [54](14_Inscripcion_Cursos.cs#L54) | Guarda `cantidad < MAX_INSCRITOS` en `condicion2`. |
| [55](14_Inscripcion_Cursos.cs#L55) | Toma esta rama si `condicion2` se cumple. |
| [57](14_Inscripcion_Cursos.cs#L57) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [58](14_Inscripcion_Cursos.cs#L58) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [60](14_Inscripcion_Cursos.cs#L60) | Guarda `lineaLeida1` en `r.matricula`. |
| [62](14_Inscripcion_Cursos.cs#L62) | Guarda `lineaLeida1 != null` en `condicion2`. |
| [64](14_Inscripcion_Cursos.cs#L64) | Toma esta rama si `!(condicion2)` se cumple. |
| [66](14_Inscripcion_Cursos.cs#L66) | Sale del ciclo o de la alternativa actual. |
| [68](14_Inscripcion_Cursos.cs#L68) | Toma esta rama si `r.matricula == ""` se cumple. |
| [70](14_Inscripcion_Cursos.cs#L70) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [72](14_Inscripcion_Cursos.cs#L72) | Guarda `archivo?.ReadLine()` en `lineaLeida3`. |
| [73](14_Inscripcion_Cursos.cs#L73) | Toma esta rama si `lineaLeida3 != null` se cumple. |
| [75](14_Inscripcion_Cursos.cs#L75) | Guarda `lineaLeida3` en `r.estudiante`. |
| [77](14_Inscripcion_Cursos.cs#L77) | Toma esta rama si `lineaLeida3 == null` se cumple. |
| [79](14_Inscripcion_Cursos.cs#L79) | Sale del ciclo o de la alternativa actual. |
| [81](14_Inscripcion_Cursos.cs#L81) | Guarda `true` en `datoValido4`. |
| [82](14_Inscripcion_Cursos.cs#L82) | Intenta la operación que puede fallar. |
| [84](14_Inscripcion_Cursos.cs#L84) | Guarda `int.Parse(PalabraArchivo(archivo))` en `r.curso`. |
| [86](14_Inscripcion_Cursos.cs#L86) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [88](14_Inscripcion_Cursos.cs#L88) | Guarda `false` en `datoValido4`. |
| [90](14_Inscripcion_Cursos.cs#L90) | Toma esta rama si `!(datoValido4)` se cumple. |
| [92](14_Inscripcion_Cursos.cs#L92) | Sale del ciclo o de la alternativa actual. |
| [94](14_Inscripcion_Cursos.cs#L94) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [95](14_Inscripcion_Cursos.cs#L95) | Toma esta rama si `((r.curso < 0) \|\| (r.curso >= CURSOS)) \|\| (cursos[r.curso].inscritos >= cursos[r.curso].cupo)` se cumple. |
| [97](14_Inscripcion_Cursos.cs#L97) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [99](14_Inscripcion_Cursos.cs#L99) | Guarda `r` en `registro[cantidad]`. |
| [100](14_Inscripcion_Cursos.cs#L100) | Incrementa `cantidad` en una unidad. |
| [101](14_Inscripcion_Cursos.cs#L101) | Incrementa `cursos[r.curso].inscritos` en una unidad. |
| [103](14_Inscripcion_Cursos.cs#L103) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="14-inscripcion-cursos-l106"></a>

| Línea | Qué hace |
|---:|---|
| [106](14_Inscripcion_Cursos.cs#L106) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [108](14_Inscripcion_Cursos.cs#L108) | Guarda `Abrir_w("inscripciones.txt")` en `archivo`. |
| [109](14_Inscripcion_Cursos.cs#L109) | Toma esta rama si `archivo == null` se cumple. |
| [111](14_Inscripcion_Cursos.cs#L111) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [112](14_Inscripcion_Cursos.cs#L112) | Termina aquí la función. |
| [114](14_Inscripcion_Cursos.cs#L114) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [116](14_Inscripcion_Cursos.cs#L116) | Ejecuta `archivo!.Write($"{registro[i].matricula}\n{registro[i].estudiante}\n{registro[i].curso}\n")` con los valores disponibles en este punto. |
| [118](14_Inscripcion_Cursos.cs#L118) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="14-inscripcion-cursos-l121"></a>

| Línea | Qué hace |
|---:|---|
| [121](14_Inscripcion_Cursos.cs#L121) | Define `mostrarCursos` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [123](14_Inscripcion_Cursos.cs#L123) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < CURSOS; i++`. |
| [125](14_Inscripcion_Cursos.cs#L125) | Imprime `$"{i + 1}. {cursos[i].nombre} \| Disponibles: {cursos[i].cupo - cursos[i].inscritos}"`. |

<a id="14-inscripcion-cursos-l129"></a>

| Línea | Qué hace |
|---:|---|
| [129](14_Inscripcion_Cursos.cs#L129) | Define `inscribir` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [131](14_Inscripcion_Cursos.cs#L131) | Toma esta rama si `cantidad >= MAX_INSCRITOS` se cumple. |
| [133](14_Inscripcion_Cursos.cs#L133) | Muestra sin cambiar de línea `"Limite general alcanzado.\n"`. |
| [134](14_Inscripcion_Cursos.cs#L134) | Termina aquí la función. |
| [136](14_Inscripcion_Cursos.cs#L136) | Guarda `new()` en `r`. |
| [137](14_Inscripcion_Cursos.cs#L137) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [138](14_Inscripcion_Cursos.cs#L138) | Muestra sin cambiar de línea `"Matricula: "`. |
| [139](14_Inscripcion_Cursos.cs#L139) | Lee una línea completa para `r.matricula`. |
| [140](14_Inscripcion_Cursos.cs#L140) | Muestra sin cambiar de línea `"Nombre: "`. |
| [141](14_Inscripcion_Cursos.cs#L141) | Lee una línea completa para `r.estudiante`. |
| [142](14_Inscripcion_Cursos.cs#L142) | Ejecuta `mostrarCursos()` con los valores disponibles en este punto. |
| [143](14_Inscripcion_Cursos.cs#L143) | Muestra sin cambiar de línea `"Numero de curso: "`. |
| [144](14_Inscripcion_Cursos.cs#L144) | Lee el siguiente dato y lo convierte a número para `r.curso`. |
| [145](14_Inscripcion_Cursos.cs#L145) | Decrementa `r.curso` en una unidad. |
| [146](14_Inscripcion_Cursos.cs#L146) | Toma esta rama si `(((r.matricula == "") \|\| (r.estudiante == "")) \|\| (r.curso < 0)) \|\| (r.curso >= CURSOS)` se cumple. |
| [148](14_Inscripcion_Cursos.cs#L148) | Muestra sin cambiar de línea `"Datos invalidos.\n"`. |
| [149](14_Inscripcion_Cursos.cs#L149) | Termina aquí la función. |
| [151](14_Inscripcion_Cursos.cs#L151) | Toma esta rama si `cursos[r.curso].inscritos >= cursos[r.curso].cupo` se cumple. |
| [153](14_Inscripcion_Cursos.cs#L153) | Muestra sin cambiar de línea `"Curso lleno.\n"`. |
| [154](14_Inscripcion_Cursos.cs#L154) | Termina aquí la función. |
| [156](14_Inscripcion_Cursos.cs#L156) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [158](14_Inscripcion_Cursos.cs#L158) | Toma esta rama si `(registro[i].matricula == r.matricula) && (registro[i].curso == r.curso)` se cumple. |
| [160](14_Inscripcion_Cursos.cs#L160) | Muestra sin cambiar de línea `"Ya inscrito en este curso.\n"`. |
| [161](14_Inscripcion_Cursos.cs#L161) | Termina aquí la función. |
| [164](14_Inscripcion_Cursos.cs#L164) | Guarda `r` en `registro[cantidad]`. |
| [165](14_Inscripcion_Cursos.cs#L165) | Incrementa `cantidad` en una unidad. |
| [166](14_Inscripcion_Cursos.cs#L166) | Incrementa `cursos[r.curso].inscritos` en una unidad. |
| [167](14_Inscripcion_Cursos.cs#L167) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [168](14_Inscripcion_Cursos.cs#L168) | Muestra sin cambiar de línea `"Inscripcion completada.\n"`. |

<a id="14-inscripcion-cursos-l171"></a>

| Línea | Qué hace |
|---:|---|
| [171](14_Inscripcion_Cursos.cs#L171) | Define `consultar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [173](14_Inscripcion_Cursos.cs#L173) | Guarda `""` en `matricula`. |
| [174](14_Inscripcion_Cursos.cs#L174) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [175](14_Inscripcion_Cursos.cs#L175) | Muestra sin cambiar de línea `"Matricula a consultar: "`. |
| [176](14_Inscripcion_Cursos.cs#L176) | Lee una línea completa para `matricula`. |
| [177](14_Inscripcion_Cursos.cs#L177) | Guarda `false` en `existe`. |
| [178](14_Inscripcion_Cursos.cs#L178) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [180](14_Inscripcion_Cursos.cs#L180) | Toma esta rama si `registro[i].matricula == matricula` se cumple. |
| [182](14_Inscripcion_Cursos.cs#L182) | Imprime `$"{registro[i].estudiante} \| {cursos[registro[i].curso].nombre}"`. |
| [183](14_Inscripcion_Cursos.cs#L183) | Guarda `true` en `existe`. |
| [186](14_Inscripcion_Cursos.cs#L186) | Toma esta rama si `!(existe)` se cumple. |
| [188](14_Inscripcion_Cursos.cs#L188) | Muestra sin cambiar de línea `"Sin inscripciones.\n"`. |

<a id="14-inscripcion-cursos-l192"></a>

| Línea | Qué hace |
|---:|---|
| [192](14_Inscripcion_Cursos.cs#L192) | Define `retirar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [194](14_Inscripcion_Cursos.cs#L194) | Guarda `""` en `matricula`. |
| [195](14_Inscripcion_Cursos.cs#L195) | Guarda `0` en `curso`. |
| [196](14_Inscripcion_Cursos.cs#L196) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [197](14_Inscripcion_Cursos.cs#L197) | Muestra sin cambiar de línea `"Matricula: "`. |
| [198](14_Inscripcion_Cursos.cs#L198) | Lee una línea completa para `matricula`. |
| [199](14_Inscripcion_Cursos.cs#L199) | Ejecuta `mostrarCursos()` con los valores disponibles en este punto. |
| [200](14_Inscripcion_Cursos.cs#L200) | Muestra sin cambiar de línea `"Numero de curso a retirar: "`. |
| [201](14_Inscripcion_Cursos.cs#L201) | Lee el siguiente dato y lo convierte a número para `curso`. |
| [202](14_Inscripcion_Cursos.cs#L202) | Decrementa `curso` en una unidad. |
| [203](14_Inscripcion_Cursos.cs#L203) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [205](14_Inscripcion_Cursos.cs#L205) | Toma esta rama si `(registro[i].matricula == matricula) && (registro[i].curso == curso)` se cumple. |
| [207](14_Inscripcion_Cursos.cs#L207) | Decrementa `cursos[curso].inscritos` en una unidad. |
| [208](14_Inscripcion_Cursos.cs#L208) | Controla el índice con inicialización, condición de continuación y actualización: `int j = i; j < cantidad - 1; j++`. |
| [210](14_Inscripcion_Cursos.cs#L210) | Guarda `registro[j + 1]` en `registro[j]`. |
| [212](14_Inscripcion_Cursos.cs#L212) | Decrementa `cantidad` en una unidad. |
| [213](14_Inscripcion_Cursos.cs#L213) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [214](14_Inscripcion_Cursos.cs#L214) | Muestra sin cambiar de línea `"Curso retirado.\n"`. |
| [215](14_Inscripcion_Cursos.cs#L215) | Termina aquí la función. |
| [218](14_Inscripcion_Cursos.cs#L218) | Muestra sin cambiar de línea `"Inscripcion no encontrada.\n"`. |

<a id="14-inscripcion-cursos-l221"></a>

| Línea | Qué hace |
|---:|---|
| [221](14_Inscripcion_Cursos.cs#L221) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [223](14_Inscripcion_Cursos.cs#L223) | Fija el punto como separador decimal en la lectura y la impresión. |
| [224](14_Inscripcion_Cursos.cs#L224) | Ejecuta `iniciar()` con los valores disponibles en este punto. |
| [225](14_Inscripcion_Cursos.cs#L225) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [226](14_Inscripcion_Cursos.cs#L226) | Guarda `0` en `opcion`. |
| [227](14_Inscripcion_Cursos.cs#L227) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [229](14_Inscripcion_Cursos.cs#L229) | Muestra sin cambiar de línea `"\n=== INSCRIPCIONES ===\n1. Ver cursos\n2. Inscribir\n3. Consultar estudiante\n4. Retirar curso\n0. Sali…`. |
| [230](14_Inscripcion_Cursos.cs#L230) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [231](14_Inscripcion_Cursos.cs#L231) | Toma esta rama si `opcion == 1` se cumple. |
| [233](14_Inscripcion_Cursos.cs#L233) | Ejecuta `mostrarCursos()` con los valores disponibles en este punto. |
| [235](14_Inscripcion_Cursos.cs#L235) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [237](14_Inscripcion_Cursos.cs#L237) | Ejecuta `inscribir()` con los valores disponibles en este punto. |
| [239](14_Inscripcion_Cursos.cs#L239) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [241](14_Inscripcion_Cursos.cs#L241) | Ejecuta `consultar()` con los valores disponibles en este punto. |
| [243](14_Inscripcion_Cursos.cs#L243) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [245](14_Inscripcion_Cursos.cs#L245) | Ejecuta `retirar()` con los valores disponibles en este punto. |
| [247](14_Inscripcion_Cursos.cs#L247) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [250](14_Inscripcion_Cursos.cs#L250) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [252](14_Inscripcion_Cursos.cs#L252) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [255](14_Inscripcion_Cursos.cs#L255) | Repite el bloque mientras `opcion != 0` se cumple. |
| [256](14_Inscripcion_Cursos.cs#L256) | Termina aquí la función y devuelve `0`. |

Líneas [259–268](14_Inscripcion_Cursos.cs#L259): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="14-inscripcion-cursos-l269"></a>

| Línea | Qué hace |
|---:|---|
| [269](14_Inscripcion_Cursos.cs#L269) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [270–279](14_Inscripcion_Cursos.cs#L270): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="14-inscripcion-cursos-l280"></a>

| Línea | Qué hace |
|---:|---|
| [280](14_Inscripcion_Cursos.cs#L280) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [282](14_Inscripcion_Cursos.cs#L282) | Intenta la operación que puede fallar. |
| [283](14_Inscripcion_Cursos.cs#L283) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="14-inscripcion-cursos-l285"></a>

| Línea | Qué hace |
|---:|---|
| [285](14_Inscripcion_Cursos.cs#L285) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [287](14_Inscripcion_Cursos.cs#L287) | Intenta la operación que puede fallar. |
| [288](14_Inscripcion_Cursos.cs#L288) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
