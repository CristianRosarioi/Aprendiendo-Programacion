# Genera programas a partir de quince plantillas. Lee parámetros, confirma el resumen y elige un nombre que todavía no existe.
import io
import re
from pathlib import Path
from dataclasses import dataclass, field


@dataclass
class Opcion:
    id: int = 0
    motivo: str = ""


@dataclass
class Configuracion:
    id: int = 0
    divisor: int = 7
    inicio: int = 1
    final: int = 20
    umbral: int = 70
    tabla: int = 5
    accion: str = 'p'
    ciclo: str = 'w'
    fijos: bool = False
    incluirInicio: bool = True
    incluirFinal: bool = True
    validar: bool = True
    pares: bool = True
    aprobadas: bool = False
    espacios: bool = True
    distinguir: bool = True
    charFijo: bool = False
    buscado: str = 'a'

    categorias: list = field(default_factory=lambda: [True] * 5)

    vocal: str = 't'
    textoDemo: str = "Sol"


NOMBRES = ["", "Operaciones con dos numeros", "Comparar numeros", "Validar intervalo", "Tabla de multiplicar", "Multiplos: suma/cantidad/promedio", "Pares o impares: suma/cantidad/promedio",
           "Clasificar numeros", "Promedio de notas", "Primos en intervalo", "Potencia sin pow", "Clasificar caracteres", "Contar vocales", "Contar un caracter", "Operaciones de string", "Edad, sexo y vocal"]
ARCHIVOS = ["", "operaciones", "comparar", "intervalo", "tabla", "multiplos", "paridad", "clasificar_numeros",
            "notas", "primos", "potencia", "clasificar_caracteres", "vocales", "buscar_caracter", "cadenas", "edad_sexo_vocal"]


def leer(pregunta):
    return input(pregunta)


def entero(pregunta, minimo, maximo):
    return enteroSugerido(pregunta, None, minimo, maximo)


def enteroSugerido(pregunta, sugerido, minimo, maximo):
    while True:
        linea = leer(pregunta).strip()

        if not linea and sugerido is not None and minimo <= sugerido <= maximo:
            return sugerido

        if re.fullmatch(r"[+-]?[0-9]+", linea):
            valor = int(linea)

            if minimo <= valor <= maximo:
                return valor

        print(f"Numero invalido; rango: {minimo}..{maximo}.")


def siNo(pregunta):
    while True:
        respuesta = leer(pregunta + " (s/n): ")

        if (respuesta == "s") or (respuesta == "S"):
            return True

        if (respuesta == "n") or (respuesta == "N"):
            return False

        print("Escriba s o n.\n", end="", flush=True)


def normalizar(texto):
    return texto.lower().translate(str.maketrans("áéíóúüñ", "aeiouun"))


def palabras(texto):
    return re.findall("[a-z0-9]+", normalizar(texto))


def tiene(tokens, variantes):
    return any(v in tokens for v in variantes)


def agregar(opciones, id, motivo):
    if not any(x.id == id for x in opciones):
        opciones.append(Opcion(id, motivo))


