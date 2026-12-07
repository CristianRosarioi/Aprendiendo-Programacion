# Sigue los datos desde el mensaje «> La capacidad del <vector> actual es» hasta «> Me han empujado elementos y ahora tengo».
def main():
    v = []

    print(
        f"\n=> La capacidad del <vector> actual es: {"no expuesta por list"}")
    v.append("Estamos en <vector>, ! que bien !")
    v.append("Y tenemos 6 puntos")
    v.append("Para el next lab")
    print(
        f"\n=> La capacidad del <vector> actual es: {"no expuesta por list"}")
    print("\n=> El contenido actual en el <vector> es:\n\n", end="", flush=True)

    for i in range(0, len(v)):
        print(f"  {v[i]}")

    v.clear()

    if len(v) == 0:
        print(f"\n=> Estoy vacio, mi size es: {len(v)}  elementos")
    else:
        print(f"\n=> Estoy lleno con {len(v)} elementos\n\n Los cuales son: ")

        for k in range(0, len(v)):
            print(f"   {v[k]}")

    print(
        f"\n=> La capacidad del <vector> actual es: {"no expuesta por list"}")
    v.append("Ahora le cargo un elemento")
    v.append("Otro elemento")
    print(
        f"\n=> La capacidad del <vector> actual es: {"no expuesta por list"}")

    if len(v) == 0:
        print(f"\n=> Estoy vacio, mi size es: {len(v)}  elementos")
    else:
        print(
            f"\n=> Me han empujado elementos y ahora tengo {len(v)}, los cuales son: \n")

        for k in range(0, len(v)):
            print(f"   {v[k]}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
