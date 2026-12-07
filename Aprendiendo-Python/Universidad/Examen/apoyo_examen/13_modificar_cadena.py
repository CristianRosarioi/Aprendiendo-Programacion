# Enunciado: Demostrar insert, erase y push_back en una misma cadena. Conceptos: string, índices desde cero, modificación acumulativa.
def main():
    texto = "Sol"

    # Valor inicial sobre el que actúan los tres pasos.
    print(f"Inicial: {texto}")

    # Índice 3 está justo después de 'l'; se añaden tres caracteres.
    texto = texto[:3] + " de" + texto[3:]

    print(f"Tras insert(3, \" de\"): {texto}")

    # erase(3,3) quita desde índice 3 exactamente tres caracteres.
    # Trabaja sobre el texto ya modificado, no sobre una copia original.
    texto = texto[:3] + texto[3 + 3:]

    print(f"Tras erase(3, 3): {texto}")

    texto += '!'

    # Un char (comillas simples) al final.
    print(f"Tras push_back('!'): {texto}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
