# SIMULACRO 15 - PROVEEDORES. CAMBIO PRINCIPAL: El Dueno registra, lista y busca proveedores en proveedores.txt. Basado en Accesorios Mashiaj - Etapa 6.
import sys
import datetime

MAX_PRODUCTOS = 20
nombresPerfumes = [""] * MAX_PRODUCTOS
preciosPerfumes = [0.0] * MAX_PRODUCTOS
totalProductos = 0
usuarioActivo = ""
perfilActivo = ""


def main():
    lecturaCorrecta = True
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

    # NUEVO: menu de proveedores solamente para el Dueno.
    if perfilActivo == "Dueno":
        inicial = 0

        print("\n1. Realizar venta")
        print("2. Administrar proveedores")
        print("Seleccione: ", end="", flush=True)

        lecturaCorrecta = True

        try:
            inicial = int(leer_palabra())
        except (EOFError, StopIteration, ValueError):
            lecturaCorrecta = False

        while ((not lecturaCorrecta) or (inicial < 1)) or (inicial > 2):
            descartar_linea()
            print("Seleccione 1 o 2: ", end="", flush=True)

            lecturaCorrecta = True

            try:
                inicial = int(leer_palabra())
            except (EOFError, StopIteration, ValueError):
                lecturaCorrecta = False

        if inicial == 2:
            administrarProveedores()

            return 0

    # Mostrar quien esta atendiendo la venta
    print(f"Usuario: {usuarioActivo}")
    print(f"Perfil: {perfilActivo}")

    while True:
        mostrarMenu()
        print(
            f"\nSeleccione una opcion (0-{totalProductos}): ", end="", flush=True)

        lecturaCorrecta = True

        try:
            opcion = int(leer_palabra())
        except (EOFError, StopIteration, ValueError):
            lecturaCorrecta = False

        # Validar la opcion
        while (opcion < 0) or (opcion > totalProductos):
            print(
                f"Opcion invalida. Seleccione del 0 al {totalProductos}: ", end="", flush=True)

            lecturaCorrecta = True

            try:
                opcion = int(leer_palabra())
            except (EOFError, StopIteration, ValueError):
                lecturaCorrecta = False

        if opcion != 0:
            print(f"\nPerfume seleccionado: {obtenerPerfume(opcion)}")
            print(f"Precio: RD$ {obtenerPrecio(opcion):.2f}")
            print("Cantidad que desea comprar: ", end="", flush=True)

            lecturaCorrecta = True

            try:
                cantidad = int(leer_palabra())
            except (EOFError, StopIteration, ValueError):
                lecturaCorrecta = False

            # Validar la cantidad
            while cantidad <= 0:
                print(
                    "Cantidad invalida. Introduzca una cantidad mayor que 0: ", end="", flush=True)

                lecturaCorrecta = True

                try:
                    cantidad = int(leer_palabra())
                except (EOFError, StopIteration, ValueError):
                    lecturaCorrecta = False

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
    print("0. Finalizar compra")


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


