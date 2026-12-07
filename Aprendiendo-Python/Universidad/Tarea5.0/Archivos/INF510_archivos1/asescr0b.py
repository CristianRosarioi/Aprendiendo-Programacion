# Escribe diez valores de ancho cinco al inicio de un archivo existente sin borrar los bytes siguientes.
# Se escribe desde el inicio de un archivo existente sin truncar el resto.
from pathlib import Path

ruta = Path("salida.dat")

if ruta.exists():
    with ruta.open("r+b") as archivo:
        numeros = [5.5] * 10

        for k, numero in enumerate(numeros):
            archivo.write(f"{numero + 1.5 * k:5.2g}".encode("ascii"))

print("\nEL ARCHIVO salida.dat YA ESTA CREADO...\n\nPUEDES VER SU CONTENIDO CON type salida.dat\n")
