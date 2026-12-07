# Demuestra la creación exclusiva de un archivo: si ya existe, no se reemplaza.
# El modo x implementa «no reemplazar»: si ya existe, conserva su contenido.
try:
    with open("arch1.dat", "x", encoding="utf-8") as archivo:
        archivo.write("\nEscritura de archivo de texto\n")
except FileExistsError:
    pass
