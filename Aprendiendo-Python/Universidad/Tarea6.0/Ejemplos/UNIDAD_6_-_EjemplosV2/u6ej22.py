# Una referencia de solo lectura no permite escribir en el dato. Se deja comentada la escritura que impediría compilar el original.
def main():
    letra = ['M']
    vocal = ['A']
    ptrChr = letra

    # No se puede escribir mediante una referencia de solo lectura.
    ptrChr = vocal

    # Correcto!
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
