# Práctica cstr0: sigue los argumentos, los valores iniciales y el resultado del código.
def main():
    cad1 = "Esto es una cadena al estilo C"
    cad2 = ""
    cad3 = ""

    # USO DE LA FUNCION strcpy( c2, c1)
    cad2 = cad1
    cad3 = "Copiando a cad3"

    print(f"\n{cad1}\n\n{cad2}\n\n{cad3}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
