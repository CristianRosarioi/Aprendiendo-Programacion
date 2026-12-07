# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Tarea1.py](Tarea1.py)

Sigue los datos desde el mensaje «MAQUINA DE BEBIDAS» hasta «Total de dinero recaudado».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Tarea1.cpp).

**Prueba:** comparación con C++. Entrada: `8 1 5 25 0`.

<a id="tarea1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea1.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](Tarea1.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](Tarea1.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="tarea1-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Tarea1.py#L6) | Define `class Bebida`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](Tarea1.py#L7) | Guarda `""` en `str`. |
| [8](Tarea1.py#L8) | Guarda `0.0` en `float`. |
| [9](Tarea1.py#L9) | Guarda `0` en `int`. |

<a id="tarea1-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](Tarea1.py#L11) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [12](Tarea1.py#L12) | Guarda `[Bebida() for _ in range(5)]` en `bebidas`. |
| [13](Tarea1.py#L13) | Guarda `0` en `opcion`. |
| [14](Tarea1.py#L14) | Guarda `0` en `posicion`. |
| [15](Tarea1.py#L15) | Guarda `0` en `i`. |
| [16](Tarea1.py#L16) | Guarda `0.0` en `dinero`. |
| [17](Tarea1.py#L17) | Guarda `0.0` en `cambio`. |
| [18](Tarea1.py#L18) | Guarda `0` en `totalVentas`. |
| [20](Tarea1.py#L20) | Guarda `"Botella de Agua"` en `bebidas[0].nombreBebida`. |
| [21](Tarea1.py#L21) | Guarda `20.00` en `bebidas[0].precioBebida`. |
| [22](Tarea1.py#L22) | Guarda `20` en `bebidas[0].cantidadEnMaquina`. |
| [23](Tarea1.py#L23) | Guarda `"Coca Cola"` en `bebidas[1].nombreBebida`. |
| [24](Tarea1.py#L24) | Guarda `25.00` en `bebidas[1].precioBebida`. |
| [25](Tarea1.py#L25) | Guarda `20` en `bebidas[1].cantidadEnMaquina`. |
| [26](Tarea1.py#L26) | Guarda `"Seven Up"` en `bebidas[2].nombreBebida`. |
| [27](Tarea1.py#L27) | Guarda `25.00` en `bebidas[2].precioBebida`. |
| [28](Tarea1.py#L28) | Guarda `20` en `bebidas[2].cantidadEnMaquina`. |
| [29](Tarea1.py#L29) | Guarda `"Montain Dew"` en `bebidas[3].nombreBebida`. |
| [30](Tarea1.py#L30) | Guarda `30.00` en `bebidas[3].precioBebida`. |
| [31](Tarea1.py#L31) | Guarda `20` en `bebidas[3].cantidadEnMaquina`. |
| [32](Tarea1.py#L32) | Guarda `"Jugo V8"` en `bebidas[4].nombreBebida`. |
| [33](Tarea1.py#L33) | Guarda `50.00` en `bebidas[4].precioBebida`. |
| [34](Tarea1.py#L34) | Guarda `20` en `bebidas[4].cantidadEnMaquina`. |
| [35](Tarea1.py#L35) | Repite el bloque mientras `True` se cumple. |
| [36](Tarea1.py#L36) | Imprime `"\nMAQUINA DE BEBIDAS"`. |
| [37](Tarea1.py#L37) | Imprime `"+--------+----------------------+----------+------------+"`. |
| [38](Tarea1.py#L38) | Imprime `f"\| {"Opcion":<6} \| {"Bebida":<20} \| {"Precio":<8} \| {"Existencia":<10} \|"`. |
| [39](Tarea1.py#L39) | Imprime `"+--------+----------------------+----------+------------+"`. |
| [40](Tarea1.py#L40) | Guarda `0` en `i`. |
| [41](Tarea1.py#L41) | Repite el bloque mientras `i < len(bebidas)` se cumple. |
| [42](Tarea1.py#L42) | Imprime `f"\| {i + 1:<6} \| {bebidas[i].nombreBebida:<20} \| {bebidas[i].precioBebida:<8.2f} \| {bebidas[i].cantidadEn…`. |
| [43](Tarea1.py#L43) | Añade al valor anterior de `i` la expresión `1`. |
| [44](Tarea1.py#L44) | Imprime `"+--------+----------------------+----------+------------+"`. |
| [45](Tarea1.py#L45) | Imprime `"0. Salir"`. |
| [46](Tarea1.py#L46) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [47](Tarea1.py#L47) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [48](Tarea1.py#L48) | Repite el bloque mientras `opcion < 0) or (opcion > 5` se cumple. |
| [49](Tarea1.py#L49) | Muestra sin cambiar de línea `"Opcion invalida. Escriba de 0 a 5: "`. |
| [50](Tarea1.py#L50) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [51](Tarea1.py#L51) | Toma esta rama si `opcion != 0` se cumple. |
| [52](Tarea1.py#L52) | Guarda `opcion - 1` en `posicion`. |
| [53](Tarea1.py#L53) | Toma esta rama si `bebidas[posicion].cantidadEnMaquina == 0` se cumple. |
| [54](Tarea1.py#L54) | Imprime `"Esta bebida esta agotada."`. |
| [55](Tarea1.py#L55) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [56](Tarea1.py#L56) | Imprime `f"Bebida seleccionada: {bebidas[posicion].nombreBebida}"`. |
| [57](Tarea1.py#L57) | Muestra sin cambiar de línea `"Introduzca el monto de dinero: "`. |
| [58](Tarea1.py#L58) | Lee el siguiente dato y lo convierte a número para `dinero`. |
| [59](Tarea1.py#L59) | Repite el bloque mientras `dinero < 20.00) or (dinero < bebidas[posicion].precioBebida` se cumple. |
| [60](Tarea1.py#L60) | Toma esta rama si `dinero < 20.00` se cumple. |
| [61](Tarea1.py#L61) | Imprime `"El monto debe ser de al menos 20.00."`. |
| [62](Tarea1.py#L62) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [63](Tarea1.py#L63) | Imprime `"El monto no alcanza para esta bebida."`. |
| [64](Tarea1.py#L64) | Muestra sin cambiar de línea `"Introduzca nuevamente el monto: "`. |
| [65](Tarea1.py#L65) | Lee el siguiente dato y lo convierte a número para `dinero`. |
| [66](Tarea1.py#L66) | Guarda `dinero - bebidas[posicion].precioBebida` en `cambio`. |
| [67](Tarea1.py#L67) | Resta del valor anterior de `bebidas[posicion].cantidadEnMaquina` la expresión `1`. |
| [68](Tarea1.py#L68) | Añade al valor anterior de `totalVentas` la expresión `bebidas[posicion].precioBebida`. |
| [69](Tarea1.py#L69) | Imprime `f"Retire su bebida: {bebidas[posicion].nombreBebida}"`. |
| [70](Tarea1.py#L70) | Imprime `f"Su cambio es: {cambio:.2f}"`. |
| [71](Tarea1.py#L71) | Toma esta rama si `opcion == 0` se cumple. |
| [72](Tarea1.py#L72) | Sale del ciclo o de la alternativa actual. |
| [73](Tarea1.py#L73) | Imprime `f"\nTotal de dinero recaudado: {totalVentas:.2f}"`. |
| [74](Tarea1.py#L74) | Termina aquí la función y devuelve `0`. |

<a id="tarea1-l76"></a>

| Línea | Qué hace |
|---:|---|
| [76](Tarea1.py#L76) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [77](Tarea1.py#L77) | Termina aquí la función y devuelve `next(palabras)`. |
| [79](Tarea1.py#L79) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="tarea1-l81"></a>

| Línea | Qué hace |
|---:|---|
| [81](Tarea1.py#L81) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [82](Tarea1.py#L82) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Tarea2.py](Tarea2.py)

Sigue los datos desde el mensaje «Empleado» hasta «Identificacion | Salario bruto».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Tarea2.cpp).

**Prueba:** comparación con C++. Entrada: `8 55 8 55 8 55 8 55 8 55 8 55 8 55`.

<a id="tarea2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea2.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="tarea2-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Tarea2.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Tarea2.py#L5) | Guarda `7` en `CANTIDAD`. |
| [6](Tarea2.py#L6) | Guarda `[0] * CANTIDAD` en `empId`. |
| [7](Tarea2.py#L7) | Guarda `[0] * CANTIDAD` en `horas`. |
| [8](Tarea2.py#L8) | Guarda `[0.0] * CANTIDAD` en `tarifaPorHora`. |
| [9](Tarea2.py#L9) | Guarda `[0.0] * CANTIDAD` en `salarioBruto`. |
| [10](Tarea2.py#L10) | Guarda `0` en `i`. |
| [12](Tarea2.py#L12) | Guarda `5658845` en `empId[0]`. |
| [13](Tarea2.py#L13) | Guarda `4520125` en `empId[1]`. |
| [14](Tarea2.py#L14) | Guarda `7895122` en `empId[2]`. |
| [15](Tarea2.py#L15) | Guarda `8777541` en `empId[3]`. |
| [16](Tarea2.py#L16) | Guarda `8451277` en `empId[4]`. |
| [17](Tarea2.py#L17) | Guarda `1302850` en `empId[5]`. |
| [18](Tarea2.py#L18) | Guarda `7580489` en `empId[6]`. |
| [20](Tarea2.py#L20) | Guarda `0` en `i`. |
| [21](Tarea2.py#L21) | Repite el bloque mientras `i < CANTIDAD` se cumple. |
| [22](Tarea2.py#L22) | Imprime `f"\nEmpleado: {empId[i]}"`. |
| [23](Tarea2.py#L23) | Muestra sin cambiar de línea `"Horas trabajadas: "`. |
| [24](Tarea2.py#L24) | Lee el siguiente dato y lo convierte a número para `horas[i]`. |
| [25](Tarea2.py#L25) | Repite el bloque mientras `horas[i] < 0` se cumple. |
| [26](Tarea2.py#L26) | Imprime `"Las horas no pueden ser negativas."`. |
| [27](Tarea2.py#L27) | Muestra sin cambiar de línea `"Ingrese las horas nuevamente: "`. |
| [28](Tarea2.py#L28) | Lee el siguiente dato y lo convierte a número para `horas[i]`. |
| [29](Tarea2.py#L29) | Muestra sin cambiar de línea `"Tarifa por hora: "`. |
| [30](Tarea2.py#L30) | Lee el siguiente dato y lo convierte a número para `tarifaPorHora[i]`. |
| [31](Tarea2.py#L31) | Repite el bloque mientras `tarifaPorHora[i] < 50.00` se cumple. |
| [32](Tarea2.py#L32) | Imprime `"La tarifa debe ser de al menos 50.00."`. |
| [33](Tarea2.py#L33) | Muestra sin cambiar de línea `"Ingrese la tarifa nuevamente: "`. |
| [34](Tarea2.py#L34) | Lee el siguiente dato y lo convierte a número para `tarifaPorHora[i]`. |
| [35](Tarea2.py#L35) | Guarda `horas[i] * tarifaPorHora[i]` en `salarioBruto[i]`. |
| [36](Tarea2.py#L36) | Añade al valor anterior de `i` la expresión `1`. |
| [38](Tarea2.py#L38) | Imprime `"\nSALARIOS DE LOS EMPLEADOS"`. |
| [39](Tarea2.py#L39) | Imprime `"Identificacion \| Salario bruto"`. |
| [40](Tarea2.py#L40) | Imprime `"-----------------------------"`. |
| [41](Tarea2.py#L41) | Guarda `0` en `i`. |
| [42](Tarea2.py#L42) | Repite el bloque mientras `i < CANTIDAD` se cumple. |
| [43](Tarea2.py#L43) | Imprime `f"{empId[i]}        \| {salarioBruto[i]:.2f}"`. |
| [44](Tarea2.py#L44) | Añade al valor anterior de `i` la expresión `1`. |
| [45](Tarea2.py#L45) | Termina aquí la función y devuelve `0`. |

<a id="tarea2-l47"></a>

| Línea | Qué hace |
|---:|---|
| [47](Tarea2.py#L47) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [48](Tarea2.py#L48) | Termina aquí la función y devuelve `next(palabras)`. |
| [50](Tarea2.py#L50) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="tarea2-l52"></a>

| Línea | Qué hace |
|---:|---|
| [52](Tarea2.py#L52) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [53](Tarea2.py#L53) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Tarea3.py](Tarea3.py)

Sigue los datos desde el mensaje «DATOS DEL MONO» hasta «Mayor cantidad ingerida por un mono en un dia».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Tarea3.cpp).

**Prueba:** comparación con C++. Entrada: `1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 21`.

<a id="tarea3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea3.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="tarea3-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Tarea3.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Tarea3.py#L5) | Guarda `3` en `MONOS`. |
| [6](Tarea3.py#L6) | Guarda `7` en `DIAS`. |
| [7](Tarea3.py#L7) | Guarda `[[0.0] * DIAS for _ in range(MONOS)]` en `comida`. |
| [8](Tarea3.py#L8) | Guarda `0` en `totalComida`. |
| [9](Tarea3.py#L9) | Guarda `0.0` en `promedioDiario`. |
| [10](Tarea3.py#L10) | Guarda `0.0` en `menor`. |
| [11](Tarea3.py#L11) | Guarda `0.0` en `mayor`. |
| [12](Tarea3.py#L12) | Guarda `0` en `mono`. |
| [13](Tarea3.py#L13) | Guarda `0` en `dia`. |
| [15](Tarea3.py#L15) | Guarda `0` en `mono`. |
| [16](Tarea3.py#L16) | Repite el bloque mientras `mono < MONOS` se cumple. |
| [17](Tarea3.py#L17) | Imprime `f"\nDATOS DEL MONO {mono + 1}"`. |
| [18](Tarea3.py#L18) | Guarda `0` en `dia`. |
| [19](Tarea3.py#L19) | Repite el bloque mientras `dia < DIAS` se cumple. |
| [20](Tarea3.py#L20) | Muestra sin cambiar de línea `f"Libras de comida del dia {dia + 1}: "`. |
| [21](Tarea3.py#L21) | Lee el siguiente dato y lo convierte a número para `comida[mono][dia]`. |
| [22](Tarea3.py#L22) | Repite el bloque mientras `comida[mono][dia] < 0` se cumple. |
| [23](Tarea3.py#L23) | Imprime `"La cantidad no puede ser negativa."`. |
| [24](Tarea3.py#L24) | Muestra sin cambiar de línea `"Ingrese nuevamente las libras: "`. |
| [25](Tarea3.py#L25) | Lee el siguiente dato y lo convierte a número para `comida[mono][dia]`. |
| [26](Tarea3.py#L26) | Añade al valor anterior de `dia` la expresión `1`. |
| [27](Tarea3.py#L27) | Añade al valor anterior de `mono` la expresión `1`. |
| [29](Tarea3.py#L29) | Guarda `comida[0][0]` en `menor`. |
| [30](Tarea3.py#L30) | Guarda `comida[0][0]` en `mayor`. |
| [32](Tarea3.py#L32) | Guarda `0` en `mono`. |
| [33](Tarea3.py#L33) | Repite el bloque mientras `mono < MONOS` se cumple. |
| [34](Tarea3.py#L34) | Guarda `0` en `dia`. |
| [35](Tarea3.py#L35) | Repite el bloque mientras `dia < DIAS` se cumple. |
| [36](Tarea3.py#L36) | Añade al valor anterior de `totalComida` la expresión `comida[mono][dia]`. |
| [37](Tarea3.py#L37) | Toma esta rama si `comida[mono][dia] < menor` se cumple. |
| [38](Tarea3.py#L38) | Guarda `comida[mono][dia]` en `menor`. |
| [39](Tarea3.py#L39) | Toma esta rama si `comida[mono][dia] > mayor` se cumple. |
| [40](Tarea3.py#L40) | Guarda `comida[mono][dia]` en `mayor`. |
| [41](Tarea3.py#L41) | Añade al valor anterior de `dia` la expresión `1`. |
| [42](Tarea3.py#L42) | Añade al valor anterior de `mono` la expresión `1`. |
| [44](Tarea3.py#L44) | Guarda `totalComida / DIAS` en `promedioDiario`. |
| [45](Tarea3.py#L45) | Imprime `"\nREPORTE DE ALIMENTACION"`. |
| [46](Tarea3.py#L46) | Imprime `f"Promedio diario de los tres monos juntos: {promedioDiario:.2f} libras"`. |
| [47](Tarea3.py#L47) | Imprime `f"Menor cantidad ingerida por un mono en un dia: {menor:.2f} libras"`. |
| [48](Tarea3.py#L48) | Imprime `f"Mayor cantidad ingerida por un mono en un dia: {mayor:.2f} libras"`. |
| [49](Tarea3.py#L49) | Termina aquí la función y devuelve `0`. |

<a id="tarea3-l51"></a>

| Línea | Qué hace |
|---:|---|
| [51](Tarea3.py#L51) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [52](Tarea3.py#L52) | Termina aquí la función y devuelve `next(palabras)`. |
| [54](Tarea3.py#L54) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="tarea3-l56"></a>

| Línea | Qué hace |
|---:|---|
| [56](Tarea3.py#L56) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [57](Tarea3.py#L57) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [tarea1otraforma.py](tarea1otraforma.py)

Sigue los datos desde el mensaje «MAQUINA DE BEBIDAS» hasta «Ganancias totales: $».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/tarea1otraforma.cpp).

**Prueba:** comparación con C++. Entrada: `1 25 0`.

<a id="tarea1otraforma-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](tarea1otraforma.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](tarea1otraforma.py#L3) | Carga `import copy` para usar sus funciones o tipos en este archivo. |
| [4](tarea1otraforma.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](tarea1otraforma.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="tarea1otraforma-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](tarea1otraforma.py#L7) | Define `class Bebida`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](tarea1otraforma.py#L8) | Guarda `""` en `str`. |
| [9](tarea1otraforma.py#L9) | Guarda `0.0` en `float`. |
| [10](tarea1otraforma.py#L10) | Guarda `0` en `int`. |

<a id="tarea1otraforma-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](tarea1otraforma.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](tarea1otraforma.py#L13) | Guarda `[]` en `bebidas`. |
| [14](tarea1otraforma.py#L14) | Guarda `Bebida()` en `bebida`. |
| [15](tarea1otraforma.py#L15) | Guarda `"Botella de Agua"` en `bebida.nombreBebida`. |
| [16](tarea1otraforma.py#L16) | Guarda `20.00` en `bebida.precioBebida`. |
| [17](tarea1otraforma.py#L17) | Guarda `20` en `bebida.cantidadEnMaquina`. |
| [18](tarea1otraforma.py#L18) | Ejecuta `bebidas.append(copy.deepcopy(bebida))` con los valores disponibles en este punto. |
| [19](tarea1otraforma.py#L19) | Guarda `"Coca Cola"` en `bebida.nombreBebida`. |
| [20](tarea1otraforma.py#L20) | Guarda `25.00` en `bebida.precioBebida`. |
| [21](tarea1otraforma.py#L21) | Guarda `20` en `bebida.cantidadEnMaquina`. |
| [22](tarea1otraforma.py#L22) | Ejecuta `bebidas.append(copy.deepcopy(bebida))` con los valores disponibles en este punto. |
| [23](tarea1otraforma.py#L23) | Guarda `"Seven Up"` en `bebida.nombreBebida`. |
| [24](tarea1otraforma.py#L24) | Guarda `25.00` en `bebida.precioBebida`. |
| [25](tarea1otraforma.py#L25) | Guarda `20` en `bebida.cantidadEnMaquina`. |
| [26](tarea1otraforma.py#L26) | Ejecuta `bebidas.append(copy.deepcopy(bebida))` con los valores disponibles en este punto. |
| [27](tarea1otraforma.py#L27) | Guarda `"Mountain Dew"` en `bebida.nombreBebida`. |
| [28](tarea1otraforma.py#L28) | Guarda `30.00` en `bebida.precioBebida`. |
| [29](tarea1otraforma.py#L29) | Guarda `20` en `bebida.cantidadEnMaquina`. |
| [30](tarea1otraforma.py#L30) | Ejecuta `bebidas.append(copy.deepcopy(bebida))` con los valores disponibles en este punto. |
| [31](tarea1otraforma.py#L31) | Guarda `"Jugo V8"` en `bebida.nombreBebida`. |
| [32](tarea1otraforma.py#L32) | Guarda `50.00` en `bebida.precioBebida`. |
| [33](tarea1otraforma.py#L33) | Guarda `20` en `bebida.cantidadEnMaquina`. |
| [34](tarea1otraforma.py#L34) | Ejecuta `bebidas.append(copy.deepcopy(bebida))` con los valores disponibles en este punto. |
| [35](tarea1otraforma.py#L35) | Guarda `0` en `opcion`. |
| [36](tarea1otraforma.py#L36) | Guarda `0.0` en `dinero`. |
| [37](tarea1otraforma.py#L37) | Guarda `0.0` en `cambio`. |
| [38](tarea1otraforma.py#L38) | Guarda `0.00` en `ganancias`. |
| [39](tarea1otraforma.py#L39) | Repite el bloque mientras `True` se cumple. |
| [40](tarea1otraforma.py#L40) | Imprime `"\nMAQUINA DE BEBIDAS"`. |
| [41](tarea1otraforma.py#L41) | Recorre `i in range(0, len(bebidas))`; el límite final de `range` queda fuera del recorrido. |
| [42](tarea1otraforma.py#L42) | Imprime `f"{i + 1}. {bebidas[i].nombreBebida} Precio: ${bebidas[i].precioBebida:.6g} Existencia: {bebidas[i].canti…`. |
| [43](tarea1otraforma.py#L43) | Imprime `"0. Salir"`. |
| [44](tarea1otraforma.py#L44) | Muestra sin cambiar de línea `"Seleccione una bebida: "`. |
| [45](tarea1otraforma.py#L45) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [46](tarea1otraforma.py#L46) | Toma esta rama si `opcion >= 1) and (opcion <= len(bebidas)` se cumple. |
| [47](tarea1otraforma.py#L47) | Guarda `opcion - 1` en `indice`. |
| [48](tarea1otraforma.py#L48) | Toma esta rama si `bebidas[indice].cantidadEnMaquina > 0` se cumple. |
| [49](tarea1otraforma.py#L49) | Repite el bloque mientras `True` se cumple. |
| [50](tarea1otraforma.py#L50) | Muestra sin cambiar de línea `"Introduzca el dinero (minimo $20.00): "`. |
| [51](tarea1otraforma.py#L51) | Lee el siguiente dato y lo convierte a número para `dinero`. |
| [52](tarea1otraforma.py#L52) | Toma esta rama si `dinero < 20.00` se cumple. |
| [53](tarea1otraforma.py#L53) | Imprime `"El dinero no puede ser menor de $20.00."`. |
| [54](tarea1otraforma.py#L54) | Toma esta rama si `dinero < bebidas[indice].precioBebida` se cumple. |
| [55](tarea1otraforma.py#L55) | Imprime `"El dinero no es suficiente para la bebida."`. |
| [56](tarea1otraforma.py#L56) | Toma esta rama si `not ((dinero < 20.00) or (dinero < bebidas[indice].precioBebida))` se cumple. |
| [57](tarea1otraforma.py#L57) | Sale del ciclo o de la alternativa actual. |
| [58](tarea1otraforma.py#L58) | Guarda `dinero - bebidas[indice].precioBebida` en `cambio`. |
| [59](tarea1otraforma.py#L59) | Imprime `f"Bebida seleccionada: {bebidas[indice].nombreBebida}"`. |
| [60](tarea1otraforma.py#L60) | Imprime `f"Cambio: ${cambio:.6g}"`. |
| [61](tarea1otraforma.py#L61) | Resta del valor anterior de `bebidas[indice].cantidadEnMaquina` la expresión `1`. |
| [62](tarea1otraforma.py#L62) | Guarda `ganancias + bebidas[indice].precioBebida` en `ganancias`. |
| [63](tarea1otraforma.py#L63) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [64](tarea1otraforma.py#L64) | Imprime `"Esta bebida esta agotada."`. |
| [65](tarea1otraforma.py#L65) | Toma esta rama si `opcion != 0` se cumple. |
| [66](tarea1otraforma.py#L66) | Imprime `"Opcion no valida."`. |
| [67](tarea1otraforma.py#L67) | Toma esta rama si `opcion == 0` se cumple. |
| [68](tarea1otraforma.py#L68) | Sale del ciclo o de la alternativa actual. |
| [69](tarea1otraforma.py#L69) | Imprime `f"Ganancias totales: ${ganancias:.6g}"`. |
| [70](tarea1otraforma.py#L70) | Termina aquí la función y devuelve `0`. |

<a id="tarea1otraforma-l72"></a>

| Línea | Qué hace |
|---:|---|
| [72](tarea1otraforma.py#L72) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [73](tarea1otraforma.py#L73) | Termina aquí la función y devuelve `next(palabras)`. |
| [75](tarea1otraforma.py#L75) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="tarea1otraforma-l77"></a>

| Línea | Qué hace |
|---:|---|
| [77](tarea1otraforma.py#L77) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [78](tarea1otraforma.py#L78) | Ejecuta el programa principal y entrega su código de salida al sistema. |
