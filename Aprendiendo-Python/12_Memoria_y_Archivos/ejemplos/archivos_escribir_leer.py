# Cierra la escritura antes de abrir el mismo archivo para leerlo.
try:
    with open("notas.txt", "w", encoding="utf-8") as salida:
        salida.write("Cristian 8.5\nAna 9.0\n")
except OSError:
    print("No se pudo crear el archivo")

    raise SystemExit(1)

try:
    with open("notas.txt", encoding="utf-8") as entrada:
        print("Contenido de notas.txt:")

        for linea in entrada:
            print(linea.rstrip("\n"))
except OSError:
    print("No se pudo abrir el archivo")

    raise SystemExit(1)
