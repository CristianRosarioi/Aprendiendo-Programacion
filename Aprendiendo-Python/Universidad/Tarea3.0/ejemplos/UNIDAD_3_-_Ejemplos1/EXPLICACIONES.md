# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [u3ej01.py](u3ej01.py)

Sigue los datos desde el mensaje «retorna | length -> msj.length()» hasta «msj.erase(2, 1);».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej01.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u3ej01-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej01.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u3ej01.py#L3) | Guarda `"Lo unico que no cambia es el cambio."` en `una`. |
| [4](u3ej01.py#L4) | Guarda `"Vive como si fueras a morir manana, "` en `msj`. |
| [5](u3ej01.py#L5) | Añade al valor anterior de `msj` la expresión `"aprende como si fueras a vivir para siempre."`. |
| [6](u3ej01.py#L6) | Imprime `f"retorna \| length -> msj.length(): {len(msj)}"`. |
| [7](u3ej01.py#L7) | Imprime `f"retorna \| empty  -> msj.empty() : {int(len(msj) == 0)}"`. |
| [8](u3ej01.py#L8) | Imprime `f"retorna \| at     -> msj.at(int) : {msj[7]}"`. |
| [9](u3ej01.py#L9) | Imprime `f"retorna \| substr -> msj.substr(2, 4): {msj[2:2 + 4]}"`. |
| [10](u3ej01.py#L10) | Imprime `f"retorna \| substr -> msj.substr(70): {msj[70:]}"`. |
| [11](u3ej01.py#L11) | Imprime `f"retorna \| size   -> msj.size()    : {len(msj)}"`. |
| [12](u3ej01.py#L12) | Imprime `f"retorna \| data   -> msj.data()    : {msj}"`. |
| [13](u3ej01.py#L13) | Imprime `f"retorna \| c_str  -> msj.c_str()   : {msj}"`. |
| [14](u3ej01.py#L14) | Imprime `f"retorna \| find   -> msj.find(char, int): {msj.find('z')}"`. |
| [15](u3ej01.py#L15) | Muestra sin cambiar de línea `"msj.push_back('Z'); \n"`. |
| [16](u3ej01.py#L16) | Añade al valor anterior de `msj` la expresión `'Z'`. |
| [17](u3ej01.py#L17) | Imprime `f"{msj}"`. |
| [18](u3ej01.py#L18) | Muestra sin cambiar de línea `"msj.insert(2, '@'); \n"`. |
| [19](u3ej01.py#L19) | Guarda `msj[:2] + "@**@" + msj[2:]` en `msj`. |
| [20](u3ej01.py#L20) | Imprime `f"{msj}"`. |
| [21](u3ej01.py#L21) | Muestra sin cambiar de línea `"msj.erase(2, 1); \n"`. |
| [22](u3ej01.py#L22) | Guarda `msj[:2] + msj[2 + 1:]` en `msj`. |
| [23](u3ej01.py#L23) | Imprime `f"{msj}"`. |
| [24](u3ej01.py#L24) | Guarda `una, msj` en `una`. |
| [25](u3ej01.py#L25) | Guarda `una, msj` en `una`. |
| [26](u3ej01.py#L26) | Imprime `f"{msj}"`. |
| [27](u3ej01.py#L27) | Termina aquí la función y devuelve `0`. |

<a id="u3ej01-l29"></a>

| Línea | Qué hace |
|---:|---|
| [29](u3ej01.py#L29) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [30](u3ej01.py#L30) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u3ej02.py](u3ej02.py)

Sigue los datos desde el mensaje «Entre un caracter a buscar».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej02.cpp).

**Prueba:** comparación con C++. Entrada: `A`.

<a id="u3ej02-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej02.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u3ej02-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u3ej02.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u3ej02.py#L5) | Guarda `"Vive como si fueras a morir manana, "` en `msj`. |
| [6](u3ej02.py#L6) | Añade al valor anterior de `msj` la expresión `"aprende como si fueras a vivir para siempre."`. |
| [7](u3ej02.py#L7) | Guarda `""` en `letra`. |
| [8](u3ej02.py#L8) | Guarda `0` en `posicion`. |
| [9](u3ej02.py#L9) | Guarda `0` en `cnt`. |
| [10](u3ej02.py#L10) | Muestra sin cambiar de línea `"Entre un caracter a buscar: "`. |
| [11](u3ej02.py#L11) | Lee el siguiente dato para `letra`. |
| [12](u3ej02.py#L12) | Guarda `msj.find(letra)` en `posicion`. |
| [13](u3ej02.py#L13) | Repite el bloque mientras `posicion != -1) and (posicion + 1 < len(msj)` se cumple. |
| [14](u3ej02.py#L14) | Añade al valor anterior de `cnt` la expresión `1`. |
| [15](u3ej02.py#L15) | Guarda `msj.find(letra, posicion + 1)` en `posicion`. |
| [16](u3ej02.py#L16) | Muestra sin cambiar de línea `f"Hay {cnt} {letra} en la cadena.\n"`. |
| [17](u3ej02.py#L17) | Termina aquí la función y devuelve `0`. |
| [20](u3ej02.py#L20) | Guarda `""` en `pendiente`. |

Líneas [22–28](u3ej02.py#L22): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [29–37](u3ej02.py#L29): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

<a id="u3ej02-l38"></a>

| Línea | Qué hace |
|---:|---|
| [38](u3ej02.py#L38) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [39](u3ej02.py#L39) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u3ej03.py](u3ej03.py)

Práctica u3ej03: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej03.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u3ej03-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej03.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u3ej03.py#L3) | Guarda `"Ola"` en `opcion1`. |
| [4](u3ej03.py#L4) | Guarda `"Hola"` en `opcion2`. |
| [5](u3ej03.py#L5) | Imprime `f"{int((opcion1 > opcion2))}"`. |
| [6](u3ej03.py#L6) | Termina aquí la función y devuelve `0`. |

<a id="u3ej03-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](u3ej03.py#L8) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [9](u3ej03.py#L9) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u3ej04.py](u3ej04.py)

Sigue los datos desde el mensaje «Cantidad de digitos».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej04.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u3ej04-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej04.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u3ej04.py#L3) | Guarda `"INF-510 Lenguaje C++"` en `asignatura`. |
| [4](u3ej04.py#L4) | Guarda `0` en `contador`. |
| [5](u3ej04.py#L5) | Recorre `i in range(0, len(asignatura))`; el límite final de `range` queda fuera del recorrido. |
| [6](u3ej04.py#L6) | Toma esta rama si `asignatura[i].isdigit()` se cumple. |
| [7](u3ej04.py#L7) | Añade al valor anterior de `contador` la expresión `1`. |
| [8](u3ej04.py#L8) | Imprime `f"Cantidad de digitos: {contador}"`. |
| [9](u3ej04.py#L9) | Termina aquí la función y devuelve `0`. |

<a id="u3ej04-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u3ej04.py#L11) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [12](u3ej04.py#L12) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u3ej05.py](u3ej05.py)

Sigue mayuscula en el programa y observa la salida «Entre su nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej05.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz ↵ *`.

<a id="u3ej05-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej05.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u3ej05.py#L3) | Guarda `""` en `nombre`. |
| [4](u3ej05.py#L4) | Repite el bloque mientras `True` se cumple. |
| [5](u3ej05.py#L5) | Muestra sin cambiar de línea `"Entre su nombre: "`. |
| [6](u3ej05.py#L6) | Lee una línea completa para `nombre`. |
| [7](u3ej05.py#L7) | Toma esta rama si `nombre == "*"` se cumple. |
| [8](u3ej05.py#L8) | Sale del ciclo o de la alternativa actual. |
| [9](u3ej05.py#L9) | Imprime `f"Nombre leido: {mayuscula(nombre)}\n"`. |
| [10](u3ej05.py#L10) | Termina aquí la función y devuelve `0`. |

<a id="u3ej05-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u3ej05.py#L12) | Define `mayuscula` con los parámetros `x`. El cuerpo se ejecuta al invocarla. |
| [13](u3ej05.py#L13) | Guarda `""` en `temp`. |
| [14](u3ej05.py#L14) | Recorre `i in range(0, len(x))`; el límite final de `range` queda fuera del recorrido. |
| [15](u3ej05.py#L15) | Añade al valor anterior de `temp` la expresión `x[i].upper()`. |
| [16](u3ej05.py#L16) | Termina aquí la función y devuelve `temp`. |

<a id="u3ej05-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u3ej05.py#L18) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [19](u3ej05.py#L19) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u3ej06.py](u3ej06.py)

Sigue los datos desde el mensaje «Codigo» hasta «Precio 3».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej06.cpp).

**Prueba:** comparación con C++. Entrada: `10 ↵ Lapiz rojo ↵ 8 9 10`.

<a id="u3ej06-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej06.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](u3ej06.py#L3) | Carga `from dataclasses import dataclass, field` para usar sus funciones o tipos en este archivo. |
| [5](u3ej06.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u3ej06-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u3ej06.py#L6) | Define `class Precio`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u3ej06.py#L7) | Guarda `0.0` en `float`. |
| [8](u3ej06.py#L8) | Guarda `0.0` en `float`. |
| [9](u3ej06.py#L9) | Guarda `0.0` en `float`. |
| [11](u3ej06.py#L11) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u3ej06-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u3ej06.py#L12) | Define `class Articulo`: agrupa los datos o comportamientos que se usarán juntos. |
| [13](u3ej06.py#L13) | Guarda `0` en `int`. |
| [14](u3ej06.py#L14) | Guarda `""` en `str`. |
| [15](u3ej06.py#L15) | Guarda `field(default_factory=Precio)` en `Precio`. |

<a id="u3ej06-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](u3ej06.py#L17) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](u3ej06.py#L18) | Guarda `Articulo()` en `x`. |
| [19](u3ej06.py#L19) | Muestra sin cambiar de línea `"Codigo    : "`. |
| [20](u3ej06.py#L20) | Lee el siguiente dato y lo convierte a número para `x.codigo`. |
| [21](u3ej06.py#L21) | Muestra sin cambiar de línea `"Descipcion: "`. |
| [22](u3ej06.py#L22) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [23](u3ej06.py#L23) | Lee una línea completa para `x.descripcion`. |
| [24](u3ej06.py#L24) | Muestra sin cambiar de línea `"Precio 1  : "`. |
| [25](u3ej06.py#L25) | Lee el siguiente dato y lo convierte a número para `x.precios.precio1`. |
| [26](u3ej06.py#L26) | Muestra sin cambiar de línea `"Precio 2  : "`. |
| [27](u3ej06.py#L27) | Lee el siguiente dato y lo convierte a número para `x.precios.precio2`. |
| [28](u3ej06.py#L28) | Muestra sin cambiar de línea `"Precio 3  : "`. |
| [29](u3ej06.py#L29) | Lee el siguiente dato y lo convierte a número para `x.precios.precio3`. |
| [30](u3ej06.py#L30) | Termina aquí la función y devuelve `0`. |
| [33](u3ej06.py#L33) | Guarda `""` en `pendiente`. |

Líneas [35–41](u3ej06.py#L35): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [42–49](u3ej06.py#L42): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [50–59](u3ej06.py#L50): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [60–66](u3ej06.py#L60): `def leer_linea_consola():`. Las instrucciones se repiten en [AccMashEtapa6_EditarPedido.py, desde la línea 490](../../../ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/AccMashEtapa6_EditarPedido.py#L490); [leer la explicación línea por línea](../../../ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/EXPLICACIONES.md#accmashetapa6-editarpedido-l490).

<a id="u3ej06-l67"></a>

| Línea | Qué hace |
|---:|---|
| [67](u3ej06.py#L67) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [68](u3ej06.py#L68) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u3ej07.py](u3ej07.py)

Sigue los datos desde el mensaje «Cantidad de caracteres» hasta «Cadena modificada».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej07.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u3ej07-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej07.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u3ej07.py#L3) | Guarda `"Introduccion a la Programacion"` en `asignatura`. |
| [4](u3ej07.py#L4) | Imprime `f"Cantidad de caracteres: {len(asignatura)}"`. |
| [5](u3ej07.py#L5) | Imprime `f"Esta vacia la variable? {int(len(asignatura) == 0)}"`. |
| [6](u3ej07.py#L6) | Imprime `f"Dos caracteres a partir del indice 15: {asignatura[15:15 + 2]}"`. |
| [7](u3ej07.py#L7) | Añade al valor anterior de `asignatura` la expresión `" con C++"`. |
| [8](u3ej07.py#L8) | Imprime `f"Cadena modificada: {asignatura}\n"`. |
| [10](u3ej07.py#L10) | Guarda `""` en `letra`. |
| [11](u3ej07.py#L11) | Recorre `i in range(0, len(asignatura))`; el límite final de `range` queda fuera del recorrido. |
| [12](u3ej07.py#L12) | Guarda `asignatura[i].upper()` en `letra`. |
| [13](u3ej07.py#L13) | Muestra sin cambiar de línea `f"{letra}"`. |
| [14](u3ej07.py#L14) | Termina la línea de salida. |
| [15](u3ej07.py#L15) | Termina aquí la función y devuelve `0`. |

<a id="u3ej07-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](u3ej07.py#L17) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [18](u3ej07.py#L18) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u3ej08.py](u3ej08.py)

Práctica u3ej08: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej08.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u3ej08-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej08.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u3ej08.py#L3) | Guarda `"Republica Dominicana"` en `pais`. |
| [4](u3ej08.py#L4) | Guarda `0` en `ite`. |
| [5](u3ej08.py#L5) | Repite el bloque mientras `ite != len(pais)` se cumple. |
| [6](u3ej08.py#L6) | Imprime `f"{pais[ite]}"`. |
| [7](u3ej08.py#L7) | Añade al valor anterior de `ite` la expresión `1`. |
| [8](u3ej08.py#L8) | Termina aquí la función y devuelve `0`. |

<a id="u3ej08-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](u3ej08.py#L10) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [11](u3ej08.py#L11) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u3ej09.py](u3ej09.py)

Sigue los datos desde el mensaje «Caracter de prueba» hasta «Es un caracter imprimible?».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej09.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u3ej09-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej09.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u3ej09.py#L3) | Guarda `"Programando con C++ en INF-510"` en `msj`. |
| [4](u3ej09.py#L4) | Guarda `msj[8]` en `CHR`. |
| [5](u3ej09.py#L5) | Imprime `f"Caracter de prueba: {CHR}\n"`. |
| [6](u3ej09.py#L6) | Imprime `f"Es alfabetico? {(("Si" if (CHR.isalpha()) else "No"))}"`. |
| [7](u3ej09.py#L7) | Imprime `f"Es alfanumerico? {(("Si" if (CHR.isalnum()) else "No"))}"`. |
| [8](u3ej09.py#L8) | Imprime `f"Es un digito? {(("Si" if (CHR.isdigit()) else "No"))}"`. |
| [9](u3ej09.py#L9) | Imprime `f"Esta en minuscula? {(("Si" if (CHR.islower()) else "No"))}"`. |
| [10](u3ej09.py#L10) | Imprime `f"Esta en mayuscula? {(("Si" if (CHR.isupper()) else "No"))}"`. |
| [11](u3ej09.py#L11) | Imprime `f"Es un espacio en blanco? {(("Si" if (CHR.isspace()) else "No"))}"`. |
| [12](u3ej09.py#L12) | Imprime `f"Es un caracter imprimible? {(("Si" if (CHR.isprintable()) else "No"))}"`. |
| [13](u3ej09.py#L13) | Termina aquí la función y devuelve `0`. |

<a id="u3ej09-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u3ej09.py#L15) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [16](u3ej09.py#L16) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u3ej10.py](u3ej10.py)

Sigue los datos desde el mensaje «Nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej10.cpp).

**Prueba:** comparación con C++. Entrada: `Luna ↵ 4 ↵ Pastor`.

<a id="u3ej10-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej10.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](u3ej10.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](u3ej10.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u3ej10-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u3ej10.py#L6) | Define `class Perro`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u3ej10.py#L7) | Guarda `""` en `str`. |
| [8](u3ej10.py#L8) | Guarda `0` en `int`. |
| [9](u3ej10.py#L9) | Guarda `""` en `str`. |

<a id="u3ej10-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u3ej10.py#L11) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [12](u3ej10.py#L12) | Guarda `Perro()` en `miPerro`. |
| [13](u3ej10.py#L13) | Muestra sin cambiar de línea `"Nombre : "`. |
| [14](u3ej10.py#L14) | Lee una línea completa para `miPerro.nombre`. |
| [15](u3ej10.py#L15) | Muestra sin cambiar de línea `"Edad   : "`. |
| [16](u3ej10.py#L16) | Lee el siguiente dato y lo convierte a número para `miPerro.edad`. |
| [17](u3ej10.py#L17) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [18](u3ej10.py#L18) | Muestra sin cambiar de línea `"Raza   : "`. |
| [19](u3ej10.py#L19) | Lee una línea completa para `miPerro.raza`. |
| [20](u3ej10.py#L20) | Termina aquí la función y devuelve `0`. |
| [23](u3ej10.py#L23) | Guarda `""` en `pendiente`. |

Líneas [25–31](u3ej10.py#L25): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [32–39](u3ej10.py#L32): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [40–49](u3ej10.py#L40): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [50–56](u3ej10.py#L50): `def leer_linea_consola():`. Las instrucciones se repiten en [AccMashEtapa6_EditarPedido.py, desde la línea 490](../../../ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/AccMashEtapa6_EditarPedido.py#L490); [leer la explicación línea por línea](../../../ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/EXPLICACIONES.md#accmashetapa6-editarpedido-l490).

<a id="u3ej10-l57"></a>

| Línea | Qué hace |
|---:|---|
| [57](u3ej10.py#L57) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [58](u3ej10.py#L58) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u3ej11.py](u3ej11.py)

Sigue los datos desde el mensaje «El area del triangulo es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/ejemplos/UNIDAD_3_-_Ejemplos1/u3ej11.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u3ej11-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u3ej11.py#L2) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [4](u3ej11.py#L4) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u3ej11-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](u3ej11.py#L5) | Define `class Triangulo`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](u3ej11.py#L6) | Guarda `0.0` en `float`. |
| [7](u3ej11.py#L7) | Guarda `0.0` en `float`. |

<a id="u3ej11-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](u3ej11.py#L9) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](u3ej11.py#L10) | Guarda `Triangulo(7.0, 7.5)` en `triangulo`. |
| [11](u3ej11.py#L11) | Guarda `0.0` en `area`. |
| [12](u3ej11.py#L12) | Guarda `(triangulo.baseNumero * triangulo.altura) / 2` en `area`. |
| [13](u3ej11.py#L13) | Imprime `f"El area del triangulo es: {area:.6g}"`. |
| [14](u3ej11.py#L14) | Termina aquí la función y devuelve `0`. |

<a id="u3ej11-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](u3ej11.py#L16) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [17](u3ej11.py#L17) | Ejecuta el programa principal y entrega su código de salida al sistema. |
