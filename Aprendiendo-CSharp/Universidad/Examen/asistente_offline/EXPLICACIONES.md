# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [asistente.cs](asistente.cs)

Genera programas a partir de quince plantillas. Lee parámetros, confirma el resumen y elige un nombre que todavía no existe.
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/asistente.cpp).

**Prueba:** comparación con C++. Entrada: `0`.

<a id="asistente-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asistente.cs#L2) | Habilita los tipos de `System.Linq`. |
| [3](asistente.cs#L3) | Habilita los tipos de `System.Text.RegularExpressions`. |
| [4](asistente.cs#L4) | Habilita los tipos de `System`. |
| [5](asistente.cs#L5) | Habilita los tipos de `System.Collections.Generic`. |
| [6](asistente.cs#L6) | Habilita los tipos de `System.IO`. |
| [8](asistente.cs#L8) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](asistente.cs#L10) | Define `class Opcion`: agrupa los datos o comportamientos que se usarán juntos. |
| [12](asistente.cs#L12) | Guarda `0` en `id`. |
| [13](asistente.cs#L13) | Guarda `""` en `motivo`. |
| [14](asistente.cs#L14) | Al llamar a `Copiar`, evalúa `(Opcion)MemberwiseClone()`. |
| [17](asistente.cs#L17) | Define `class Configuracion`: agrupa los datos o comportamientos que se usarán juntos. |
| [19](asistente.cs#L19) | Guarda `0` en `id`. |
| [20](asistente.cs#L20) | Guarda `7` en `divisor`. |
| [21](asistente.cs#L21) | Guarda `1` en `inicio`. |
| [22](asistente.cs#L22) | Guarda `20` en `final`. |
| [23](asistente.cs#L23) | Guarda `70` en `umbral`. |
| [24](asistente.cs#L24) | Guarda `5` en `tabla`. |
| [25](asistente.cs#L25) | Guarda `'p'` en `accion`. |
| [26](asistente.cs#L26) | Guarda `'w'` en `ciclo`. |
| [27](asistente.cs#L27) | Guarda `false` en `fijos`. |
| [28](asistente.cs#L28) | Guarda `true` en `incluirInicio`. |
| [29](asistente.cs#L29) | Guarda `true` en `incluirFinal`. |
| [30](asistente.cs#L30) | Guarda `true` en `validar`. |
| [31](asistente.cs#L31) | Guarda `true` en `pares`. |
| [32](asistente.cs#L32) | Guarda `false` en `aprobadas`. |
| [33](asistente.cs#L33) | Guarda `true` en `espacios`. |
| [34](asistente.cs#L34) | Guarda `true` en `distinguir`. |
| [35](asistente.cs#L35) | Guarda `false` en `charFijo`. |
| [36](asistente.cs#L36) | Guarda `'a'` en `buscado`. |
| [37](asistente.cs#L37) | Guarda `{ true, true, true, true, true }` en `categorias`. |
| [38](asistente.cs#L38) | Guarda `'t'` en `vocal`. |
| [39](asistente.cs#L39) | Guarda `"Sol"` en `textoDemo`. |
| [42](asistente.cs#L42) | Guarda `new[] { "", "Operaciones con dos numeros", "Comparar numeros", "Validar intervalo", "Tabla de multiplicar", "Multiplos: suma/cantidad/promedio", "Pares o impares: suma/cantidad/promedio", "Clasificar numeros", "Promedio de notas", "Primos en intervalo", "Potencia sin pow", "Clasificar caracteres", "Contar vocales", "Contar un caracter", "Operaciones de string", "Edad, sexo y vocal" }` en `NOMBRES`. |
| [43](asistente.cs#L43) | Guarda `new[] { "", "operaciones", "comparar", "intervalo", "tabla", "multiplos", "paridad", "clasificar_numeros", "notas", "primos", "potencia", "clasificar_caracteres", "vocales", "buscar_caracter", "cadenas", "edad_sexo_vocal" }` en `ARCHIVOS`. |

<a id="asistente-l45"></a>

| Línea | Qué hace |
|---:|---|
| [45](asistente.cs#L45) | Define `leer` con los parámetros `string pregunta`. El cuerpo se ejecuta al invocarla. |
| [47](asistente.cs#L47) | Muestra sin cambiar de línea `pregunta`. |
| [48](asistente.cs#L48) | Termina aquí la función y devuelve `Console.ReadLine() ?? throw new EndOfStreamException()`. |

<a id="asistente-l51"></a>

| Línea | Qué hace |
|---:|---|
| [51](asistente.cs#L51) | Al llamar a `entero`, evalúa ``. |
| [52](asistente.cs#L52) | Ejecuta `enteroSugerido(pregunta, null, minimo, maximo)` con los valores disponibles en este punto. |

<a id="asistente-l54"></a>

| Línea | Qué hace |
|---:|---|
| [54](asistente.cs#L54) | Define `enteroSugerido` con los parámetros `string pregunta, int? sugerido, int minimo, int maximo`. El cuerpo se ejecuta al invocarla. |
| [56](asistente.cs#L56) | Repite el bloque mientras `true` se cumple. |
| [58](asistente.cs#L58) | Guarda `leer(pregunta).Trim()` en `linea`. |
| [59](asistente.cs#L59) | Toma esta rama si `(linea.Length == 0 && sugerido >= minimo && sugerido <= maximo) return sugerido.Value` se cumple. |
| [60](asistente.cs#L60) | Toma esta rama si `(int.TryParse(linea, out int valor) && valor >= minimo && valor <= maximo) return valor` se cumple. |
| [61](asistente.cs#L61) | Imprime `$"Numero invalido; rango: {minimo}..{maximo}."`. |

<a id="asistente-l65"></a>

| Línea | Qué hace |
|---:|---|
| [65](asistente.cs#L65) | Define `siNo` con los parámetros `string pregunta`. El cuerpo se ejecuta al invocarla. |
| [67](asistente.cs#L67) | Repite el bloque mientras `true` se cumple. |
| [69](asistente.cs#L69) | Guarda `leer(pregunta + " (s/n): ")` en `respuesta`. |
| [70](asistente.cs#L70) | Toma esta rama si `(respuesta == "s") \|\| (respuesta == "S")` se cumple. |
| [72](asistente.cs#L72) | Termina aquí la función y devuelve `true`. |
| [74](asistente.cs#L74) | Toma esta rama si `(respuesta == "n") \|\| (respuesta == "N")` se cumple. |
| [76](asistente.cs#L76) | Termina aquí la función y devuelve `false`. |
| [78](asistente.cs#L78) | Muestra sin cambiar de línea `"Escriba s o n.\n"`. |

<a id="asistente-l82"></a>

| Línea | Qué hace |
|---:|---|
| [82](asistente.cs#L82) | Define `normalizar` con los parámetros `string texto`. El cuerpo se ejecuta al invocarla. |
| [84](asistente.cs#L84) | Guarda `texto.ToLowerInvariant()` en `resultado`. |
| [85](asistente.cs#L85) | Guarda `"áéíóúüñ", destino = "aeiouun"` en `origen`. |
| [86](asistente.cs#L86) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < origen.Length; i++) resultado = resultado.Replace(origen[i], destino[i]`. |
| [87](asistente.cs#L87) | Termina aquí la función y devuelve `resultado`. |

<a id="asistente-l90"></a>

| Línea | Qué hace |
|---:|---|
| [90](asistente.cs#L90) | Ejecuta `static List<string> palabras(string texto) =>` con los valores disponibles en este punto. |
| [91](asistente.cs#L91) | Ejecuta `Regex.Matches(normalizar(texto), "[a-z0-9]+").Select(m => m.Value).ToList()` con los valores disponibles en este punto. |

<a id="asistente-l93"></a>

| Línea | Qué hace |
|---:|---|
| [93](asistente.cs#L93) | Al llamar a `tiene`, evalúa `variantes.Any(tokens.Contains)`. |

<a id="asistente-l95"></a>

| Línea | Qué hace |
|---:|---|
| [95](asistente.cs#L95) | Define `agregar` con los parámetros `List<Opcion> opciones, int id, string motivo`. El cuerpo se ejecuta al invocarla. |
| [97](asistente.cs#L97) | Toma esta rama si `!opciones.Any(x => x.id == id)) opciones.Add(new Opcion { id = id, motivo = motivo }` se cumple. |

<a id="asistente-l100"></a>

| Línea | Qué hace |
|---:|---|
| [100](asistente.cs#L100) | Ejecuta `static List<Opcion> proponer(List<string> t)` con los valores disponibles en este punto. |
| [102](asistente.cs#L102) | Guarda `new()` en `r`. |
| [103](asistente.cs#L103) | Guarda `tiene(t, new[] { "promedio", "promediar", "media" })` en `prom`. |
| [104](asistente.cs#L104) | Guarda `tiene(t, new[] { "suma", "sumar", "sumatoria" })` en `sumaAcumulada`. |
| [105](asistente.cs#L105) | Guarda `tiene(t, new[] { "contar", "cuenta", "cantidad", "conteo" })` en `cont`. |
| [106](asistente.cs#L106) | Toma esta rama si `tiene(t, new[] { "multiplo", "multiplos", "divisibles" })` se cumple. |
| [108](asistente.cs#L108) | Ejecuta `agregar(r, 5, "se mencionan multiplos o divisibilidad")` con los valores disponibles en este punto. |
| [110](asistente.cs#L110) | Toma esta rama si `tiene(t, new[] { "par", "pares", "impar", "impares" })` se cumple. |
| [112](asistente.cs#L112) | Ejecuta `agregar(r, 6, "se mencionan pares o impares")` con los valores disponibles en este punto. |
| [114](asistente.cs#L114) | Toma esta rama si `tiene(t, new[] { "nota", "notas", "calificacion", "calificaciones", "aprobadas" })` se cumple. |
| [116](asistente.cs#L116) | Ejecuta `agregar(r, 8, "se mencionan notas o aprobacion")` con los valores disponibles en este punto. |
| [118](asistente.cs#L118) | Toma esta rama si `tiene(t, new[] { "primo", "primos" })` se cumple. |
| [120](asistente.cs#L120) | Ejecuta `agregar(r, 9, "se mencionan numeros primos")` con los valores disponibles en este punto. |
| [122](asistente.cs#L122) | Toma esta rama si `tiene(t, new[] { "potencia", "potencias", "exponente", "elevar" })` se cumple. |
| [124](asistente.cs#L124) | Ejecuta `agregar(r, 10, "se menciona potencia o exponente")` con los valores disponibles en este punto. |
| [126](asistente.cs#L126) | Toma esta rama si `tiene(t, new[] { "vocal", "vocales" })` se cumple. |
| [128](asistente.cs#L128) | Toma esta rama si `tiene(t, new[] { "edad", "sexo", "mujer", "hombre" })` se cumple. |
| [130](asistente.cs#L130) | Ejecuta `agregar(r, 15, "vocal elegida segun edad y sexo")` con los valores disponibles en este punto. |
| [132](asistente.cs#L132) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [134](asistente.cs#L134) | Ejecuta `agregar(r, 12, "se mencionan vocales")` con los valores disponibles en este punto. |
| [137](asistente.cs#L137) | Toma esta rama si `tiene(t, new[] { "mayuscula", "mayusculas", "minuscula", "minusculas", "digito", "digitos", "puntuacion", "alfanumerico", "alfanumericos" })` se cumple. |
| [139](asistente.cs#L139) | Ejecuta `agregar(r, 11, "se piden categorias de caracteres")` con los valores disponibles en este punto. |
| [141](asistente.cs#L141) | Toma esta rama si `(tiene(t, new[] { "clasificar", "clasificacion" })) && (tiene(t, new[] { "caracter", "caracteres", "texto" }))` se cumple. |
| [143](asistente.cs#L143) | Ejecuta `agregar(r, 11, "se pide clasificar caracteres de un texto")` con los valores disponibles en este punto. |
| [145](asistente.cs#L145) | Toma esta rama si `(tiene(t, new[] { "caracter", "caracteres", "letra", "letras", "apariciones" })) && (!(tiene(t, new[] { "mayuscula", "mayusculas", "minuscula", "minusculas", "digito", "digitos", "puntuacion", "alfanumerico", "alfanumericos", "vocal", "vocales" })))` se cumple. |
| [147](asistente.cs#L147) | Ejecuta `agregar(r, 13, "se busca contar apariciones de un caracter")` con los valores disponibles en este punto. |
| [149](asistente.cs#L149) | Toma esta rama si `tiene(t, new[] { "insertar", "borrar", "subcadena", "cadenas", "string", "erase", "insert" })` se cumple. |
| [151](asistente.cs#L151) | Ejecuta `agregar(r, 14, "se mencionan operaciones sobre string")` con los valores disponibles en este punto. |
| [153](asistente.cs#L153) | Toma esta rama si `tiene(t, new[] { "tabla" })` se cumple. |
| [155](asistente.cs#L155) | Ejecuta `agregar(r, 4, "se menciona una tabla")` con los valores disponibles en este punto. |
| [157](asistente.cs#L157) | Toma esta rama si `(tiene(t, new[] { "comparar", "mayor", "menor", "igual" })) && (r.Count == 0)` se cumple. |
| [159](asistente.cs#L159) | Ejecuta `agregar(r, 2, "se mencionan comparaciones")` con los valores disponibles en este punto. |
| [161](asistente.cs#L161) | Toma esta rama si `(tiene(t, new[] { "operaciones", "aritmeticas", "resta", "division" })) && (r.Count == 0)` se cumple. |
| [163](asistente.cs#L163) | Ejecuta `agregar(r, 1, "se mencionan operaciones basicas")` con los valores disponibles en este punto. |
| [165](asistente.cs#L165) | Toma esta rama si `tiene(t, new[] { "positivo", "positivos", "negativo", "negativos", "ceros" })` se cumple. |
| [167](asistente.cs#L167) | Ejecuta `agregar(r, 7, "se pide clasificar numeros por su signo")` con los valores disponibles en este punto. |
| [169](asistente.cs#L169) | Toma esta rama si `(tiene(t, new[] { "validar", "validacion", "intervalo" })) && (r.Count == 0)` se cumple. |
| [171](asistente.cs#L171) | Ejecuta `agregar(r, 3, "se menciona validacion de intervalo")` con los valores disponibles en este punto. |
| [173](asistente.cs#L173) | Toma esta rama si `(r.Count == 0) && (((prom) \|\| (sumaAcumulada)) \|\| (cont))` se cumple. |
| [175](asistente.cs#L175) | Toma esta rama si `prom` se cumple. |
| [177](asistente.cs#L177) | Ejecuta `agregar(r, 5, "promedio de multiplos (filtro sin especificar)")` con los valores disponibles en este punto. |
| [178](asistente.cs#L178) | Ejecuta `agregar(r, 6, "promedio de pares/impares (filtro sin especificar)")` con los valores disponibles en este punto. |
| [179](asistente.cs#L179) | Ejecuta `agregar(r, 8, "promedio de notas (datos sin especificar)")` con los valores disponibles en este punto. |
| [181](asistente.cs#L181) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [183](asistente.cs#L183) | Ejecuta `agregar(r, 5, "suma o conteo en intervalo (filtro sin especificar)")` con los valores disponibles en este punto. |
| [184](asistente.cs#L184) | Ejecuta `agregar(r, 6, "suma o conteo de pares/impares (filtro sin especificar)")` con los valores disponibles en este punto. |
| [185](asistente.cs#L185) | Ejecuta `agregar(r, 7, "conteo de signos en lista (datos sin especificar)")` con los valores disponibles en este punto. |
| [188](asistente.cs#L188) | Termina aquí la función y devuelve `r`. |

<a id="asistente-l191"></a>

| Línea | Qué hace |
|---:|---|
| [191](asistente.cs#L191) | Define `divisorEnTexto` con los parámetros `List<string> tokens`. El cuerpo se ejecuta al invocarla. |
| [193](asistente.cs#L193) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i + 2 < tokens.Count; i++`. |
| [194](asistente.cs#L194) | Toma esta rama si `(tokens[i] == "multiplo" \|\| tokens[i] == "multiplos" \|\| tokens[i] == "divisibles"` se cumple. |
| [195](asistente.cs#L195) | Guarda `"de" && int.TryParse(tokens[i + 2], out int valor) && valor >= 1 && valor <= 10000)` en `=`. |
| [196](asistente.cs#L196) | Termina aquí la función y devuelve `valor`. |
| [197](asistente.cs#L197) | Termina aquí la función y devuelve `0`. |

<a id="asistente-l200"></a>

| Línea | Qué hace |
|---:|---|
| [200](asistente.cs#L200) | Define `restricciones` con los parámetros `List<string> t, int id`. El cuerpo se ejecuta al invocarla. |
| [202](asistente.cs#L202) | Guarda `new()` en `avisos`. |
| [203](asistente.cs#L203) | Toma esta rama si `tiene(t, new[] { "ordenar", "ordenamiento", "archivo", "archivos", "vector", "vectores", "recursion", "recursivo", "mediana", "porcentaje", "matriz", "matrices", "factorial" })` se cumple. |
| [205](asistente.cs#L205) | Ejecuta `avisos.Add("Hay requisitos fuera de estas plantillas (ordenar, archivos, vectores, matrices, mediana, porcentaje o factorial).")` con los valores disponibles en este punto. |
| [207](asistente.cs#L207) | Toma esta rama si `(((tiene(t, new[] { "while" })) && (id != 3)) && (id != 5)) && (id != 6)` se cumple. |
| [209](asistente.cs#L209) | Ejecuta `avisos.Add("Se menciona WHILE, pero esta plantilla no ofrece ese ciclo como parametro.")` con los valores disponibles en este punto. |
| [211](asistente.cs#L211) | Toma esta rama si `(tiene(t, new[] { "for" })) && ((id == 3) \|\| (id == 10))` se cumple. |
| [213](asistente.cs#L213) | Ejecuta `avisos.Add("Se menciona FOR, pero esta plantilla usa WHILE.")` con los valores disponibles en este punto. |
| [215](asistente.cs#L215) | Toma esta rama si `(tiene(t, new[] { "sin" })) && (tiene(t, new[] { "while", "for", "ciclos", "if" }))` se cumple. |
| [217](asistente.cs#L217) | Ejecuta `avisos.Add("Las prohibiciones de ciclos o condiciones no se interpretan automaticamente.")` con los valores disponibles en este punto. |
| [219](asistente.cs#L219) | Toma esta rama si `(id == 5) && (tiene(t, new[] { "par", "pares", "impar", "impares" }))` se cumple. |
| [221](asistente.cs#L221) | Ejecuta `avisos.Add("Esta plantilla selecciona multiplos; no combina un filtro adicional par/impar.")` con los valores disponibles en este punto. |
| [223](asistente.cs#L223) | Toma esta rama si `(id == 6) && (tiene(t, new[] { "multiplo", "multiplos" }))` se cumple. |
| [225](asistente.cs#L225) | Ejecuta `avisos.Add("Esta plantilla filtra paridad; no combina un divisor adicional.")` con los valores disponibles en este punto. |
| [227](asistente.cs#L227) | Toma esta rama si `(id == 8) && (tiene(t, new[] { "multiplo", "multiplos", "par", "pares" }))` se cumple. |
| [229](asistente.cs#L229) | Ejecuta `avisos.Add("El promedio de notas no aplica filtros de multiplos ni paridad.")` con los valores disponibles en este punto. |
| [231](asistente.cs#L231) | Toma esta rama si `(((tiene(t, new[] { "promedio", "promediar", "media" })) && (id != 5)) && (id != 6)) && (id != 8)` se cumple. |
| [233](asistente.cs#L233) | Ejecuta `avisos.Add("Esta plantilla no calcula un promedio.")` con los valores disponibles en este punto. |
| [235](asistente.cs#L235) | Toma esta rama si `(tiene(t, new[] { "primo", "primos" })) && (id != 9)` se cumple. |
| [237](asistente.cs#L237) | Ejecuta `avisos.Add("Esta plantilla no filtra numeros primos.")` con los valores disponibles en este punto. |
| [239](asistente.cs#L239) | Toma esta rama si `((tiene(t, new[] { "vocal", "vocales" })) && (id != 12)) && (id != 15)` se cumple. |
| [241](asistente.cs#L241) | Ejecuta `avisos.Add("Esta plantilla no cuenta vocales como tales.")` con los valores disponibles en este punto. |
| [243](asistente.cs#L243) | Toma esta rama si `((tiene(t, new[] { "multiplo", "multiplos", "divisibles" })) && (id != 5)) && (id != 6)` se cumple. |
| [245](asistente.cs#L245) | Ejecuta `avisos.Add("Esta plantilla no filtra multiplos de un divisor.")` con los valores disponibles en este punto. |
| [247](asistente.cs#L247) | Toma esta rama si `((((tiene(t, new[] { "suma", "sumar", "sumatoria" })) && (id != 1)) && (id != 5)) && (id != 6)) && (id != 7)` se cumple. |
| [249](asistente.cs#L249) | Ejecuta `avisos.Add("Esta plantilla no muestra una suma de los datos.")` con los valores disponibles en este punto. |
| [251](asistente.cs#L251) | Toma esta rama si `(((((((tiene(t, new[] { "contar", "cuenta", "cantidad", "conteo" })) && (id != 5)) && (id != 6)) && (id != 7)) && (id != 11)) && (id != 12)) && (id != 13)) && (id != 15)` se cumple. |
| [253](asistente.cs#L253) | Ejecuta `avisos.Add("Esta plantilla no muestra una cantidad de elementos.")` con los valores disponibles en este punto. |
| [255](asistente.cs#L255) | Guarda `""` en `salida`. |
| [256](asistente.cs#L256) | Toma un elemento por vuelta según `foreach (var aviso in avisos)`. |
| [258](asistente.cs#L258) | Añade al valor anterior de `salida` la expresión `"- " + aviso + "\n"`. |
| [260](asistente.cs#L260) | Termina aquí la función y devuelve `salida`. |

<a id="asistente-l263"></a>

| Línea | Qué hace |
|---:|---|
| [263](asistente.cs#L263) | Define `conflictos` con los parámetros `List<string> t, Configuracion c`. El cuerpo se ejecuta al invocarla. |
| [265](asistente.cs#L265) | Guarda `""` en `avisos`. |
| [266](asistente.cs#L266) | Toma esta rama si `((c.id == 5) \|\| (c.id == 6)) && (!(t.Count == 0))` se cumple. |
| [268](asistente.cs#L268) | Toma esta rama si `(tiene(t, new[] { "promedio", "promediar", "media" })) && (c.accion != 'p')` se cumple. |
| [270](asistente.cs#L270) | Añade al valor anterior de `avisos` la expresión `"- El enunciado pide promedio; elegiste otra operacion.\n"`. |
| [272](asistente.cs#L272) | Toma esta rama si `(tiene(t, new[] { "suma", "sumar", "sumatoria" })) && (c.accion != 's')` se cumple. |
| [274](asistente.cs#L274) | Añade al valor anterior de `avisos` la expresión `"- El enunciado pide suma; elegiste otra operacion.\n"`. |
| [276](asistente.cs#L276) | Toma esta rama si `(tiene(t, new[] { "contar", "cuenta", "cantidad", "conteo" })) && (c.accion != 'c')` se cumple. |
| [278](asistente.cs#L278) | Añade al valor anterior de `avisos` la expresión `"- El enunciado pide conteo; elegiste otra operacion.\n"`. |
| [280](asistente.cs#L280) | Toma esta rama si `((c.id == 5) && (divisorEnTexto(t) != 0)) && (c.divisor != divisorEnTexto(t))` se cumple. |
| [282](asistente.cs#L282) | Añade al valor anterior de `avisos` la expresión `"- El divisor elegido difiere del numero que aparece tras 'multiplos de'.\n"`. |
| [284](asistente.cs#L284) | Toma esta rama si `(tiene(t, new[] { "while" })) && (c.ciclo != 'w')` se cumple. |
| [286](asistente.cs#L286) | Añade al valor anterior de `avisos` la expresión `"- El enunciado menciona while; elegiste for.\n"`. |
| [288](asistente.cs#L288) | Toma esta rama si `(tiene(t, new[] { "for" })) && (c.ciclo != 'f')` se cumple. |
| [290](asistente.cs#L290) | Añade al valor anterior de `avisos` la expresión `"- El enunciado menciona for; elegiste while.\n"`. |
| [292](asistente.cs#L292) | Toma esta rama si `((c.id == 6) && (tiene(t, new[] { "impar", "impares" }))) && (c.pares)` se cumple. |
| [294](asistente.cs#L294) | Añade al valor anterior de `avisos` la expresión `"- El enunciado dice impares; elegiste pares.\n"`. |
| [296](asistente.cs#L296) | Toma esta rama si `((c.id == 6) && (tiene(t, new[] { "par", "pares" }))) && (!(c.pares))` se cumple. |
| [298](asistente.cs#L298) | Añade al valor anterior de `avisos` la expresión `"- El enunciado dice pares; elegiste impares.\n"`. |
| [301](asistente.cs#L301) | Termina aquí la función y devuelve `avisos`. |

<a id="asistente-l304"></a>

| Línea | Qué hace |
|---:|---|
| [304](asistente.cs#L304) | Define `menu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [306](asistente.cs#L306) | Muestra sin cambiar de línea `"\nPlantillas disponibles:\n"`. |
| [307](asistente.cs#L307) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i <= 15; i++`. |
| [309](asistente.cs#L309) | Imprime `$"{i}. {NOMBRES[i]}"`. |

<a id="asistente-l313"></a>

| Línea | Qué hace |
|---:|---|
| [313](asistente.cs#L313) | Define `escoger` con los parámetros `List<Opcion> candidatos`. El cuerpo se ejecuta al invocarla. |
| [315](asistente.cs#L315) | Toma esta rama si `candidatos.Count == 0` se cumple. |
| [317](asistente.cs#L317) | Muestra sin cambiar de línea `"No reconozco ese enunciado con reglas simples. Elija manualmente.\n"`. |
| [318](asistente.cs#L318) | Ejecuta `menu()` con los valores disponibles en este punto. |
| [319](asistente.cs#L319) | Termina aquí la función y devuelve `entero("Plantilla 1-15 (0 cancela): ", 0, 15)`. |
| [321](asistente.cs#L321) | Muestra sin cambiar de línea `"Propuestas (no son una interpretacion general del enunciado):\n"`. |
| [322](asistente.cs#L322) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < candidatos.Count; i++`. |
| [324](asistente.cs#L324) | Imprime `$"{i + 1}. [{candidatos[i].id}] {NOMBRES[candidatos[i].id]}: {candidatos[i].motivo}"`. |
| [326](asistente.cs#L326) | Toma esta rama si `candidatos.Count > 1` se cumple. |
| [328](asistente.cs#L328) | Muestra sin cambiar de línea `"Hay varias interpretaciones; escoja expresamente.\n"`. |
| [330](asistente.cs#L330) | Guarda `entero("Propuesta 1..N (0 abre el menu): ", 0, (int)(candidatos.Count))` en `opcion`. |
| [331](asistente.cs#L331) | Toma esta rama si `opcion == 0` se cumple. |
| [333](asistente.cs#L333) | Ejecuta `menu()` con los valores disponibles en este punto. |
| [334](asistente.cs#L334) | Termina aquí la función y devuelve `entero("Plantilla 1-15 (0 cancela): ", 0, 15)`. |
| [336](asistente.cs#L336) | Termina aquí la función y devuelve `candidatos[opcion - 1].id`. |

<a id="asistente-l339"></a>

| Línea | Qué hace |
|---:|---|
| [339](asistente.cs#L339) | Define `accionNombre` con los parámetros `char accion`. El cuerpo se ejecuta al invocarla. |
| [341](asistente.cs#L341) | Toma esta rama si `accion == 's'` se cumple. |
| [343](asistente.cs#L343) | Termina aquí la función y devuelve `"suma"`. |
| [345](asistente.cs#L345) | Toma esta rama si `accion == 'c'` se cumple. |
| [347](asistente.cs#L347) | Termina aquí la función y devuelve `"cantidad"`. |
| [349](asistente.cs#L349) | Termina aquí la función y devuelve `"promedio"`. |

<a id="asistente-l352"></a>

| Línea | Qué hace |
|---:|---|
| [352](asistente.cs#L352) | Define `preguntarIntervalo` con los parámetros `Configuracion c, bool permitirCiclo`. El cuerpo se ejecuta al invocarla. |
| [354](asistente.cs#L354) | Guarda `siNo("¿Extremos fijos en el codigo en vez de leidos al ejecutar?")` en `c.fijos`. |
| [355](asistente.cs#L355) | Toma esta rama si `c.fijos` se cumple. |
| [357](asistente.cs#L357) | Guarda `entero("Inicio fijo (-10000..10000): ", -10000, 10000)` en `c.inicio`. |
| [358](asistente.cs#L358) | Guarda `entero("Final fijo (-10000..10000): ", -10000, 10000)` en `c.final`. |
| [360](asistente.cs#L360) | Guarda `siNo("¿Incluir el extremo inicial?")` en `c.incluirInicio`. |
| [361](asistente.cs#L361) | Guarda `siNo("¿Incluir el extremo final?")` en `c.incluirFinal`. |
| [362](asistente.cs#L362) | Guarda `siNo("¿Exigir inicio < final?")` en `c.validar`. |
| [363](asistente.cs#L363) | Toma esta rama si `(c.fijos) && (c.validar)` se cumple. |
| [365](asistente.cs#L365) | Repite el bloque mientras `c.inicio >= c.final` se cumple. |
| [367](asistente.cs#L367) | Muestra sin cambiar de línea `"Los extremos fijos deben cumplir inicio < final.\n"`. |
| [368](asistente.cs#L368) | Guarda `entero("Nuevo inicio: ", -10000, 10000)` en `c.inicio`. |
| [369](asistente.cs#L369) | Guarda `entero("Nuevo final: ", -10000, 10000)` en `c.final`. |
| [372](asistente.cs#L372) | Toma esta rama si `permitirCiclo` se cumple. |
| [374](asistente.cs#L374) | Guarda `(entero("Ciclo: 1 while, 2 for: ", 1, 2) == 1 ? 'w' : 'f')` en `c.ciclo`. |

<a id="asistente-l378"></a>

| Línea | Qué hace |
|---:|---|
| [378](asistente.cs#L378) | Define `parametros` con los parámetros `Configuracion c, List<string> t`. El cuerpo se ejecuta al invocarla. |
| [380](asistente.cs#L380) | Toma esta rama si `c.id == 1 \|\| c.id == 2 \|\| c.id == 3 \|\| c.id == 10 \|\| c.id == 15` se cumple. |
| [382](asistente.cs#L382) | Muestra sin cambiar de línea `"Los numeros, el nombre u otros datos se leeran AL EJECUTAR el .cs.\n"`. |
| [384](asistente.cs#L384) | Toma esta rama si `if (c.id == 4)` se cumple. |
| [386](asistente.cs#L386) | Guarda `siNo("¿Numero de la tabla fijo en el codigo?")` en `c.fijos`. |
| [387](asistente.cs#L387) | Toma esta rama si `c.fijos` se cumple. |
| [389](asistente.cs#L389) | Guarda `entero("Numero fijo (-10000..10000): ", -10000, 10000)` en `c.tabla`. |
| [392](asistente.cs#L392) | Toma esta rama si `if (c.id == 5)` se cumple. |
| [394](asistente.cs#L394) | Guarda `divisorEnTexto(t)` en `sugerido`. |
| [395](asistente.cs#L395) | Guarda `enteroSugerido("Divisor positivo 1..10000 (Enter acepta sugerido): ", (sugerido == 0 ? 7 : sugerido), 1, 10000)` en `c.divisor`. |
| [396](asistente.cs#L396) | Muestra sin cambiar de línea `"Un divisor cero no se admite.\n"`. |
| [397](asistente.cs#L397) | Guarda `entero("Resultado: 1 suma, 2 cantidad, 3 promedio: ", 1, 3)` en `a`. |
| [398](asistente.cs#L398) | Guarda `(a == 1 ? 's' : (a == 2 ? 'c' : 'p'))` en `c.accion`. |
| [399](asistente.cs#L399) | Ejecuta `preguntarIntervalo(c, true)` con los valores disponibles en este punto. |
| [401](asistente.cs#L401) | Toma esta rama si `if (c.id == 6)` se cumple. |
| [403](asistente.cs#L403) | Guarda `entero("Filtro: 1 pares, 2 impares: ", 1, 2) == 1` en `c.pares`. |
| [404](asistente.cs#L404) | Guarda `entero("Resultado: 1 suma, 2 cantidad, 3 promedio: ", 1, 3)` en `a`. |
| [405](asistente.cs#L405) | Guarda `(a == 1 ? 's' : (a == 2 ? 'c' : 'p'))` en `c.accion`. |
| [406](asistente.cs#L406) | Ejecuta `preguntarIntervalo(c, true)` con los valores disponibles en este punto. |
| [408](asistente.cs#L408) | Toma esta rama si `if (c.id == 7)` se cumple. |
| [410](asistente.cs#L410) | Muestra sin cambiar de línea `"Se leera una cantidad positiva y luego esa cantidad de enteros.\n"`. |
| [412](asistente.cs#L412) | Toma esta rama si `if (c.id == 8)` se cumple. |
| [414](asistente.cs#L414) | Guarda `siNo("¿Promedio SOLO de notas aprobadas?")` en `c.aprobadas`. |
| [415](asistente.cs#L415) | Toma esta rama si `c.aprobadas` se cumple. |
| [417](asistente.cs#L417) | Guarda `entero("Nota minima aprobatoria (0..100): ", 0, 100)` en `c.umbral`. |
| [420](asistente.cs#L420) | Toma esta rama si `if (c.id == 9)` se cumple. |
| [422](asistente.cs#L422) | Ejecuta `preguntarIntervalo(c, false)` con los valores disponibles en este punto. |
| [424](asistente.cs#L424) | Toma esta rama si `if (c.id == 11)` se cumple. |
| [426](asistente.cs#L426) | Guarda `siNo("¿Texto con espacios (línea completa)?")` en `c.espacios`. |
| [427](asistente.cs#L427) | Muestra sin cambiar de línea `"Categorias 1 mayusculas, 2 minusculas, 3 digitos, 4 puntuacion, 5 alfanumericos.\n"`. |
| [428](asistente.cs#L428) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 5; i++`. |
| [430](asistente.cs#L430) | Guarda `siNo("¿Contar categoria " + i + 1.ToString() + "?")` en `c.categorias[i]`. |
| [432](asistente.cs#L432) | Toma esta rama si `((((!(c.categorias[0])) && (!(c.categorias[1]))) && (!(c.categorias[2]))) && (!(c.categorias[3]))) && (!(c.categorias[4]))` se cumple. |
| [434](asistente.cs#L434) | Muestra sin cambiar de línea `"Seleccione al menos una categoria; se activan las cinco para revisar.\n"`. |
| [435](asistente.cs#L435) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < 5; j++`. |
| [437](asistente.cs#L437) | Guarda `true` en `c.categorias[j]`. |
| [441](asistente.cs#L441) | Toma esta rama si `if (c.id == 12)` se cumple. |
| [443](asistente.cs#L443) | Guarda `siNo("¿Texto con espacios (línea completa)?")` en `c.espacios`. |
| [444](asistente.cs#L444) | Guarda `entero("Vocales: 1 todas, 2 una concreta: ", 1, 2)` en `a`. |
| [445](asistente.cs#L445) | Toma esta rama si `a == 2` se cumple. |
| [447](asistente.cs#L447) | Repite el bloque mientras `true` se cumple. |
| [449](asistente.cs#L449) | Guarda `normalizar(leer("¿Cual vocal (a/e/i/o/u)? "))` en `s`. |
| [450](asistente.cs#L450) | Toma esta rama si `(s.Length == 1) && ("aeiou".IndexOf(s[0]) != -1)` se cumple. |
| [452](asistente.cs#L452) | Guarda `s[0]` en `c.vocal`. |
| [453](asistente.cs#L453) | Sale del ciclo o de la alternativa actual. |
| [455](asistente.cs#L455) | Muestra sin cambiar de línea `"Elija una vocal simple.\n"`. |
| [459](asistente.cs#L459) | Toma esta rama si `if (c.id == 13)` se cumple. |
| [461](asistente.cs#L461) | Guarda `siNo("¿Texto con espacios (línea completa)?")` en `c.espacios`. |
| [462](asistente.cs#L462) | Guarda `siNo("¿Distinguir mayusculas de minusculas?")` en `c.distinguir`. |
| [463](asistente.cs#L463) | Guarda `siNo("¿Caracter a buscar fijo en el codigo?")` en `c.charFijo`. |
| [464](asistente.cs#L464) | Toma esta rama si `c.charFijo` se cumple. |
| [466](asistente.cs#L466) | Repite el bloque mientras `true` se cumple. |
| [468](asistente.cs#L468) | Guarda `leer("Caracter ASCII fijo (un byte, puede ser espacio): ")` en `s`. |
| [469](asistente.cs#L469) | Toma esta rama si `((((s.Length == 1) && (s[0] < 128)) && (s[0] >= ' ')) && (s[0] != '\\')) && (s[0] != '\'')` se cumple. |
| [471](asistente.cs#L471) | Guarda `s[0]` en `c.buscado`. |
| [472](asistente.cs#L472) | Sale del ciclo o de la alternativa actual. |
| [474](asistente.cs#L474) | Muestra sin cambiar de línea `"Escriba un unico caracter ASCII imprimible (sin barra o comilla).\n"`. |
| [477](asistente.cs#L477) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [479](asistente.cs#L479) | Muestra sin cambiar de línea `"El caracter se leera por teclado AL EJECUTAR (no puede ser espacio).\n"`. |
| [482](asistente.cs#L482) | Toma esta rama si `if (c.id == 14)` se cumple. |
| [484](asistente.cs#L484) | Repite el bloque mientras `true` se cumple. |
| [486](asistente.cs#L486) | Guarda `leer("Texto inicial ASCII para la demostracion (1..40 caracteres): ")` en `c.textoDemo`. |
| [487](asistente.cs#L487) | Guarda `!(c.textoDemo.Length == 0) && c.textoDemo.Length <= 40` en `valido`. |
| [488](asistente.cs#L488) | Toma un elemento por vuelta según `foreach (var b in c.textoDemo)`. |
| [490](asistente.cs#L490) | Toma esta rama si `(b < 32) \|\| (b > 126)` se cumple. |
| [492](asistente.cs#L492) | Guarda `false` en `valido`. |
| [495](asistente.cs#L495) | Toma esta rama si `valido` se cumple. |
| [497](asistente.cs#L497) | Sale del ciclo o de la alternativa actual. |
| [499](asistente.cs#L499) | Muestra sin cambiar de línea `"Solo ASCII imprimible, entre 1 y 40 caracteres.\n"`. |

<a id="asistente-l504"></a>

| Línea | Qué hace |
|---:|---|
| [504](asistente.cs#L504) | Define `resumen` con los parámetros `Configuracion c`. El cuerpo se ejecuta al invocarla. |
| [506](asistente.cs#L506) | Guarda `new StringWriter()` en `o`. |
| [507](asistente.cs#L507) | Ejecuta `o.Write($"Plantilla {c.id}: {NOMBRES[c.id]}\n")` con los valores disponibles en este punto. |
| [508](asistente.cs#L508) | Toma esta rama si `((c.id == 5) \|\| (c.id == 6)) \|\| (c.id == 9)` se cumple. |
| [510](asistente.cs#L510) | Toma esta rama si `c.id == 5` se cumple. |
| [512](asistente.cs#L512) | Ejecuta `o.Write($"Divisor: {c.divisor}; ")` con los valores disponibles en este punto. |
| [514](asistente.cs#L514) | Toma esta rama si `c.id == 6` se cumple. |
| [516](asistente.cs#L516) | Ejecuta `o.Write($"Filtro: {(((c.pares ? "pares" : "impares")))}; ")` con los valores disponibles en este punto. |
| [518](asistente.cs#L518) | Toma esta rama si `c.id != 9` se cumple. |
| [520](asistente.cs#L520) | Ejecuta `o.Write($"Operacion: {accionNombre(c.accion)}; ")` con los valores disponibles en este punto. |
| [522](asistente.cs#L522) | Guarda `9 ? "for" : (c.ciclo == 'w' ? "while" : "for"))))}\n")` en `=`. |
| [524](asistente.cs#L524) | Toma esta rama si `c.id == 4` se cumple. |
| [526](asistente.cs#L526) | Ejecuta `o.Write($"Numero: {(((c.fijos ? c.tabla.ToString() : "leido al ejecutar")))}\n")` con los valores disponibles en este punto. |
| [528](asistente.cs#L528) | Toma esta rama si `c.id == 8` se cumple. |
| [530](asistente.cs#L530) | Ejecuta `o.Write($"Filtro de aprobadas: {(((c.aprobadas ? "si; umbral " + c.umbral.ToString() : "no")))}\n")` con los valores disponibles en este punto. |
| [532](asistente.cs#L532) | Toma esta rama si `(c.id >= 11) && (c.id <= 13)` se cumple. |
| [534](asistente.cs#L534) | Ejecuta `o.Write($"Texto con espacios: {(((c.espacios ? "si" : "no")))}\n")` con los valores disponibles en este punto. |
| [536](asistente.cs#L536) | Toma esta rama si `c.id == 11` se cumple. |
| [538](asistente.cs#L538) | Ejecuta `o.Write("Categorias: ")` con los valores disponibles en este punto. |
| [539](asistente.cs#L539) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 5; i++`. |
| [541](asistente.cs#L541) | Toma esta rama si `c.categorias[i]` se cumple. |
| [543](asistente.cs#L543) | Ejecuta `o.Write($"{i + 1} ")` con los valores disponibles en este punto. |
| [546](asistente.cs#L546) | Ejecuta `o.Write("(alfanumericos incluyen letras y digitos, aunque coincidan)\n")` con los valores disponibles en este punto. |
| [548](asistente.cs#L548) | Toma esta rama si `c.id == 12` se cumple. |
| [550](asistente.cs#L550) | Guarda `'t' ? "todas" : new string(c.vocal, 1))))}; sin distinguir mayusculas\n")` en `=`. |
| [552](asistente.cs#L552) | Toma esta rama si `c.id == 13` se cumple. |
| [554](asistente.cs#L554) | Ejecuta `o.Write($"Caracter: {(((c.charFijo ? "fijo '" + c.buscado + "'" : "leido al ejecutar")))}; distinguir mayusculas: {(((c.distinguir ? "si" : "no")))}\n")` con los valores disponibles en este punto. |
| [556](asistente.cs#L556) | Toma esta rama si `c.id == 14` se cumple. |
| [558](asistente.cs#L558) | Ejecuta `o.Write($"Texto de demostracion: {c.textoDemo}\n")` con los valores disponibles en este punto. |
| [560](asistente.cs#L560) | Toma esta rama si `c.id == 15` se cumple. |
| [562](asistente.cs#L562) | Ejecuta `o.Write("Nombre completo (con espacios), edad y sexo F/M se leeran al ejecutar.\n")` con los valores disponibles en este punto. |
| [564](asistente.cs#L564) | Ejecuta `o.Write("Los demas datos indicados en el .cs se pediran cuando ejecutes ese programa.\n")` con los valores disponibles en este punto. |
| [565](asistente.cs#L565) | Termina aquí la función y devuelve `o.ToString()`. |

<a id="asistente-l568"></a>

| Línea | Qué hace |
|---:|---|
| [568](asistente.cs#L568) | Define `generar` con los parámetros `Configuracion c, [System.Runtime.CompilerServices.CallerFilePath] string fuente = ""`. El cuerpo se ejecuta al invocarla. |
| [570](asistente.cs#L570) | Guarda `c.id.ToString() + ((c.id == 5 \|\| c.id == 6) && c.ciclo == 'w' ? "w" : "")` en `nombre`. |
| [571](asistente.cs#L571) | Guarda `Path.Combine(Path.GetDirectoryName(fuente)!, "plantillas", nombre + ".txt")` en `ruta`. |
| [572](asistente.cs#L572) | Guarda `File.ReadAllText(ruta)` en `codigo`. |
| [573](asistente.cs#L573) | Guarda `new Dictionary<string, string>` en `valores`. |
| [575](asistente.cs#L575) | Guarda `c.fijos ? "true" : "false",` en `["FIJOS"]`. |
| [576](asistente.cs#L576) | Guarda `c.tabla.ToString(),` en `["TABLA"]`. |
| [577](asistente.cs#L577) | Guarda `c.inicio.ToString(),` en `["INICIO"]`. |
| [578](asistente.cs#L578) | Guarda `c.final.ToString(),` en `["FINAL"]`. |
| [579](asistente.cs#L579) | Guarda `c.validar ? "true" : "false",` en `["VALIDAR"]`. |
| [580](asistente.cs#L580) | Guarda `c.incluirInicio ? "true" : "false",` en `["INCLUIRINICIO"]`. |
| [581](asistente.cs#L581) | Guarda `c.incluirFinal ? "true" : "false",` en `["INCLUIRFINAL"]`. |
| [582](asistente.cs#L582) | Guarda `c.divisor.ToString(),` en `["DIVISOR"]`. |
| [583](asistente.cs#L583) | Guarda `c.pares ? "true" : "false",` en `["PARES"]`. |
| [584](asistente.cs#L584) | Guarda `"(char)" + (int)c.accion,` en `["ACCION"]`. |
| [585](asistente.cs#L585) | Guarda `c.umbral.ToString(),` en `["UMBRAL"]`. |
| [586](asistente.cs#L586) | Guarda `c.aprobadas ? "true" : "false",` en `["APROBADAS"]`. |
| [587](asistente.cs#L587) | Guarda `c.espacios ? "true" : "false",` en `["ESPACIOS"]`. |
| [588](asistente.cs#L588) | Guarda `"(char)" + (int)c.vocal,` en `["VOCAL"]`. |
| [589](asistente.cs#L589) | Guarda `c.charFijo ? "true" : "false",` en `["CHARFIJO"]`. |
| [590](asistente.cs#L590) | Guarda `"(char)" + (int)c.buscado,` en `["BUSCADO"]`. |
| [591](asistente.cs#L591) | Guarda `c.distinguir ? "true" : "false",` en `["DISTINGUIR"]`. |
| [592](asistente.cs#L592) | Guarda `"\"" + c.textoDemo.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"",` en `["TEXTO"]`. |
| [594](asistente.cs#L594) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < c.categorias.Length; i++`. |
| [595](asistente.cs#L595) | Guarda `Regex.Replace(codigo, "@([A-Z0-9]+)@", m => valores[m.Groups[1].Value])` en `codigo`. |
| [596](asistente.cs#L596) | Termina aquí la función y devuelve `"// " + NOMBRES[c.id] + "\n" + codigo`. |

<a id="asistente-l599"></a>

| Línea | Qué hace |
|---:|---|
| [599](asistente.cs#L599) | Define `guardar` con los parámetros `Configuracion c, string contenido`. El cuerpo se ejecuta al invocarla. |
| [601](asistente.cs#L601) | Ejecuta `Directory.CreateDirectory("generados")` con los valores disponibles en este punto. |
| [602](asistente.cs#L602) | Controla el índice con inicialización, condición de continuación y actualización: `int numero = 1; numero <= 9999; numero++`. |
| [604](asistente.cs#L604) | Guarda `Path.Combine("generados", $"plantilla_{c.id:D2}_{ARCHIVOS[c.id]}_{numero:D4}.cs")` en `nombre`. |
| [605](asistente.cs#L605) | Completa la definición con `FileStream archivo`. |
| [606](asistente.cs#L606) | Intenta la operación que puede fallar. |
| [607](asistente.cs#L607) | Define qué ocurre en la ruta `catch (IOException) when (File.Exists(nombre)) { continue; }`. |
| [608](asistente.cs#L608) | Intenta la operación que puede fallar. |
| [610](asistente.cs#L610) | Abre el recurso con `using var salida = new StreamWriter(archivo)` y asegura su cierre al salir del bloque. |
| [611](asistente.cs#L611) | Ejecuta `salida.Write(contenido)` con los valores disponibles en este punto. |
| [613](asistente.cs#L613) | Define qué ocurre en la ruta `catch (IOException) { File.Delete(nombre); throw; }`. |
| [614](asistente.cs#L614) | Termina aquí la función y devuelve `nombre`. |
| [616](asistente.cs#L616) | Ejecuta `throw new IOException("No quedan nombres disponibles.")` con los valores disponibles en este punto. |

<a id="asistente-l619"></a>

| Línea | Qué hace |
|---:|---|
| [619](asistente.cs#L619) | Define `Ejecutar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [621](asistente.cs#L621) | Fija el punto como separador decimal en la lectura y la impresión. |
| [622](asistente.cs#L622) | Muestra sin cambiar de línea `"ASISTENTE DE PLANTILLAS C# (sin internet, no es IA)\nEjecuta este asistente DESDE la carpeta asistente_o…`. |
| [623](asistente.cs#L623) | Repite el bloque mientras `true` se cumple. |
| [625](asistente.cs#L625) | Guarda `entero("\n1 Escribir enunciado, 2 Elegir plantilla, 0 Salir: ", 0, 2)` en `modo`. |
| [626](asistente.cs#L626) | Toma esta rama si `modo == 0` se cumple. |
| [628](asistente.cs#L628) | Termina aquí la función y devuelve `0`. |
| [630](asistente.cs#L630) | Guarda `new()` en `t`. |
| [631](asistente.cs#L631) | Guarda `new()` en `c`. |
| [632](asistente.cs#L632) | Toma esta rama si `modo == 1` se cumple. |
| [634](asistente.cs#L634) | Guarda `new List<string>(palabras(leer("Enunciado breve: ")))` en `t`. |
| [635](asistente.cs#L635) | Guarda `escoger(proponer(t))` en `c.id`. |
| [637](asistente.cs#L637) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [639](asistente.cs#L639) | Ejecuta `menu()` con los valores disponibles en este punto. |
| [640](asistente.cs#L640) | Guarda `entero("Plantilla 1-15 (0 cancela): ", 0, 15)` en `c.id`. |
| [642](asistente.cs#L642) | Toma esta rama si `c.id == 0` se cumple. |
| [644](asistente.cs#L644) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [646](asistente.cs#L646) | Guarda `restricciones(t, c.id)` en `alertas`. |
| [647](asistente.cs#L647) | Toma esta rama si `!(alertas.Length == 0)` se cumple. |
| [649](asistente.cs#L649) | Muestra sin cambiar de línea `$"Restricciones NO representadas:\n{alertas}"`. |
| [650](asistente.cs#L650) | Toma esta rama si `!(siNo("¿Aceptas ajustar el enunciado a la plantilla SIN esas restricciones?"))` se cumple. |
| [652](asistente.cs#L652) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [655](asistente.cs#L655) | Imprime `$"Propuesta: {NOMBRES[c.id]}"`. |
| [656](asistente.cs#L656) | Toma esta rama si `!(siNo("¿Confirmas usar esta plantilla?"))` se cumple. |
| [658](asistente.cs#L658) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [660](asistente.cs#L660) | Ejecuta `parametros(c, t)` con los valores disponibles en este punto. |
| [661](asistente.cs#L661) | Guarda `conflictos(t, c)` en `diferencias`. |
| [662](asistente.cs#L662) | Toma esta rama si `!(diferencias.Length == 0)` se cumple. |
| [664](asistente.cs#L664) | Muestra sin cambiar de línea `$"Decisiones distintas del enunciado:\n{diferencias}"`. |
| [665](asistente.cs#L665) | Toma esta rama si `!(siNo("¿Aceptas esas diferencias expresamente?"))` se cumple. |
| [667](asistente.cs#L667) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [670](asistente.cs#L670) | Muestra sin cambiar de línea `$"\nRESUMEN PARA REVISAR:\n{resumen(c)}"`. |
| [671](asistente.cs#L671) | Toma esta rama si `!(siNo("¿Coincide con lo que necesitas y deseas guardar el .cs?"))` se cumple. |
| [673](asistente.cs#L673) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [675](asistente.cs#L675) | Guarda `guardar(c, generar(c))` en `ruta`. |
| [676](asistente.cs#L676) | Imprime `$"Archivo creado: {ruta}"`. |
| [678](asistente.cs#L678) | Termina aquí la función y devuelve `0`. |

<a id="asistente-l681"></a>

| Línea | Qué hace |
|---:|---|
| [681](asistente.cs#L681) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [683](asistente.cs#L683) | Intenta la operación que puede fallar. |
| [684](asistente.cs#L684) | Define qué ocurre en la ruta `catch (Exception error) when (error is IOException or UnauthorizedAccessException)`. |
| [686](asistente.cs#L686) | Imprime `"Fin del asistente: " + error.Message`. |
| [687](asistente.cs#L687) | Termina aquí la función y devuelve `1`. |
