# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [13_Factura_Electricidad.py](13_Factura_Electricidad.py)

SIMULACRO 13 - FACTURACION DE ENERGIA ELECTRICA Calcular factura segun consumo kWh, guardar y consultar historial. Practica: funciones con return, if/else, switch, fstream, setw. Tarifas ficticias para el ejercicio: NO son tarifas oficiales.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/13_Factura_Electricidad/13_Factura_Electricidad.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ C1 ↵ Ana Ruiz ↵ 100 380 0`.

<a id="13-factura-electricidad-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](13_Factura_Electricidad.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="13-factura-electricidad-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](13_Factura_Electricidad.py#L4) | Define `calcularConsumo` con los parámetros `kwh`. El cuerpo se ejecuta al invocarla. |
| [6](13_Factura_Electricidad.py#L6) | Toma esta rama si `kwh <= 100` se cumple. |
| [7](13_Factura_Electricidad.py#L7) | Termina aquí la función y devuelve `kwh * 6`. |
| [8](13_Factura_Electricidad.py#L8) | Toma esta rama si `kwh <= 200` se cumple. |
| [9](13_Factura_Electricidad.py#L9) | Termina aquí la función y devuelve `100 * 6 + (kwh - 100) * 8`. |
| [10](13_Factura_Electricidad.py#L10) | Termina aquí la función y devuelve `100 * 6 + 100 * 8 + (kwh - 200) * 10`. |

<a id="13-factura-electricidad-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](13_Factura_Electricidad.py#L12) | Define `calcularTotal` con los parámetros `kwh`. El cuerpo se ejecuta al invocarla. |
| [13](13_Factura_Electricidad.py#L13) | Termina aquí la función y devuelve `calcularConsumo(kwh) + 150`. |

<a id="13-factura-electricidad-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](13_Factura_Electricidad.py#L15) | Define `generarFactura` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](13_Factura_Electricidad.py#L16) | Guarda `""` en `cliente`. |
| [17](13_Factura_Electricidad.py#L17) | Guarda `""` en `contrato`. |
| [18](13_Factura_Electricidad.py#L18) | Guarda `0.0` en `anterior`. |
| [19](13_Factura_Electricidad.py#L19) | Guarda `0.0` en `actual`. |
| [20](13_Factura_Electricidad.py#L20) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [21](13_Factura_Electricidad.py#L21) | Muestra sin cambiar de línea `"Numero de contrato: "`. |
| [22](13_Factura_Electricidad.py#L22) | Lee una línea completa para `contrato`. |
| [23](13_Factura_Electricidad.py#L23) | Muestra sin cambiar de línea `"Nombre del cliente: "`. |
| [24](13_Factura_Electricidad.py#L24) | Lee una línea completa para `cliente`. |
| [25](13_Factura_Electricidad.py#L25) | Muestra sin cambiar de línea `"Lectura anterior: "`. |
| [26](13_Factura_Electricidad.py#L26) | Lee el siguiente dato y lo convierte a número para `anterior`. |
| [27](13_Factura_Electricidad.py#L27) | Muestra sin cambiar de línea `"Lectura actual: "`. |
| [28](13_Factura_Electricidad.py#L28) | Lee el siguiente dato y lo convierte a número para `actual`. |
| [29](13_Factura_Electricidad.py#L29) | Toma esta rama si `((contrato == "") or (cliente == "")) or (anterior < 0)) or (actual < anterior` se cumple. |
| [30](13_Factura_Electricidad.py#L30) | Muestra sin cambiar de línea `"Lecturas o datos invalidos.\n"`. |
| [31](13_Factura_Electricidad.py#L31) | Termina aquí la función. |
| [32](13_Factura_Electricidad.py#L32) | Guarda `actual - anterior` en `kwh`. |
| [33](13_Factura_Electricidad.py#L33) | Guarda `calcularConsumo(kwh)` en `baseNumero`. |
| [34](13_Factura_Electricidad.py#L34) | Guarda `calcularTotal(kwh)` en `total`. |
| [35](13_Factura_Electricidad.py#L35) | Imprime `"\n========== FACTURA ELECTRICA =========="`. |
| [36](13_Factura_Electricidad.py#L36) | Imprime `f"Contrato: {contrato}\nCliente: {cliente}"`. |
| [37](13_Factura_Electricidad.py#L37) | Imprime `f"Consumo: {kwh:.2f} kWh"`. |
| [38](13_Factura_Electricidad.py#L38) | Imprime `f"Energia: RD$ {baseNumero:.2f}"`. |
| [39](13_Factura_Electricidad.py#L39) | Imprime `"Cargo fijo: RD$ 150.00"`. |
| [40](13_Factura_Electricidad.py#L40) | Imprime `f"TOTAL: RD$ {total:.2f}"`. |
| [41](13_Factura_Electricidad.py#L41) | Guarda `abrir_a("facturas_electricas.txt")` en `archivo`. |
| [42](13_Factura_Electricidad.py#L42) | Toma esta rama si `archivo is None` se cumple. |
| [43](13_Factura_Electricidad.py#L43) | Muestra sin cambiar de línea `"Error al guardar la factura.\n"`. |
| [44](13_Factura_Electricidad.py#L44) | Termina aquí la función. |
| [45](13_Factura_Electricidad.py#L45) | Ejecuta `archivo.write(f"{contrato}\n{cliente}\n{kwh:.2f} {baseNumero:.2f} {total:.2f}\n")` con los valores disponibles en este punto. |
| [46](13_Factura_Electricidad.py#L46) | Toma esta rama si `archivo is not None` se cumple. |
| [47](13_Factura_Electricidad.py#L47) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [48](13_Factura_Electricidad.py#L48) | Muestra sin cambiar de línea `"Factura agregada al historial.\n"`. |

<a id="13-factura-electricidad-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](13_Factura_Electricidad.py#L50) | Define `consultarHistorial` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [51](13_Factura_Electricidad.py#L51) | Guarda `abrir_r("facturas_electricas.txt")` en `archivo`. |
| [52](13_Factura_Electricidad.py#L52) | Toma esta rama si `archivo is None` se cumple. |
| [53](13_Factura_Electricidad.py#L53) | Muestra sin cambiar de línea `"No hay facturas guardadas.\n"`. |
| [54](13_Factura_Electricidad.py#L54) | Termina aquí la función. |
| [55](13_Factura_Electricidad.py#L55) | Guarda `""` en `contrato`. |
| [56](13_Factura_Electricidad.py#L56) | Guarda `""` en `cliente`. |
| [57](13_Factura_Electricidad.py#L57) | Guarda `0.0` en `kwh`. |
| [58](13_Factura_Electricidad.py#L58) | Guarda `0.0` en `baseNumero`. |
| [59](13_Factura_Electricidad.py#L59) | Guarda `0.0` en `total`. |
| [60](13_Factura_Electricidad.py#L60) | Muestra sin cambiar de línea `f"{"Contrato":<15}{"Cliente":<24}{"kWh":<12}Total\n"`. |
| [61](13_Factura_Electricidad.py#L61) | Repite el bloque mientras `True` se cumple. |
| [62](13_Factura_Electricidad.py#L62) | Lee una línea completa para `lineaLeida1`. |
| [63](13_Factura_Electricidad.py#L63) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [64](13_Factura_Electricidad.py#L64) | Guarda `lineaLeida1` en `contrato`. |
| [65](13_Factura_Electricidad.py#L65) | Toma esta rama si `lineaLeida1 is None` se cumple. |
| [66](13_Factura_Electricidad.py#L66) | Sale del ciclo o de la alternativa actual. |
| [67](13_Factura_Electricidad.py#L67) | Toma esta rama si `contrato == ""` se cumple. |
| [68](13_Factura_Electricidad.py#L68) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [69](13_Factura_Electricidad.py#L69) | Lee una línea completa para `lineaLeida2`. |
| [70](13_Factura_Electricidad.py#L70) | Toma esta rama si `lineaLeida2 is not None` se cumple. |
| [71](13_Factura_Electricidad.py#L71) | Guarda `lineaLeida2` en `cliente`. |
| [72](13_Factura_Electricidad.py#L72) | Toma esta rama si `lineaLeida2 is None` se cumple. |
| [73](13_Factura_Electricidad.py#L73) | Sale del ciclo o de la alternativa actual. |
| [74](13_Factura_Electricidad.py#L74) | Guarda `True` en `datoValido3`. |
| [75](13_Factura_Electricidad.py#L75) | Intenta la operación que puede fallar. |
| [76](13_Factura_Electricidad.py#L76) | Guarda `float(palabra_archivo(archivo))` en `kwh`. |
| [77](13_Factura_Electricidad.py#L77) | Guarda `float(palabra_archivo(archivo))` en `baseNumero`. |
| [78](13_Factura_Electricidad.py#L78) | Guarda `float(palabra_archivo(archivo))` en `total`. |
| [79](13_Factura_Electricidad.py#L79) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [80](13_Factura_Electricidad.py#L80) | Guarda `False` en `datoValido3`. |
| [81](13_Factura_Electricidad.py#L81) | Toma esta rama si `not datoValido3` se cumple. |
| [82](13_Factura_Electricidad.py#L82) | Sale del ciclo o de la alternativa actual. |
| [83](13_Factura_Electricidad.py#L83) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [84](13_Factura_Electricidad.py#L84) | Imprime `f"{contrato:<15}{cliente:<24}{kwh:<12.2f}{total:.2f}"`. |
| [85](13_Factura_Electricidad.py#L85) | Toma esta rama si `archivo is not None` se cumple. |
| [86](13_Factura_Electricidad.py#L86) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="13-factura-electricidad-l88"></a>

| Línea | Qué hace |
|---:|---|
| [88](13_Factura_Electricidad.py#L88) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [89](13_Factura_Electricidad.py#L89) | Guarda `0` en `opcion`. |
| [90](13_Factura_Electricidad.py#L90) | Repite el bloque mientras `True` se cumple. |
| [91](13_Factura_Electricidad.py#L91) | Muestra sin cambiar de línea `"\n=== ENERGIA ELECTRICA ===\n1. Calcular y guardar factura\n2. Ver facturas anteriores\n0. Salir\nOpcion: "`. |
| [92](13_Factura_Electricidad.py#L92) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [93](13_Factura_Electricidad.py#L93) | Toma esta rama si `opcion == 1` se cumple. |
| [94](13_Factura_Electricidad.py#L94) | Ejecuta `generarFactura()` con los valores disponibles en este punto. |
| [95](13_Factura_Electricidad.py#L95) | Toma esta rama si `opcion == 2` se cumple. |
| [96](13_Factura_Electricidad.py#L96) | Ejecuta `consultarHistorial()` con los valores disponibles en este punto. |
| [97](13_Factura_Electricidad.py#L97) | Toma esta rama si `opcion == 0` se cumple. |
| [98](13_Factura_Electricidad.py#L98) | El bloque no necesita otra operación. |
| [99](13_Factura_Electricidad.py#L99) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [100](13_Factura_Electricidad.py#L100) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [101](13_Factura_Electricidad.py#L101) | Toma esta rama si `opcion == 0` se cumple. |
| [102](13_Factura_Electricidad.py#L102) | Sale del ciclo o de la alternativa actual. |
| [103](13_Factura_Electricidad.py#L103) | Termina aquí la función y devuelve `0`. |
| [106](13_Factura_Electricidad.py#L106) | Guarda `""` en `pendiente`. |

Líneas [108–114](13_Factura_Electricidad.py#L108): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [115–122](13_Factura_Electricidad.py#L115): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [123–132](13_Factura_Electricidad.py#L123): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="13-factura-electricidad-l133"></a>

| Línea | Qué hace |
|---:|---|
| [133](13_Factura_Electricidad.py#L133) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [134](13_Factura_Electricidad.py#L134) | Guarda `leer_caracter()` en `inicial`. |
| [135](13_Factura_Electricidad.py#L135) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [136](13_Factura_Electricidad.py#L136) | Termina aquí la función y devuelve `""`. |
| [137](13_Factura_Electricidad.py#L137) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="13-factura-electricidad-l139"></a>

| Línea | Qué hace |
|---:|---|
| [139](13_Factura_Electricidad.py#L139) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [140](13_Factura_Electricidad.py#L140) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="13-factura-electricidad-l142"></a>

| Línea | Qué hace |
|---:|---|
| [142](13_Factura_Electricidad.py#L142) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [143](13_Factura_Electricidad.py#L143) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [144](13_Factura_Electricidad.py#L144) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [146–160](13_Factura_Electricidad.py#L146): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="13-factura-electricidad-l161"></a>

| Línea | Qué hace |
|---:|---|
| [161](13_Factura_Electricidad.py#L161) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [162](13_Factura_Electricidad.py#L162) | Intenta la operación que puede fallar. |
| [163](13_Factura_Electricidad.py#L163) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [164](13_Factura_Electricidad.py#L164) | Define qué ocurre en la ruta `except OSError`. |
| [165](13_Factura_Electricidad.py#L165) | Termina aquí la función y devuelve `None`. |

<a id="13-factura-electricidad-l167"></a>

| Línea | Qué hace |
|---:|---|
| [167](13_Factura_Electricidad.py#L167) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [168](13_Factura_Electricidad.py#L168) | Intenta la operación que puede fallar. |
| [169](13_Factura_Electricidad.py#L169) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [170](13_Factura_Electricidad.py#L170) | Define qué ocurre en la ruta `except OSError`. |
| [171](13_Factura_Electricidad.py#L171) | Termina aquí la función y devuelve `None`. |

<a id="13-factura-electricidad-l173"></a>

| Línea | Qué hace |
|---:|---|
| [173](13_Factura_Electricidad.py#L173) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [174](13_Factura_Electricidad.py#L174) | Ejecuta el programa principal y entrega su código de salida al sistema. |