def proponer(t):
    r = []

    prom = tiene(t, ["promedio", "promediar", "media"])
    sumaAcumulada = tiene(t, ["suma", "sumar", "sumatoria"])
    cont = tiene(t, ["contar", "cuenta", "cantidad", "conteo"])

    if tiene(t, ["multiplo", "multiplos", "divisibles"]):
        agregar(r, 5, "se mencionan multiplos o divisibilidad")

    if tiene(t, ["par", "pares", "impar", "impares"]):
        agregar(r, 6, "se mencionan pares o impares")

    if tiene(t, ["nota", "notas", "calificacion", "calificaciones", "aprobadas"]):
        agregar(r, 8, "se mencionan notas o aprobacion")

    if tiene(t, ["primo", "primos"]):
        agregar(r, 9, "se mencionan numeros primos")

    if tiene(t, ["potencia", "potencias", "exponente", "elevar"]):
        agregar(r, 10, "se menciona potencia o exponente")

    if tiene(t, ["vocal", "vocales"]):
        if tiene(t, ["edad", "sexo", "mujer", "hombre"]):
            agregar(r, 15, "vocal elegida segun edad y sexo")
        else:
            agregar(r, 12, "se mencionan vocales")

    if tiene(t, ["mayuscula", "mayusculas", "minuscula", "minusculas", "digito", "digitos", "puntuacion", "alfanumerico", "alfanumericos"]):
        agregar(r, 11, "se piden categorias de caracteres")

    if (tiene(t, ["clasificar", "clasificacion"])) and (tiene(t, ["caracter", "caracteres", "texto"])):
        agregar(r, 11, "se pide clasificar caracteres de un texto")

    if (tiene(t, ["caracter", "caracteres", "letra", "letras", "apariciones"])) and (not (tiene(t, ["mayuscula", "mayusculas", "minuscula", "minusculas", "digito", "digitos", "puntuacion", "alfanumerico", "alfanumericos", "vocal", "vocales"]))):
        agregar(r, 13, "se busca contar apariciones de un caracter")

    if tiene(t, ["insertar", "borrar", "subcadena", "cadenas", "string", "erase", "insert"]):
        agregar(r, 14, "se mencionan operaciones sobre string")

    if tiene(t, ["tabla"]):
        agregar(r, 4, "se menciona una tabla")

    if (tiene(t, ["comparar", "mayor", "menor", "igual"])) and (len(r) == 0):
        agregar(r, 2, "se mencionan comparaciones")

    if (tiene(t, ["operaciones", "aritmeticas", "resta", "division"])) and (len(r) == 0):
        agregar(r, 1, "se mencionan operaciones basicas")

    if tiene(t, ["positivo", "positivos", "negativo", "negativos", "ceros"]):
        agregar(r, 7, "se pide clasificar numeros por su signo")

    if (tiene(t, ["validar", "validacion", "intervalo"])) and (len(r) == 0):
        agregar(r, 3, "se menciona validacion de intervalo")

    if (len(r) == 0) and (((prom) or (sumaAcumulada)) or (cont)):
        if prom:
            agregar(r, 5, "promedio de multiplos (filtro sin especificar)")
            agregar(r, 6, "promedio de pares/impares (filtro sin especificar)")
            agregar(r, 8, "promedio de notas (datos sin especificar)")
        else:
            agregar(r, 5, "suma o conteo en intervalo (filtro sin especificar)")
            agregar(r, 6, "suma o conteo de pares/impares (filtro sin especificar)")
            agregar(r, 7, "conteo de signos en lista (datos sin especificar)")

    return r


def divisorEnTexto(tokens):
    for i in range(len(tokens) - 2):
        if tokens[i] in ("multiplo", "multiplos", "divisibles") and tokens[i + 1] == "de":
            valor = tokens[i + 2]

            if valor.isdigit() and 1 <= int(valor) <= 10000:
                return int(valor)

    return 0


