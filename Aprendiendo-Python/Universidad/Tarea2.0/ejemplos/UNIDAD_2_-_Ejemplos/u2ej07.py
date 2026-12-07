# Sigue los datos desde el mensaje «Entre el numero del mes [1-12]» hasta «Numero de mes incorrecto».
import sys


def main():
    mes = 0

    print("Entre el numero del mes [1-12]: ", end="", flush=True)
    mes = int(leer_palabra())

    if mes == 1 or mes == 3 or mes == 5 or mes == 7 or mes == 8 or mes == 10 or mes == 12:
        print("Tiene 31 dias.")
    elif mes == 2:
        print("Tiene 28 dias.")
    elif mes == 4 or mes == 6 or mes == 9 or mes == 11:
        print("Tiene 30 dias.")
    else:
        print("Numero de mes incorrecto.")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
