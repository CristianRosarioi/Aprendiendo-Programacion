// Genera programas a partir de quince plantillas. Lee parámetros, confirma el resumen y elige un nombre que todavía no existe.
using System.Linq;
using System.Text.RegularExpressions;
using System;
using System.Collections.Generic;
using System.IO;

class Programa
{
    class Opcion
    {
        public int id = 0;
        public string motivo = "";
        public Opcion Copiar() => (Opcion)MemberwiseClone();
    }

    class Configuracion
    {
        public int id = 0;
        public int divisor = 7;
        public int inicio = 1;
        public int final = 20;
        public int umbral = 70;
        public int tabla = 5;
        public char accion = 'p';
        public char ciclo = 'w';
        public bool fijos = false;
        public bool incluirInicio = true;
        public bool incluirFinal = true;
        public bool validar = true;
        public bool pares = true;
        public bool aprobadas = false;
        public bool espacios = true;
        public bool distinguir = true;
        public bool charFijo = false;
        public char buscado = 'a';
        public bool[] categorias = { true, true, true, true, true };
        public char vocal = 't';
        public string textoDemo = "Sol";
    }

    static string[] NOMBRES = new[] { "", "Operaciones con dos numeros", "Comparar numeros", "Validar intervalo", "Tabla de multiplicar", "Multiplos: suma/cantidad/promedio", "Pares o impares: suma/cantidad/promedio", "Clasificar numeros", "Promedio de notas", "Primos en intervalo", "Potencia sin pow", "Clasificar caracteres", "Contar vocales", "Contar un caracter", "Operaciones de string", "Edad, sexo y vocal" };
    static string[] ARCHIVOS = new[] { "", "operaciones", "comparar", "intervalo", "tabla", "multiplos", "paridad", "clasificar_numeros", "notas", "primos", "potencia", "clasificar_caracteres", "vocales", "buscar_caracter", "cadenas", "edad_sexo_vocal" };

    static string leer(string pregunta)
    {
        Console.Write(pregunta);

        return Console.ReadLine() ?? throw new EndOfStreamException();
    }

    static int entero(string pregunta, int minimo, int maximo) =>
        enteroSugerido(pregunta, null, minimo, maximo);

    static int enteroSugerido(string pregunta, int? sugerido, int minimo, int maximo)
    {
        while (true)
        {
            string linea = leer(pregunta).Trim();

            if (linea.Length == 0 && sugerido >= minimo && sugerido <= maximo)
                return sugerido.Value;

            if (int.TryParse(linea, out int valor) && valor >= minimo && valor <= maximo)
                return valor;

            Console.WriteLine($"Numero invalido; rango: {minimo}..{maximo}.");
        }
    }

    static bool siNo(string pregunta)
    {
        while (true)
        {
            string respuesta = leer(pregunta + " (s/n): ");

            if ((respuesta == "s") || (respuesta == "S"))
            {
                return true;
            }

            if ((respuesta == "n") || (respuesta == "N"))
            {
                return false;
            }

            Console.Write("Escriba s o n.\n");
        }
    }

    static string normalizar(string texto)
    {
        string resultado = texto.ToLowerInvariant();
        const string origen = "áéíóúüñ", destino = "aeiouun";

        for (int i = 0; i < origen.Length; i++)
            resultado = resultado.Replace(origen[i], destino[i]);

        return resultado;
    }

    static List<string> palabras(string texto) =>
        Regex.Matches(normalizar(texto), "[a-z0-9]+").Select(m => m.Value).ToList();

    static bool tiene(List<string> tokens, string[] variantes) => variantes.Any(tokens.Contains);

    static void agregar(List<Opcion> opciones, int id, string motivo)
    {
        if (!opciones.Any(x => x.id == id))
            opciones.Add(new Opcion { id = id, motivo = motivo });
    }

