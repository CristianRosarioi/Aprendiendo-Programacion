# por otros antes de finalizar la venta, sin cerrar el programa.
import sys
import datetime

MAX_PRODUCTOS = 20
nombresPerfumes = [""] * MAX_PRODUCTOS
preciosPerfumes = [0.0] * MAX_PRODUCTOS
totalProductos = 0
usuarioActivo = ""
perfilActivo = ""


def main():
    opcion = 0
    cantidad = 0

    # Variables para los datos del cliente
    nombreCliente = ""
    telefonoCliente = ""

    # Arreglo para guardar las cantidades compradas
    cantidades = [0] * MAX_PRODUCTOS

    # Validar usuario y clave antes de dar acceso
    if not validarUsuario():
        return 0

    # Leer los productos del archivo menu.txt
    if not cargarMenu():
        return 0

    mostrarNegocio()

    # Mostrar quien esta atendiendo la venta
    print(f"Usuario: {usuarioActivo}")
    print(f"Perfil: {perfilActivo}")

    while True:
        mostrarMenu()
        print(
            f"\nSeleccione una opcion (0-{totalProductos + 1}): ", end="", flush=True)
        opcion = int(leer_palabra())

        # Validar la opcion
        while (opcion < 0) or (opcion > totalProductos + 1):
            print(
                f"Opcion invalida. Seleccione del 0 al {totalProductos + 1}: ", end="", flush=True)
            opcion = int(leer_palabra())

        # Opcion nueva: corregir el pedido sin terminar la compra
        if opcion == totalProductos + 1:
            editarPedido(cantidades)
        elif opcion != 0:
            print(f"\nPerfume seleccionado: {obtenerPerfume(opcion)}")
            print(f"Precio: RD$ {obtenerPrecio(opcion):.2f}")
            print("Cantidad que desea comprar: ", end="", flush=True)
            cantidad = int(leer_palabra())

            # Validar la cantidad
            while cantidad <= 0:
                print(
                    "Cantidad invalida. Introduzca una cantidad mayor que 0: ", end="", flush=True)
                cantidad = int(leer_palabra())

            # Acumular las cantidades de cada perfume
            cantidades[opcion - 1] += cantidad

            print("\nProducto agregado a su pedido.")
            print("Puede seguir comprando o elegir 0 para finalizar.")

        if opcion == 0:
            break

    # No generar una venta sin productos
    totalUnidades = 0

    for i in range(0, totalProductos):
        totalUnidades += cantidades[i]

    if totalUnidades == 0:
        print("\nNo se realizo ninguna compra.")

        return 0

    # Solicitar los datos del cliente
    descartar_linea()
    print("\nIntroduzca el nombre del cliente: ", end="", flush=True)
    nombreCliente = leer_linea_consola()
    print("Introduzca el numero de telefono: ", end="", flush=True)
    telefonoCliente = leer_linea_consola()

    # Obtener el numero consecutivo del recibo y la fecha actual
    numeroRecibo = obtenerNumeroRecibo()
    fecha = obtenerFecha()

    # Calcular el total de la venta incluyendo ITBIS
    totalVenta = calcularTotalVenta(cantidades)

    # Registrar primero la venta para reservar su numero de recibo
    if not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta)):
        return 0

    # Mostrar factura al finalizar
    mostrarFactura(cantidades, nombreCliente,
                   telefonoCliente, numeroRecibo, fecha)

    # Guardar los datos del cliente
    guardarCliente(nombreCliente, telefonoCliente)

    # Guardar la factura en el archivo recibo.txt
    guardarRecibo(cantidades, nombreCliente,
                  telefonoCliente, numeroRecibo, fecha)

    return 0


