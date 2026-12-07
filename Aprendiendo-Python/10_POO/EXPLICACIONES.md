# Programación orientada a objetos: lectura de los programas en Python

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [clase_cuenta.py](ejemplos/clase_cuenta.py)

Solo la cuenta puede cambiar su saldo; un retiro inválido no lo altera.
[Original C++](../../Aprendiendo-Cplusplus/10_POO/ejemplos/clase_cuenta.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Saldo: 120`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/clase_cuenta.py#L2) | Define `class Cuenta`: agrupa los datos o comportamientos que se usarán juntos. |
| [3](ejemplos/clase_cuenta.py#L3) | Define `__init__` con los parámetros `self, inicial`. El cuerpo se ejecuta al invocarla. |
| [4](ejemplos/clase_cuenta.py#L4) | Guarda `max(0.0, inicial)` en `self._saldo`. |
| [6](ejemplos/clase_cuenta.py#L6) | Define `depositar` con los parámetros `self, monto`. El cuerpo se ejecuta al invocarla. |
| [7](ejemplos/clase_cuenta.py#L7) | Toma esta rama si `monto > 0` se cumple. |
| [8](ejemplos/clase_cuenta.py#L8) | Añade al valor anterior de `self._saldo` la expresión `monto`. |
| [10](ejemplos/clase_cuenta.py#L10) | Define `retirar` con los parámetros `self, monto`. El cuerpo se ejecuta al invocarla. |
| [11](ejemplos/clase_cuenta.py#L11) | Toma esta rama si `0 < monto <= self._saldo` se cumple. |
| [12](ejemplos/clase_cuenta.py#L12) | Resta del valor anterior de `self._saldo` la expresión `monto`. |
| [13](ejemplos/clase_cuenta.py#L13) | Termina aquí la función y devuelve `True`. |
| [14](ejemplos/clase_cuenta.py#L14) | Termina aquí la función y devuelve `False`. |
| [16](ejemplos/clase_cuenta.py#L16) | Permite consultar el método siguiente como un atributo de solo lectura. |
| [17](ejemplos/clase_cuenta.py#L17) | Define `saldo` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [18](ejemplos/clase_cuenta.py#L18) | Termina aquí la función y devuelve `self._saldo`. |
| [20](ejemplos/clase_cuenta.py#L20) | Guarda `Cuenta(100)` en `cuenta`. |
| [21](ejemplos/clase_cuenta.py#L21) | Ejecuta `cuenta.depositar(50)` con los valores disponibles en este punto. |
| [22](ejemplos/clase_cuenta.py#L22) | Toma esta rama si `cuenta.retirar(30)` se cumple. |
| [23](ejemplos/clase_cuenta.py#L23) | Imprime `"Retiro exitoso"`. |
| [24](ejemplos/clase_cuenta.py#L24) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [25](ejemplos/clase_cuenta.py#L25) | Imprime `"Saldo insuficiente"`. |
| [26](ejemplos/clase_cuenta.py#L26) | Imprime `f"Saldo: {cuenta.saldo:.6g}"`. |

## [clase_estudiante.py](ejemplos/clase_estudiante.py)

El constructor inicializa el objeto y luego se actualiza su nombre.
[Original C++](../../Aprendiendo-Cplusplus/10_POO/ejemplos/clase_estudiante.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Nuevo nombre: Chris`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/clase_estudiante.py#L2) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [3](ejemplos/clase_estudiante.py#L3) | Define `__init__` con los parámetros `self, nombre, edad`. El cuerpo se ejecuta al invocarla. |
| [4](ejemplos/clase_estudiante.py#L4) | Guarda `nombre` en `self.nombre`. |
| [5](ejemplos/clase_estudiante.py#L5) | Guarda `edad` en `self.edad`. |
| [7](ejemplos/clase_estudiante.py#L7) | Define `mostrar` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [8](ejemplos/clase_estudiante.py#L8) | Imprime `f"{self.nombre} ({self.edad} anos)"`. |
| [10](ejemplos/clase_estudiante.py#L10) | Guarda `Estudiante("Cristian", 20)` en `estudiante`. |
| [11](ejemplos/clase_estudiante.py#L11) | Ejecuta `estudiante.mostrar()` con los valores disponibles en este punto. |
| [12](ejemplos/clase_estudiante.py#L12) | Guarda `"Chris"` en `estudiante.nombre`. |
| [13](ejemplos/clase_estudiante.py#L13) | Imprime `f"Nuevo nombre: {estudiante.nombre}"`. |

## [r01_clase_rectangulo.py](retos/r01_clase_rectangulo.py)

Calcula área y perímetro a partir de las dimensiones privadas del mismo objeto.
[Original C++](../../Aprendiendo-Cplusplus/10_POO/retos/r01_clase_rectangulo.cpp).

**Enunciado original (C++):**

> RETO r01 - "Clase Rectangulo"
> Escribe un programa que:
> 1. Cree una clase Rectangulo con atributos privados ancho y alto.
> 2. Constructor Rectangulo(double an, double al).
> 3. Metodos publicos area() y perimetro() (double).
> 4. En main cree un rectangulo y muestre area y perimetro.
> Pistas: la clase se usa igual que un struct, con constructor.

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Sin entrada por teclado. Última línea observada: `Perimetro: 14`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r01_clase_rectangulo.py#L2) | Define `class Rectangulo`: agrupa los datos o comportamientos que se usarán juntos. |
| [3](retos/r01_clase_rectangulo.py#L3) | Define `__init__` con los parámetros `self, ancho, alto`. El cuerpo se ejecuta al invocarla. |
| [4](retos/r01_clase_rectangulo.py#L4) | Guarda `ancho` en `self._ancho`. |
| [5](retos/r01_clase_rectangulo.py#L5) | Guarda `alto` en `self._alto`. |
| [7](retos/r01_clase_rectangulo.py#L7) | Define `area` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [8](retos/r01_clase_rectangulo.py#L8) | Termina aquí la función y devuelve `self._ancho * self._alto`. |
| [10](retos/r01_clase_rectangulo.py#L10) | Define `perimetro` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [11](retos/r01_clase_rectangulo.py#L11) | Termina aquí la función y devuelve `2 * (self._ancho + self._alto)`. |
| [13](retos/r01_clase_rectangulo.py#L13) | Guarda `Rectangulo(3, 4)` en `rectangulo`. |
| [14](retos/r01_clase_rectangulo.py#L14) | Imprime `f"Area: {rectangulo.area():.6g}"`. |
| [15](retos/r01_clase_rectangulo.py#L15) | Imprime `f"Perimetro: {rectangulo.perimetro():.6g}"`. |

## [r02_cuenta_bancaria.py](retos/r02_cuenta_bancaria.py)

Reutiliza el saldo de la misma cuenta durante todo el menú.
[Original C++](../../Aprendiendo-Cplusplus/10_POO/retos/r02_cuenta_bancaria.cpp).

**Enunciado original (C++):**

> RETO r02 - "Cuenta bancaria con menu"
> Escribe un programa con una clase Cuenta:
> 1. Atributo privado double saldo.
> 2. Metodos: depositar(m), retirar(m) (no dejar saldo negativo) y getSaldo().
> 3. En main un do-while menu: 1) Depositar, 2) Retirar, 3) Ver saldo, 4) Salir.
> Pistas: retirar puede ser bool para avisar si fallo.

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `1 100 2 120 2 30 3 4`. Última línea observada: `Opcion:`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r02_cuenta_bancaria.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r02_cuenta_bancaria.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r02_cuenta_bancaria.py#L7) | Define `class Cuenta`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](retos/r02_cuenta_bancaria.py#L8) | Define `__init__` con los parámetros `self, inicial`. El cuerpo se ejecuta al invocarla. |
| [9](retos/r02_cuenta_bancaria.py#L9) | Guarda `max(0.0, inicial)` en `self._saldo`. |
| [11](retos/r02_cuenta_bancaria.py#L11) | Define `depositar` con los parámetros `self, monto`. El cuerpo se ejecuta al invocarla. |
| [12](retos/r02_cuenta_bancaria.py#L12) | Toma esta rama si `monto > 0` se cumple. |
| [13](retos/r02_cuenta_bancaria.py#L13) | Añade al valor anterior de `self._saldo` la expresión `monto`. |
| [15](retos/r02_cuenta_bancaria.py#L15) | Define `retirar` con los parámetros `self, monto`. El cuerpo se ejecuta al invocarla. |
| [16](retos/r02_cuenta_bancaria.py#L16) | Toma esta rama si `0 < monto <= self._saldo` se cumple. |
| [17](retos/r02_cuenta_bancaria.py#L17) | Resta del valor anterior de `self._saldo` la expresión `monto`. |
| [18](retos/r02_cuenta_bancaria.py#L18) | Termina aquí la función y devuelve `True`. |
| [19](retos/r02_cuenta_bancaria.py#L19) | Termina aquí la función y devuelve `False`. |
| [21](retos/r02_cuenta_bancaria.py#L21) | Permite consultar el método siguiente como un atributo de solo lectura. |
| [22](retos/r02_cuenta_bancaria.py#L22) | Define `saldo` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [23](retos/r02_cuenta_bancaria.py#L23) | Termina aquí la función y devuelve `self._saldo`. |
| [25](retos/r02_cuenta_bancaria.py#L25) | Guarda `Cuenta(0)` en `cuenta`. |
| [26](retos/r02_cuenta_bancaria.py#L26) | Repite el bloque mientras `True` se cumple. |
| [27](retos/r02_cuenta_bancaria.py#L27) | Imprime `"1. Depositar  2. Retirar  3. Ver saldo  4. Salir"`. |
| [28](retos/r02_cuenta_bancaria.py#L28) | Muestra sin cambiar de línea `"Opcion: "`. |
| [29](retos/r02_cuenta_bancaria.py#L29) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [30](retos/r02_cuenta_bancaria.py#L30) | Toma esta rama si `opcion == 4` se cumple. |
| [31](retos/r02_cuenta_bancaria.py#L31) | Sale del ciclo o de la alternativa actual. |
| [32](retos/r02_cuenta_bancaria.py#L32) | Toma esta rama si `opcion == 1` se cumple. |
| [33](retos/r02_cuenta_bancaria.py#L33) | Muestra sin cambiar de línea `"Deposito: "`. |
| [34](retos/r02_cuenta_bancaria.py#L34) | Lee el siguiente dato y lo convierte a número para `monto`. |
| [35](retos/r02_cuenta_bancaria.py#L35) | Ejecuta `cuenta.depositar(monto)` con los valores disponibles en este punto. |
| [36](retos/r02_cuenta_bancaria.py#L36) | Toma esta rama si `opcion == 2` se cumple. |
| [37](retos/r02_cuenta_bancaria.py#L37) | Muestra sin cambiar de línea `"Retiro: "`. |
| [38](retos/r02_cuenta_bancaria.py#L38) | Lee el siguiente dato y lo convierte a número para `monto`. |
| [39](retos/r02_cuenta_bancaria.py#L39) | Toma esta rama si `not cuenta.retirar(monto)` se cumple. |
| [40](retos/r02_cuenta_bancaria.py#L40) | Imprime `"Retiro rechazado"`. |
| [41](retos/r02_cuenta_bancaria.py#L41) | Toma esta rama si `opcion == 3` se cumple. |
| [42](retos/r02_cuenta_bancaria.py#L42) | Imprime `f"Saldo: {cuenta.saldo:.6g}"`. |
| [43](retos/r02_cuenta_bancaria.py#L43) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [44](retos/r02_cuenta_bancaria.py#L44) | Imprime `"Opcion invalida"`. |

## [r03_estudiante_validacion.py](retos/r03_estudiante_validacion.py)

El método que asigna la nota protege el intervalo 0–100.
[Original C++](../../Aprendiendo-Cplusplus/10_POO/retos/r03_estudiante_validacion.cpp).

**Enunciado original (C++):**

> RETO r03 - "Clase Estudiante con validacion"
> Escribe un programa que:
> 1. Clase Estudiante privado: nombre y nota (0-100).
> 2. setNota(double n): solo acepta valores entre 0 y 100.
> Si el valor es invalido, guarda 0 y muestra un aviso.
> 3. getNota() y getNombre().
> 4. En main pide un estudiante, pruba nota valida e invalida, muestra estado.
> Pistas: usa el setter para validar, nunca dejes que la nota quede invalida.

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `Ana ↵ 90 110`. Última línea observada: `Ana: 0`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r03_estudiante_validacion.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r03_estudiante_validacion.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r03_estudiante_validacion.py#L7) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](retos/r03_estudiante_validacion.py#L8) | Define `__init__` con los parámetros `self, nombre`. El cuerpo se ejecuta al invocarla. |
| [9](retos/r03_estudiante_validacion.py#L9) | Guarda `nombre` en `self.nombre`. |
| [10](retos/r03_estudiante_validacion.py#L10) | Guarda `0.0` en `self._nota`. |
| [12](retos/r03_estudiante_validacion.py#L12) | Define `asignar_nota` con los parámetros `self, nota`. El cuerpo se ejecuta al invocarla. |
| [13](retos/r03_estudiante_validacion.py#L13) | Toma esta rama si `0 <= nota <= 100` se cumple. |
| [14](retos/r03_estudiante_validacion.py#L14) | Guarda `nota` en `self._nota`. |
| [15](retos/r03_estudiante_validacion.py#L15) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [16](retos/r03_estudiante_validacion.py#L16) | Imprime `"Nota invalida: se guarda 0"`. |
| [17](retos/r03_estudiante_validacion.py#L17) | Guarda `0.0` en `self._nota`. |
| [19](retos/r03_estudiante_validacion.py#L19) | Permite consultar el método siguiente como un atributo de solo lectura. |
| [20](retos/r03_estudiante_validacion.py#L20) | Define `nota` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [21](retos/r03_estudiante_validacion.py#L21) | Termina aquí la función y devuelve `self._nota`. |
| [23](retos/r03_estudiante_validacion.py#L23) | Lee una línea completa para `nombre`. |
| [24](retos/r03_estudiante_validacion.py#L24) | Guarda `Estudiante(nombre)` en `estudiante`. |
| [25](retos/r03_estudiante_validacion.py#L25) | Recorre `intento in range(2)`; el límite final de `range` queda fuera del recorrido. |
| [26](retos/r03_estudiante_validacion.py#L26) | Muestra sin cambiar de línea `"Nota: "`. |
| [27](retos/r03_estudiante_validacion.py#L27) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [28](retos/r03_estudiante_validacion.py#L28) | Ejecuta `estudiante.asignar_nota(nota)` con los valores disponibles en este punto. |
| [29](retos/r03_estudiante_validacion.py#L29) | Imprime `f"{estudiante.nombre}: {estudiante.nota:.6g}"`. |
