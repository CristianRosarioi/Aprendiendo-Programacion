# Programación orientada a objetos: lectura de los programas en C#

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [clase_cuenta.cs](ejemplos/clase_cuenta.cs)

Solo la cuenta puede cambiar su saldo; un retiro inválido no lo altera.
[Original C++](../../Aprendiendo-Cplusplus/10_POO/ejemplos/clase_cuenta.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Saldo: 120`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/clase_cuenta.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/clase_cuenta.cs#L3) | Habilita los tipos de `System.Globalization`. |
| [5](ejemplos/clase_cuenta.cs#L5) | Fija el punto como separador decimal en la lectura y la impresión. |
| [7](ejemplos/clase_cuenta.cs#L7) | Guarda `new Cuenta(100)` en `cuenta`. |
| [8](ejemplos/clase_cuenta.cs#L8) | Ejecuta `cuenta.Depositar(50)` con los valores disponibles en este punto. |
| [9](ejemplos/clase_cuenta.cs#L9) | Toma esta rama si `cuenta.Retirar(30)` se cumple. |
| [10](ejemplos/clase_cuenta.cs#L10) | Imprime `"Retiro exitoso"`. |
| [11](ejemplos/clase_cuenta.cs#L11) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [12](ejemplos/clase_cuenta.cs#L12) | Imprime `"Saldo insuficiente"`. |
| [13](ejemplos/clase_cuenta.cs#L13) | Imprime `$"Saldo: {cuenta.Saldo:g6}"`. |
| [15](ejemplos/clase_cuenta.cs#L15) | Define `class Cuenta`: agrupa los datos o comportamientos que se usarán juntos. |
| [17](ejemplos/clase_cuenta.cs#L17) | Declara `public double Saldo { get; private set; }` para usar ese dato con el tipo indicado. |
| [19](ejemplos/clase_cuenta.cs#L19) | Guarda `Math.Max(0, inicial); }` en `Saldo`. |
| [21](ejemplos/clase_cuenta.cs#L21) | Define `Depositar` con los parámetros `double monto`. El cuerpo se ejecuta al invocarla. |
| [23](ejemplos/clase_cuenta.cs#L23) | Toma esta rama si `(monto > 0) Saldo += monto` se cumple. |
| [26](ejemplos/clase_cuenta.cs#L26) | Define `Retirar` con los parámetros `double monto`. El cuerpo se ejecuta al invocarla. |
| [28](ejemplos/clase_cuenta.cs#L28) | Toma esta rama si `(monto <= 0 \|\| monto > Saldo) return false` se cumple. |
| [29](ejemplos/clase_cuenta.cs#L29) | Resta del valor anterior de `Saldo` la expresión `monto`. |
| [30](ejemplos/clase_cuenta.cs#L30) | Termina aquí la función y devuelve `true`. |

## [clase_estudiante.cs](ejemplos/clase_estudiante.cs)

El constructor inicializa el objeto y luego se actualiza su nombre.
[Original C++](../../Aprendiendo-Cplusplus/10_POO/ejemplos/clase_estudiante.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Nuevo nombre: Chris`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/clase_estudiante.cs#L2) | Habilita los tipos de `System`. |
| [4](ejemplos/clase_estudiante.cs#L4) | Guarda `new Estudiante("Cristian", 20)` en `estudiante`. |
| [5](ejemplos/clase_estudiante.cs#L5) | Ejecuta `estudiante.Mostrar()` con los valores disponibles en este punto. |
| [6](ejemplos/clase_estudiante.cs#L6) | Guarda `"Chris"` en `estudiante.Nombre`. |
| [7](ejemplos/clase_estudiante.cs#L7) | Imprime `$"Nuevo nombre: {estudiante.Nombre}"`. |
| [9](ejemplos/clase_estudiante.cs#L9) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [11](ejemplos/clase_estudiante.cs#L11) | Declara `public string Nombre { get; set; }` para usar ese dato con el tipo indicado. |
| [12](ejemplos/clase_estudiante.cs#L12) | Declara `private int edad` para usar ese dato con el tipo indicado. |
| [14](ejemplos/clase_estudiante.cs#L14) | Ejecuta `public Estudiante(string nombre, int edad)` con los valores disponibles en este punto. |
| [16](ejemplos/clase_estudiante.cs#L16) | Guarda `nombre` en `Nombre`. |
| [17](ejemplos/clase_estudiante.cs#L17) | Guarda `edad` en `this.edad`. |
| [20](ejemplos/clase_estudiante.cs#L20) | Al llamar a `Mostrar`, evalúa `Console.WriteLine($"{Nombre} ({edad} anos)")`. |

## [r01_clase_rectangulo.cs](retos/r01_clase_rectangulo.cs)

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
| [2](retos/r01_clase_rectangulo.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r01_clase_rectangulo.cs#L3) | Habilita los tipos de `System.Globalization`. |
| [5](retos/r01_clase_rectangulo.cs#L5) | Fija el punto como separador decimal en la lectura y la impresión. |
| [7](retos/r01_clase_rectangulo.cs#L7) | Guarda `new Rectangulo(3, 4)` en `rectangulo`. |
| [8](retos/r01_clase_rectangulo.cs#L8) | Imprime `$"Area: {rectangulo.Area():g6}"`. |
| [9](retos/r01_clase_rectangulo.cs#L9) | Imprime `$"Perimetro: {rectangulo.Perimetro():g6}"`. |
| [11](retos/r01_clase_rectangulo.cs#L11) | Define `class Rectangulo`: agrupa los datos o comportamientos que se usarán juntos. |
| [13](retos/r01_clase_rectangulo.cs#L13) | Declara `private readonly double ancho, alto` para usar ese dato con el tipo indicado. |
| [14](retos/r01_clase_rectangulo.cs#L14) | Ejecuta `public Rectangulo(double ancho, double alto)` con los valores disponibles en este punto. |
| [16](retos/r01_clase_rectangulo.cs#L16) | Guarda `ancho` en `this.ancho`. |
| [17](retos/r01_clase_rectangulo.cs#L17) | Guarda `alto` en `this.alto`. |
| [19](retos/r01_clase_rectangulo.cs#L19) | Al llamar a `Area`, evalúa `ancho * alto`. |
| [20](retos/r01_clase_rectangulo.cs#L20) | Al llamar a `Perimetro`, evalúa `2 * (ancho + alto)`. |

## [r02_cuenta_bancaria.cs](retos/r02_cuenta_bancaria.cs)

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
| [2](retos/r02_cuenta_bancaria.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r02_cuenta_bancaria.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r02_cuenta_bancaria.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r02_cuenta_bancaria.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r02_cuenta_bancaria.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r02_cuenta_bancaria.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r02_cuenta_bancaria.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r02_cuenta_bancaria.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r02_cuenta_bancaria.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r02_cuenta_bancaria.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r02_cuenta_bancaria.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r02_cuenta_bancaria.cs#L21) | Guarda `new Cuenta(0)` en `cuenta`. |
| [22](retos/r02_cuenta_bancaria.cs#L22) | Repite el bloque mientras `true` se cumple. |
| [24](retos/r02_cuenta_bancaria.cs#L24) | Imprime `"1. Depositar  2. Retirar  3. Ver saldo  4. Salir"`. |
| [25](retos/r02_cuenta_bancaria.cs#L25) | Muestra sin cambiar de línea `"Opcion: "`. |
| [26](retos/r02_cuenta_bancaria.cs#L26) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [27](retos/r02_cuenta_bancaria.cs#L27) | Toma esta rama si `(opcion == 4) break` se cumple. |
| [28](retos/r02_cuenta_bancaria.cs#L28) | Selecciona `switch (opcion)` dentro de las alternativas del menú o de la clasificación. |
| [30](retos/r02_cuenta_bancaria.cs#L30) | Selecciona `case 1` dentro de las alternativas del menú o de la clasificación. |
| [31](retos/r02_cuenta_bancaria.cs#L31) | Muestra sin cambiar de línea `"Deposito: "`. |
| [32](retos/r02_cuenta_bancaria.cs#L32) | Lee el siguiente dato y lo convierte a número para `deposito`. |
| [33](retos/r02_cuenta_bancaria.cs#L33) | Ejecuta `cuenta.Depositar(deposito)` con los valores disponibles en este punto. |
| [34](retos/r02_cuenta_bancaria.cs#L34) | Sale del ciclo o de la alternativa actual. |
| [35](retos/r02_cuenta_bancaria.cs#L35) | Selecciona `case 2` dentro de las alternativas del menú o de la clasificación. |
| [36](retos/r02_cuenta_bancaria.cs#L36) | Muestra sin cambiar de línea `"Retiro: "`. |
| [37](retos/r02_cuenta_bancaria.cs#L37) | Lee el siguiente dato y lo convierte a número para `retiro`. |
| [38](retos/r02_cuenta_bancaria.cs#L38) | Toma esta rama si `!cuenta.Retirar(retiro)` se cumple. |
| [39](retos/r02_cuenta_bancaria.cs#L39) | Imprime `"Retiro rechazado"`. |
| [40](retos/r02_cuenta_bancaria.cs#L40) | Sale del ciclo o de la alternativa actual. |
| [41](retos/r02_cuenta_bancaria.cs#L41) | Selecciona `case 3` dentro de las alternativas del menú o de la clasificación. |
| [42](retos/r02_cuenta_bancaria.cs#L42) | Imprime `$"Saldo: {cuenta.Saldo:g6}"`. |
| [43](retos/r02_cuenta_bancaria.cs#L43) | Sale del ciclo o de la alternativa actual. |
| [44](retos/r02_cuenta_bancaria.cs#L44) | Selecciona `default` dentro de las alternativas del menú o de la clasificación. |
| [45](retos/r02_cuenta_bancaria.cs#L45) | Imprime `"Opcion invalida"`. |
| [46](retos/r02_cuenta_bancaria.cs#L46) | Sale del ciclo o de la alternativa actual. |
| [50](retos/r02_cuenta_bancaria.cs#L50) | Define `class Cuenta`: agrupa los datos o comportamientos que se usarán juntos. |
| [52](retos/r02_cuenta_bancaria.cs#L52) | Declara `public double Saldo { get; private set; }` para usar ese dato con el tipo indicado. |
| [54](retos/r02_cuenta_bancaria.cs#L54) | Guarda `Math.Max(0, inicial); }` en `Saldo`. |
| [56](retos/r02_cuenta_bancaria.cs#L56) | Define `Depositar` con los parámetros `double monto`. El cuerpo se ejecuta al invocarla. |
| [58](retos/r02_cuenta_bancaria.cs#L58) | Toma esta rama si `(monto > 0) Saldo += monto` se cumple. |
| [61](retos/r02_cuenta_bancaria.cs#L61) | Define `Retirar` con los parámetros `double monto`. El cuerpo se ejecuta al invocarla. |
| [63](retos/r02_cuenta_bancaria.cs#L63) | Toma esta rama si `(monto <= 0 \|\| monto > Saldo) return false` se cumple. |
| [64](retos/r02_cuenta_bancaria.cs#L64) | Resta del valor anterior de `Saldo` la expresión `monto`. |
| [65](retos/r02_cuenta_bancaria.cs#L65) | Termina aquí la función y devuelve `true`. |

## [r03_estudiante_validacion.cs](retos/r03_estudiante_validacion.cs)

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
| [2](retos/r03_estudiante_validacion.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r03_estudiante_validacion.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r03_estudiante_validacion.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r03_estudiante_validacion.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r03_estudiante_validacion.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r03_estudiante_validacion.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r03_estudiante_validacion.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r03_estudiante_validacion.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r03_estudiante_validacion.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r03_estudiante_validacion.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r03_estudiante_validacion.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r03_estudiante_validacion.cs#L21) | Muestra sin cambiar de línea `"Nombre: "`. |
| [22](retos/r03_estudiante_validacion.cs#L22) | Lee una línea completa para `nombre`. |
| [23](retos/r03_estudiante_validacion.cs#L23) | Guarda `new Estudiante(nombre)` en `estudiante`. |
| [24](retos/r03_estudiante_validacion.cs#L24) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 2; i++`. |
| [26](retos/r03_estudiante_validacion.cs#L26) | Muestra sin cambiar de línea `"Nota: "`. |
| [27](retos/r03_estudiante_validacion.cs#L27) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [28](retos/r03_estudiante_validacion.cs#L28) | Ejecuta `estudiante.AsignarNota(nota)` con los valores disponibles en este punto. |
| [29](retos/r03_estudiante_validacion.cs#L29) | Imprime `$"{estudiante.Nombre}: {estudiante.Nota:g6}"`. |
| [32](retos/r03_estudiante_validacion.cs#L32) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [34](retos/r03_estudiante_validacion.cs#L34) | Declara `public string Nombre { get; }` para usar ese dato con el tipo indicado. |
| [35](retos/r03_estudiante_validacion.cs#L35) | Declara `public double Nota { get; private set; }` para usar ese dato con el tipo indicado. |
| [36](retos/r03_estudiante_validacion.cs#L36) | Guarda `nombre; }` en `Nombre`. |
| [37](retos/r03_estudiante_validacion.cs#L37) | Define `AsignarNota` con los parámetros `double nota`. El cuerpo se ejecuta al invocarla. |
| [39](retos/r03_estudiante_validacion.cs#L39) | Toma esta rama si `(nota >= 0 && nota <= 100) Nota = nota` se cumple. |
| [40](retos/r03_estudiante_validacion.cs#L40) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [42](retos/r03_estudiante_validacion.cs#L42) | Imprime `"Nota invalida: se guarda 0"`. |
| [43](retos/r03_estudiante_validacion.cs#L43) | Guarda `0` en `Nota`. |