    static List<Opcion> proponer(List<string> t)
    {
        List<Opcion> r = new();
        bool prom = tiene(t, new[] { "promedio", "promediar", "media" });
        bool sumaAcumulada = tiene(t, new[] { "suma", "sumar", "sumatoria" });
        bool cont = tiene(t, new[] { "contar", "cuenta", "cantidad", "conteo" });

        if (tiene(t, new[] { "multiplo", "multiplos", "divisibles" }))
        {
            agregar(r, 5, "se mencionan multiplos o divisibilidad");
        }

        if (tiene(t, new[] { "par", "pares", "impar", "impares" }))
        {
            agregar(r, 6, "se mencionan pares o impares");
        }

        if (tiene(t, new[] { "nota", "notas", "calificacion", "calificaciones", "aprobadas" }))
        {
            agregar(r, 8, "se mencionan notas o aprobacion");
        }

        if (tiene(t, new[] { "primo", "primos" }))
        {
            agregar(r, 9, "se mencionan numeros primos");
        }

        if (tiene(t, new[] { "potencia", "potencias", "exponente", "elevar" }))
        {
            agregar(r, 10, "se menciona potencia o exponente");
        }

        if (tiene(t, new[] { "vocal", "vocales" }))
        {
            if (tiene(t, new[] { "edad", "sexo", "mujer", "hombre" }))
            {
                agregar(r, 15, "vocal elegida segun edad y sexo");
            }
            else
            {
                agregar(r, 12, "se mencionan vocales");
            }
        }

        if (tiene(t, new[] { "mayuscula", "mayusculas", "minuscula", "minusculas", "digito", "digitos", "puntuacion", "alfanumerico", "alfanumericos" }))
        {
            agregar(r, 11, "se piden categorias de caracteres");
        }

        if ((tiene(t, new[] { "clasificar", "clasificacion" })) && (tiene(t, new[] { "caracter", "caracteres", "texto" })))
        {
            agregar(r, 11, "se pide clasificar caracteres de un texto");
        }

        if ((tiene(t, new[] { "caracter", "caracteres", "letra", "letras", "apariciones" })) && (!(tiene(t, new[] { "mayuscula", "mayusculas", "minuscula", "minusculas", "digito", "digitos", "puntuacion", "alfanumerico", "alfanumericos", "vocal", "vocales" }))))
        {
            agregar(r, 13, "se busca contar apariciones de un caracter");
        }

        if (tiene(t, new[] { "insertar", "borrar", "subcadena", "cadenas", "string", "erase", "insert" }))
        {
            agregar(r, 14, "se mencionan operaciones sobre string");
        }

        if (tiene(t, new[] { "tabla" }))
        {
            agregar(r, 4, "se menciona una tabla");
        }

        if ((tiene(t, new[] { "comparar", "mayor", "menor", "igual" })) && (r.Count == 0))
        {
            agregar(r, 2, "se mencionan comparaciones");
        }

        if ((tiene(t, new[] { "operaciones", "aritmeticas", "resta", "division" })) && (r.Count == 0))
        {
            agregar(r, 1, "se mencionan operaciones basicas");
        }

        if (tiene(t, new[] { "positivo", "positivos", "negativo", "negativos", "ceros" }))
        {
            agregar(r, 7, "se pide clasificar numeros por su signo");
        }

        if ((tiene(t, new[] { "validar", "validacion", "intervalo" })) && (r.Count == 0))
        {
            agregar(r, 3, "se menciona validacion de intervalo");
        }

        if ((r.Count == 0) && (((prom) || (sumaAcumulada)) || (cont)))
        {
            if (prom)
            {
                agregar(r, 5, "promedio de multiplos (filtro sin especificar)");
                agregar(r, 6, "promedio de pares/impares (filtro sin especificar)");
                agregar(r, 8, "promedio de notas (datos sin especificar)");
            }
            else
            {
                agregar(r, 5, "suma o conteo en intervalo (filtro sin especificar)");
                agregar(r, 6, "suma o conteo de pares/impares (filtro sin especificar)");
                agregar(r, 7, "conteo de signos en lista (datos sin especificar)");
            }
        }

        return r;
    }

