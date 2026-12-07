# Práctica mod1: sigue los argumentos, los valores iniciales y el resultado del código.
def factorial(n):
    # [ -2147483648, 2147483647 ]
    prod = 1

    for i in range(1, n + 1):
        prod = prod * i

    return prod
