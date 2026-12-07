# Evalúa la edad y la calificación antes de imprimir la ficha.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

print("Ingrese su nombre: ", end="", flush=True)
nombre = next(palabras)
print("Ingrese su edad: ", end="", flush=True)
edad = int(next(palabras))

if edad >= 18:
    print("Estado: Mayor de edad.")
else:
    print("Eres menor de edad.")

print("Ingrese su promedio acumulado: ", end="", flush=True)
promedio = float(next(palabras))

if promedio < 0 or promedio > 100:
    print("Error: Promedio invalido.")
elif promedio >= 90:
    print("Excelente - Calificacion A.")
elif promedio >= 80:
    print("Muy Bueno - Calificacion B.")
elif promedio >= 70:
    print("Bueno - Calificacion C.")
else:
    print("Reprobado - Calificacion F.")

print("\nFicha Universitaria Interactiva")
print(f"Nombre: {nombre}")
print(f"Edad: {edad}")
print(f"Promedio acumulado: {promedio:.6g}")
print(f"Edad en 5 anios: {edad + 5}")
