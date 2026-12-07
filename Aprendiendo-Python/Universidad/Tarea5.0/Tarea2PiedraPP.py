# Juego: Piedra, Papel o Tijera
import sys
import random

PIEDRA = 'P'
PAPEL = 'A'
TIJERA = 'T'
SALIR = 'S'


def main():
    opcionUsuario = ""
    opcionComputadora = ""
    resultado = ""

    # Inicializar los numeros aleatorios
    # El generador de números aleatorios ya se inicializa al arrancar.
    while True:
        displayMenu()
        opcionUsuario = leer_letra()

        # Convertir a mayuscula
        opcionUsuario = opcionUsuario.upper()

        # Validar la opcion
        while not (inputOK(opcionUsuario)):
            print("Opcion no valida. Intente de nuevo: ", end="", flush=True)
            opcionUsuario = leer_letra()
            opcionUsuario = opcionUsuario.upper()

        if opcionUsuario != SALIR:
            # Generar la opcion de la computadora
            opcionComputadora = getComputerOption()

            # Mostrar las selecciones
            print("Usted eligio: ", end="", flush=True)

            if opcionUsuario == PIEDRA:
                print("Piedra")
            elif opcionUsuario == PAPEL:
                print("Papel")
            else:
                print("Tijera")

            print("La computadora eligio: ", end="", flush=True)

            if opcionComputadora == PIEDRA:
                print("Piedra")
            elif opcionComputadora == PAPEL:
                print("Papel")
            else:
                print("Tijera")

            # Comparar las opciones
            resultado = checkOptions(opcionUsuario, opcionComputadora)
            print(f"Resultado: {resultado}")
            print()

        if opcionUsuario == SALIR:
            break

    print("Gracias por jugar.")

    return 0


def displayMenu():
    print("===== PIEDRA, PAPEL O TIJERA =====")
    print("P - Piedra")
    print("A - Papel")
    print("T - Tijera")
    print("S - Salir")
    print("Opcion: ", end="", flush=True)


def getComputerOption():
    numero = random.randrange(2147483648) % 3

    if numero == 0:
        return PIEDRA
    elif numero == 1:
        return PAPEL
    else:
        return TIJERA


def checkOptions(usuario, computadora):
    if usuario == computadora:
        return "Empate :|"

    if (((usuario == PIEDRA) and (computadora == TIJERA)) or ((usuario == TIJERA) and (computadora == PAPEL))) or ((usuario == PAPEL) and (computadora == PIEDRA)):
        return "Gano! :)"

    return "Perdio :("


def inputOK(opcion):
    if (((opcion == PIEDRA) or (opcion == PAPEL)) or (opcion == TIJERA)) or (opcion == SALIR):
        return True

    return False


# Conserva el separador de la última palabra para los ejemplos que luego leen una línea.
pendiente = ""


def leer_caracter():
    global pendiente

    if pendiente:
        caracter, pendiente = pendiente, ""

        return caracter

    return sys.stdin.read(1)


def leer_letra():
    caracter = leer_caracter()

    while caracter and caracter.isspace():
        caracter = leer_caracter()

    if not caracter:
        raise EOFError("Se esperaba otro dato")

    return caracter


if __name__ == "__main__":
    raise SystemExit(main())