def validarUsuario():
    global perfilActivo, usuarioActivo

    Usuario = ""
    Clave = ""
    usuarioGuardado = ""
    claveGuardada = ""
    perfilGuardado = ""

    print("\nIntroduzca su Usuario: ", end="", flush=True)
    Usuario = leer_linea_consola()
    print("Introduzca su Clave: ", end="", flush=True)
    Clave = leer_linea_consola()

    # Abrir el archivo para lectura
    archivo = abrir_r("usuarios.txt")

    if archivo is None:
        print("Error al abrir el archivo usuarios.txt")

        return False

    # Leer los registros separados por una linea vacia
    while True:
        lineaLeida1 = leer_linea(archivo)

        if lineaLeida1 is not None:
            usuarioGuardado = lineaLeida1

        if lineaLeida1 is None:
            break

        # Ignorar las lineas vacias entre registros
        if usuarioGuardado != "":
            lineaLeida2 = leer_linea(archivo)

            if lineaLeida2 is not None:
                claveGuardada = lineaLeida2

            if lineaLeida2 is None:
                break

            # Tercera linea: perfil. Los usuarios antiguos no la tienen.
            lineaLeida3 = leer_linea(archivo)

            if lineaLeida3 is not None:
                perfilGuardado = lineaLeida3

            if lineaLeida3 is None:
                perfilGuardado = ""

            if perfilGuardado == "":
                perfilGuardado = "Vendedor"

            # Comprobar que el usuario y su clave coincidan
            if (Usuario == usuarioGuardado) and (Clave == claveGuardada):
                usuarioActivo = usuarioGuardado
                perfilActivo = perfilGuardado

                if archivo is not None:
                    archivo.close()

                print("\nAcceso exitoso.")

                return True

    if archivo is not None:
        archivo.close()

    print("\nUsuario o clave incorrectos. Acceso denegado.")

    return False


