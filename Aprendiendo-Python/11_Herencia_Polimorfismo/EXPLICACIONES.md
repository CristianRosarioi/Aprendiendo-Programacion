# Herencia y polimorfismo: lectura de los programas en Python

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [herencia_estudiante.py](ejemplos/herencia_estudiante.py)

El estudiante reutiliza el nombre y el saludo de Persona.
[Original C++](../../Aprendiendo-Cplusplus/11_Herencia_Polimorfismo/ejemplos/herencia_estudiante.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Cristian tiene matricula 100806653`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/herencia_estudiante.py#L2) | Define `class Persona`: agrupa los datos o comportamientos que se usarán juntos. |
| [3](ejemplos/herencia_estudiante.py#L3) | Define `__init__` con los parámetros `self, nombre`. El cuerpo se ejecuta al invocarla. |
| [4](ejemplos/herencia_estudiante.py#L4) | Guarda `nombre` en `self.nombre`. |
| [6](ejemplos/herencia_estudiante.py#L6) | Define `saludar` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [7](ejemplos/herencia_estudiante.py#L7) | Imprime `f"Hola, soy {self.nombre}"`. |
| [9](ejemplos/herencia_estudiante.py#L9) | Define `class Estudiante(Persona)`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](ejemplos/herencia_estudiante.py#L10) | Define `__init__` con los parámetros `self, nombre, matricula`. El cuerpo se ejecuta al invocarla. |
| [11](ejemplos/herencia_estudiante.py#L11) | Ejecuta `super().__init__(nombre)` con los valores disponibles en este punto. |
| [12](ejemplos/herencia_estudiante.py#L12) | Guarda `matricula` en `self.matricula`. |
| [14](ejemplos/herencia_estudiante.py#L14) | Define `mostrar_matricula` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [15](ejemplos/herencia_estudiante.py#L15) | Imprime `f"{self.nombre} tiene matricula {self.matricula}"`. |
| [17](ejemplos/herencia_estudiante.py#L17) | Guarda `Estudiante("Cristian", 100806653)` en `estudiante`. |
| [18](ejemplos/herencia_estudiante.py#L18) | Ejecuta `estudiante.saludar()` con los valores disponibles en este punto. |
| [19](ejemplos/herencia_estudiante.py#L19) | Ejecuta `estudiante.mostrar_matricula()` con los valores disponibles en este punto. |

## [polimorfismo_animal.py](ejemplos/polimorfismo_animal.py)

La misma llamada usa el método de la clase concreta de cada objeto.
[Original C++](../../Aprendiendo-Cplusplus/11_Herencia_Polimorfismo/ejemplos/polimorfismo_animal.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Miau`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/polimorfismo_animal.py#L2) | Define `class Animal`: agrupa los datos o comportamientos que se usarán juntos. |
| [3](ejemplos/polimorfismo_animal.py#L3) | Define `sonar` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [4](ejemplos/polimorfismo_animal.py#L4) | Imprime `"... silencio"`. |
| [6](ejemplos/polimorfismo_animal.py#L6) | Define `class Perro(Animal)`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](ejemplos/polimorfismo_animal.py#L7) | Define `sonar` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [8](ejemplos/polimorfismo_animal.py#L8) | Imprime `"Guau guau"`. |
| [10](ejemplos/polimorfismo_animal.py#L10) | Define `class Gato(Animal)`: agrupa los datos o comportamientos que se usarán juntos. |
| [11](ejemplos/polimorfismo_animal.py#L11) | Define `sonar` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [12](ejemplos/polimorfismo_animal.py#L12) | Imprime `"Miau"`. |
| [14](ejemplos/polimorfismo_animal.py#L14) | Define `presentar` con los parámetros `elemento`. El cuerpo se ejecuta al invocarla. |
| [15](ejemplos/polimorfismo_animal.py#L15) | Ejecuta `elemento.sonar()` con los valores disponibles en este punto. |
| [17](ejemplos/polimorfismo_animal.py#L17) | Ejecuta `presentar(Perro())` con los valores disponibles en este punto. |
| [18](ejemplos/polimorfismo_animal.py#L18) | Ejecuta `presentar(Gato())` con los valores disponibles en este punto. |

## [r01_vehiculo.py](retos/r01_vehiculo.py)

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
| [2](retos/r01_vehiculo.py#L2) | Define `class Vehiculo`: agrupa los datos o comportamientos que se usarán juntos. |
| [3](retos/r01_vehiculo.py#L3) | Define `mover` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [4](retos/r01_vehiculo.py#L4) | Imprime `"El vehiculo se mueve"`. |
| [6](retos/r01_vehiculo.py#L6) | Define `class Auto(Vehiculo)`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](retos/r01_vehiculo.py#L7) | Define `mover` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [8](retos/r01_vehiculo.py#L8) | Imprime `"El auto avanza"`. |
| [10](retos/r01_vehiculo.py#L10) | Define `class Moto(Vehiculo)`: agrupa los datos o comportamientos que se usarán juntos. |
| [11](retos/r01_vehiculo.py#L11) | Define `mover` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [12](retos/r01_vehiculo.py#L12) | Imprime `"La moto acelera"`. |
| [14](retos/r01_vehiculo.py#L14) | Define `presentar` con los parámetros `elemento`. El cuerpo se ejecuta al invocarla. |
| [15](retos/r01_vehiculo.py#L15) | Ejecuta `elemento.mover()` con los valores disponibles en este punto. |
| [17](retos/r01_vehiculo.py#L17) | Ejecuta `presentar(Auto())` con los valores disponibles en este punto. |
| [18](retos/r01_vehiculo.py#L18) | Ejecuta `presentar(Moto())` con los valores disponibles en este punto. |

## [r02_figuras.py](retos/r02_figuras.py)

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
| [2](retos/r02_figuras.py#L2) | Define `class Figura`: agrupa los datos o comportamientos que se usarán juntos. |
| [3](retos/r02_figuras.py#L3) | Define `area` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [4](retos/r02_figuras.py#L4) | Interrumpe esta ruta de ejecución con `NotImplementedError`. |
| [6](retos/r02_figuras.py#L6) | Define `class Circulo(Figura)`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](retos/r02_figuras.py#L7) | Define `__init__` con los parámetros `self, radio`. El cuerpo se ejecuta al invocarla. |
| [8](retos/r02_figuras.py#L8) | Guarda `radio` en `self.radio`. |
| [10](retos/r02_figuras.py#L10) | Define `area` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [11](retos/r02_figuras.py#L11) | Termina aquí la función y devuelve `3.1416 * self.radio ** 2`. |
| [13](retos/r02_figuras.py#L13) | Define `class Rectangulo(Figura)`: agrupa los datos o comportamientos que se usarán juntos. |
| [14](retos/r02_figuras.py#L14) | Define `__init__` con los parámetros `self, ancho, alto`. El cuerpo se ejecuta al invocarla. |
| [15](retos/r02_figuras.py#L15) | Guarda `ancho` en `self.ancho`. |
| [16](retos/r02_figuras.py#L16) | Guarda `alto` en `self.alto`. |
| [18](retos/r02_figuras.py#L18) | Define `area` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [19](retos/r02_figuras.py#L19) | Termina aquí la función y devuelve `self.ancho * self.alto`. |
| [21](retos/r02_figuras.py#L21) | Toma un elemento por vuelta según `for figura in [Circulo(2), Rectangulo(3, 4)]`. |
| [22](retos/r02_figuras.py#L22) | Imprime `f"Area: {figura.area():.6g}"`. |

## [r03_empleados.py](retos/r03_empleados.py)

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
| [2](retos/r03_empleados.py#L2) | Define `class Empleado`: agrupa los datos o comportamientos que se usarán juntos. |
| [3](retos/r03_empleados.py#L3) | Define `__init__` con los parámetros `self, nombre`. El cuerpo se ejecuta al invocarla. |
| [4](retos/r03_empleados.py#L4) | Guarda `nombre` en `self.nombre`. |
| [6](retos/r03_empleados.py#L6) | Define `salario` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [7](retos/r03_empleados.py#L7) | Interrumpe esta ruta de ejecución con `NotImplementedError`. |
| [9](retos/r03_empleados.py#L9) | Define `class Asalariado(Empleado)`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](retos/r03_empleados.py#L10) | Define `__init__` con los parámetros `self, nombre, sueldo`. El cuerpo se ejecuta al invocarla. |
| [11](retos/r03_empleados.py#L11) | Ejecuta `super().__init__(nombre)` con los valores disponibles en este punto. |
| [12](retos/r03_empleados.py#L12) | Guarda `sueldo` en `self.sueldo`. |
| [14](retos/r03_empleados.py#L14) | Define `salario` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [15](retos/r03_empleados.py#L15) | Termina aquí la función y devuelve `self.sueldo`. |
| [17](retos/r03_empleados.py#L17) | Define `class PorHora(Empleado)`: agrupa los datos o comportamientos que se usarán juntos. |
| [18](retos/r03_empleados.py#L18) | Define `__init__` con los parámetros `self, nombre, horas, tarifa`. El cuerpo se ejecuta al invocarla. |
| [19](retos/r03_empleados.py#L19) | Ejecuta `super().__init__(nombre)` con los valores disponibles en este punto. |
| [20](retos/r03_empleados.py#L20) | Guarda `horas` en `self.horas`. |
| [21](retos/r03_empleados.py#L21) | Guarda `tarifa` en `self.tarifa`. |
| [23](retos/r03_empleados.py#L23) | Define `salario` con los parámetros `self`. El cuerpo se ejecuta al invocarla. |
| [24](retos/r03_empleados.py#L24) | Termina aquí la función y devuelve `self.horas * self.tarifa`. |
| [26](retos/r03_empleados.py#L26) | Toma un elemento por vuelta según `for empleado in [Asalariado("Ana", 1000), PorHora("Luis", 10, 75)]`. |
| [27](retos/r03_empleados.py#L27) | Imprime `f"{empleado.nombre}: {empleado.salario():.6g}"`. |
