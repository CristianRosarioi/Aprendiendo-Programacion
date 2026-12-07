# Sigue los datos desde el mensaje «DEL VECTOR vect1» hasta «DEL VECTOR vect2».
def main():
    vect1 = ["Fresdebindo Perez"] * 33
    vect2 = ["Guebon idiota"] * 67

    print(
        f"\n\nDEL VECTOR vect1:\ncapacity() es: {"no expuesta por list"}\n    size() es: {len(vect1)}\nmax_size() es: {"depende de la memoria disponible"}")
    print(
        f"\n\nDEL VECTOR vect2:\ncapacity() es: {"no expuesta por list"}\n    size() es: {len(vect2)}\nmax_size() es: {"depende de la memoria disponible"}\n")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