def cargarMenu():
    global totalProductos
    archivo = abrir_r("menu.txt")

    if archivo is None:
        print("Error al abrir el archivo menu.txt")

        return False

    # Cada perfume ocupa dos lineas: nombre y precio
    while True:
        condicion5 = totalProductos < MAX_PRODUCTOS

        if condicion5:
            lineaLeida4 = leer_linea(archivo)

            if lineaLeida4 is not None:
                nombresPerfumes[totalProductos] = lineaLeida4

            condicion5 = lineaLeida4 is not None

        if not condicion5:
            break

        # Ignorar las lineas vacias del archivo
        if nombresPerfumes[totalProductos] == "":
            continue

        # Validar el precio del perfume
        datoValido6 = True

        try:
            preciosPerfumes[totalProductos] = float(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido6 = False

        if (not (datoValido6)) or (preciosPerfumes[totalProductos] <= 0):
            print("Error en los datos del archivo menu.txt")

            if archivo is not None:
                archivo.close()

            return False

        archivo.readline()

        totalProductos += 1

    if totalProductos == MAX_PRODUCTOS:
        extra = ""

        # Revisar si existen mas productos, ignorando lineas vacias
        while True:
            lineaLeida7 = leer_linea(archivo)

            if lineaLeida7 is not None:
                extra = lineaLeida7

            if lineaLeida7 is None:
                break

            if extra != "":
                print(
                    f"Error: menu.txt permite un maximo de {MAX_PRODUCTOS} productos.")

                if archivo is not None:
                    archivo.close()

                return False

    if archivo is not None:
        archivo.close()

    if totalProductos == 0:
        print("El archivo menu.txt no contiene productos.")

        return False

    return True


def mostrarNegocio():
    print("===============================================================")
    print("                       ACCESORIOS MASHIAJ")
    print("                     Tu perfumeria preferida")
    print("===============================================================")


def mostrarMenu():
    print("\n                      MENU DE PERFUMES\n")
    print("+--------+------------------------------------------+------------+")
    print(f"| {"Opcion":<6} | {"Perfume":<40} | {"Precio RD$":>10} |")
    print("+--------+------------------------------------------+------------+")

    for i in range(1, totalProductos + 1):
        print(f"| {i:<6} | {obtenerPerfume(i):<40} | {obtenerPrecio(i):>10.2f} |")

    print("+--------+------------------------------------------+------------+")
    print(f"{totalProductos + 1}. Ver o editar pedido actual")
    print("0. Finalizar compra")


def editarPedido(cantidades):
    producto = 0
    accion = 0
    nuevaCantidad = 0
    nuevoProducto = 0
    totalUnidades = 0

    while True:
        totalUnidades = 0

        print("\n================ PEDIDO ACTUAL ================")

        # Mostrar solo los perfumes que estan en el pedido
        for i in range(0, totalProductos):
            if cantidades[i] > 0:
                print(
                    f"{i + 1}. {obtenerPerfume(i + 1)} | Cantidad: {cantidades[i]} | Importe: RD$ {cantidades[i] * obtenerPrecio(i + 1):.2f}")

                totalUnidades += cantidades[i]

        if totalUnidades == 0:
            print("No hay productos en el pedido.")

            return

        print("\nSeleccione el numero del perfume a corregir (0 para volver): ",
              end="", flush=True)
        producto = int(leer_palabra())

        # Solo se pueden editar productos que ya fueron agregados
        while ((producto < 0) or (producto > totalProductos)) or ((producto != 0) and (cantidades[producto - 1] == 0)):
            print("Opcion invalida. Seleccione un perfume del pedido: ",
                  end="", flush=True)
            producto = int(leer_palabra())

        if producto != 0:
            print("\n1. Cambiar cantidad")
            print("2. Quitar perfume del pedido")
            print("3. Cambiar por otro perfume")
            print("0. Volver al pedido")
            print("Seleccione una opcion: ", end="", flush=True)
            accion = int(leer_palabra())

            while (accion < 0) or (accion > 3):
                print("Opcion invalida. Seleccione del 0 al 3: ",
                      end="", flush=True)
                accion = int(leer_palabra())

            if accion == 1:
                print("Introduzca la nueva cantidad (0 para quitarlo): ",
                      end="", flush=True)
                nuevaCantidad = int(leer_palabra())

                while nuevaCantidad < 0:
                    print("Cantidad invalida. Introduzca 0 o mas: ",
                          end="", flush=True)
                    nuevaCantidad = int(leer_palabra())

                # Reemplaza la cantidad anterior, no la acumula
                cantidades[producto - 1] = nuevaCantidad

                print("Cantidad actualizada.")
            elif accion == 2:
                # Quitar el perfume no modifica el archivo menu.txt
                cantidades[producto - 1] = 0

                print("Perfume quitado del pedido.")
            elif accion == 3:
                print("\nSeleccione el perfume correcto:")

                for i in range(1, totalProductos + 1):
                    print(f"{i}. {obtenerPerfume(i)} | RD$ {obtenerPrecio(i):.2f}")

                print("Nuevo perfume: ", end="", flush=True)
                nuevoProducto = int(leer_palabra())

                while ((nuevoProducto < 1) or (nuevoProducto > totalProductos)) or (nuevoProducto == producto):
                    print("Seleccione otro perfume valido: ", end="", flush=True)
                    nuevoProducto = int(leer_palabra())

                # Trasladar todas las unidades al perfume correcto
                cantidades[nuevoProducto - 1] += cantidades[producto - 1]
                cantidades[producto - 1] = 0

                print("Perfume cambiado correctamente.")

        if producto == 0:
            break


def obtenerPerfume(opcion):
    if (opcion >= 1) and (opcion <= totalProductos):
        return nombresPerfumes[opcion - 1]

    return "Perfume no encontrado"


def obtenerPrecio(opcion):
    if (opcion >= 1) and (opcion <= totalProductos):
        return preciosPerfumes[opcion - 1]

    return 0


def calcularITBIS(subtotal):
    itbis = 0.0
    itbis = subtotal * 0.18

    return itbis


def calcularTotalVenta(cantidades):
    subtotal = 0

    for i in range(0, totalProductos):
        subtotal += cantidades[i] * obtenerPrecio(i + 1)

    return subtotal + calcularITBIS(subtotal)


def obtenerFecha():
    return datetime.date.today().strftime("%d/%m/%Y")


def obtenerNumeroRecibo():
    archivo = abrir_r("ventas.txt")

    ultimoRecibo = 0
    numero = 0
    linea = ""

    if archivo is not None:
        # Saltar la primera linea de titulos y la linea separadora
        linea = (leer_linea(archivo) or "")
        linea = (leer_linea(archivo) or "")

        # Leer el primer numero de cada fila
        while True:
            datoValido8 = True

            try:
                numero = int(palabra_archivo(archivo))
            except (ValueError, EOFError, StopIteration):
                datoValido8 = False

            if not datoValido8:
                break

            linea = (leer_linea(archivo) or "")

            if numero > ultimoRecibo:
                ultimoRecibo = numero

        if archivo is not None:
            archivo.close()

    return ultimoRecibo + 1


def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):
    archivoVacio = True
    primeraLinea = ""

    # Verificar si ya existen registros para no repetir los titulos
    lectura = abrir_r("ventas.txt")

    if lectura is not None:
        lineaLeida9 = leer_linea(lectura)

        if lineaLeida9 is not None:
            primeraLinea = lineaLeida9

        if lineaLeida9 is not None:
            archivoVacio = False

        if lectura is not None:
            lectura.close()

    # Abrir en modo agregar para conservar las ventas anteriores
    archivo = abrir_a("ventas.txt")

    if archivo is None:
        print("Error al abrir el archivo ventas.txt")

        return False

    # Escribir titulos solamente cuando el archivo esta vacio
    if archivoVacio:
        archivo.write(
            f"{"Recibo":<12}{"Usuario (perfil)":<27}{"Nombre del cliente":<30}{"Fecha":<14}Total con ITBIS\n")
        archivo.write(
            "------------------------------------------------------------------------------------------\n")

    # Usuario y perfil ocupan una misma columna
    usuarioPerfil = usuarioActivo + " (" + perfilActivo + ")"

    archivo.write(
        f"{numeroRecibo:<12}{usuarioPerfil:<27}{nombreCliente:<30}{fecha:<14}{totalVenta:.2f}\n")

    guardado = archivo is not None

    if archivo is not None:
        archivo.close()

    if not guardado:
        print("Error al guardar la venta en ventas.txt")

        return False

    print(f"\nVenta No. {numeroRecibo} registrada en ventas.txt")

    return True


