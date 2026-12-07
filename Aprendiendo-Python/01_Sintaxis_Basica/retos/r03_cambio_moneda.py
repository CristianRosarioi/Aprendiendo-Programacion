# Cambio de pesos dominicanos a dólares: cantidad dividida por la tasa indicada.
dop = float(input("cantidad en peso dominicano: "))
tasa = float(input("cual es la tasa del dolar hoy: "))

dolares = dop / tasa

print("el cambio a usd es:", format(dolares, ".6g"))
