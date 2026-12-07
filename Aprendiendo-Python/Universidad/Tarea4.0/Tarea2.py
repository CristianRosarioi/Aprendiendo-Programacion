# Sigue los datos desde el mensaje «Empleado» hasta «Identificacion | Salario bruto».
import sys


def main():
    CANTIDAD = 7
    empId = [0] * CANTIDAD
    horas = [0] * CANTIDAD
    tarifaPorHora = [0.0] * CANTIDAD
    salarioBruto = [0.0] * CANTIDAD
    i = 0

    # Identificaciones iniciales.
    empId[0] = 5658845
    empId[1] = 4520125
    empId[2] = 7895122
    empId[3] = 8777541
    empId[4] = 8451277
    empId[5] = 1302850
    empId[6] = 7580489

    # Captura y calculo de los datos.
    i = 0

    while i < CANTIDAD:
        print(f"\nEmpleado: {empId[i]}")
        print("Horas trabajadas: ", end="", flush=True)
        horas[i] = int(leer_palabra())

        while horas[i] < 0:
            print("Las horas no pueden ser negativas.")
            print("Ingrese las horas nuevamente: ", end="", flush=True)
            horas[i] = int(leer_palabra())

        print("Tarifa por hora: ", end="", flush=True)
        tarifaPorHora[i] = float(leer_palabra())

        while tarifaPorHora[i] < 50.00:
            print("La tarifa debe ser de al menos 50.00.")
            print("Ingrese la tarifa nuevamente: ", end="", flush=True)
            tarifaPorHora[i] = float(leer_palabra())

        salarioBruto[i] = horas[i] * tarifaPorHora[i]
        i += 1

    # Mostrar resultados despues de capturar todos los empleados.
    print("\nSALARIOS DE LOS EMPLEADOS")
    print("Identificacion | Salario bruto")
    print("-----------------------------")

    i = 0

    while i < CANTIDAD:
        print(f"{empId[i]}        | {salarioBruto[i]:.2f}")

        i += 1

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