def existeCodigoProveedor(codigo):
    archivo = abrir_r("proveedores.txt")

    if archivo is None:
        return False

    codigoGuardado = 0
    nombre = ""
    telefono = ""
    producto = ""
    ciudad = ""
    separador = ""

    while True:
        datoValido10 = True

        try:
            codigoGuardado = int(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido10 = False

        if not datoValido10:
            break

        archivo.readline()
        lineaLeida11 = leer_linea(archivo)

        if lineaLeida11 is not None:
            nombre = lineaLeida11

        condicion13 = not (lineaLeida11 is not None)

        if not condicion13:
            lineaLeida12 = leer_linea(archivo)

            if lineaLeida12 is not None:
                telefono = lineaLeida12

            condicion13 = not (lineaLeida12 is not None)

        condicion15 = condicion13

        if not condicion15:
            lineaLeida14 = leer_linea(archivo)

            if lineaLeida14 is not None:
                producto = lineaLeida14

            condicion15 = not (lineaLeida14 is not None)

        condicion17 = condicion15

        if not condicion17:
            lineaLeida16 = leer_linea(archivo)

            if lineaLeida16 is not None:
                ciudad = lineaLeida16

            condicion17 = not (lineaLeida16 is not None)

        if condicion17:
            break

        separador = (leer_linea(archivo) or "")

        if codigo == codigoGuardado:
            if archivo is not None:
                archivo.close()

            return True

    if archivo is not None:
        archivo.close()

    return False


def listarProveedores():
    archivo = abrir_r("proveedores.txt")

    if archivo is None:
        print("No hay proveedores.")

        return

    codigo = 0
    nombre = ""
    telefono = ""
    producto = ""
    ciudad = ""
    separador = ""

    while True:
        datoValido18 = True

        try:
            codigo = int(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido18 = False

        if not datoValido18:
            break

        archivo.readline()
        lineaLeida19 = leer_linea(archivo)

        if lineaLeida19 is not None:
            nombre = lineaLeida19

        condicion21 = not (lineaLeida19 is not None)

        if not condicion21:
            lineaLeida20 = leer_linea(archivo)

            if lineaLeida20 is not None:
                telefono = lineaLeida20

            condicion21 = not (lineaLeida20 is not None)

        condicion23 = condicion21

        if not condicion23:
            lineaLeida22 = leer_linea(archivo)

            if lineaLeida22 is not None:
                producto = lineaLeida22

            condicion23 = not (lineaLeida22 is not None)

        condicion25 = condicion23

        if not condicion25:
            lineaLeida24 = leer_linea(archivo)

            if lineaLeida24 is not None:
                ciudad = lineaLeida24

            condicion25 = not (lineaLeida24 is not None)

        if condicion25:
            break

        separador = (leer_linea(archivo) or "")
        print(
            f"Codigo: {codigo} | Nombre: {nombre} | Telefono: {telefono} | Producto: {producto} | Ciudad: {ciudad}")

    if archivo is not None:
        archivo.close()


def buscarProveedor():
    lecturaCorrecta = True
    codigoBuscado = 0

    print("Codigo que desea buscar: ", end="", flush=True)

    lecturaCorrecta = True

    try:
        codigoBuscado = int(leer_palabra())
    except (EOFError, StopIteration, ValueError):
        lecturaCorrecta = False

    while (not lecturaCorrecta) or (codigoBuscado <= 0):
        descartar_linea()
        print("Introduzca un codigo positivo: ", end="", flush=True)

        lecturaCorrecta = True

        try:
            codigoBuscado = int(leer_palabra())
        except (EOFError, StopIteration, ValueError):
            lecturaCorrecta = False

    archivo = abrir_r("proveedores.txt")

    if archivo is None:
        print("No hay proveedores.")

        return

    codigo = 0
    encontrado = False
    nombre = ""
    telefono = ""
    producto = ""
    ciudad = ""
    separador = ""

    while True:
        datoValido26 = True

        try:
            codigo = int(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido26 = False

        if not datoValido26:
            break

        archivo.readline()
        lineaLeida27 = leer_linea(archivo)

        if lineaLeida27 is not None:
            nombre = lineaLeida27

        condicion29 = not (lineaLeida27 is not None)

        if not condicion29:
            lineaLeida28 = leer_linea(archivo)

            if lineaLeida28 is not None:
                telefono = lineaLeida28

            condicion29 = not (lineaLeida28 is not None)

        condicion31 = condicion29

        if not condicion31:
            lineaLeida30 = leer_linea(archivo)

            if lineaLeida30 is not None:
                producto = lineaLeida30

            condicion31 = not (lineaLeida30 is not None)

        condicion33 = condicion31

        if not condicion33:
            lineaLeida32 = leer_linea(archivo)

            if lineaLeida32 is not None:
                ciudad = lineaLeida32

            condicion33 = not (lineaLeida32 is not None)

        if condicion33:
            break

        separador = (leer_linea(archivo) or "")

        if codigo == codigoBuscado:
            print(f"Proveedor encontrado: {nombre}")
            print(f"Telefono: {telefono}")
            print(f"Producto: {producto}")
            print(f"Ciudad: {ciudad}")

            encontrado = True

            break

    if archivo is not None:
        archivo.close()

    if not encontrado:
        print("No se encontro ese codigo.")


def administrarProveedores():
    lecturaCorrecta = True

    if perfilActivo != "Dueno":
        print("Acceso denegado.")

        return

    opcion = 0

    while True:
        print("\n===== PROVEEDORES =====")
        print("1. Registrar proveedor")
        print("2. Mostrar proveedores")
        print("3. Buscar proveedor")
        print("0. Salir")
        print("Opcion: ", end="", flush=True)

        lecturaCorrecta = True

        try:
            opcion = int(leer_palabra())
        except (EOFError, StopIteration, ValueError):
            lecturaCorrecta = False

        while ((not lecturaCorrecta) or (opcion < 0)) or (opcion > 3):
            descartar_linea()
            print("Opcion invalida: ", end="", flush=True)

            lecturaCorrecta = True

            try:
                opcion = int(leer_palabra())
            except (EOFError, StopIteration, ValueError):
                lecturaCorrecta = False

        if opcion == 1:
            codigo = 0

            print("Codigo numerico: ", end="", flush=True)

            lecturaCorrecta = True

            try:
                codigo = int(leer_palabra())
            except (EOFError, StopIteration, ValueError):
                lecturaCorrecta = False

            while (not lecturaCorrecta) or (codigo <= 0):
                descartar_linea()
                print("Codigo positivo: ", end="", flush=True)

                lecturaCorrecta = True

                try:
                    codigo = int(leer_palabra())
                except (EOFError, StopIteration, ValueError):
                    lecturaCorrecta = False

            if existeCodigoProveedor(codigo):
                print("Ese codigo ya fue registrado.")
                continue

            nombre = ""
            telefono = ""
            producto = ""
            ciudad = ""

            descartar_linea()
            print("Nombre: ", end="", flush=True)
            nombre = leer_linea_consola()
            print("Telefono: ", end="", flush=True)
            telefono = leer_linea_consola()
            print("Producto: ", end="", flush=True)
            producto = leer_linea_consola()
            print("Ciudad: ", end="", flush=True)
            ciudad = leer_linea_consola()

            if (((nombre == "") or (telefono == "")) or (producto == "")) or (ciudad == ""):
                print("No se permiten campos vacios.")
                continue

            archivo = abrir_a("proveedores.txt")

            if archivo is None:
                print("Error al guardar.")
                continue

            archivo.write(
                f"{codigo}\n{nombre}\n{telefono}\n{producto}\n{ciudad}\n\n")

            if archivo is not None:
                archivo.close()

            print("Proveedor registrado.")

        if opcion == 2:
            listarProveedores()

        if opcion == 3:
            buscarProveedor()

        if opcion == 0:
            break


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
