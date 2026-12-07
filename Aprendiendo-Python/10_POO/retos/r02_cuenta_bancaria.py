# Reutiliza el saldo de la misma cuenta durante todo el menú.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())


class Cuenta:
    def __init__(self, inicial):
        self._saldo = max(0.0, inicial)

    def depositar(self, monto):
        if monto > 0:
            self._saldo += monto

    def retirar(self, monto):
        if 0 < monto <= self._saldo:
            self._saldo -= monto

            return True

        return False

    @property
    def saldo(self):
        return self._saldo


cuenta = Cuenta(0)

while True:
    print("1. Depositar  2. Retirar  3. Ver saldo  4. Salir")
    print("Opcion: ", end="", flush=True)
    opcion = int(next(palabras))

    if opcion == 4:
        break

    if opcion == 1:
        print("Deposito: ", end="", flush=True)
        monto = float(next(palabras))
        cuenta.depositar(monto)
    elif opcion == 2:
        print("Retiro: ", end="", flush=True)
        monto = float(next(palabras))

        if not cuenta.retirar(monto):
            print("Retiro rechazado")
    elif opcion == 3:
        print(f"Saldo: {cuenta.saldo:.6g}")
    else:
        print("Opcion invalida")
