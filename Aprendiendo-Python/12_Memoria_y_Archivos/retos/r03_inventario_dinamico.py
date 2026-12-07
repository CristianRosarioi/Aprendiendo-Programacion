# El tamaño se decide al ejecutar el programa.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

print("Cantidad de productos: ", end="", flush=True)
cantidad = int(next(palabras))

productos = []

for i in range(cantidad):
    print("Producto: ", end="", flush=True)
    producto = next(palabras)
    productos.append(producto)

print("Inventario:")

for producto in productos:
    print(producto)
