# Aprendiendo C#

Estudia los mismos ejercicios que en [C++](../Aprendiendo-Cplusplus/README.md) y [Python](../Aprendiendo-Python/README.md). Cada unidad tiene teoría, código comentado, explicaciones línea por línea y una comparación entre lenguajes.

**Para empezar:** [guía básica](Aprende_CSharp.md) · [tipos de datos](Fundamentos/Tipos_de_datos.md) · [ejecución en Windows](CristianObsidianTrabajo/Compilar%20CMD%20Windows.md).

## Unidades

| Unidad | Lectura del código | Tres lenguajes |
|---|---|---|
| [01 · Sintaxis básica](01_Sintaxis_Basica/teoria.md) | [Explicaciones](01_Sintaxis_Basica/EXPLICACIONES.md) | [Comparación](01_Sintaxis_Basica/COMPARACION.md) |
| [02 · Operadores](02_Operadores/teoria.md) | [Explicaciones](02_Operadores/EXPLICACIONES.md) | [Comparación](02_Operadores/COMPARACION.md) |
| [03 · Condicionales](03_Condicionales/teoria.md) | [Explicaciones](03_Condicionales/EXPLICACIONES.md) | [Comparación](03_Condicionales/COMPARACION.md) |
| [04 · Bucles](04_Bucles/teoria.md) | [Explicaciones](04_Bucles/EXPLICACIONES.md) | [Comparación](04_Bucles/COMPARACION.md) |
| [05 · Funciones](05_Funciones/teoria.md) | [Explicaciones](05_Funciones/EXPLICACIONES.md) | [Comparación](05_Funciones/COMPARACION.md) |
| [06 · Arreglos y vectores](06_Arrays_y_Vectores/teoria.md) | [Explicaciones](06_Arrays_y_Vectores/EXPLICACIONES.md) | [Comparación](06_Arrays_y_Vectores/COMPARACION.md) |
| [07 · Cadenas de caracteres](07_Strings/teoria.md) | [Explicaciones](07_Strings/EXPLICACIONES.md) | [Comparación](07_Strings/COMPARACION.md) |
| [08 · Registros y enumeraciones](08_Structs_y_Enums/teoria.md) | [Explicaciones](08_Structs_y_Enums/EXPLICACIONES.md) | [Comparación](08_Structs_y_Enums/COMPARACION.md) |
| [09 · Punteros y referencias](09_Punteros_y_Referencias/teoria.md) | [Explicaciones](09_Punteros_y_Referencias/EXPLICACIONES.md) | [Comparación](09_Punteros_y_Referencias/COMPARACION.md) |
| [10 · Programación orientada a objetos](10_POO/teoria.md) | [Explicaciones](10_POO/EXPLICACIONES.md) | [Comparación](10_POO/COMPARACION.md) |
| [11 · Herencia y polimorfismo](11_Herencia_Polimorfismo/teoria.md) | [Explicaciones](11_Herencia_Polimorfismo/EXPLICACIONES.md) | [Comparación](11_Herencia_Polimorfismo/COMPARACION.md) |
| [12 · Memoria y archivos](12_Memoria_y_Archivos/teoria.md) | [Explicaciones](12_Memoria_y_Archivos/EXPLICACIONES.md) | [Comparación](12_Memoria_y_Archivos/COMPARACION.md) |
| [13 · Colecciones, recorridos y funciones anónimas](13_STL_y_Cpp_Moderno/teoria.md) | [Explicaciones](13_STL_y_Cpp_Moderno/EXPLICACIONES.md) | [Comparación](13_STL_y_Cpp_Moderno/COMPARACION.md) |

## Prácticas

- [Universidad](Universidad/README.md): siete tareas con sus ejemplos, parciales, examen y examen final de ventas.
- [Pruebas provisionales](z_Pruebas%20provisionales/EXPLICACIONES.md): argumentos de consola y matriz de consumo.

## Ejecutar

Desde la raíz del repositorio, con el **SDK de .NET 10 o posterior**:

```bash
dotnet run --file Aprendiendo-CSharp/01_Sintaxis_Basica/ejemplos/Hola_mundo.cs
```

Para un menú con archivos, sitúate en la carpeta del programa: los nombres como `usuarios.txt` y `menu.txt` son relativos a tu directorio de trabajo. Las cuentas de estudio del sistema de ventas se explican en [ExamenFinal](Universidad/ExamenFinal/COMPARACION.md).

En un proyecto multifichero ejecuta solo su entrada. Ejemplo desde la raíz:

```bash
cd Aprendiendo-CSharp/Universidad/ExamenFinal/Posibilidades/03_Proyecto_Modular
dotnet run --project main.csproj
```

En ese mismo directorio, `GuardarUsuario.cs` es otro programa y se ejecuta por separado con `dotnet run --file GuardarUsuario.cs`.
