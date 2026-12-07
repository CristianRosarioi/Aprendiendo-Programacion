# Copia un archivo byte por byte de contenido, incluidos los bytes nulos. No escribe la marca de fin de archivo.
import sys
from shutil import copyfile

if len(sys.argv) != 3:
    raise SystemExit("Uso: python3 copiar.py origen destino")

try:
    copyfile(sys.argv[1], sys.argv[2])
except OSError as error:
    raise SystemExit(str(error))
