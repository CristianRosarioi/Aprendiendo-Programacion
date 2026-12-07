# Cadenas de caracteres: lectura de los programas en C#

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [caracteres_getline.cs](ejemplos/caracteres_getline.cs)

Distingue la captura de una palabra de la lectura de una línea completa.
[Original C++](../../Aprendiendo-Cplusplus/07_Strings/ejemplos/caracteres_getline.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `Ana Maria`. Última línea observada: `Su nombre: Ana Maria`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/caracteres_getline.cs#L2) | Habilita los tipos de `System`. |
| [4](ejemplos/caracteres_getline.cs#L4) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [5](ejemplos/caracteres_getline.cs#L5) | Muestra sin cambiar de línea `"Nombre  : "`. |
| [6](ejemplos/caracteres_getline.cs#L6) | Lee una línea completa para `nombre`. |
| [7](ejemplos/caracteres_getline.cs#L7) | Toma esta rama si `(nombre.Length > 19) nombre = nombre[..19]` se cumple. |
| [8](ejemplos/caracteres_getline.cs#L8) | Imprime `$"\n\nSu nombre: {nombre}"`. |

## [caracteres_nombre.cs](ejemplos/caracteres_nombre.cs)

Distingue la captura de una palabra de la lectura de una línea completa.
[Original C++](../../Aprendiendo-Cplusplus/07_Strings/ejemplos/caracteres_nombre.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `Ana Maria`. Última línea observada: `Su nombre: Ana`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/caracteres_nombre.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/caracteres_nombre.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [6](ejemplos/caracteres_nombre.cs#L6) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [7](ejemplos/caracteres_nombre.cs#L7) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](ejemplos/caracteres_nombre.cs#L9) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [11](ejemplos/caracteres_nombre.cs#L11) | Lee una línea completa para `linea`. |
| [12](ejemplos/caracteres_nombre.cs#L12) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [13](ejemplos/caracteres_nombre.cs#L13) | Guarda la palabra al final de la cola para una lectura posterior. |
| [15](ejemplos/caracteres_nombre.cs#L15) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [18](ejemplos/caracteres_nombre.cs#L18) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [19](ejemplos/caracteres_nombre.cs#L19) | Muestra sin cambiar de línea `"Nombre  : "`. |
| [20](ejemplos/caracteres_nombre.cs#L20) | Lee el siguiente dato para `nombre`. |
| [21](ejemplos/caracteres_nombre.cs#L21) | Imprime `$"\n\nSu nombre: {nombre}"`. |

## [caracteres_nombre_apellido.cs](ejemplos/caracteres_nombre_apellido.cs)

Distingue la captura de una palabra de la lectura de una línea completa.
[Original C++](../../Aprendiendo-Cplusplus/07_Strings/ejemplos/caracteres_nombre_apellido.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `Ana Ruiz`. Última línea observada: `Su nombre completo es: Ana Ruiz`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/caracteres_nombre_apellido.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/caracteres_nombre_apellido.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [6](ejemplos/caracteres_nombre_apellido.cs#L6) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [7](ejemplos/caracteres_nombre_apellido.cs#L7) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](ejemplos/caracteres_nombre_apellido.cs#L9) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [11](ejemplos/caracteres_nombre_apellido.cs#L11) | Lee una línea completa para `linea`. |
| [12](ejemplos/caracteres_nombre_apellido.cs#L12) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [13](ejemplos/caracteres_nombre_apellido.cs#L13) | Guarda la palabra al final de la cola para una lectura posterior. |
| [15](ejemplos/caracteres_nombre_apellido.cs#L15) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [18](ejemplos/caracteres_nombre_apellido.cs#L18) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [19](ejemplos/caracteres_nombre_apellido.cs#L19) | Muestra sin cambiar de línea `"Nombre  : "`. |
| [20](ejemplos/caracteres_nombre_apellido.cs#L20) | Lee el siguiente dato para `nombre`. |
| [21](ejemplos/caracteres_nombre_apellido.cs#L21) | Muestra sin cambiar de línea `"Apellido: "`. |
| [22](ejemplos/caracteres_nombre_apellido.cs#L22) | Lee el siguiente dato para `apellido`. |
| [23](ejemplos/caracteres_nombre_apellido.cs#L23) | Imprime `$"\n\nSu nombre completo es: {nombre} {apellido}"`. |

## [caracteres_pausa.cs](ejemplos/caracteres_pausa.cs)

Distingue la captura de una palabra de la lectura de una línea completa.
[Original C++](../../Aprendiendo-Cplusplus/07_Strings/ejemplos/caracteres_pausa.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `Ana Maria`. Última línea observada: `Su nombre: Ana Maria`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/caracteres_pausa.cs#L2) | Habilita los tipos de `System`. |
| [4](ejemplos/caracteres_pausa.cs#L4) | Imprime `"INICIO DE CAPTURA DE DATOS\n"`. |
| [5](ejemplos/caracteres_pausa.cs#L5) | Muestra sin cambiar de línea `"Pulse enter para comenzar"`. |
| [6](ejemplos/caracteres_pausa.cs#L6) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [7](ejemplos/caracteres_pausa.cs#L7) | Muestra sin cambiar de línea `"\n\nNombre  : "`. |
| [8](ejemplos/caracteres_pausa.cs#L8) | Lee una línea completa para `nombre`. |
| [9](ejemplos/caracteres_pausa.cs#L9) | Toma esta rama si `(nombre.Length > 19) nombre = nombre[..19]` se cumple. |
| [10](ejemplos/caracteres_pausa.cs#L10) | Imprime `$"\n\nSu nombre: {nombre}"`. |

## [edad_getline_ignore.cs](ejemplos/edad_getline_ignore.cs)

Observa qué queda en la entrada después de extraer un entero.
[Original C++](../../Aprendiendo-Cplusplus/07_Strings/ejemplos/edad_getline_ignore.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `20 ↵ Ana Maria`. Última línea observada: `Su edad es: 20`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/edad_getline_ignore.cs#L2) | Habilita los tipos de `System`. |
| [4](ejemplos/edad_getline_ignore.cs#L4) | Imprime `"INICIO DE CAPTURA DE DATOS\n"`. |
| [5](ejemplos/edad_getline_ignore.cs#L5) | Muestra sin cambiar de línea `"Edad  : "`. |
| [7](ejemplos/edad_getline_ignore.cs#L7) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [8](ejemplos/edad_getline_ignore.cs#L8) | Guarda `""` en `numero`. |
| [9](ejemplos/edad_getline_ignore.cs#L9) | Toma esta rama si `Console.In.Peek() == '-' \|\| Console.In.Peek() == '+') numero += (char)Console.Read(` se cumple. |
| [10](ejemplos/edad_getline_ignore.cs#L10) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsAsciiDigit((char)Console.In.Peek())` se cumple. |
| [11](ejemplos/edad_getline_ignore.cs#L11) | Añade al valor anterior de `numero` la expresión `(char)Console.Read()`. |
| [12](ejemplos/edad_getline_ignore.cs#L12) | Guarda `int.Parse(numero)` en `edad`. |
| [13](ejemplos/edad_getline_ignore.cs#L13) | Ejecuta `Console.Read();  // Equivale a ignore(): descarta exactamente un separador.` con los valores disponibles en este punto. |
| [14](ejemplos/edad_getline_ignore.cs#L14) | Muestra sin cambiar de línea `"Nombre: "`. |
| [15](ejemplos/edad_getline_ignore.cs#L15) | Lee una línea completa para `nombre`. |
| [16](ejemplos/edad_getline_ignore.cs#L16) | Toma esta rama si `(nombre.Length > 19) nombre = nombre[..19]` se cumple. |
| [17](ejemplos/edad_getline_ignore.cs#L17) | Imprime `$"\n\nSu nombre : {nombre}\n\nSu edad es: {edad}"`. |

## [edad_getline_sin_ignore.cs](ejemplos/edad_getline_sin_ignore.cs)

Observa qué queda en la entrada después de extraer un entero.
[Original C++](../../Aprendiendo-Cplusplus/07_Strings/ejemplos/edad_getline_sin_ignore.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `20 ↵ Ana Maria`. Última línea observada: `Su edad es: 20`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/edad_getline_sin_ignore.cs#L2) | Habilita los tipos de `System`. |
| [4](ejemplos/edad_getline_sin_ignore.cs#L4) | Imprime `"INICIO DE CAPTURA DE DATOS\n"`. |
| [5](ejemplos/edad_getline_sin_ignore.cs#L5) | Muestra sin cambiar de línea `"Edad  : "`. |
| [7](ejemplos/edad_getline_sin_ignore.cs#L7) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [8](ejemplos/edad_getline_sin_ignore.cs#L8) | Guarda `""` en `numero`. |
| [9](ejemplos/edad_getline_sin_ignore.cs#L9) | Toma esta rama si `Console.In.Peek() == '-' \|\| Console.In.Peek() == '+') numero += (char)Console.Read(` se cumple. |
| [10](ejemplos/edad_getline_sin_ignore.cs#L10) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsAsciiDigit((char)Console.In.Peek())` se cumple. |
| [11](ejemplos/edad_getline_sin_ignore.cs#L11) | Añade al valor anterior de `numero` la expresión `(char)Console.Read()`. |
| [12](ejemplos/edad_getline_sin_ignore.cs#L12) | Guarda `int.Parse(numero)` en `edad`. |
| [13](ejemplos/edad_getline_sin_ignore.cs#L13) | Muestra sin cambiar de línea `"Nombre: "`. |
| [14](ejemplos/edad_getline_sin_ignore.cs#L14) | Lee una línea completa para `nombre`. |
| [15](ejemplos/edad_getline_sin_ignore.cs#L15) | Toma esta rama si `(nombre.Length > 19) nombre = nombre[..19]` se cumple. |
| [16](ejemplos/edad_getline_sin_ignore.cs#L16) | Imprime `$"\n\nSu nombre : {nombre}\n\nSu edad es: {edad}"`. |

## [r01_nombre_no_vacio.cs](retos/r01_nombre_no_vacio.cs)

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
| [2](retos/r01_nombre_no_vacio.cs#L2) | Habilita los tipos de `System`. |
| [4](retos/r01_nombre_no_vacio.cs#L4) | Muestra sin cambiar de línea `"Nombre completo: "`. |
| [5](retos/r01_nombre_no_vacio.cs#L5) | Lee una línea completa para `nombre`. |
| [6](retos/r01_nombre_no_vacio.cs#L6) | Toma esta rama si `nombre.Length == 0` se cumple. |
| [8](retos/r01_nombre_no_vacio.cs#L8) | Imprime `"Error: nombre vacio"`. |
| [9](retos/r01_nombre_no_vacio.cs#L9) | Termina aquí la función y devuelve `1`. |
| [11](retos/r01_nombre_no_vacio.cs#L11) | Imprime `$"Longitud: {nombre.Length}"`. |
| [12](retos/r01_nombre_no_vacio.cs#L12) | Imprime `$"Primera letra: {nombre[0]}"`. |
| [13](retos/r01_nombre_no_vacio.cs#L13) | Termina aquí la función y devuelve `0`. |

## [r02_contador_vocales.cs](retos/r02_contador_vocales.cs)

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
| [2](retos/r02_contador_vocales.cs#L2) | Habilita los tipos de `System`. |
| [4](retos/r02_contador_vocales.cs#L4) | Muestra sin cambiar de línea `"Nombre completo: "`. |
| [5](retos/r02_contador_vocales.cs#L5) | Lee una línea completa para `nombre`. |
| [6](retos/r02_contador_vocales.cs#L6) | Guarda `0` en `total`. |
| [7](retos/r02_contador_vocales.cs#L7) | Toma un elemento por vuelta según `foreach (char letra in nombre.ToLowerInvariant())`. |
| [8](retos/r02_contador_vocales.cs#L8) | Toma esta rama si `("aeiou".Contains(letra)) total++` se cumple. |
| [9](retos/r02_contador_vocales.cs#L9) | Imprime `$"Vocales: {total}"`. |

## [r03_separar_nombre.cs](retos/r03_separar_nombre.cs)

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
| [2](retos/r03_separar_nombre.cs#L2) | Habilita los tipos de `System`. |
| [4](retos/r03_separar_nombre.cs#L4) | Muestra sin cambiar de línea `"Nombre completo: "`. |
| [5](retos/r03_separar_nombre.cs#L5) | Lee una línea completa para `completo`. |
| [6](retos/r03_separar_nombre.cs#L6) | Guarda `completo.IndexOf(' ')` en `posicion`. |
| [7](retos/r03_separar_nombre.cs#L7) | Guarda `posicion < 0 ? completo : completo[..posicion]` en `nombre`. |
| [8](retos/r03_separar_nombre.cs#L8) | Guarda `posicion < 0 ? "" : completo[(posicion + 1)..]` en `apellido`. |
| [9](retos/r03_separar_nombre.cs#L9) | Imprime `$"Nombre: {nombre}"`. |
| [10](retos/r03_separar_nombre.cs#L10) | Imprime `$"Apellido: {apellido}"`. |
