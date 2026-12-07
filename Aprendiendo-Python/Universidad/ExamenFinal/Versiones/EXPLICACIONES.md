# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [AccMashEtapa1.py](AccMashEtapa1.py)

Sigue mostrarNegocio, mostrarMenu, entregarPedido en el programa y observa la salida «Seleccione una opcion (1-5)».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Versiones/AccMashEtapa1.cpp).

**Prueba:** comparación con C++. Entrada: `2`.

<a id="accmashetapa1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](AccMashEtapa1.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="accmashetapa1-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](AccMashEtapa1.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](AccMashEtapa1.py#L5) | Guarda `0` en `opcion`. |
| [6](AccMashEtapa1.py#L6) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [7](AccMashEtapa1.py#L7) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [8](AccMashEtapa1.py#L8) | Muestra sin cambiar de línea `"\nSeleccione una opcion (1-5): "`. |
| [9](AccMashEtapa1.py#L9) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [10](AccMashEtapa1.py#L10) | Ejecuta `entregarPedido(opcion)` con los valores disponibles en este punto. |
| [11](AccMashEtapa1.py#L11) | Termina aquí la función y devuelve `0`. |

<a id="accmashetapa1-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](AccMashEtapa1.py#L13) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](AccMashEtapa1.py#L14) | Imprime `"==============================================================="`. |
| [15](AccMashEtapa1.py#L15) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [16](AccMashEtapa1.py#L16) | Imprime `"                     Tu perfumeria preferida"`. |
| [17](AccMashEtapa1.py#L17) | Imprime `"==============================================================="`. |

<a id="accmashetapa1-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](AccMashEtapa1.py#L19) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [20](AccMashEtapa1.py#L20) | Imprime `"\n                      MENU DE PERFUMES\n"`. |
| [21](AccMashEtapa1.py#L21) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [22](AccMashEtapa1.py#L22) | Imprime `f"\| {"Opcion":<6} \| {"Perfume":<40} \| {"Precio RD$":>10} \|"`. |
| [23](AccMashEtapa1.py#L23) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [24](AccMashEtapa1.py#L24) | Imprime `f"\| {"1":<6} \| {"One Million 3.4 oz":<40} \| {5000.00:>10.2f} \|"`. |
| [25](AccMashEtapa1.py#L25) | Imprime `f"\| {"2":<6} \| {"Armani Acqua di Gio 3.4 oz":<40} \| {7500.00:>10.2f} \|"`. |
| [26](AccMashEtapa1.py#L26) | Imprime `f"\| {"3":<6} \| {"Dolce Gabbana Light Blue 4.2 oz":<40} \| {4200.00:>10.2f} \|"`. |
| [27](AccMashEtapa1.py#L27) | Imprime `f"\| {"4":<6} \| {"Nautica Voyage 3.4 oz":<40} \| {2500.00:>10.2f} \|"`. |
| [28](AccMashEtapa1.py#L28) | Imprime `f"\| {"5":<6} \| {"Valentino Born in Roma 3.4 oz":<40} \| {6500.00:>10.2f} \|"`. |
| [29](AccMashEtapa1.py#L29) | Imprime `"+--------+------------------------------------------+------------+"`. |

<a id="accmashetapa1-l31"></a>

| Línea | Qué hace |
|---:|---|
| [31](AccMashEtapa1.py#L31) | Define `entregarPedido` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [32](AccMashEtapa1.py#L32) | Toma esta rama si `opcion == 1` se cumple. |
| [33](AccMashEtapa1.py#L33) | Imprime `"\nAqui esta su pedido: One Million 3.4 oz"`. |
| [34](AccMashEtapa1.py#L34) | Toma esta rama si `opcion == 2` se cumple. |
| [35](AccMashEtapa1.py#L35) | Imprime `"\nAqui esta su pedido: Armani Acqua di Gio 3.4 oz"`. |
| [36](AccMashEtapa1.py#L36) | Toma esta rama si `opcion == 3` se cumple. |
| [37](AccMashEtapa1.py#L37) | Imprime `"\nAqui esta su pedido: Dolce Gabbana Light Blue 4.2 oz"`. |
| [38](AccMashEtapa1.py#L38) | Toma esta rama si `opcion == 4` se cumple. |
| [39](AccMashEtapa1.py#L39) | Imprime `"\nAqui esta su pedido: Nautica Voyage 3.4 oz"`. |
| [40](AccMashEtapa1.py#L40) | Toma esta rama si `opcion == 5` se cumple. |
| [41](AccMashEtapa1.py#L41) | Imprime `"\nAqui esta su pedido: Valentino Born in Roma 3.4 oz"`. |
| [42](AccMashEtapa1.py#L42) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [43](AccMashEtapa1.py#L43) | Imprime `"\nOpcion invalida. Seleccione del 1 al 5."`. |

<a id="accmashetapa1-l45"></a>

| Línea | Qué hace |
|---:|---|
| [45](AccMashEtapa1.py#L45) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [46](AccMashEtapa1.py#L46) | Termina aquí la función y devuelve `next(palabras)`. |
| [48](AccMashEtapa1.py#L48) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="accmashetapa1-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](AccMashEtapa1.py#L50) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [51](AccMashEtapa1.py#L51) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [AccMashEtapa2.py](AccMashEtapa2.py)

Sigue mostrarNegocio, mostrarMenu, obtenerPerfume, obtenerPrecio, calcularITBIS en el programa y observa la salida «Seleccione una opcion (0-5)».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Versiones/AccMashEtapa2.cpp).

**Prueba:** comparación con C++. Entrada: `1 2 0 ↵ Ana Ruiz ↵ 000`.

<a id="accmashetapa2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](AccMashEtapa2.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="accmashetapa2-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](AccMashEtapa2.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](AccMashEtapa2.py#L5) | Guarda `0` en `opcion`. |
| [6](AccMashEtapa2.py#L6) | Guarda `0` en `cantidad`. |
| [8](AccMashEtapa2.py#L8) | Guarda `[0, 0, 0, 0, 0]` en `cantidades`. |
| [9](AccMashEtapa2.py#L9) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [10](AccMashEtapa2.py#L10) | Repite el bloque mientras `True` se cumple. |
| [11](AccMashEtapa2.py#L11) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [12](AccMashEtapa2.py#L12) | Muestra sin cambiar de línea `"\nSeleccione una opcion (0-5): "`. |
| [13](AccMashEtapa2.py#L13) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [15](AccMashEtapa2.py#L15) | Repite el bloque mientras `opcion < 0) or (opcion > 5` se cumple. |
| [16](AccMashEtapa2.py#L16) | Muestra sin cambiar de línea `"Opcion invalida. Seleccione del 0 al 5: "`. |
| [17](AccMashEtapa2.py#L17) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [18](AccMashEtapa2.py#L18) | Toma esta rama si `opcion != 0` se cumple. |
| [19](AccMashEtapa2.py#L19) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [20](AccMashEtapa2.py#L20) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [21](AccMashEtapa2.py#L21) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [22](AccMashEtapa2.py#L22) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [24](AccMashEtapa2.py#L24) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [25](AccMashEtapa2.py#L25) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [26](AccMashEtapa2.py#L26) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [28](AccMashEtapa2.py#L28) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [29](AccMashEtapa2.py#L29) | Imprime `"\nProducto agregado a su pedido."`. |
| [30](AccMashEtapa2.py#L30) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [31](AccMashEtapa2.py#L31) | Toma esta rama si `opcion == 0` se cumple. |
| [32](AccMashEtapa2.py#L32) | Sale del ciclo o de la alternativa actual. |
| [34](AccMashEtapa2.py#L34) | Ejecuta `mostrarFactura(cantidades)` con los valores disponibles en este punto. |
| [35](AccMashEtapa2.py#L35) | Termina aquí la función y devuelve `0`. |

<a id="accmashetapa2-l37"></a>

| Línea | Qué hace |
|---:|---|
| [37](AccMashEtapa2.py#L37) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [38](AccMashEtapa2.py#L38) | Imprime `"==============================================================="`. |
| [39](AccMashEtapa2.py#L39) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [40](AccMashEtapa2.py#L40) | Imprime `"                     Tu perfumeria preferida"`. |
| [41](AccMashEtapa2.py#L41) | Imprime `"==============================================================="`. |

<a id="accmashetapa2-l43"></a>

| Línea | Qué hace |
|---:|---|
| [43](AccMashEtapa2.py#L43) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [44](AccMashEtapa2.py#L44) | Imprime `"\n                      MENU DE PERFUMES\n"`. |
| [45](AccMashEtapa2.py#L45) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [46](AccMashEtapa2.py#L46) | Imprime `f"\| {"Opcion":<6} \| {"Perfume":<40} \| {"Precio RD$":>10} \|"`. |
| [47](AccMashEtapa2.py#L47) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [48](AccMashEtapa2.py#L48) | Recorre `i in range(1, 5 + 1)`; el límite final de `range` queda fuera del recorrido. |
| [49](AccMashEtapa2.py#L49) | Imprime `f"\| {i:<6} \| {obtenerPerfume(i):<40} \| {obtenerPrecio(i):>10.2f} \|"`. |
| [50](AccMashEtapa2.py#L50) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [51](AccMashEtapa2.py#L51) | Imprime `"0. Finalizar compra"`. |

<a id="accmashetapa2-l53"></a>

| Línea | Qué hace |
|---:|---|
| [53](AccMashEtapa2.py#L53) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [54](AccMashEtapa2.py#L54) | Toma esta rama si `opcion == 1` se cumple. |
| [55](AccMashEtapa2.py#L55) | Termina aquí la función y devuelve `"One Million 3.4 oz"`. |
| [56](AccMashEtapa2.py#L56) | Toma esta rama si `opcion == 2` se cumple. |
| [57](AccMashEtapa2.py#L57) | Termina aquí la función y devuelve `"Armani Acqua di Gio 3.4 oz"`. |
| [58](AccMashEtapa2.py#L58) | Toma esta rama si `opcion == 3` se cumple. |
| [59](AccMashEtapa2.py#L59) | Termina aquí la función y devuelve `"Dolce Gabbana Light Blue 4.2 oz"`. |
| [60](AccMashEtapa2.py#L60) | Toma esta rama si `opcion == 4` se cumple. |
| [61](AccMashEtapa2.py#L61) | Termina aquí la función y devuelve `"Nautica Voyage 3.4 oz"`. |
| [62](AccMashEtapa2.py#L62) | Toma esta rama si `opcion == 5` se cumple. |
| [63](AccMashEtapa2.py#L63) | Termina aquí la función y devuelve `"Valentino Born in Roma 3.4 oz"`. |
| [64](AccMashEtapa2.py#L64) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [65](AccMashEtapa2.py#L65) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="accmashetapa2-l67"></a>

| Línea | Qué hace |
|---:|---|
| [67](AccMashEtapa2.py#L67) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [68](AccMashEtapa2.py#L68) | Toma esta rama si `opcion == 1` se cumple. |
| [69](AccMashEtapa2.py#L69) | Termina aquí la función y devuelve `5000.00`. |
| [70](AccMashEtapa2.py#L70) | Toma esta rama si `opcion == 2` se cumple. |
| [71](AccMashEtapa2.py#L71) | Termina aquí la función y devuelve `7500.00`. |
| [72](AccMashEtapa2.py#L72) | Toma esta rama si `opcion == 3` se cumple. |
| [73](AccMashEtapa2.py#L73) | Termina aquí la función y devuelve `4200.00`. |
| [74](AccMashEtapa2.py#L74) | Toma esta rama si `opcion == 4` se cumple. |
| [75](AccMashEtapa2.py#L75) | Termina aquí la función y devuelve `2500.00`. |
| [76](AccMashEtapa2.py#L76) | Toma esta rama si `opcion == 5` se cumple. |
| [77](AccMashEtapa2.py#L77) | Termina aquí la función y devuelve `6500.00`. |
| [78](AccMashEtapa2.py#L78) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [79](AccMashEtapa2.py#L79) | Termina aquí la función y devuelve `0`. |

<a id="accmashetapa2-l81"></a>

| Línea | Qué hace |
|---:|---|
| [81](AccMashEtapa2.py#L81) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [82](AccMashEtapa2.py#L82) | Guarda `0.0` en `itbis`. |
| [83](AccMashEtapa2.py#L83) | Guarda `subtotal * 0.18` en `itbis`. |
| [84](AccMashEtapa2.py#L84) | Termina aquí la función y devuelve `itbis`. |

<a id="accmashetapa2-l86"></a>

| Línea | Qué hace |
|---:|---|
| [86](AccMashEtapa2.py#L86) | Define `mostrarFactura` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [87](AccMashEtapa2.py#L87) | Guarda `0` en `subtotal`. |
| [88](AccMashEtapa2.py#L88) | Guarda `0.0` en `itbis`. |
| [89](AccMashEtapa2.py#L89) | Guarda `0.0` en `totalGeneral`. |
| [90](AccMashEtapa2.py#L90) | Guarda `0.0` en `importe`. |
| [91](AccMashEtapa2.py#L91) | Guarda `0` en `totalUnidades`. |
| [92](AccMashEtapa2.py#L92) | Imprime `"\n\n==============================================================="`. |
| [93](AccMashEtapa2.py#L93) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [94](AccMashEtapa2.py#L94) | Imprime `"                         FACTURA DE COMPRA"`. |
| [95](AccMashEtapa2.py#L95) | Imprime `"==============================================================="`. |
| [96](AccMashEtapa2.py#L96) | Imprime `f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}"`. |
| [97](AccMashEtapa2.py#L97) | Imprime `"------------------------------------------------------------------------"`. |
| [99](AccMashEtapa2.py#L99) | Recorre `i in range(0, 5)`; el límite final de `range` queda fuera del recorrido. |
| [101](AccMashEtapa2.py#L101) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [102](AccMashEtapa2.py#L102) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [103](AccMashEtapa2.py#L103) | Imprime `f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}"`. |
| [104](AccMashEtapa2.py#L104) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [105](AccMashEtapa2.py#L105) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [107](AccMashEtapa2.py#L107) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [109](AccMashEtapa2.py#L109) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [110](AccMashEtapa2.py#L110) | Imprime `"------------------------------------------------------------------------"`. |
| [111](AccMashEtapa2.py#L111) | Imprime `f"Total de unidades: {totalUnidades}"`. |
| [112](AccMashEtapa2.py#L112) | Imprime `f"Subtotal: RD$ {subtotal:.2f}"`. |
| [113](AccMashEtapa2.py#L113) | Imprime `f"ITBIS (18%): RD$ {itbis:.2f}"`. |
| [114](AccMashEtapa2.py#L114) | Imprime `"------------------------------------------------------------------------"`. |
| [115](AccMashEtapa2.py#L115) | Imprime `f"TOTAL GENERAL: RD$ {totalGeneral:.2f}"`. |
| [116](AccMashEtapa2.py#L116) | Imprime `"==============================================================="`. |
| [117](AccMashEtapa2.py#L117) | Imprime `"Gracias por comprar en Accesorios Mashiaj."`. |

<a id="accmashetapa2-l119"></a>

| Línea | Qué hace |
|---:|---|
| [119](AccMashEtapa2.py#L119) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [120](AccMashEtapa2.py#L120) | Termina aquí la función y devuelve `next(palabras)`. |
| [122](AccMashEtapa2.py#L122) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="accmashetapa2-l124"></a>

| Línea | Qué hace |
|---:|---|
| [124](AccMashEtapa2.py#L124) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [125](AccMashEtapa2.py#L125) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [AccMashEtapa3.py](AccMashEtapa3.py)

Sigue mostrarNegocio, mostrarMenu, obtenerPerfume, obtenerPrecio, calcularITBIS en el programa y observa la salida «Seleccione una opcion (0-5)».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Versiones/AccMashEtapa3.cpp).

**Prueba:** comparación con C++. Entrada: `1 2 0 ↵ Ana Ruiz ↵ 000`.

<a id="accmashetapa3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](AccMashEtapa3.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="accmashetapa3-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](AccMashEtapa3.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](AccMashEtapa3.py#L5) | Guarda `0` en `opcion`. |
| [6](AccMashEtapa3.py#L6) | Guarda `0` en `cantidad`. |
| [8](AccMashEtapa3.py#L8) | Guarda `[0, 0, 0, 0, 0]` en `cantidades`. |
| [9](AccMashEtapa3.py#L9) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [10](AccMashEtapa3.py#L10) | Repite el bloque mientras `True` se cumple. |
| [11](AccMashEtapa3.py#L11) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [12](AccMashEtapa3.py#L12) | Muestra sin cambiar de línea `"\nSeleccione una opcion (0-5): "`. |
| [13](AccMashEtapa3.py#L13) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [15](AccMashEtapa3.py#L15) | Repite el bloque mientras `opcion < 0) or (opcion > 5` se cumple. |
| [16](AccMashEtapa3.py#L16) | Muestra sin cambiar de línea `"Opcion invalida. Seleccione del 0 al 5: "`. |
| [17](AccMashEtapa3.py#L17) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [18](AccMashEtapa3.py#L18) | Toma esta rama si `opcion != 0` se cumple. |
| [19](AccMashEtapa3.py#L19) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [20](AccMashEtapa3.py#L20) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [21](AccMashEtapa3.py#L21) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [22](AccMashEtapa3.py#L22) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [24](AccMashEtapa3.py#L24) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [25](AccMashEtapa3.py#L25) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [26](AccMashEtapa3.py#L26) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [28](AccMashEtapa3.py#L28) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [29](AccMashEtapa3.py#L29) | Imprime `"\nProducto agregado a su pedido."`. |
| [30](AccMashEtapa3.py#L30) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [31](AccMashEtapa3.py#L31) | Toma esta rama si `opcion == 0` se cumple. |
| [32](AccMashEtapa3.py#L32) | Sale del ciclo o de la alternativa actual. |
| [34](AccMashEtapa3.py#L34) | Ejecuta `mostrarFactura(cantidades)` con los valores disponibles en este punto. |
| [36](AccMashEtapa3.py#L36) | Ejecuta `guardarRecibo(cantidades)` con los valores disponibles en este punto. |
| [37](AccMashEtapa3.py#L37) | Termina aquí la función y devuelve `0`. |

<a id="accmashetapa3-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](AccMashEtapa3.py#L39) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [40](AccMashEtapa3.py#L40) | Imprime `"==============================================================="`. |
| [41](AccMashEtapa3.py#L41) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [42](AccMashEtapa3.py#L42) | Imprime `"                     Tu perfumeria preferida"`. |
| [43](AccMashEtapa3.py#L43) | Imprime `"==============================================================="`. |

Líneas [45–54](AccMashEtapa3.py#L45): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa2.py, desde la línea 43](AccMashEtapa2.py#L43); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa2-l43).

Líneas [55–68](AccMashEtapa3.py#L55): `def obtenerPerfume(opcion):`. Las instrucciones se repiten en [AccMashEtapa2.py, desde la línea 53](AccMashEtapa2.py#L53); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa2-l53).

Líneas [69–82](AccMashEtapa3.py#L69): `def obtenerPrecio(opcion):`. Las instrucciones se repiten en [AccMashEtapa2.py, desde la línea 67](AccMashEtapa2.py#L67); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa2-l67).

<a id="accmashetapa3-l83"></a>

| Línea | Qué hace |
|---:|---|
| [83](AccMashEtapa3.py#L83) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [84](AccMashEtapa3.py#L84) | Guarda `0.0` en `itbis`. |
| [85](AccMashEtapa3.py#L85) | Guarda `subtotal * 0.18` en `itbis`. |
| [86](AccMashEtapa3.py#L86) | Termina aquí la función y devuelve `itbis`. |

Líneas [88–120](AccMashEtapa3.py#L88): `def mostrarFactura(cantidades):`. Las instrucciones se repiten en [AccMashEtapa2.py, desde la línea 86](AccMashEtapa2.py#L86); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa2-l86).

<a id="accmashetapa3-l121"></a>

| Línea | Qué hace |
|---:|---|
| [121](AccMashEtapa3.py#L121) | Define `guardarRecibo` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [123](AccMashEtapa3.py#L123) | Guarda `abrir_w("recibo.txt")` en `archivo`. |
| [125](AccMashEtapa3.py#L125) | Toma esta rama si `archivo is None` se cumple. |
| [126](AccMashEtapa3.py#L126) | Imprime `"Error al abrir el archivo recibo.txt"`. |
| [127](AccMashEtapa3.py#L127) | Termina aquí la función. |
| [128](AccMashEtapa3.py#L128) | Guarda `0` en `subtotal`. |
| [129](AccMashEtapa3.py#L129) | Guarda `0.0` en `itbis`. |
| [130](AccMashEtapa3.py#L130) | Guarda `0.0` en `totalGeneral`. |
| [131](AccMashEtapa3.py#L131) | Guarda `0.0` en `importe`. |
| [132](AccMashEtapa3.py#L132) | Guarda `0` en `totalUnidades`. |
| [134](AccMashEtapa3.py#L134) | Guarda `\n")` en `archivo.write("\n\n==============================================================`. |
| [135](AccMashEtapa3.py#L135) | Ejecuta `archivo.write("                       ACCESORIOS MASHIAJ\n")` con los valores disponibles en este punto. |
| [136](AccMashEtapa3.py#L136) | Ejecuta `archivo.write("                         FACTURA DE COMPRA\n")` con los valores disponibles en este punto. |
| [137](AccMashEtapa3.py#L137) | Guarda `\n")` en `archivo.write("==============================================================`. |
| [138](AccMashEtapa3.py#L138) | Ejecuta `archivo.write(f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}\n")` con los valores disponibles en este punto. |
| [139](AccMashEtapa3.py#L139) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [141](AccMashEtapa3.py#L141) | Recorre `i in range(0, 5)`; el límite final de `range` queda fuera del recorrido. |
| [143](AccMashEtapa3.py#L143) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [144](AccMashEtapa3.py#L144) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [145](AccMashEtapa3.py#L145) | Ejecuta `archivo.write(f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}\n")` con los valores disponibles en este punto. |
| [146](AccMashEtapa3.py#L146) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [147](AccMashEtapa3.py#L147) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [149](AccMashEtapa3.py#L149) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [151](AccMashEtapa3.py#L151) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [152](AccMashEtapa3.py#L152) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [153](AccMashEtapa3.py#L153) | Ejecuta `archivo.write(f"Total de unidades: {totalUnidades}\n")` con los valores disponibles en este punto. |
| [154](AccMashEtapa3.py#L154) | Ejecuta `archivo.write(f"Subtotal: RD$ {subtotal:.2f}\n")` con los valores disponibles en este punto. |
| [155](AccMashEtapa3.py#L155) | Ejecuta `archivo.write(f"ITBIS (18%): RD$ {itbis:.2f}\n")` con los valores disponibles en este punto. |
| [156](AccMashEtapa3.py#L156) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [157](AccMashEtapa3.py#L157) | Ejecuta `archivo.write(f"TOTAL GENERAL: RD$ {totalGeneral:.2f}\n")` con los valores disponibles en este punto. |
| [158](AccMashEtapa3.py#L158) | Guarda `\n")` en `archivo.write("==============================================================`. |
| [159](AccMashEtapa3.py#L159) | Ejecuta `archivo.write("Gracias por comprar en Accesorios Mashiaj.\n")` con los valores disponibles en este punto. |
| [161](AccMashEtapa3.py#L161) | Toma esta rama si `archivo is not None` se cumple. |
| [162](AccMashEtapa3.py#L162) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [163](AccMashEtapa3.py#L163) | Imprime `"\nFactura guardada en recibo.txt"`. |

<a id="accmashetapa3-l165"></a>

| Línea | Qué hace |
|---:|---|
| [165](AccMashEtapa3.py#L165) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [166](AccMashEtapa3.py#L166) | Termina aquí la función y devuelve `next(palabras)`. |
| [168](AccMashEtapa3.py#L168) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="accmashetapa3-l170"></a>

| Línea | Qué hace |
|---:|---|
| [170](AccMashEtapa3.py#L170) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [171](AccMashEtapa3.py#L171) | Intenta la operación que puede fallar. |
| [172](AccMashEtapa3.py#L172) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [173](AccMashEtapa3.py#L173) | Define qué ocurre en la ruta `except OSError`. |
| [174](AccMashEtapa3.py#L174) | Termina aquí la función y devuelve `None`. |

<a id="accmashetapa3-l176"></a>

| Línea | Qué hace |
|---:|---|
| [176](AccMashEtapa3.py#L176) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [177](AccMashEtapa3.py#L177) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [AccMashEtapa4.py](AccMashEtapa4.py)

Sigue mostrarNegocio, mostrarMenu, obtenerPerfume, obtenerPrecio, calcularITBIS en el programa y observa la salida «Seleccione una opcion (0-5)».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Versiones/AccMashEtapa4.cpp).

**Prueba:** comparación con C++. Entrada: `1 2 0 ↵ Ana Ruiz ↵ 000`.

<a id="accmashetapa4-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](AccMashEtapa4.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="accmashetapa4-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](AccMashEtapa4.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](AccMashEtapa4.py#L5) | Guarda `0` en `opcion`. |
| [6](AccMashEtapa4.py#L6) | Guarda `0` en `cantidad`. |
| [8](AccMashEtapa4.py#L8) | Guarda `""` en `nombreCliente`. |
| [9](AccMashEtapa4.py#L9) | Guarda `""` en `telefonoCliente`. |
| [11](AccMashEtapa4.py#L11) | Guarda `[0, 0, 0, 0, 0]` en `cantidades`. |
| [12](AccMashEtapa4.py#L12) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [13](AccMashEtapa4.py#L13) | Repite el bloque mientras `True` se cumple. |
| [14](AccMashEtapa4.py#L14) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [15](AccMashEtapa4.py#L15) | Muestra sin cambiar de línea `"\nSeleccione una opcion (0-5): "`. |
| [16](AccMashEtapa4.py#L16) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [18](AccMashEtapa4.py#L18) | Repite el bloque mientras `opcion < 0) or (opcion > 5` se cumple. |
| [19](AccMashEtapa4.py#L19) | Muestra sin cambiar de línea `"Opcion invalida. Seleccione del 0 al 5: "`. |
| [20](AccMashEtapa4.py#L20) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [21](AccMashEtapa4.py#L21) | Toma esta rama si `opcion != 0` se cumple. |
| [22](AccMashEtapa4.py#L22) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [23](AccMashEtapa4.py#L23) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [24](AccMashEtapa4.py#L24) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [25](AccMashEtapa4.py#L25) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [27](AccMashEtapa4.py#L27) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [28](AccMashEtapa4.py#L28) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [29](AccMashEtapa4.py#L29) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [31](AccMashEtapa4.py#L31) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [32](AccMashEtapa4.py#L32) | Imprime `"\nProducto agregado a su pedido."`. |
| [33](AccMashEtapa4.py#L33) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [34](AccMashEtapa4.py#L34) | Toma esta rama si `opcion == 0` se cumple. |
| [35](AccMashEtapa4.py#L35) | Sale del ciclo o de la alternativa actual. |
| [37](AccMashEtapa4.py#L37) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [38](AccMashEtapa4.py#L38) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [39](AccMashEtapa4.py#L39) | Lee una línea completa para `nombreCliente`. |
| [40](AccMashEtapa4.py#L40) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [41](AccMashEtapa4.py#L41) | Lee una línea completa para `telefonoCliente`. |
| [43](AccMashEtapa4.py#L43) | Ejecuta `mostrarFactura(cantidades)` con los valores disponibles en este punto. |
| [45](AccMashEtapa4.py#L45) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [47](AccMashEtapa4.py#L47) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [48](AccMashEtapa4.py#L48) | Termina aquí la función y devuelve `0`. |

<a id="accmashetapa4-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](AccMashEtapa4.py#L50) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [51](AccMashEtapa4.py#L51) | Imprime `"==============================================================="`. |
| [52](AccMashEtapa4.py#L52) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [53](AccMashEtapa4.py#L53) | Imprime `"                     Tu perfumeria preferida"`. |
| [54](AccMashEtapa4.py#L54) | Imprime `"==============================================================="`. |

Líneas [56–65](AccMashEtapa4.py#L56): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa2.py, desde la línea 43](AccMashEtapa2.py#L43); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa2-l43).

Líneas [66–79](AccMashEtapa4.py#L66): `def obtenerPerfume(opcion):`. Las instrucciones se repiten en [AccMashEtapa2.py, desde la línea 53](AccMashEtapa2.py#L53); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa2-l53).

Líneas [80–93](AccMashEtapa4.py#L80): `def obtenerPrecio(opcion):`. Las instrucciones se repiten en [AccMashEtapa2.py, desde la línea 67](AccMashEtapa2.py#L67); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa2-l67).

<a id="accmashetapa4-l94"></a>

| Línea | Qué hace |
|---:|---|
| [94](AccMashEtapa4.py#L94) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [95](AccMashEtapa4.py#L95) | Guarda `0.0` en `itbis`. |
| [96](AccMashEtapa4.py#L96) | Guarda `subtotal * 0.18` en `itbis`. |
| [97](AccMashEtapa4.py#L97) | Termina aquí la función y devuelve `itbis`. |

<a id="accmashetapa4-l99"></a>

| Línea | Qué hace |
|---:|---|
| [99](AccMashEtapa4.py#L99) | Define `mostrarFactura` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [100](AccMashEtapa4.py#L100) | Guarda `0` en `subtotal`. |
| [101](AccMashEtapa4.py#L101) | Guarda `0.0` en `itbis`. |
| [102](AccMashEtapa4.py#L102) | Guarda `0.0` en `totalGeneral`. |
| [103](AccMashEtapa4.py#L103) | Guarda `0.0` en `importe`. |
| [104](AccMashEtapa4.py#L104) | Guarda `0` en `totalUnidades`. |
| [105](AccMashEtapa4.py#L105) | Imprime `"\n\n========================================================================"`. |
| [106](AccMashEtapa4.py#L106) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [107](AccMashEtapa4.py#L107) | Imprime `"                         FACTURA DE COMPRA"`. |
| [108](AccMashEtapa4.py#L108) | Imprime `"========================================================================"`. |
| [109](AccMashEtapa4.py#L109) | Imprime `f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}"`. |
| [110](AccMashEtapa4.py#L110) | Imprime `"------------------------------------------------------------------------"`. |
| [112](AccMashEtapa4.py#L112) | Recorre `i in range(0, 5)`; el límite final de `range` queda fuera del recorrido. |
| [114](AccMashEtapa4.py#L114) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [115](AccMashEtapa4.py#L115) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [116](AccMashEtapa4.py#L116) | Imprime `f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}"`. |
| [117](AccMashEtapa4.py#L117) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [118](AccMashEtapa4.py#L118) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [120](AccMashEtapa4.py#L120) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [122](AccMashEtapa4.py#L122) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [123](AccMashEtapa4.py#L123) | Imprime `"------------------------------------------------------------------------"`. |
| [124](AccMashEtapa4.py#L124) | Imprime `f"Total de unidades: {totalUnidades}"`. |
| [125](AccMashEtapa4.py#L125) | Imprime `f"Subtotal: RD$ {subtotal:.2f}"`. |
| [126](AccMashEtapa4.py#L126) | Imprime `f"ITBIS (18%): RD$ {itbis:.2f}"`. |
| [127](AccMashEtapa4.py#L127) | Imprime `"------------------------------------------------------------------------"`. |
| [128](AccMashEtapa4.py#L128) | Imprime `f"TOTAL GENERAL: RD$ {totalGeneral:.2f}"`. |
| [129](AccMashEtapa4.py#L129) | Imprime `"========================================================================"`. |
| [130](AccMashEtapa4.py#L130) | Imprime `"Gracias por comprar en Accesorios Mashiaj."`. |

<a id="accmashetapa4-l132"></a>

| Línea | Qué hace |
|---:|---|
| [132](AccMashEtapa4.py#L132) | Define `guardarRecibo` con los parámetros `cantidades, nombreCliente, telefonoCliente`. El cuerpo se ejecuta al invocarla. |
| [134](AccMashEtapa4.py#L134) | Guarda `abrir_w("recibo.txt")` en `archivo`. |
| [136](AccMashEtapa4.py#L136) | Toma esta rama si `archivo is None` se cumple. |
| [137](AccMashEtapa4.py#L137) | Imprime `"Error al abrir el archivo recibo.txt"`. |
| [138](AccMashEtapa4.py#L138) | Termina aquí la función. |
| [139](AccMashEtapa4.py#L139) | Guarda `0` en `subtotal`. |
| [140](AccMashEtapa4.py#L140) | Guarda `0.0` en `itbis`. |
| [141](AccMashEtapa4.py#L141) | Guarda `0.0` en `totalGeneral`. |
| [142](AccMashEtapa4.py#L142) | Guarda `0.0` en `importe`. |
| [143](AccMashEtapa4.py#L143) | Guarda `0` en `totalUnidades`. |
| [145](AccMashEtapa4.py#L145) | Guarda `\n")` en `archivo.write("\n\n==============================================================`. |
| [146](AccMashEtapa4.py#L146) | Ejecuta `archivo.write("                       ACCESORIOS MASHIAJ\n")` con los valores disponibles en este punto. |
| [147](AccMashEtapa4.py#L147) | Ejecuta `archivo.write("                         FACTURA DE COMPRA\n")` con los valores disponibles en este punto. |
| [148](AccMashEtapa4.py#L148) | Guarda `\n")` en `archivo.write("==============================================================`. |
| [150](AccMashEtapa4.py#L150) | Ejecuta `archivo.write(f"Nombre del cliente: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [151](AccMashEtapa4.py#L151) | Ejecuta `archivo.write(f"Numero de telefono: {telefonoCliente}\n")` con los valores disponibles en este punto. |
| [152](AccMashEtapa4.py#L152) | Ejecuta `archivo.write("\n")` con los valores disponibles en este punto. |
| [153](AccMashEtapa4.py#L153) | Ejecuta `archivo.write(f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}\n")` con los valores disponibles en este punto. |
| [154](AccMashEtapa4.py#L154) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [156](AccMashEtapa4.py#L156) | Recorre `i in range(0, 5)`; el límite final de `range` queda fuera del recorrido. |
| [158](AccMashEtapa4.py#L158) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [159](AccMashEtapa4.py#L159) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [160](AccMashEtapa4.py#L160) | Ejecuta `archivo.write(f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}\n")` con los valores disponibles en este punto. |
| [161](AccMashEtapa4.py#L161) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [162](AccMashEtapa4.py#L162) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [164](AccMashEtapa4.py#L164) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [166](AccMashEtapa4.py#L166) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [167](AccMashEtapa4.py#L167) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [168](AccMashEtapa4.py#L168) | Ejecuta `archivo.write(f"Total de unidades: {totalUnidades}\n")` con los valores disponibles en este punto. |
| [169](AccMashEtapa4.py#L169) | Ejecuta `archivo.write(f"Subtotal: RD$ {subtotal:.2f}\n")` con los valores disponibles en este punto. |
| [170](AccMashEtapa4.py#L170) | Ejecuta `archivo.write(f"ITBIS (18%): RD$ {itbis:.2f}\n")` con los valores disponibles en este punto. |
| [171](AccMashEtapa4.py#L171) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [172](AccMashEtapa4.py#L172) | Ejecuta `archivo.write(f"TOTAL GENERAL: RD$ {totalGeneral:.2f}\n")` con los valores disponibles en este punto. |
| [173](AccMashEtapa4.py#L173) | Guarda `\n")` en `archivo.write("==============================================================`. |
| [174](AccMashEtapa4.py#L174) | Ejecuta `archivo.write("Gracias por comprar en Accesorios Mashiaj.\n")` con los valores disponibles en este punto. |
| [176](AccMashEtapa4.py#L176) | Toma esta rama si `archivo is not None` se cumple. |
| [177](AccMashEtapa4.py#L177) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [178](AccMashEtapa4.py#L178) | Imprime `"\nFactura guardada en recibo.txt"`. |

<a id="accmashetapa4-l180"></a>

| Línea | Qué hace |
|---:|---|
| [180](AccMashEtapa4.py#L180) | Define `guardarCliente` con los parámetros `nombreCliente, telefonoCliente`. El cuerpo se ejecuta al invocarla. |
| [182](AccMashEtapa4.py#L182) | Guarda `abrir_w("cliente.txt")` en `archivo`. |
| [184](AccMashEtapa4.py#L184) | Toma esta rama si `archivo is None` se cumple. |
| [185](AccMashEtapa4.py#L185) | Imprime `"Error al abrir el archivo cliente.txt"`. |
| [186](AccMashEtapa4.py#L186) | Termina aquí la función. |
| [188](AccMashEtapa4.py#L188) | Ejecuta `archivo.write("DATOS DEL CLIENTE\n")` con los valores disponibles en este punto. |
| [189](AccMashEtapa4.py#L189) | Ejecuta `archivo.write(f"Nombre: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [190](AccMashEtapa4.py#L190) | Ejecuta `archivo.write(f"Telefono: {telefonoCliente}\n")` con los valores disponibles en este punto. |
| [192](AccMashEtapa4.py#L192) | Toma esta rama si `archivo is not None` se cumple. |
| [193](AccMashEtapa4.py#L193) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [194](AccMashEtapa4.py#L194) | Imprime `"\nDatos del cliente guardados en cliente.txt"`. |
| [197](AccMashEtapa4.py#L197) | Guarda `""` en `pendiente`. |

Líneas [199–205](AccMashEtapa4.py#L199): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [206–213](AccMashEtapa4.py#L206): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [214–223](AccMashEtapa4.py#L214): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l414).

<a id="accmashetapa4-l224"></a>

| Línea | Qué hace |
|---:|---|
| [224](AccMashEtapa4.py#L224) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [225](AccMashEtapa4.py#L225) | Guarda `leer_caracter()` en `inicial`. |
| [226](AccMashEtapa4.py#L226) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [227](AccMashEtapa4.py#L227) | Termina aquí la función y devuelve `""`. |
| [228](AccMashEtapa4.py#L228) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="accmashetapa4-l230"></a>

| Línea | Qué hace |
|---:|---|
| [230](AccMashEtapa4.py#L230) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [231](AccMashEtapa4.py#L231) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="accmashetapa4-l233"></a>

| Línea | Qué hace |
|---:|---|
| [233](AccMashEtapa4.py#L233) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [234](AccMashEtapa4.py#L234) | Intenta la operación que puede fallar. |
| [235](AccMashEtapa4.py#L235) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [236](AccMashEtapa4.py#L236) | Define qué ocurre en la ruta `except OSError`. |
| [237](AccMashEtapa4.py#L237) | Termina aquí la función y devuelve `None`. |

<a id="accmashetapa4-l239"></a>

| Línea | Qué hace |
|---:|---|
| [239](AccMashEtapa4.py#L239) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [240](AccMashEtapa4.py#L240) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [AccMashEtapa5.py](AccMashEtapa5.py)

Sigue validarUsuario, cargarMenu, mostrarNegocio, mostrarMenu, obtenerPerfume en el programa y observa la salida «Seleccione una opcion (0».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Versiones/AccMashEtapa5.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 1 2 0 ↵ Ana Ruiz ↵ 000`.

<a id="accmashetapa5-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](AccMashEtapa5.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [4](AccMashEtapa5.py#L4) | Guarda `20` en `MAX_PRODUCTOS`. |
| [5](AccMashEtapa5.py#L5) | Guarda `[""] * MAX_PRODUCTOS` en `nombresPerfumes`. |
| [6](AccMashEtapa5.py#L6) | Guarda `[0.0] * MAX_PRODUCTOS` en `preciosPerfumes`. |
| [7](AccMashEtapa5.py#L7) | Guarda `0` en `totalProductos`. |

<a id="accmashetapa5-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](AccMashEtapa5.py#L9) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](AccMashEtapa5.py#L10) | Guarda `0` en `opcion`. |
| [11](AccMashEtapa5.py#L11) | Guarda `0` en `cantidad`. |
| [13](AccMashEtapa5.py#L13) | Guarda `""` en `nombreCliente`. |
| [14](AccMashEtapa5.py#L14) | Guarda `""` en `telefonoCliente`. |
| [16](AccMashEtapa5.py#L16) | Guarda `[0] * MAX_PRODUCTOS` en `cantidades`. |
| [18](AccMashEtapa5.py#L18) | Toma esta rama si `not validarUsuario()` se cumple. |
| [19](AccMashEtapa5.py#L19) | Termina aquí la función y devuelve `0`. |
| [21](AccMashEtapa5.py#L21) | Toma esta rama si `not cargarMenu()` se cumple. |
| [22](AccMashEtapa5.py#L22) | Termina aquí la función y devuelve `0`. |
| [23](AccMashEtapa5.py#L23) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [24](AccMashEtapa5.py#L24) | Repite el bloque mientras `True` se cumple. |
| [25](AccMashEtapa5.py#L25) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [26](AccMashEtapa5.py#L26) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{totalProductos}): "`. |
| [27](AccMashEtapa5.py#L27) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [29](AccMashEtapa5.py#L29) | Repite el bloque mientras `opcion < 0) or (opcion > totalProductos` se cumple. |
| [30](AccMashEtapa5.py#L30) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {totalProductos}: "`. |
| [31](AccMashEtapa5.py#L31) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [32](AccMashEtapa5.py#L32) | Toma esta rama si `opcion != 0` se cumple. |
| [33](AccMashEtapa5.py#L33) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [34](AccMashEtapa5.py#L34) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [35](AccMashEtapa5.py#L35) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [36](AccMashEtapa5.py#L36) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [38](AccMashEtapa5.py#L38) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [39](AccMashEtapa5.py#L39) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [40](AccMashEtapa5.py#L40) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [42](AccMashEtapa5.py#L42) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [43](AccMashEtapa5.py#L43) | Imprime `"\nProducto agregado a su pedido."`. |
| [44](AccMashEtapa5.py#L44) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [45](AccMashEtapa5.py#L45) | Toma esta rama si `opcion == 0` se cumple. |
| [46](AccMashEtapa5.py#L46) | Sale del ciclo o de la alternativa actual. |
| [48](AccMashEtapa5.py#L48) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [49](AccMashEtapa5.py#L49) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [50](AccMashEtapa5.py#L50) | Lee una línea completa para `nombreCliente`. |
| [51](AccMashEtapa5.py#L51) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [52](AccMashEtapa5.py#L52) | Lee una línea completa para `telefonoCliente`. |
| [54](AccMashEtapa5.py#L54) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [56](AccMashEtapa5.py#L56) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [58](AccMashEtapa5.py#L58) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [59](AccMashEtapa5.py#L59) | Termina aquí la función y devuelve `0`. |

<a id="accmashetapa5-l61"></a>

| Línea | Qué hace |
|---:|---|
| [61](AccMashEtapa5.py#L61) | Define `validarUsuario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [62](AccMashEtapa5.py#L62) | Guarda `""` en `Usuario`. |
| [63](AccMashEtapa5.py#L63) | Guarda `""` en `Clave`. |
| [64](AccMashEtapa5.py#L64) | Guarda `""` en `usuarioGuardado`. |
| [65](AccMashEtapa5.py#L65) | Guarda `""` en `claveGuardada`. |
| [66](AccMashEtapa5.py#L66) | Muestra sin cambiar de línea `"\nIntroduzca su Usuario: "`. |
| [67](AccMashEtapa5.py#L67) | Lee una línea completa para `Usuario`. |
| [68](AccMashEtapa5.py#L68) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [69](AccMashEtapa5.py#L69) | Lee una línea completa para `Clave`. |
| [71](AccMashEtapa5.py#L71) | Guarda `abrir_r("usuarios.txt")` en `archivo`. |
| [72](AccMashEtapa5.py#L72) | Toma esta rama si `archivo is None` se cumple. |
| [73](AccMashEtapa5.py#L73) | Imprime `"Error al abrir el archivo usuarios.txt"`. |
| [74](AccMashEtapa5.py#L74) | Termina aquí la función y devuelve `False`. |
| [76](AccMashEtapa5.py#L76) | Repite el bloque mientras `True` se cumple. |
| [77](AccMashEtapa5.py#L77) | Lee una línea completa para `lineaLeida1`. |
| [78](AccMashEtapa5.py#L78) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [79](AccMashEtapa5.py#L79) | Guarda `lineaLeida1` en `usuarioGuardado`. |
| [80](AccMashEtapa5.py#L80) | Toma esta rama si `lineaLeida1 is None` se cumple. |
| [81](AccMashEtapa5.py#L81) | Sale del ciclo o de la alternativa actual. |
| [83](AccMashEtapa5.py#L83) | Toma esta rama si `usuarioGuardado != ""` se cumple. |
| [84](AccMashEtapa5.py#L84) | Lee una línea completa para `lineaLeida2`. |
| [85](AccMashEtapa5.py#L85) | Toma esta rama si `lineaLeida2 is not None` se cumple. |
| [86](AccMashEtapa5.py#L86) | Guarda `lineaLeida2` en `claveGuardada`. |
| [87](AccMashEtapa5.py#L87) | Toma esta rama si `lineaLeida2 is None` se cumple. |
| [88](AccMashEtapa5.py#L88) | Sale del ciclo o de la alternativa actual. |
| [90](AccMashEtapa5.py#L90) | Toma esta rama si `Usuario == usuarioGuardado) and (Clave == claveGuardada` se cumple. |
| [91](AccMashEtapa5.py#L91) | Toma esta rama si `archivo is not None` se cumple. |
| [92](AccMashEtapa5.py#L92) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [93](AccMashEtapa5.py#L93) | Imprime `"\nAcceso exitoso."`. |
| [94](AccMashEtapa5.py#L94) | Termina aquí la función y devuelve `True`. |
| [95](AccMashEtapa5.py#L95) | Toma esta rama si `archivo is not None` se cumple. |
| [96](AccMashEtapa5.py#L96) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [97](AccMashEtapa5.py#L97) | Imprime `"\nUsuario o clave incorrectos. Acceso denegado."`. |
| [98](AccMashEtapa5.py#L98) | Termina aquí la función y devuelve `False`. |

<a id="accmashetapa5-l100"></a>

| Línea | Qué hace |
|---:|---|
| [100](AccMashEtapa5.py#L100) | Define `cargarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [101](AccMashEtapa5.py#L101) | Las asignaciones actualizan `totalProductos` del módulo y no crean otra variable local. |
| [102](AccMashEtapa5.py#L102) | Guarda `abrir_r("menu.txt")` en `archivo`. |
| [103](AccMashEtapa5.py#L103) | Toma esta rama si `archivo is None` se cumple. |
| [104](AccMashEtapa5.py#L104) | Imprime `"Error al abrir el archivo menu.txt"`. |
| [105](AccMashEtapa5.py#L105) | Termina aquí la función y devuelve `False`. |
| [107](AccMashEtapa5.py#L107) | Repite el bloque mientras `True` se cumple. |
| [108](AccMashEtapa5.py#L108) | Guarda `totalProductos < MAX_PRODUCTOS` en `condicion4`. |
| [109](AccMashEtapa5.py#L109) | Toma esta rama si `condicion4` se cumple. |
| [110](AccMashEtapa5.py#L110) | Lee una línea completa para `lineaLeida3`. |
| [111](AccMashEtapa5.py#L111) | Toma esta rama si `lineaLeida3 is not None` se cumple. |
| [112](AccMashEtapa5.py#L112) | Guarda `lineaLeida3` en `nombresPerfumes[totalProductos]`. |
| [113](AccMashEtapa5.py#L113) | Guarda `lineaLeida3 is not None` en `condicion4`. |
| [114](AccMashEtapa5.py#L114) | Toma esta rama si `not condicion4` se cumple. |
| [115](AccMashEtapa5.py#L115) | Sale del ciclo o de la alternativa actual. |
| [117](AccMashEtapa5.py#L117) | Toma esta rama si `nombresPerfumes[totalProductos] == ""` se cumple. |
| [118](AccMashEtapa5.py#L118) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [120](AccMashEtapa5.py#L120) | Guarda `True` en `datoValido5`. |
| [121](AccMashEtapa5.py#L121) | Intenta la operación que puede fallar. |
| [122](AccMashEtapa5.py#L122) | Guarda `float(palabra_archivo(archivo))` en `preciosPerfumes[totalProductos]`. |
| [123](AccMashEtapa5.py#L123) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [124](AccMashEtapa5.py#L124) | Guarda `False` en `datoValido5`. |
| [125](AccMashEtapa5.py#L125) | Toma esta rama si `not (datoValido5)) or (preciosPerfumes[totalProductos] <= 0` se cumple. |
| [126](AccMashEtapa5.py#L126) | Imprime `"Error en los datos del archivo menu.txt"`. |
| [127](AccMashEtapa5.py#L127) | Toma esta rama si `archivo is not None` se cumple. |
| [128](AccMashEtapa5.py#L128) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [129](AccMashEtapa5.py#L129) | Termina aquí la función y devuelve `False`. |
| [130](AccMashEtapa5.py#L130) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [131](AccMashEtapa5.py#L131) | Añade al valor anterior de `totalProductos` la expresión `1`. |
| [132](AccMashEtapa5.py#L132) | Toma esta rama si `totalProductos == MAX_PRODUCTOS` se cumple. |
| [133](AccMashEtapa5.py#L133) | Guarda `""` en `extra`. |
| [134](AccMashEtapa5.py#L134) | Lee una línea completa para `lineaLeida6`. |
| [135](AccMashEtapa5.py#L135) | Toma esta rama si `lineaLeida6 is not None` se cumple. |
| [136](AccMashEtapa5.py#L136) | Guarda `lineaLeida6` en `extra`. |
| [137](AccMashEtapa5.py#L137) | Toma esta rama si `lineaLeida6 is not None` se cumple. |
| [138](AccMashEtapa5.py#L138) | Imprime `f"Error: menu.txt permite un maximo de {MAX_PRODUCTOS} productos."`. |
| [139](AccMashEtapa5.py#L139) | Toma esta rama si `archivo is not None` se cumple. |
| [140](AccMashEtapa5.py#L140) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [141](AccMashEtapa5.py#L141) | Termina aquí la función y devuelve `False`. |
| [142](AccMashEtapa5.py#L142) | Toma esta rama si `archivo is not None` se cumple. |
| [143](AccMashEtapa5.py#L143) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [144](AccMashEtapa5.py#L144) | Toma esta rama si `totalProductos == 0` se cumple. |
| [145](AccMashEtapa5.py#L145) | Imprime `"El archivo menu.txt no contiene productos."`. |
| [146](AccMashEtapa5.py#L146) | Termina aquí la función y devuelve `False`. |
| [147](AccMashEtapa5.py#L147) | Termina aquí la función y devuelve `True`. |

<a id="accmashetapa5-l149"></a>

| Línea | Qué hace |
|---:|---|
| [149](AccMashEtapa5.py#L149) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [150](AccMashEtapa5.py#L150) | Imprime `"==============================================================="`. |
| [151](AccMashEtapa5.py#L151) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [152](AccMashEtapa5.py#L152) | Imprime `"                     Tu perfumeria preferida"`. |
| [153](AccMashEtapa5.py#L153) | Imprime `"==============================================================="`. |

Líneas [155–164](AccMashEtapa5.py#L155): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l192).

<a id="accmashetapa5-l165"></a>

| Línea | Qué hace |
|---:|---|
| [165](AccMashEtapa5.py#L165) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [166](AccMashEtapa5.py#L166) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [167](AccMashEtapa5.py#L167) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [168](AccMashEtapa5.py#L168) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="accmashetapa5-l170"></a>

| Línea | Qué hace |
|---:|---|
| [170](AccMashEtapa5.py#L170) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [171](AccMashEtapa5.py#L171) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [172](AccMashEtapa5.py#L172) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [173](AccMashEtapa5.py#L173) | Termina aquí la función y devuelve `0`. |

<a id="accmashetapa5-l175"></a>

| Línea | Qué hace |
|---:|---|
| [175](AccMashEtapa5.py#L175) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [176](AccMashEtapa5.py#L176) | Guarda `0.0` en `itbis`. |
| [177](AccMashEtapa5.py#L177) | Guarda `subtotal * 0.18` en `itbis`. |
| [178](AccMashEtapa5.py#L178) | Termina aquí la función y devuelve `itbis`. |

<a id="accmashetapa5-l180"></a>

| Línea | Qué hace |
|---:|---|
| [180](AccMashEtapa5.py#L180) | Define `mostrarFactura` con los parámetros `cantidades, nombreCliente, telefonoCliente`. El cuerpo se ejecuta al invocarla. |
| [181](AccMashEtapa5.py#L181) | Guarda `0` en `subtotal`. |
| [182](AccMashEtapa5.py#L182) | Guarda `0.0` en `itbis`. |
| [183](AccMashEtapa5.py#L183) | Guarda `0.0` en `totalGeneral`. |
| [184](AccMashEtapa5.py#L184) | Guarda `0.0` en `importe`. |
| [185](AccMashEtapa5.py#L185) | Guarda `0` en `totalUnidades`. |
| [186](AccMashEtapa5.py#L186) | Imprime `"\n\n========================================================================"`. |
| [187](AccMashEtapa5.py#L187) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [188](AccMashEtapa5.py#L188) | Imprime `"                         FACTURA DE COMPRA"`. |
| [189](AccMashEtapa5.py#L189) | Imprime `"========================================================================"`. |
| [191](AccMashEtapa5.py#L191) | Imprime `f"Nombre del cliente: {nombreCliente}"`. |
| [192](AccMashEtapa5.py#L192) | Imprime `f"Numero de telefono: {telefonoCliente}"`. |
| [193](AccMashEtapa5.py#L193) | Termina la línea de salida. |
| [194](AccMashEtapa5.py#L194) | Imprime `f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}"`. |
| [195](AccMashEtapa5.py#L195) | Imprime `"------------------------------------------------------------------------"`. |
| [197](AccMashEtapa5.py#L197) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [199](AccMashEtapa5.py#L199) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [200](AccMashEtapa5.py#L200) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [201](AccMashEtapa5.py#L201) | Imprime `f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}"`. |
| [202](AccMashEtapa5.py#L202) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [203](AccMashEtapa5.py#L203) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [205](AccMashEtapa5.py#L205) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [207](AccMashEtapa5.py#L207) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [208](AccMashEtapa5.py#L208) | Imprime `"------------------------------------------------------------------------"`. |
| [209](AccMashEtapa5.py#L209) | Imprime `f"Total de unidades: {totalUnidades}"`. |
| [210](AccMashEtapa5.py#L210) | Imprime `f"Subtotal: RD$ {subtotal:.2f}"`. |
| [211](AccMashEtapa5.py#L211) | Imprime `f"ITBIS (18%): RD$ {itbis:.2f}"`. |
| [212](AccMashEtapa5.py#L212) | Imprime `"------------------------------------------------------------------------"`. |
| [213](AccMashEtapa5.py#L213) | Imprime `f"TOTAL GENERAL: RD$ {totalGeneral:.2f}"`. |
| [214](AccMashEtapa5.py#L214) | Imprime `"========================================================================"`. |
| [215](AccMashEtapa5.py#L215) | Imprime `"Gracias por comprar en Accesorios Mashiaj."`. |

<a id="accmashetapa5-l217"></a>

| Línea | Qué hace |
|---:|---|
| [217](AccMashEtapa5.py#L217) | Define `guardarRecibo` con los parámetros `cantidades, nombreCliente, telefonoCliente`. El cuerpo se ejecuta al invocarla. |
| [219](AccMashEtapa5.py#L219) | Guarda `abrir_w("recibo.txt")` en `archivo`. |
| [221](AccMashEtapa5.py#L221) | Toma esta rama si `archivo is None` se cumple. |
| [222](AccMashEtapa5.py#L222) | Imprime `"Error al abrir el archivo recibo.txt"`. |
| [223](AccMashEtapa5.py#L223) | Termina aquí la función. |
| [224](AccMashEtapa5.py#L224) | Guarda `0` en `subtotal`. |
| [225](AccMashEtapa5.py#L225) | Guarda `0.0` en `itbis`. |
| [226](AccMashEtapa5.py#L226) | Guarda `0.0` en `totalGeneral`. |
| [227](AccMashEtapa5.py#L227) | Guarda `0.0` en `importe`. |
| [228](AccMashEtapa5.py#L228) | Guarda `0` en `totalUnidades`. |
| [230](AccMashEtapa5.py#L230) | Guarda `\n")` en `archivo.write("\n\n==============================================================`. |
| [231](AccMashEtapa5.py#L231) | Ejecuta `archivo.write("                       ACCESORIOS MASHIAJ\n")` con los valores disponibles en este punto. |
| [232](AccMashEtapa5.py#L232) | Ejecuta `archivo.write("                         FACTURA DE COMPRA\n")` con los valores disponibles en este punto. |
| [233](AccMashEtapa5.py#L233) | Guarda `\n")` en `archivo.write("==============================================================`. |
| [235](AccMashEtapa5.py#L235) | Ejecuta `archivo.write(f"Nombre del cliente: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [236](AccMashEtapa5.py#L236) | Ejecuta `archivo.write(f"Numero de telefono: {telefonoCliente}\n")` con los valores disponibles en este punto. |
| [237](AccMashEtapa5.py#L237) | Ejecuta `archivo.write("\n")` con los valores disponibles en este punto. |
| [238](AccMashEtapa5.py#L238) | Ejecuta `archivo.write(f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}\n")` con los valores disponibles en este punto. |
| [239](AccMashEtapa5.py#L239) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [241](AccMashEtapa5.py#L241) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [243](AccMashEtapa5.py#L243) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [244](AccMashEtapa5.py#L244) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [245](AccMashEtapa5.py#L245) | Ejecuta `archivo.write(f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}\n")` con los valores disponibles en este punto. |
| [246](AccMashEtapa5.py#L246) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [247](AccMashEtapa5.py#L247) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [249](AccMashEtapa5.py#L249) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [251](AccMashEtapa5.py#L251) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [252](AccMashEtapa5.py#L252) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [253](AccMashEtapa5.py#L253) | Ejecuta `archivo.write(f"Total de unidades: {totalUnidades}\n")` con los valores disponibles en este punto. |
| [254](AccMashEtapa5.py#L254) | Ejecuta `archivo.write(f"Subtotal: RD$ {subtotal:.2f}\n")` con los valores disponibles en este punto. |
| [255](AccMashEtapa5.py#L255) | Ejecuta `archivo.write(f"ITBIS (18%): RD$ {itbis:.2f}\n")` con los valores disponibles en este punto. |
| [256](AccMashEtapa5.py#L256) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [257](AccMashEtapa5.py#L257) | Ejecuta `archivo.write(f"TOTAL GENERAL: RD$ {totalGeneral:.2f}\n")` con los valores disponibles en este punto. |
| [258](AccMashEtapa5.py#L258) | Guarda `\n")` en `archivo.write("==============================================================`. |
| [259](AccMashEtapa5.py#L259) | Ejecuta `archivo.write("Gracias por comprar en Accesorios Mashiaj.\n")` con los valores disponibles en este punto. |
| [261](AccMashEtapa5.py#L261) | Toma esta rama si `archivo is not None` se cumple. |
| [262](AccMashEtapa5.py#L262) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [263](AccMashEtapa5.py#L263) | Imprime `"\nFactura guardada en recibo.txt"`. |

Líneas [265–283](AccMashEtapa5.py#L265): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 380](../AccMashEtapa6.py#L380); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l380).

Líneas [284–290](AccMashEtapa5.py#L284): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [291–298](AccMashEtapa5.py#L291): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [299–308](AccMashEtapa5.py#L299): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l414).

<a id="accmashetapa5-l309"></a>

| Línea | Qué hace |
|---:|---|
| [309](AccMashEtapa5.py#L309) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [310](AccMashEtapa5.py#L310) | Guarda `leer_caracter()` en `inicial`. |
| [311](AccMashEtapa5.py#L311) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [312](AccMashEtapa5.py#L312) | Termina aquí la función y devuelve `""`. |
| [313](AccMashEtapa5.py#L313) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="accmashetapa5-l315"></a>

| Línea | Qué hace |
|---:|---|
| [315](AccMashEtapa5.py#L315) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [316](AccMashEtapa5.py#L316) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="accmashetapa5-l318"></a>

| Línea | Qué hace |
|---:|---|
| [318](AccMashEtapa5.py#L318) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [319](AccMashEtapa5.py#L319) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [320](AccMashEtapa5.py#L320) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [322–336](AccMashEtapa5.py#L322): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../EXPLICACIONES.md#accmashetapa6-l437).

<a id="accmashetapa5-l337"></a>

| Línea | Qué hace |
|---:|---|
| [337](AccMashEtapa5.py#L337) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [338](AccMashEtapa5.py#L338) | Intenta la operación que puede fallar. |
| [339](AccMashEtapa5.py#L339) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [340](AccMashEtapa5.py#L340) | Define qué ocurre en la ruta `except OSError`. |
| [341](AccMashEtapa5.py#L341) | Termina aquí la función y devuelve `None`. |

<a id="accmashetapa5-l343"></a>

| Línea | Qué hace |
|---:|---|
| [343](AccMashEtapa5.py#L343) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [344](AccMashEtapa5.py#L344) | Intenta la operación que puede fallar. |
| [345](AccMashEtapa5.py#L345) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [346](AccMashEtapa5.py#L346) | Define qué ocurre en la ruta `except OSError`. |
| [347](AccMashEtapa5.py#L347) | Termina aquí la función y devuelve `None`. |

<a id="accmashetapa5-l349"></a>

| Línea | Qué hace |
|---:|---|
| [349](AccMashEtapa5.py#L349) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [350](AccMashEtapa5.py#L350) | Intenta la operación que puede fallar. |
| [351](AccMashEtapa5.py#L351) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [352](AccMashEtapa5.py#L352) | Define qué ocurre en la ruta `except OSError`. |
| [353](AccMashEtapa5.py#L353) | Termina aquí la función y devuelve `None`. |

<a id="accmashetapa5-l355"></a>

| Línea | Qué hace |
|---:|---|
| [355](AccMashEtapa5.py#L355) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [356](AccMashEtapa5.py#L356) | Ejecuta el programa principal y entrega su código de salida al sistema. |
