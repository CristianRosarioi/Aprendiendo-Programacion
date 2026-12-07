# Enunciado: Contar mayúsculas, minúsculas, dígitos, puntuación y alfanuméricos. Conceptos: string, getline, at, size, for y funciones de <cctype>.
import string


def main():
    texto = ""

    # Guarda toda la línea, sin perder sus espacios.
    mayusculas = 0

    # Cada contador comienza en cero: ningún hallazgo.
    minusculas = 0
    digitos = 0
    puntuacion = 0
    alfanumericos = 0

    print("Texto: ", end="", flush=True)
    texto = input()

    # Se trabajan líneas habituales cuyo número de bytes cabe en int.
    longitud = int(len(texto))

    for i in range(0, longitud):
        # at(i) lee la posición i; la primera es 0 y la última longitud-1.
        # cctype exige EOF o un valor representable como unsigned char.
        # Convertir el byte evita pasar un char negativo (comportamiento indefinido).
        caracter = ord(texto[i])

        if chr(caracter).isupper():
            mayusculas += 1

        # Letra mayúscula.
        if chr(caracter).islower():
            minusculas += 1

        # Letra minúscula.
        if chr(caracter).isdigit():
            digitos += 1

        # Dígito 0 a 9.
        if chr(caracter) in string.punctuation:
            puntuacion += 1

        # Por ejemplo ! , .
        if chr(caracter).isalnum():
            alfanumericos += 1

        # Letra O dígito.
        # Son if independientes: 'H' es mayúscula Y alfanumérica.
        # ++ agrega uno; == compararía, mientras = asignaría un valor.
    print(f"Mayusculas: {mayusculas}")
    print(f"Minusculas: {minusculas}")
    print(f"Digitos: {digitos}")
    print(f"Puntuacion: {puntuacion}")
    print(f"Alfanumericos: {alfanumericos}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
