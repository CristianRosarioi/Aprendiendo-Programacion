# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [asistente.py](asistente.py)

Genera programas a partir de quince plantillas. Lee parámetros, confirma el resumen y elige un nombre que todavía no existe.
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/asistente.cpp).

**Prueba:** comparación con C++. Entrada: `0`.

<a id="asistente-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asistente.py#L2) | Carga `import io` para usar sus funciones o tipos en este archivo. |
| [3](asistente.py#L3) | Carga `import re` para usar sus funciones o tipos en este archivo. |
| [4](asistente.py#L4) | Carga `from pathlib import Path` para usar sus funciones o tipos en este archivo. |
| [5](asistente.py#L5) | Carga `from dataclasses import dataclass, field` para usar sus funciones o tipos en este archivo. |
| [7](asistente.py#L7) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="asistente-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](asistente.py#L8) | Define `class Opcion`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](asistente.py#L9) | Guarda `0` en `int`. |
| [10](asistente.py#L10) | Guarda `""` en `str`. |
| [12](asistente.py#L12) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="asistente-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](asistente.py#L13) | Define `class Configuracion`: agrupa los datos o comportamientos que se usarán juntos. |
| [14](asistente.py#L14) | Guarda `0` en `int`. |
| [15](asistente.py#L15) | Guarda `7` en `int`. |
| [16](asistente.py#L16) | Guarda `1` en `int`. |
| [17](asistente.py#L17) | Guarda `20` en `int`. |
| [18](asistente.py#L18) | Guarda `70` en `int`. |
| [19](asistente.py#L19) | Guarda `5` en `int`. |
| [20](asistente.py#L20) | Guarda `'p'` en `str`. |
| [21](asistente.py#L21) | Guarda `'w'` en `str`. |
| [22](asistente.py#L22) | Guarda `False` en `bool`. |
| [23](asistente.py#L23) | Guarda `True` en `bool`. |
| [24](asistente.py#L24) | Guarda `True` en `bool`. |
| [25](asistente.py#L25) | Guarda `True` en `bool`. |
| [26](asistente.py#L26) | Guarda `True` en `bool`. |
| [27](asistente.py#L27) | Guarda `False` en `bool`. |
| [28](asistente.py#L28) | Guarda `True` en `bool`. |
| [29](asistente.py#L29) | Guarda `True` en `bool`. |
| [30](asistente.py#L30) | Guarda `False` en `bool`. |
| [31](asistente.py#L31) | Guarda `'a'` en `str`. |
| [32](asistente.py#L32) | Guarda `field(default_factory=lambda: [True] * 5)` en `list`. |
| [33](asistente.py#L33) | Guarda `'t'` en `str`. |
| [34](asistente.py#L34) | Guarda `"Sol"` en `str`. |
| [36](asistente.py#L36) | Guarda `["", "Operaciones con dos numeros", "Comparar numeros", "Validar intervalo", "Tabla de multiplicar", "Multiplos: suma/cantidad/promedio", "Pares o impares: suma/cantidad/promedio", "Clasificar numeros", "Promedio de notas", "Primos en intervalo", "Potencia sin pow", "Clasificar caracteres", "Contar vocales", "Contar un caracter", "Operaciones de string", "Edad, sexo y vocal"]` en `NOMBRES`. |
| [37](asistente.py#L37) | Guarda `["", "operaciones", "comparar", "intervalo", "tabla", "multiplos", "paridad", "clasificar_numeros", "notas", "primos", "potencia", "clasificar_caracteres", "vocales", "buscar_caracter", "cadenas", "edad_sexo_vocal"]` en `ARCHIVOS`. |

<a id="asistente-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](asistente.py#L39) | Define `leer` con los parámetros `pregunta`. El cuerpo se ejecuta al invocarla. |
| [40](asistente.py#L40) | Termina aquí la función y devuelve `input(pregunta)`. |

<a id="asistente-l42"></a>

| Línea | Qué hace |
|---:|---|
| [42](asistente.py#L42) | Define `entero` con los parámetros `pregunta, minimo, maximo`. El cuerpo se ejecuta al invocarla. |
| [43](asistente.py#L43) | Termina aquí la función y devuelve `enteroSugerido(pregunta, None, minimo, maximo)`. |

<a id="asistente-l45"></a>

| Línea | Qué hace |
|---:|---|
| [45](asistente.py#L45) | Define `enteroSugerido` con los parámetros `pregunta, sugerido, minimo, maximo`. El cuerpo se ejecuta al invocarla. |
| [46](asistente.py#L46) | Repite el bloque mientras `True` se cumple. |
| [47](asistente.py#L47) | Guarda `leer(pregunta).strip()` en `linea`. |
| [48](asistente.py#L48) | Toma esta rama si `not linea and sugerido is not None and minimo <= sugerido <= maximo` se cumple. |
| [49](asistente.py#L49) | Termina aquí la función y devuelve `sugerido`. |
| [50](asistente.py#L50) | Toma esta rama si `re.fullmatch(r"[+-]?[0-9]+", linea)` se cumple. |
| [51](asistente.py#L51) | Guarda `int(linea)` en `valor`. |
| [52](asistente.py#L52) | Toma esta rama si `minimo <= valor <= maximo` se cumple. |
| [53](asistente.py#L53) | Termina aquí la función y devuelve `valor`. |
| [54](asistente.py#L54) | Imprime `f"Numero invalido; rango: {minimo}..{maximo}."`. |

<a id="asistente-l56"></a>

| Línea | Qué hace |
|---:|---|
| [56](asistente.py#L56) | Define `siNo` con los parámetros `pregunta`. El cuerpo se ejecuta al invocarla. |
| [57](asistente.py#L57) | Repite el bloque mientras `True` se cumple. |
| [58](asistente.py#L58) | Guarda `leer(pregunta + " (s/n): ")` en `respuesta`. |
| [59](asistente.py#L59) | Toma esta rama si `respuesta == "s") or (respuesta == "S"` se cumple. |
| [60](asistente.py#L60) | Termina aquí la función y devuelve `True`. |
| [61](asistente.py#L61) | Toma esta rama si `respuesta == "n") or (respuesta == "N"` se cumple. |
| [62](asistente.py#L62) | Termina aquí la función y devuelve `False`. |
| [63](asistente.py#L63) | Muestra sin cambiar de línea `"Escriba s o n.\n"`. |

<a id="asistente-l65"></a>

| Línea | Qué hace |
|---:|---|
| [65](asistente.py#L65) | Define `normalizar` con los parámetros `texto`. El cuerpo se ejecuta al invocarla. |
| [66](asistente.py#L66) | Termina aquí la función y devuelve `texto.lower().translate(str.maketrans("áéíóúüñ", "aeiouun"))`. |

<a id="asistente-l68"></a>

| Línea | Qué hace |
|---:|---|
| [68](asistente.py#L68) | Define `palabras` con los parámetros `texto`. El cuerpo se ejecuta al invocarla. |
| [69](asistente.py#L69) | Termina aquí la función y devuelve `re.findall("[a-z0-9]+", normalizar(texto))`. |

<a id="asistente-l71"></a>

| Línea | Qué hace |
|---:|---|
| [71](asistente.py#L71) | Define `tiene` con los parámetros `tokens, variantes`. El cuerpo se ejecuta al invocarla. |
| [72](asistente.py#L72) | Termina aquí la función y devuelve `any(v in tokens for v in variantes)`. |

<a id="asistente-l74"></a>

| Línea | Qué hace |
|---:|---|
| [74](asistente.py#L74) | Define `agregar` con los parámetros `opciones, id, motivo`. El cuerpo se ejecuta al invocarla. |
| [75](asistente.py#L75) | Toma esta rama si `not any(x.id == id for x in opciones)` se cumple. |
| [76](asistente.py#L76) | Ejecuta `opciones.append(Opcion(id, motivo))` con los valores disponibles en este punto. |

<a id="asistente-l78"></a>

| Línea | Qué hace |
|---:|---|
| [78](asistente.py#L78) | Define `proponer` con los parámetros `t`. El cuerpo se ejecuta al invocarla. |
| [79](asistente.py#L79) | Guarda `[]` en `r`. |
| [80](asistente.py#L80) | Guarda `tiene(t, ["promedio", "promediar", "media"])` en `prom`. |
| [81](asistente.py#L81) | Guarda `tiene(t, ["suma", "sumar", "sumatoria"])` en `sumaAcumulada`. |
| [82](asistente.py#L82) | Guarda `tiene(t, ["contar", "cuenta", "cantidad", "conteo"])` en `cont`. |
| [83](asistente.py#L83) | Toma esta rama si `tiene(t, ["multiplo", "multiplos", "divisibles"])` se cumple. |
| [84](asistente.py#L84) | Ejecuta `agregar(r, 5, "se mencionan multiplos o divisibilidad")` con los valores disponibles en este punto. |
| [85](asistente.py#L85) | Toma esta rama si `tiene(t, ["par", "pares", "impar", "impares"])` se cumple. |
| [86](asistente.py#L86) | Ejecuta `agregar(r, 6, "se mencionan pares o impares")` con los valores disponibles en este punto. |
| [87](asistente.py#L87) | Toma esta rama si `tiene(t, ["nota", "notas", "calificacion", "calificaciones", "aprobadas"])` se cumple. |
| [88](asistente.py#L88) | Ejecuta `agregar(r, 8, "se mencionan notas o aprobacion")` con los valores disponibles en este punto. |
| [89](asistente.py#L89) | Toma esta rama si `tiene(t, ["primo", "primos"])` se cumple. |
| [90](asistente.py#L90) | Ejecuta `agregar(r, 9, "se mencionan numeros primos")` con los valores disponibles en este punto. |
| [91](asistente.py#L91) | Toma esta rama si `tiene(t, ["potencia", "potencias", "exponente", "elevar"])` se cumple. |
| [92](asistente.py#L92) | Ejecuta `agregar(r, 10, "se menciona potencia o exponente")` con los valores disponibles en este punto. |
| [93](asistente.py#L93) | Toma esta rama si `tiene(t, ["vocal", "vocales"])` se cumple. |
| [94](asistente.py#L94) | Toma esta rama si `tiene(t, ["edad", "sexo", "mujer", "hombre"])` se cumple. |
| [95](asistente.py#L95) | Ejecuta `agregar(r, 15, "vocal elegida segun edad y sexo")` con los valores disponibles en este punto. |
| [96](asistente.py#L96) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [97](asistente.py#L97) | Ejecuta `agregar(r, 12, "se mencionan vocales")` con los valores disponibles en este punto. |
| [98](asistente.py#L98) | Toma esta rama si `tiene(t, ["mayuscula", "mayusculas", "minuscula", "minusculas", "digito", "digitos", "puntuacion", "alfanumerico", "alfanumericos"])` se cumple. |
| [99](asistente.py#L99) | Ejecuta `agregar(r, 11, "se piden categorias de caracteres")` con los valores disponibles en este punto. |
| [100](asistente.py#L100) | Toma esta rama si `tiene(t, ["clasificar", "clasificacion"])) and (tiene(t, ["caracter", "caracteres", "texto"])` se cumple. |
| [101](asistente.py#L101) | Ejecuta `agregar(r, 11, "se pide clasificar caracteres de un texto")` con los valores disponibles en este punto. |
| [102](asistente.py#L102) | Toma esta rama si `tiene(t, ["caracter", "caracteres", "letra", "letras", "apariciones"])) and (not (tiene(t, ["mayuscula", "mayusculas", "minuscula", "minusculas", "digito", "digitos", "puntuacion", "alfanumerico", "alfanumericos", "vocal", "vocales"]))` se cumple. |
| [103](asistente.py#L103) | Ejecuta `agregar(r, 13, "se busca contar apariciones de un caracter")` con los valores disponibles en este punto. |
| [104](asistente.py#L104) | Toma esta rama si `tiene(t, ["insertar", "borrar", "subcadena", "cadenas", "string", "erase", "insert"])` se cumple. |
| [105](asistente.py#L105) | Ejecuta `agregar(r, 14, "se mencionan operaciones sobre string")` con los valores disponibles en este punto. |
| [106](asistente.py#L106) | Toma esta rama si `tiene(t, ["tabla"])` se cumple. |
| [107](asistente.py#L107) | Ejecuta `agregar(r, 4, "se menciona una tabla")` con los valores disponibles en este punto. |
| [108](asistente.py#L108) | Toma esta rama si `tiene(t, ["comparar", "mayor", "menor", "igual"])) and (len(r) == 0` se cumple. |
| [109](asistente.py#L109) | Ejecuta `agregar(r, 2, "se mencionan comparaciones")` con los valores disponibles en este punto. |
| [110](asistente.py#L110) | Toma esta rama si `tiene(t, ["operaciones", "aritmeticas", "resta", "division"])) and (len(r) == 0` se cumple. |
| [111](asistente.py#L111) | Ejecuta `agregar(r, 1, "se mencionan operaciones basicas")` con los valores disponibles en este punto. |
| [112](asistente.py#L112) | Toma esta rama si `tiene(t, ["positivo", "positivos", "negativo", "negativos", "ceros"])` se cumple. |
| [113](asistente.py#L113) | Ejecuta `agregar(r, 7, "se pide clasificar numeros por su signo")` con los valores disponibles en este punto. |
| [114](asistente.py#L114) | Toma esta rama si `tiene(t, ["validar", "validacion", "intervalo"])) and (len(r) == 0` se cumple. |
| [115](asistente.py#L115) | Ejecuta `agregar(r, 3, "se menciona validacion de intervalo")` con los valores disponibles en este punto. |
| [116](asistente.py#L116) | Toma esta rama si `len(r) == 0) and (((prom) or (sumaAcumulada)) or (cont)` se cumple. |
| [117](asistente.py#L117) | Toma esta rama si `prom` se cumple. |
| [118](asistente.py#L118) | Ejecuta `agregar(r, 5, "promedio de multiplos (filtro sin especificar)")` con los valores disponibles en este punto. |
| [119](asistente.py#L119) | Ejecuta `agregar(r, 6, "promedio de pares/impares (filtro sin especificar)")` con los valores disponibles en este punto. |
| [120](asistente.py#L120) | Ejecuta `agregar(r, 8, "promedio de notas (datos sin especificar)")` con los valores disponibles en este punto. |
| [121](asistente.py#L121) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [122](asistente.py#L122) | Ejecuta `agregar(r, 5, "suma o conteo en intervalo (filtro sin especificar)")` con los valores disponibles en este punto. |
| [123](asistente.py#L123) | Ejecuta `agregar(r, 6, "suma o conteo de pares/impares (filtro sin especificar)")` con los valores disponibles en este punto. |
| [124](asistente.py#L124) | Ejecuta `agregar(r, 7, "conteo de signos en lista (datos sin especificar)")` con los valores disponibles en este punto. |
| [125](asistente.py#L125) | Termina aquí la función y devuelve `r`. |

<a id="asistente-l127"></a>

| Línea | Qué hace |
|---:|---|
| [127](asistente.py#L127) | Define `divisorEnTexto` con los parámetros `tokens`. El cuerpo se ejecuta al invocarla. |
| [128](asistente.py#L128) | Recorre `i in range(len(tokens) - 2)`; el límite final de `range` queda fuera del recorrido. |
| [129](asistente.py#L129) | Toma esta rama si `tokens[i] in ("multiplo", "multiplos", "divisibles") and tokens[i + 1] == "de"` se cumple. |
| [130](asistente.py#L130) | Guarda `tokens[i + 2]` en `valor`. |
| [131](asistente.py#L131) | Toma esta rama si `valor.isdigit() and 1 <= int(valor) <= 10000` se cumple. |
| [132](asistente.py#L132) | Termina aquí la función y devuelve `int(valor)`. |
| [133](asistente.py#L133) | Termina aquí la función y devuelve `0`. |

<a id="asistente-l135"></a>

| Línea | Qué hace |
|---:|---|
| [135](asistente.py#L135) | Define `restricciones` con los parámetros `t, id`. El cuerpo se ejecuta al invocarla. |
| [136](asistente.py#L136) | Guarda `[]` en `avisos`. |
| [137](asistente.py#L137) | Toma esta rama si `tiene(t, ["ordenar", "ordenamiento", "archivo", "archivos", "vector", "vectores", "recursion", "recursivo", "mediana", "porcentaje", "matriz", "matrices", "factorial"])` se cumple. |
| [138](asistente.py#L138) | Ejecuta `avisos.append("Hay requisitos fuera de estas plantillas (ordenar, archivos, vectores, matrices, mediana, porcentaje o factorial).")` con los valores disponibles en este punto. |
| [139](asistente.py#L139) | Toma esta rama si `((tiene(t, ["while"])) and (id != 3)) and (id != 5)) and (id != 6` se cumple. |
| [140](asistente.py#L140) | Ejecuta `avisos.append("Se menciona WHILE, pero esta plantilla no ofrece ese ciclo como parametro.")` con los valores disponibles en este punto. |
| [141](asistente.py#L141) | Toma esta rama si `tiene(t, ["for"])) and ((id == 3) or (id == 10)` se cumple. |
| [142](asistente.py#L142) | Ejecuta `avisos.append("Se menciona FOR, pero esta plantilla usa WHILE.")` con los valores disponibles en este punto. |
| [143](asistente.py#L143) | Toma esta rama si `tiene(t, ["sin"])) and (tiene(t, ["while", "for", "ciclos", "if"])` se cumple. |
| [144](asistente.py#L144) | Ejecuta `avisos.append("Las prohibiciones de ciclos o condiciones no se interpretan automaticamente.")` con los valores disponibles en este punto. |
| [145](asistente.py#L145) | Toma esta rama si `id == 5) and (tiene(t, ["par", "pares", "impar", "impares"])` se cumple. |
| [146](asistente.py#L146) | Ejecuta `avisos.append("Esta plantilla selecciona multiplos; no combina un filtro adicional par/impar.")` con los valores disponibles en este punto. |
| [147](asistente.py#L147) | Toma esta rama si `id == 6) and (tiene(t, ["multiplo", "multiplos"])` se cumple. |
| [148](asistente.py#L148) | Ejecuta `avisos.append("Esta plantilla filtra paridad; no combina un divisor adicional.")` con los valores disponibles en este punto. |
| [149](asistente.py#L149) | Toma esta rama si `id == 8) and (tiene(t, ["multiplo", "multiplos", "par", "pares"])` se cumple. |
| [150](asistente.py#L150) | Ejecuta `avisos.append("El promedio de notas no aplica filtros de multiplos ni paridad.")` con los valores disponibles en este punto. |
| [151](asistente.py#L151) | Toma esta rama si `((tiene(t, ["promedio", "promediar", "media"])) and (id != 5)) and (id != 6)) and (id != 8` se cumple. |
| [152](asistente.py#L152) | Ejecuta `avisos.append("Esta plantilla no calcula un promedio.")` con los valores disponibles en este punto. |
| [153](asistente.py#L153) | Toma esta rama si `tiene(t, ["primo", "primos"])) and (id != 9` se cumple. |
| [154](asistente.py#L154) | Ejecuta `avisos.append("Esta plantilla no filtra numeros primos.")` con los valores disponibles en este punto. |
| [155](asistente.py#L155) | Toma esta rama si `(tiene(t, ["vocal", "vocales"])) and (id != 12)) and (id != 15` se cumple. |
| [156](asistente.py#L156) | Ejecuta `avisos.append("Esta plantilla no cuenta vocales como tales.")` con los valores disponibles en este punto. |
| [157](asistente.py#L157) | Toma esta rama si `(tiene(t, ["multiplo", "multiplos", "divisibles"])) and (id != 5)) and (id != 6` se cumple. |
| [158](asistente.py#L158) | Ejecuta `avisos.append("Esta plantilla no filtra multiplos de un divisor.")` con los valores disponibles en este punto. |
| [159](asistente.py#L159) | Toma esta rama si `(((tiene(t, ["suma", "sumar", "sumatoria"])) and (id != 1)) and (id != 5)) and (id != 6)) and (id != 7` se cumple. |
| [160](asistente.py#L160) | Ejecuta `avisos.append("Esta plantilla no muestra una suma de los datos.")` con los valores disponibles en este punto. |
| [161](asistente.py#L161) | Toma esta rama si `((((((tiene(t, ["contar", "cuenta", "cantidad", "conteo"])) and (id != 5)) and (id != 6)) and (id != 7)) and (id != 11)) and (id != 12)) and (id != 13)) and (id != 15` se cumple. |
| [162](asistente.py#L162) | Ejecuta `avisos.append("Esta plantilla no muestra una cantidad de elementos.")` con los valores disponibles en este punto. |
| [163](asistente.py#L163) | Guarda `""` en `salida`. |
| [164](asistente.py#L164) | Toma un elemento por vuelta según `for aviso in avisos`. |
| [165](asistente.py#L165) | Añade al valor anterior de `salida` la expresión `"- " + aviso + "\n"`. |
| [166](asistente.py#L166) | Termina aquí la función y devuelve `salida`. |

<a id="asistente-l168"></a>

| Línea | Qué hace |
|---:|---|
| [168](asistente.py#L168) | Define `conflictos` con los parámetros `t, c`. El cuerpo se ejecuta al invocarla. |
| [169](asistente.py#L169) | Guarda `""` en `avisos`. |
| [170](asistente.py#L170) | Toma esta rama si `(c.id == 5) or (c.id == 6)) and (not (len(t) == 0)` se cumple. |
| [171](asistente.py#L171) | Toma esta rama si `tiene(t, ["promedio", "promediar", "media"])) and (c.accion != 'p'` se cumple. |
| [172](asistente.py#L172) | Añade al valor anterior de `avisos` la expresión `"- El enunciado pide promedio; elegiste otra operacion.\n"`. |
| [173](asistente.py#L173) | Toma esta rama si `tiene(t, ["suma", "sumar", "sumatoria"])) and (c.accion != 's'` se cumple. |
| [174](asistente.py#L174) | Añade al valor anterior de `avisos` la expresión `"- El enunciado pide suma; elegiste otra operacion.\n"`. |
| [175](asistente.py#L175) | Toma esta rama si `tiene(t, ["contar", "cuenta", "cantidad", "conteo"])) and (c.accion != 'c'` se cumple. |
| [176](asistente.py#L176) | Añade al valor anterior de `avisos` la expresión `"- El enunciado pide conteo; elegiste otra operacion.\n"`. |
| [177](asistente.py#L177) | Toma esta rama si `(c.id == 5) and (divisorEnTexto(t) != 0)) and (c.divisor != divisorEnTexto(t)` se cumple. |
| [178](asistente.py#L178) | Añade al valor anterior de `avisos` la expresión `"- El divisor elegido difiere del numero que aparece tras 'multiplos de'.\n"`. |
| [179](asistente.py#L179) | Toma esta rama si `tiene(t, ["while"])) and (c.ciclo != 'w'` se cumple. |
| [180](asistente.py#L180) | Añade al valor anterior de `avisos` la expresión `"- El enunciado menciona while; elegiste for.\n"`. |
| [181](asistente.py#L181) | Toma esta rama si `tiene(t, ["for"])) and (c.ciclo != 'f'` se cumple. |
| [182](asistente.py#L182) | Añade al valor anterior de `avisos` la expresión `"- El enunciado menciona for; elegiste while.\n"`. |
| [183](asistente.py#L183) | Toma esta rama si `(c.id == 6) and (tiene(t, ["impar", "impares"]))) and (c.pares` se cumple. |
| [184](asistente.py#L184) | Añade al valor anterior de `avisos` la expresión `"- El enunciado dice impares; elegiste pares.\n"`. |
| [185](asistente.py#L185) | Toma esta rama si `(c.id == 6) and (tiene(t, ["par", "pares"]))) and (not (c.pares)` se cumple. |
| [186](asistente.py#L186) | Añade al valor anterior de `avisos` la expresión `"- El enunciado dice pares; elegiste impares.\n"`. |
| [187](asistente.py#L187) | Termina aquí la función y devuelve `avisos`. |

<a id="asistente-l189"></a>

| Línea | Qué hace |
|---:|---|
| [189](asistente.py#L189) | Define `menu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [190](asistente.py#L190) | Muestra sin cambiar de línea `"\nPlantillas disponibles:\n"`. |
| [191](asistente.py#L191) | Recorre `i in range(1, 15 + 1)`; el límite final de `range` queda fuera del recorrido. |
| [192](asistente.py#L192) | Imprime `f"{i}. {NOMBRES[i]}"`. |

<a id="asistente-l194"></a>

| Línea | Qué hace |
|---:|---|
| [194](asistente.py#L194) | Define `escoger` con los parámetros `candidatos`. El cuerpo se ejecuta al invocarla. |
| [195](asistente.py#L195) | Toma esta rama si `len(candidatos) == 0` se cumple. |
| [196](asistente.py#L196) | Muestra sin cambiar de línea `"No reconozco ese enunciado con reglas simples. Elija manualmente.\n"`. |
| [197](asistente.py#L197) | Ejecuta `menu()` con los valores disponibles en este punto. |
| [198](asistente.py#L198) | Termina aquí la función y devuelve `entero("Plantilla 1-15 (0 cancela): ", 0, 15)`. |
| [199](asistente.py#L199) | Muestra sin cambiar de línea `"Propuestas (no son una interpretacion general del enunciado):\n"`. |
| [200](asistente.py#L200) | Recorre `i in range(0, len(candidatos))`; el límite final de `range` queda fuera del recorrido. |
| [201](asistente.py#L201) | Imprime `f"{i + 1}. [{candidatos[i].id}] {NOMBRES[candidatos[i].id]}: {candidatos[i].motivo}"`. |
| [202](asistente.py#L202) | Toma esta rama si `len(candidatos) > 1` se cumple. |
| [203](asistente.py#L203) | Muestra sin cambiar de línea `"Hay varias interpretaciones; escoja expresamente.\n"`. |
| [204](asistente.py#L204) | Guarda `entero("Propuesta 1..N (0 abre el menu): ", 0, int(len(candidatos)))` en `opcion`. |
| [205](asistente.py#L205) | Toma esta rama si `opcion == 0` se cumple. |
| [206](asistente.py#L206) | Ejecuta `menu()` con los valores disponibles en este punto. |
| [207](asistente.py#L207) | Termina aquí la función y devuelve `entero("Plantilla 1-15 (0 cancela): ", 0, 15)`. |
| [208](asistente.py#L208) | Termina aquí la función y devuelve `candidatos[opcion - 1].id`. |

<a id="asistente-l210"></a>

| Línea | Qué hace |
|---:|---|
| [210](asistente.py#L210) | Define `accionNombre` con los parámetros `accion`. El cuerpo se ejecuta al invocarla. |
| [211](asistente.py#L211) | Toma esta rama si `accion == 's'` se cumple. |
| [212](asistente.py#L212) | Termina aquí la función y devuelve `"suma"`. |
| [213](asistente.py#L213) | Toma esta rama si `accion == 'c'` se cumple. |
| [214](asistente.py#L214) | Termina aquí la función y devuelve `"cantidad"`. |
| [215](asistente.py#L215) | Termina aquí la función y devuelve `"promedio"`. |

<a id="asistente-l217"></a>

| Línea | Qué hace |
|---:|---|
| [217](asistente.py#L217) | Define `preguntarIntervalo` con los parámetros `c, permitirCiclo`. El cuerpo se ejecuta al invocarla. |
| [218](asistente.py#L218) | Guarda `siNo("¿Extremos fijos en el codigo en vez de leidos al ejecutar?")` en `c.fijos`. |
| [219](asistente.py#L219) | Toma esta rama si `c.fijos` se cumple. |
| [220](asistente.py#L220) | Guarda `entero("Inicio fijo (-10000..10000): ", -10000, 10000)` en `c.inicio`. |
| [221](asistente.py#L221) | Guarda `entero("Final fijo (-10000..10000): ", -10000, 10000)` en `c.final`. |
| [222](asistente.py#L222) | Guarda `siNo("¿Incluir el extremo inicial?")` en `c.incluirInicio`. |
| [223](asistente.py#L223) | Guarda `siNo("¿Incluir el extremo final?")` en `c.incluirFinal`. |
| [224](asistente.py#L224) | Guarda `siNo("¿Exigir inicio < final?")` en `c.validar`. |
| [225](asistente.py#L225) | Toma esta rama si `c.fijos) and (c.validar` se cumple. |
| [226](asistente.py#L226) | Repite el bloque mientras `c.inicio >= c.final` se cumple. |
| [227](asistente.py#L227) | Muestra sin cambiar de línea `"Los extremos fijos deben cumplir inicio < final.\n"`. |
| [228](asistente.py#L228) | Guarda `entero("Nuevo inicio: ", -10000, 10000)` en `c.inicio`. |
| [229](asistente.py#L229) | Guarda `entero("Nuevo final: ", -10000, 10000)` en `c.final`. |
| [230](asistente.py#L230) | Toma esta rama si `permitirCiclo` se cumple. |
| [231](asistente.py#L231) | Guarda `('w' if entero("Ciclo: 1 while, 2 for: ", 1, 2) == 1 else 'f')` en `c.ciclo`. |

<a id="asistente-l233"></a>

| Línea | Qué hace |
|---:|---|
| [233](asistente.py#L233) | Define `parametros` con los parámetros `c, t`. El cuerpo se ejecuta al invocarla. |
| [234](asistente.py#L234) | Toma esta rama si `c.id == 1 or c.id == 2 or c.id == 3 or c.id == 10 or c.id == 15` se cumple. |
| [235](asistente.py#L235) | Muestra sin cambiar de línea `"Los numeros, el nombre u otros datos se leeran AL EJECUTAR el .py.\n"`. |
| [236](asistente.py#L236) | Toma esta rama si `c.id == 4` se cumple. |
| [237](asistente.py#L237) | Guarda `siNo("¿Numero de la tabla fijo en el codigo?")` en `c.fijos`. |
| [238](asistente.py#L238) | Toma esta rama si `c.fijos` se cumple. |
| [239](asistente.py#L239) | Guarda `entero("Numero fijo (-10000..10000): ", -10000, 10000)` en `c.tabla`. |
| [240](asistente.py#L240) | Toma esta rama si `c.id == 5` se cumple. |
| [241](asistente.py#L241) | Guarda `divisorEnTexto(t)` en `sugerido`. |
| [242](asistente.py#L242) | Guarda `enteroSugerido("Divisor positivo 1..10000 (Enter acepta sugerido): ", (7 if sugerido == 0 else sugerido), 1, 10000)` en `c.divisor`. |
| [243](asistente.py#L243) | Muestra sin cambiar de línea `"Un divisor cero no se admite.\n"`. |
| [244](asistente.py#L244) | Guarda `entero("Resultado: 1 suma, 2 cantidad, 3 promedio: ", 1, 3)` en `a`. |
| [245](asistente.py#L245) | Guarda `('s' if a == 1 else ('c' if a == 2 else 'p'))` en `c.accion`. |
| [246](asistente.py#L246) | Ejecuta `preguntarIntervalo(c, True)` con los valores disponibles en este punto. |
| [247](asistente.py#L247) | Toma esta rama si `c.id == 6` se cumple. |
| [248](asistente.py#L248) | Guarda `entero("Filtro: 1 pares, 2 impares: ", 1, 2) == 1` en `c.pares`. |
| [249](asistente.py#L249) | Guarda `entero("Resultado: 1 suma, 2 cantidad, 3 promedio: ", 1, 3)` en `a`. |
| [250](asistente.py#L250) | Guarda `('s' if a == 1 else ('c' if a == 2 else 'p'))` en `c.accion`. |
| [251](asistente.py#L251) | Ejecuta `preguntarIntervalo(c, True)` con los valores disponibles en este punto. |
| [252](asistente.py#L252) | Toma esta rama si `c.id == 7` se cumple. |
| [253](asistente.py#L253) | Muestra sin cambiar de línea `"Se leera una cantidad positiva y luego esa cantidad de enteros.\n"`. |
| [254](asistente.py#L254) | Toma esta rama si `c.id == 8` se cumple. |
| [255](asistente.py#L255) | Guarda `siNo("¿Promedio SOLO de notas aprobadas?")` en `c.aprobadas`. |
| [256](asistente.py#L256) | Toma esta rama si `c.aprobadas` se cumple. |
| [257](asistente.py#L257) | Guarda `entero("Nota minima aprobatoria (0..100): ", 0, 100)` en `c.umbral`. |
| [258](asistente.py#L258) | Toma esta rama si `c.id == 9` se cumple. |
| [259](asistente.py#L259) | Ejecuta `preguntarIntervalo(c, False)` con los valores disponibles en este punto. |
| [260](asistente.py#L260) | Toma esta rama si `c.id == 11` se cumple. |
| [261](asistente.py#L261) | Guarda `siNo("¿Texto con espacios (línea completa)?")` en `c.espacios`. |
| [262](asistente.py#L262) | Muestra sin cambiar de línea `"Categorias 1 mayusculas, 2 minusculas, 3 digitos, 4 puntuacion, 5 alfanumericos.\n"`. |
| [263](asistente.py#L263) | Recorre `i in range(0, 5)`; el límite final de `range` queda fuera del recorrido. |
| [264](asistente.py#L264) | Guarda `siNo("¿Contar categoria " + str(i + 1) + "?")` en `c.categorias[i]`. |
| [265](asistente.py#L265) | Toma esta rama si `(((not (c.categorias[0])) and (not (c.categorias[1]))) and (not (c.categorias[2]))) and (not (c.categorias[3]))) and (not (c.categorias[4])` se cumple. |
| [266](asistente.py#L266) | Muestra sin cambiar de línea `"Seleccione al menos una categoria; se activan las cinco para revisar.\n"`. |
| [267](asistente.py#L267) | Recorre `j in range(0, 5)`; el límite final de `range` queda fuera del recorrido. |
| [268](asistente.py#L268) | Guarda `True` en `c.categorias[j]`. |
| [269](asistente.py#L269) | Toma esta rama si `c.id == 12` se cumple. |
| [270](asistente.py#L270) | Guarda `siNo("¿Texto con espacios (línea completa)?")` en `c.espacios`. |
| [271](asistente.py#L271) | Guarda `entero("Vocales: 1 todas, 2 una concreta: ", 1, 2)` en `a`. |
| [272](asistente.py#L272) | Toma esta rama si `a == 2` se cumple. |
| [273](asistente.py#L273) | Repite el bloque mientras `True` se cumple. |
| [274](asistente.py#L274) | Guarda `normalizar(leer("¿Cual vocal (a/e/i/o/u)? "))` en `s`. |
| [275](asistente.py#L275) | Toma esta rama si `len(s) == 1) and ("aeiou".find(s[0]) != -1` se cumple. |
| [276](asistente.py#L276) | Guarda `s[0]` en `c.vocal`. |
| [277](asistente.py#L277) | Sale del ciclo o de la alternativa actual. |
| [278](asistente.py#L278) | Muestra sin cambiar de línea `"Elija una vocal simple.\n"`. |
| [279](asistente.py#L279) | Toma esta rama si `c.id == 13` se cumple. |
| [280](asistente.py#L280) | Guarda `siNo("¿Texto con espacios (línea completa)?")` en `c.espacios`. |
| [281](asistente.py#L281) | Guarda `siNo("¿Distinguir mayusculas de minusculas?")` en `c.distinguir`. |
| [282](asistente.py#L282) | Guarda `siNo("¿Caracter a buscar fijo en el codigo?")` en `c.charFijo`. |
| [283](asistente.py#L283) | Toma esta rama si `c.charFijo` se cumple. |
| [284](asistente.py#L284) | Repite el bloque mientras `True` se cumple. |
| [285](asistente.py#L285) | Guarda `leer("Caracter ASCII fijo (un byte, puede ser espacio): ")` en `s`. |
| [286](asistente.py#L286) | Toma esta rama si `(((len(s) == 1) and (ord(s[0]) < 128)) and (s[0] >= ' ')) and (s[0] != '\\')) and (s[0] != "'"` se cumple. |
| [287](asistente.py#L287) | Guarda `s[0]` en `c.buscado`. |
| [288](asistente.py#L288) | Sale del ciclo o de la alternativa actual. |
| [289](asistente.py#L289) | Muestra sin cambiar de línea `"Escriba un unico caracter ASCII imprimible (sin barra o comilla).\n"`. |
| [290](asistente.py#L290) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [291](asistente.py#L291) | Muestra sin cambiar de línea `"El caracter se leera por teclado AL EJECUTAR (no puede ser espacio).\n"`. |
| [292](asistente.py#L292) | Toma esta rama si `c.id == 14` se cumple. |
| [293](asistente.py#L293) | Repite el bloque mientras `True` se cumple. |
| [294](asistente.py#L294) | Guarda `leer("Texto inicial ASCII para la demostracion (1..40 caracteres): ")` en `c.textoDemo`. |
| [295](asistente.py#L295) | Guarda `not (len(c.textoDemo) == 0) and len(c.textoDemo) <= 40` en `valido`. |
| [296](asistente.py#L296) | Toma un elemento por vuelta según `for b in c.textoDemo`. |
| [297](asistente.py#L297) | Toma esta rama si `ord(b) < 32) or (ord(b) > 126` se cumple. |
| [298](asistente.py#L298) | Guarda `False` en `valido`. |
| [299](asistente.py#L299) | Toma esta rama si `valido` se cumple. |
| [300](asistente.py#L300) | Sale del ciclo o de la alternativa actual. |
| [301](asistente.py#L301) | Muestra sin cambiar de línea `"Solo ASCII imprimible, entre 1 y 40 caracteres.\n"`. |

<a id="asistente-l303"></a>

| Línea | Qué hace |
|---:|---|
| [303](asistente.py#L303) | Define `resumen` con los parámetros `c`. El cuerpo se ejecuta al invocarla. |
| [304](asistente.py#L304) | Guarda `io.StringIO()` en `o`. |
| [305](asistente.py#L305) | Ejecuta `o.write(f"Plantilla {c.id}: {NOMBRES[c.id]}\n")` con los valores disponibles en este punto. |
| [306](asistente.py#L306) | Toma esta rama si `(c.id == 5) or (c.id == 6)) or (c.id == 9` se cumple. |
| [307](asistente.py#L307) | Toma esta rama si `c.id == 5` se cumple. |
| [308](asistente.py#L308) | Ejecuta `o.write(f"Divisor: {c.divisor}; ")` con los valores disponibles en este punto. |
| [309](asistente.py#L309) | Toma esta rama si `c.id == 6` se cumple. |
| [310](asistente.py#L310) | Ejecuta `o.write(f"Filtro: {(("pares" if c.pares else "impares"))}; ")` con los valores disponibles en este punto. |
| [311](asistente.py#L311) | Toma esta rama si `c.id != 9` se cumple. |
| [312](asistente.py#L312) | Ejecuta `o.write(f"Operacion: {accionNombre(c.accion)}; ")` con los valores disponibles en este punto. |
| [313](asistente.py#L313) | Guarda `9 else ("while" if c.ciclo == 'w' else "for")))}\n")` en `=`. |
| [314](asistente.py#L314) | Toma esta rama si `c.id == 4` se cumple. |
| [315](asistente.py#L315) | Ejecuta `o.write(f"Numero: {((str(c.tabla) if c.fijos else "leido al ejecutar"))}\n")` con los valores disponibles en este punto. |
| [316](asistente.py#L316) | Toma esta rama si `c.id == 8` se cumple. |
| [317](asistente.py#L317) | Ejecuta `o.write(f"Filtro de aprobadas: {(("si; umbral " + str(c.umbral) if c.aprobadas else "no"))}\n")` con los valores disponibles en este punto. |
| [318](asistente.py#L318) | Toma esta rama si `c.id >= 11) and (c.id <= 13` se cumple. |
| [319](asistente.py#L319) | Ejecuta `o.write(f"Texto con espacios: {(("si" if c.espacios else "no"))}\n")` con los valores disponibles en este punto. |
| [320](asistente.py#L320) | Toma esta rama si `c.id == 11` se cumple. |
| [321](asistente.py#L321) | Ejecuta `o.write("Categorias: ")` con los valores disponibles en este punto. |
| [322](asistente.py#L322) | Recorre `i in range(0, 5)`; el límite final de `range` queda fuera del recorrido. |
| [323](asistente.py#L323) | Toma esta rama si `c.categorias[i]` se cumple. |
| [324](asistente.py#L324) | Ejecuta `o.write(f"{i + 1} ")` con los valores disponibles en este punto. |
| [325](asistente.py#L325) | Ejecuta `o.write("(alfanumericos incluyen letras y digitos, aunque coincidan)\n")` con los valores disponibles en este punto. |
| [326](asistente.py#L326) | Toma esta rama si `c.id == 12` se cumple. |
| [327](asistente.py#L327) | Guarda `'t' else c.vocal * 1))}; sin distinguir mayusculas\n")` en `=`. |
| [328](asistente.py#L328) | Toma esta rama si `c.id == 13` se cumple. |
| [329](asistente.py#L329) | Ejecuta `o.write(f"Caracter: {(("fijo '" + c.buscado + "'" if c.charFijo else "leido al ejecutar"))}; distinguir mayusculas: {(("si" if c.distinguir else "no"))}\n")` con los valores disponibles en este punto. |
| [330](asistente.py#L330) | Toma esta rama si `c.id == 14` se cumple. |
| [331](asistente.py#L331) | Ejecuta `o.write(f"Texto de demostracion: {c.textoDemo}\n")` con los valores disponibles en este punto. |
| [332](asistente.py#L332) | Toma esta rama si `c.id == 15` se cumple. |
| [333](asistente.py#L333) | Ejecuta `o.write("Nombre completo (con espacios), edad y sexo F/M se leeran al ejecutar.\n")` con los valores disponibles en este punto. |
| [334](asistente.py#L334) | Ejecuta `o.write("Los demas datos indicados en el .py se pediran cuando ejecutes ese programa.\n")` con los valores disponibles en este punto. |
| [335](asistente.py#L335) | Termina aquí la función y devuelve `o.getvalue()`. |

<a id="asistente-l337"></a>

| Línea | Qué hace |
|---:|---|
| [337](asistente.py#L337) | Define `generar` con los parámetros `c`. El cuerpo se ejecuta al invocarla. |
| [338](asistente.py#L338) | Guarda `str(c.id) + ("w" if c.id in (5, 6) and c.ciclo == "w" else "")` en `nombre`. |
| [339](asistente.py#L339) | Guarda `Path(__file__).resolve().parent / "plantillas" / (nombre + ".txt")` en `ruta`. |
| [340](asistente.py#L340) | Guarda `ruta.read_text(encoding="utf-8")` en `codigo`. |
| [341](asistente.py#L341) | Guarda `{` en `valores`. |
| [342](asistente.py#L342) | Ejecuta `"FIJOS": repr(c.fijos),` con los valores disponibles en este punto. |
| [343](asistente.py#L343) | Ejecuta `"TABLA": repr(c.tabla),` con los valores disponibles en este punto. |
| [344](asistente.py#L344) | Ejecuta `"INICIO": repr(c.inicio),` con los valores disponibles en este punto. |
| [345](asistente.py#L345) | Ejecuta `"FINAL": repr(c.final),` con los valores disponibles en este punto. |
| [346](asistente.py#L346) | Ejecuta `"VALIDAR": repr(c.validar),` con los valores disponibles en este punto. |
| [347](asistente.py#L347) | Ejecuta `"INCLUIRINICIO": repr(c.incluirInicio),` con los valores disponibles en este punto. |
| [348](asistente.py#L348) | Ejecuta `"INCLUIRFINAL": repr(c.incluirFinal),` con los valores disponibles en este punto. |
| [349](asistente.py#L349) | Ejecuta `"DIVISOR": repr(c.divisor),` con los valores disponibles en este punto. |
| [350](asistente.py#L350) | Ejecuta `"PARES": repr(c.pares),` con los valores disponibles en este punto. |
| [351](asistente.py#L351) | Ejecuta `"ACCION": repr(c.accion),` con los valores disponibles en este punto. |
| [352](asistente.py#L352) | Ejecuta `"UMBRAL": repr(c.umbral),` con los valores disponibles en este punto. |
| [353](asistente.py#L353) | Ejecuta `"APROBADAS": repr(c.aprobadas),` con los valores disponibles en este punto. |
| [354](asistente.py#L354) | Ejecuta `"ESPACIOS": repr(c.espacios),` con los valores disponibles en este punto. |
| [355](asistente.py#L355) | Ejecuta `"VOCAL": repr(c.vocal),` con los valores disponibles en este punto. |
| [356](asistente.py#L356) | Ejecuta `"CHARFIJO": repr(c.charFijo),` con los valores disponibles en este punto. |
| [357](asistente.py#L357) | Ejecuta `"BUSCADO": repr(c.buscado),` con los valores disponibles en este punto. |
| [358](asistente.py#L358) | Ejecuta `"DISTINGUIR": repr(c.distinguir),` con los valores disponibles en este punto. |
| [359](asistente.py#L359) | Ejecuta `"TEXTO": repr(c.textoDemo),` con los valores disponibles en este punto. |
| [361](asistente.py#L361) | Toma un elemento por vuelta según `for i, valor in enumerate(c.categorias)`. |
| [362](asistente.py#L362) | Guarda `repr(valor)` en `valores[f"CAT{i}"]`. |
| [363](asistente.py#L363) | Guarda `re.sub(r"@([A-Z0-9]+)@", lambda m: valores[m[1]], codigo)` en `codigo`. |
| [364](asistente.py#L364) | Termina aquí la función y devuelve `"# " + NOMBRES[c.id] + "\n" + codigo`. |

<a id="asistente-l366"></a>

| Línea | Qué hace |
|---:|---|
| [366](asistente.py#L366) | Define `guardar` con los parámetros `c, contenido`. El cuerpo se ejecuta al invocarla. |
| [367](asistente.py#L367) | Guarda `Path("generados")` en `carpeta`. |
| [368](asistente.py#L368) | Guarda `True)` en `carpeta.mkdir(exist_ok`. |
| [369](asistente.py#L369) | Recorre `numero in range(1, 10000)`; el límite final de `range` queda fuera del recorrido. |
| [370](asistente.py#L370) | Guarda `carpeta / f"plantilla_{c.id:02d}_{ARCHIVOS[c.id]}_{numero:04d}.py"` en `nombre`. |
| [371](asistente.py#L371) | Intenta la operación que puede fallar. |
| [372](asistente.py#L372) | Guarda `nombre.open("x", encoding="utf-8")` en `archivo`. |
| [373](asistente.py#L373) | Define qué ocurre en la ruta `except FileExistsError`. |
| [374](asistente.py#L374) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [375](asistente.py#L375) | Intenta la operación que puede fallar. |
| [376](asistente.py#L376) | Abre el recurso con `with archivo` y asegura su cierre al salir del bloque. |
| [377](asistente.py#L377) | Ejecuta `archivo.write(contenido)` con los valores disponibles en este punto. |
| [378](asistente.py#L378) | Define qué ocurre en la ruta `except OSError`. |
| [379](asistente.py#L379) | Ejecuta `nombre.unlink()` con los valores disponibles en este punto. |
| [380](asistente.py#L380) | Completa la definición con `raise`. |
| [381](asistente.py#L381) | Termina aquí la función y devuelve `str(nombre)`. |
| [382](asistente.py#L382) | Interrumpe esta ruta de ejecución con `OSError("No quedan nombres disponibles.")`. |

<a id="asistente-l384"></a>

| Línea | Qué hace |
|---:|---|
| [384](asistente.py#L384) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [385](asistente.py#L385) | Muestra sin cambiar de línea `"ASISTENTE DE PLANTILLAS Python (sin internet, no es IA)\nEjecuta este asistente DESDE la carpeta asisten…`. |
| [386](asistente.py#L386) | Repite el bloque mientras `True` se cumple. |
| [387](asistente.py#L387) | Guarda `entero("\n1 Escribir enunciado, 2 Elegir plantilla, 0 Salir: ", 0, 2)` en `modo`. |
| [388](asistente.py#L388) | Toma esta rama si `modo == 0` se cumple. |
| [389](asistente.py#L389) | Termina aquí la función y devuelve `0`. |
| [390](asistente.py#L390) | Guarda `[]` en `t`. |
| [391](asistente.py#L391) | Guarda `Configuracion()` en `c`. |
| [392](asistente.py#L392) | Toma esta rama si `modo == 1` se cumple. |
| [393](asistente.py#L393) | Guarda `palabras(leer("Enunciado breve: ")).copy()` en `t`. |
| [394](asistente.py#L394) | Guarda `escoger(proponer(t))` en `c.id`. |
| [395](asistente.py#L395) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [396](asistente.py#L396) | Ejecuta `menu()` con los valores disponibles en este punto. |
| [397](asistente.py#L397) | Guarda `entero("Plantilla 1-15 (0 cancela): ", 0, 15)` en `c.id`. |
| [398](asistente.py#L398) | Toma esta rama si `c.id == 0` se cumple. |
| [399](asistente.py#L399) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [400](asistente.py#L400) | Guarda `restricciones(t, c.id)` en `alertas`. |
| [401](asistente.py#L401) | Toma esta rama si `not (len(alertas) == 0)` se cumple. |
| [402](asistente.py#L402) | Muestra sin cambiar de línea `f"Restricciones NO representadas:\n{alertas}"`. |
| [403](asistente.py#L403) | Toma esta rama si `not (siNo("¿Aceptas ajustar el enunciado a la plantilla SIN esas restricciones?"))` se cumple. |
| [404](asistente.py#L404) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [405](asistente.py#L405) | Imprime `f"Propuesta: {NOMBRES[c.id]}"`. |
| [406](asistente.py#L406) | Toma esta rama si `not (siNo("¿Confirmas usar esta plantilla?"))` se cumple. |
| [407](asistente.py#L407) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [408](asistente.py#L408) | Ejecuta `parametros(c, t)` con los valores disponibles en este punto. |
| [409](asistente.py#L409) | Guarda `conflictos(t, c)` en `diferencias`. |
| [410](asistente.py#L410) | Toma esta rama si `not (len(diferencias) == 0)` se cumple. |
| [411](asistente.py#L411) | Muestra sin cambiar de línea `f"Decisiones distintas del enunciado:\n{diferencias}"`. |
| [412](asistente.py#L412) | Toma esta rama si `not (siNo("¿Aceptas esas diferencias expresamente?"))` se cumple. |
| [413](asistente.py#L413) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [414](asistente.py#L414) | Muestra sin cambiar de línea `f"\nRESUMEN PARA REVISAR:\n{resumen(c)}"`. |
| [415](asistente.py#L415) | Toma esta rama si `not (siNo("¿Coincide con lo que necesitas y deseas guardar el .py?"))` se cumple. |
| [416](asistente.py#L416) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [417](asistente.py#L417) | Guarda `guardar(c, generar(c))` en `ruta`. |
| [418](asistente.py#L418) | Imprime `f"Archivo creado: {ruta}"`. |
| [419](asistente.py#L419) | Termina aquí la función y devuelve `0`. |

<a id="asistente-l421"></a>

| Línea | Qué hace |
|---:|---|
| [421](asistente.py#L421) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [422](asistente.py#L422) | Intenta la operación que puede fallar. |
| [423](asistente.py#L423) | Ejecuta el programa principal y entrega su código de salida al sistema. |
| [424](asistente.py#L424) | Define qué ocurre en la ruta `except (EOFError, OSError) as error`. |
| [425](asistente.py#L425) | Interrumpe esta ruta de ejecución con `SystemExit(f"Fin del asistente: {error}")`. |