def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):
    subtotal = 0
    itbis = 0.0
    totalGeneral = 0.0
    importe = 0.0
    totalUnidades = 0

    print("\n\n========================================================================")
    print("                       ACCESORIOS MASHIAJ")
    print("                         FACTURA DE COMPRA")
    print("========================================================================")

    # Mostrar el numero de recibo, fecha, usuario y perfil
    print(f"Numero de recibo: {numeroRecibo}")
    print(f"Fecha: {fecha}")
    print(f"Usuario: {usuarioActivo}")
    print(f"Perfil: {perfilActivo}")

    # Mostrar los datos del cliente en la factura de pantalla
    print(f"Nombre del cliente: {nombreCliente}")
    print(f"Numero de telefono: {telefonoCliente}")
    print()
    print(f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}")
    print("------------------------------------------------------------------------")

    # Recorrer los productos del menu
    for i in range(0, totalProductos):
        # Mostrar solamente los perfumes comprados
        if cantidades[i] > 0:
            importe = cantidades[i] * obtenerPrecio(i + 1)
            print(
                f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}")

            subtotal += importe
            totalUnidades += cantidades[i]

    # Llamar la funcion que calcula el ITBIS
    itbis = calcularITBIS(subtotal)

    # Calcular el total general
    totalGeneral = subtotal + itbis

    print("------------------------------------------------------------------------")
    print(f"Total de unidades: {totalUnidades}")
    print(f"Subtotal: RD$ {subtotal:.2f}")
    print(f"ITBIS (18%): RD$ {itbis:.2f}")
    print("------------------------------------------------------------------------")
    print(f"TOTAL GENERAL: RD$ {totalGeneral:.2f}")
    print("========================================================================")
    print("Gracias por comprar en Accesorios Mashiaj.")


