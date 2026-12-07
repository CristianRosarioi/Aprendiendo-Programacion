# Comparar dos salidas consecutivas en el programa principal.
import sys

if sys.stdout.isatty():
    print("\033[2J\033[H", end="")

print("\n\n=> Haiti se le empeorara la situacion\n\n", end="")
print("\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n", end="")
