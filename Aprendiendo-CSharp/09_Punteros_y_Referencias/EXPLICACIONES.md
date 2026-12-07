# Punteros y referencias: lectura de los programas en C#

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [punteros_basicos.cs](ejemplos/punteros_basicos.cs)

Dos nombres permiten modificar la misma posición; la etiqueta identifica esa posición. Las direcciones cambian en cada ejecución. La etiqueta celda[0] representa el mismo almacenamiento, no una dirección física.
[Original C++](../../Aprendiendo-Cplusplus/09_Punteros_y_Referencias/ejemplos/punteros_basicos.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `edad ahora es:        99`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/punteros_basicos.cs#L2) | Habilita los tipos de `System`. |
| [4](ejemplos/punteros_basicos.cs#L4) | Guarda `20` en `edad`. |
| [5](ejemplos/punteros_basicos.cs#L5) | Guarda `ref edad` en `referencia`. |
| [6](ejemplos/punteros_basicos.cs#L6) | Imprime `$"Valor de edad:        {edad}"`. |
| [7](ejemplos/punteros_basicos.cs#L7) | Imprime `"Direccion (&edad):    celda[0]"`. |
| [8](ejemplos/punteros_basicos.cs#L8) | Imprime `"Valor de ptr:         celda[0]"`. |
| [9](ejemplos/punteros_basicos.cs#L9) | Imprime `$"Desreferencia (*ptr): {referencia}"`. |
| [10](ejemplos/punteros_basicos.cs#L10) | Guarda `99` en `referencia`. |
| [11](ejemplos/punteros_basicos.cs#L11) | Imprime `$"edad ahora es:        {edad}"`. |

## [referencia_intercambio.cs](ejemplos/referencia_intercambio.cs)

Intercambia los valores sin perder el primero.
[Original C++](../../Aprendiendo-Cplusplus/09_Punteros_y_Referencias/ejemplos/referencia_intercambio.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Despues: a=20 b=10`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/referencia_intercambio.cs#L2) | Habilita los tipos de `System`. |
| [4](ejemplos/referencia_intercambio.cs#L4) | Define `Intercambiar` con los parámetros `ref int x, ref int y`. El cuerpo se ejecuta al invocarla. |
| [6](ejemplos/referencia_intercambio.cs#L6) | Guarda `x` en `temporal`. |
| [7](ejemplos/referencia_intercambio.cs#L7) | Guarda `y` en `x`. |
| [8](ejemplos/referencia_intercambio.cs#L8) | Guarda `temporal` en `y`. |
| [10](ejemplos/referencia_intercambio.cs#L10) | Guarda `10, b = 20` en `a`. |
| [11](ejemplos/referencia_intercambio.cs#L11) | Imprime `$"Antes: a={a} b={b}"`. |
| [12](ejemplos/referencia_intercambio.cs#L12) | Ejecuta `Intercambiar(ref a, ref b)` con los valores disponibles en este punto. |
| [13](ejemplos/referencia_intercambio.cs#L13) | Imprime `$"Despues: a={a} b={b}"`. |

## [r01_direcciones.cs](retos/r01_direcciones.cs)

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
| [2](retos/r01_direcciones.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r01_direcciones.cs#L3) | Habilita los tipos de `System.Globalization`. |
| [5](retos/r01_direcciones.cs#L5) | Fija el punto como separador decimal en la lectura y la impresión. |
| [7](retos/r01_direcciones.cs#L7) | Guarda `20` en `edad`. |
| [8](retos/r01_direcciones.cs#L8) | Guarda `8.5` en `precio`. |
| [9](retos/r01_direcciones.cs#L9) | Guarda `'A'` en `letra`. |
| [10](retos/r01_direcciones.cs#L10) | Guarda `ref edad` en `referenciaEdad`. |
| [11](retos/r01_direcciones.cs#L11) | Guarda `ref precio` en `referenciaPrecio`. |
| [12](retos/r01_direcciones.cs#L12) | Guarda `ref letra` en `referenciaLetra`. |
| [13](retos/r01_direcciones.cs#L13) | Imprime `$"Valor: {edad} \| Ubicacion: edad \| Por referencia: {referenciaEdad}"`. |
| [14](retos/r01_direcciones.cs#L14) | Imprime `$"Valor: {precio} \| Ubicacion: precio \| Por referencia: {referenciaPrecio}"`. |
| [15](retos/r01_direcciones.cs#L15) | Imprime `$"Valor: {letra} \| Ubicacion: letra \| Por referencia: {referenciaLetra}"`. |

## [r02_doblar_referencia.cs](retos/r02_doblar_referencia.cs)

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
| [2](retos/r02_doblar_referencia.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r02_doblar_referencia.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [6](retos/r02_doblar_referencia.cs#L6) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [7](retos/r02_doblar_referencia.cs#L7) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](retos/r02_doblar_referencia.cs#L9) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [11](retos/r02_doblar_referencia.cs#L11) | Lee una línea completa para `linea`. |
| [12](retos/r02_doblar_referencia.cs#L12) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [13](retos/r02_doblar_referencia.cs#L13) | Guarda la palabra al final de la cola para una lectura posterior. |
| [15](retos/r02_doblar_referencia.cs#L15) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [18](retos/r02_doblar_referencia.cs#L18) | Define `DoblarPorValor` con los parámetros `int numero`. |
| [19](retos/r02_doblar_referencia.cs#L19) | Define `DoblarPorReferencia` con los parámetros `ref int numero`. |
| [21](retos/r02_doblar_referencia.cs#L21) | Muestra sin cambiar de línea `"Numero: "`. |
| [22](retos/r02_doblar_referencia.cs#L22) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [23](retos/r02_doblar_referencia.cs#L23) | Ejecuta `DoblarPorValor(numero)` con los valores disponibles en este punto. |
| [24](retos/r02_doblar_referencia.cs#L24) | Imprime `$"Por valor: {numero}"`. |
| [25](retos/r02_doblar_referencia.cs#L25) | Ejecuta `DoblarPorReferencia(ref numero)` con los valores disponibles en este punto. |
| [26](retos/r02_doblar_referencia.cs#L26) | Imprime `$"Por referencia: {numero}"`. |

## [r03_arreglo_punteros.cs](retos/r03_arreglo_punteros.cs)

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
| [2](retos/r03_arreglo_punteros.cs#L2) | Habilita los tipos de `System`. |
| [4](retos/r03_arreglo_punteros.cs#L4) | Guarda `{ 10, 20, 30, 40, 50 }` en `numeros`. |
| [5](retos/r03_arreglo_punteros.cs#L5) | Guarda `numeros` en `referencia`. |
| [6](retos/r03_arreglo_punteros.cs#L6) | Guarda `0` en `suma`. |
| [7](retos/r03_arreglo_punteros.cs#L7) | Toma un elemento por vuelta según `foreach (int valor in referencia) suma += valor`. |
| [8](retos/r03_arreglo_punteros.cs#L8) | Imprime `$"Suma: {suma}"`. |
| [9](retos/r03_arreglo_punteros.cs#L9) | Imprime `"Primer elemento: numeros[0]"`. |
