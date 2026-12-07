# Sigue los datos desde el mensaje «Cantidad de digitos».
def main():
    asignatura = "INF-510 Lenguaje C++"
    contador = 0

    for i in range(0, len(asignatura)):
        if asignatura[i].isdigit():
            contador += 1

    print(f"Cantidad de digitos: {contador}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
