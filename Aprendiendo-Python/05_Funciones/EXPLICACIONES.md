# Funciones: lectura de los programas en Python

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [funcion_promedio.py](ejemplos/funcion_promedio.py)

Una función recibe los operandos y devuelve el resultado al programa principal.
[Original C++](../../Aprendiendo-Cplusplus/05_Funciones/ejemplos/funcion_promedio.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `3 4 5`. Última línea observada: `Ingresa 3 notas: Promedio: 4`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/funcion_promedio.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ejemplos/funcion_promedio.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](ejemplos/funcion_promedio.py#L7) | Define `promedio` con los parámetros `a, b, c`. El cuerpo se ejecuta al invocarla. |
| [8](ejemplos/funcion_promedio.py#L8) | Termina aquí la función y devuelve `(a + b + c) / 3.0`. |
| [10](ejemplos/funcion_promedio.py#L10) | Muestra sin cambiar de línea `"Ingresa 3 notas: "`. |
| [11](ejemplos/funcion_promedio.py#L11) | Lee el siguiente dato y lo convierte a número para `a`. |
| [12](ejemplos/funcion_promedio.py#L12) | Lee el siguiente dato y lo convierte a número para `b`. |
| [13](ejemplos/funcion_promedio.py#L13) | Lee el siguiente dato y lo convierte a número para `c`. |
| [14](ejemplos/funcion_promedio.py#L14) | Imprime `f"Promedio: {promedio(a, b, c):.6g}"`. |

## [funcion_suma.py](ejemplos/funcion_suma.py)

Una función recibe los operandos y devuelve el resultado al programa principal.
[Original C++](../../Aprendiendo-Cplusplus/05_Funciones/ejemplos/funcion_suma.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `5 -8`. Última línea observada: `Ingresa dos numeros: 5 + -8 = -3`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/funcion_suma.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ejemplos/funcion_suma.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](ejemplos/funcion_suma.py#L7) | Define `sumar` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [8](ejemplos/funcion_suma.py#L8) | Termina aquí la función y devuelve `a + b`. |
| [10](ejemplos/funcion_suma.py#L10) | Muestra sin cambiar de línea `"Ingresa dos numeros: "`. |
| [11](ejemplos/funcion_suma.py#L11) | Lee el siguiente dato y lo convierte a número para `a`. |
| [12](ejemplos/funcion_suma.py#L12) | Lee el siguiente dato y lo convierte a número para `b`. |
| [13](ejemplos/funcion_suma.py#L13) | Imprime `f"{a} + {b} = {sumar(a, b)}"`. |

## [funcion_void_saludar.py](ejemplos/funcion_void_saludar.py)

Una función puede mostrar un mensaje sin devolver un valor.
[Original C++](../../Aprendiendo-Cplusplus/05_Funciones/ejemplos/funcion_void_saludar.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `Ana Maria`. Última línea observada: `Tu nombre: Bienvenido, Ana Maria!`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/funcion_void_saludar.py#L2) | Define `saludar` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [3](ejemplos/funcion_void_saludar.py#L3) | Imprime `f"Bienvenido, {nombre}!"`. |
| [5](ejemplos/funcion_void_saludar.py#L5) | Lee una línea completa para `nombre`. |
| [6](ejemplos/funcion_void_saludar.py#L6) | Ejecuta `saludar(nombre)` con los valores disponibles en este punto. |

## [r01_area_perimetro.py](retos/r01_area_perimetro.py)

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
| [2](retos/r01_area_perimetro.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r01_area_perimetro.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r01_area_perimetro.py#L7) | Define `area` con los parámetros `ancho, alto`. El cuerpo se ejecuta al invocarla. |
| [8](retos/r01_area_perimetro.py#L8) | Termina aquí la función y devuelve `ancho * alto`. |
| [10](retos/r01_area_perimetro.py#L10) | Define `perimetro` con los parámetros `ancho, alto`. El cuerpo se ejecuta al invocarla. |
| [11](retos/r01_area_perimetro.py#L11) | Termina aquí la función y devuelve `2 * (ancho + alto)`. |
| [13](retos/r01_area_perimetro.py#L13) | Muestra sin cambiar de línea `"Ancho: "`. |
| [14](retos/r01_area_perimetro.py#L14) | Lee el siguiente dato y lo convierte a número para `ancho`. |
| [15](retos/r01_area_perimetro.py#L15) | Muestra sin cambiar de línea `"Alto: "`. |
| [16](retos/r01_area_perimetro.py#L16) | Lee el siguiente dato y lo convierte a número para `alto`. |
| [17](retos/r01_area_perimetro.py#L17) | Imprime `f"Area: {area(ancho, alto):.6g}"`. |
| [18](retos/r01_area_perimetro.py#L18) | Imprime `f"Perimetro: {perimetro(ancho, alto):.6g}"`. |

## [r02_calculadora_funciones.py](retos/r02_calculadora_funciones.py)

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
| [2](retos/r02_calculadora_funciones.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r02_calculadora_funciones.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r02_calculadora_funciones.py#L7) | Define `sumar` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [8](retos/r02_calculadora_funciones.py#L8) | Termina aquí la función y devuelve `a + b`. |
| [10](retos/r02_calculadora_funciones.py#L10) | Define `restar` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [11](retos/r02_calculadora_funciones.py#L11) | Termina aquí la función y devuelve `a - b`. |
| [13](retos/r02_calculadora_funciones.py#L13) | Define `multiplicar` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [14](retos/r02_calculadora_funciones.py#L14) | Termina aquí la función y devuelve `a * b`. |
| [16](retos/r02_calculadora_funciones.py#L16) | Define `dividir` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [17](retos/r02_calculadora_funciones.py#L17) | Termina aquí la función y devuelve `a / b`. |
| [19](retos/r02_calculadora_funciones.py#L19) | Muestra sin cambiar de línea `"Primer numero: "`. |
| [20](retos/r02_calculadora_funciones.py#L20) | Lee el siguiente dato y lo convierte a número para `x`. |
| [21](retos/r02_calculadora_funciones.py#L21) | Muestra sin cambiar de línea `"Segundo numero: "`. |
| [22](retos/r02_calculadora_funciones.py#L22) | Lee el siguiente dato y lo convierte a número para `y`. |
| [23](retos/r02_calculadora_funciones.py#L23) | Imprime `f"Suma: {sumar(x, y)}"`. |
| [24](retos/r02_calculadora_funciones.py#L24) | Imprime `f"Resta: {restar(x, y)}"`. |
| [25](retos/r02_calculadora_funciones.py#L25) | Imprime `f"Producto: {multiplicar(x, y)}"`. |
| [26](retos/r02_calculadora_funciones.py#L26) | Toma esta rama si `y != 0` se cumple. |
| [27](retos/r02_calculadora_funciones.py#L27) | Imprime `f"Division: {dividir(x, y):.6g}"`. |
| [28](retos/r02_calculadora_funciones.py#L28) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [29](retos/r02_calculadora_funciones.py#L29) | Imprime `"Division no definida"`. |

## [r03_es_par.py](retos/r03_es_par.py)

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
| [2](retos/r03_es_par.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r03_es_par.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r03_es_par.py#L7) | Define `es_par` con los parámetros `numero`. El cuerpo se ejecuta al invocarla. |
| [8](retos/r03_es_par.py#L8) | Termina aquí la función y devuelve `numero % 2 == 0`. |
| [10](retos/r03_es_par.py#L10) | Muestra sin cambiar de línea `"Numero: "`. |
| [11](retos/r03_es_par.py#L11) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [12](retos/r03_es_par.py#L12) | Imprime `"Es par" if es_par(numero) else "Es impar"`. |
