# Calcula el ITBIS del 18 % sobre el subtotal de la compra.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

ITBIS = 0.18

print("Precio: ", end="", flush=True)
precio = float(next(palabras))
print("Cantidad: ", end="", flush=True)
cantidad = int(next(palabras))

subtotal = precio * cantidad
impuesto = subtotal * ITBIS

print(f"Subtotal: {subtotal:.6g}")
print(f"ITBIS: {impuesto:.6g}")
print(f"Total: {subtotal + impuesto:.6g}")
