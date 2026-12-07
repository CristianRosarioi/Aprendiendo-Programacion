# Un puntero constante de C++ puede modificar el dato pero no cambiar de destino. Se deja comentada la reasignación que impediría compilar.
def main():
    letra = ['M']
    vocal = 'A'
    ptrChr = letra
    ptrChr[0] = 'Z'

    # Correcto!
    # Un puntero constante no puede cambiar de destino.
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