def restricciones(t, id):
    avisos = []

    if tiene(t, ["ordenar", "ordenamiento", "archivo", "archivos", "vector", "vectores", "recursion", "recursivo", "mediana", "porcentaje", "matriz", "matrices", "factorial"]):
        avisos.append(
            "Hay requisitos fuera de estas plantillas (ordenar, archivos, vectores, matrices, mediana, porcentaje o factorial).")

    if (((tiene(t, ["while"])) and (id != 3)) and (id != 5)) and (id != 6):
        avisos.append(
            "Se menciona WHILE, pero esta plantilla no ofrece ese ciclo como parametro.")

    if (tiene(t, ["for"])) and ((id == 3) or (id == 10)):
        avisos.append("Se menciona FOR, pero esta plantilla usa WHILE.")

    if (tiene(t, ["sin"])) and (tiene(t, ["while", "for", "ciclos", "if"])):
        avisos.append(
            "Las prohibiciones de ciclos o condiciones no se interpretan automaticamente.")

    if (id == 5) and (tiene(t, ["par", "pares", "impar", "impares"])):
        avisos.append(
            "Esta plantilla selecciona multiplos; no combina un filtro adicional par/impar.")

    if (id == 6) and (tiene(t, ["multiplo", "multiplos"])):
        avisos.append(
            "Esta plantilla filtra paridad; no combina un divisor adicional.")

    if (id == 8) and (tiene(t, ["multiplo", "multiplos", "par", "pares"])):
        avisos.append(
            "El promedio de notas no aplica filtros de multiplos ni paridad.")

    if (((tiene(t, ["promedio", "promediar", "media"])) and (id != 5)) and (id != 6)) and (id != 8):
        avisos.append("Esta plantilla no calcula un promedio.")

    if (tiene(t, ["primo", "primos"])) and (id != 9):
        avisos.append("Esta plantilla no filtra numeros primos.")

    if ((tiene(t, ["vocal", "vocales"])) and (id != 12)) and (id != 15):
        avisos.append("Esta plantilla no cuenta vocales como tales.")

    if ((tiene(t, ["multiplo", "multiplos", "divisibles"])) and (id != 5)) and (id != 6):
        avisos.append("Esta plantilla no filtra multiplos de un divisor.")

    if ((((tiene(t, ["suma", "sumar", "sumatoria"])) and (id != 1)) and (id != 5)) and (id != 6)) and (id != 7):
        avisos.append("Esta plantilla no muestra una suma de los datos.")

    if (((((((tiene(t, ["contar", "cuenta", "cantidad", "conteo"])) and (id != 5)) and (id != 6)) and (id != 7)) and (id != 11)) and (id != 12)) and (id != 13)) and (id != 15):
        avisos.append("Esta plantilla no muestra una cantidad de elementos.")

    salida = ""

    for aviso in avisos:
        salida += "- " + aviso + "\n"

    return salida


def conflictos(t, c):
    avisos = ""

    if ((c.id == 5) or (c.id == 6)) and (not (len(t) == 0)):
        if (tiene(t, ["promedio", "promediar", "media"])) and (c.accion != 'p'):
            avisos += "- El enunciado pide promedio; elegiste otra operacion.\n"

        if (tiene(t, ["suma", "sumar", "sumatoria"])) and (c.accion != 's'):
            avisos += "- El enunciado pide suma; elegiste otra operacion.\n"

        if (tiene(t, ["contar", "cuenta", "cantidad", "conteo"])) and (c.accion != 'c'):
            avisos += "- El enunciado pide conteo; elegiste otra operacion.\n"

        if ((c.id == 5) and (divisorEnTexto(t) != 0)) and (c.divisor != divisorEnTexto(t)):
            avisos += "- El divisor elegido difiere del numero que aparece tras 'multiplos de'.\n"

        if (tiene(t, ["while"])) and (c.ciclo != 'w'):
            avisos += "- El enunciado menciona while; elegiste for.\n"

        if (tiene(t, ["for"])) and (c.ciclo != 'f'):
            avisos += "- El enunciado menciona for; elegiste while.\n"

        if ((c.id == 6) and (tiene(t, ["impar", "impares"]))) and (c.pares):
            avisos += "- El enunciado dice impares; elegiste pares.\n"

        if ((c.id == 6) and (tiene(t, ["par", "pares"]))) and (not (c.pares)):
            avisos += "- El enunciado dice pares; elegiste impares.\n"

    return avisos


def menu():
    print("\nPlantillas disponibles:\n", end="", flush=True)

    for i in range(1, 15 + 1):
        print(f"{i}. {NOMBRES[i]}")


def escoger(candidatos):
    if len(candidatos) == 0:
        print("No reconozco ese enunciado con reglas simples. Elija manualmente.\n",
              end="", flush=True)
        menu()

        return entero("Plantilla 1-15 (0 cancela): ", 0, 15)

    print("Propuestas (no son una interpretacion general del enunciado):\n",
          end="", flush=True)

    for i in range(0, len(candidatos)):
        print(
            f"{i + 1}. [{candidatos[i].id}] {NOMBRES[candidatos[i].id]}: {candidatos[i].motivo}")

    if len(candidatos) > 1:
        print("Hay varias interpretaciones; escoja expresamente.\n",
              end="", flush=True)

    opcion = entero("Propuesta 1..N (0 abre el menu): ",
                    0, int(len(candidatos)))

    if opcion == 0:
        menu()

        return entero("Plantilla 1-15 (0 cancela): ", 0, 15)

    return candidatos[opcion - 1].id


