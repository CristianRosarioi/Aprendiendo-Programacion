# Sigue los datos desde el mensaje «MAQUINA DE BEBIDAS» hasta «Ganancias totales: $».
import sys
import copy
from dataclasses import dataclass


@dataclass
class Bebida:
    nombreBebida: str = ""
    precioBebida: float = 0.0
    cantidadEnMaquina: int = 0


def main():
    bebidas = []

    bebida = Bebida()

    bebida.nombreBebida = "Botella de Agua"
    bebida.precioBebida = 20.00
    bebida.cantidadEnMaquina = 20

    bebidas.append(copy.deepcopy(bebida))

    bebida.nombreBebida = "Coca Cola"
    bebida.precioBebida = 25.00
    bebida.cantidadEnMaquina = 20

    bebidas.append(copy.deepcopy(bebida))

    bebida.nombreBebida = "Seven Up"
    bebida.precioBebida = 25.00
    bebida.cantidadEnMaquina = 20

    bebidas.append(copy.deepcopy(bebida))

    bebida.nombreBebida = "Mountain Dew"
    bebida.precioBebida = 30.00
    bebida.cantidadEnMaquina = 20

    bebidas.append(copy.deepcopy(bebida))

    bebida.nombreBebida = "Jugo V8"
    bebida.precioBebida = 50.00
    bebida.cantidadEnMaquina = 20

    bebidas.append(copy.deepcopy(bebida))

    opcion = 0
    dinero = 0.0
    cambio = 0.0
    ganancias = 0.00

    while True:
        print("\nMAQUINA DE BEBIDAS")

        for i in range(0, len(bebidas)):
            print(
                f"{i + 1}. {bebidas[i].nombreBebida} Precio: ${bebidas[i].precioBebida:.6g} Existencia: {bebidas[i].cantidadEnMaquina}")

        print("0. Salir")
        print("Seleccione una bebida: ", end="", flush=True)
        opcion = int(leer_palabra())

        if (opcion >= 1) and (opcion <= len(bebidas)):
            indice = opcion - 1

            if bebidas[indice].cantidadEnMaquina > 0:
                while True:
                    print("Introduzca el dinero (minimo $20.00): ",
                          end="", flush=True)
                    dinero = float(leer_palabra())

                    if dinero < 20.00:
                        print("El dinero no puede ser menor de $20.00.")
                    elif dinero < bebidas[indice].precioBebida:
                        print("El dinero no es suficiente para la bebida.")

                    if not ((dinero < 20.00) or (dinero < bebidas[indice].precioBebida)):
                        break

                cambio = dinero - bebidas[indice].precioBebida

                print(f"Bebida seleccionada: {bebidas[indice].nombreBebida}")
                print(f"Cambio: ${cambio:.6g}")

                bebidas[indice].cantidadEnMaquina -= 1
                ganancias = ganancias + bebidas[indice].precioBebida
            else:
                print("Esta bebida esta agotada.")
        elif opcion != 0:
            print("Opcion no valida.")

        if opcion == 0:
            break

    print(f"Ganancias totales: ${ganancias:.6g}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
