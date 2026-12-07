# vacation packages.
import sys
import struct
from dataclasses import dataclass, field


@dataclass
class Package1:
    num: int = 0
    beginners: int = 0
    advanced: int = 0
    needEquip: int = 0
    baseCharges: float = 0.0
    charges: float = 0.0
    instruction: float = 0.0
    equipment: float = 0.0
    discount: float = 0.0
    deposit: float = 0.0


@dataclass
class Package2:
    num: int = 0
    beginners: int = 0
    advanced: int = 0
    baseCharges: float = 0.0
    charges: float = 0.0
    instruction: float = 0.0
    discount: float = 0.0
    deposit: float = 0.0


@dataclass
class Package3:
    num: int = 0
    lodge1: int = 0
    lodge2: int = 0
    baseCharges: float = 0.0
    charges: float = 0.0
    discount: float = 0.0
    lodging: float = 0.0
    deposit: float = 0.0


@dataclass
class Package4:
    num: int = 0
    needEquip: int = 0
    baseCharges: float = 0.0
    charges: float = 0.0
    equipment: float = 0.0
    discount: float = 0.0
    deposit: float = 0.0


@dataclass
class Pack:
    climb: Package1 = field(default_factory=Package1)
    scuba: Package2 = field(default_factory=Package2)
    sky: Package3 = field(default_factory=Package3)
    spel: Package4 = field(default_factory=Package4)


@dataclass
class Reservation:
    packNum: int = 0

    packs: Pack = field(default_factory=Pack)


CLIMB_RATE = 350.0
SCUBA_RATE = 1000.0
SKY_DIVE_RATE = 400.0
CAVE_RATE = 700.0
CLIMB_INSTRUCT = 100.0
SCUBA_INSTRUCT = 100.0
DAILY_CAMP_RENTAL = 40.0
DAY_LODGE_1 = 65.0
DAY_LODGE_2 = 120.0


def main():
    selection = 0

    group = Reservation()

    file = None

    file = abrirReserva()

    while True:
        selection = menu()

        if selection == 1:
            climbing(group)
        elif selection == 2:
            scuba(group)
        elif selection == 3:
            skyDive(group)
        elif selection == 4:
            spelunk(group)
        elif selection == 5:
            showRes(file)
        elif selection == 6:
            print("Exiting program.\n\n", end="", flush=True)

        if selection < 5:
            displayInfo(group)
            saveInfo(group, file)

        if selection == 6:
            break

    if file is not None:
        file.close()

    return 0


def abrirReserva():
    file = None
    SIZE = 256
    fileName = ""

    print("File name: ", end="", flush=True)
    fileName = leer_linea_consola()[:SIZE - 1]
    file = abrir_binario(fileName, "r+")

    if file is None:
        print(f"Creating {fileName}...\n", end="", flush=True)

        # Create the file.
        file = abrir_binario(fileName, "w")

        # Close the file.
        if file is not None:
            file.close()

        # Reopen the file for input and output.
        file = abrir_binario(fileName, "r+")

    return file


def saveInfo(group, file):
    yorN = ""

    print("Do you want to save this data? (Y/N) ", end="", flush=True)
    yorN = leer_letra()
    yorN = yorN.upper()

    # Validate input
    while (yorN != 'Y') and (yorN != 'N'):
        print("Please enter Y or N\n", end="", flush=True)
        yorN = leer_letra()
        yorN = yorN.upper()

    # Save the data.
    if yorN == 'Y':
        print("Saving reservation data.\n", end="", flush=True)
        escribirReservation(file, group)

        if file is None:
            print("Could not write to file!\n", end="", flush=True)


def menu():
    choice = 0

    print("High Adventure Travel Agency\n", end="", flush=True)
    print("----------------------------\n", end="", flush=True)
    print("1) Devil's Courthouse Adventure Weekend\n", end="", flush=True)
    print("2) Scuba Bahama\n", end="", flush=True)
    print("3) Sky Dive Colorado\n", end="", flush=True)
    print("4) Barron Cliff Spelunk\n", end="", flush=True)
    print("5) Show Booked Reservations\n", end="", flush=True)
    print("6) Exit Program\n\n", end="", flush=True)
    print("Enter 1, 2, 3, 4, 5, or 6: ", end="", flush=True)
    choice = int(leer_palabra())

    while (choice < 1) or (choice > 6):
        print("Invalid Selection\n", end="", flush=True)
        choice = int(leer_palabra())

    return choice


