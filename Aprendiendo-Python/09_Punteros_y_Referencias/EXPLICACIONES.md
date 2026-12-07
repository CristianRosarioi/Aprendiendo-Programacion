# Punteros y referencias: lectura de los programas en Python

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [punteros_basicos.py](ejemplos/punteros_basicos.py)

Dos nombres permiten modificar la misma posición; la etiqueta identifica esa posición. Las direcciones cambian en cada ejecución. La etiqueta celda[0] representa el mismo almacenamiento, no una dirección física.
[Original C++](../../Aprendiendo-Cplusplus/09_Punteros_y_Referencias/ejemplos/punteros_basicos.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `edad ahora es:        99`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/punteros_basicos.py#L2) | Guarda `[20]` en `celda`. |
| [3](ejemplos/punteros_basicos.py#L3) | Guarda `celda` en `referencia`. |
| [4](ejemplos/punteros_basicos.py#L4) | Imprime `f"Valor de edad:        {celda[0]}"`. |
| [5](ejemplos/punteros_basicos.py#L5) | Imprime `"Direccion (&edad):    celda[0]"`. |
| [6](ejemplos/punteros_basicos.py#L6) | Imprime `"Valor de ptr:         celda[0]"`. |
| [7](ejemplos/punteros_basicos.py#L7) | Imprime `f"Desreferencia (*ptr): {referencia[0]}"`. |
| [8](ejemplos/punteros_basicos.py#L8) | Guarda `99` en `referencia[0]`. |
| [9](ejemplos/punteros_basicos.py#L9) | Imprime `f"edad ahora es:        {celda[0]}"`. |

## [referencia_intercambio.py](ejemplos/referencia_intercambio.py)

Intercambia los valores sin perder el primero.
[Original C++](../../Aprendiendo-Cplusplus/09_Punteros_y_Referencias/ejemplos/referencia_intercambio.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Despues: a=20 b=10`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/referencia_intercambio.py#L2) | Define `intercambiar` con los parámetros `x, y`. El cuerpo se ejecuta al invocarla. |
| [3](ejemplos/referencia_intercambio.py#L3) | Termina aquí la función y devuelve `y, x`. |
| [5](ejemplos/referencia_intercambio.py#L5) | Guarda `10, 20` en `b`. |
| [6](ejemplos/referencia_intercambio.py#L6) | Imprime `f"Antes: a={a} b={b}"`. |
| [7](ejemplos/referencia_intercambio.py#L7) | Guarda `intercambiar(a, b)` en `b`. |
| [8](ejemplos/referencia_intercambio.py#L8) | Imprime `f"Despues: a={a} b={b}"`. |

## [r01_direcciones.py](retos/r01_direcciones.py)

Usa una referencia por valor almacenado y nombra su ubicación sin inventar direcciones físicas.
[Original C++](../../Aprendiendo-Cplusplus/09_Punteros_y_Referencias/retos/r01_direcciones.cpp).

**Enunciado original (C++):**

> RETO r01 - "Direcciones de memoria"
> Escribe un programa que:
> 1. Declare 3 variables: int, double y char.
> 2. Declare un puntero para cada una e inicializelo con su direccion (&).
> 3. Muestre: valor, direccion y valor-des-referenciado (*ptr) de cada una.
> Pistas:
> int* pInt = &edad;
> cout << "Valor: " << *pInt << " Direccion: " << pInt << endl;

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Sin entrada por teclado. Última línea observada: `Valor: A | Ubicacion: letra | Por referencia: A`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r01_direcciones.py#L2) | Guarda `[20]` en `edad`. |
| [3](retos/r01_direcciones.py#L3) | Guarda `[8.5]` en `precio`. |
| [4](retos/r01_direcciones.py#L4) | Guarda `["A"]` en `letra`. |
| [5](retos/r01_direcciones.py#L5) | Toma un elemento por vuelta según `for nombre, celda in [("edad", edad), ("precio", precio), ("letra", letra)]`. |
| [6](retos/r01_direcciones.py#L6) | Guarda `celda` en `referencia`. |
| [7](retos/r01_direcciones.py#L7) | Imprime `f"Valor: {celda[0]} \| Ubicacion: {nombre} \| Por referencia: {referencia[0]}"`. |

## [r02_doblar_referencia.py](retos/r02_doblar_referencia.py)

Contrasta modificar una copia local con cambiar el valor que conserva el llamador.
[Original C++](../../Aprendiendo-Cplusplus/09_Punteros_y_Referencias/retos/r02_doblar_referencia.cpp).

**Enunciado original (C++):**

> RETO r02 - "Doblar con referencia"
> Escribe un programa que:
> 1. Funcion void doblar(int& num) que haga num = num * 2.
> 2. En main, pida un numero, llame doblar(n) y muestre el nuevo valor.
> Pistas: si NO usas & el cambio no se refleja en main (paso por valor).
> Comparemos: crea otra funcion sin & y muestra que NO cambia.

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `-4`. Última línea observada: `Por referencia: -8`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r02_doblar_referencia.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r02_doblar_referencia.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r02_doblar_referencia.py#L7) | Define `doblar_por_valor` con los parámetros `numero`. El cuerpo se ejecuta al invocarla. |
| [8](retos/r02_doblar_referencia.py#L8) | Multiplica el valor de `numero` usando `2  # Solo cambia el nombre local.`. |
| [10](retos/r02_doblar_referencia.py#L10) | Define `doblar_por_referencia` con los parámetros `celda`. El cuerpo se ejecuta al invocarla. |
| [11](retos/r02_doblar_referencia.py#L11) | Multiplica el valor de `celda[0]` usando `2`. |
| [13](retos/r02_doblar_referencia.py#L13) | Muestra sin cambiar de línea `"Numero: "`. |
| [14](retos/r02_doblar_referencia.py#L14) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [15](retos/r02_doblar_referencia.py#L15) | Ejecuta `doblar_por_valor(numero)` con los valores disponibles en este punto. |
| [16](retos/r02_doblar_referencia.py#L16) | Imprime `f"Por valor: {numero}"`. |
| [17](retos/r02_doblar_referencia.py#L17) | Guarda `[numero]` en `celda`. |
| [18](retos/r02_doblar_referencia.py#L18) | Ejecuta `doblar_por_referencia(celda)` con los valores disponibles en este punto. |
| [19](retos/r02_doblar_referencia.py#L19) | Imprime `f"Por referencia: {celda[0]}"`. |

## [r03_arreglo_punteros.py](retos/r03_arreglo_punteros.py)

Recorre el mismo arreglo a través de un segundo nombre y suma sus elementos.
[Original C++](../../Aprendiendo-Cplusplus/09_Punteros_y_Referencias/retos/r03_arreglo_punteros.cpp).

**Enunciado original (C++):**

> RETO r03 - "Recorrer un arreglo con punteros"
> Escribe un programa que:
> 1. Cree un arreglo int numeros[5] = {10, 20, 30, 40, 50}.
> 2. Use un puntero int* p = numeros; y un for para sumar los 5 elementos.
> Recuerda: el nombre del arreglo es un puntero a su primer elemento,
> y p[i] equivale a *(p + i).
> 3. Muestre la suma total y la direccion del primer elemento.
> Pistas: int* p = numeros; suma += *(p + i);

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Sin entrada por teclado. Última línea observada: `Primer elemento: numeros[0]`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r03_arreglo_punteros.py#L2) | Guarda `[10, 20, 30, 40, 50]` en `numeros`. |
| [3](retos/r03_arreglo_punteros.py#L3) | Guarda `numeros` en `referencia`. |
| [4](retos/r03_arreglo_punteros.py#L4) | Guarda `0` en `suma`. |
| [5](retos/r03_arreglo_punteros.py#L5) | Toma un elemento por vuelta según `for valor in referencia`. |
| [6](retos/r03_arreglo_punteros.py#L6) | Añade al valor anterior de `suma` la expresión `valor`. |
| [7](retos/r03_arreglo_punteros.py#L7) | Imprime `f"Suma: {suma}"`. |
| [8](retos/r03_arreglo_punteros.py#L8) | Imprime `"Primer elemento: numeros[0]"`. |
