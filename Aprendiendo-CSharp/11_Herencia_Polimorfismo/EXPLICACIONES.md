# Herencia y polimorfismo: lectura de los programas en C#

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [herencia_estudiante.cs](ejemplos/herencia_estudiante.cs)

El estudiante reutiliza el nombre y el saludo de Persona.
[Original C++](../../Aprendiendo-Cplusplus/11_Herencia_Polimorfismo/ejemplos/herencia_estudiante.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Cristian tiene matricula 100806653`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/herencia_estudiante.cs#L2) | Habilita los tipos de `System`. |
| [4](ejemplos/herencia_estudiante.cs#L4) | Guarda `new Estudiante("Cristian", 100806653)` en `estudiante`. |
| [5](ejemplos/herencia_estudiante.cs#L5) | Ejecuta `estudiante.Saludar()` con los valores disponibles en este punto. |
| [6](ejemplos/herencia_estudiante.cs#L6) | Ejecuta `estudiante.MostrarMatricula()` con los valores disponibles en este punto. |
| [8](ejemplos/herencia_estudiante.cs#L8) | Define `class Persona`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](ejemplos/herencia_estudiante.cs#L10) | Declara `protected string nombre` para usar ese dato con el tipo indicado. |
| [11](ejemplos/herencia_estudiante.cs#L11) | Guarda `nombre; }` en `this.nombre`. |
| [12](ejemplos/herencia_estudiante.cs#L12) | Al llamar a `Saludar`, evalúa `Console.WriteLine($"Hola, soy {nombre}")`. |
| [15](ejemplos/herencia_estudiante.cs#L15) | Define `class Estudiante : Persona`: agrupa los datos o comportamientos que se usarán juntos. |
| [17](ejemplos/herencia_estudiante.cs#L17) | Declara `private int matricula` para usar ese dato con el tipo indicado. |
| [18](ejemplos/herencia_estudiante.cs#L18) | Ejecuta `public Estudiante(string nombre, int matricula) : base(nombre)` con los valores disponibles en este punto. |
| [20](ejemplos/herencia_estudiante.cs#L20) | Guarda `matricula` en `this.matricula`. |
| [22](ejemplos/herencia_estudiante.cs#L22) | Al llamar a `MostrarMatricula`, evalúa `Console.WriteLine($"{nombre} tiene matricula {matricula}")`. |

## [polimorfismo_animal.cs](ejemplos/polimorfismo_animal.cs)

La misma llamada usa el método de la clase concreta de cada objeto.
[Original C++](../../Aprendiendo-Cplusplus/11_Herencia_Polimorfismo/ejemplos/polimorfismo_animal.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Miau`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/polimorfismo_animal.cs#L2) | Habilita los tipos de `System`. |
| [4](ejemplos/polimorfismo_animal.cs#L4) | Ejecuta `Presentar(new Perro())` con los valores disponibles en este punto. |
| [5](ejemplos/polimorfismo_animal.cs#L5) | Ejecuta `Presentar(new Gato())` con los valores disponibles en este punto. |
| [7](ejemplos/polimorfismo_animal.cs#L7) | Al llamar a `Presentar`, evalúa `elemento.Sonar()`. |
| [9](ejemplos/polimorfismo_animal.cs#L9) | Define `class Animal`: agrupa los datos o comportamientos que se usarán juntos. |
| [11](ejemplos/polimorfismo_animal.cs#L11) | Al llamar a `Sonar`, evalúa `Console.WriteLine("... silencio")`. |
| [14](ejemplos/polimorfismo_animal.cs#L14) | Define `class Perro : Animal`: agrupa los datos o comportamientos que se usarán juntos. |
| [16](ejemplos/polimorfismo_animal.cs#L16) | Al llamar a `Sonar`, evalúa `Console.WriteLine("Guau guau")`. |
| [19](ejemplos/polimorfismo_animal.cs#L19) | Define `class Gato : Animal`: agrupa los datos o comportamientos que se usarán juntos. |
| [21](ejemplos/polimorfismo_animal.cs#L21) | Al llamar a `Sonar`, evalúa `Console.WriteLine("Miau")`. |

## [r01_vehiculo.cs](retos/r01_vehiculo.cs)

La misma llamada usa el método de la clase concreta de cada objeto.
[Original C++](../../Aprendiendo-Cplusplus/11_Herencia_Polimorfismo/retos/r01_vehiculo.cpp).

**Enunciado original (C++):**

> RETO r01 - "Vehiculo: Auto y Moto"
> Escribe un programa que:
> 1. Clase base Vehiculo con metodo virtual void mover() y destructor virtual.
> mover() imprime "El vehiculo se mueve".
> 2. Clase Auto : public Vehiculo que sobreescribe mover() -> "El auto avanza".
> 3. Clase Moto : public Vehiculo que sobreescribe mover() -> "La moto acelera".
> 4. En main crea Auto y Moto normales y llama mover().
> Pistas: usa la palabra override en las hijas.

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Sin entrada por teclado. Última línea observada: `La moto acelera`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r01_vehiculo.cs#L2) | Habilita los tipos de `System`. |
| [4](retos/r01_vehiculo.cs#L4) | Ejecuta `Presentar(new Auto())` con los valores disponibles en este punto. |
| [5](retos/r01_vehiculo.cs#L5) | Ejecuta `Presentar(new Moto())` con los valores disponibles en este punto. |
| [7](retos/r01_vehiculo.cs#L7) | Al llamar a `Presentar`, evalúa `elemento.Mover()`. |
| [9](retos/r01_vehiculo.cs#L9) | Define `class Vehiculo`: agrupa los datos o comportamientos que se usarán juntos. |
| [11](retos/r01_vehiculo.cs#L11) | Al llamar a `Mover`, evalúa `Console.WriteLine("El vehiculo se mueve")`. |
| [14](retos/r01_vehiculo.cs#L14) | Define `class Auto : Vehiculo`: agrupa los datos o comportamientos que se usarán juntos. |
| [16](retos/r01_vehiculo.cs#L16) | Al llamar a `Mover`, evalúa `Console.WriteLine("El auto avanza")`. |
| [19](retos/r01_vehiculo.cs#L19) | Define `class Moto : Vehiculo`: agrupa los datos o comportamientos que se usarán juntos. |
| [21](retos/r01_vehiculo.cs#L21) | Al llamar a `Mover`, evalúa `Console.WriteLine("La moto acelera")`. |

## [r02_figuras.cs](retos/r02_figuras.cs)

Dos figuras implementan la operación área con fórmulas distintas.
[Original C++](../../Aprendiendo-Cplusplus/11_Herencia_Polimorfismo/retos/r02_figuras.cpp).

**Enunciado original (C++):**

> RETO r02 - "Figuras geometricas"
> Escribe un programa que:
> 1. Clase base Figura con virtual double area() = 0; (abstracta).
> 2. Clase Circulo : public Figura con radio y area = PI * r * r.
> 3. Clase Rectangulo : public Figura con ancho y alto, area = ancho * alto.
> 4. En main crea un circulo y un rectangulo y muestra su area.
> Pistas: PI puede ser const double PI = 3.1416; Puedes hacer la base abstracta
> (virtual ... = 0) o darle area() que retorne 0.

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Sin entrada por teclado. Última línea observada: `Area: 12`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r02_figuras.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r02_figuras.cs#L3) | Habilita los tipos de `System.Globalization`. |
| [5](retos/r02_figuras.cs#L5) | Fija el punto como separador decimal en la lectura y la impresión. |
| [7](retos/r02_figuras.cs#L7) | Guarda `{ new Circulo(2), new Rectangulo(3, 4) }` en `figuras`. |
| [8](retos/r02_figuras.cs#L8) | Toma un elemento por vuelta según `foreach (Figura figura in figuras)`. |
| [9](retos/r02_figuras.cs#L9) | Imprime `$"Area: {figura.Area():g6}"`. |
| [11](retos/r02_figuras.cs#L11) | Define `abstract class Figura`: agrupa los datos o comportamientos que se usarán juntos. |
| [13](retos/r02_figuras.cs#L13) | Define `class Circulo : Figura`: agrupa los datos o comportamientos que se usarán juntos. |
| [15](retos/r02_figuras.cs#L15) | Declara `private double radio` para usar ese dato con el tipo indicado. |
| [16](retos/r02_figuras.cs#L16) | Guarda `radio; }` en `this.radio`. |
| [17](retos/r02_figuras.cs#L17) | Al llamar a `Area`, evalúa `3.1416 * radio * radio`. |
| [20](retos/r02_figuras.cs#L20) | Define `class Rectangulo : Figura`: agrupa los datos o comportamientos que se usarán juntos. |
| [22](retos/r02_figuras.cs#L22) | Declara `private double ancho, alto` para usar ese dato con el tipo indicado. |
| [23](retos/r02_figuras.cs#L23) | Ejecuta `public Rectangulo(double ancho, double alto)` con los valores disponibles en este punto. |
| [25](retos/r02_figuras.cs#L25) | Guarda `ancho` en `this.ancho`. |
| [26](retos/r02_figuras.cs#L26) | Guarda `alto` en `this.alto`. |
| [28](retos/r02_figuras.cs#L28) | Al llamar a `Area`, evalúa `ancho * alto`. |

## [r03_empleados.cs](retos/r03_empleados.cs)

Cada tipo de empleado sabe calcular su propio salario.
[Original C++](../../Aprendiendo-Cplusplus/11_Herencia_Polimorfismo/retos/r03_empleados.cpp).

**Enunciado original (C++):**

> RETO r03 - "Empleados por tipo de salario"
> Escribe un programa que:
> 1. Clase base Empleado con nombre (protected) y virtual double salario().
> 2. Clase Asalariado : public Empleado con sueldoFijo; salario() = sueldoFijo.
> 3. Clase PorHora : public Empleado con horas y tarifa; salario() = horas*tarifa.
> 4. En main crea un Asalariado y un PorHora y muestra el salario de cada uno.
> Pistas: cada clase hija necesita su constructor que llama al del padre.

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Sin entrada por teclado. Última línea observada: `Luis: 750`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r03_empleados.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r03_empleados.cs#L3) | Habilita los tipos de `System.Globalization`. |
| [5](retos/r03_empleados.cs#L5) | Fija el punto como separador decimal en la lectura y la impresión. |
| [7](retos/r03_empleados.cs#L7) | Guarda `{ new Asalariado("Ana", 1000), new PorHora("Luis", 10, 75) }` en `empleados`. |
| [8](retos/r03_empleados.cs#L8) | Toma un elemento por vuelta según `foreach (Empleado empleado in empleados)`. |
| [9](retos/r03_empleados.cs#L9) | Imprime `$"{empleado.Nombre}: {empleado.Salario():g6}"`. |
| [11](retos/r03_empleados.cs#L11) | Define `abstract class Empleado`: agrupa los datos o comportamientos que se usarán juntos. |
| [13](retos/r03_empleados.cs#L13) | Declara `public string Nombre { get; }` para usar ese dato con el tipo indicado. |
| [14](retos/r03_empleados.cs#L14) | Guarda `nombre; }` en `Nombre`. |
| [15](retos/r03_empleados.cs#L15) | Define `Salario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](retos/r03_empleados.cs#L18) | Define `class Asalariado : Empleado`: agrupa los datos o comportamientos que se usarán juntos. |
| [20](retos/r03_empleados.cs#L20) | Declara `private double sueldo` para usar ese dato con el tipo indicado. |
| [21](retos/r03_empleados.cs#L21) | Guarda `sueldo; }` en `this.sueldo`. |
| [22](retos/r03_empleados.cs#L22) | Al llamar a `Salario`, evalúa `sueldo`. |
| [25](retos/r03_empleados.cs#L25) | Define `class PorHora : Empleado`: agrupa los datos o comportamientos que se usarán juntos. |
| [27](retos/r03_empleados.cs#L27) | Declara `private double horas, tarifa` para usar ese dato con el tipo indicado. |
| [28](retos/r03_empleados.cs#L28) | Ejecuta `public PorHora(string nombre, double horas, double tarifa) : base(nombre)` con los valores disponibles en este punto. |
| [30](retos/r03_empleados.cs#L30) | Guarda `horas` en `this.horas`. |
| [31](retos/r03_empleados.cs#L31) | Guarda `tarifa` en `this.tarifa`. |
| [33](retos/r03_empleados.cs#L33) | Al llamar a `Salario`, evalúa `horas * tarifa`. |
