# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [ptro0.py](ptro0.py)

Práctica ptro0: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/punteros/INF510_ptros/ptro0.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ptro0-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](ptro0.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](ptro0.py#L3) | Guarda `[1.234]` en `x`. |
| [4](ptro0.py#L4) | Guarda `x` en `py`. |
| [6](ptro0.py#L6) | Guarda `[]` en `pz`. |
| [7](ptro0.py#L7) | Guarda `py` en `pz`. |
| [10](ptro0.py#L10) | Imprime `f"\n *pz = {pz[0]:.6g}\n\n *py = {py[0]:.6g}"`. |
| [11](ptro0.py#L11) | Termina aquí la función y devuelve `0`. |

<a id="ptro0-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](ptro0.py#L13) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [14](ptro0.py#L14) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [ptro1.py](ptro1.py)

Sigue los datos desde el mensaje «La direccion almacenada en el puntero es py» hasta «z(*py + w) Esta inicializada co».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/punteros/INF510_ptros/ptro1.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ptro1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [3](ptro1.py#L3) | Guarda `[34.56]` en `x`. |
| [4](ptro1.py#L4) | Guarda `x` en `py`. |
| [5](ptro1.py#L5) | Guarda `[py]` en `ppy`. |
| [6](ptro1.py#L6) | Imprime `"\nLa direccion almacenada en el puntero es py = x[0]"`. |
| [7](ptro1.py#L7) | Imprime `f"\nEl valor almacenado en la direccion en el py es *py = {py[0]:.6g}"`. |
| [8](ptro1.py#L8) | Imprime `"\nEl puntero tiene su propia direccion, que es &py = py[0]"`. |
| [9](ptro1.py#L9) | Imprime `"\nEl ppy contiene la direccion &py = py[0]"`. |
| [10](ptro1.py#L10) | Imprime `"\n*ppy accesa a la direccion almacenada por py, *ppy = x[0]"`. |
| [11](ptro1.py#L11) | Imprime `f" **ppy accesa al contenido almacenado en la direccion por py, **ppy= {ppy[0][0]:.6g}"`. |
| [12](ptro1.py#L12) | Guarda `123.45` en `w`. |
| [13](ptro1.py#L13) | Guarda `py[0] + w` en `z`. |
| [14](ptro1.py#L14) | Imprime `f"\n z(*py + w) Esta inicializada con: {z:.6g}"`. |

## [ptro2.py](ptro2.py)

Sigue suma en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/punteros/INF510_ptros/ptro2.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ptro2-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](ptro2.py#L2) | Define `suma` con los parámetros `psuma, num1, num2`. El cuerpo se ejecuta al invocarla. |
| [3](ptro2.py#L3) | Guarda `num1 + num2` en `psuma[0]`. |

<a id="ptro2-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](ptro2.py#L5) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](ptro2.py#L6) | Guarda `[0.0]` en `x`. |
| [7](ptro2.py#L7) | Guarda `1.23` en `y`. |
| [8](ptro2.py#L8) | Guarda `2.34` en `z`. |
| [9](ptro2.py#L9) | Ejecuta `suma(x, y, z)` con los valores disponibles en este punto. |
| [10](ptro2.py#L10) | Imprime `f"\nLA SUMA ES: {x[0]:.6g}"`. |
| [11](ptro2.py#L11) | Termina aquí la función y devuelve `0`. |

<a id="ptro2-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](ptro2.py#L13) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [14](ptro2.py#L14) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [ptro4.py](ptro4.py)

Incrementa un carácter, un entero y un real. El tipo, y no su tamaño, distingue los tres casos: int y float pueden ocupar los mismos bytes.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/punteros/INF510_ptros/ptro4.cpp).

**Prueba:** comprobación de la adaptación. Entrada: `A 8 5.5`.

<a id="ptro4-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ptro4.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ptro4.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [8](ptro4.py#L8) | Muestra sin cambiar de línea `"\nEntre un char : "`. |
| [9](ptro4.py#L9) | Lee el siguiente dato para `letra`. |
| [10](ptro4.py#L10) | Muestra sin cambiar de línea `"\nEntre un int : "`. |
| [11](ptro4.py#L11) | Lee el siguiente dato y lo convierte a número para `entero`. |
| [12](ptro4.py#L12) | Muestra sin cambiar de línea `"\nEntre un real : "`. |
| [13](ptro4.py#L13) | Lee el siguiente dato y lo convierte a número para `real`. |
| [14](ptro4.py#L14) | Guarda `chr(ord(letra[0]) + 1)` en `letra`. |
| [15](ptro4.py#L15) | Añade al valor anterior de `entero` la expresión `1`. |
| [16](ptro4.py#L16) | Añade al valor anterior de `real` la expresión `1`. |
| [17](ptro4.py#L17) | Imprime `f"\n{letra}, {entero}, {real:.6g}"`. |