def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):
    # Abrir el archivo en modo salida
    archivo = abrir_w("recibo.txt")

    # Validar que el archivo se haya abierto
    if archivo is None:
        print("Error al abrir el archivo recibo.txt")

        return

    subtotal = 0
    itbis = 0.0
    totalGeneral = 0.0
    importe = 0.0
    totalUnidades = 0

    # Escribir el encabezado del recibo
    archivo.write(
        "\n\n===============================================================\n")
    archivo.write("                       ACCESORIOS MASHIAJ\n")
    archivo.write("                         FACTURA DE COMPRA\n")
    archivo.write(
        "===============================================================\n")

    # Escribir el numero de recibo, fecha, usuario y perfil
    archivo.write(f"Numero de recibo: {numeroRecibo}\n")
    archivo.write(f"Fecha: {fecha}\n")
    archivo.write(f"Usuario: {usuarioActivo}\n")
    archivo.write(f"Perfil: {perfilActivo}\n")

    # Escribir los datos del cliente en el recibo
    archivo.write(f"Nombre del cliente: {nombreCliente}\n")
    archivo.write(f"Numero de telefono: {telefonoCliente}\n")
    archivo.write("\n")
    archivo.write(
        f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}\n")
    archivo.write(
        "------------------------------------------------------------------------\n")

    # Recorrer los productos del menu
    for i in range(0, totalProductos):
        # Mostrar solamente los perfumes comprados
        if cantidades[i] > 0:
            importe = cantidades[i] * obtenerPrecio(i + 1)
            archivo.write(
                f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}\n")

            subtotal += importe
            totalUnidades += cantidades[i]

    # Llamar la funcion que calcula el ITBIS
    itbis = calcularITBIS(subtotal)

    # Calcular el total general
    totalGeneral = subtotal + itbis

    archivo.write(
        "------------------------------------------------------------------------\n")
    archivo.write(f"Total de unidades: {totalUnidades}\n")
    archivo.write(f"Subtotal: RD$ {subtotal:.2f}\n")
    archivo.write(f"ITBIS (18%): RD$ {itbis:.2f}\n")
    archivo.write(
        "------------------------------------------------------------------------\n")
    archivo.write(f"TOTAL GENERAL: RD$ {totalGeneral:.2f}\n")
    archivo.write(
        "===============================================================\n")
    archivo.write("Gracias por comprar en Accesorios Mashiaj.\n")

    # Cerrar el archivo
    if archivo is not None:
        archivo.close()

    print("\nFactura guardada en recibo.txt")


def guardarCliente(nombreCliente, telefonoCliente):
    # Abrir el archivo cliente.txt en modo agregar
    archivo = abrir_a("cliente.txt")

    # Validar que el archivo se haya abierto
    if archivo is None:
        print("Error al abrir el archivo cliente.txt")

        return

    # Escribir los datos del cliente
    archivo.write("DATOS DEL CLIENTE\n")
    archivo.write(f"Nombre: {nombreCliente}\n")
    archivo.write(f"Telefono: {telefonoCliente}\n\n")

    # Cerrar el archivo
    if archivo is not None:
        archivo.close()

    print("\nDatos del cliente guardados en cliente.txt")


# Conserva el separador de la última palabra para los ejemplos que luego leen una línea.
pendiente = ""


def leer_caracter():
    global pendiente

    if pendiente:
        caracter, pendiente = pendiente, ""

        return caracter

    return sys.stdin.read(1)


def leer_letra():
    caracter = leer_caracter()

    while caracter and caracter.isspace():
        caracter = leer_caracter()

    if not caracter:
        raise EOFError("Se esperaba otro dato")

    return caracter


def leer_palabra():
    global pendiente
    palabra = leer_letra()
    caracter = leer_caracter()

    while caracter and not caracter.isspace():
        palabra += caracter

        caracter = leer_caracter()

    pendiente = caracter

    return palabra


def leer_linea_consola():
    inicial = leer_caracter()

    if inicial in ("", "\n"):
        return ""

    return inicial + sys.stdin.readline().rstrip("\n")


def descartar_linea():
    leer_linea_consola()


def leer_linea(archivo):
    linea = archivo.readline() if archivo is not None else ""

    return linea.rstrip("\n") if linea else None


def palabra_archivo(archivo):
    letra = archivo.read(1)

    while letra and letra.isspace():
        letra = archivo.read(1)

    if not letra:
        raise EOFError

    palabra = letra

    while True:
        posicion = archivo.tell()
        letra = archivo.read(1)

        if not letra or letra.isspace():
            archivo.seek(posicion)

            return palabra

        palabra += letra


def abrir_r(nombre):
    try:
        return open(nombre, "r", encoding="utf-8")
    except OSError:
        return None


def abrir_w(nombre):
    try:
        return open(nombre, "w", encoding="utf-8")
    except OSError:
        return None


def abrir_a(nombre):
    try:
        return open(nombre, "a", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
