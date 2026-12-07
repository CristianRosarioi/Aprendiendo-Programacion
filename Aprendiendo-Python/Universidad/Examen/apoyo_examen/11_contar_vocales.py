# Enunciado: Contar por separado a, e, i, o, u sin distinguir mayúsculas. Conceptos: string, recorrido por posición, contadores, tolower de <cctype>.
def main():
    texto = ""

    # Incluye también espacios, que no son vocales.
    aes = 0
    ees = 0
    ies = 0
    oes = 0
    ues = 0

    # Los contadores comienzan en cero porque aún no se han visto vocales.
    print("Texto: ", end="", flush=True)
    texto = input()
    longitud = int(len(texto))

    # Texto de tamaño habitual.
    for i in range(0, longitud):
        # Se lee desde índice 0 hasta longitud-1, sin salir de la cadena.
        # tolower requiere byte no negativo: la conversión evita un char negativo.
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

        # == compara; = asignaría. ++ añade un caso al contador elegido.
    print(f"a: {aes}, e: {ees}, i: {ies}, o: {oes}, u: {ues}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
