# Funciones: lectura de los programas en C#

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [funcion_promedio.cs](ejemplos/funcion_promedio.cs)

Una función recibe los operandos y devuelve el resultado al programa principal.
[Original C++](../../Aprendiendo-Cplusplus/05_Funciones/ejemplos/funcion_promedio.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `3 4 5`. Última línea observada: `Ingresa 3 notas: Promedio: 4`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/funcion_promedio.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/funcion_promedio.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](ejemplos/funcion_promedio.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](ejemplos/funcion_promedio.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](ejemplos/funcion_promedio.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](ejemplos/funcion_promedio.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](ejemplos/funcion_promedio.cs#L12) | Lee una línea completa para `linea`. |
| [13](ejemplos/funcion_promedio.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](ejemplos/funcion_promedio.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](ejemplos/funcion_promedio.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](ejemplos/funcion_promedio.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](ejemplos/funcion_promedio.cs#L21) | Define `promedio` con los parámetros `double a, double b, double c`. El cuerpo se ejecuta al invocarla. |
| [23](ejemplos/funcion_promedio.cs#L23) | Termina aquí la función y devuelve `(a + b + c) / 3.0`. |
| [26](ejemplos/funcion_promedio.cs#L26) | Muestra sin cambiar de línea `"Ingresa 3 notas: "`. |
| [27](ejemplos/funcion_promedio.cs#L27) | Lee el siguiente dato y lo convierte a número para `a`. |
| [28](ejemplos/funcion_promedio.cs#L28) | Lee el siguiente dato y lo convierte a número para `b`. |
| [29](ejemplos/funcion_promedio.cs#L29) | Lee el siguiente dato y lo convierte a número para `c`. |
| [30](ejemplos/funcion_promedio.cs#L30) | Imprime `$"Promedio: {promedio(a, b, c):g6}"`. |

## [funcion_suma.cs](ejemplos/funcion_suma.cs)

Una función recibe los operandos y devuelve el resultado al programa principal.
[Original C++](../../Aprendiendo-Cplusplus/05_Funciones/ejemplos/funcion_suma.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `5 -8`. Última línea observada: `Ingresa dos numeros: 5 + -8 = -3`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/funcion_suma.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/funcion_suma.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [6](ejemplos/funcion_suma.cs#L6) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [7](ejemplos/funcion_suma.cs#L7) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](ejemplos/funcion_suma.cs#L9) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [11](ejemplos/funcion_suma.cs#L11) | Lee una línea completa para `linea`. |
| [12](ejemplos/funcion_suma.cs#L12) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [13](ejemplos/funcion_suma.cs#L13) | Guarda la palabra al final de la cola para una lectura posterior. |
| [15](ejemplos/funcion_suma.cs#L15) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [18](ejemplos/funcion_suma.cs#L18) | Define `sumar` con los parámetros `int a, int b`. El cuerpo se ejecuta al invocarla. |
| [20](ejemplos/funcion_suma.cs#L20) | Termina aquí la función y devuelve `a + b`. |
| [23](ejemplos/funcion_suma.cs#L23) | Muestra sin cambiar de línea `"Ingresa dos numeros: "`. |
| [24](ejemplos/funcion_suma.cs#L24) | Lee el siguiente dato y lo convierte a número para `a`. |
| [25](ejemplos/funcion_suma.cs#L25) | Lee el siguiente dato y lo convierte a número para `b`. |
| [26](ejemplos/funcion_suma.cs#L26) | Imprime `$"{a} + {b} = {sumar(a, b)}"`. |

## [funcion_void_saludar.cs](ejemplos/funcion_void_saludar.cs)

Una función puede mostrar un mensaje sin devolver un valor.
[Original C++](../../Aprendiendo-Cplusplus/05_Funciones/ejemplos/funcion_void_saludar.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `Ana Maria`. Última línea observada: `Tu nombre: Bienvenido, Ana Maria!`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/funcion_void_saludar.cs#L2) | Habilita los tipos de `System`. |
| [4](ejemplos/funcion_void_saludar.cs#L4) | Define `Saludar` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [6](ejemplos/funcion_void_saludar.cs#L6) | Imprime `$"Bienvenido, {nombre}!"`. |
| [9](ejemplos/funcion_void_saludar.cs#L9) | Muestra sin cambiar de línea `"Tu nombre: "`. |
| [10](ejemplos/funcion_void_saludar.cs#L10) | Lee una línea completa para `nombre`. |
| [11](ejemplos/funcion_void_saludar.cs#L11) | Ejecuta `Saludar(nombre)` con los valores disponibles en este punto. |

## [r01_area_perimetro.cs](retos/r01_area_perimetro.cs)

Aplica dos funciones distintas a las mismas dimensiones.
[Original C++](../../Aprendiendo-Cplusplus/05_Funciones/retos/r01_area_perimetro.cpp).

**Enunciado original (C++):**

> RETO r01 - "Area y perimetro de un rectangulo"
> Escribe un programa con funciones:
> 1. Funcion area(double ancho, double alto) que retorna ancho * alto.
> 2. Funcion perimetro(double ancho, double alto) que retorna 2*(ancho+alto).
> 3. En main, pide ancho y alto, llama a ambas y muestra los resultados.
> Pistas: prototipa primero o define las funciones antes de main.

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `2.5 4`. Última línea observada: `Perimetro: 13`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r01_area_perimetro.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r01_area_perimetro.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r01_area_perimetro.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r01_area_perimetro.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r01_area_perimetro.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r01_area_perimetro.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r01_area_perimetro.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r01_area_perimetro.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r01_area_perimetro.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r01_area_perimetro.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r01_area_perimetro.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r01_area_perimetro.cs#L21) | Al llamar a `Area`, evalúa `ancho * alto`. |
| [22](retos/r01_area_perimetro.cs#L22) | Al llamar a `Perimetro`, evalúa `2 * (ancho + alto)`. |
| [24](retos/r01_area_perimetro.cs#L24) | Muestra sin cambiar de línea `"Ancho: "`. |
| [25](retos/r01_area_perimetro.cs#L25) | Lee el siguiente dato y lo convierte a número para `ancho`. |
| [26](retos/r01_area_perimetro.cs#L26) | Muestra sin cambiar de línea `"Alto: "`. |
| [27](retos/r01_area_perimetro.cs#L27) | Lee el siguiente dato y lo convierte a número para `alto`. |
| [28](retos/r01_area_perimetro.cs#L28) | Imprime `$"Area: {Area(ancho, alto):g6}"`. |
| [29](retos/r01_area_perimetro.cs#L29) | Imprime `$"Perimetro: {Perimetro(ancho, alto):g6}"`. |

## [r02_calculadora_funciones.cs](retos/r02_calculadora_funciones.cs)

Cada función realiza una sola operación.
[Original C++](../../Aprendiendo-Cplusplus/05_Funciones/retos/r02_calculadora_funciones.cpp).

**Enunciado original (C++):**

> RETO r02 - "Mini calculadora con funciones"
> Escribe un programa con funciones:
> 1. int sumar(int a, int b)
> 2. int restar(int a, int b)
> 3. int multiplicar(int a, int b)
> 4. double dividir(double a, double b)  (evita el truncado)
> 5. En main, pide 2 numeros y muestra el resultado de las 4 operaciones.
> Pistas: en main: cout << "Suma: " << sumar(x, y) << endl;

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `7 2`. Última línea observada: `Division: 3.5`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r02_calculadora_funciones.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r02_calculadora_funciones.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r02_calculadora_funciones.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r02_calculadora_funciones.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r02_calculadora_funciones.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r02_calculadora_funciones.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r02_calculadora_funciones.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r02_calculadora_funciones.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r02_calculadora_funciones.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r02_calculadora_funciones.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r02_calculadora_funciones.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r02_calculadora_funciones.cs#L21) | Al llamar a `Sumar`, evalúa `a + b`. |
| [22](retos/r02_calculadora_funciones.cs#L22) | Al llamar a `Restar`, evalúa `a - b`. |
| [23](retos/r02_calculadora_funciones.cs#L23) | Al llamar a `Multiplicar`, evalúa `a * b`. |
| [24](retos/r02_calculadora_funciones.cs#L24) | Al llamar a `Dividir`, evalúa `a / b`. |
| [26](retos/r02_calculadora_funciones.cs#L26) | Muestra sin cambiar de línea `"Primer numero: "`. |
| [27](retos/r02_calculadora_funciones.cs#L27) | Lee el siguiente dato y lo convierte a número para `x`. |
| [28](retos/r02_calculadora_funciones.cs#L28) | Muestra sin cambiar de línea `"Segundo numero: "`. |
| [29](retos/r02_calculadora_funciones.cs#L29) | Lee el siguiente dato y lo convierte a número para `y`. |
| [30](retos/r02_calculadora_funciones.cs#L30) | Imprime `$"Suma: {Sumar(x, y)}"`. |
| [31](retos/r02_calculadora_funciones.cs#L31) | Imprime `$"Resta: {Restar(x, y)}"`. |
| [32](retos/r02_calculadora_funciones.cs#L32) | Imprime `$"Producto: {Multiplicar(x, y)}"`. |
| [33](retos/r02_calculadora_funciones.cs#L33) | Toma esta rama si `y != 0` se cumple. |
| [34](retos/r02_calculadora_funciones.cs#L34) | Imprime `$"Division: {Dividir(x, y):g6}"`. |
| [35](retos/r02_calculadora_funciones.cs#L35) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [36](retos/r02_calculadora_funciones.cs#L36) | Imprime `"Division no definida"`. |

## [r03_es_par.cs](retos/r03_es_par.cs)

Comprueba si el residuo al dividir entre dos es cero.
[Original C++](../../Aprendiendo-Cplusplus/05_Funciones/retos/r03_es_par.cpp).

**Enunciado original (C++):**

> RETO r03 - "Es par o impar"
> Escribe un programa:
> 1. Funcion bool esPar(int num) que retorne true si num es par.
> Pista: num % 2 == 0.
> 2. En main, pide un numero, llama esPar y muestra "par" o "impar".
> Pistas: if (esPar(n)) cout << "Es par";

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `0`. Última línea observada: `Numero: Es par`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r03_es_par.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r03_es_par.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [6](retos/r03_es_par.cs#L6) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [7](retos/r03_es_par.cs#L7) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](retos/r03_es_par.cs#L9) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [11](retos/r03_es_par.cs#L11) | Lee una línea completa para `linea`. |
| [12](retos/r03_es_par.cs#L12) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [13](retos/r03_es_par.cs#L13) | Guarda la palabra al final de la cola para una lectura posterior. |
| [15](retos/r03_es_par.cs#L15) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [18](retos/r03_es_par.cs#L18) | Al llamar a `EsPar`, evalúa `numero % 2 == 0`. |
| [19](retos/r03_es_par.cs#L19) | Muestra sin cambiar de línea `"Numero: "`. |
| [20](retos/r03_es_par.cs#L20) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [21](retos/r03_es_par.cs#L21) | Imprime `EsPar(numero) ? "Es par" : "Es impar"`. |
