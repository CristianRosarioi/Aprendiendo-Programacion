# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Tarea1.py](Tarea1.py)

Sigue los datos desde el mensaje «ingrese el prime numero» hasta «el residuo es».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/Tarea1.cpp).

**Prueba:** comparación con C++. Entrada: `7 3`.

<a id="tarea1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea1.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="tarea1-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Tarea1.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Tarea1.py#L5) | Guarda `0` en `num1`. |
| [6](Tarea1.py#L6) | Guarda `0` en `num2`. |
| [7](Tarea1.py#L7) | Muestra sin cambiar de línea `"ingrese el prime numero: "`. |
| [8](Tarea1.py#L8) | Lee el siguiente dato y lo convierte a número para `num1`. |
| [9](Tarea1.py#L9) | Muestra sin cambiar de línea `"ingrese el sefundo numero: "`. |
| [10](Tarea1.py#L10) | Lee el siguiente dato y lo convierte a número para `num2`. |
| [11](Tarea1.py#L11) | Imprime `f"la suma es: {num1 + num2}"`. |
| [12](Tarea1.py#L12) | Imprime `f"la resta es:{num1 - num2}"`. |
| [13](Tarea1.py#L13) | Imprime `f"la multiplicacion es:{num1 * num2}"`. |
| [14](Tarea1.py#L14) | Imprime `f"la division es:{int(num1 / num2)}"`. |
| [15](Tarea1.py#L15) | Imprime `f"el residuo es:{residuo(num1, num2)}"`. |
| [16](Tarea1.py#L16) | Termina aquí la función y devuelve `0`. |

<a id="tarea1-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](Tarea1.py#L18) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [19](Tarea1.py#L19) | Termina aquí la función y devuelve `next(palabras)`. |
| [21](Tarea1.py#L21) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="tarea1-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](Tarea1.py#L23) | Define `residuo` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [25](Tarea1.py#L25) | Guarda `abs(a) % abs(b)` en `resto`. |
| [26](Tarea1.py#L26) | Termina aquí la función y devuelve `-resto if a < 0 else resto`. |

<a id="tarea1-l28"></a>

| Línea | Qué hace |
|---:|---|
| [28](Tarea1.py#L28) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [29](Tarea1.py#L29) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Tarea2.py](Tarea2.py)

Sigue los datos desde el mensaje «Ingrese el primer numero» hasta «El promedio es».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/Tarea2.cpp).

**Prueba:** comparación con C++. Entrada: `5 6 7`.

<a id="tarea2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea2.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="tarea2-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Tarea2.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Tarea2.py#L5) | Guarda `0.0` en `num1`. |
| [6](Tarea2.py#L6) | Guarda `0.0` en `num2`. |
| [7](Tarea2.py#L7) | Guarda `0.0` en `num3`. |
| [8](Tarea2.py#L8) | Guarda `0.0` en `promedio`. |
| [9](Tarea2.py#L9) | Muestra sin cambiar de línea `"Ingrese el primer numero: "`. |
| [10](Tarea2.py#L10) | Lee el siguiente dato y lo convierte a número para `num1`. |
| [11](Tarea2.py#L11) | Muestra sin cambiar de línea `"Ingrese el segundo numero: "`. |
| [12](Tarea2.py#L12) | Lee el siguiente dato y lo convierte a número para `num2`. |
| [13](Tarea2.py#L13) | Muestra sin cambiar de línea `"Ingrese el tercer numero: "`. |
| [14](Tarea2.py#L14) | Lee el siguiente dato y lo convierte a número para `num3`. |
| [15](Tarea2.py#L15) | Guarda `(num1 + num2 + num3) / 3` en `promedio`. |
| [16](Tarea2.py#L16) | Imprime `f"El promedio es: {promedio:.6g}"`. |
| [17](Tarea2.py#L17) | Termina aquí la función y devuelve `0`. |

<a id="tarea2-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](Tarea2.py#L19) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [20](Tarea2.py#L20) | Termina aquí la función y devuelve `next(palabras)`. |
| [22](Tarea2.py#L22) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="tarea2-l24"></a>

| Línea | Qué hace |
|---:|---|
| [24](Tarea2.py#L24) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [25](Tarea2.py#L25) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Tarea3.py](Tarea3.py)

Escribir un programa que le solicite al usuario introducir su nombre (utilice una variable tipo char -arreglo de char [30]- para almacenar el valor) y la edad (puede almacenarla en una variable tipo int) e imprima “Hola nombre, usted tiene XX años”, donde nombre representa el dato leído por teclado y XX la edad. Considere que la persona puede tener dos nombres (ver cin.getline() y cin.ignore()).
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/Tarea3.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz ↵ 21`.

<a id="tarea3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea3.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="tarea3-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Tarea3.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Tarea3.py#L5) | Guarda `""` en `nombre`. |
| [6](Tarea3.py#L6) | Guarda `0` en `edad`. |
| [7](Tarea3.py#L7) | Muestra sin cambiar de línea `"Ingrese su nombre: "`. |
| [8](Tarea3.py#L8) | Lee una línea completa para `nombre`. |
| [10](Tarea3.py#L10) | Muestra sin cambiar de línea `"Ingrese su edad: "`. |
| [11](Tarea3.py#L11) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [12](Tarea3.py#L12) | Imprime `f"Hola {nombre}, usted tiene {edad} años."`. |
| [13](Tarea3.py#L13) | Termina aquí la función y devuelve `0`. |
| [16](Tarea3.py#L16) | Guarda `""` en `pendiente`. |

Líneas [18–24](Tarea3.py#L18): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [25–32](Tarea3.py#L25): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [33–42](Tarea3.py#L33): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [43–49](Tarea3.py#L43): `def leer_linea_consola():`. Las instrucciones se repiten en [ej0.py, desde la línea 236](../ExamenFinal/ej0.py#L236); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#ej0-l236).

<a id="tarea3-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](Tarea3.py#L50) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [51](Tarea3.py#L51) | Ejecuta el programa principal y entrega su código de salida al sistema. |
