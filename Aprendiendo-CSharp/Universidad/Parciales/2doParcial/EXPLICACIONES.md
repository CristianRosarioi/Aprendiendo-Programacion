# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [2doParcialcorregido.cs](2doParcialcorregido.cs)

Sigue mostrarNegocio, mostrarMenu, entregarPedido en el programa y observa la salida «Seleccione una opcion (1-5)».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/2doParcial/2doParcialcorregido.cpp).

**Prueba:** comparación con C++. Entrada: `2`.

<a id="2doparcialcorregido-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](2doParcialcorregido.cs#L2) | Habilita los tipos de `System`. |
| [4](2doParcialcorregido.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

Líneas [6–17](2doParcialcorregido.cs#L6): `static int Main()`. Las instrucciones se repiten en [AccMashEtapa1.cs, desde la línea 6](../../ExamenFinal/Versiones/AccMashEtapa1.cs#L6); [leer la explicación línea por línea](../../ExamenFinal/Versiones/EXPLICACIONES.md#accmashetapa1-l6).

Líneas [18–25](2doParcialcorregido.cs#L18): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../ExamenFinal/AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l258).

Líneas [26–39](2doParcialcorregido.cs#L26): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa1.cs, desde la línea 26](../../ExamenFinal/Versiones/AccMashEtapa1.cs#L26); [leer la explicación línea por línea](../../ExamenFinal/Versiones/EXPLICACIONES.md#accmashetapa1-l26).

Líneas [40–67](2doParcialcorregido.cs#L40): `static void entregarPedido(int opcion)`. Las instrucciones se repiten en [AccMashEtapa1.cs, desde la línea 40](../../ExamenFinal/Versiones/AccMashEtapa1.cs#L40); [leer la explicación línea por línea](../../ExamenFinal/Versiones/EXPLICACIONES.md#accmashetapa1-l40).

Líneas [68–78](2doParcialcorregido.cs#L68): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Examen2doParcial.cs](Examen2doParcial.cs)

Este fue el que yo hice en el aula, pero tuve que corregir varias cosas y abajo esta el otro.
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Parciales/2doParcial/Examen2doParcial.cpp).

**Prueba:** comparación con C++. Entrada: `1`.

<a id="examen2doparcial-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Examen2doParcial.cs#L2) | Habilita los tipos de `System`. |
| [3](Examen2doParcial.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](Examen2doParcial.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](Examen2doParcial.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](Examen2doParcial.cs#L8) | Define `class Perfumes`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](Examen2doParcial.cs#L10) | Guarda `""` en `nombrePerfume`. |
| [11](Examen2doParcial.cs#L11) | Guarda `0` en `precioPerfume`. |

<a id="examen2doparcial-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](Examen2doParcial.cs#L14) | Define `NombredeNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](Examen2doParcial.cs#L16) | Imprime `"Accesorios Mashiaj: tu perfumeria preferida"`. |

<a id="examen2doparcial-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](Examen2doParcial.cs#L19) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [21](Examen2doParcial.cs#L21) | Fija el punto como separador decimal en la lectura y la impresión. |
| [22](Examen2doParcial.cs#L22) | Guarda `Enumerable.Range(0, 5).Select(_ => new Perfumes()).ToList()` en `perfume`. |
| [23](Examen2doParcial.cs#L23) | Guarda `0` en `opcion`. |
| [24](Examen2doParcial.cs#L24) | Guarda `0` en `i`. |
| [26](Examen2doParcial.cs#L26) | Guarda `"One Million 3.4 oz"` en `perfume[0].nombrePerfume`. |
| [27](Examen2doParcial.cs#L27) | Guarda `5000` en `perfume[0].precioPerfume`. |
| [28](Examen2doParcial.cs#L28) | Guarda `"Armari Aqua di Gio 3.4 oz"` en `perfume[1].nombrePerfume`. |
| [29](Examen2doParcial.cs#L29) | Guarda `7500` en `perfume[1].precioPerfume`. |
| [30](Examen2doParcial.cs#L30) | Guarda `"Dolce Gabanna Light blue 4.2 oz"` en `perfume[2].nombrePerfume`. |
| [31](Examen2doParcial.cs#L31) | Guarda `4200` en `perfume[2].precioPerfume`. |
| [32](Examen2doParcial.cs#L32) | Guarda `"Nautica Voyage 3.4 oz"` en `perfume[3].nombrePerfume`. |
| [33](Examen2doParcial.cs#L33) | Guarda `2500` en `perfume[3].precioPerfume`. |
| [34](Examen2doParcial.cs#L34) | Guarda `"Valentino Born in roma 3.4 oz"` en `perfume[4].nombrePerfume`. |
| [35](Examen2doParcial.cs#L35) | Guarda `6500` en `perfume[4].precioPerfume`. |
| [36](Examen2doParcial.cs#L36) | Imprime `"\nBienvenidos a"`. |
| [37](Examen2doParcial.cs#L37) | Ejecuta `NombredeNegocio()` con los valores disponibles en este punto. |
| [38](Examen2doParcial.cs#L38) | Imprime `"+-------------------------------------------------------------+"`. |
| [39](Examen2doParcial.cs#L39) | Imprime `$"\|  {"Opcion  ",-6}\| {"        Perfume",-40}\| {" Precio",-8}"`. |
| [40](Examen2doParcial.cs#L40) | Imprime `"+-------------------------------------------------------------+"`. |
| [41](Examen2doParcial.cs#L41) | Guarda `0` en `i`. |
| [42](Examen2doParcial.cs#L42) | Repite el bloque mientras `i < perfume.Count` se cumple. |
| [44](Examen2doParcial.cs#L44) | Imprime `$"\| {i + 1,-8} \| {perfume[i].nombrePerfume,-40} \| {perfume[i].precioPerfume,-8:F2} \|"`. |
| [45](Examen2doParcial.cs#L45) | Incrementa `i` en una unidad. |
| [47](Examen2doParcial.cs#L47) | Imprime `"+----------+-----------------------------------------------------+"`. |
| [48](Examen2doParcial.cs#L48) | Muestra sin cambiar de línea `"\n\nSeleccione Una Opcion (1, 2, 3, 4, 5,): "`. |
| [49](Examen2doParcial.cs#L49) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [50](Examen2doParcial.cs#L50) | Toma esta rama si `opcion == 1` se cumple. |
| [52](Examen2doParcial.cs#L52) | Imprime `"\nAqui esta su perfume: One Million 3.4 oz"`. |
| [54](Examen2doParcial.cs#L54) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [56](Examen2doParcial.cs#L56) | Imprime `"\nAqui esta su perfume: Armari Aqua di Gio 3.4 oz"`. |
| [58](Examen2doParcial.cs#L58) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [60](Examen2doParcial.cs#L60) | Imprime `"\nAqui esta su perfume: Dolce Gabanna Light blue 4.2 oz"`. |
| [62](Examen2doParcial.cs#L62) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [64](Examen2doParcial.cs#L64) | Imprime `"\nAqui esta su perfume: Nautica Voyage 3.4 oz"`. |
| [66](Examen2doParcial.cs#L66) | Toma esta rama si `if (opcion == 5)` se cumple. |
| [68](Examen2doParcial.cs#L68) | Imprime `"\nAqui esta su perfume: Valentino Born in roma 3.4 oz"`. |
| [70](Examen2doParcial.cs#L70) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [72](Examen2doParcial.cs#L72) | Imprime `$"\npor favor Presta Atencion a lo que haces: {opcion} NO ESTA ENTRE ESTOS NUMEROS (1,2,3,4,5,)"`. |
| [74](Examen2doParcial.cs#L74) | Termina aquí la función y devuelve `0`. |

Líneas [77–87](Examen2doParcial.cs#L77): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).
