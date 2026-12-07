# Explicaciones de cada programa - Python / Unidad 01

Lee el código junto a estas notas: cada punto sigue sus instrucciones en orden. Los nombres de archivo y las preguntas mostradas al usuario corresponden a los originales de C++.

## `ejemplos/Hola_mundo.py`

1. `print("Hola Mundo")` imprime exactamente ese texto y un salto de línea. No hacen falta `main`, `return 0` ni importar una biblioteca para mostrar texto.

## `ejemplos/hola.py`

1. `print("hola mundo", end="")` imprime en minúsculas sin añadir salto de línea. `end=""` reemplaza el salto que `print` coloca por defecto.

## `ejemplos/char_ascii.py`

1. `chr(72)` convierte el código ASCII `72` en el texto de un carácter `"H"`.
2. `letra2 = "B"` guarda directamente el segundo carácter. Python usa `str` tanto para una letra como para varias.
3. Los dos `print` imprimen `letra1 = H` y `letra2 = B` en líneas separadas; `print` intercala un espacio entre sus argumentos.

## `ejemplos/cin_nombre_apellido.py`

1. `print("INTRODUZCA LOS SIGUIENTES DATOS\n")` muestra el título y dos saltos de línea.
2. `input("Nombre  : ")` muestra el aviso y lee una línea. `.split()[0]` guarda la **primera palabra**, como `cin >> nombre` en la entrada prevista.
3. El segundo `input` solicita `Apellido: ` y también toma su primera palabra.
4. `print("\n\nSu nombre completo es:", nombre, apellido)` deja dos líneas antes del resultado; `print` intercala un espacio entre el mensaje, el nombre y el apellido.

## `ejemplos/getline_string.py`

1. `input("Introduzca su nombre completo: ")` muestra el aviso y guarda **toda la línea** con sus espacios.
2. `print("\n\nSu nombre completo es:", nombre)` añade dos saltos antes del resultado y conserva el nombre sin dividirlo.

## `retos/r01_ficha_universitaria_resuelto.py`

**Enunciado original:** “Ficha Universitaria Interactiva”. Pide nombre (una sola palabra), edad entera y promedio acumulado o calificación deseada decimal. Imprime una ficha con esos datos y calcula la edad dentro de cinco años.

1. El primer `input(...).split()[0]` pide el nombre y guarda solo su primera palabra.
2. `int(input(...))` solicita y convierte la edad en un entero.
3. `float(input(...))` solicita el promedio y convierte el texto decimal a número. Python no tiene un `float` de precisión simple como C++: usa doble precisión.
4. Los siguientes `print` muestran el título con el salto inicial y después nombre, edad y promedio. `format(promedio, ".6g")` presenta hasta seis dígitos significativos, como `cout` normalmente.
5. `edad + 5` calcula la edad futura al imprimirla. Con `Ana`, `20`, `8.5`, la ficha muestra edad `20`, promedio `8.5` y edad en cinco años `25`.

## `retos/r02_edad_futura.py`

**Enunciado original:** “Tu edad en el futuro”. Pide el año de nacimiento (`int`) y un año futuro (`int`); calcula la edad como `año futuro - año de nacimiento`, sin considerar el mes.

1. Los dos `input` conservan los avisos del programa original, incluidos sus errores tipográficos; `int(...)` convierte las respuestas.
2. `anofuturo - anodenacimiento` calcula la edad **según el enunciado**. El C++ original hace la resta inversa; no se ha modificado.
3. `print(..., sep="")` evita que Python añada espacios entre las partes del mensaje y el número. Con `2000` y `2030`, muestra `30anos` igual que la versión C#.

## `retos/r03_cambio_moneda.py`

**Enunciado original:** “Cambio de moneda”. Pide una cantidad en pesos dominicanos (`double`) y una tasa de cambio a dólares (`double`, por ejemplo `58.5`); muestra los dólares como `cantidad / tasa`.

1. `float(input(...))` lee primero la cantidad y luego la tasa, admitiendo un punto decimal.
2. `dolares = dop / tasa` divide la cantidad por la tasa indicada, sin redondear el cálculo.
3. `format(dolares, ".6g")` muestra hasta seis dígitos significativos. Con `117` pesos y `58.5` de tasa, el resultado mostrado es `2`.
4. El enunciado supone una tasa válida; el programa original tampoco la valida. Python lanzará un error si se divide entre cero.
