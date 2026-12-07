# Enunciado: Contar cada vocal a/e/i/o/u sin distinguir mayusculas.
def main():
    texto = ""

    # Incluye espacios si se eligio getline.
    print("Texto (puede incluir espacios): ", end="", flush=True)
    texto = input()

    aes = 0
    ees = 0
    ies = 0
    oes = 0
    ues = 0

    # Contadores.
    # Textos habituales: size() devuelve bytes y cabe en int.
    longitud = int(len(texto))

    for i in range(0, longitud):
        # Indices: 0..longitud-1.
        # Convertir a unsigned char ANTES de cctype evita bytes negativos.
        letra = ord(texto[i].lower())

        if letra == ord('a'):
            aes += 1
        elif letra == ord('e'):
            ees += 1
        elif letra == ord('i'):
            ies += 1
        elif letra == ord('o'):
            oes += 1
        elif letra == ord('u'):
            ues += 1

    print(f"a: {aes}, e: {ees}, i: {ies}, o: {oes}, u: {ues}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
