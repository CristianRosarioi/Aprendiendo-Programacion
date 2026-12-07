# Sigue los datos desde el mensaje «Ingrese un texto» hasta «Alfanumericos (letras y digitos)».
import string

texto = ""
mayusculas = 0
minusculas = 0
digitos = 0
puntuacion = 0
alfanumericos = 0
i = 0
caracter = ""


def main():
    global alfanumericos, caracter, digitos, i, mayusculas, minusculas, puntuacion
    print("Ingrese un texto: ", end="", flush=True)
    texto = input()

    i = 0

    while i < len(texto):
        caracter = texto[i]

        if caracter.isupper():
            mayusculas += 1

        if caracter.islower():
            minusculas += 1

        if caracter.isdigit():
            digitos += 1

        if caracter in string.punctuation:
            puntuacion += 1

        if caracter.isalnum():
            alfanumericos += 1

        i += 1

    print(f"Mayusculas: {mayusculas}")
    print(f"Minusculas: {minusculas}")
    print(f"Digitos: {digitos}")
    print(f"Signos de puntuacion: {puntuacion}")
    print(f"Alfanumericos (letras y digitos): {alfanumericos}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
