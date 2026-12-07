# Práctica u2ej04: sigue los argumentos, los valores iniciales y el resultado del código.
def main():
    velocidad = 3700
    mensaje = ""

    if (velocidad >= 0) and (velocidad < 300):
        mensaje = "Es un Automovil"
    elif (velocidad >= 300) and (velocidad < 500):
        mensaje = "Es un Helicoptero"
    elif (velocidad >= 500) and (velocidad < 1200):
        mensaje = "Es un Barco"
    elif (velocidad >= 1200) and (velocidad < 2000):
        mensaje = "Es un Avion"
    else:
        mensaje = "Waooo! es Superman!!"

    print(f"{mensaje}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
