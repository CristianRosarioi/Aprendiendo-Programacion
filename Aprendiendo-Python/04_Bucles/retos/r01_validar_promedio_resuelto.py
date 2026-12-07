# Evalúa la edad y la calificación antes de imprimir la ficha.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

print("\n--------------------------")
print("Ingrese su nombre: ", end="", flush=True)
nombre = next(palabras)
print("Ingrese su edad: ", end="", flush=True)
edad = int(next(palabras))

if edad >= 18:
    print("Estado: Mayor de edad.")
else:
    print("Eres menor de edad.")

while True:
    print("Ingrese su promedio acumulado (0-100): ", end="", flush=True)
    promedio = float(next(palabras))

    if 0 <= promedio <= 100:
        break

    print("Error: Promedio invalido. Por favor, ingrese un valor entre 0 y 100.")

if promedio >= 90:
    print("Excelente - Calificacion A.")
elif promedio >= 80:
    print("Muy Bueno - Calificacion B.")
elif promedio >= 70:
    print("Bueno - Calificacion C.")
else:
    print("Reprobado - Calificacion F.")

print("\n--------------------------------")
print("\nFicha Universitaria Interactiva")
print(f"Nombre: {nombre}")
print(f"Edad: {edad}")
print(f"Promedio acumulado: {promedio:.6g}")
print(f"Edad en 5 anios: {edad + 5}")
print("\n--------------------------------")
