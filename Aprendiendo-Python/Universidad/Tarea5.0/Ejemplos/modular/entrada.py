# Elementos compartidos por los módulos de este ejercicio.
import sys


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())