    static int divisorEnTexto(List<string> tokens)
    {
        for (int i = 0; i + 2 < tokens.Count; i++)
            if ((tokens[i] == "multiplo" || tokens[i] == "multiplos" || tokens[i] == "divisibles")
                && tokens[i + 1] == "de" && int.TryParse(tokens[i + 2], out int valor) && valor >= 1 && valor <= 10000)
                return valor;

        return 0;
    }

    static string restricciones(List<string> t, int id)
    {
        List<string> avisos = new();

        if (tiene(t, new[] { "ordenar", "ordenamiento", "archivo", "archivos", "vector", "vectores", "recursion", "recursivo", "mediana", "porcentaje", "matriz", "matrices", "factorial" }))
        {
            avisos.Add("Hay requisitos fuera de estas plantillas (ordenar, archivos, vectores, matrices, mediana, porcentaje o factorial).");
        }

        if ((((tiene(t, new[] { "while" })) && (id != 3)) && (id != 5)) && (id != 6))
        {
            avisos.Add("Se menciona WHILE, pero esta plantilla no ofrece ese ciclo como parametro.");
        }

        if ((tiene(t, new[] { "for" })) && ((id == 3) || (id == 10)))
        {
            avisos.Add("Se menciona FOR, pero esta plantilla usa WHILE.");
        }

        if ((tiene(t, new[] { "sin" })) && (tiene(t, new[] { "while", "for", "ciclos", "if" })))
        {
            avisos.Add("Las prohibiciones de ciclos o condiciones no se interpretan automaticamente.");
        }

        if ((id == 5) && (tiene(t, new[] { "par", "pares", "impar", "impares" })))
        {
            avisos.Add("Esta plantilla selecciona multiplos; no combina un filtro adicional par/impar.");
        }

        if ((id == 6) && (tiene(t, new[] { "multiplo", "multiplos" })))
        {
            avisos.Add("Esta plantilla filtra paridad; no combina un divisor adicional.");
        }

        if ((id == 8) && (tiene(t, new[] { "multiplo", "multiplos", "par", "pares" })))
        {
            avisos.Add("El promedio de notas no aplica filtros de multiplos ni paridad.");
        }

        if ((((tiene(t, new[] { "promedio", "promediar", "media" })) && (id != 5)) && (id != 6)) && (id != 8))
        {
            avisos.Add("Esta plantilla no calcula un promedio.");
        }

        if ((tiene(t, new[] { "primo", "primos" })) && (id != 9))
        {
            avisos.Add("Esta plantilla no filtra numeros primos.");
        }

        if (((tiene(t, new[] { "vocal", "vocales" })) && (id != 12)) && (id != 15))
        {
            avisos.Add("Esta plantilla no cuenta vocales como tales.");
        }

        if (((tiene(t, new[] { "multiplo", "multiplos", "divisibles" })) && (id != 5)) && (id != 6))
        {
            avisos.Add("Esta plantilla no filtra multiplos de un divisor.");
        }

        if (((((tiene(t, new[] { "suma", "sumar", "sumatoria" })) && (id != 1)) && (id != 5)) && (id != 6)) && (id != 7))
        {
            avisos.Add("Esta plantilla no muestra una suma de los datos.");
        }

        if ((((((((tiene(t, new[] { "contar", "cuenta", "cantidad", "conteo" })) && (id != 5)) && (id != 6)) && (id != 7)) && (id != 11)) && (id != 12)) && (id != 13)) && (id != 15))
        {
            avisos.Add("Esta plantilla no muestra una cantidad de elementos.");
        }

        string salida = "";

        foreach (var aviso in avisos)
        {
            salida += "- " + aviso + "\n";
        }

        return salida;
    }