def climbing(group):
    group.packNum = 1

    print("\nDevil's Courthouse Adventure Weekend\n", end="", flush=True)
    print("------------------------------------\n", end="", flush=True)
    print("How many will be going who need an instructor? ", end="", flush=True)
    group.packs.climb.beginners = int(leer_palabra())
    print("How many advanced climbers will be going? ", end="", flush=True)
    group.packs.climb.advanced = int(leer_palabra())

    group.packs.climb.num = group.packs.climb.beginners + group.packs.climb.advanced

    print("How many will rent camping equipment? ", end="", flush=True)
    group.packs.climb.needEquip = int(leer_palabra())

    # Calculate base charges.
    group.packs.climb.baseCharges = group.packs.climb.num * CLIMB_RATE
    group.packs.climb.charges = group.packs.climb.baseCharges

    # Calculate 10% discount for 5 or more.
    if group.packs.climb.num > 4:
        group.packs.climb.discount = group.packs.climb.charges * .1
        group.packs.climb.charges -= group.packs.climb.discount
    else:
        group.packs.climb.discount = 0

    # Add cost of instruction.
    group.packs.climb.instruction = group.packs.climb.beginners * CLIMB_INSTRUCT
    group.packs.climb.charges += group.packs.climb.instruction

    # Add cost of camping equipment rental
    group.packs.climb.equipment = group.packs.climb.needEquip * DAILY_CAMP_RENTAL * 4
    group.packs.climb.charges += group.packs.climb.equipment

    # Calculate required deposit.
    group.packs.climb.deposit = group.packs.climb.charges / 2.0


def scuba(group):
    group.packNum = 2

    print("\nScuba Bahama\n", end="", flush=True)
    print("------------------------------------\n", end="", flush=True)
    print("How many will be going who need an instructor? ", end="", flush=True)
    group.packs.scuba.beginners = int(leer_palabra())
    print("How many advanced scuba divers will be going? ", end="", flush=True)
    group.packs.scuba.advanced = int(leer_palabra())

    group.packs.scuba.num = group.packs.scuba.beginners + group.packs.scuba.advanced

    # Calculate base charges.
    group.packs.scuba.baseCharges = group.packs.scuba.num * SCUBA_RATE
    group.packs.scuba.charges = group.packs.scuba.baseCharges

    # Calculate 10% discount for 5 or more.
    if group.packs.scuba.num > 4:
        group.packs.scuba.discount = group.packs.scuba.charges * .1
        group.packs.scuba.charges -= group.packs.scuba.discount
    else:
        group.packs.scuba.discount = 0

    # Add cost of instruction.
    group.packs.scuba.instruction = group.packs.scuba.beginners * SCUBA_INSTRUCT
    group.packs.scuba.charges += group.packs.scuba.instruction

    # Calculate required deposit.
    group.packs.scuba.deposit = group.packs.scuba.charges / 2.0


def skyDive(group):
    group.packNum = 3

    print("\nSky Dive Colorado\n", end="", flush=True)
    print("------------------------------------\n", end="", flush=True)
    print("How many will be going? ", end="", flush=True)
    group.packs.sky.num = int(leer_palabra())

    # Calculate base charges.
    group.packs.sky.baseCharges = group.packs.sky.num * SKY_DIVE_RATE
    group.packs.sky.charges = group.packs.sky.baseCharges

    # Calculate 10% discount for 5 or more.
    if group.packs.sky.num > 4:
        group.packs.sky.discount = group.packs.sky.charges * .1
        group.packs.sky.charges -= group.packs.sky.discount
    else:
        group.packs.sky.discount = 0

    # Calculate lodging costs.
    print("How may will stay at Wilderness Lodge? ", end="", flush=True)
    group.packs.sky.lodge1 = int(leer_palabra())
    print("How many will stay at Luxury Inn? ", end="", flush=True)
    group.packs.sky.lodge2 = int(leer_palabra())

    group.packs.sky.lodging = (
        group.packs.sky.lodge1 * DAY_LODGE_1) + (group.packs.sky.lodge2 * DAY_LODGE_2)
    group.packs.sky.charges += group.packs.sky.lodging

    # Calculate required deposit.
    group.packs.sky.deposit = group.packs.sky.charges / 2.0


