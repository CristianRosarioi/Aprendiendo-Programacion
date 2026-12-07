# Sigue los datos desde el mensaje «Caracter de prueba» hasta «Es un caracter imprimible?».
def main():
    msj = "Programando con C++ en INF-510"
    CHR = msj[8]

    print(f"Caracter de prueba: {CHR}\n")
    print(f"Es alfabetico? {(("Si" if (CHR.isalpha()) else "No"))}")
    print(f"Es alfanumerico? {(("Si" if (CHR.isalnum()) else "No"))}")
    print(f"Es un digito? {(("Si" if (CHR.isdigit()) else "No"))}")
    print(f"Esta en minuscula? {(("Si" if (CHR.islower()) else "No"))}")
    print(f"Esta en mayuscula? {(("Si" if (CHR.isupper()) else "No"))}")
    print(f"Es un espacio en blanco? {(("Si" if (CHR.isspace()) else "No"))}")
    print(
        f"Es un caracter imprimible? {(("Si" if (CHR.isprintable()) else "No"))}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