    static string conflictos(List<string> t, Configuracion c)
    {
        string avisos = "";

        if (((c.id == 5) || (c.id == 6)) && (!(t.Count == 0)))
        {
            if ((tiene(t, new[] { "promedio", "promediar", "media" })) && (c.accion != 'p'))
            {
                avisos += "- El enunciado pide promedio; elegiste otra operacion.\n";
            }

            if ((tiene(t, new[] { "suma", "sumar", "sumatoria" })) && (c.accion != 's'))
            {
                avisos += "- El enunciado pide suma; elegiste otra operacion.\n";
            }

            if ((tiene(t, new[] { "contar", "cuenta", "cantidad", "conteo" })) && (c.accion != 'c'))
            {
                avisos += "- El enunciado pide conteo; elegiste otra operacion.\n";
            }

            if (((c.id == 5) && (divisorEnTexto(t) != 0)) && (c.divisor != divisorEnTexto(t)))
            {
                avisos += "- El divisor elegido difiere del numero que aparece tras 'multiplos de'.\n";
            }

            if ((tiene(t, new[] { "while" })) && (c.ciclo != 'w'))
            {
                avisos += "- El enunciado menciona while; elegiste for.\n";
            }

            if ((tiene(t, new[] { "for" })) && (c.ciclo != 'f'))
            {
                avisos += "- El enunciado menciona for; elegiste while.\n";
            }

            if (((c.id == 6) && (tiene(t, new[] { "impar", "impares" }))) && (c.pares))
            {
                avisos += "- El enunciado dice impares; elegiste pares.\n";
            }

            if (((c.id == 6) && (tiene(t, new[] { "par", "pares" }))) && (!(c.pares)))
            {
                avisos += "- El enunciado dice pares; elegiste impares.\n";
            }
        }

        return avisos;
    }

    static void menu()
    {
        Console.Write("\nPlantillas disponibles:\n");

        for (int i = 1; i <= 15; i++)
        {
            Console.WriteLine($"{i}. {NOMBRES[i]}");
        }
    }

    static int escoger(List<Opcion> candidatos)
    {
        if (candidatos.Count == 0)
        {
            Console.Write("No reconozco ese enunciado con reglas simples. Elija manualmente.\n");
            menu();

            return entero("Plantilla 1-15 (0 cancela): ", 0, 15);
        }

        Console.Write("Propuestas (no son una interpretacion general del enunciado):\n");

        for (int i = 0; i < candidatos.Count; i++)
        {
            Console.WriteLine($"{i + 1}. [{candidatos[i].id}] {NOMBRES[candidatos[i].id]}: {candidatos[i].motivo}");
        }

        if (candidatos.Count > 1)
        {
            Console.Write("Hay varias interpretaciones; escoja expresamente.\n");
        }

        int opcion = entero("Propuesta 1..N (0 abre el menu): ", 0, (int)(candidatos.Count));

        if (opcion == 0)
        {
            menu();

            return entero("Plantilla 1-15 (0 cancela): ", 0, 15);
        }

        return candidatos[opcion - 1].id;
    }

    static string accionNombre(char accion)
    {
        if (accion == 's')
        {
            return "suma";
        }

        if (accion == 'c')
        {
            return "cantidad";
        }

        return "promedio";
    }

    static void preguntarIntervalo(Configuracion c, bool permitirCiclo)
    {
        c.fijos = siNo("¿Extremos fijos en el codigo en vez de leidos al ejecutar?");

        if (c.fijos)
        {
            c.inicio = entero("Inicio fijo (-10000..10000): ", -10000, 10000);
            c.final = entero("Final fijo (-10000..10000): ", -10000, 10000);
        }

        c.incluirInicio = siNo("¿Incluir el extremo inicial?");
        c.incluirFinal = siNo("¿Incluir el extremo final?");
        c.validar = siNo("¿Exigir inicio < final?");

        if ((c.fijos) && (c.validar))
        {
            while (c.inicio >= c.final)
            {
                Console.Write("Los extremos fijos deben cumplir inicio < final.\n");

                c.inicio = entero("Nuevo inicio: ", -10000, 10000);
                c.final = entero("Nuevo final: ", -10000, 10000);
            }
        }

        if (permitirCiclo)
        {
            c.ciclo = (entero("Ciclo: 1 while, 2 for: ", 1, 2) == 1 ? 'w' : 'f');
        }
    }

