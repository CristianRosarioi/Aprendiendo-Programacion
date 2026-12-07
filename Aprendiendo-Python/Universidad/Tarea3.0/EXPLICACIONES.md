# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [tarea1.py](tarea1.py)

Sigue los datos desde el mensaje «Ingrese un texto» hasta «Alfanumericos (letras y digitos)».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/tarea1.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz 123!`.

<a id="tarea1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](tarea1.py#L2) | Carga `import string` para usar sus funciones o tipos en este archivo. |
| [4](tarea1.py#L4) | Guarda `""` en `texto`. |
| [5](tarea1.py#L5) | Guarda `0` en `mayusculas`. |
| [6](tarea1.py#L6) | Guarda `0` en `minusculas`. |
| [7](tarea1.py#L7) | Guarda `0` en `digitos`. |
| [8](tarea1.py#L8) | Guarda `0` en `puntuacion`. |
| [9](tarea1.py#L9) | Guarda `0` en `alfanumericos`. |
| [10](tarea1.py#L10) | Guarda `0` en `i`. |
| [11](tarea1.py#L11) | Guarda `""` en `caracter`. |

<a id="tarea1-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](tarea1.py#L13) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](tarea1.py#L14) | Las asignaciones actualizan `alfanumericos, caracter, digitos, i, mayusculas, minusculas, puntuacion` del módulo y no crean otra variable local. |
| [15](tarea1.py#L15) | Muestra sin cambiar de línea `"Ingrese un texto: "`. |
| [16](tarea1.py#L16) | Lee una línea completa para `texto`. |
| [17](tarea1.py#L17) | Guarda `0` en `i`. |
| [18](tarea1.py#L18) | Repite el bloque mientras `i < len(texto)` se cumple. |
| [19](tarea1.py#L19) | Guarda `texto[i]` en `caracter`. |
| [20](tarea1.py#L20) | Toma esta rama si `caracter.isupper()` se cumple. |
| [21](tarea1.py#L21) | Añade al valor anterior de `mayusculas` la expresión `1`. |
| [22](tarea1.py#L22) | Toma esta rama si `caracter.islower()` se cumple. |
| [23](tarea1.py#L23) | Añade al valor anterior de `minusculas` la expresión `1`. |
| [24](tarea1.py#L24) | Toma esta rama si `caracter.isdigit()` se cumple. |
| [25](tarea1.py#L25) | Añade al valor anterior de `digitos` la expresión `1`. |
| [26](tarea1.py#L26) | Toma esta rama si `caracter in string.punctuation` se cumple. |
| [27](tarea1.py#L27) | Añade al valor anterior de `puntuacion` la expresión `1`. |
| [28](tarea1.py#L28) | Toma esta rama si `caracter.isalnum()` se cumple. |
| [29](tarea1.py#L29) | Añade al valor anterior de `alfanumericos` la expresión `1`. |
| [30](tarea1.py#L30) | Añade al valor anterior de `i` la expresión `1`. |
| [31](tarea1.py#L31) | Imprime `f"Mayusculas: {mayusculas}"`. |
| [32](tarea1.py#L32) | Imprime `f"Minusculas: {minusculas}"`. |
| [33](tarea1.py#L33) | Imprime `f"Digitos: {digitos}"`. |
| [34](tarea1.py#L34) | Imprime `f"Signos de puntuacion: {puntuacion}"`. |
| [35](tarea1.py#L35) | Imprime `f"Alfanumericos (letras y digitos): {alfanumericos}"`. |
| [36](tarea1.py#L36) | Termina aquí la función y devuelve `0`. |

<a id="tarea1-l38"></a>

| Línea | Qué hace |
|---:|---|
| [38](tarea1.py#L38) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [39](tarea1.py#L39) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [tarea2.py](tarea2.py)

Sigue los datos desde el mensaje «Ingrese su nombre y apellido».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/tarea2.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="tarea2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](tarea2.py#L2) | Guarda `""` en `nombreCompleto`. |
| [3](tarea2.py#L3) | Guarda `0` en `letra`. |

<a id="tarea2-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](tarea2.py#L5) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](tarea2.py#L6) | Las asignaciones actualizan `letra` del módulo y no crean otra variable local. |
| [7](tarea2.py#L7) | Muestra sin cambiar de línea `"Ingrese su nombre y apellido: "`. |
| [8](tarea2.py#L8) | Lee una línea completa para `nombreCompleto`. |
| [9](tarea2.py#L9) | Guarda `0` en `letra`. |
| [10](tarea2.py#L10) | Repite el bloque mientras `letra != len(nombreCompleto)` se cumple. |
| [11](tarea2.py#L11) | Imprime `f"{nombreCompleto[letra]}"`. |
| [12](tarea2.py#L12) | Añade al valor anterior de `letra` la expresión `1`. |
| [13](tarea2.py#L13) | Termina aquí la función y devuelve `0`. |

<a id="tarea2-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](tarea2.py#L15) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [16](tarea2.py#L16) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [tarea3.py](tarea3.py)

Sigue los datos desde el mensaje «Numero de factura» hasta «Monto neto».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/tarea3.cpp).

**Prueba:** comparación con C++. Entrada: `10 ↵ Ana Ruiz ↵ 01/01/2025 ↵ 125.50`.

<a id="tarea3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](tarea3.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](tarea3.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](tarea3.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="tarea3-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](tarea3.py#L6) | Define `class Factura`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](tarea3.py#L7) | Guarda `0` en `int`. |
| [8](tarea3.py#L8) | Guarda `""` en `str`. |
| [9](tarea3.py#L9) | Guarda `""` en `str`. |
| [10](tarea3.py#L10) | Guarda `0.0` en `float`. |
| [11](tarea3.py#L11) | Guarda `0.0` en `float`. |
| [12](tarea3.py#L12) | Guarda `0.0` en `float`. |
| [14](tarea3.py#L14) | Guarda `Factura()` en `factura`. |

<a id="tarea3-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](tarea3.py#L16) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](tarea3.py#L17) | Muestra sin cambiar de línea `"Numero de factura: "`. |
| [18](tarea3.py#L18) | Lee el siguiente dato y lo convierte a número para `factura.factNumero`. |
| [19](tarea3.py#L19) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [20](tarea3.py#L20) | Muestra sin cambiar de línea `"Cliente: "`. |
| [21](tarea3.py#L21) | Lee una línea completa para `factura.factCliente`. |
| [22](tarea3.py#L22) | Muestra sin cambiar de línea `"Fecha: "`. |
| [23](tarea3.py#L23) | Lee una línea completa para `factura.factFecha`. |
| [24](tarea3.py#L24) | Muestra sin cambiar de línea `"Monto bruto: "`. |
| [25](tarea3.py#L25) | Lee el siguiente dato y lo convierte a número para `factura.factMonto`. |
| [26](tarea3.py#L26) | Toma esta rama si `factura.factMonto >= 50000` se cumple. |
| [27](tarea3.py#L27) | Guarda `factura.factMonto * 0.14` en `factura.factDescuento`. |
| [28](tarea3.py#L28) | Toma esta rama si `factura.factMonto >= 30000` se cumple. |
| [29](tarea3.py#L29) | Guarda `factura.factMonto * 0.10` en `factura.factDescuento`. |
| [30](tarea3.py#L30) | Toma esta rama si `factura.factMonto >= 20000` se cumple. |
| [31](tarea3.py#L31) | Guarda `factura.factMonto * 0.07` en `factura.factDescuento`. |
| [32](tarea3.py#L32) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [33](tarea3.py#L33) | Guarda `0` en `factura.factDescuento`. |
| [34](tarea3.py#L34) | Guarda `factura.factMonto - factura.factDescuento` en `factura.factNeto`. |
| [35](tarea3.py#L35) | Imprime `"\nDatos de la factura:"`. |
| [36](tarea3.py#L36) | Imprime `f"Numero: {factura.factNumero}"`. |
| [37](tarea3.py#L37) | Imprime `f"Cliente: {factura.factCliente}"`. |
| [38](tarea3.py#L38) | Imprime `f"Fecha: {factura.factFecha}"`. |
| [39](tarea3.py#L39) | Imprime `f"Monto bruto: {factura.factMonto:.2f}"`. |
| [40](tarea3.py#L40) | Imprime `f"Descuento: {factura.factDescuento:.2f}"`. |
| [41](tarea3.py#L41) | Imprime `f"Monto neto: {factura.factNeto:.2f}"`. |
| [42](tarea3.py#L42) | Termina aquí la función y devuelve `0`. |
| [45](tarea3.py#L45) | Guarda `""` en `pendiente`. |

Líneas [47–53](tarea3.py#L47): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [54–61](tarea3.py#L54): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [62–71](tarea3.py#L62): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [72–78](tarea3.py#L72): `def leer_linea_consola():`. Las instrucciones se repiten en [ej0.py, desde la línea 236](../ExamenFinal/ej0.py#L236); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#ej0-l236).

<a id="tarea3-l79"></a>

| Línea | Qué hace |
|---:|---|
| [79](tarea3.py#L79) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [80](tarea3.py#L80) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [tareaenaula.py](tareaenaula.py)

Sigue los datos desde el mensaje «Cuantos anos tienes?» hasta «Sabias que tu nombre tiene».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/tareaenaula.cpp).

**Prueba:** comparación con C++. Entrada: `21 ↵ Ana ↵ F`.

<a id="tareaenaula-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](tareaenaula.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [4](tareaenaula.py#L4) | Guarda `0` en `edad`. |
| [5](tareaenaula.py#L5) | Guarda `""` en `nombre`. |
| [6](tareaenaula.py#L6) | Guarda `""` en `sexo`. |
| [7](tareaenaula.py#L7) | Guarda `""` en `vocal`. |
| [8](tareaenaula.py#L8) | Guarda `""` en `letra`. |
| [9](tareaenaula.py#L9) | Guarda `0` en `i`. |
| [10](tareaenaula.py#L10) | Guarda `0` en `cantidad`. |

<a id="tareaenaula-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](tareaenaula.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](tareaenaula.py#L13) | Las asignaciones actualizan `cantidad, edad, i, letra, sexo, vocal` del módulo y no crean otra variable local. |
| [14](tareaenaula.py#L14) | Muestra sin cambiar de línea `"Cuantos anos tienes? "`. |
| [15](tareaenaula.py#L15) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [16](tareaenaula.py#L16) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [17](tareaenaula.py#L17) | Muestra sin cambiar de línea `"Cual es tu nombre completo? "`. |
| [18](tareaenaula.py#L18) | Lee una línea completa para `nombre`. |
| [19](tareaenaula.py#L19) | Muestra sin cambiar de línea `"Cual es tu sexo? [F o M] "`. |
| [20](tareaenaula.py#L20) | Lee el siguiente dato para `sexo`. |
| [21](tareaenaula.py#L21) | Toma esta rama si `sexo == 'F') or (sexo == 'f'` se cumple. |
| [22](tareaenaula.py#L22) | Toma esta rama si `edad >= 18` se cumple. |
| [23](tareaenaula.py#L23) | Guarda `'i'` en `vocal`. |
| [24](tareaenaula.py#L24) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [25](tareaenaula.py#L25) | Guarda `'a'` en `vocal`. |
| [26](tareaenaula.py#L26) | Toma esta rama si `sexo == 'M') or (sexo == 'm'` se cumple. |
| [27](tareaenaula.py#L27) | Toma esta rama si `edad >= 18` se cumple. |
| [28](tareaenaula.py#L28) | Guarda `'e'` en `vocal`. |
| [29](tareaenaula.py#L29) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [30](tareaenaula.py#L30) | Guarda `'o'` en `vocal`. |
| [31](tareaenaula.py#L31) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [32](tareaenaula.py#L32) | Imprime `"Sexo no valido. Escriba F o M."`. |
| [33](tareaenaula.py#L33) | Termina aquí la función y devuelve `0`. |
| [34](tareaenaula.py#L34) | Guarda `0` en `i`. |
| [35](tareaenaula.py#L35) | Repite el bloque mientras `i < len(nombre)` se cumple. |
| [36](tareaenaula.py#L36) | Guarda `nombre[i]` en `letra`. |
| [37](tareaenaula.py#L37) | Toma esta rama si `letra.lower() == vocal` se cumple. |
| [38](tareaenaula.py#L38) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [39](tareaenaula.py#L39) | Añade al valor anterior de `i` la expresión `1`. |
| [40](tareaenaula.py#L40) | Imprime `f"Sabias que tu nombre tiene {cantidad} letras '{vocal}'?"`. |
| [41](tareaenaula.py#L41) | Termina aquí la función y devuelve `0`. |
| [44](tareaenaula.py#L44) | Guarda `""` en `pendiente`. |

Líneas [46–52](tareaenaula.py#L46): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [53–60](tareaenaula.py#L53): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [61–70](tareaenaula.py#L61): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [71–77](tareaenaula.py#L71): `def leer_linea_consola():`. Las instrucciones se repiten en [ej0.py, desde la línea 236](../ExamenFinal/ej0.py#L236); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#ej0-l236).

<a id="tareaenaula-l78"></a>

| Línea | Qué hace |
|---:|---|
| [78](tareaenaula.py#L78) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [79](tareaenaula.py#L79) | Ejecuta el programa principal y entrega su código de salida al sistema. |
