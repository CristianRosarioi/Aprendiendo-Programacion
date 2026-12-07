# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [u3ej01.cs](u3ej01.cs)

Sigue los datos desde el mensaje «retorna | length -> msj.length()» hasta «msj.erase(2, 1);».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej01.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u3ej01-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej01.cs#L2) | Habilita los tipos de `System`. |
| [4](u3ej01.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u3ej01-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u3ej01.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u3ej01.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u3ej01.cs#L9) | Guarda `"Lo unico que no cambia es el cambio."` en `una`. |
| [10](u3ej01.cs#L10) | Guarda `"Vive como si fueras a morir manana, "` en `msj`. |
| [11](u3ej01.cs#L11) | Añade al valor anterior de `msj` la expresión `"aprende como si fueras a vivir para siempre."`. |
| [12](u3ej01.cs#L12) | Imprime `$"retorna \| length -> msj.length(): {msj.Length}"`. |
| [13](u3ej01.cs#L13) | Imprime `$"retorna \| empty  -> msj.empty() : {(((msj.Length == 0) ? 1 : 0))}"`. |
| [14](u3ej01.cs#L14) | Imprime `$"retorna \| at     -> msj.at(int) : {msj[7]}"`. |
| [15](u3ej01.cs#L15) | Imprime `$"retorna \| substr -> msj.substr(2, 4): {msj.Substring(2, 4)}"`. |
| [16](u3ej01.cs#L16) | Imprime `$"retorna \| substr -> msj.substr(70): {msj.Substring(70)}"`. |
| [17](u3ej01.cs#L17) | Imprime `$"retorna \| size   -> msj.size()    : {msj.Length}"`. |
| [18](u3ej01.cs#L18) | Imprime `$"retorna \| data   -> msj.data()    : {msj}"`. |
| [19](u3ej01.cs#L19) | Imprime `$"retorna \| c_str  -> msj.c_str()   : {msj}"`. |
| [20](u3ej01.cs#L20) | Imprime `$"retorna \| find   -> msj.find(char, int): {msj.IndexOf('z')}"`. |
| [21](u3ej01.cs#L21) | Muestra sin cambiar de línea `"msj.push_back('Z'); \n"`. |
| [22](u3ej01.cs#L22) | Añade al valor anterior de `msj` la expresión `'Z'`. |
| [23](u3ej01.cs#L23) | Imprime `$"{msj}"`. |
| [24](u3ej01.cs#L24) | Muestra sin cambiar de línea `"msj.insert(2, '@'); \n"`. |
| [25](u3ej01.cs#L25) | Guarda `msj.Insert(2, "@**@")` en `msj`. |
| [26](u3ej01.cs#L26) | Imprime `$"{msj}"`. |
| [27](u3ej01.cs#L27) | Muestra sin cambiar de línea `"msj.erase(2, 1); \n"`. |
| [28](u3ej01.cs#L28) | Guarda `msj.Remove(2, 1)` en `msj`. |
| [29](u3ej01.cs#L29) | Imprime `$"{msj}"`. |
| [30](u3ej01.cs#L30) | Guarda `(una, msj)` en `una)`. |
| [31](u3ej01.cs#L31) | Guarda `(una, msj)` en `una)`. |
| [32](u3ej01.cs#L32) | Imprime `$"{msj}"`. |
| [33](u3ej01.cs#L33) | Termina aquí la función y devuelve `0`. |

## [u3ej02.cs](u3ej02.cs)

Sigue los datos desde el mensaje «Entre un caracter a buscar».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej02.cpp).

**Prueba:** comparación con C++. Entrada: `A`.

<a id="u3ej02-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej02.cs#L2) | Habilita los tipos de `System`. |
| [4](u3ej02.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u3ej02-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u3ej02.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u3ej02.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u3ej02.cs#L9) | Guarda `"Vive como si fueras a morir manana, "` en `msj`. |
| [10](u3ej02.cs#L10) | Añade al valor anterior de `msj` la expresión `"aprende como si fueras a vivir para siempre."`. |
| [11](u3ej02.cs#L11) | Guarda `'\0'` en `letra`. |
| [12](u3ej02.cs#L12) | Guarda `0` en `posicion`. |
| [13](u3ej02.cs#L13) | Guarda `0` en `cnt`. |
| [14](u3ej02.cs#L14) | Muestra sin cambiar de línea `"Entre un caracter a buscar: "`. |
| [15](u3ej02.cs#L15) | Guarda `LeerLetra()` en `letra`. |
| [16](u3ej02.cs#L16) | Guarda `msj.IndexOf(letra)` en `posicion`. |
| [17](u3ej02.cs#L17) | Repite el bloque mientras `(posicion != -1) && (posicion + 1 < msj.Length)` se cumple. |
| [19](u3ej02.cs#L19) | Incrementa `cnt` en una unidad. |
| [20](u3ej02.cs#L20) | Guarda `msj.IndexOf(letra, posicion + 1)` en `posicion`. |
| [22](u3ej02.cs#L22) | Muestra sin cambiar de línea `$"Hay {cnt} {letra} en la cadena.\n"`. |
| [23](u3ej02.cs#L23) | Termina aquí la función y devuelve `0`. |

Líneas [26–35](u3ej02.cs#L26): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="u3ej02-l36"></a>

| Línea | Qué hace |
|---:|---|
| [36](u3ej02.cs#L36) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [38](u3ej02.cs#L38) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [39](u3ej02.cs#L39) | Termina aquí la función y devuelve `(char)Console.Read()`. |

## [u3ej03.cs](u3ej03.cs)

Práctica u3ej03: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej03.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u3ej03-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej03.cs#L2) | Habilita los tipos de `System`. |
| [4](u3ej03.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u3ej03-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u3ej03.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u3ej03.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u3ej03.cs#L9) | Guarda `"Ola"` en `opcion1`. |
| [10](u3ej03.cs#L10) | Guarda `"Hola"` en `opcion2`. |
| [11](u3ej03.cs#L11) | Imprime `$"{((((string.CompareOrdinal(opcion1, opcion2) > 0)) ? 1 : 0))}"`. |
| [12](u3ej03.cs#L12) | Termina aquí la función y devuelve `0`. |

## [u3ej04.cs](u3ej04.cs)

Sigue los datos desde el mensaje «Cantidad de digitos».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej04.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u3ej04-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej04.cs#L2) | Habilita los tipos de `System`. |
| [4](u3ej04.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u3ej04-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u3ej04.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u3ej04.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u3ej04.cs#L9) | Guarda `"INF-510 Lenguaje C++"` en `asignatura`. |
| [10](u3ej04.cs#L10) | Guarda `0` en `contador`. |
| [11](u3ej04.cs#L11) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < asignatura.Length; i++`. |
| [13](u3ej04.cs#L13) | Toma esta rama si `char.IsAsciiDigit(asignatura[i])` se cumple. |
| [15](u3ej04.cs#L15) | Incrementa `contador` en una unidad. |
| [18](u3ej04.cs#L18) | Imprime `$"Cantidad de digitos: {contador}"`. |
| [19](u3ej04.cs#L19) | Termina aquí la función y devuelve `0`. |

## [u3ej05.cs](u3ej05.cs)

Sigue mayuscula en el programa y observa la salida «Entre su nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej05.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz ↵ *`.

<a id="u3ej05-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej05.cs#L2) | Habilita los tipos de `System`. |
| [4](u3ej05.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u3ej05-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u3ej05.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u3ej05.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u3ej05.cs#L9) | Guarda `""` en `nombre`. |
| [10](u3ej05.cs#L10) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [12](u3ej05.cs#L12) | Muestra sin cambiar de línea `"Entre su nombre: "`. |
| [13](u3ej05.cs#L13) | Lee una línea completa para `nombre`. |
| [14](u3ej05.cs#L14) | Toma esta rama si `nombre == "*"` se cumple. |
| [16](u3ej05.cs#L16) | Sale del ciclo o de la alternativa actual. |
| [18](u3ej05.cs#L18) | Imprime `$"Nombre leido: {mayuscula(nombre)}\n"`. |
| [20](u3ej05.cs#L20) | Repite el bloque mientras `true` se cumple. |
| [21](u3ej05.cs#L21) | Termina aquí la función y devuelve `0`. |

<a id="u3ej05-l24"></a>

| Línea | Qué hace |
|---:|---|
| [24](u3ej05.cs#L24) | Define `mayuscula` con los parámetros `string x`. El cuerpo se ejecuta al invocarla. |
| [26](u3ej05.cs#L26) | Guarda `""` en `temp`. |
| [27](u3ej05.cs#L27) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < x.Length; i++`. |
| [29](u3ej05.cs#L29) | Añade al valor anterior de `temp` la expresión `char.ToUpperInvariant(x[i])`. |
| [31](u3ej05.cs#L31) | Termina aquí la función y devuelve `temp`. |

## [u3ej06.cs](u3ej06.cs)

Sigue los datos desde el mensaje «Codigo» hasta «Precio 3».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej06.cpp).

**Prueba:** comparación con C++. Entrada: `10 ↵ Lapiz rojo ↵ 8 9 10`.

<a id="u3ej06-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej06.cs#L2) | Habilita los tipos de `System`. |
| [4](u3ej06.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](u3ej06.cs#L6) | Define `class Precio`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](u3ej06.cs#L8) | Guarda `0` en `precio1`. |
| [9](u3ej06.cs#L9) | Guarda `0` en `precio2`. |
| [10](u3ej06.cs#L10) | Guarda `0` en `precio3`. |
| [13](u3ej06.cs#L13) | Define `class Articulo`: agrupa los datos o comportamientos que se usarán juntos. |
| [15](u3ej06.cs#L15) | Guarda `0` en `codigo`. |
| [16](u3ej06.cs#L16) | Guarda `""` en `descripcion`. |
| [17](u3ej06.cs#L17) | Guarda `new()` en `precios`. |

<a id="u3ej06-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](u3ej06.cs#L20) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [22](u3ej06.cs#L22) | Fija el punto como separador decimal en la lectura y la impresión. |
| [23](u3ej06.cs#L23) | Guarda `new()` en `x`. |
| [24](u3ej06.cs#L24) | Muestra sin cambiar de línea `"Codigo    : "`. |
| [25](u3ej06.cs#L25) | Lee el siguiente dato y lo convierte a número para `x.codigo`. |
| [26](u3ej06.cs#L26) | Muestra sin cambiar de línea `"Descipcion: "`. |
| [27](u3ej06.cs#L27) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [28](u3ej06.cs#L28) | Lee una línea completa para `x.descripcion`. |
| [29](u3ej06.cs#L29) | Muestra sin cambiar de línea `"Precio 1  : "`. |
| [30](u3ej06.cs#L30) | Lee el siguiente dato y lo convierte a número para `x.precios.precio1`. |
| [31](u3ej06.cs#L31) | Muestra sin cambiar de línea `"Precio 2  : "`. |
| [32](u3ej06.cs#L32) | Lee el siguiente dato y lo convierte a número para `x.precios.precio2`. |
| [33](u3ej06.cs#L33) | Muestra sin cambiar de línea `"Precio 3  : "`. |
| [34](u3ej06.cs#L34) | Lee el siguiente dato y lo convierte a número para `x.precios.precio3`. |
| [35](u3ej06.cs#L35) | Termina aquí la función y devuelve `0`. |

Líneas [38–48](u3ej06.cs#L38): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u3ej07.cs](u3ej07.cs)

Sigue los datos desde el mensaje «Cantidad de caracteres» hasta «Cadena modificada».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej07.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u3ej07-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej07.cs#L2) | Habilita los tipos de `System`. |
| [4](u3ej07.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u3ej07-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u3ej07.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u3ej07.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u3ej07.cs#L9) | Guarda `"Introduccion a la Programacion"` en `asignatura`. |
| [10](u3ej07.cs#L10) | Imprime `$"Cantidad de caracteres: {asignatura.Length}"`. |
| [11](u3ej07.cs#L11) | Imprime `$"Esta vacia la variable? {(((asignatura.Length == 0) ? 1 : 0))}"`. |
| [12](u3ej07.cs#L12) | Imprime `$"Dos caracteres a partir del indice 15: {asignatura.Substring(15, 2)}"`. |
| [13](u3ej07.cs#L13) | Añade al valor anterior de `asignatura` la expresión `" con C++"`. |
| [14](u3ej07.cs#L14) | Imprime `$"Cadena modificada: {asignatura}\n"`. |
| [16](u3ej07.cs#L16) | Guarda `'\0'` en `letra`. |
| [17](u3ej07.cs#L17) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < asignatura.Length; i++`. |
| [19](u3ej07.cs#L19) | Guarda `char.ToUpperInvariant(asignatura[i])` en `letra`. |
| [20](u3ej07.cs#L20) | Muestra sin cambiar de línea `$"{letra}"`. |
| [22](u3ej07.cs#L22) | Termina la línea de salida. |
| [23](u3ej07.cs#L23) | Termina aquí la función y devuelve `0`. |

## [u3ej08.cs](u3ej08.cs)

Práctica u3ej08: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej08.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u3ej08-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej08.cs#L2) | Habilita los tipos de `System`. |
| [4](u3ej08.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u3ej08-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u3ej08.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u3ej08.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u3ej08.cs#L9) | Guarda `"Republica Dominicana"` en `pais`. |
| [10](u3ej08.cs#L10) | Guarda `0` en `ite`. |
| [11](u3ej08.cs#L11) | Repite el bloque mientras `ite != pais.Length` se cumple. |
| [13](u3ej08.cs#L13) | Imprime `$"{pais[ite]}"`. |
| [14](u3ej08.cs#L14) | Incrementa `ite` en una unidad. |
| [16](u3ej08.cs#L16) | Termina aquí la función y devuelve `0`. |

## [u3ej09.cs](u3ej09.cs)

Sigue los datos desde el mensaje «Caracter de prueba» hasta «Es un caracter imprimible?».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej09.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u3ej09-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej09.cs#L2) | Habilita los tipos de `System`. |
| [4](u3ej09.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u3ej09-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u3ej09.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u3ej09.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u3ej09.cs#L9) | Guarda `"Programando con C++ en INF-510"` en `msj`. |
| [10](u3ej09.cs#L10) | Guarda `msj[8]` en `CHR`. |
| [11](u3ej09.cs#L11) | Imprime `$"Caracter de prueba: {CHR}\n"`. |
| [12](u3ej09.cs#L12) | Imprime `$"Es alfabetico? {((((char.IsAsciiLetter(CHR)) ? "Si" : "No")))}"`. |
| [13](u3ej09.cs#L13) | Imprime `$"Es alfanumerico? {((((char.IsAsciiLetterOrDigit(CHR)) ? "Si" : "No")))}"`. |
| [14](u3ej09.cs#L14) | Imprime `$"Es un digito? {((((char.IsAsciiDigit(CHR)) ? "Si" : "No")))}"`. |
| [15](u3ej09.cs#L15) | Imprime `$"Esta en minuscula? {((((char.IsLower(CHR)) ? "Si" : "No")))}"`. |
| [16](u3ej09.cs#L16) | Imprime `$"Esta en mayuscula? {((((char.IsUpper(CHR)) ? "Si" : "No")))}"`. |
| [17](u3ej09.cs#L17) | Imprime `$"Es un espacio en blanco? {((((char.IsWhiteSpace(CHR)) ? "Si" : "No")))}"`. |
| [18](u3ej09.cs#L18) | Imprime `$"Es un caracter imprimible? {((((!char.IsControl(CHR)) ? "Si" : "No")))}"`. |
| [19](u3ej09.cs#L19) | Termina aquí la función y devuelve `0`. |

## [u3ej10.cs](u3ej10.cs)

Sigue los datos desde el mensaje «Nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej10.cpp).

**Prueba:** comparación con C++. Entrada: `Luna ↵ 4 ↵ Pastor`.

<a id="u3ej10-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej10.cs#L2) | Habilita los tipos de `System`. |
| [4](u3ej10.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](u3ej10.cs#L6) | Define `class Perro`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](u3ej10.cs#L8) | Guarda `""` en `nombre`. |
| [9](u3ej10.cs#L9) | Guarda `0` en `edad`. |
| [10](u3ej10.cs#L10) | Guarda `""` en `raza`. |

<a id="u3ej10-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](u3ej10.cs#L13) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](u3ej10.cs#L15) | Fija el punto como separador decimal en la lectura y la impresión. |
| [16](u3ej10.cs#L16) | Guarda `new()` en `miPerro`. |
| [17](u3ej10.cs#L17) | Muestra sin cambiar de línea `"Nombre : "`. |
| [18](u3ej10.cs#L18) | Lee una línea completa para `miPerro.nombre`. |
| [19](u3ej10.cs#L19) | Muestra sin cambiar de línea `"Edad   : "`. |
| [20](u3ej10.cs#L20) | Lee el siguiente dato y lo convierte a número para `miPerro.edad`. |
| [21](u3ej10.cs#L21) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [22](u3ej10.cs#L22) | Muestra sin cambiar de línea `"Raza   : "`. |
| [23](u3ej10.cs#L23) | Lee una línea completa para `miPerro.raza`. |
| [24](u3ej10.cs#L24) | Termina aquí la función y devuelve `0`. |

Líneas [27–37](u3ej10.cs#L27): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u3ej11.cs](u3ej11.cs)

Sigue los datos desde el mensaje «El area del triangulo es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej11.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u3ej11-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej11.cs#L2) | Habilita los tipos de `System`. |
| [4](u3ej11.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](u3ej11.cs#L6) | Define `class Triangulo`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](u3ej11.cs#L8) | Guarda `0` en `baseNumero`. |
| [9](u3ej11.cs#L9) | Guarda `0` en `altura`. |

<a id="u3ej11-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u3ej11.cs#L12) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](u3ej11.cs#L14) | Fija el punto como separador decimal en la lectura y la impresión. |
| [15](u3ej11.cs#L15) | Guarda `new Triangulo { baseNumero = 7.0, altura = 7.5 }` en `triangulo`. |
| [16](u3ej11.cs#L16) | Guarda `0.0` en `area`. |
| [17](u3ej11.cs#L17) | Guarda `(triangulo.baseNumero * triangulo.altura) / 2` en `area`. |
| [18](u3ej11.cs#L18) | Imprime `$"El area del triangulo es: {area:g6}"`. |
| [19](u3ej11.cs#L19) | Termina aquí la función y devuelve `0`. |
