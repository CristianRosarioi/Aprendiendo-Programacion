# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Tarea1.cs](Tarea1.cs)

Sigue los datos desde el mensaje «MAQUINA DE BEBIDAS» hasta «Total de dinero recaudado».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Tarea1.cpp).

**Prueba:** comparación con C++. Entrada: `8 1 5 25 0`.

<a id="tarea1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea1.cs#L2) | Habilita los tipos de `System`. |
| [3](Tarea1.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](Tarea1.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](Tarea1.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](Tarea1.cs#L8) | Define `class Bebida`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](Tarea1.cs#L10) | Guarda `""` en `nombreBebida`. |
| [11](Tarea1.cs#L11) | Guarda `0` en `precioBebida`. |
| [12](Tarea1.cs#L12) | Guarda `0` en `cantidadEnMaquina`. |

<a id="tarea1-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](Tarea1.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](Tarea1.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](Tarea1.cs#L18) | Guarda `Enumerable.Range(0, 5).Select(_ => new Bebida()).ToList()` en `bebidas`. |
| [19](Tarea1.cs#L19) | Guarda `0` en `opcion`. |
| [20](Tarea1.cs#L20) | Guarda `0` en `posicion`. |
| [21](Tarea1.cs#L21) | Guarda `0` en `i`. |
| [22](Tarea1.cs#L22) | Guarda `0` en `dinero`. |
| [23](Tarea1.cs#L23) | Guarda `0` en `cambio`. |
| [24](Tarea1.cs#L24) | Guarda `0` en `totalVentas`. |
| [26](Tarea1.cs#L26) | Guarda `"Botella de Agua"` en `bebidas[0].nombreBebida`. |
| [27](Tarea1.cs#L27) | Guarda `20.00` en `bebidas[0].precioBebida`. |
| [28](Tarea1.cs#L28) | Guarda `20` en `bebidas[0].cantidadEnMaquina`. |
| [29](Tarea1.cs#L29) | Guarda `"Coca Cola"` en `bebidas[1].nombreBebida`. |
| [30](Tarea1.cs#L30) | Guarda `25.00` en `bebidas[1].precioBebida`. |
| [31](Tarea1.cs#L31) | Guarda `20` en `bebidas[1].cantidadEnMaquina`. |
| [32](Tarea1.cs#L32) | Guarda `"Seven Up"` en `bebidas[2].nombreBebida`. |
| [33](Tarea1.cs#L33) | Guarda `25.00` en `bebidas[2].precioBebida`. |
| [34](Tarea1.cs#L34) | Guarda `20` en `bebidas[2].cantidadEnMaquina`. |
| [35](Tarea1.cs#L35) | Guarda `"Montain Dew"` en `bebidas[3].nombreBebida`. |
| [36](Tarea1.cs#L36) | Guarda `30.00` en `bebidas[3].precioBebida`. |
| [37](Tarea1.cs#L37) | Guarda `20` en `bebidas[3].cantidadEnMaquina`. |
| [38](Tarea1.cs#L38) | Guarda `"Jugo V8"` en `bebidas[4].nombreBebida`. |
| [39](Tarea1.cs#L39) | Guarda `50.00` en `bebidas[4].precioBebida`. |
| [40](Tarea1.cs#L40) | Guarda `20` en `bebidas[4].cantidadEnMaquina`. |
| [41](Tarea1.cs#L41) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [43](Tarea1.cs#L43) | Imprime `"\nMAQUINA DE BEBIDAS"`. |
| [44](Tarea1.cs#L44) | Imprime `"+--------+----------------------+----------+------------+"`. |
| [45](Tarea1.cs#L45) | Imprime `$"\| {"Opcion",-6} \| {"Bebida",-20} \| {"Precio",-8} \| {"Existencia",-10} \|"`. |
| [46](Tarea1.cs#L46) | Imprime `"+--------+----------------------+----------+------------+"`. |
| [47](Tarea1.cs#L47) | Guarda `0` en `i`. |
| [48](Tarea1.cs#L48) | Repite el bloque mientras `i < bebidas.Count` se cumple. |
| [50](Tarea1.cs#L50) | Imprime `$"\| {i + 1,-6} \| {bebidas[i].nombreBebida,-20} \| {bebidas[i].precioBebida,-8:F2} \| {bebidas[i].cantidadEn…`. |
| [51](Tarea1.cs#L51) | Incrementa `i` en una unidad. |
| [53](Tarea1.cs#L53) | Imprime `"+--------+----------------------+----------+------------+"`. |
| [54](Tarea1.cs#L54) | Imprime `"0. Salir"`. |
| [55](Tarea1.cs#L55) | Muestra sin cambiar de línea `"Seleccione una opcion: "`. |
| [56](Tarea1.cs#L56) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [57](Tarea1.cs#L57) | Repite el bloque mientras `(opcion < 0) \|\| (opcion > 5)` se cumple. |
| [59](Tarea1.cs#L59) | Muestra sin cambiar de línea `"Opcion invalida. Escriba de 0 a 5: "`. |
| [60](Tarea1.cs#L60) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [62](Tarea1.cs#L62) | Toma esta rama si `opcion != 0` se cumple. |
| [64](Tarea1.cs#L64) | Guarda `opcion - 1` en `posicion`. |
| [65](Tarea1.cs#L65) | Toma esta rama si `bebidas[posicion].cantidadEnMaquina == 0` se cumple. |
| [67](Tarea1.cs#L67) | Imprime `"Esta bebida esta agotada."`. |
| [69](Tarea1.cs#L69) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [71](Tarea1.cs#L71) | Imprime `$"Bebida seleccionada: {bebidas[posicion].nombreBebida}"`. |
| [72](Tarea1.cs#L72) | Muestra sin cambiar de línea `"Introduzca el monto de dinero: "`. |
| [73](Tarea1.cs#L73) | Lee el siguiente dato y lo convierte a número para `dinero`. |
| [74](Tarea1.cs#L74) | Repite el bloque mientras `(dinero < 20.00) \|\| (dinero < bebidas[posicion].precioBebida)` se cumple. |
| [76](Tarea1.cs#L76) | Toma esta rama si `dinero < 20.00` se cumple. |
| [78](Tarea1.cs#L78) | Imprime `"El monto debe ser de al menos 20.00."`. |
| [80](Tarea1.cs#L80) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [82](Tarea1.cs#L82) | Imprime `"El monto no alcanza para esta bebida."`. |
| [84](Tarea1.cs#L84) | Muestra sin cambiar de línea `"Introduzca nuevamente el monto: "`. |
| [85](Tarea1.cs#L85) | Lee el siguiente dato y lo convierte a número para `dinero`. |
| [87](Tarea1.cs#L87) | Guarda `dinero - bebidas[posicion].precioBebida` en `cambio`. |
| [88](Tarea1.cs#L88) | Decrementa `bebidas[posicion].cantidadEnMaquina` en una unidad. |
| [89](Tarea1.cs#L89) | Añade al valor anterior de `totalVentas` la expresión `bebidas[posicion].precioBebida`. |
| [90](Tarea1.cs#L90) | Imprime `$"Retire su bebida: {bebidas[posicion].nombreBebida}"`. |
| [91](Tarea1.cs#L91) | Imprime `$"Su cambio es: {cambio:F2}"`. |
| [95](Tarea1.cs#L95) | Repite el bloque mientras `opcion != 0` se cumple. |
| [96](Tarea1.cs#L96) | Imprime `$"\nTotal de dinero recaudado: {totalVentas:F2}"`. |
| [97](Tarea1.cs#L97) | Termina aquí la función y devuelve `0`. |

Líneas [100–110](Tarea1.cs#L100): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Tarea2.cs](Tarea2.cs)

Sigue los datos desde el mensaje «Empleado» hasta «Identificacion | Salario bruto».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Tarea2.cpp).

**Prueba:** comparación con C++. Entrada: `8 55 8 55 8 55 8 55 8 55 8 55 8 55`.

<a id="tarea2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea2.cs#L2) | Habilita los tipos de `System`. |
| [3](Tarea2.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](Tarea2.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](Tarea2.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="tarea2-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](Tarea2.cs#L8) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](Tarea2.cs#L10) | Fija el punto como separador decimal en la lectura y la impresión. |
| [11](Tarea2.cs#L11) | Guarda `7` en `CANTIDAD`. |
| [12](Tarea2.cs#L12) | Guarda `Enumerable.Repeat((long)(0), CANTIDAD).ToList()` en `empId`. |
| [13](Tarea2.cs#L13) | Guarda `Enumerable.Repeat((int)(0), CANTIDAD).ToList()` en `horas`. |
| [14](Tarea2.cs#L14) | Guarda `Enumerable.Repeat((double)(0), CANTIDAD).ToList()` en `tarifaPorHora`. |
| [15](Tarea2.cs#L15) | Guarda `Enumerable.Repeat((double)(0), CANTIDAD).ToList()` en `salarioBruto`. |
| [16](Tarea2.cs#L16) | Guarda `0` en `i`. |
| [18](Tarea2.cs#L18) | Guarda `5658845` en `empId[0]`. |
| [19](Tarea2.cs#L19) | Guarda `4520125` en `empId[1]`. |
| [20](Tarea2.cs#L20) | Guarda `7895122` en `empId[2]`. |
| [21](Tarea2.cs#L21) | Guarda `8777541` en `empId[3]`. |
| [22](Tarea2.cs#L22) | Guarda `8451277` en `empId[4]`. |
| [23](Tarea2.cs#L23) | Guarda `1302850` en `empId[5]`. |
| [24](Tarea2.cs#L24) | Guarda `7580489` en `empId[6]`. |
| [26](Tarea2.cs#L26) | Guarda `0` en `i`. |
| [27](Tarea2.cs#L27) | Repite el bloque mientras `i < CANTIDAD` se cumple. |
| [29](Tarea2.cs#L29) | Imprime `$"\nEmpleado: {empId[i]}"`. |
| [30](Tarea2.cs#L30) | Muestra sin cambiar de línea `"Horas trabajadas: "`. |
| [31](Tarea2.cs#L31) | Lee el siguiente dato y lo convierte a número para `horas[i]`. |
| [32](Tarea2.cs#L32) | Repite el bloque mientras `horas[i] < 0` se cumple. |
| [34](Tarea2.cs#L34) | Imprime `"Las horas no pueden ser negativas."`. |
| [35](Tarea2.cs#L35) | Muestra sin cambiar de línea `"Ingrese las horas nuevamente: "`. |
| [36](Tarea2.cs#L36) | Lee el siguiente dato y lo convierte a número para `horas[i]`. |
| [38](Tarea2.cs#L38) | Muestra sin cambiar de línea `"Tarifa por hora: "`. |
| [39](Tarea2.cs#L39) | Lee el siguiente dato y lo convierte a número para `tarifaPorHora[i]`. |
| [40](Tarea2.cs#L40) | Repite el bloque mientras `tarifaPorHora[i] < 50.00` se cumple. |
| [42](Tarea2.cs#L42) | Imprime `"La tarifa debe ser de al menos 50.00."`. |
| [43](Tarea2.cs#L43) | Muestra sin cambiar de línea `"Ingrese la tarifa nuevamente: "`. |
| [44](Tarea2.cs#L44) | Lee el siguiente dato y lo convierte a número para `tarifaPorHora[i]`. |
| [46](Tarea2.cs#L46) | Guarda `horas[i] * tarifaPorHora[i]` en `salarioBruto[i]`. |
| [47](Tarea2.cs#L47) | Incrementa `i` en una unidad. |
| [50](Tarea2.cs#L50) | Imprime `"\nSALARIOS DE LOS EMPLEADOS"`. |
| [51](Tarea2.cs#L51) | Imprime `"Identificacion \| Salario bruto"`. |
| [52](Tarea2.cs#L52) | Imprime `"-----------------------------"`. |
| [53](Tarea2.cs#L53) | Guarda `0` en `i`. |
| [54](Tarea2.cs#L54) | Repite el bloque mientras `i < CANTIDAD` se cumple. |
| [56](Tarea2.cs#L56) | Imprime `$"{empId[i]}        \| {salarioBruto[i]:F2}"`. |
| [57](Tarea2.cs#L57) | Incrementa `i` en una unidad. |
| [59](Tarea2.cs#L59) | Termina aquí la función y devuelve `0`. |

Líneas [62–72](Tarea2.cs#L62): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Tarea3.cs](Tarea3.cs)

Sigue los datos desde el mensaje «DATOS DEL MONO» hasta «Mayor cantidad ingerida por un mono en un dia».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Tarea3.cpp).

**Prueba:** comparación con C++. Entrada: `1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 21`.

<a id="tarea3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea3.cs#L2) | Habilita los tipos de `System`. |
| [3](Tarea3.cs#L3) | Habilita los tipos de `System.Linq`. |
| [5](Tarea3.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="tarea3-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](Tarea3.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](Tarea3.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](Tarea3.cs#L10) | Guarda `3` en `MONOS`. |
| [11](Tarea3.cs#L11) | Guarda `7` en `DIAS`. |
| [12](Tarea3.cs#L12) | Guarda `Enumerable.Range(0, MONOS).Select(_ => new double[DIAS]).ToArray()` en `comida`. |
| [13](Tarea3.cs#L13) | Guarda `0` en `totalComida`. |
| [14](Tarea3.cs#L14) | Guarda `0` en `promedioDiario`. |
| [15](Tarea3.cs#L15) | Guarda `0` en `menor`. |
| [16](Tarea3.cs#L16) | Guarda `0` en `mayor`. |
| [17](Tarea3.cs#L17) | Guarda `0` en `mono`. |
| [18](Tarea3.cs#L18) | Guarda `0` en `dia`. |
| [20](Tarea3.cs#L20) | Guarda `0` en `mono`. |
| [21](Tarea3.cs#L21) | Repite el bloque mientras `mono < MONOS` se cumple. |
| [23](Tarea3.cs#L23) | Imprime `$"\nDATOS DEL MONO {mono + 1}"`. |
| [24](Tarea3.cs#L24) | Guarda `0` en `dia`. |
| [25](Tarea3.cs#L25) | Repite el bloque mientras `dia < DIAS` se cumple. |
| [27](Tarea3.cs#L27) | Muestra sin cambiar de línea `$"Libras de comida del dia {dia + 1}: "`. |
| [28](Tarea3.cs#L28) | Lee el siguiente dato y lo convierte a número para `comida[mono][dia]`. |
| [29](Tarea3.cs#L29) | Repite el bloque mientras `comida[mono][dia] < 0` se cumple. |
| [31](Tarea3.cs#L31) | Imprime `"La cantidad no puede ser negativa."`. |
| [32](Tarea3.cs#L32) | Muestra sin cambiar de línea `"Ingrese nuevamente las libras: "`. |
| [33](Tarea3.cs#L33) | Lee el siguiente dato y lo convierte a número para `comida[mono][dia]`. |
| [35](Tarea3.cs#L35) | Incrementa `dia` en una unidad. |
| [37](Tarea3.cs#L37) | Incrementa `mono` en una unidad. |
| [40](Tarea3.cs#L40) | Guarda `comida[0][0]` en `menor`. |
| [41](Tarea3.cs#L41) | Guarda `comida[0][0]` en `mayor`. |
| [43](Tarea3.cs#L43) | Guarda `0` en `mono`. |
| [44](Tarea3.cs#L44) | Repite el bloque mientras `mono < MONOS` se cumple. |
| [46](Tarea3.cs#L46) | Guarda `0` en `dia`. |
| [47](Tarea3.cs#L47) | Repite el bloque mientras `dia < DIAS` se cumple. |
| [49](Tarea3.cs#L49) | Añade al valor anterior de `totalComida` la expresión `comida[mono][dia]`. |
| [50](Tarea3.cs#L50) | Toma esta rama si `comida[mono][dia] < menor` se cumple. |
| [52](Tarea3.cs#L52) | Guarda `comida[mono][dia]` en `menor`. |
| [54](Tarea3.cs#L54) | Toma esta rama si `comida[mono][dia] > mayor` se cumple. |
| [56](Tarea3.cs#L56) | Guarda `comida[mono][dia]` en `mayor`. |
| [58](Tarea3.cs#L58) | Incrementa `dia` en una unidad. |
| [60](Tarea3.cs#L60) | Incrementa `mono` en una unidad. |
| [63](Tarea3.cs#L63) | Guarda `totalComida / DIAS` en `promedioDiario`. |
| [64](Tarea3.cs#L64) | Imprime `"\nREPORTE DE ALIMENTACION"`. |
| [65](Tarea3.cs#L65) | Imprime `$"Promedio diario de los tres monos juntos: {promedioDiario:F2} libras"`. |
| [66](Tarea3.cs#L66) | Imprime `$"Menor cantidad ingerida por un mono en un dia: {menor:F2} libras"`. |
| [67](Tarea3.cs#L67) | Imprime `$"Mayor cantidad ingerida por un mono en un dia: {mayor:F2} libras"`. |
| [68](Tarea3.cs#L68) | Termina aquí la función y devuelve `0`. |

Líneas [71–81](Tarea3.cs#L71): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [tarea1otraforma.cs](tarea1otraforma.cs)

Sigue los datos desde el mensaje «MAQUINA DE BEBIDAS» hasta «Ganancias totales: $».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/tarea1otraforma.cpp).

**Prueba:** comparación con C++. Entrada: `1 25 0`.

<a id="tarea1otraforma-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](tarea1otraforma.cs#L2) | Habilita los tipos de `System`. |
| [3](tarea1otraforma.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](tarea1otraforma.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](tarea1otraforma.cs#L7) | Define `class Bebida`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](tarea1otraforma.cs#L9) | Guarda `""` en `nombreBebida`. |
| [10](tarea1otraforma.cs#L10) | Guarda `0` en `precioBebida`. |
| [11](tarea1otraforma.cs#L11) | Guarda `0` en `cantidadEnMaquina`. |
| [12](tarea1otraforma.cs#L12) | Al llamar a `Copiar`, evalúa `(Bebida)MemberwiseClone()`. |

<a id="tarea1otraforma-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](tarea1otraforma.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](tarea1otraforma.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](tarea1otraforma.cs#L18) | Guarda `new()` en `bebidas`. |
| [19](tarea1otraforma.cs#L19) | Guarda `new()` en `bebida`. |
| [20](tarea1otraforma.cs#L20) | Guarda `"Botella de Agua"` en `bebida.nombreBebida`. |
| [21](tarea1otraforma.cs#L21) | Guarda `20.00` en `bebida.precioBebida`. |
| [22](tarea1otraforma.cs#L22) | Guarda `20` en `bebida.cantidadEnMaquina`. |
| [23](tarea1otraforma.cs#L23) | Ejecuta `bebidas.Add(bebida.Copiar())` con los valores disponibles en este punto. |
| [24](tarea1otraforma.cs#L24) | Guarda `"Coca Cola"` en `bebida.nombreBebida`. |
| [25](tarea1otraforma.cs#L25) | Guarda `25.00` en `bebida.precioBebida`. |
| [26](tarea1otraforma.cs#L26) | Guarda `20` en `bebida.cantidadEnMaquina`. |
| [27](tarea1otraforma.cs#L27) | Ejecuta `bebidas.Add(bebida.Copiar())` con los valores disponibles en este punto. |
| [28](tarea1otraforma.cs#L28) | Guarda `"Seven Up"` en `bebida.nombreBebida`. |
| [29](tarea1otraforma.cs#L29) | Guarda `25.00` en `bebida.precioBebida`. |
| [30](tarea1otraforma.cs#L30) | Guarda `20` en `bebida.cantidadEnMaquina`. |
| [31](tarea1otraforma.cs#L31) | Ejecuta `bebidas.Add(bebida.Copiar())` con los valores disponibles en este punto. |
| [32](tarea1otraforma.cs#L32) | Guarda `"Mountain Dew"` en `bebida.nombreBebida`. |
| [33](tarea1otraforma.cs#L33) | Guarda `30.00` en `bebida.precioBebida`. |
| [34](tarea1otraforma.cs#L34) | Guarda `20` en `bebida.cantidadEnMaquina`. |
| [35](tarea1otraforma.cs#L35) | Ejecuta `bebidas.Add(bebida.Copiar())` con los valores disponibles en este punto. |
| [36](tarea1otraforma.cs#L36) | Guarda `"Jugo V8"` en `bebida.nombreBebida`. |
| [37](tarea1otraforma.cs#L37) | Guarda `50.00` en `bebida.precioBebida`. |
| [38](tarea1otraforma.cs#L38) | Guarda `20` en `bebida.cantidadEnMaquina`. |
| [39](tarea1otraforma.cs#L39) | Ejecuta `bebidas.Add(bebida.Copiar())` con los valores disponibles en este punto. |
| [40](tarea1otraforma.cs#L40) | Guarda `0` en `opcion`. |
| [41](tarea1otraforma.cs#L41) | Guarda `0` en `dinero`. |
| [42](tarea1otraforma.cs#L42) | Guarda `0` en `cambio`. |
| [43](tarea1otraforma.cs#L43) | Guarda `0.00` en `ganancias`. |
| [44](tarea1otraforma.cs#L44) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [46](tarea1otraforma.cs#L46) | Imprime `"\nMAQUINA DE BEBIDAS"`. |
| [47](tarea1otraforma.cs#L47) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < bebidas.Count; i++`. |
| [49](tarea1otraforma.cs#L49) | Imprime `$"{i + 1}. {bebidas[i].nombreBebida} Precio: ${bebidas[i].precioBebida:g6} Existencia: {bebidas[i].cantid…`. |
| [51](tarea1otraforma.cs#L51) | Imprime `"0. Salir"`. |
| [52](tarea1otraforma.cs#L52) | Muestra sin cambiar de línea `"Seleccione una bebida: "`. |
| [53](tarea1otraforma.cs#L53) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [54](tarea1otraforma.cs#L54) | Toma esta rama si `(opcion >= 1) && (opcion <= bebidas.Count)` se cumple. |
| [56](tarea1otraforma.cs#L56) | Guarda `opcion - 1` en `indice`. |
| [57](tarea1otraforma.cs#L57) | Toma esta rama si `bebidas[indice].cantidadEnMaquina > 0` se cumple. |
| [59](tarea1otraforma.cs#L59) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [61](tarea1otraforma.cs#L61) | Muestra sin cambiar de línea `"Introduzca el dinero (minimo $20.00): "`. |
| [62](tarea1otraforma.cs#L62) | Lee el siguiente dato y lo convierte a número para `dinero`. |
| [63](tarea1otraforma.cs#L63) | Toma esta rama si `dinero < 20.00` se cumple. |
| [65](tarea1otraforma.cs#L65) | Imprime `"El dinero no puede ser menor de $20.00."`. |
| [67](tarea1otraforma.cs#L67) | Toma esta rama si `if (dinero < bebidas[indice].precioBebida)` se cumple. |
| [69](tarea1otraforma.cs#L69) | Imprime `"El dinero no es suficiente para la bebida."`. |
| [72](tarea1otraforma.cs#L72) | Repite el bloque mientras `(dinero < 20.00) \|\| (dinero < bebidas[indice].precioBebida)` se cumple. |
| [73](tarea1otraforma.cs#L73) | Guarda `dinero - bebidas[indice].precioBebida` en `cambio`. |
| [74](tarea1otraforma.cs#L74) | Imprime `$"Bebida seleccionada: {bebidas[indice].nombreBebida}"`. |
| [75](tarea1otraforma.cs#L75) | Imprime `$"Cambio: ${cambio:g6}"`. |
| [76](tarea1otraforma.cs#L76) | Decrementa `bebidas[indice].cantidadEnMaquina` en una unidad. |
| [77](tarea1otraforma.cs#L77) | Guarda `ganancias + bebidas[indice].precioBebida` en `ganancias`. |
| [79](tarea1otraforma.cs#L79) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [81](tarea1otraforma.cs#L81) | Imprime `"Esta bebida esta agotada."`. |
| [84](tarea1otraforma.cs#L84) | Toma esta rama si `if (opcion != 0)` se cumple. |
| [86](tarea1otraforma.cs#L86) | Imprime `"Opcion no valida."`. |
| [89](tarea1otraforma.cs#L89) | Repite el bloque mientras `opcion != 0` se cumple. |
| [90](tarea1otraforma.cs#L90) | Imprime `$"Ganancias totales: ${ganancias:g6}"`. |
| [91](tarea1otraforma.cs#L91) | Termina aquí la función y devuelve `0`. |

Líneas [94–104](tarea1otraforma.cs#L94): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).
