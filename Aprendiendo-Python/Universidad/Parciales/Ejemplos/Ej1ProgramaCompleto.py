# Sigue mostrarMenu, registrar, mostrarEstudiantes, calcularEstadisticas, buscarEstudiante en el programa y observa la salida «Seleccione una opcio».
import sys
import copy
from dataclasses import dataclass


@dataclass
class Estudiante:
    matricula: int = 0
    nombre: str = ""
    apellido: str = ""
    edad: int = 0
    notaFinal: float = 0.0


def main():
    estudiantes = []
    opcion = 0

    while True:
        mostrarMenu()
        print("Seleccione una opcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        while (opcion < 0) or (opcion > 4):
            print("Opcion invalida. Intente otra vez: ", end="", flush=True)
            opcion = int(leer_palabra())

        if opcion == 1:
            registrar(estudiantes)
        elif opcion == 2:
            mostrarEstudiantes(estudiantes)
        elif opcion == 3:
            calcularEstadisticas(estudiantes)
        elif opcion == 4:
            buscarEstudiante(estudiantes)
        elif opcion == 0:
            print("Programa finalizado.")

        if opcion == 0:
            break

    return 0


def mostrarMenu():
    print("\n===== CONTROL DE ESTUDIANTES =====")
    print("1. Registrar estudiante")
    print("2. Mostrar estudiantes")
    print("3. Calcular estadisticas")
    print("4. Buscar por matricula")
    print("0. Salir")


def registrar(estudiantes):
    nuevo = Estudiante()

    repetida = False

    # Limitar la cantidad de estudiantes
    if len(estudiantes) >= 5:
        print("No puede registrar mas estudiantes.")

        return

    print("\nREGISTRO DE ESTUDIANTE")
    print("Matricula: ", end="", flush=True)
    nuevo.matricula = int(leer_palabra())

    # Comprobar si la matricula ya existe
    for i in range(0, len(estudiantes)):
        if estudiantes[i].matricula == nuevo.matricula:
            repetida = True

    if repetida == True:
        print("Esta matricula ya esta registrada.")

        return

    print("Nombre: ", end="", flush=True)
    nuevo.nombre = leer_palabra()
    print("Apellido: ", end="", flush=True)
    nuevo.apellido = leer_palabra()
    print("Edad: ", end="", flush=True)
    nuevo.edad = int(leer_palabra())

    while nuevo.edad <= 0:
        print("Edad invalida. Introduzca otra edad: ", end="", flush=True)
        nuevo.edad = int(leer_palabra())

    print("Nota final: ", end="", flush=True)
    nuevo.notaFinal = float(leer_palabra())

    while (nuevo.notaFinal < 0) or (nuevo.notaFinal > 100):
        print("Nota invalida. Introduzca otra nota: ", end="", flush=True)
        nuevo.notaFinal = float(leer_palabra())

    # Agregar el estudiante al vector
    estudiantes.append(copy.deepcopy(nuevo))
    print("Estudiante registrado correctamente.")


def mostrarEstudiantes(estudiantes):
    if len(estudiantes) == 0:
        print("No hay estudiantes registrados.")

        return

    print("\nLISTA DE ESTUDIANTES")
    print(f"{"Matricula":<12}{"Nombre":<15}{"Apellido":<15}{"Edad":<8}{"Nota":<10}")

    for i in range(0, len(estudiantes)):
        print(f"{estudiantes[i].matricula:<12}{estudiantes[i].nombre:<15}{estudiantes[i].apellido:<15}{estudiantes[i].edad:<8}{estudiantes[i].notaFinal:<10.2f}")


def calcularEstadisticas(estudiantes):
    if len(estudiantes) == 0:
        print("No hay estudiantes registrados.")

        return

    suma = 0
    promedio = 0.0
    mayor = estudiantes[0].notaFinal
    menor = estudiantes[0].notaFinal
    aprobados = 0
    reprobados = 0

    for i in range(0, len(estudiantes)):
        # Acumular todas las notas
        suma += estudiantes[i].notaFinal

        # Determinar la nota mayor
        if estudiantes[i].notaFinal > mayor:
            mayor = estudiantes[i].notaFinal

        # Determinar la nota menor
        if estudiantes[i].notaFinal < menor:
            menor = estudiantes[i].notaFinal

        # Contar aprobados y reprobados
        if estudiantes[i].notaFinal >= 70:
            aprobados += 1
        else:
            reprobados += 1

    promedio = suma / len(estudiantes)
    print("\nESTADISTICAS DEL GRUPO")
    print(f"Cantidad: {len(estudiantes)}")
    print(f"Promedio: {promedio:.2f}")
    print(f"Nota mayor: {mayor:.2f}")
    print(f"Nota menor: {menor:.2f}")
    print(f"Aprobados: {aprobados}")
    print(f"Reprobados: {reprobados}")


def buscarEstudiante(estudiantes):
    matriculaBuscada = 0
    encontrado = False

    if len(estudiantes) == 0:
        print("No hay estudiantes registrados.")

        return

    print("Introduzca la matricula a buscar: ", end="", flush=True)
    matriculaBuscada = int(leer_palabra())

    for i in range(0, len(estudiantes)):
        if estudiantes[i].matricula == matriculaBuscada:
            print("\nESTUDIANTE ENCONTRADO")
            print(f"Matricula: {estudiantes[i].matricula}")
            print(f"Nombre: {estudiantes[i].nombre}")
            print(f"Apellido: {estudiantes[i].apellido}")
            print(f"Edad: {estudiantes[i].edad}")
            print(f"Nota: {estudiantes[i].notaFinal:.2f}")

            encontrado = True

            break

    if encontrado == False:
        print("No se encontro esa matricula.")


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
