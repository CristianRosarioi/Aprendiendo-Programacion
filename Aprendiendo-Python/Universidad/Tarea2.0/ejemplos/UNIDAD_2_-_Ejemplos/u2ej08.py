# Sigue los datos desde el mensaje «Primavera» hasta «Parametro invalido».
def main():
    estacion = 3

    if estacion == 1:
        print("Primavera")
    elif estacion == 2:
        print("Verano")
    elif estacion == 3:
        print("Otono")
    elif estacion == 4:
        print("Invierno")
    else:
        print("Parametro invalido.")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