    static void parametros(Configuracion c, List<string> t)
    {
        if (c.id == 1 || c.id == 2 || c.id == 3 || c.id == 10 || c.id == 15)
        {
            Console.Write("Los numeros, el nombre u otros datos se leeran AL EJECUTAR el .cs.\n");
        }
        else if (c.id == 4)
        {
            c.fijos = siNo("¿Numero de la tabla fijo en el codigo?");

            if (c.fijos)
            {
                c.tabla = entero("Numero fijo (-10000..10000): ", -10000, 10000);
            }
        }
        else if (c.id == 5)
        {
            int sugerido = divisorEnTexto(t);

            c.divisor = enteroSugerido("Divisor positivo 1..10000 (Enter acepta sugerido): ", (sugerido == 0 ? 7 : sugerido), 1, 10000);

            Console.Write("Un divisor cero no se admite.\n");

            int a = entero("Resultado: 1 suma, 2 cantidad, 3 promedio: ", 1, 3);

            c.accion = (a == 1 ? 's' : (a == 2 ? 'c' : 'p'));

            preguntarIntervalo(c, true);
        }
        else if (c.id == 6)
        {
            c.pares = entero("Filtro: 1 pares, 2 impares: ", 1, 2) == 1;

            int a = entero("Resultado: 1 suma, 2 cantidad, 3 promedio: ", 1, 3);

            c.accion = (a == 1 ? 's' : (a == 2 ? 'c' : 'p'));

            preguntarIntervalo(c, true);
        }
        else if (c.id == 7)
        {
            Console.Write("Se leera una cantidad positiva y luego esa cantidad de enteros.\n");
        }
        else if (c.id == 8)
        {
            c.aprobadas = siNo("¿Promedio SOLO de notas aprobadas?");

            if (c.aprobadas)
            {
                c.umbral = entero("Nota minima aprobatoria (0..100): ", 0, 100);
            }
        }
        else if (c.id == 9)
        {
            preguntarIntervalo(c, false);
        }
        else if (c.id == 11)
        {
            c.espacios = siNo("¿Texto con espacios (línea completa)?");

            Console.Write("Categorias 1 mayusculas, 2 minusculas, 3 digitos, 4 puntuacion, 5 alfanumericos.\n");

            for (int i = 0; i < 5; i++)
            {
                c.categorias[i] = siNo("¿Contar categoria " + i + 1.ToString() + "?");
            }

            if (((((!(c.categorias[0])) && (!(c.categorias[1]))) && (!(c.categorias[2]))) && (!(c.categorias[3]))) && (!(c.categorias[4])))
            {
                Console.Write("Seleccione al menos una categoria; se activan las cinco para revisar.\n");

                for (int j = 0; j < 5; j++)
                {
                    c.categorias[j] = true;
                }
            }
        }
        else if (c.id == 12)
        {
            c.espacios = siNo("¿Texto con espacios (línea completa)?");

            int a = entero("Vocales: 1 todas, 2 una concreta: ", 1, 2);

            if (a == 2)
            {
                while (true)
                {
                    string s = normalizar(leer("¿Cual vocal (a/e/i/o/u)? "));

                    if ((s.Length == 1) && ("aeiou".IndexOf(s[0]) != -1))
                    {
                        c.vocal = s[0];

                        break;
                    }

                    Console.Write("Elija una vocal simple.\n");
                }
            }
        }
        else if (c.id == 13)
        {
            c.espacios = siNo("¿Texto con espacios (línea completa)?");
            c.distinguir = siNo("¿Distinguir mayusculas de minusculas?");
            c.charFijo = siNo("¿Caracter a buscar fijo en el codigo?");

            if (c.charFijo)
            {
                while (true)
                {
                    string s = leer("Caracter ASCII fijo (un byte, puede ser espacio): ");

                    if (((((s.Length == 1) && (s[0] < 128)) && (s[0] >= ' ')) && (s[0] != '\\')) && (s[0] != '\''))
                    {
                        c.buscado = s[0];

                        break;
                    }

                    Console.Write("Escriba un unico caracter ASCII imprimible (sin barra o comilla).\n");
                }
            }
            else
            {
                Console.Write("El caracter se leera por teclado AL EJECUTAR (no puede ser espacio).\n");
            }
        }
        else if (c.id == 14)
        {
            while (true)
            {
                c.textoDemo = leer("Texto inicial ASCII para la demostracion (1..40 caracteres): ");

                bool valido = !(c.textoDemo.Length == 0) && c.textoDemo.Length <= 40;

                foreach (var b in c.textoDemo)
                {
                    if ((b < 32) || (b > 126))
                    {
                        valido = false;
                    }
                }

                if (valido)
                {
                    break;
                }

                Console.Write("Solo ASCII imprimible, entre 1 y 40 caracteres.\n");
            }
        }
    }

