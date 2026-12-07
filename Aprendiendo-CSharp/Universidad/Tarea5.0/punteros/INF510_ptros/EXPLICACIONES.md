# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [ptro0.cs](ptro0.cs)

Práctica ptro0: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/punteros/INF510_ptros/ptro0.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ptro0-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ptro0.cs#L2) | Habilita los tipos de `System`. |
| [4](ptro0.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ptro0-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](ptro0.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](ptro0.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](ptro0.cs#L9) | Guarda `new float[] { (float)(1.234) }` en `x`. |
| [10](ptro0.cs#L10) | Guarda `x` en `py`. |
| [12](ptro0.cs#L12) | Guarda `Array.Empty<float>()` en `pz`. |
| [13](ptro0.cs#L13) | Guarda `py` en `pz`. |
| [16](ptro0.cs#L16) | Imprime `$"\n *pz = {pz[0]:g6}\n\n *py = {py[0]:g6}"`. |
| [17](ptro0.cs#L17) | Termina aquí la función y devuelve `0`. |

## [ptro1.cs](ptro1.cs)

Sigue los datos desde el mensaje «La direccion almacenada en el puntero es py» hasta «z(*py + w) Esta inicializada co».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/punteros/INF510_ptros/ptro1.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ptro1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ptro1.cs#L2) | Habilita los tipos de `System`. |
| [3](ptro1.cs#L3) | Habilita los tipos de `System.Globalization`. |
| [5](ptro1.cs#L5) | Fija el punto como separador decimal en la lectura y la impresión. |
| [6](ptro1.cs#L6) | Guarda `{ 34.56f }` en `x`. |
| [7](ptro1.cs#L7) | Guarda `x` en `py`. |
| [8](ptro1.cs#L8) | Guarda `{ py };  // Primer índice: referencia; segundo índice: valor.` en `ppy`. |
| [9](ptro1.cs#L9) | Imprime `"\nLa direccion almacenada en el puntero es py = x[0]"`. |
| [10](ptro1.cs#L10) | Imprime `$"\nEl valor almacenado en la direccion en el py es *py = {py[0]:g6}"`. |
| [11](ptro1.cs#L11) | Imprime `"\nEl puntero tiene su propia direccion, que es &py = py[0]"`. |
| [12](ptro1.cs#L12) | Imprime `"\nEl ppy contiene la direccion &py = py[0]"`. |
| [13](ptro1.cs#L13) | Imprime `"\n*ppy accesa a la direccion almacenada por py, *ppy = x[0]"`. |
| [14](ptro1.cs#L14) | Imprime `$" **ppy accesa al contenido almacenado en la direccion por py, **ppy= {ppy[0][0]:g6}"`. |
| [15](ptro1.cs#L15) | Guarda `123.45f` en `w`. |
| [16](ptro1.cs#L16) | Guarda `py[0] + w` en `z`. |
| [17](ptro1.cs#L17) | Imprime `$"\n z(*py + w) Esta inicializada con: {z:g6}"`. |

## [ptro2.cs](ptro2.cs)

Sigue suma en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/punteros/INF510_ptros/ptro2.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ptro2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ptro2.cs#L2) | Habilita los tipos de `System`. |
| [4](ptro2.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ptro2-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](ptro2.cs#L6) | Define `suma` con los parámetros `float[] psuma, float num1, float num2`. El cuerpo se ejecuta al invocarla. |
| [8](ptro2.cs#L8) | Guarda `num1 + num2` en `psuma[0]`. |

<a id="ptro2-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](ptro2.cs#L11) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](ptro2.cs#L13) | Fija el punto como separador decimal en la lectura y la impresión. |
| [14](ptro2.cs#L14) | Guarda `new float[] { 0 }` en `x`. |
| [15](ptro2.cs#L15) | Guarda `(float)(1.23)` en `y`. |
| [16](ptro2.cs#L16) | Guarda `(float)(2.34)` en `z`. |
| [17](ptro2.cs#L17) | Ejecuta `suma(x, y, z)` con los valores disponibles en este punto. |
| [18](ptro2.cs#L18) | Imprime `$"\nLA SUMA ES: {x[0]:g6}"`. |
| [19](ptro2.cs#L19) | Termina aquí la función y devuelve `0`. |

## [ptro4.cs](ptro4.cs)

Incrementa un carácter, un entero y un real. El tipo, y no su tamaño, distingue los tres casos: int y float pueden ocupar los mismos bytes.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/punteros/INF510_ptros/ptro4.cpp).

**Prueba:** comprobación de la adaptación. Entrada: `A 8 5.5`.

<a id="ptro4-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ptro4.cs#L2) | Habilita los tipos de `System`. |
| [3](ptro4.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](ptro4.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](ptro4.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](ptro4.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](ptro4.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](ptro4.cs#L12) | Lee una línea completa para `linea`. |
| [13](ptro4.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](ptro4.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](ptro4.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](ptro4.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](ptro4.cs#L21) | Muestra sin cambiar de línea `"\nEntre un char : "`. |
| [22](ptro4.cs#L22) | Lee el siguiente dato para `dato`. |
| [23](ptro4.cs#L23) | Muestra sin cambiar de línea `"\nEntre un int : "`. |
| [24](ptro4.cs#L24) | Lee el siguiente dato y lo convierte a número para `entero`. |
| [25](ptro4.cs#L25) | Muestra sin cambiar de línea `"\nEntre un real : "`. |
| [26](ptro4.cs#L26) | Lee el siguiente dato y lo convierte a número para `real`. |
| [27](ptro4.cs#L27) | Guarda `(char)(dato[0] + 1)` en `letra`. |
| [28](ptro4.cs#L28) | Incrementa `entero` en una unidad. |
| [29](ptro4.cs#L29) | Incrementa `real` en una unidad. |
| [30](ptro4.cs#L30) | Imprime `$"\n{letra}, {entero}, {real:g6}"`. |
