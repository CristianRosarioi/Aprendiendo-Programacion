# Sigue los datos desde el mensaje «Crea archivo ya que no existe» hasta «Archivo ya existe :)».
from pathlib import Path

ruta = Path("existe.txt")

try:
    with ruta.open("x", encoding="utf-8") as archivo:
        print("Crea archivo ya que no existe.")
        archivo.write("Esta es una nueva linea.\n")
except FileExistsError:
    print("Archivo ya existe :)")