def accionNombre(accion):
    if accion == 's':
        return "suma"

    if accion == 'c':
        return "cantidad"

    return "promedio"


def preguntarIntervalo(c, permitirCiclo):
    c.fijos = siNo(
        "¿Extremos fijos en el codigo en vez de leidos al ejecutar?")

    if c.fijos:
        c.inicio = entero("Inicio fijo (-10000..10000): ", -10000, 10000)
        c.final = entero("Final fijo (-10000..10000): ", -10000, 10000)

    c.incluirInicio = siNo("¿Incluir el extremo inicial?")
    c.incluirFinal = siNo("¿Incluir el extremo final?")
    c.validar = siNo("¿Exigir inicio < final?")

    if (c.fijos) and (c.validar):
        while c.inicio >= c.final:
            print("Los extremos fijos deben cumplir inicio < final.\n",
                  end="", flush=True)
            c.inicio = entero("Nuevo inicio: ", -10000, 10000)
            c.final = entero("Nuevo final: ", -10000, 10000)

    if permitirCiclo:
        c.ciclo = ('w' if entero(
            "Ciclo: 1 while, 2 for: ", 1, 2) == 1 else 'f')


def parametros(c, t):
    if c.id == 1 or c.id == 2 or c.id == 3 or c.id == 10 or c.id == 15:
        print("Los numeros, el nombre u otros datos se leeran AL EJECUTAR el .py.\n",
              end="", flush=True)
    elif c.id == 4:
        c.fijos = siNo("¿Numero de la tabla fijo en el codigo?")

        if c.fijos:
            c.tabla = entero("Numero fijo (-10000..10000): ", -10000, 10000)
    elif c.id == 5:
        sugerido = divisorEnTexto(t)
        c.divisor = enteroSugerido(
            "Divisor positivo 1..10000 (Enter acepta sugerido): ", (7 if sugerido == 0 else sugerido), 1, 10000)
        print("Un divisor cero no se admite.\n", end="", flush=True)
        a = entero("Resultado: 1 suma, 2 cantidad, 3 promedio: ", 1, 3)

        c.accion = ('s' if a == 1 else ('c' if a == 2 else 'p'))

        preguntarIntervalo(c, True)
    elif c.id == 6:
        c.pares = entero("Filtro: 1 pares, 2 impares: ", 1, 2) == 1
        a = entero("Resultado: 1 suma, 2 cantidad, 3 promedio: ", 1, 3)

        c.accion = ('s' if a == 1 else ('c' if a == 2 else 'p'))

        preguntarIntervalo(c, True)
    elif c.id == 7:
        print("Se leera una cantidad positiva y luego esa cantidad de enteros.\n",
              end="", flush=True)
    elif c.id == 8:
        c.aprobadas = siNo("¿Promedio SOLO de notas aprobadas?")

        if c.aprobadas:
            c.umbral = entero("Nota minima aprobatoria (0..100): ", 0, 100)
    elif c.id == 9:
        preguntarIntervalo(c, False)
    elif c.id == 11:
        c.espacios = siNo("¿Texto con espacios (línea completa)?")
        print("Categorias 1 mayusculas, 2 minusculas, 3 digitos, 4 puntuacion, 5 alfanumericos.\n", end="", flush=True)

        for i in range(0, 5):
            c.categorias[i] = siNo("¿Contar categoria " + str(i + 1) + "?")

        if ((((not (c.categorias[0])) and (not (c.categorias[1]))) and (not (c.categorias[2]))) and (not (c.categorias[3]))) and (not (c.categorias[4])):
            print("Seleccione al menos una categoria; se activan las cinco para revisar.\n",
                  end="", flush=True)

            for j in range(0, 5):
                c.categorias[j] = True
    elif c.id == 12:
        c.espacios = siNo("¿Texto con espacios (línea completa)?")
        a = entero("Vocales: 1 todas, 2 una concreta: ", 1, 2)

        if a == 2:
            while True:
                s = normalizar(leer("¿Cual vocal (a/e/i/o/u)? "))

                if (len(s) == 1) and ("aeiou".find(s[0]) != -1):
                    c.vocal = s[0]

                    break

                print("Elija una vocal simple.\n", end="", flush=True)
    elif c.id == 13:
        c.espacios = siNo("¿Texto con espacios (línea completa)?")
        c.distinguir = siNo("¿Distinguir mayusculas de minusculas?")
        c.charFijo = siNo("¿Caracter a buscar fijo en el codigo?")

        if c.charFijo:
            while True:
                s = leer("Caracter ASCII fijo (un byte, puede ser espacio): ")

                if ((((len(s) == 1) and (ord(s[0]) < 128)) and (s[0] >= ' ')) and (s[0] != '\\')) and (s[0] != "'"):
                    c.buscado = s[0]

                    break

                print(
                    "Escriba un unico caracter ASCII imprimible (sin barra o comilla).\n", end="", flush=True)
        else:
            print("El caracter se leera por teclado AL EJECUTAR (no puede ser espacio).\n",
                  end="", flush=True)
    elif c.id == 14:
        while True:
            c.textoDemo = leer(
                "Texto inicial ASCII para la demostracion (1..40 caracteres): ")
            valido = not (len(c.textoDemo) == 0) and len(c.textoDemo) <= 40

            for b in c.textoDemo:
                if (ord(b) < 32) or (ord(b) > 126):
                    valido = False

            if valido:
                break

            print("Solo ASCII imprimible, entre 1 y 40 caracteres.\n",
                  end="", flush=True)