    static string resumen(Configuracion c)
    {
        var o = new StringWriter();

        o.Write($"Plantilla {c.id}: {NOMBRES[c.id]}\n");

        if (((c.id == 5) || (c.id == 6)) || (c.id == 9))
        {
            if (c.id == 5)
            {
                o.Write($"Divisor: {c.divisor}; ");
            }

            if (c.id == 6)
            {
                o.Write($"Filtro: {(((c.pares ? "pares" : "impares")))}; ");
            }

            if (c.id != 9)
            {
                o.Write($"Operacion: {accionNombre(c.accion)}; ");
            }

            o.Write($"Extremos: {(((c.fijos ? c.inicio.ToString() + " y " + c.final.ToString() : "leidos al ejecutar")))}; incluir inicio/final: {(((c.incluirInicio ? "si" : "no")))}/{(((c.incluirFinal ? "si" : "no")))}; exigir inicio < final: {(((c.validar ? "si" : "no")))}; ciclo: {(((c.id == 9 ? "for" : (c.ciclo == 'w' ? "while" : "for"))))}\n");
        }

        if (c.id == 4)
        {
            o.Write($"Numero: {(((c.fijos ? c.tabla.ToString() : "leido al ejecutar")))}\n");
        }

        if (c.id == 8)
        {
            o.Write($"Filtro de aprobadas: {(((c.aprobadas ? "si; umbral " + c.umbral.ToString() : "no")))}\n");
        }

        if ((c.id >= 11) && (c.id <= 13))
        {
            o.Write($"Texto con espacios: {(((c.espacios ? "si" : "no")))}\n");
        }

        if (c.id == 11)
        {
            o.Write("Categorias: ");

            for (int i = 0; i < 5; i++)
            {
                if (c.categorias[i])
                {
                    o.Write($"{i + 1} ");
                }
            }

            o.Write("(alfanumericos incluyen letras y digitos, aunque coincidan)\n");
        }

        if (c.id == 12)
        {
            o.Write($"Vocales: {(((c.vocal == 't' ? "todas" : new string(c.vocal, 1))))}; sin distinguir mayusculas\n");
        }

        if (c.id == 13)
        {
            o.Write($"Caracter: {(((c.charFijo ? "fijo '" + c.buscado + "'" : "leido al ejecutar")))}; distinguir mayusculas: {(((c.distinguir ? "si" : "no")))}\n");
        }

        if (c.id == 14)
        {
            o.Write($"Texto de demostracion: {c.textoDemo}\n");
        }

        if (c.id == 15)
        {
            o.Write("Nombre completo (con espacios), edad y sexo F/M se leeran al ejecutar.\n");
        }

        o.Write("Los demas datos indicados en el .cs se pediran cuando ejecutes ese programa.\n");

        return o.ToString();
    }

