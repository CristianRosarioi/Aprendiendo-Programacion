# Explicaciones de cada programa - C# / Unidad 01

Lee el código junto a estas notas: cada punto sigue sus instrucciones en orden. Los nombres de archivo y las preguntas mostradas al usuario corresponden a los originales de C++.

## `ejemplos/Hola_mundo.cs`

1. `using System;` permite usar la clase `Console`.
2. `Console.WriteLine("Hola Mundo");` imprime exactamente ese texto y un salto de línea. Al llegar al final del archivo, termina el programa.

## `ejemplos/hola.cs`

1. `using System;` pone a disposición `Console`.
2. `Console.Write("hola mundo");` imprime en minúsculas sin añadir salto de línea. `Write` y `WriteLine` no son intercambiables si quieres la misma salida.

## `ejemplos/char_ascii.cs`

1. `using System;` permite escribir en pantalla.
2. `char letra1 = (char)72;` convierte el número ASCII `72` en el carácter `H`.
3. `char letra2 = 'B';` guarda el carácter `B` directamente, usando comillas simples.
4. Los dos `Console.WriteLine` imprimen `letra1 = H` y `letra2 = B`, cada uno en su línea.

## `ejemplos/cin_nombre_apellido.cs`

1. `Console.WriteLine("INTRODUZCA LOS SIGUIENTES DATOS\n");` muestra el título y dos saltos de línea (uno del texto y otro de `WriteLine`).
2. `Console.Write("Nombre  : ");` deja el cursor después de los dos espacios anteriores a `:`.
3. `Console.ReadLine()` lee el texto escrito. `?? ""` cubre fin de entrada y `.Split()[0]` guarda la **primera palabra**, igual que `cin >> nombre` en la entrada prevista.
4. El siguiente `Console.Write` solicita `Apellido: ` y el segundo `ReadLine` toma su primera palabra.
5. El último `Console.WriteLine` añade dos líneas vacías antes de mostrar `Su nombre completo es: `, el nombre y el apellido separados por un espacio.

## `ejemplos/getline_string.cs`

1. `Console.Write` muestra `Introduzca su nombre completo: ` sin salto.
2. `Console.ReadLine() ?? ""` conserva los espacios internos de **toda la línea**, como `getline(cin, nombre)` en este ejemplo.
3. `Console.WriteLine` coloca dos saltos antes de `Su nombre completo es: ` y añade el nombre sin dividirlo.

## `retos/r01_ficha_universitaria_resuelto.cs`

**Enunciado original:** “Ficha Universitaria Interactiva”. Pide nombre (una sola palabra), edad entera y promedio acumulado o calificación deseada decimal. Imprime una ficha con esos datos y calcula la edad dentro de cinco años.

1. `using System.Globalization;` permite interpretar el punto decimal independientemente de la configuración regional.
2. El primer `Console.Write` solicita el nombre; `Split()[0]` conserva solo la primera palabra.
3. El segundo aviso solicita la edad; `int.Parse(..., CultureInfo.InvariantCulture)` convierte el texto en un entero.
4. El tercero solicita el promedio; `float.Parse` lo convierte a precisión simple como el `float` original.
5. Cuatro `WriteLine` muestran el título con el salto inicial, el nombre, la edad y el promedio. `ToString("G6", ...)` evita añadir demasiados dígitos frente al formato de C++.
6. `edad + 5` suma cinco años **solo al imprimir la edad futura**. Con `Ana`, `20`, `8.5`, la ficha muestra edad `20`, promedio `8.5` y edad en cinco años `25`.

## `retos/r02_edad_futura.cs`

**Enunciado original:** “Tu edad en el futuro”. Pide el año de nacimiento (`int`) y un año futuro (`int`); calcula la edad como `año futuro - año de nacimiento`, sin considerar el mes.

1. Los dos `Console.Write` conservan los avisos del programa original, incluidos sus errores tipográficos.
2. Cada `int.Parse` lee una línea y convierte su año a un entero.
3. `anofuturo - anodenacimiento` calcula la edad **según el enunciado**. El C++ original hace la resta inversa; no se ha modificado.
4. `Console.WriteLine` conserva los espacios y el texto final del original (`30anos`, sin espacio añadido). Con `2000` y `2030`, el resultado es `30anos`.

## `retos/r03_cambio_moneda.cs`

**Enunciado original:** “Cambio de moneda”. Pide una cantidad en pesos dominicanos (`double`) y una tasa de cambio a dólares (`double`, por ejemplo `58.5`); muestra los dólares como `cantidad / tasa`.

1. `double.Parse` lee primero la cantidad y luego la tasa después de sus avisos; `InvariantCulture` admite el punto decimal.
2. `double dolares = dop / tasa;` divide la cantidad por la tasa indicada, sin redondear el cálculo.
3. `Console.WriteLine` muestra `el cambio a usd es: ` y hasta seis dígitos significativos. Con `117` pesos y `58.5` de tasa, el resultado es `2`.
4. El enunciado supone una tasa válida; el programa original tampoco comprueba que sea distinta de cero.
