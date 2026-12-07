# Solo la cuenta puede cambiar su saldo; un retiro inválido no lo altera.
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


cuenta = Cuenta(100)
cuenta.depositar(50)

if cuenta.retirar(30):
    print("Retiro exitoso")
else:
    print("Saldo insuficiente")

print(f"Saldo: {cuenta.saldo:.6g}")