def resumen(c):
    o = io.StringIO()
    o.write(f"Plantilla {c.id}: {NOMBRES[c.id]}\n")

    if ((c.id == 5) or (c.id == 6)) or (c.id == 9):
        if c.id == 5:
            o.write(f"Divisor: {c.divisor}; ")

        if c.id == 6:
            o.write(f"Filtro: {(("pares" if c.pares else "impares"))}; ")

        if c.id != 9:
            o.write(f"Operacion: {accionNombre(c.accion)}; ")

        o.write(f"Extremos: {((str(c.inicio) + " y " + str(c.final) if c.fijos else "leidos al ejecutar"))}; incluir inicio/final: {(("si" if c.incluirInicio else "no"))}/{(("si" if c.incluirFinal else "no"))}; exigir inicio < final: {(("si" if c.validar else "no"))}; ciclo: {(("for" if c.id == 9 else ("while" if c.ciclo == 'w' else "for")))}\n")

    if c.id == 4:
        o.write(
            f"Numero: {((str(c.tabla) if c.fijos else "leido al ejecutar"))}\n")

    if c.id == 8:
        o.write(
            f"Filtro de aprobadas: {(("si; umbral " + str(c.umbral) if c.aprobadas else "no"))}\n")

    if (c.id >= 11) and (c.id <= 13):
        o.write(f"Texto con espacios: {(("si" if c.espacios else "no"))}\n")

    if c.id == 11:
        o.write("Categorias: ")

        for i in range(0, 5):
            if c.categorias[i]:
                o.write(f"{i + 1} ")

        o.write("(alfanumericos incluyen letras y digitos, aunque coincidan)\n")

    if c.id == 12:
        o.write(
            f"Vocales: {(("todas" if c.vocal == 't' else c.vocal * 1))}; sin distinguir mayusculas\n")

    if c.id == 13:
        o.write(
            f"Caracter: {(("fijo '" + c.buscado + "'" if c.charFijo else "leido al ejecutar"))}; distinguir mayusculas: {(("si" if c.distinguir else "no"))}\n")

    if c.id == 14:
        o.write(f"Texto de demostracion: {c.textoDemo}\n")

    if c.id == 15:
        o.write(
            "Nombre completo (con espacios), edad y sexo F/M se leeran al ejecutar.\n")

    o.write(
        "Los demas datos indicados en el .py se pediran cuando ejecutes ese programa.\n")

    return o.getvalue()