def spelunk(group):
    group.packNum = 4

    print("\nBarron Cliff spelunk Weekend\n", end="", flush=True)
    print("------------------------------------\n", end="", flush=True)
    print("How many will be going? ", end="", flush=True)
    group.packs.spel.num = int(leer_palabra())
    print("How many will rent camping equipment? ", end="", flush=True)
    group.packs.spel.needEquip = int(leer_palabra())

    # Calculate base charges.
    group.packs.spel.baseCharges = group.packs.spel.num * CAVE_RATE
    group.packs.spel.charges = group.packs.spel.baseCharges

    # Calculate 10% discount for 5 or more.
    if group.packs.spel.num > 4:
        group.packs.spel.discount = group.packs.spel.charges * .1
        group.packs.spel.charges -= group.packs.spel.discount
    else:
        group.packs.spel.discount = 0

    # Add cost of camping equipment rental
    group.packs.spel.equipment = group.packs.spel.needEquip * DAILY_CAMP_RENTAL * 4
    group.packs.spel.charges += group.packs.spel.equipment

    # Calculate required deposit.
    group.packs.spel.deposit = group.packs.spel.charges / 2.0


def displayInfo(group):
    if group.packNum == 1:
        displayPack1(group)
    elif group.packNum == 2:
        displayPack2(group)
    elif group.packNum == 3:
        displayPack3(group)
    elif group.packNum == 4:
        displayPack4(group)
    else:
        print("ERROR: Invalid package number.\n", end="", flush=True)


def displayPack1(group):
    print("Package: Devil's Courthouse Adventure Weekend\n", end="", flush=True)
    print(f"Number in party:  {group.packs.climb.num}")
    print(f"Base charges: ${group.packs.climb.baseCharges:.2f}")
    print(f"Instruction cost: ${group.packs.climb.instruction:.2f}")
    print(f"Equipment rental: ${group.packs.climb.equipment:.2f}")
    print(f"Discount: ${group.packs.climb.discount:.2f}")
    print(f"Total charges: ${group.packs.climb.charges:.2f}")
    print(f"Required deposit: ${group.packs.climb.deposit:.2f}\n")


def displayPack2(group):
    print("Package: Scuba Bahama\n", end="", flush=True)
    print(f"Number in party:  {group.packs.scuba.num}")
    print(f"Base charges: ${group.packs.scuba.baseCharges:.2f}")
    print(f"Instruction cost: ${group.packs.scuba.instruction:.2f}")
    print(f"Discount: ${group.packs.scuba.discount:.2f}")
    print(f"Total charges: ${group.packs.scuba.charges:.2f}")
    print(f"Required deposit: ${group.packs.scuba.deposit:.2f}\n")


def displayPack3(group):
    print("Package: Sky Dive Colorado\n", end="", flush=True)
    print(f"Number in party:  {group.packs.sky.num}")
    print(f"Base charges: ${group.packs.sky.baseCharges:.2f}")
    print(f"Lodging: ${group.packs.sky.lodging:.2f}")
    print(f"Discount: ${group.packs.sky.discount:.2f}")
    print(f"Total charges: ${group.packs.sky.charges:.2f}")
    print(f"Required deposit: ${group.packs.sky.deposit:.2f}\n")


def displayPack4(group):
    print("Package: Barron Cliff Spelunk\n", end="", flush=True)
    print(f"Number in party:  {group.packs.spel.num}")
    print(f"Base charges: ${group.packs.spel.baseCharges:.2f}")
    print(f"Equipment rental: ${group.packs.spel.equipment:.2f}")
    print(f"Discount: ${group.packs.spel.discount:.2f}")
    print(f"Total charges: ${group.packs.spel.charges:.2f}")
    print(f"Required deposit: ${group.packs.spel.deposit:.2f}\n")


def showRes(file):
    temp = Reservation()

    skip = ""

    file.seek(0, 0)

    # Go to beginning of file.
    registroLeido0 = leerReservation(file)

    finfile = registroLeido0 is None

    if registroLeido0 is not None:
        temp = registroLeido0

    while not finfile:
        displayInfo(temp)
        print("Type a character and press Enter to continue:", end="", flush=True)
        skip = leer_palabra()
        registroLeido1 = leerReservation(file)

        finfile = registroLeido1 is None

        if registroLeido1 is not None:
            temp = registroLeido1

    if file is None:
        pass

    # Clear any error state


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


