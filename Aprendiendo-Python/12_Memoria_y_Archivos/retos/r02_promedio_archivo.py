# Si no existe el archivo, crea el ejemplo del enunciado; respeta las notas ya guardadas.
from pathlib import Path

ruta = Path("notas.txt")

try:
    if not ruta.exists():
        ruta.write_text("Cristian 8.5\nAna 9.0\nLuis 7.5\n", encoding="utf-8")

    datos = ruta.read_text(encoding="utf-8").split()

    suma = 0.0
    cantidad = 0

    for posicion in range(1, len(datos), 2):
        suma += float(datos[posicion])

        cantidad += 1

    if cantidad:
        print(f"Promedio: {suma / cantidad:.6g}")
    else:
        print("Sin notas")
except (OSError, ValueError):
    print("No se pudieron leer las notas")

    raise SystemExit(1)
