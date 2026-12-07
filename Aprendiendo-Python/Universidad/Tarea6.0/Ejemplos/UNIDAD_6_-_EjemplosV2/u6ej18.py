# Sigue los datos desde el mensaje «Address (» hasta «Es mayor?».
def main():
    numeros = [10, 80, 30, 40, 50]

    for i in range(0, 5):
        print(f"Address (numeros[{i}]) - {i} : {numeros[i]}")

    print(f"Es mayor? {int((1 > 3))}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
