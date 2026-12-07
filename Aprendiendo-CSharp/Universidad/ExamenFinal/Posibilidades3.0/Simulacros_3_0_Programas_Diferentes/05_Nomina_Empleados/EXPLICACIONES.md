# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [05_Nomina_Empleados.cs](05_Nomina_Empleados.cs)

SIMULACRO 05 - CALCULO DE NOMINA Registrar empleados, horas trabajadas, horas extra y pago neto. Practica: struct, arreglos, funciones, switch, calculos y archivos. Las tasas son supuestos del ejercicio, no reglas laborales oficiales.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/05_Nomina_Empleados/05_Nomina_Empleados.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ E1 ↵ Ana Ruiz ↵ 100 42 2 ↵ E1 ↵ 45 3 0`.

<a id="05-nomina-empleados-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](05_Nomina_Empleados.cs#L2) | Habilita los tipos de `System`. |
| [3](05_Nomina_Empleados.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](05_Nomina_Empleados.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](05_Nomina_Empleados.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](05_Nomina_Empleados.cs#L8) | Define `class Empleado`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](05_Nomina_Empleados.cs#L10) | Guarda `""` en `codigo`. |
| [11](05_Nomina_Empleados.cs#L11) | Guarda `""` en `nombre`. |
| [12](05_Nomina_Empleados.cs#L12) | Guarda `0` en `tarifa`. |
| [13](05_Nomina_Empleados.cs#L13) | Guarda `0` en `horas`. |
| [16](05_Nomina_Empleados.cs#L16) | Guarda `50` en `MAX`. |
| [17](05_Nomina_Empleados.cs#L17) | Guarda `Enumerable.Range(0, MAX).Select(_ => new Empleado()).ToArray()` en `empleados`. |
| [18](05_Nomina_Empleados.cs#L18) | Guarda `0` en `cantidad`. |

<a id="05-nomina-empleados-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](05_Nomina_Empleados.cs#L20) | Define `sueldoBruto` con los parámetros `Empleado e`. El cuerpo se ejecuta al invocarla. |
| [22](05_Nomina_Empleados.cs#L22) | Toma esta rama si `e.horas <= 40` se cumple. |
| [24](05_Nomina_Empleados.cs#L24) | Termina aquí la función y devuelve `e.horas * e.tarifa`. |
| [26](05_Nomina_Empleados.cs#L26) | Termina aquí la función y devuelve `40 * e.tarifa + (e.horas - 40) * e.tarifa * 1.5`. |

<a id="05-nomina-empleados-l29"></a>

| Línea | Qué hace |
|---:|---|
| [29](05_Nomina_Empleados.cs#L29) | Define `descuento` con los parámetros `Empleado e`. El cuerpo se ejecuta al invocarla. |
| [31](05_Nomina_Empleados.cs#L31) | Termina aquí la función y devuelve `sueldoBruto(e) * 0.05`. |

<a id="05-nomina-empleados-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](05_Nomina_Empleados.cs#L34) | Define `sueldoNeto` con los parámetros `Empleado e`. El cuerpo se ejecuta al invocarla. |
| [36](05_Nomina_Empleados.cs#L36) | Termina aquí la función y devuelve `sueldoBruto(e) - descuento(e)`. |

<a id="05-nomina-empleados-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](05_Nomina_Empleados.cs#L39) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [41](05_Nomina_Empleados.cs#L41) | Guarda `Abrir_r("nomina.txt")` en `archivo`. |
| [42](05_Nomina_Empleados.cs#L42) | Toma esta rama si `archivo == null` se cumple. |
| [44](05_Nomina_Empleados.cs#L44) | Termina aquí la función. |
| [46](05_Nomina_Empleados.cs#L46) | Repite el bloque mientras `true` se cumple. |
| [48](05_Nomina_Empleados.cs#L48) | Guarda `cantidad < MAX` en `condicion2`. |
| [49](05_Nomina_Empleados.cs#L49) | Toma esta rama si `condicion2` se cumple. |
| [51](05_Nomina_Empleados.cs#L51) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [52](05_Nomina_Empleados.cs#L52) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [54](05_Nomina_Empleados.cs#L54) | Guarda `lineaLeida1` en `empleados[cantidad].codigo`. |
| [56](05_Nomina_Empleados.cs#L56) | Guarda `lineaLeida1 != null` en `condicion2`. |
| [58](05_Nomina_Empleados.cs#L58) | Toma esta rama si `!(condicion2)` se cumple. |
| [60](05_Nomina_Empleados.cs#L60) | Sale del ciclo o de la alternativa actual. |
| [62](05_Nomina_Empleados.cs#L62) | Toma esta rama si `empleados[cantidad].codigo == ""` se cumple. |
| [64](05_Nomina_Empleados.cs#L64) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [66](05_Nomina_Empleados.cs#L66) | Guarda `archivo?.ReadLine()` en `lineaLeida3`. |
| [67](05_Nomina_Empleados.cs#L67) | Toma esta rama si `lineaLeida3 != null` se cumple. |
| [69](05_Nomina_Empleados.cs#L69) | Guarda `lineaLeida3` en `empleados[cantidad].nombre`. |
| [71](05_Nomina_Empleados.cs#L71) | Toma esta rama si `lineaLeida3 == null` se cumple. |
| [73](05_Nomina_Empleados.cs#L73) | Sale del ciclo o de la alternativa actual. |
| [75](05_Nomina_Empleados.cs#L75) | Guarda `true` en `datoValido4`. |
| [76](05_Nomina_Empleados.cs#L76) | Intenta la operación que puede fallar. |
| [78](05_Nomina_Empleados.cs#L78) | Guarda `double.Parse(PalabraArchivo(archivo))` en `empleados[cantidad].tarifa`. |
| [79](05_Nomina_Empleados.cs#L79) | Guarda `double.Parse(PalabraArchivo(archivo))` en `empleados[cantidad].horas`. |
| [81](05_Nomina_Empleados.cs#L81) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [83](05_Nomina_Empleados.cs#L83) | Guarda `false` en `datoValido4`. |
| [85](05_Nomina_Empleados.cs#L85) | Toma esta rama si `!(datoValido4)` se cumple. |
| [87](05_Nomina_Empleados.cs#L87) | Sale del ciclo o de la alternativa actual. |
| [89](05_Nomina_Empleados.cs#L89) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [90](05_Nomina_Empleados.cs#L90) | Incrementa `cantidad` en una unidad. |
| [92](05_Nomina_Empleados.cs#L92) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="05-nomina-empleados-l95"></a>

| Línea | Qué hace |
|---:|---|
| [95](05_Nomina_Empleados.cs#L95) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [97](05_Nomina_Empleados.cs#L97) | Guarda `Abrir_w("nomina.txt")` en `archivo`. |
| [98](05_Nomina_Empleados.cs#L98) | Toma esta rama si `archivo == null` se cumple. |
| [100](05_Nomina_Empleados.cs#L100) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [101](05_Nomina_Empleados.cs#L101) | Termina aquí la función. |
| [103](05_Nomina_Empleados.cs#L103) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [105](05_Nomina_Empleados.cs#L105) | Ejecuta `archivo!.Write($"{empleados[i].codigo}\n{empleados[i].nombre}\n{empleados[i].tarifa:g6} {empleados[i].horas:g6}\n")` con los valores disponibles en este punto. |
| [107](05_Nomina_Empleados.cs#L107) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="05-nomina-empleados-l110"></a>

| Línea | Qué hace |
|---:|---|
| [110](05_Nomina_Empleados.cs#L110) | Define `registrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [112](05_Nomina_Empleados.cs#L112) | Toma esta rama si `cantidad == MAX` se cumple. |
| [114](05_Nomina_Empleados.cs#L114) | Muestra sin cambiar de línea `"Limite alcanzado.\n"`. |
| [115](05_Nomina_Empleados.cs#L115) | Termina aquí la función. |
| [117](05_Nomina_Empleados.cs#L117) | Guarda `new()` en `e`. |
| [118](05_Nomina_Empleados.cs#L118) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [119](05_Nomina_Empleados.cs#L119) | Muestra sin cambiar de línea `"Codigo: "`. |
| [120](05_Nomina_Empleados.cs#L120) | Lee una línea completa para `e.codigo`. |
| [121](05_Nomina_Empleados.cs#L121) | Muestra sin cambiar de línea `"Nombre: "`. |
| [122](05_Nomina_Empleados.cs#L122) | Lee una línea completa para `e.nombre`. |
| [123](05_Nomina_Empleados.cs#L123) | Muestra sin cambiar de línea `"Pago por hora: "`. |
| [124](05_Nomina_Empleados.cs#L124) | Lee el siguiente dato y lo convierte a número para `e.tarifa`. |
| [125](05_Nomina_Empleados.cs#L125) | Muestra sin cambiar de línea `"Horas de la semana: "`. |
| [126](05_Nomina_Empleados.cs#L126) | Lee el siguiente dato y lo convierte a número para `e.horas`. |
| [127](05_Nomina_Empleados.cs#L127) | Toma esta rama si `(((e.codigo == "") \|\| (e.nombre == "")) \|\| (e.tarifa <= 0)) \|\| (e.horas < 0)` se cumple. |
| [129](05_Nomina_Empleados.cs#L129) | Muestra sin cambiar de línea `"Datos invalidos.\n"`. |
| [130](05_Nomina_Empleados.cs#L130) | Termina aquí la función. |
| [132](05_Nomina_Empleados.cs#L132) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [134](05_Nomina_Empleados.cs#L134) | Toma esta rama si `empleados[i].codigo == e.codigo` se cumple. |
| [136](05_Nomina_Empleados.cs#L136) | Muestra sin cambiar de línea `"Codigo repetido.\n"`. |
| [137](05_Nomina_Empleados.cs#L137) | Termina aquí la función. |
| [140](05_Nomina_Empleados.cs#L140) | Guarda `e` en `empleados[cantidad]`. |
| [141](05_Nomina_Empleados.cs#L141) | Incrementa `cantidad` en una unidad. |
| [142](05_Nomina_Empleados.cs#L142) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [143](05_Nomina_Empleados.cs#L143) | Muestra sin cambiar de línea `"Empleado agregado.\n"`. |

<a id="05-nomina-empleados-l146"></a>

| Línea | Qué hace |
|---:|---|
| [146](05_Nomina_Empleados.cs#L146) | Define `reporte` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [148](05_Nomina_Empleados.cs#L148) | Guarda `0` en `total`. |
| [149](05_Nomina_Empleados.cs#L149) | Imprime `$"{"Empleado",-23}{"Bruto",12}{"Descuento",12}{"Neto",12}"`. |
| [150](05_Nomina_Empleados.cs#L150) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [152](05_Nomina_Empleados.cs#L152) | Imprime `$"{empleados[i].nombre,-23}{sueldoBruto(empleados[i]),12:F2}{descuento(empleados[i]),12:F2}{sueldoNeto(em…`. |
| [153](05_Nomina_Empleados.cs#L153) | Añade al valor anterior de `total` la expresión `sueldoNeto(empleados[i])`. |
| [155](05_Nomina_Empleados.cs#L155) | Imprime `$"TOTAL A PAGAR: RD$ {total:F2}"`. |

<a id="05-nomina-empleados-l158"></a>

| Línea | Qué hace |
|---:|---|
| [158](05_Nomina_Empleados.cs#L158) | Define `actualizarHoras` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [160](05_Nomina_Empleados.cs#L160) | Guarda `""` en `codigo`. |
| [161](05_Nomina_Empleados.cs#L161) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [162](05_Nomina_Empleados.cs#L162) | Muestra sin cambiar de línea `"Codigo del empleado: "`. |
| [163](05_Nomina_Empleados.cs#L163) | Lee una línea completa para `codigo`. |
| [164](05_Nomina_Empleados.cs#L164) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [166](05_Nomina_Empleados.cs#L166) | Toma esta rama si `empleados[i].codigo == codigo` se cumple. |
| [168](05_Nomina_Empleados.cs#L168) | Guarda `0` en `horas`. |
| [169](05_Nomina_Empleados.cs#L169) | Muestra sin cambiar de línea `"Nuevas horas: "`. |
| [170](05_Nomina_Empleados.cs#L170) | Lee el siguiente dato y lo convierte a número para `horas`. |
| [171](05_Nomina_Empleados.cs#L171) | Toma esta rama si `horas < 0` se cumple. |
| [173](05_Nomina_Empleados.cs#L173) | Muestra sin cambiar de línea `"Horas invalidas.\n"`. |
| [174](05_Nomina_Empleados.cs#L174) | Termina aquí la función. |
| [176](05_Nomina_Empleados.cs#L176) | Guarda `horas` en `empleados[i].horas`. |
| [177](05_Nomina_Empleados.cs#L177) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [178](05_Nomina_Empleados.cs#L178) | Muestra sin cambiar de línea `"Horas actualizadas.\n"`. |
| [179](05_Nomina_Empleados.cs#L179) | Termina aquí la función. |
| [182](05_Nomina_Empleados.cs#L182) | Muestra sin cambiar de línea `"No encontrado.\n"`. |

<a id="05-nomina-empleados-l185"></a>

| Línea | Qué hace |
|---:|---|
| [185](05_Nomina_Empleados.cs#L185) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [187](05_Nomina_Empleados.cs#L187) | Fija el punto como separador decimal en la lectura y la impresión. |
| [188](05_Nomina_Empleados.cs#L188) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [189](05_Nomina_Empleados.cs#L189) | Guarda `0` en `opcion`. |
| [190](05_Nomina_Empleados.cs#L190) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [192](05_Nomina_Empleados.cs#L192) | Muestra sin cambiar de línea `"\n=== NOMINA SEMANAL ===\n1. Registrar empleado\n2. Cambiar horas\n3. Ver nomina\n0. Salir\nOpcion: "`. |
| [193](05_Nomina_Empleados.cs#L193) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [194](05_Nomina_Empleados.cs#L194) | Toma esta rama si `opcion == 1` se cumple. |
| [196](05_Nomina_Empleados.cs#L196) | Ejecuta `registrar()` con los valores disponibles en este punto. |
| [198](05_Nomina_Empleados.cs#L198) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [200](05_Nomina_Empleados.cs#L200) | Ejecuta `actualizarHoras()` con los valores disponibles en este punto. |
| [202](05_Nomina_Empleados.cs#L202) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [204](05_Nomina_Empleados.cs#L204) | Ejecuta `reporte()` con los valores disponibles en este punto. |
| [206](05_Nomina_Empleados.cs#L206) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [209](05_Nomina_Empleados.cs#L209) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [211](05_Nomina_Empleados.cs#L211) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [214](05_Nomina_Empleados.cs#L214) | Repite el bloque mientras `opcion != 0` se cumple. |
| [215](05_Nomina_Empleados.cs#L215) | Termina aquí la función y devuelve `0`. |

Líneas [218–227](05_Nomina_Empleados.cs#L218): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="05-nomina-empleados-l228"></a>

| Línea | Qué hace |
|---:|---|
| [228](05_Nomina_Empleados.cs#L228) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [229–238](05_Nomina_Empleados.cs#L229): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="05-nomina-empleados-l239"></a>

| Línea | Qué hace |
|---:|---|
| [239](05_Nomina_Empleados.cs#L239) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [241](05_Nomina_Empleados.cs#L241) | Intenta la operación que puede fallar. |
| [242](05_Nomina_Empleados.cs#L242) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="05-nomina-empleados-l244"></a>

| Línea | Qué hace |
|---:|---|
| [244](05_Nomina_Empleados.cs#L244) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [246](05_Nomina_Empleados.cs#L246) | Intenta la operación que puede fallar. |
| [247](05_Nomina_Empleados.cs#L247) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
