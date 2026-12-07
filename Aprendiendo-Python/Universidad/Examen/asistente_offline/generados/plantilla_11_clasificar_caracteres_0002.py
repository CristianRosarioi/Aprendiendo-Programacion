# Enunciado: Contar categorias seleccionadas en un texto.
import string


def main():
    texto = ""

    # Texto que se recorrera posicion por posicion.
    print("Texto (puede incluir espacios): ", end="", flush=True)
    texto = input()

    mayusculas = 0

    # Contador inicial.
    minusculas = 0

    # Contador inicial.
    digitos = 0

    # Contador inicial.
    puntuacion = 0

    # Contador inicial.
    alfanumericos = 0

    # Contador inicial.
    # Textos habituales: size() devuelve bytes y cabe en int.
    longitud = int(len(texto))

    for i in range(0, longitud):
        # Indices: 0..longitud-1.
        # cctype acepta EOF o un byte convertible a unsigned char.
        # Convertir ANTES impide pasar un char negativo.
        caracter = ord(texto[i])

        if chr(caracter).isupper():
            mayusculas += 1

        if chr(caracter).islower():
            minusculas += 1

        if chr(caracter).isdigit():
            digitos += 1

        if chr(caracter) in string.punctuation:
            puntuacion += 1

        if chr(caracter).isalnum():
            alfanumericos += 1

        # if independientes: 'A' es mayuscula Y alfanumerica.
    print(f"Mayusculas: {mayusculas}")
    print(f"Minusculas: {minusculas}")
    print(f"Digitos: {digitos}")
    print(f"Puntuacion: {puntuacion}")
    print(f"Alfanumericos: {alfanumericos}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
