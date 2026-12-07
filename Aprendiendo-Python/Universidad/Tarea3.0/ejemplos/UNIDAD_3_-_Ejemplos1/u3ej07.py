# Sigue los datos desde el mensaje «Cantidad de caracteres» hasta «Cadena modificada».
def main():
    asignatura = "Introduccion a la Programacion"

    print(f"Cantidad de caracteres: {len(asignatura)}")
    print(f"Esta vacia la variable? {int(len(asignatura) == 0)}")
    print(f"Dos caracteres a partir del indice 15: {asignatura[15:15 + 2]}")

    asignatura += " con C++"

    print(f"Cadena modificada: {asignatura}\n")

    # Imprimiendo la cadena en mayusculas
    letra = ""

    for i in range(0, len(asignatura)):
        letra = asignatura[i].upper()
        print(f"{letra}", end="", flush=True)

    print()

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
