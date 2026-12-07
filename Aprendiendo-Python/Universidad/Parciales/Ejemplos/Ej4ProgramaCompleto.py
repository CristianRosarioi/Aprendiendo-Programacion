# Sigue mostrarMenu, calcularHoras, calcularSalario, horasValidas en el programa y observa la salida «EMPLEADO».
import sys
from dataclasses import dataclass, field


@dataclass
class Empleado:
    nombre: str = ""
    tarifa: float = 0.0

    horas: list = field(default_factory=lambda: [0] * 7)


def main():
    empleados = [Empleado() for _ in range(3)]

    opcion = 0
    totalHoras = 0
    contador = 0
    salario = 0.0
    totalGeneral = 0.0
    salarioMayor = 0.0
    nombreMayor = ""

    # Registrar los tres empleados
    for i in range(0, len(empleados)):
        print(f"\nEMPLEADO {i + 1}")
        print("Nombre: ", end="", flush=True)
        empleados[i].nombre = leer_palabra()
        print("Tarifa por hora: ", end="", flush=True)
        empleados[i].tarifa = float(leer_palabra())

        while empleados[i].tarifa <= 0:
            print("Tarifa invalida. Intente otra vez: ", end="", flush=True)
            empleados[i].tarifa = float(leer_palabra())

        # Registrar las horas de los siete dias
        for j in range(0, 7):
            print(f"Horas del dia {j + 1}: ", end="", flush=True)
            empleados[i].horas[j] = int(leer_palabra())

            while not (horasValidas(empleados[i].horas[j])):
                print("Horas invalidas (0 a 12): ", end="", flush=True)
                empleados[i].horas[j] = int(leer_palabra())

    while True:
        mostrarMenu()
        print("Seleccione una opcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        while (opcion < 0) or (opcion > 3):
            print("Opcion invalida: ", end="", flush=True)
            opcion = int(leer_palabra())

        if opcion == 1:
            print("\nREPORTE DE EMPLEADOS")

            for i in range(0, len(empleados)):
                totalHoras = calcularHoras(empleados[i])
                salario = calcularSalario(empleados[i])
                print(f"\nEmpleado: {empleados[i].nombre}")
                print("Horas por dia: ", end="", flush=True)

                for j in range(0, 7):
                    print(f"{empleados[i].horas[j]} ", end="", flush=True)

                print()
                print(f"Total de horas: {totalHoras}")
                print(f"Tarifa: {empleados[i].tarifa:.2f}")
                print(f"Salario semanal: {salario:.2f}")
        elif opcion == 2:
            totalGeneral = 0
            contador = 0

            for i in range(0, len(empleados)):
                salario = calcularSalario(empleados[i])

                totalGeneral += salario

                if salario > 3000:
                    contador += 1

            print("\nTOTAL DE NOMINA")
            print(f"Total a pagar: {totalGeneral:.2f}")
            print(f"Empleados con salario mayor a 3000: {contador}")
        elif opcion == 3:
            salarioMayor = calcularSalario(empleados[0])

            nombreMayor = empleados[0].nombre

            for i in range(1, len(empleados)):
                salario = calcularSalario(empleados[i])

                if salario > salarioMayor:
                    salarioMayor = salario
                    nombreMayor = empleados[i].nombre

            print("\nEMPLEADO CON MAYOR SALARIO")
            print(f"Nombre: {nombreMayor}")
            print(f"Salario: {salarioMayor:.2f}")
        elif opcion == 0:
            print("Programa finalizado.")

        if opcion == 0:
            break

    return 0


def mostrarMenu():
    print("\n===== CONTROL DE EMPLEADOS =====")
    print("1. Mostrar empleados y salarios")
    print("2. Calcular nomina total")
    print("3. Mostrar empleado con mayor salario")
    print("0. Salir")


def calcularHoras(empleado):
    suma = 0

    for i in range(0, 7):
        suma += empleado.horas[i]

    return suma


def calcularSalario(empleado):
    horasTotales = 0
    salario = 0.0

    horasTotales = calcularHoras(empleado)

    salario = horasTotales * empleado.tarifa

    return salario


def horasValidas(cantidad):
    if (cantidad >= 0) and (cantidad <= 12):
        return True

    return False


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