def abrir_binario(nombre, modo):
    try:
        return open(nombre, modo + "b")
    except OSError:
        return None


def leerReservation(archivo):
    bloque = archivo.read(72) if archivo is not None else b""

    if len(bloque) != 72:
        return None

    dato = Reservation()
    dato.packNum = struct.unpack_from("<i", bloque)[0]

    if dato.packNum == 1:
        campos = struct.unpack("<i4xiiiidddddd", bloque)

        dato.packs.climb.num = campos[1]
        dato.packs.climb.beginners = campos[2]
        dato.packs.climb.advanced = campos[3]
        dato.packs.climb.needEquip = campos[4]
        dato.packs.climb.baseCharges = campos[5]
        dato.packs.climb.charges = campos[6]
        dato.packs.climb.instruction = campos[7]
        dato.packs.climb.equipment = campos[8]
        dato.packs.climb.discount = campos[9]
        dato.packs.climb.deposit = campos[10]

    if dato.packNum == 2:
        campos = struct.unpack("<i4xiii4xddddd8x", bloque)

        dato.packs.scuba.num = campos[1]
        dato.packs.scuba.beginners = campos[2]
        dato.packs.scuba.advanced = campos[3]
        dato.packs.scuba.baseCharges = campos[4]
        dato.packs.scuba.charges = campos[5]
        dato.packs.scuba.instruction = campos[6]
        dato.packs.scuba.discount = campos[7]
        dato.packs.scuba.deposit = campos[8]

    if dato.packNum == 3:
        campos = struct.unpack("<i4xiii4xddddd8x", bloque)

        dato.packs.sky.num = campos[1]
        dato.packs.sky.lodge1 = campos[2]
        dato.packs.sky.lodge2 = campos[3]
        dato.packs.sky.baseCharges = campos[4]
        dato.packs.sky.charges = campos[5]
        dato.packs.sky.discount = campos[6]
        dato.packs.sky.lodging = campos[7]
        dato.packs.sky.deposit = campos[8]

    if dato.packNum == 4:
        campos = struct.unpack("<i4xiiddddd16x", bloque)

        dato.packs.spel.num = campos[1]
        dato.packs.spel.needEquip = campos[2]
        dato.packs.spel.baseCharges = campos[3]
        dato.packs.spel.charges = campos[4]
        dato.packs.spel.equipment = campos[5]
        dato.packs.spel.discount = campos[6]
        dato.packs.spel.deposit = campos[7]

    return dato


def escribirReservation(archivo, dato):
    if dato.packNum == 1:
        archivo.write(struct.pack("<i4xiiiidddddd", dato.packNum, dato.packs.climb.num, dato.packs.climb.beginners, dato.packs.climb.advanced, dato.packs.climb.needEquip,
                      dato.packs.climb.baseCharges, dato.packs.climb.charges, dato.packs.climb.instruction, dato.packs.climb.equipment, dato.packs.climb.discount, dato.packs.climb.deposit))

    if dato.packNum == 2:
        archivo.write(struct.pack("<i4xiii4xddddd8x", dato.packNum, dato.packs.scuba.num, dato.packs.scuba.beginners, dato.packs.scuba.advanced,
                      dato.packs.scuba.baseCharges, dato.packs.scuba.charges, dato.packs.scuba.instruction, dato.packs.scuba.discount, dato.packs.scuba.deposit))

    if dato.packNum == 3:
        archivo.write(struct.pack("<i4xiii4xddddd8x", dato.packNum, dato.packs.sky.num, dato.packs.sky.lodge1, dato.packs.sky.lodge2,
                      dato.packs.sky.baseCharges, dato.packs.sky.charges, dato.packs.sky.discount, dato.packs.sky.lodging, dato.packs.sky.deposit))

    if dato.packNum == 4:
        archivo.write(struct.pack("<i4xiiddddd16x", dato.packNum, dato.packs.spel.num, dato.packs.spel.needEquip, dato.packs.spel.baseCharges,
                      dato.packs.spel.charges, dato.packs.spel.equipment, dato.packs.spel.discount, dato.packs.spel.deposit))


if __name__ == "__main__":
    raise SystemExit(main())
