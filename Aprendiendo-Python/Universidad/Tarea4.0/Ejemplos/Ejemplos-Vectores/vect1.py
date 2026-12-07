# Sigue los datos desde el mensaje «La cantidad maxima de elementos que este vector puede almacenar es» hasta «EL VECTOR ESTA VACIO !!».
import sys


def main():
    # Reemplazo multiplataforma y estándar para limpiar la pantalla
    print("\u001b[2J\u001b[1;1H", end="", flush=True)
    print("\n")

    v1 = []
    real = 0.0

    # max_size()
    print(
        f"La cantidad maxima de elementos que este vector puede almacenar es:\n {"depende de la memoria disponible"} Elementos de tipo float, !! Ei diablo !!\n\nCARGA DE ELEMENTOS EN EL ARREGLO\nENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter):\n")

    while True:
        datoValido1 = True

        try:
            real = float(leer_palabra())
        except (ValueError, EOFError, StopIteration):
            datoValido1 = False

        if not datoValido1:
            break

        v1.append(real)

    # size()
    print(
        f"\nLa cantidad actual de elementos en el vector es: {len(v1)}\nLos cuales son: \n")

    # --- ACCESO SEGURO ---
    # Usamos size_t para evitar advertencias de comparación entre enteros con y sin signo
    j = 0

    while j < len(v1):
        print(f"{v1[j]:.6g},  ", end="", flush=True)

        j += 1

    # Control de seguridad: front() y back() provocan comportamiento indefinido si el vector está vacío
    if not (len(v1) == 0):
        print(
            f"\n\nEl elemento (i= 0, n = 1) es at(0) = {v1[0]:.6g}\n\nEl primer elemento en el vector es: {v1[0]:.6g}\n\nEl ultimo elemento en el vector es: {v1[-1]:.6g}\n")
    else:
        print("\n\nEL VECTOR ESTA VACIO !!")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
