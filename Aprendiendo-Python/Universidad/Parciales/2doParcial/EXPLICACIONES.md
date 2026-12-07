# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [2doParcialcorregido.py](2doParcialcorregido.py)

Sigue mostrarNegocio, mostrarMenu, entregarPedido en el programa y observa la salida «Seleccione una opcion (1-5)».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/2doParcial/2doParcialcorregido.cpp).

**Prueba:** comparación con C++. Entrada: `2`.

<a id="2doparcialcorregido-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](2doParcialcorregido.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

Líneas [4–12](2doParcialcorregido.py#L4): `def main():`. Las instrucciones se repiten en [AccMashEtapa1.py, desde la línea 4](../../ExamenFinal/Versiones/AccMashEtapa1.py#L4); [leer la explicación línea por línea](../../ExamenFinal/Versiones/EXPLICACIONES.md#accmashetapa1-l4).

<a id="2doparcialcorregido-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](2doParcialcorregido.py#L13) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](2doParcialcorregido.py#L14) | Imprime `"==============================================================="`. |
| [15](2doParcialcorregido.py#L15) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [16](2doParcialcorregido.py#L16) | Imprime `"                     Tu perfumeria preferida"`. |
| [17](2doParcialcorregido.py#L17) | Imprime `"==============================================================="`. |

Líneas [19–30](2doParcialcorregido.py#L19): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa1.py, desde la línea 19](../../ExamenFinal/Versiones/AccMashEtapa1.py#L19); [leer la explicación línea por línea](../../ExamenFinal/Versiones/EXPLICACIONES.md#accmashetapa1-l19).

Líneas [31–44](2doParcialcorregido.py#L31): `def entregarPedido(opcion):`. Las instrucciones se repiten en [AccMashEtapa1.py, desde la línea 31](../../ExamenFinal/Versiones/AccMashEtapa1.py#L31); [leer la explicación línea por línea](../../ExamenFinal/Versiones/EXPLICACIONES.md#accmashetapa1-l31).

<a id="2doparcialcorregido-l45"></a>

| Línea | Qué hace |
|---:|---|
| [45](2doParcialcorregido.py#L45) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [46](2doParcialcorregido.py#L46) | Termina aquí la función y devuelve `next(palabras)`. |
| [48](2doParcialcorregido.py#L48) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="2doparcialcorregido-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](2doParcialcorregido.py#L50) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [51](2doParcialcorregido.py#L51) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Examen2doParcial.py](Examen2doParcial.py)

Este fue el que yo hice en el aula, pero tuve que corregir varias cosas y abajo esta el otro.
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/2doParcial/Examen2doParcial.cpp).

**Prueba:** comparación con C++. Entrada: `1`.

<a id="examen2doparcial-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Examen2doParcial.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](Examen2doParcial.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](Examen2doParcial.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="examen2doparcial-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Examen2doParcial.py#L6) | Define `class Perfumes`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](Examen2doParcial.py#L7) | Guarda `""` en `str`. |
| [8](Examen2doParcial.py#L8) | Guarda `0.0` en `float`. |

<a id="examen2doparcial-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](Examen2doParcial.py#L10) | Define `NombredeNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [11](Examen2doParcial.py#L11) | Imprime `"Accesorios Mashiaj: tu perfumeria preferida"`. |

<a id="examen2doparcial-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](Examen2doParcial.py#L13) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](Examen2doParcial.py#L14) | Guarda `[Perfumes() for _ in range(5)]` en `perfume`. |
| [15](Examen2doParcial.py#L15) | Guarda `0` en `opcion`. |
| [16](Examen2doParcial.py#L16) | Guarda `0` en `i`. |
| [18](Examen2doParcial.py#L18) | Guarda `"One Million 3.4 oz"` en `perfume[0].nombrePerfume`. |
| [19](Examen2doParcial.py#L19) | Guarda `5000` en `perfume[0].precioPerfume`. |
| [20](Examen2doParcial.py#L20) | Guarda `"Armari Aqua di Gio 3.4 oz"` en `perfume[1].nombrePerfume`. |
| [21](Examen2doParcial.py#L21) | Guarda `7500` en `perfume[1].precioPerfume`. |
| [22](Examen2doParcial.py#L22) | Guarda `"Dolce Gabanna Light blue 4.2 oz"` en `perfume[2].nombrePerfume`. |
| [23](Examen2doParcial.py#L23) | Guarda `4200` en `perfume[2].precioPerfume`. |
| [24](Examen2doParcial.py#L24) | Guarda `"Nautica Voyage 3.4 oz"` en `perfume[3].nombrePerfume`. |
| [25](Examen2doParcial.py#L25) | Guarda `2500` en `perfume[3].precioPerfume`. |
| [26](Examen2doParcial.py#L26) | Guarda `"Valentino Born in roma 3.4 oz"` en `perfume[4].nombrePerfume`. |
| [27](Examen2doParcial.py#L27) | Guarda `6500` en `perfume[4].precioPerfume`. |
| [28](Examen2doParcial.py#L28) | Imprime `"\nBienvenidos a"`. |
| [29](Examen2doParcial.py#L29) | Ejecuta `NombredeNegocio()` con los valores disponibles en este punto. |
| [30](Examen2doParcial.py#L30) | Imprime `"+-------------------------------------------------------------+"`. |
| [31](Examen2doParcial.py#L31) | Imprime `f"\|  {"Opcion  ":<6}\| {"        Perfume":<40}\| {" Precio":<8}"`. |
| [32](Examen2doParcial.py#L32) | Imprime `"+-------------------------------------------------------------+"`. |
| [33](Examen2doParcial.py#L33) | Guarda `0` en `i`. |
| [34](Examen2doParcial.py#L34) | Repite el bloque mientras `i < len(perfume)` se cumple. |
| [35](Examen2doParcial.py#L35) | Imprime `f"\| {i + 1:<8} \| {perfume[i].nombrePerfume:<40} \| {perfume[i].precioPerfume:<8.2f} \|"`. |
| [36](Examen2doParcial.py#L36) | Añade al valor anterior de `i` la expresión `1`. |
| [37](Examen2doParcial.py#L37) | Imprime `"+----------+-----------------------------------------------------+"`. |
| [38](Examen2doParcial.py#L38) | Muestra sin cambiar de línea `"\n\nSeleccione Una Opcion (1, 2, 3, 4, 5,): "`. |
| [39](Examen2doParcial.py#L39) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [40](Examen2doParcial.py#L40) | Toma esta rama si `opcion == 1` se cumple. |
| [41](Examen2doParcial.py#L41) | Imprime `"\nAqui esta su perfume: One Million 3.4 oz"`. |
| [42](Examen2doParcial.py#L42) | Toma esta rama si `opcion == 2` se cumple. |
| [43](Examen2doParcial.py#L43) | Imprime `"\nAqui esta su perfume: Armari Aqua di Gio 3.4 oz"`. |
| [44](Examen2doParcial.py#L44) | Toma esta rama si `opcion == 3` se cumple. |
| [45](Examen2doParcial.py#L45) | Imprime `"\nAqui esta su perfume: Dolce Gabanna Light blue 4.2 oz"`. |
| [46](Examen2doParcial.py#L46) | Toma esta rama si `opcion == 4` se cumple. |
| [47](Examen2doParcial.py#L47) | Imprime `"\nAqui esta su perfume: Nautica Voyage 3.4 oz"`. |
| [48](Examen2doParcial.py#L48) | Toma esta rama si `opcion == 5` se cumple. |
| [49](Examen2doParcial.py#L49) | Imprime `"\nAqui esta su perfume: Valentino Born in roma 3.4 oz"`. |
| [50](Examen2doParcial.py#L50) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [51](Examen2doParcial.py#L51) | Imprime `f"\npor favor Presta Atencion a lo que haces: {opcion} NO ESTA ENTRE ESTOS NUMEROS (1,2,3,4,5,)"`. |
| [52](Examen2doParcial.py#L52) | Termina aquí la función y devuelve `0`. |

<a id="examen2doparcial-l54"></a>

| Línea | Qué hace |
|---:|---|
| [54](Examen2doParcial.py#L54) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [55](Examen2doParcial.py#L55) | Termina aquí la función y devuelve `next(palabras)`. |
| [57](Examen2doParcial.py#L57) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="examen2doparcial-l59"></a>

| Línea | Qué hace |
|---:|---|
| [59](Examen2doParcial.py#L59) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [60](Examen2doParcial.py#L60) | Ejecuta el programa principal y entrega su código de salida al sistema. |
