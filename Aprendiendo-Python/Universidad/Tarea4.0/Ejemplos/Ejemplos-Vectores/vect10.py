# Sigue los datos desde el mensaje «ANTES DE LA ASIGNACION» hasta «DESPUES DE LA ASIGNACION».
def main():
    vect1 = ["Fresdebindo Perez"] * 7
    vect2 = ["Gran Dominicano"] * 15

    print(
        f"\n\nANTES DE LA ASIGNACION: \nsize de vect1 es: {len(vect1)}\nsize de vect2 es: {len(vect2)}\nprimer elemento en vect1 es: {vect1[0]}\nprimer elemento en vect2 es: {vect2[0]}")
    vect2 = vect1.copy()
    print(
        f"\n\nDESPUES DE LA ASIGNACION: \nsize de vect1 es: {len(vect1)}\nsize de vect2 es: {len(vect2)}\n\nprimer elemento en vect1 es: {vect1[0]}\nprimer elemento en vect2 es: {vect2[0]}\n")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
