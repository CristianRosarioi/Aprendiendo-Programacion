# Sigue los datos desde el mensaje «umeros[».
def main():
    numeros = [10, 20, 30, 40, 50]

    for i in range(0, 5):
        # cout << "numeros[" << i << "] " << numeros[i] << endl;
        print(f"numeros[{i}]  {numeros[i]}  ==> [numeros[{i}]]")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