    static string generar(Configuracion c, [System.Runtime.CompilerServices.CallerFilePath] string fuente = "")
    {
        string nombre = c.id.ToString() + ((c.id == 5 || c.id == 6) && c.ciclo == 'w' ? "w" : "");
        string ruta = Path.Combine(Path.GetDirectoryName(fuente)!, "plantillas", nombre + ".txt");

        string codigo = File.ReadAllText(ruta);

        var valores = new Dictionary<string, string>
        {
            ["FIJOS"] = c.fijos ? "true" : "false",
            ["TABLA"] = c.tabla.ToString(),
            ["INICIO"] = c.inicio.ToString(),
            ["FINAL"] = c.final.ToString(),
            ["VALIDAR"] = c.validar ? "true" : "false",
            ["INCLUIRINICIO"] = c.incluirInicio ? "true" : "false",
            ["INCLUIRFINAL"] = c.incluirFinal ? "true" : "false",
            ["DIVISOR"] = c.divisor.ToString(),
            ["PARES"] = c.pares ? "true" : "false",
            ["ACCION"] = "(char)" + (int)c.accion,
            ["UMBRAL"] = c.umbral.ToString(),
            ["APROBADAS"] = c.aprobadas ? "true" : "false",
            ["ESPACIOS"] = c.espacios ? "true" : "false",
            ["VOCAL"] = "(char)" + (int)c.vocal,
            ["CHARFIJO"] = c.charFijo ? "true" : "false",
            ["BUSCADO"] = "(char)" + (int)c.buscado,
            ["DISTINGUIR"] = c.distinguir ? "true" : "false",
            ["TEXTO"] = "\"" + c.textoDemo.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"",
        };

        for (int i = 0; i < c.categorias.Length; i++)
            valores["CAT" + i] = c.categorias[i] ? "true" : "false";

        codigo = Regex.Replace(codigo, "@([A-Z0-9]+)@", m => valores[m.Groups[1].Value]);

        return "// " + NOMBRES[c.id] + "\n" + codigo;
    }

    static string guardar(Configuracion c, string contenido)
    {
        Directory.CreateDirectory("generados");

        for (int numero = 1; numero <= 9999; numero++)
        {
            string nombre = Path.Combine("generados", $"plantilla_{c.id:D2}_{ARCHIVOS[c.id]}_{numero:D4}.cs");
            FileStream archivo;

            try
            {
                archivo = new FileStream(nombre, FileMode.CreateNew, FileAccess.Write);
            }
            catch (IOException) when (File.Exists(nombre))
            {
                continue;
            }

            try
            {
                using var salida = new StreamWriter(archivo);

                salida.Write(contenido);
            }
            catch (IOException)
            {
                File.Delete(nombre);
                throw;
            }

            return nombre;
        }

        throw new IOException("No quedan nombres disponibles.");
    }

    static int Ejecutar()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Console.Write("ASISTENTE DE PLANTILLAS C# (sin internet, no es IA)\nEjecuta este asistente DESDE la carpeta asistente_offline.\n");

        while (true)
        {
            int modo = entero("\n1 Escribir enunciado, 2 Elegir plantilla, 0 Salir: ", 0, 2);

            if (modo == 0)
            {
                return 0;
            }

            List<string> t = new();
            Configuracion c = new();

            if (modo == 1)
            {
                t = new List<string>(palabras(leer("Enunciado breve: ")));
                c.id = escoger(proponer(t));
            }
            else
            {
                menu();

                c.id = entero("Plantilla 1-15 (0 cancela): ", 0, 15);
            }

            if (c.id == 0)
            {
                continue;
            }

            string alertas = restricciones(t, c.id);

            if (!(alertas.Length == 0))
            {
                Console.Write($"Restricciones NO representadas:\n{alertas}");

                if (!(siNo("¿Aceptas ajustar el enunciado a la plantilla SIN esas restricciones?")))
                {
                    continue;
                }
            }

            Console.WriteLine($"Propuesta: {NOMBRES[c.id]}");

            if (!(siNo("¿Confirmas usar esta plantilla?")))
            {
                continue;
            }

            parametros(c, t);

            string diferencias = conflictos(t, c);

            if (!(diferencias.Length == 0))
            {
                Console.Write($"Decisiones distintas del enunciado:\n{diferencias}");

                if (!(siNo("¿Aceptas esas diferencias expresamente?")))
                {
                    continue;
                }
            }

            Console.Write($"\nRESUMEN PARA REVISAR:\n{resumen(c)}");

            if (!(siNo("¿Coincide con lo que necesitas y deseas guardar el .cs?")))
            {
                continue;
            }

            string ruta = guardar(c, generar(c));

            Console.WriteLine($"Archivo creado: {ruta}");
        }

        return 0;
    }

    static int Main()
    {
        try
        {
            return Ejecutar();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine("Fin del asistente: " + error.Message);

            return 1;
        }
    }
}
