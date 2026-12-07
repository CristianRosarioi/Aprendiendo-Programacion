# Cadenas de caracteres: lectura de los programas en Python

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [caracteres_getline.py](ejemplos/caracteres_getline.py)

Distingue la captura de una palabra de la lectura de una línea completa.
[Original C++](../../Aprendiendo-Cplusplus/07_Strings/ejemplos/caracteres_getline.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `Ana Maria`. Última línea observada: `Su nombre: Ana Maria`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/caracteres_getline.py#L2) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [3](ejemplos/caracteres_getline.py#L3) | Lee una línea completa para `nombre`. |
| [4](ejemplos/caracteres_getline.py#L4) | Guarda `nombre[:19]  # El arreglo original reserva un lugar para el terminador.` en `nombre`. |
| [5](ejemplos/caracteres_getline.py#L5) | Imprime `f"\n\nSu nombre: {nombre}"`. |

## [caracteres_nombre.py](ejemplos/caracteres_nombre.py)

Distingue la captura de una palabra de la lectura de una línea completa.
[Original C++](../../Aprendiendo-Cplusplus/07_Strings/ejemplos/caracteres_nombre.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `Ana Maria`. Última línea observada: `Su nombre: Ana`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/caracteres_nombre.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ejemplos/caracteres_nombre.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](ejemplos/caracteres_nombre.py#L7) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [8](ejemplos/caracteres_nombre.py#L8) | Muestra sin cambiar de línea `"Nombre  : "`. |
| [9](ejemplos/caracteres_nombre.py#L9) | Lee el siguiente dato para `nombre`. |
| [10](ejemplos/caracteres_nombre.py#L10) | Imprime `f"\n\nSu nombre: {nombre}"`. |

## [caracteres_nombre_apellido.py](ejemplos/caracteres_nombre_apellido.py)

Distingue la captura de una palabra de la lectura de una línea completa.
[Original C++](../../Aprendiendo-Cplusplus/07_Strings/ejemplos/caracteres_nombre_apellido.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `Ana Ruiz`. Última línea observada: `Su nombre completo es: Ana Ruiz`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/caracteres_nombre_apellido.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ejemplos/caracteres_nombre_apellido.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](ejemplos/caracteres_nombre_apellido.py#L7) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [8](ejemplos/caracteres_nombre_apellido.py#L8) | Muestra sin cambiar de línea `"Nombre  : "`. |
| [9](ejemplos/caracteres_nombre_apellido.py#L9) | Lee el siguiente dato para `nombre`. |
| [10](ejemplos/caracteres_nombre_apellido.py#L10) | Muestra sin cambiar de línea `"Apellido: "`. |
| [11](ejemplos/caracteres_nombre_apellido.py#L11) | Lee el siguiente dato para `apellido`. |
| [12](ejemplos/caracteres_nombre_apellido.py#L12) | Imprime `f"\n\nSu nombre completo es: {nombre} {apellido}"`. |

## [caracteres_pausa.py](ejemplos/caracteres_pausa.py)

Distingue la captura de una palabra de la lectura de una línea completa.
[Original C++](../../Aprendiendo-Cplusplus/07_Strings/ejemplos/caracteres_pausa.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `Ana Maria`. Última línea observada: `Su nombre: Ana Maria`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/caracteres_pausa.py#L2) | Imprime `"INICIO DE CAPTURA DE DATOS\n"`. |
| [3](ejemplos/caracteres_pausa.py#L3) | Muestra sin cambiar de línea `"Pulse enter para comenzar"`. |
| [4](ejemplos/caracteres_pausa.py#L4) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ejemplos/caracteres_pausa.py#L5) | Ejecuta `sys.stdin.read(1)` con los valores disponibles en este punto. |
| [6](ejemplos/caracteres_pausa.py#L6) | Lee una línea completa para `nombre`. |
| [7](ejemplos/caracteres_pausa.py#L7) | Guarda `nombre[:19]  # El arreglo original reserva un lugar para el terminador.` en `nombre`. |
| [8](ejemplos/caracteres_pausa.py#L8) | Imprime `f"\n\nSu nombre: {nombre}"`. |

## [edad_getline_ignore.py](ejemplos/edad_getline_ignore.py)

Observa qué queda en la entrada después de extraer un entero.
[Original C++](../../Aprendiendo-Cplusplus/07_Strings/ejemplos/edad_getline_ignore.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `20 ↵ Ana Maria`. Última línea observada: `Su edad es: 20`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/edad_getline_ignore.py#L2) | Carga `import re` para usar sus funciones o tipos en este archivo. |
| [3](ejemplos/edad_getline_ignore.py#L3) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ejemplos/edad_getline_ignore.py#L5) | Imprime `"INICIO DE CAPTURA DE DATOS\n"`. |
| [6](ejemplos/edad_getline_ignore.py#L6) | Muestra sin cambiar de línea `"Edad  : "`. |
| [8](ejemplos/edad_getline_ignore.py#L8) | Guarda `sys.stdin.readline()` en `linea`. |
| [9](ejemplos/edad_getline_ignore.py#L9) | Repite el bloque mientras `not linea.strip()` se cumple. |
| [10](ejemplos/edad_getline_ignore.py#L10) | Lee una línea completa para `linea`. |
| [11](ejemplos/edad_getline_ignore.py#L11) | Guarda `re.match(r"\s*([+-]?\d+)(.*)", linea.rstrip("\n"))` en `lectura`. |
| [12](ejemplos/edad_getline_ignore.py#L12) | Guarda `int(lectura.group(1))` en `edad`. |
| [13](ejemplos/edad_getline_ignore.py#L13) | Guarda `lectura.group(2)` en `resto`. |
| [14](ejemplos/edad_getline_ignore.py#L14) | Muestra sin cambiar de línea `"Nombre: "`. |
| [15](ejemplos/edad_getline_ignore.py#L15) | Lee una línea completa para `nombre`. |
| [16](ejemplos/edad_getline_ignore.py#L16) | Guarda `nombre[:19]` en `nombre`. |
| [17](ejemplos/edad_getline_ignore.py#L17) | Imprime `f"\n\nSu nombre : {nombre}\n\nSu edad es: {edad}"`. |

## [edad_getline_sin_ignore.py](ejemplos/edad_getline_sin_ignore.py)

Observa qué queda en la entrada después de extraer un entero.
[Original C++](../../Aprendiendo-Cplusplus/07_Strings/ejemplos/edad_getline_sin_ignore.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `20 ↵ Ana Maria`. Última línea observada: `Su edad es: 20`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/edad_getline_sin_ignore.py#L2) | Carga `import re` para usar sus funciones o tipos en este archivo. |
| [3](ejemplos/edad_getline_sin_ignore.py#L3) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ejemplos/edad_getline_sin_ignore.py#L5) | Imprime `"INICIO DE CAPTURA DE DATOS\n"`. |
| [6](ejemplos/edad_getline_sin_ignore.py#L6) | Muestra sin cambiar de línea `"Edad  : "`. |
| [8](ejemplos/edad_getline_sin_ignore.py#L8) | Guarda `sys.stdin.readline()` en `linea`. |
| [9](ejemplos/edad_getline_sin_ignore.py#L9) | Repite el bloque mientras `not linea.strip()` se cumple. |
| [10](ejemplos/edad_getline_sin_ignore.py#L10) | Lee una línea completa para `linea`. |
| [11](ejemplos/edad_getline_sin_ignore.py#L11) | Guarda `re.match(r"\s*([+-]?\d+)(.*)", linea.rstrip("\n"))` en `lectura`. |
| [12](ejemplos/edad_getline_sin_ignore.py#L12) | Guarda `int(lectura.group(1))` en `edad`. |
| [13](ejemplos/edad_getline_sin_ignore.py#L13) | Guarda `lectura.group(2)` en `resto`. |
| [14](ejemplos/edad_getline_sin_ignore.py#L14) | Muestra sin cambiar de línea `"Nombre: "`. |
| [15](ejemplos/edad_getline_sin_ignore.py#L15) | Guarda `resto` en `nombre`. |
| [16](ejemplos/edad_getline_sin_ignore.py#L16) | Guarda `nombre[:19]` en `nombre`. |
| [17](ejemplos/edad_getline_sin_ignore.py#L17) | Imprime `f"\n\nSu nombre : {nombre}\n\nSu edad es: {edad}"`. |

## [r01_nombre_no_vacio.py](retos/r01_nombre_no_vacio.py)

Comprueba que haya texto antes de acceder a la posición cero.
[Original C++](../../Aprendiendo-Cplusplus/07_Strings/retos/r01_nombre_no_vacio.cpp).

**Enunciado original (C++):**

> RETO r01 - "Nombre no vacio"
> Escribe un programa que:
> 1. Pida el nombre completo con getline.
> 2. Si el nombre esta vacio (usa .empty()), muestre un error y termine.
> 3. Si no, muestre su longitud con .length() y la primera letra con [0].
> Pistas:
> string nombre;
> getline(cin, nombre);
> if (nombre.empty()) { cout << "Error"; return 1; }

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Sin entrada por teclado. Última línea observada: `Nombre completo: Error: nombre vacio`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r01_nombre_no_vacio.py#L2) | Lee una línea completa para `nombre`. |
| [3](retos/r01_nombre_no_vacio.py#L3) | Toma esta rama si `not nombre` se cumple. |
| [4](retos/r01_nombre_no_vacio.py#L4) | Imprime `"Error: nombre vacio"`. |
| [5](retos/r01_nombre_no_vacio.py#L5) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [6](retos/r01_nombre_no_vacio.py#L6) | Imprime `f"Longitud: {len(nombre)}"`. |
| [7](retos/r01_nombre_no_vacio.py#L7) | Imprime `f"Primera letra: {nombre[0]}"`. |

## [r02_contador_vocales.py](retos/r02_contador_vocales.py)

Convierte cada letra a minúscula antes de buscarla entre las cinco vocales.
[Original C++](../../Aprendiendo-Cplusplus/07_Strings/retos/r02_contador_vocales.cpp).

**Enunciado original (C++):**

> RETO r02 - "Contador de vocales"
> Escribe un programa que:
> 1. Pida un nombre con getline.
> 2. Recorra el nombre con un for y cuente cuantas vocales tiene
> (a, e, i, o, u, en minuscula y mayuscula).
> 3. Muestre el total de vocales.
> Pistas:
> int vocales = 0;
> for (int i = 0; i < nombre.length(); i++) {
> char c = tolower(nombre[i]);
> if (c == 'a' || c == 'e' || ...) vocales++;
> }
> tolower viene en <cctype>.

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `Ana Maria`. Última línea observada: `Nombre completo: Vocales: 5`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r02_contador_vocales.py#L2) | Lee una línea completa para `nombre`. |
| [3](retos/r02_contador_vocales.py#L3) | Guarda `0` en `total`. |
| [4](retos/r02_contador_vocales.py#L4) | Toma un elemento por vuelta según `for letra in nombre.lower()`. |
| [5](retos/r02_contador_vocales.py#L5) | Toma esta rama si `letra in "aeiou"` se cumple. |
| [6](retos/r02_contador_vocales.py#L6) | Añade al valor anterior de `total` la expresión `1`. |
| [7](retos/r02_contador_vocales.py#L7) | Imprime `f"Vocales: {total}"`. |

## [r03_separar_nombre.py](retos/r03_separar_nombre.py)

El primer espacio separa el nombre del resto de los apellidos.
[Original C++](../../Aprendiendo-Cplusplus/07_Strings/retos/r03_separar_nombre.cpp).

**Enunciado original (C++):**

> RETO r03 - "Separar nombre y apellido"
> Escribe un programa que:
> 1. Pida el nombre completo con getline (ej: "Cristian Rosario").
> 2. Encuentre la posicion del espacio con .find(' ').
> 3. Separe el nombre con .substr(0, pos) y el apellido con .substr(pos + 1).
> 4. Muestre ambos por separado.
> Pistas:
> size_t pos = nombre.find(' ');
> string nom = nombre.substr(0, pos);
> string ape = nombre.substr(pos + 1);
> Si no hay espacio, find devuelve string::npos.

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `Ana De Leon`. Última línea observada: `Apellido: De Leon`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r03_separar_nombre.py#L2) | Lee una línea completa para `completo`. |
| [3](retos/r03_separar_nombre.py#L3) | Guarda `completo.partition(" ")` en `apellido`. |
| [4](retos/r03_separar_nombre.py#L4) | Imprime `f"Nombre: {nombre}"`. |
| [5](retos/r03_separar_nombre.py#L5) | Imprime `f"Apellido: {apellido}"`. |
