# Sigue f2 en el programa y observa la salida «Entre un numero entero positivo [0, 16]».
from entrada import leer_palabra
from mod1 import factorial


def f2():
    x = 0

    print("\n\nEntre un numero entero positivo [0, 16]: ", end="", flush=True)
    x = int(leer_palabra())
    print(f"\n\nEl factorial de x = {x}  es {factorial(x)}")