def generar(c):
    nombre = str(c.id) + ("w" if c.id in (5, 6) and c.ciclo == "w" else "")
    ruta = Path(__file__).resolve().parent / "plantillas" / (nombre + ".txt")
    codigo = ruta.read_text(encoding="utf-8")
    valores = {
        "FIJOS": repr(c.fijos),
        "TABLA": repr(c.tabla),
        "INICIO": repr(c.inicio),
        "FINAL": repr(c.final),
        "VALIDAR": repr(c.validar),
        "INCLUIRINICIO": repr(c.incluirInicio),
        "INCLUIRFINAL": repr(c.incluirFinal),
        "DIVISOR": repr(c.divisor),
        "PARES": repr(c.pares),
        "ACCION": repr(c.accion),
        "UMBRAL": repr(c.umbral),
        "APROBADAS": repr(c.aprobadas),
        "ESPACIOS": repr(c.espacios),
        "VOCAL": repr(c.vocal),
        "CHARFIJO": repr(c.charFijo),
        "BUSCADO": repr(c.buscado),
        "DISTINGUIR": repr(c.distinguir),
        "TEXTO": repr(c.textoDemo),
    }

    for i, valor in enumerate(c.categorias):
        valores[f"CAT{i}"] = repr(valor)

    codigo = re.sub(r"@([A-Z0-9]+)@", lambda m: valores[m[1]], codigo)

    return "# " + NOMBRES[c.id] + "\n" + codigo


def guardar(c, contenido):
    carpeta = Path("generados")
    carpeta.mkdir(exist_ok=True)

    for numero in range(1, 10000):
        nombre = carpeta / \
            f"plantilla_{c.id:02d}_{ARCHIVOS[c.id]}_{numero:04d}.py"

        try:
            archivo = nombre.open("x", encoding="utf-8")
        except FileExistsError:
            continue

        try:
            with archivo:
                archivo.write(contenido)
        except OSError:
            nombre.unlink()

            raise

        return str(nombre)

    raise OSError("No quedan nombres disponibles.")


def main():
    print("ASISTENTE DE PLANTILLAS Python (sin internet, no es IA)\nEjecuta este asistente DESDE la carpeta asistente_offline.\n", end="", flush=True)

    while True:
        modo = entero(
            "\n1 Escribir enunciado, 2 Elegir plantilla, 0 Salir: ", 0, 2)

        if modo == 0:
            return 0

        t = []

        c = Configuracion()

        if modo == 1:
            t = palabras(leer("Enunciado breve: ")).copy()
            c.id = escoger(proponer(t))
        else:
            menu()
            c.id = entero("Plantilla 1-15 (0 cancela): ", 0, 15)

        if c.id == 0:
            continue

        alertas = restricciones(t, c.id)

        if not (len(alertas) == 0):
            print(
                f"Restricciones NO representadas:\n{alertas}", end="", flush=True)

            if not (siNo("¿Aceptas ajustar el enunciado a la plantilla SIN esas restricciones?")):
                continue

        print(f"Propuesta: {NOMBRES[c.id]}")

        if not (siNo("¿Confirmas usar esta plantilla?")):
            continue

        parametros(c, t)
        diferencias = conflictos(t, c)

        if not (len(diferencias) == 0):
            print(
                f"Decisiones distintas del enunciado:\n{diferencias}", end="", flush=True)

            if not (siNo("¿Aceptas esas diferencias expresamente?")):
                continue

        print(f"\nRESUMEN PARA REVISAR:\n{resumen(c)}", end="", flush=True)

        if not (siNo("¿Coincide con lo que necesitas y deseas guardar el .py?")):
            continue

        ruta = guardar(c, generar(c))
        print(f"Archivo creado: {ruta}")

    return 0


if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except (EOFError, OSError) as error:
        raise SystemExit(f"Fin del asistente: {error}")
