# Usa una referencia por valor almacenado y nombra su ubicación sin inventar direcciones físicas.
edad = [20]
precio = [8.5]
letra = ["A"]

for nombre, celda in [("edad", edad), ("precio", precio), ("letra", letra)]:
    referencia = celda

    print(
        f"Valor: {celda[0]} | Ubicacion: {nombre} | Por referencia: {referencia[0]}")
