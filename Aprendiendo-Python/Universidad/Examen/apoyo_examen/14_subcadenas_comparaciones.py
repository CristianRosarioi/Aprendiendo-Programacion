# Enunciado: Mostrar substr, empty y comparaciones lexicográficas de string. Conceptos: índices desde cero, subcadena (inicio, cantidad), < y ==.
def main():
    palabra = "casa"

    # Sus índices son 0:c, 1:a, 2:s, 3:a.
    otra = "caso"

    # Difiere de palabra solo en la última letra.
    vacia = ""

    # Sin caracteres: empty() será verdadero.
    print(f"Subcadena: {palabra[1:1 + 2]}")

    # substr(1,2) empieza en 1 y toma DOS caracteres; no termina en 2.
    if len(vacia) == 0:
        print("La tercera cadena esta vacia.")

    if palabra < otra:
        # 'a' va antes de 'o'; los tres primeros caracteres coinciden.
        print("casa va antes que caso.")

    if palabra == otra:
        print("Las palabras son iguales.")
    else:
        print("Las palabras son distintas.")

    # == compara; = asignaría otra cadena. La longitud no decide el orden.
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
