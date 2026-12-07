# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [AccMashEtapa1.cs](AccMashEtapa1.cs)

Sigue mostrarNegocio, mostrarMenu, entregarPedido en el programa y observa la salida «Seleccione una opcion (1-5)».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Versiones/AccMashEtapa1.cpp).

**Prueba:** comparación con C++. Entrada: `2`.

<a id="accmashetapa1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](AccMashEtapa1.cs#L2) | Habilita los tipos de `System`. |
| [4](AccMashEtapa1.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="accmashetapa1-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](AccMashEtapa1.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](AccMashEtapa1.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](AccMashEtapa1.cs#L9) | Guarda `0` en `opcion`. |
| [10](AccMashEtapa1.cs#L10) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [11](AccMashEtapa1.cs#L11) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [12](AccMashEtapa1.cs#L12) | Muestra sin cambiar de línea `"\nSeleccione una opcion (1-5): "`. |
| [13](AccMashEtapa1.cs#L13) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [14](AccMashEtapa1.cs#L14) | Ejecuta `entregarPedido(opcion)` con los valores disponibles en este punto. |
| [15](AccMashEtapa1.cs#L15) | Termina aquí la función y devuelve `0`. |

Líneas [18–25](AccMashEtapa1.cs#L18): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l258).

<a id="accmashetapa1-l26"></a>

| Línea | Qué hace |
|---:|---|
| [26](AccMashEtapa1.cs#L26) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [28](AccMashEtapa1.cs#L28) | Imprime `"\n                      MENU DE PERFUMES\n"`. |
| [29](AccMashEtapa1.cs#L29) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [30](AccMashEtapa1.cs#L30) | Imprime `$"\| {"Opcion",-6} \| {"Perfume",-40} \| {"Precio RD$",10} \|"`. |
| [31](AccMashEtapa1.cs#L31) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [32](AccMashEtapa1.cs#L32) | Imprime `$"\| {"1",-6} \| {"One Million 3.4 oz",-40} \| {5000.00,10:F2} \|"`. |
| [33](AccMashEtapa1.cs#L33) | Imprime `$"\| {"2",-6} \| {"Armani Acqua di Gio 3.4 oz",-40} \| {7500.00,10:F2} \|"`. |
| [34](AccMashEtapa1.cs#L34) | Imprime `$"\| {"3",-6} \| {"Dolce Gabbana Light Blue 4.2 oz",-40} \| {4200.00,10:F2} \|"`. |
| [35](AccMashEtapa1.cs#L35) | Imprime `$"\| {"4",-6} \| {"Nautica Voyage 3.4 oz",-40} \| {2500.00,10:F2} \|"`. |
| [36](AccMashEtapa1.cs#L36) | Imprime `$"\| {"5",-6} \| {"Valentino Born in Roma 3.4 oz",-40} \| {6500.00,10:F2} \|"`. |
| [37](AccMashEtapa1.cs#L37) | Imprime `"+--------+------------------------------------------+------------+"`. |

<a id="accmashetapa1-l40"></a>

| Línea | Qué hace |
|---:|---|
| [40](AccMashEtapa1.cs#L40) | Define `entregarPedido` con los parámetros `int opcion`. El cuerpo se ejecuta al invocarla. |
| [42](AccMashEtapa1.cs#L42) | Toma esta rama si `opcion == 1` se cumple. |
| [44](AccMashEtapa1.cs#L44) | Imprime `"\nAqui esta su pedido: One Million 3.4 oz"`. |
| [46](AccMashEtapa1.cs#L46) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [48](AccMashEtapa1.cs#L48) | Imprime `"\nAqui esta su pedido: Armani Acqua di Gio 3.4 oz"`. |
| [50](AccMashEtapa1.cs#L50) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [52](AccMashEtapa1.cs#L52) | Imprime `"\nAqui esta su pedido: Dolce Gabbana Light Blue 4.2 oz"`. |
| [54](AccMashEtapa1.cs#L54) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [56](AccMashEtapa1.cs#L56) | Imprime `"\nAqui esta su pedido: Nautica Voyage 3.4 oz"`. |
| [58](AccMashEtapa1.cs#L58) | Toma esta rama si `if (opcion == 5)` se cumple. |
| [60](AccMashEtapa1.cs#L60) | Imprime `"\nAqui esta su pedido: Valentino Born in Roma 3.4 oz"`. |
| [62](AccMashEtapa1.cs#L62) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [64](AccMashEtapa1.cs#L64) | Imprime `"\nOpcion invalida. Seleccione del 1 al 5."`. |

Líneas [68–78](AccMashEtapa1.cs#L68): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [AccMashEtapa2.cs](AccMashEtapa2.cs)

Sigue mostrarNegocio, mostrarMenu, obtenerPerfume, obtenerPrecio, calcularITBIS en el programa y observa la salida «Seleccione una opcion (0-5)».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Versiones/AccMashEtapa2.cpp).

**Prueba:** comparación con C++. Entrada: `1 2 0 ↵ Ana Ruiz ↵ 000`.

<a id="accmashetapa2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](AccMashEtapa2.cs#L2) | Habilita los tipos de `System`. |
| [4](AccMashEtapa2.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="accmashetapa2-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](AccMashEtapa2.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](AccMashEtapa2.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](AccMashEtapa2.cs#L9) | Guarda `0` en `opcion`. |
| [10](AccMashEtapa2.cs#L10) | Guarda `0` en `cantidad`. |
| [12](AccMashEtapa2.cs#L12) | Guarda `{ 0, 0, 0, 0, 0 }` en `cantidades`. |
| [13](AccMashEtapa2.cs#L13) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [14](AccMashEtapa2.cs#L14) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [16](AccMashEtapa2.cs#L16) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [17](AccMashEtapa2.cs#L17) | Muestra sin cambiar de línea `"\nSeleccione una opcion (0-5): "`. |
| [18](AccMashEtapa2.cs#L18) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [20](AccMashEtapa2.cs#L20) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > 5)` se cumple. |
| [22](AccMashEtapa2.cs#L22) | Muestra sin cambiar de línea `"Opcion invalida. Seleccione del 0 al 5: "`. |
| [23](AccMashEtapa2.cs#L23) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [25](AccMashEtapa2.cs#L25) | Toma esta rama si `opcion != 0` se cumple. |
| [27](AccMashEtapa2.cs#L27) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [28](AccMashEtapa2.cs#L28) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [29](AccMashEtapa2.cs#L29) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [30](AccMashEtapa2.cs#L30) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [32](AccMashEtapa2.cs#L32) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [34](AccMashEtapa2.cs#L34) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [35](AccMashEtapa2.cs#L35) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [38](AccMashEtapa2.cs#L38) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [39](AccMashEtapa2.cs#L39) | Imprime `"\nProducto agregado a su pedido."`. |
| [40](AccMashEtapa2.cs#L40) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [43](AccMashEtapa2.cs#L43) | Repite el bloque mientras `opcion != 0` se cumple. |
| [45](AccMashEtapa2.cs#L45) | Ejecuta `mostrarFactura(cantidades)` con los valores disponibles en este punto. |
| [46](AccMashEtapa2.cs#L46) | Termina aquí la función y devuelve `0`. |

Líneas [49–56](AccMashEtapa2.cs#L49): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l258).

<a id="accmashetapa2-l57"></a>

| Línea | Qué hace |
|---:|---|
| [57](AccMashEtapa2.cs#L57) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [59](AccMashEtapa2.cs#L59) | Imprime `"\n                      MENU DE PERFUMES\n"`. |
| [60](AccMashEtapa2.cs#L60) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [61](AccMashEtapa2.cs#L61) | Imprime `$"\| {"Opcion",-6} \| {"Perfume",-40} \| {"Precio RD$",10} \|"`. |
| [62](AccMashEtapa2.cs#L62) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [63](AccMashEtapa2.cs#L63) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i <= 5; i++`. |
| [65](AccMashEtapa2.cs#L65) | Imprime `$"\| {i,-6} \| {obtenerPerfume(i),-40} \| {obtenerPrecio(i),10:F2} \|"`. |
| [67](AccMashEtapa2.cs#L67) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [68](AccMashEtapa2.cs#L68) | Imprime `"0. Finalizar compra"`. |

<a id="accmashetapa2-l71"></a>

| Línea | Qué hace |
|---:|---|
| [71](AccMashEtapa2.cs#L71) | Define `obtenerPerfume` con los parámetros `int opcion`. El cuerpo se ejecuta al invocarla. |
| [73](AccMashEtapa2.cs#L73) | Toma esta rama si `opcion == 1` se cumple. |
| [75](AccMashEtapa2.cs#L75) | Termina aquí la función y devuelve `"One Million 3.4 oz"`. |
| [77](AccMashEtapa2.cs#L77) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [79](AccMashEtapa2.cs#L79) | Termina aquí la función y devuelve `"Armani Acqua di Gio 3.4 oz"`. |
| [81](AccMashEtapa2.cs#L81) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [83](AccMashEtapa2.cs#L83) | Termina aquí la función y devuelve `"Dolce Gabbana Light Blue 4.2 oz"`. |
| [85](AccMashEtapa2.cs#L85) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [87](AccMashEtapa2.cs#L87) | Termina aquí la función y devuelve `"Nautica Voyage 3.4 oz"`. |
| [89](AccMashEtapa2.cs#L89) | Toma esta rama si `if (opcion == 5)` se cumple. |
| [91](AccMashEtapa2.cs#L91) | Termina aquí la función y devuelve `"Valentino Born in Roma 3.4 oz"`. |
| [93](AccMashEtapa2.cs#L93) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [95](AccMashEtapa2.cs#L95) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="accmashetapa2-l99"></a>

| Línea | Qué hace |
|---:|---|
| [99](AccMashEtapa2.cs#L99) | Define `obtenerPrecio` con los parámetros `int opcion`. El cuerpo se ejecuta al invocarla. |
| [101](AccMashEtapa2.cs#L101) | Toma esta rama si `opcion == 1` se cumple. |
| [103](AccMashEtapa2.cs#L103) | Termina aquí la función y devuelve `5000.00`. |
| [105](AccMashEtapa2.cs#L105) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [107](AccMashEtapa2.cs#L107) | Termina aquí la función y devuelve `7500.00`. |
| [109](AccMashEtapa2.cs#L109) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [111](AccMashEtapa2.cs#L111) | Termina aquí la función y devuelve `4200.00`. |
| [113](AccMashEtapa2.cs#L113) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [115](AccMashEtapa2.cs#L115) | Termina aquí la función y devuelve `2500.00`. |
| [117](AccMashEtapa2.cs#L117) | Toma esta rama si `if (opcion == 5)` se cumple. |
| [119](AccMashEtapa2.cs#L119) | Termina aquí la función y devuelve `6500.00`. |
| [121](AccMashEtapa2.cs#L121) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [123](AccMashEtapa2.cs#L123) | Termina aquí la función y devuelve `0`. |

Líneas [127–133](AccMashEtapa2.cs#L127): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l298).

<a id="accmashetapa2-l134"></a>

| Línea | Qué hace |
|---:|---|
| [134](AccMashEtapa2.cs#L134) | Define `mostrarFactura` con los parámetros `int[] cantidades`. El cuerpo se ejecuta al invocarla. |
| [136](AccMashEtapa2.cs#L136) | Guarda `0` en `subtotal`. |
| [137](AccMashEtapa2.cs#L137) | Guarda `0` en `itbis`. |
| [138](AccMashEtapa2.cs#L138) | Guarda `0` en `totalGeneral`. |
| [139](AccMashEtapa2.cs#L139) | Guarda `0` en `importe`. |
| [140](AccMashEtapa2.cs#L140) | Guarda `0` en `totalUnidades`. |
| [141](AccMashEtapa2.cs#L141) | Imprime `"\n\n==============================================================="`. |
| [142](AccMashEtapa2.cs#L142) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [143](AccMashEtapa2.cs#L143) | Imprime `"                         FACTURA DE COMPRA"`. |
| [144](AccMashEtapa2.cs#L144) | Imprime `"==============================================================="`. |
| [145](AccMashEtapa2.cs#L145) | Imprime `$"{"Perfume",-36}{"Cantidad",10}{"Precio",12}{"Importe",14}"`. |
| [146](AccMashEtapa2.cs#L146) | Imprime `"------------------------------------------------------------------------"`. |
| [148](AccMashEtapa2.cs#L148) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 5; i++`. |
| [151](AccMashEtapa2.cs#L151) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [153](AccMashEtapa2.cs#L153) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [154](AccMashEtapa2.cs#L154) | Imprime `$"{obtenerPerfume(i + 1),-36}{cantidades[i],10}{obtenerPrecio(i + 1),12:F2}{importe,14:F2}"`. |
| [155](AccMashEtapa2.cs#L155) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [156](AccMashEtapa2.cs#L156) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [160](AccMashEtapa2.cs#L160) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [162](AccMashEtapa2.cs#L162) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [163](AccMashEtapa2.cs#L163) | Imprime `"------------------------------------------------------------------------"`. |
| [164](AccMashEtapa2.cs#L164) | Imprime `$"Total de unidades: {totalUnidades}"`. |
| [165](AccMashEtapa2.cs#L165) | Imprime `$"Subtotal: RD$ {subtotal:F2}"`. |
| [166](AccMashEtapa2.cs#L166) | Imprime `$"ITBIS (18%): RD$ {itbis:F2}"`. |
| [167](AccMashEtapa2.cs#L167) | Imprime `"------------------------------------------------------------------------"`. |
| [168](AccMashEtapa2.cs#L168) | Imprime `$"TOTAL GENERAL: RD$ {totalGeneral:F2}"`. |
| [169](AccMashEtapa2.cs#L169) | Imprime `"==============================================================="`. |
| [170](AccMashEtapa2.cs#L170) | Imprime `"Gracias por comprar en Accesorios Mashiaj."`. |

Líneas [173–183](AccMashEtapa2.cs#L173): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [AccMashEtapa3.cs](AccMashEtapa3.cs)

Sigue mostrarNegocio, mostrarMenu, obtenerPerfume, obtenerPrecio, calcularITBIS en el programa y observa la salida «Seleccione una opcion (0-5)».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Versiones/AccMashEtapa3.cpp).

**Prueba:** comparación con C++. Entrada: `1 2 0 ↵ Ana Ruiz ↵ 000`.

<a id="accmashetapa3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](AccMashEtapa3.cs#L2) | Habilita los tipos de `System`. |
| [3](AccMashEtapa3.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](AccMashEtapa3.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="accmashetapa3-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](AccMashEtapa3.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](AccMashEtapa3.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](AccMashEtapa3.cs#L10) | Guarda `0` en `opcion`. |
| [11](AccMashEtapa3.cs#L11) | Guarda `0` en `cantidad`. |
| [13](AccMashEtapa3.cs#L13) | Guarda `{ 0, 0, 0, 0, 0 }` en `cantidades`. |
| [14](AccMashEtapa3.cs#L14) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [15](AccMashEtapa3.cs#L15) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [17](AccMashEtapa3.cs#L17) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [18](AccMashEtapa3.cs#L18) | Muestra sin cambiar de línea `"\nSeleccione una opcion (0-5): "`. |
| [19](AccMashEtapa3.cs#L19) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [21](AccMashEtapa3.cs#L21) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > 5)` se cumple. |
| [23](AccMashEtapa3.cs#L23) | Muestra sin cambiar de línea `"Opcion invalida. Seleccione del 0 al 5: "`. |
| [24](AccMashEtapa3.cs#L24) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [26](AccMashEtapa3.cs#L26) | Toma esta rama si `opcion != 0` se cumple. |
| [28](AccMashEtapa3.cs#L28) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [29](AccMashEtapa3.cs#L29) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [30](AccMashEtapa3.cs#L30) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [31](AccMashEtapa3.cs#L31) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [33](AccMashEtapa3.cs#L33) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [35](AccMashEtapa3.cs#L35) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [36](AccMashEtapa3.cs#L36) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [39](AccMashEtapa3.cs#L39) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [40](AccMashEtapa3.cs#L40) | Imprime `"\nProducto agregado a su pedido."`. |
| [41](AccMashEtapa3.cs#L41) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [44](AccMashEtapa3.cs#L44) | Repite el bloque mientras `opcion != 0` se cumple. |
| [46](AccMashEtapa3.cs#L46) | Ejecuta `mostrarFactura(cantidades)` con los valores disponibles en este punto. |
| [48](AccMashEtapa3.cs#L48) | Ejecuta `guardarRecibo(cantidades)` con los valores disponibles en este punto. |
| [49](AccMashEtapa3.cs#L49) | Termina aquí la función y devuelve `0`. |

Líneas [52–59](AccMashEtapa3.cs#L52): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [60–73](AccMashEtapa3.cs#L60): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa2.cs, desde la línea 57](AccMashEtapa2.cs#L57); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa2-l57).

Líneas [74–101](AccMashEtapa3.cs#L74): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa2.cs, desde la línea 71](AccMashEtapa2.cs#L71); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa2-l71).

Líneas [102–129](AccMashEtapa3.cs#L102): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa2.cs, desde la línea 99](AccMashEtapa2.cs#L99); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa2-l99).

Líneas [130–136](AccMashEtapa3.cs#L130): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [137–175](AccMashEtapa3.cs#L137): `static void mostrarFactura(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa2.cs, desde la línea 134](AccMashEtapa2.cs#L134); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa2-l134).

<a id="accmashetapa3-l176"></a>

| Línea | Qué hace |
|---:|---|
| [176](AccMashEtapa3.cs#L176) | Define `guardarRecibo` con los parámetros `int[] cantidades`. El cuerpo se ejecuta al invocarla. |
| [179](AccMashEtapa3.cs#L179) | Guarda `Abrir_w("recibo.txt")` en `archivo`. |
| [181](AccMashEtapa3.cs#L181) | Toma esta rama si `archivo == null` se cumple. |
| [183](AccMashEtapa3.cs#L183) | Imprime `"Error al abrir el archivo recibo.txt"`. |
| [184](AccMashEtapa3.cs#L184) | Termina aquí la función. |
| [186](AccMashEtapa3.cs#L186) | Guarda `0` en `subtotal`. |
| [187](AccMashEtapa3.cs#L187) | Guarda `0` en `itbis`. |
| [188](AccMashEtapa3.cs#L188) | Guarda `0` en `totalGeneral`. |
| [189](AccMashEtapa3.cs#L189) | Guarda `0` en `importe`. |
| [190](AccMashEtapa3.cs#L190) | Guarda `0` en `totalUnidades`. |
| [192](AccMashEtapa3.cs#L192) | Guarda `\n")` en `archivo!.Write("\n\n==============================================================`. |
| [193](AccMashEtapa3.cs#L193) | Ejecuta `archivo!.Write("                       ACCESORIOS MASHIAJ\n")` con los valores disponibles en este punto. |
| [194](AccMashEtapa3.cs#L194) | Ejecuta `archivo!.Write("                         FACTURA DE COMPRA\n")` con los valores disponibles en este punto. |
| [195](AccMashEtapa3.cs#L195) | Guarda `\n")` en `archivo!.Write("==============================================================`. |
| [196](AccMashEtapa3.cs#L196) | Ejecuta `archivo!.Write($"{"Perfume",-36}{"Cantidad",10}{"Precio",12}{"Importe",14}\n")` con los valores disponibles en este punto. |
| [197](AccMashEtapa3.cs#L197) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [199](AccMashEtapa3.cs#L199) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 5; i++`. |
| [202](AccMashEtapa3.cs#L202) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [204](AccMashEtapa3.cs#L204) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [205](AccMashEtapa3.cs#L205) | Ejecuta `archivo!.Write($"{obtenerPerfume(i + 1),-36}{cantidades[i],10}{obtenerPrecio(i + 1),12:F2}{importe,14:F2}\n")` con los valores disponibles en este punto. |
| [206](AccMashEtapa3.cs#L206) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [207](AccMashEtapa3.cs#L207) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [211](AccMashEtapa3.cs#L211) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [213](AccMashEtapa3.cs#L213) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [214](AccMashEtapa3.cs#L214) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [215](AccMashEtapa3.cs#L215) | Ejecuta `archivo!.Write($"Total de unidades: {totalUnidades}\n")` con los valores disponibles en este punto. |
| [216](AccMashEtapa3.cs#L216) | Ejecuta `archivo!.Write($"Subtotal: RD$ {subtotal:F2}\n")` con los valores disponibles en este punto. |
| [217](AccMashEtapa3.cs#L217) | Ejecuta `archivo!.Write($"ITBIS (18%): RD$ {itbis:F2}\n")` con los valores disponibles en este punto. |
| [218](AccMashEtapa3.cs#L218) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [219](AccMashEtapa3.cs#L219) | Ejecuta `archivo!.Write($"TOTAL GENERAL: RD$ {totalGeneral:F2}\n")` con los valores disponibles en este punto. |
| [220](AccMashEtapa3.cs#L220) | Guarda `\n")` en `archivo!.Write("==============================================================`. |
| [221](AccMashEtapa3.cs#L221) | Ejecuta `archivo!.Write("Gracias por comprar en Accesorios Mashiaj.\n")` con los valores disponibles en este punto. |
| [223](AccMashEtapa3.cs#L223) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [224](AccMashEtapa3.cs#L224) | Imprime `"\nFactura guardada en recibo.txt"`. |

Líneas [227–236](AccMashEtapa3.cs#L227): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="accmashetapa3-l237"></a>

| Línea | Qué hace |
|---:|---|
| [237](AccMashEtapa3.cs#L237) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [239](AccMashEtapa3.cs#L239) | Intenta la operación que puede fallar. |
| [240](AccMashEtapa3.cs#L240) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [AccMashEtapa4.cs](AccMashEtapa4.cs)

Sigue mostrarNegocio, mostrarMenu, obtenerPerfume, obtenerPrecio, calcularITBIS en el programa y observa la salida «Seleccione una opcion (0-5)».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Versiones/AccMashEtapa4.cpp).

**Prueba:** comparación con C++. Entrada: `1 2 0 ↵ Ana Ruiz ↵ 000`.

<a id="accmashetapa4-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](AccMashEtapa4.cs#L2) | Habilita los tipos de `System`. |
| [3](AccMashEtapa4.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](AccMashEtapa4.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="accmashetapa4-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](AccMashEtapa4.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](AccMashEtapa4.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](AccMashEtapa4.cs#L10) | Guarda `0` en `opcion`. |
| [11](AccMashEtapa4.cs#L11) | Guarda `0` en `cantidad`. |
| [13](AccMashEtapa4.cs#L13) | Guarda `""` en `nombreCliente`. |
| [14](AccMashEtapa4.cs#L14) | Guarda `""` en `telefonoCliente`. |
| [16](AccMashEtapa4.cs#L16) | Guarda `{ 0, 0, 0, 0, 0 }` en `cantidades`. |
| [17](AccMashEtapa4.cs#L17) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [18](AccMashEtapa4.cs#L18) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [20](AccMashEtapa4.cs#L20) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [21](AccMashEtapa4.cs#L21) | Muestra sin cambiar de línea `"\nSeleccione una opcion (0-5): "`. |
| [22](AccMashEtapa4.cs#L22) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [24](AccMashEtapa4.cs#L24) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > 5)` se cumple. |
| [26](AccMashEtapa4.cs#L26) | Muestra sin cambiar de línea `"Opcion invalida. Seleccione del 0 al 5: "`. |
| [27](AccMashEtapa4.cs#L27) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [29](AccMashEtapa4.cs#L29) | Toma esta rama si `opcion != 0` se cumple. |
| [31](AccMashEtapa4.cs#L31) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [32](AccMashEtapa4.cs#L32) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [33](AccMashEtapa4.cs#L33) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [34](AccMashEtapa4.cs#L34) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [36](AccMashEtapa4.cs#L36) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [38](AccMashEtapa4.cs#L38) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [39](AccMashEtapa4.cs#L39) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [42](AccMashEtapa4.cs#L42) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [43](AccMashEtapa4.cs#L43) | Imprime `"\nProducto agregado a su pedido."`. |
| [44](AccMashEtapa4.cs#L44) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [47](AccMashEtapa4.cs#L47) | Repite el bloque mientras `opcion != 0` se cumple. |
| [49](AccMashEtapa4.cs#L49) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [50](AccMashEtapa4.cs#L50) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [51](AccMashEtapa4.cs#L51) | Lee una línea completa para `nombreCliente`. |
| [52](AccMashEtapa4.cs#L52) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [53](AccMashEtapa4.cs#L53) | Lee una línea completa para `telefonoCliente`. |
| [55](AccMashEtapa4.cs#L55) | Ejecuta `mostrarFactura(cantidades)` con los valores disponibles en este punto. |
| [57](AccMashEtapa4.cs#L57) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [59](AccMashEtapa4.cs#L59) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [60](AccMashEtapa4.cs#L60) | Termina aquí la función y devuelve `0`. |

Líneas [63–70](AccMashEtapa4.cs#L63): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [71–84](AccMashEtapa4.cs#L71): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa2.cs, desde la línea 57](AccMashEtapa2.cs#L57); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa2-l57).

Líneas [85–112](AccMashEtapa4.cs#L85): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa2.cs, desde la línea 71](AccMashEtapa2.cs#L71); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa2-l71).

Líneas [113–140](AccMashEtapa4.cs#L113): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa2.cs, desde la línea 99](AccMashEtapa2.cs#L99); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa2-l99).

Líneas [141–147](AccMashEtapa4.cs#L141): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l298).

<a id="accmashetapa4-l148"></a>

| Línea | Qué hace |
|---:|---|
| [148](AccMashEtapa4.cs#L148) | Define `mostrarFactura` con los parámetros `int[] cantidades`. El cuerpo se ejecuta al invocarla. |
| [150](AccMashEtapa4.cs#L150) | Guarda `0` en `subtotal`. |
| [151](AccMashEtapa4.cs#L151) | Guarda `0` en `itbis`. |
| [152](AccMashEtapa4.cs#L152) | Guarda `0` en `totalGeneral`. |
| [153](AccMashEtapa4.cs#L153) | Guarda `0` en `importe`. |
| [154](AccMashEtapa4.cs#L154) | Guarda `0` en `totalUnidades`. |
| [155](AccMashEtapa4.cs#L155) | Imprime `"\n\n========================================================================"`. |
| [156](AccMashEtapa4.cs#L156) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [157](AccMashEtapa4.cs#L157) | Imprime `"                         FACTURA DE COMPRA"`. |
| [158](AccMashEtapa4.cs#L158) | Imprime `"========================================================================"`. |
| [159](AccMashEtapa4.cs#L159) | Imprime `$"{"Perfume",-36}{"Cantidad",10}{"Precio",12}{"Importe",14}"`. |
| [160](AccMashEtapa4.cs#L160) | Imprime `"------------------------------------------------------------------------"`. |
| [162](AccMashEtapa4.cs#L162) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 5; i++`. |
| [165](AccMashEtapa4.cs#L165) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [167](AccMashEtapa4.cs#L167) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [168](AccMashEtapa4.cs#L168) | Imprime `$"{obtenerPerfume(i + 1),-36}{cantidades[i],10}{obtenerPrecio(i + 1),12:F2}{importe,14:F2}"`. |
| [169](AccMashEtapa4.cs#L169) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [170](AccMashEtapa4.cs#L170) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [174](AccMashEtapa4.cs#L174) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [176](AccMashEtapa4.cs#L176) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [177](AccMashEtapa4.cs#L177) | Imprime `"------------------------------------------------------------------------"`. |
| [178](AccMashEtapa4.cs#L178) | Imprime `$"Total de unidades: {totalUnidades}"`. |
| [179](AccMashEtapa4.cs#L179) | Imprime `$"Subtotal: RD$ {subtotal:F2}"`. |
| [180](AccMashEtapa4.cs#L180) | Imprime `$"ITBIS (18%): RD$ {itbis:F2}"`. |
| [181](AccMashEtapa4.cs#L181) | Imprime `"------------------------------------------------------------------------"`. |
| [182](AccMashEtapa4.cs#L182) | Imprime `$"TOTAL GENERAL: RD$ {totalGeneral:F2}"`. |
| [183](AccMashEtapa4.cs#L183) | Imprime `"========================================================================"`. |
| [184](AccMashEtapa4.cs#L184) | Imprime `"Gracias por comprar en Accesorios Mashiaj."`. |

<a id="accmashetapa4-l187"></a>

| Línea | Qué hace |
|---:|---|
| [187](AccMashEtapa4.cs#L187) | Define `guardarRecibo` con los parámetros `int[] cantidades, string nombreCliente, string telefonoCliente`. El cuerpo se ejecuta al invocarla. |
| [190](AccMashEtapa4.cs#L190) | Guarda `Abrir_w("recibo.txt")` en `archivo`. |
| [192](AccMashEtapa4.cs#L192) | Toma esta rama si `archivo == null` se cumple. |
| [194](AccMashEtapa4.cs#L194) | Imprime `"Error al abrir el archivo recibo.txt"`. |
| [195](AccMashEtapa4.cs#L195) | Termina aquí la función. |
| [197](AccMashEtapa4.cs#L197) | Guarda `0` en `subtotal`. |
| [198](AccMashEtapa4.cs#L198) | Guarda `0` en `itbis`. |
| [199](AccMashEtapa4.cs#L199) | Guarda `0` en `totalGeneral`. |
| [200](AccMashEtapa4.cs#L200) | Guarda `0` en `importe`. |
| [201](AccMashEtapa4.cs#L201) | Guarda `0` en `totalUnidades`. |
| [203](AccMashEtapa4.cs#L203) | Guarda `\n")` en `archivo!.Write("\n\n==============================================================`. |
| [204](AccMashEtapa4.cs#L204) | Ejecuta `archivo!.Write("                       ACCESORIOS MASHIAJ\n")` con los valores disponibles en este punto. |
| [205](AccMashEtapa4.cs#L205) | Ejecuta `archivo!.Write("                         FACTURA DE COMPRA\n")` con los valores disponibles en este punto. |
| [206](AccMashEtapa4.cs#L206) | Guarda `\n")` en `archivo!.Write("==============================================================`. |
| [208](AccMashEtapa4.cs#L208) | Ejecuta `archivo!.Write($"Nombre del cliente: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [209](AccMashEtapa4.cs#L209) | Ejecuta `archivo!.Write($"Numero de telefono: {telefonoCliente}\n")` con los valores disponibles en este punto. |
| [210](AccMashEtapa4.cs#L210) | Ejecuta `archivo!.Write("\n")` con los valores disponibles en este punto. |
| [211](AccMashEtapa4.cs#L211) | Ejecuta `archivo!.Write($"{"Perfume",-36}{"Cantidad",10}{"Precio",12}{"Importe",14}\n")` con los valores disponibles en este punto. |
| [212](AccMashEtapa4.cs#L212) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [214](AccMashEtapa4.cs#L214) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 5; i++`. |
| [217](AccMashEtapa4.cs#L217) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [219](AccMashEtapa4.cs#L219) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [220](AccMashEtapa4.cs#L220) | Ejecuta `archivo!.Write($"{obtenerPerfume(i + 1),-36}{cantidades[i],10}{obtenerPrecio(i + 1),12:F2}{importe,14:F2}\n")` con los valores disponibles en este punto. |
| [221](AccMashEtapa4.cs#L221) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [222](AccMashEtapa4.cs#L222) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [226](AccMashEtapa4.cs#L226) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [228](AccMashEtapa4.cs#L228) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [229](AccMashEtapa4.cs#L229) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [230](AccMashEtapa4.cs#L230) | Ejecuta `archivo!.Write($"Total de unidades: {totalUnidades}\n")` con los valores disponibles en este punto. |
| [231](AccMashEtapa4.cs#L231) | Ejecuta `archivo!.Write($"Subtotal: RD$ {subtotal:F2}\n")` con los valores disponibles en este punto. |
| [232](AccMashEtapa4.cs#L232) | Ejecuta `archivo!.Write($"ITBIS (18%): RD$ {itbis:F2}\n")` con los valores disponibles en este punto. |
| [233](AccMashEtapa4.cs#L233) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [234](AccMashEtapa4.cs#L234) | Ejecuta `archivo!.Write($"TOTAL GENERAL: RD$ {totalGeneral:F2}\n")` con los valores disponibles en este punto. |
| [235](AccMashEtapa4.cs#L235) | Guarda `\n")` en `archivo!.Write("==============================================================`. |
| [236](AccMashEtapa4.cs#L236) | Ejecuta `archivo!.Write("Gracias por comprar en Accesorios Mashiaj.\n")` con los valores disponibles en este punto. |
| [238](AccMashEtapa4.cs#L238) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [239](AccMashEtapa4.cs#L239) | Imprime `"\nFactura guardada en recibo.txt"`. |

<a id="accmashetapa4-l242"></a>

| Línea | Qué hace |
|---:|---|
| [242](AccMashEtapa4.cs#L242) | Define `guardarCliente` con los parámetros `string nombreCliente, string telefonoCliente`. El cuerpo se ejecuta al invocarla. |
| [245](AccMashEtapa4.cs#L245) | Guarda `Abrir_w("cliente.txt")` en `archivo`. |
| [247](AccMashEtapa4.cs#L247) | Toma esta rama si `archivo == null` se cumple. |
| [249](AccMashEtapa4.cs#L249) | Imprime `"Error al abrir el archivo cliente.txt"`. |
| [250](AccMashEtapa4.cs#L250) | Termina aquí la función. |
| [253](AccMashEtapa4.cs#L253) | Ejecuta `archivo!.Write("DATOS DEL CLIENTE\n")` con los valores disponibles en este punto. |
| [254](AccMashEtapa4.cs#L254) | Ejecuta `archivo!.Write($"Nombre: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [255](AccMashEtapa4.cs#L255) | Ejecuta `archivo!.Write($"Telefono: {telefonoCliente}\n")` con los valores disponibles en este punto. |
| [257](AccMashEtapa4.cs#L257) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [258](AccMashEtapa4.cs#L258) | Imprime `"\nDatos del cliente guardados en cliente.txt"`. |

Líneas [261–270](AccMashEtapa4.cs#L261): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="accmashetapa4-l271"></a>

| Línea | Qué hace |
|---:|---|
| [271](AccMashEtapa4.cs#L271) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

<a id="accmashetapa4-l272"></a>

| Línea | Qué hace |
|---:|---|
| [272](AccMashEtapa4.cs#L272) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [274](AccMashEtapa4.cs#L274) | Intenta la operación que puede fallar. |
| [275](AccMashEtapa4.cs#L275) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [AccMashEtapa5.cs](AccMashEtapa5.cs)

Sigue validarUsuario, cargarMenu, mostrarNegocio, mostrarMenu, obtenerPerfume en el programa y observa la salida «Seleccione una opcion (0».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Versiones/AccMashEtapa5.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 1 2 0 ↵ Ana Ruiz ↵ 000`.

<a id="accmashetapa5-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](AccMashEtapa5.cs#L2) | Habilita los tipos de `System`. |
| [3](AccMashEtapa5.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](AccMashEtapa5.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](AccMashEtapa5.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](AccMashEtapa5.cs#L8) | Guarda `20` en `MAX_PRODUCTOS`. |
| [9](AccMashEtapa5.cs#L9) | Guarda `Enumerable.Repeat("", MAX_PRODUCTOS).ToArray()` en `nombresPerfumes`. |
| [10](AccMashEtapa5.cs#L10) | Guarda `new double[MAX_PRODUCTOS]` en `preciosPerfumes`. |
| [11](AccMashEtapa5.cs#L11) | Guarda `0` en `totalProductos`. |

<a id="accmashetapa5-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](AccMashEtapa5.cs#L13) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](AccMashEtapa5.cs#L15) | Fija el punto como separador decimal en la lectura y la impresión. |
| [16](AccMashEtapa5.cs#L16) | Guarda `0` en `opcion`. |
| [17](AccMashEtapa5.cs#L17) | Guarda `0` en `cantidad`. |
| [19](AccMashEtapa5.cs#L19) | Guarda `""` en `nombreCliente`. |
| [20](AccMashEtapa5.cs#L20) | Guarda `""` en `telefonoCliente`. |
| [22](AccMashEtapa5.cs#L22) | Guarda `new int[MAX_PRODUCTOS]` en `cantidades`. |
| [24](AccMashEtapa5.cs#L24) | Toma esta rama si `!(validarUsuario())` se cumple. |
| [26](AccMashEtapa5.cs#L26) | Termina aquí la función y devuelve `0`. |
| [29](AccMashEtapa5.cs#L29) | Toma esta rama si `!(cargarMenu())` se cumple. |
| [31](AccMashEtapa5.cs#L31) | Termina aquí la función y devuelve `0`. |
| [33](AccMashEtapa5.cs#L33) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [34](AccMashEtapa5.cs#L34) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [36](AccMashEtapa5.cs#L36) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [37](AccMashEtapa5.cs#L37) | Muestra sin cambiar de línea `$"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [38](AccMashEtapa5.cs#L38) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [40](AccMashEtapa5.cs#L40) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > totalProductos)` se cumple. |
| [42](AccMashEtapa5.cs#L42) | Muestra sin cambiar de línea `$"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [43](AccMashEtapa5.cs#L43) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [45](AccMashEtapa5.cs#L45) | Toma esta rama si `opcion != 0` se cumple. |
| [47](AccMashEtapa5.cs#L47) | Imprime `$"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [48](AccMashEtapa5.cs#L48) | Imprime `$"Precio: RD$ {obtenerPrecio(opcion):F2}"`. |
| [49](AccMashEtapa5.cs#L49) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [50](AccMashEtapa5.cs#L50) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [52](AccMashEtapa5.cs#L52) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [54](AccMashEtapa5.cs#L54) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [55](AccMashEtapa5.cs#L55) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [58](AccMashEtapa5.cs#L58) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [59](AccMashEtapa5.cs#L59) | Imprime `"\nProducto agregado a su pedido."`. |
| [60](AccMashEtapa5.cs#L60) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [63](AccMashEtapa5.cs#L63) | Repite el bloque mientras `opcion != 0` se cumple. |
| [65](AccMashEtapa5.cs#L65) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [66](AccMashEtapa5.cs#L66) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [67](AccMashEtapa5.cs#L67) | Lee una línea completa para `nombreCliente`. |
| [68](AccMashEtapa5.cs#L68) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [69](AccMashEtapa5.cs#L69) | Lee una línea completa para `telefonoCliente`. |
| [71](AccMashEtapa5.cs#L71) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [73](AccMashEtapa5.cs#L73) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [75](AccMashEtapa5.cs#L75) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [76](AccMashEtapa5.cs#L76) | Termina aquí la función y devuelve `0`. |

<a id="accmashetapa5-l79"></a>

| Línea | Qué hace |
|---:|---|
| [79](AccMashEtapa5.cs#L79) | Define `validarUsuario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [81](AccMashEtapa5.cs#L81) | Guarda `""` en `Usuario`. |
| [82](AccMashEtapa5.cs#L82) | Guarda `""` en `Clave`. |
| [83](AccMashEtapa5.cs#L83) | Guarda `""` en `usuarioGuardado`. |
| [84](AccMashEtapa5.cs#L84) | Guarda `""` en `claveGuardada`. |
| [85](AccMashEtapa5.cs#L85) | Muestra sin cambiar de línea `"\nIntroduzca su Usuario: "`. |
| [86](AccMashEtapa5.cs#L86) | Lee una línea completa para `Usuario`. |
| [87](AccMashEtapa5.cs#L87) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [88](AccMashEtapa5.cs#L88) | Lee una línea completa para `Clave`. |
| [90](AccMashEtapa5.cs#L90) | Guarda `Abrir_r("usuarios.txt")` en `archivo`. |
| [91](AccMashEtapa5.cs#L91) | Toma esta rama si `archivo == null` se cumple. |
| [93](AccMashEtapa5.cs#L93) | Imprime `"Error al abrir el archivo usuarios.txt"`. |
| [94](AccMashEtapa5.cs#L94) | Termina aquí la función y devuelve `false`. |
| [97](AccMashEtapa5.cs#L97) | Repite el bloque mientras `true` se cumple. |
| [99](AccMashEtapa5.cs#L99) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [100](AccMashEtapa5.cs#L100) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [102](AccMashEtapa5.cs#L102) | Guarda `lineaLeida1` en `usuarioGuardado`. |
| [104](AccMashEtapa5.cs#L104) | Toma esta rama si `lineaLeida1 == null` se cumple. |
| [106](AccMashEtapa5.cs#L106) | Sale del ciclo o de la alternativa actual. |
| [109](AccMashEtapa5.cs#L109) | Toma esta rama si `usuarioGuardado != ""` se cumple. |
| [111](AccMashEtapa5.cs#L111) | Guarda `archivo?.ReadLine()` en `lineaLeida2`. |
| [112](AccMashEtapa5.cs#L112) | Toma esta rama si `lineaLeida2 != null` se cumple. |
| [114](AccMashEtapa5.cs#L114) | Guarda `lineaLeida2` en `claveGuardada`. |
| [116](AccMashEtapa5.cs#L116) | Toma esta rama si `lineaLeida2 == null` se cumple. |
| [118](AccMashEtapa5.cs#L118) | Sale del ciclo o de la alternativa actual. |
| [121](AccMashEtapa5.cs#L121) | Toma esta rama si `(Usuario == usuarioGuardado) && (Clave == claveGuardada)` se cumple. |
| [123](AccMashEtapa5.cs#L123) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [124](AccMashEtapa5.cs#L124) | Imprime `"\nAcceso exitoso."`. |
| [125](AccMashEtapa5.cs#L125) | Termina aquí la función y devuelve `true`. |
| [129](AccMashEtapa5.cs#L129) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [130](AccMashEtapa5.cs#L130) | Imprime `"\nUsuario o clave incorrectos. Acceso denegado."`. |
| [131](AccMashEtapa5.cs#L131) | Termina aquí la función y devuelve `false`. |

<a id="accmashetapa5-l134"></a>

| Línea | Qué hace |
|---:|---|
| [134](AccMashEtapa5.cs#L134) | Define `cargarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [136](AccMashEtapa5.cs#L136) | Guarda `Abrir_r("menu.txt")` en `archivo`. |
| [137](AccMashEtapa5.cs#L137) | Toma esta rama si `archivo == null` se cumple. |
| [139](AccMashEtapa5.cs#L139) | Imprime `"Error al abrir el archivo menu.txt"`. |
| [140](AccMashEtapa5.cs#L140) | Termina aquí la función y devuelve `false`. |
| [143](AccMashEtapa5.cs#L143) | Repite el bloque mientras `true` se cumple. |
| [145](AccMashEtapa5.cs#L145) | Guarda `totalProductos < MAX_PRODUCTOS` en `condicion4`. |
| [146](AccMashEtapa5.cs#L146) | Toma esta rama si `condicion4` se cumple. |
| [148](AccMashEtapa5.cs#L148) | Guarda `archivo?.ReadLine()` en `lineaLeida3`. |
| [149](AccMashEtapa5.cs#L149) | Toma esta rama si `lineaLeida3 != null` se cumple. |
| [151](AccMashEtapa5.cs#L151) | Guarda `lineaLeida3` en `nombresPerfumes[totalProductos]`. |
| [153](AccMashEtapa5.cs#L153) | Guarda `lineaLeida3 != null` en `condicion4`. |
| [155](AccMashEtapa5.cs#L155) | Toma esta rama si `!(condicion4)` se cumple. |
| [157](AccMashEtapa5.cs#L157) | Sale del ciclo o de la alternativa actual. |
| [160](AccMashEtapa5.cs#L160) | Toma esta rama si `nombresPerfumes[totalProductos] == ""` se cumple. |
| [162](AccMashEtapa5.cs#L162) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [165](AccMashEtapa5.cs#L165) | Guarda `true` en `datoValido5`. |
| [166](AccMashEtapa5.cs#L166) | Intenta la operación que puede fallar. |
| [168](AccMashEtapa5.cs#L168) | Guarda `double.Parse(PalabraArchivo(archivo))` en `preciosPerfumes[totalProductos]`. |
| [170](AccMashEtapa5.cs#L170) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [172](AccMashEtapa5.cs#L172) | Guarda `false` en `datoValido5`. |
| [174](AccMashEtapa5.cs#L174) | Toma esta rama si `(!(datoValido5)) \|\| (preciosPerfumes[totalProductos] <= 0)` se cumple. |
| [176](AccMashEtapa5.cs#L176) | Imprime `"Error en los datos del archivo menu.txt"`. |
| [177](AccMashEtapa5.cs#L177) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [178](AccMashEtapa5.cs#L178) | Termina aquí la función y devuelve `false`. |
| [180](AccMashEtapa5.cs#L180) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [181](AccMashEtapa5.cs#L181) | Incrementa `totalProductos` en una unidad. |
| [183](AccMashEtapa5.cs#L183) | Toma esta rama si `totalProductos == MAX_PRODUCTOS` se cumple. |
| [185](AccMashEtapa5.cs#L185) | Guarda `""` en `extra`. |
| [186](AccMashEtapa5.cs#L186) | Guarda `archivo?.ReadLine()` en `lineaLeida6`. |
| [187](AccMashEtapa5.cs#L187) | Toma esta rama si `lineaLeida6 != null` se cumple. |
| [189](AccMashEtapa5.cs#L189) | Guarda `lineaLeida6` en `extra`. |
| [191](AccMashEtapa5.cs#L191) | Toma esta rama si `lineaLeida6 != null` se cumple. |
| [193](AccMashEtapa5.cs#L193) | Imprime `$"Error: menu.txt permite un maximo de {MAX_PRODUCTOS} productos."`. |
| [194](AccMashEtapa5.cs#L194) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [195](AccMashEtapa5.cs#L195) | Termina aquí la función y devuelve `false`. |
| [198](AccMashEtapa5.cs#L198) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [199](AccMashEtapa5.cs#L199) | Toma esta rama si `totalProductos == 0` se cumple. |
| [201](AccMashEtapa5.cs#L201) | Imprime `"El archivo menu.txt no contiene productos."`. |
| [202](AccMashEtapa5.cs#L202) | Termina aquí la función y devuelve `false`. |
| [204](AccMashEtapa5.cs#L204) | Termina aquí la función y devuelve `true`. |

Líneas [207–214](AccMashEtapa5.cs#L207): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [215–228](AccMashEtapa5.cs#L215): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [229–237](AccMashEtapa5.cs#L229): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [238–246](AccMashEtapa5.cs#L238): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [247–253](AccMashEtapa5.cs#L247): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l298).

<a id="accmashetapa5-l254"></a>

| Línea | Qué hace |
|---:|---|
| [254](AccMashEtapa5.cs#L254) | Define `mostrarFactura` con los parámetros `int[] cantidades, string nombreCliente, string telefonoCliente`. El cuerpo se ejecuta al invocarla. |
| [256](AccMashEtapa5.cs#L256) | Guarda `0` en `subtotal`. |
| [257](AccMashEtapa5.cs#L257) | Guarda `0` en `itbis`. |
| [258](AccMashEtapa5.cs#L258) | Guarda `0` en `totalGeneral`. |
| [259](AccMashEtapa5.cs#L259) | Guarda `0` en `importe`. |
| [260](AccMashEtapa5.cs#L260) | Guarda `0` en `totalUnidades`. |
| [261](AccMashEtapa5.cs#L261) | Imprime `"\n\n========================================================================"`. |
| [262](AccMashEtapa5.cs#L262) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [263](AccMashEtapa5.cs#L263) | Imprime `"                         FACTURA DE COMPRA"`. |
| [264](AccMashEtapa5.cs#L264) | Imprime `"========================================================================"`. |
| [266](AccMashEtapa5.cs#L266) | Imprime `$"Nombre del cliente: {nombreCliente}"`. |
| [267](AccMashEtapa5.cs#L267) | Imprime `$"Numero de telefono: {telefonoCliente}"`. |
| [268](AccMashEtapa5.cs#L268) | Termina la línea de salida. |
| [269](AccMashEtapa5.cs#L269) | Imprime `$"{"Perfume",-36}{"Cantidad",10}{"Precio",12}{"Importe",14}"`. |
| [270](AccMashEtapa5.cs#L270) | Imprime `"------------------------------------------------------------------------"`. |
| [272](AccMashEtapa5.cs#L272) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [275](AccMashEtapa5.cs#L275) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [277](AccMashEtapa5.cs#L277) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [278](AccMashEtapa5.cs#L278) | Imprime `$"{obtenerPerfume(i + 1),-36}{cantidades[i],10}{obtenerPrecio(i + 1),12:F2}{importe,14:F2}"`. |
| [279](AccMashEtapa5.cs#L279) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [280](AccMashEtapa5.cs#L280) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [284](AccMashEtapa5.cs#L284) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [286](AccMashEtapa5.cs#L286) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [287](AccMashEtapa5.cs#L287) | Imprime `"------------------------------------------------------------------------"`. |
| [288](AccMashEtapa5.cs#L288) | Imprime `$"Total de unidades: {totalUnidades}"`. |
| [289](AccMashEtapa5.cs#L289) | Imprime `$"Subtotal: RD$ {subtotal:F2}"`. |
| [290](AccMashEtapa5.cs#L290) | Imprime `$"ITBIS (18%): RD$ {itbis:F2}"`. |
| [291](AccMashEtapa5.cs#L291) | Imprime `"------------------------------------------------------------------------"`. |
| [292](AccMashEtapa5.cs#L292) | Imprime `$"TOTAL GENERAL: RD$ {totalGeneral:F2}"`. |
| [293](AccMashEtapa5.cs#L293) | Imprime `"========================================================================"`. |
| [294](AccMashEtapa5.cs#L294) | Imprime `"Gracias por comprar en Accesorios Mashiaj."`. |

<a id="accmashetapa5-l297"></a>

| Línea | Qué hace |
|---:|---|
| [297](AccMashEtapa5.cs#L297) | Define `guardarRecibo` con los parámetros `int[] cantidades, string nombreCliente, string telefonoCliente`. El cuerpo se ejecuta al invocarla. |
| [300](AccMashEtapa5.cs#L300) | Guarda `Abrir_w("recibo.txt")` en `archivo`. |
| [302](AccMashEtapa5.cs#L302) | Toma esta rama si `archivo == null` se cumple. |
| [304](AccMashEtapa5.cs#L304) | Imprime `"Error al abrir el archivo recibo.txt"`. |
| [305](AccMashEtapa5.cs#L305) | Termina aquí la función. |
| [307](AccMashEtapa5.cs#L307) | Guarda `0` en `subtotal`. |
| [308](AccMashEtapa5.cs#L308) | Guarda `0` en `itbis`. |
| [309](AccMashEtapa5.cs#L309) | Guarda `0` en `totalGeneral`. |
| [310](AccMashEtapa5.cs#L310) | Guarda `0` en `importe`. |
| [311](AccMashEtapa5.cs#L311) | Guarda `0` en `totalUnidades`. |
| [313](AccMashEtapa5.cs#L313) | Guarda `\n")` en `archivo!.Write("\n\n==============================================================`. |
| [314](AccMashEtapa5.cs#L314) | Ejecuta `archivo!.Write("                       ACCESORIOS MASHIAJ\n")` con los valores disponibles en este punto. |
| [315](AccMashEtapa5.cs#L315) | Ejecuta `archivo!.Write("                         FACTURA DE COMPRA\n")` con los valores disponibles en este punto. |
| [316](AccMashEtapa5.cs#L316) | Guarda `\n")` en `archivo!.Write("==============================================================`. |
| [318](AccMashEtapa5.cs#L318) | Ejecuta `archivo!.Write($"Nombre del cliente: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [319](AccMashEtapa5.cs#L319) | Ejecuta `archivo!.Write($"Numero de telefono: {telefonoCliente}\n")` con los valores disponibles en este punto. |
| [320](AccMashEtapa5.cs#L320) | Ejecuta `archivo!.Write("\n")` con los valores disponibles en este punto. |
| [321](AccMashEtapa5.cs#L321) | Ejecuta `archivo!.Write($"{"Perfume",-36}{"Cantidad",10}{"Precio",12}{"Importe",14}\n")` con los valores disponibles en este punto. |
| [322](AccMashEtapa5.cs#L322) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [324](AccMashEtapa5.cs#L324) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [327](AccMashEtapa5.cs#L327) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [329](AccMashEtapa5.cs#L329) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [330](AccMashEtapa5.cs#L330) | Ejecuta `archivo!.Write($"{obtenerPerfume(i + 1),-36}{cantidades[i],10}{obtenerPrecio(i + 1),12:F2}{importe,14:F2}\n")` con los valores disponibles en este punto. |
| [331](AccMashEtapa5.cs#L331) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [332](AccMashEtapa5.cs#L332) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [336](AccMashEtapa5.cs#L336) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [338](AccMashEtapa5.cs#L338) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [339](AccMashEtapa5.cs#L339) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [340](AccMashEtapa5.cs#L340) | Ejecuta `archivo!.Write($"Total de unidades: {totalUnidades}\n")` con los valores disponibles en este punto. |
| [341](AccMashEtapa5.cs#L341) | Ejecuta `archivo!.Write($"Subtotal: RD$ {subtotal:F2}\n")` con los valores disponibles en este punto. |
| [342](AccMashEtapa5.cs#L342) | Ejecuta `archivo!.Write($"ITBIS (18%): RD$ {itbis:F2}\n")` con los valores disponibles en este punto. |
| [343](AccMashEtapa5.cs#L343) | Ejecuta `archivo!.Write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [344](AccMashEtapa5.cs#L344) | Ejecuta `archivo!.Write($"TOTAL GENERAL: RD$ {totalGeneral:F2}\n")` con los valores disponibles en este punto. |
| [345](AccMashEtapa5.cs#L345) | Guarda `\n")` en `archivo!.Write("==============================================================`. |
| [346](AccMashEtapa5.cs#L346) | Ejecuta `archivo!.Write("Gracias por comprar en Accesorios Mashiaj.\n")` con los valores disponibles en este punto. |
| [348](AccMashEtapa5.cs#L348) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [349](AccMashEtapa5.cs#L349) | Imprime `"\nFactura guardada en recibo.txt"`. |

Líneas [352–370](AccMashEtapa5.cs#L352): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l512).

Líneas [371–380](AccMashEtapa5.cs#L371): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="accmashetapa5-l381"></a>

| Línea | Qué hace |
|---:|---|
| [381](AccMashEtapa5.cs#L381) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [382–391](AccMashEtapa5.cs#L382): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l542).

<a id="accmashetapa5-l392"></a>

| Línea | Qué hace |
|---:|---|
| [392](AccMashEtapa5.cs#L392) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [394](AccMashEtapa5.cs#L394) | Intenta la operación que puede fallar. |
| [395](AccMashEtapa5.cs#L395) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="accmashetapa5-l397"></a>

| Línea | Qué hace |
|---:|---|
| [397](AccMashEtapa5.cs#L397) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [399](AccMashEtapa5.cs#L399) | Intenta la operación que puede fallar. |
| [400](AccMashEtapa5.cs#L400) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="accmashetapa5-l402"></a>

| Línea | Qué hace |
|---:|---|
| [402](AccMashEtapa5.cs#L402) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [404](AccMashEtapa5.cs#L404) | Intenta la operación que puede fallar. |
| [405](AccMashEtapa5.cs#L405) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
