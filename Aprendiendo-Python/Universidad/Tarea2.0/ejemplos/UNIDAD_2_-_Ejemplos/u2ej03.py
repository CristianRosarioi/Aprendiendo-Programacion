# Sigue los datos desde el mensaje «Velocidad dentro del limite permitido» hasta «ALTO!».
def main():
    velocidad = 130.0
    VELOCIDAD_PERMITIDA = 100.0

    if velocidad <= VELOCIDAD_PERMITIDA:
        print("Velocidad dentro del limite permitido.")
    else:
        print("ALTO!\nDebe corregir su velocidad!\n", end="", flush=True)

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
