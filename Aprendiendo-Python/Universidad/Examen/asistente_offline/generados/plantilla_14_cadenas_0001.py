# Enunciado: Demostrar insert, erase, push_back, substr, empty y comparar.
def main():
    texto = "Sol"

    # Texto fijo validado al generar.
    print(f"Inicial: {texto}")

    # size() apunta justo despues del ultimo caracter: agregamos ' de'.
    texto = texto[:len(texto)] + " de" + texto[len(texto):]
    print(f"Tras insert: {texto}")

    # erase elimina los tres caracteres que acabamos de insertar.
    texto = texto[:len(texto) - 3] + texto[len(texto) - 3 + 3:]
    print(f"Tras erase: {texto}")

    texto += '!'

    # Un char al final del estado ACTUAL.
    print(f"Tras push_back: {texto}")

    # substr(0, 2) toma como maximo dos caracteres desde indice 0.
    print(f"Primeros dos: {texto[0:0 + 2]}")

    if len(texto) == 0:
        print("Vacia")
    else:
        print("No vacia")

    if texto < "sol":
        print("Antes de sol (orden lexicografico)")
    else:
        print("Igual o despues de sol (orden lexicografico)")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
