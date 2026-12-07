// vacation packages.
using System.IO;
using System;

class Programa
{
    class Package1
    {
        public int num = 0;
        public int beginners = 0;
        public int advanced = 0;
        public int needEquip = 0;
        public double baseCharges = 0;
        public double charges = 0;
        public double instruction = 0;
        public double equipment = 0;
        public double discount = 0;
        public double deposit = 0;
    }

    class Package2
    {
        public int num = 0;
        public int beginners = 0;
        public int advanced = 0;
        public double baseCharges = 0;
        public double charges = 0;
        public double instruction = 0;
        public double discount = 0;
        public double deposit = 0;
    }

    class Package3
    {
        public int num = 0;
        public int lodge1 = 0;
        public int lodge2 = 0;
        public double baseCharges = 0;
        public double charges = 0;
        public double discount = 0;
        public double lodging = 0;
        public double deposit = 0;
    }

    class Package4
    {
        public int num = 0;
        public int needEquip = 0;
        public double baseCharges = 0;
        public double charges = 0;
        public double equipment = 0;
        public double discount = 0;
        public double deposit = 0;
    }

    class Pack
    {
        public Package1 climb = new();
        public Package2 scuba = new();
        public Package3 sky = new();
        public Package4 spel = new();
    }

    class Reservation
    {
        public int packNum = 0;
        public Pack packs = new();
    }

    const double CLIMB_RATE = 350.0;
    const double SCUBA_RATE = 1000.0;
    const double SKY_DIVE_RATE = 400.0;
    const double CAVE_RATE = 700.0;
    const double CLIMB_INSTRUCT = 100.0;
    const double SCUBA_INSTRUCT = 100.0;
    const double DAILY_CAMP_RENTAL = 40.0;
    const double DAY_LODGE_1 = 65.0;
    const double DAY_LODGE_2 = 120.0;

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int selection = 0;
        Reservation group = new();
        FileStream? file = null;

        file = abrirReserva();

        do
        {
            selection = menu();

            if (selection == 1)
            {
                climbing(group);
            }
            else if (selection == 2)
            {
                scuba(group);
            }
            else if (selection == 3)
            {
                skyDive(group);
            }
            else if (selection == 4)
            {
                spelunk(group);
            }
            else if (selection == 5)
            {
                showRes(file);
            }
            else if (selection == 6)
            {
                Console.Write("Exiting program.\n\n");
            }

            if (selection < 5)
            {
                displayInfo(group);
                saveInfo(group, file);
            }
        }
        while (selection != 6);

        file?.Dispose();

        return 0;
    }

    static FileStream? abrirReserva()
    {
        FileStream? file = null;
        const int SIZE = 256;
        string fileName = "";

        Console.Write("File name: ");
        fileName = (Console.ReadLine() ?? "");

        if (fileName.Length >= SIZE)
            fileName = fileName[..(SIZE - 1)];

        file = AbrirBinario(fileName, "r+");

        if (file == null)
        {
            Console.Write($"Creating {fileName}...\n");

            // Create the file.
            file = AbrirBinario(fileName, "w");

            // Close the file.
            file?.Dispose();

            // Reopen the file for input and output.
            file = AbrirBinario(fileName, "r+");
        }

        return file;
    }

    static void saveInfo(Reservation group, FileStream? file)
    {
        char yorN = '\0';

        Console.Write("Do you want to save this data? (Y/N) ");
        yorN = LeerLetra();

        yorN = char.ToUpperInvariant(yorN);

        // Validate input
        while ((yorN != 'Y') && (yorN != 'N'))
        {
            Console.Write("Please enter Y or N\n");
            yorN = LeerLetra();

            yorN = char.ToUpperInvariant(yorN);
        }

        // Save the data.
        if (yorN == 'Y')
        {
            Console.Write("Saving reservation data.\n");
            EscribirReservation(file, group);

            if (file == null)
            {
                Console.Write("Could not write to file!\n");
            }
        }
    }

    static int menu()
    {
        int choice = 0;

        Console.Write("High Adventure Travel Agency\n");
        Console.Write("----------------------------\n");
        Console.Write("1) Devil's Courthouse Adventure Weekend\n");
        Console.Write("2) Scuba Bahama\n");
        Console.Write("3) Sky Dive Colorado\n");
        Console.Write("4) Barron Cliff Spelunk\n");
        Console.Write("5) Show Booked Reservations\n");
        Console.Write("6) Exit Program\n\n");
        Console.Write("Enter 1, 2, 3, 4, 5, or 6: ");
        choice = int.Parse(LeerPalabra());

        while ((choice < 1) || (choice > 6))
        {
            Console.Write("Invalid Selection\n");
            choice = int.Parse(LeerPalabra());
        }

        return choice;
    }

    static void climbing(Reservation group)
    {
        group.packNum = 1;

        Console.Write("\nDevil's Courthouse Adventure Weekend\n");
        Console.Write("------------------------------------\n");
        Console.Write("How many will be going who need an instructor? ");
        group.packs.climb.beginners = int.Parse(LeerPalabra());
        Console.Write("How many advanced climbers will be going? ");
        group.packs.climb.advanced = int.Parse(LeerPalabra());

        group.packs.climb.num = group.packs.climb.beginners + group.packs.climb.advanced;

        Console.Write("How many will rent camping equipment? ");
        group.packs.climb.needEquip = int.Parse(LeerPalabra());

        // Calculate base charges.
        group.packs.climb.baseCharges = group.packs.climb.num * CLIMB_RATE;
        group.packs.climb.charges = group.packs.climb.baseCharges;

        // Calculate 10% discount for 5 or more.
        if (group.packs.climb.num > 4)
        {
            group.packs.climb.discount = group.packs.climb.charges * .1;
            group.packs.climb.charges -= group.packs.climb.discount;
        }
        else
        {
            group.packs.climb.discount = 0;
        }

        // Add cost of instruction.
        group.packs.climb.instruction = group.packs.climb.beginners * CLIMB_INSTRUCT;
        group.packs.climb.charges += group.packs.climb.instruction;

        // Add cost of camping equipment rental
        group.packs.climb.equipment = group.packs.climb.needEquip * DAILY_CAMP_RENTAL * 4;
        group.packs.climb.charges += group.packs.climb.equipment;

        // Calculate required deposit.
        group.packs.climb.deposit = group.packs.climb.charges / 2.0;
    }

    static void scuba(Reservation group)
    {
        group.packNum = 2;

        Console.Write("\nScuba Bahama\n");
        Console.Write("------------------------------------\n");
        Console.Write("How many will be going who need an instructor? ");
        group.packs.scuba.beginners = int.Parse(LeerPalabra());
        Console.Write("How many advanced scuba divers will be going? ");
        group.packs.scuba.advanced = int.Parse(LeerPalabra());

        group.packs.scuba.num = group.packs.scuba.beginners + group.packs.scuba.advanced;

        // Calculate base charges.
        group.packs.scuba.baseCharges = group.packs.scuba.num * SCUBA_RATE;
        group.packs.scuba.charges = group.packs.scuba.baseCharges;

        // Calculate 10% discount for 5 or more.
        if (group.packs.scuba.num > 4)
        {
            group.packs.scuba.discount = group.packs.scuba.charges * .1;
            group.packs.scuba.charges -= group.packs.scuba.discount;
        }
        else
        {
            group.packs.scuba.discount = 0;
        }

        // Add cost of instruction.
        group.packs.scuba.instruction = group.packs.scuba.beginners * SCUBA_INSTRUCT;
        group.packs.scuba.charges += group.packs.scuba.instruction;

        // Calculate required deposit.
        group.packs.scuba.deposit = group.packs.scuba.charges / 2.0;
    }

    static void skyDive(Reservation group)
    {
        group.packNum = 3;

        Console.Write("\nSky Dive Colorado\n");
        Console.Write("------------------------------------\n");
        Console.Write("How many will be going? ");
        group.packs.sky.num = int.Parse(LeerPalabra());

        // Calculate base charges.
        group.packs.sky.baseCharges = group.packs.sky.num * SKY_DIVE_RATE;
        group.packs.sky.charges = group.packs.sky.baseCharges;

        // Calculate 10% discount for 5 or more.
        if (group.packs.sky.num > 4)
        {
            group.packs.sky.discount = group.packs.sky.charges * .1;
            group.packs.sky.charges -= group.packs.sky.discount;
        }
        else
        {
            group.packs.sky.discount = 0;
        }

        // Calculate lodging costs.
        Console.Write("How may will stay at Wilderness Lodge? ");
        group.packs.sky.lodge1 = int.Parse(LeerPalabra());
        Console.Write("How many will stay at Luxury Inn? ");
        group.packs.sky.lodge2 = int.Parse(LeerPalabra());

        group.packs.sky.lodging = (group.packs.sky.lodge1 * DAY_LODGE_1) + (group.packs.sky.lodge2 * DAY_LODGE_2);
        group.packs.sky.charges += group.packs.sky.lodging;

        // Calculate required deposit.
        group.packs.sky.deposit = group.packs.sky.charges / 2.0;
    }

    static void spelunk(Reservation group)
    {
        group.packNum = 4;

        Console.Write("\nBarron Cliff spelunk Weekend\n");
        Console.Write("------------------------------------\n");
        Console.Write("How many will be going? ");
        group.packs.spel.num = int.Parse(LeerPalabra());
        Console.Write("How many will rent camping equipment? ");
        group.packs.spel.needEquip = int.Parse(LeerPalabra());

        // Calculate base charges.
        group.packs.spel.baseCharges = group.packs.spel.num * CAVE_RATE;
        group.packs.spel.charges = group.packs.spel.baseCharges;

        // Calculate 10% discount for 5 or more.
        if (group.packs.spel.num > 4)
        {
            group.packs.spel.discount = group.packs.spel.charges * .1;
            group.packs.spel.charges -= group.packs.spel.discount;
        }
        else
        {
            group.packs.spel.discount = 0;
        }

        // Add cost of camping equipment rental
        group.packs.spel.equipment = group.packs.spel.needEquip * DAILY_CAMP_RENTAL * 4;
        group.packs.spel.charges += group.packs.spel.equipment;

        // Calculate required deposit.
        group.packs.spel.deposit = group.packs.spel.charges / 2.0;
    }

    static void displayInfo(Reservation group)
    {
        if (group.packNum == 1)
        {
            displayPack1(group);
        }
        else if (group.packNum == 2)
        {
            displayPack2(group);
        }
        else if (group.packNum == 3)
        {
            displayPack3(group);
        }
        else if (group.packNum == 4)
        {
            displayPack4(group);
        }
        else
        {
            Console.Write("ERROR: Invalid package number.\n");
        }
    }

    static void displayPack1(Reservation group)
    {
        Console.Write("Package: Devil's Courthouse Adventure Weekend\n");
        Console.WriteLine($"Number in party:  {group.packs.climb.num}");
        Console.WriteLine($"Base charges: ${group.packs.climb.baseCharges:F2}");
        Console.WriteLine($"Instruction cost: ${group.packs.climb.instruction:F2}");
        Console.WriteLine($"Equipment rental: ${group.packs.climb.equipment:F2}");
        Console.WriteLine($"Discount: ${group.packs.climb.discount:F2}");
        Console.WriteLine($"Total charges: ${group.packs.climb.charges:F2}");
        Console.WriteLine($"Required deposit: ${group.packs.climb.deposit:F2}\n");
    }

    static void displayPack2(Reservation group)
    {
        Console.Write("Package: Scuba Bahama\n");
        Console.WriteLine($"Number in party:  {group.packs.scuba.num}");
        Console.WriteLine($"Base charges: ${group.packs.scuba.baseCharges:F2}");
        Console.WriteLine($"Instruction cost: ${group.packs.scuba.instruction:F2}");
        Console.WriteLine($"Discount: ${group.packs.scuba.discount:F2}");
        Console.WriteLine($"Total charges: ${group.packs.scuba.charges:F2}");
        Console.WriteLine($"Required deposit: ${group.packs.scuba.deposit:F2}\n");
    }

    static void displayPack3(Reservation group)
    {
        Console.Write("Package: Sky Dive Colorado\n");
        Console.WriteLine($"Number in party:  {group.packs.sky.num}");
        Console.WriteLine($"Base charges: ${group.packs.sky.baseCharges:F2}");
        Console.WriteLine($"Lodging: ${group.packs.sky.lodging:F2}");
        Console.WriteLine($"Discount: ${group.packs.sky.discount:F2}");
        Console.WriteLine($"Total charges: ${group.packs.sky.charges:F2}");
        Console.WriteLine($"Required deposit: ${group.packs.sky.deposit:F2}\n");
    }

    static void displayPack4(Reservation group)
    {
        Console.Write("Package: Barron Cliff Spelunk\n");
        Console.WriteLine($"Number in party:  {group.packs.spel.num}");
        Console.WriteLine($"Base charges: ${group.packs.spel.baseCharges:F2}");
        Console.WriteLine($"Equipment rental: ${group.packs.spel.equipment:F2}");
        Console.WriteLine($"Discount: ${group.packs.spel.discount:F2}");
        Console.WriteLine($"Total charges: ${group.packs.spel.charges:F2}");
        Console.WriteLine($"Required deposit: ${group.packs.spel.deposit:F2}\n");
    }

    static void showRes(FileStream? file)
    {
        bool finfile;
        Reservation temp = new();
        string skip = "";

        file!.Seek(0, SeekOrigin.Begin);

        // Go to beginning of file.
        Reservation? registroLeido0 = LeerReservation(file);

        finfile = registroLeido0 == null;

        if (registroLeido0 != null)
        {
            temp = registroLeido0;
        }

        while (!(finfile))
        {
            displayInfo(temp);
            Console.Write("Type a character and press Enter to continue:");
            skip = LeerPalabra();
            Reservation? registroLeido1 = LeerReservation(file);

            finfile = registroLeido1 == null;

            if (registroLeido1 != null)
            {
                temp = registroLeido1;
            }
        }

        if (file == null)
        {
        }

        // Clear any error state
    }

    static string LeerPalabra()
    {
        while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek()))
            Console.Read();

        if (Console.In.Peek() < 0)
            throw new System.IO.EndOfStreamException();

        string palabra = "";

        while (Console.In.Peek() >= 0 && !char.IsWhiteSpace((char)Console.In.Peek()))
            palabra += (char)Console.Read();

        return palabra;
    }

    static char LeerLetra()
    {
        while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek()))
            Console.Read();

        return (char)Console.Read();
    }
    static FileStream? AbrirBinario(string nombre, string modo)
    {
        try
        {
            FileMode apertura = modo == "a" ? FileMode.Append : modo == "w" ? FileMode.Create : FileMode.Open;
            FileAccess acceso = modo == "r" ? FileAccess.Read : modo == "r+" ? FileAccess.ReadWrite : FileAccess.Write;

            return new FileStream(nombre, apertura, acceso);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
    static byte[] TextoFijo(string texto, int longitud)
    {
        byte[] resultado = new byte[longitud];
        byte[] origen = System.Text.Encoding.UTF8.GetBytes(texto);

        Array.Copy(origen, resultado, Math.Min(origen.Length, longitud));

        return resultado;
    }
    static Reservation? LeerReservation(FileStream? archivo)
    {
        byte[] bloque = new byte[72];

        if (archivo == null || archivo.ReadAtLeast(bloque, 72, false) != 72)
        {
            return null;
        }

        var dato = new Reservation();

        dato.packNum = BitConverter.ToInt32(bloque, 0);

        if (dato.packNum == 1)
        {
            dato.packNum = BitConverter.ToInt32(bloque, 0);
            dato.packs.climb.num = BitConverter.ToInt32(bloque, 8);
            dato.packs.climb.beginners = BitConverter.ToInt32(bloque, 12);
            dato.packs.climb.advanced = BitConverter.ToInt32(bloque, 16);
            dato.packs.climb.needEquip = BitConverter.ToInt32(bloque, 20);
            dato.packs.climb.baseCharges = BitConverter.ToDouble(bloque, 24);
            dato.packs.climb.charges = BitConverter.ToDouble(bloque, 32);
            dato.packs.climb.instruction = BitConverter.ToDouble(bloque, 40);
            dato.packs.climb.equipment = BitConverter.ToDouble(bloque, 48);
            dato.packs.climb.discount = BitConverter.ToDouble(bloque, 56);
            dato.packs.climb.deposit = BitConverter.ToDouble(bloque, 64);
        }

        if (dato.packNum == 2)
        {
            dato.packNum = BitConverter.ToInt32(bloque, 0);
            dato.packs.scuba.num = BitConverter.ToInt32(bloque, 8);
            dato.packs.scuba.beginners = BitConverter.ToInt32(bloque, 12);
            dato.packs.scuba.advanced = BitConverter.ToInt32(bloque, 16);
            dato.packs.scuba.baseCharges = BitConverter.ToDouble(bloque, 24);
            dato.packs.scuba.charges = BitConverter.ToDouble(bloque, 32);
            dato.packs.scuba.instruction = BitConverter.ToDouble(bloque, 40);
            dato.packs.scuba.discount = BitConverter.ToDouble(bloque, 48);
            dato.packs.scuba.deposit = BitConverter.ToDouble(bloque, 56);
        }

        if (dato.packNum == 3)
        {
            dato.packNum = BitConverter.ToInt32(bloque, 0);
            dato.packs.sky.num = BitConverter.ToInt32(bloque, 8);
            dato.packs.sky.lodge1 = BitConverter.ToInt32(bloque, 12);
            dato.packs.sky.lodge2 = BitConverter.ToInt32(bloque, 16);
            dato.packs.sky.baseCharges = BitConverter.ToDouble(bloque, 24);
            dato.packs.sky.charges = BitConverter.ToDouble(bloque, 32);
            dato.packs.sky.discount = BitConverter.ToDouble(bloque, 40);
            dato.packs.sky.lodging = BitConverter.ToDouble(bloque, 48);
            dato.packs.sky.deposit = BitConverter.ToDouble(bloque, 56);
        }

        if (dato.packNum == 4)
        {
            dato.packNum = BitConverter.ToInt32(bloque, 0);
            dato.packs.spel.num = BitConverter.ToInt32(bloque, 8);
            dato.packs.spel.needEquip = BitConverter.ToInt32(bloque, 12);
            dato.packs.spel.baseCharges = BitConverter.ToDouble(bloque, 16);
            dato.packs.spel.charges = BitConverter.ToDouble(bloque, 24);
            dato.packs.spel.equipment = BitConverter.ToDouble(bloque, 32);
            dato.packs.spel.discount = BitConverter.ToDouble(bloque, 40);
            dato.packs.spel.deposit = BitConverter.ToDouble(bloque, 48);
        }

        return dato;
    }

    static void EscribirReservation(FileStream? archivo, Reservation dato)
    {
        byte[] bloque = new byte[72];

        if (dato.packNum == 1)
        {
            BitConverter.GetBytes(dato.packNum).CopyTo(bloque, 0);
            BitConverter.GetBytes(dato.packs.climb.num).CopyTo(bloque, 8);
            BitConverter.GetBytes(dato.packs.climb.beginners).CopyTo(bloque, 12);
            BitConverter.GetBytes(dato.packs.climb.advanced).CopyTo(bloque, 16);
            BitConverter.GetBytes(dato.packs.climb.needEquip).CopyTo(bloque, 20);
            BitConverter.GetBytes(dato.packs.climb.baseCharges).CopyTo(bloque, 24);
            BitConverter.GetBytes(dato.packs.climb.charges).CopyTo(bloque, 32);
            BitConverter.GetBytes(dato.packs.climb.instruction).CopyTo(bloque, 40);
            BitConverter.GetBytes(dato.packs.climb.equipment).CopyTo(bloque, 48);
            BitConverter.GetBytes(dato.packs.climb.discount).CopyTo(bloque, 56);
            BitConverter.GetBytes(dato.packs.climb.deposit).CopyTo(bloque, 64);
        }

        if (dato.packNum == 2)
        {
            BitConverter.GetBytes(dato.packNum).CopyTo(bloque, 0);
            BitConverter.GetBytes(dato.packs.scuba.num).CopyTo(bloque, 8);
            BitConverter.GetBytes(dato.packs.scuba.beginners).CopyTo(bloque, 12);
            BitConverter.GetBytes(dato.packs.scuba.advanced).CopyTo(bloque, 16);
            BitConverter.GetBytes(dato.packs.scuba.baseCharges).CopyTo(bloque, 24);
            BitConverter.GetBytes(dato.packs.scuba.charges).CopyTo(bloque, 32);
            BitConverter.GetBytes(dato.packs.scuba.instruction).CopyTo(bloque, 40);
            BitConverter.GetBytes(dato.packs.scuba.discount).CopyTo(bloque, 48);
            BitConverter.GetBytes(dato.packs.scuba.deposit).CopyTo(bloque, 56);
        }

        if (dato.packNum == 3)
        {
            BitConverter.GetBytes(dato.packNum).CopyTo(bloque, 0);
            BitConverter.GetBytes(dato.packs.sky.num).CopyTo(bloque, 8);
            BitConverter.GetBytes(dato.packs.sky.lodge1).CopyTo(bloque, 12);
            BitConverter.GetBytes(dato.packs.sky.lodge2).CopyTo(bloque, 16);
            BitConverter.GetBytes(dato.packs.sky.baseCharges).CopyTo(bloque, 24);
            BitConverter.GetBytes(dato.packs.sky.charges).CopyTo(bloque, 32);
            BitConverter.GetBytes(dato.packs.sky.discount).CopyTo(bloque, 40);
            BitConverter.GetBytes(dato.packs.sky.lodging).CopyTo(bloque, 48);
            BitConverter.GetBytes(dato.packs.sky.deposit).CopyTo(bloque, 56);
        }

        if (dato.packNum == 4)
        {
            BitConverter.GetBytes(dato.packNum).CopyTo(bloque, 0);
            BitConverter.GetBytes(dato.packs.spel.num).CopyTo(bloque, 8);
            BitConverter.GetBytes(dato.packs.spel.needEquip).CopyTo(bloque, 12);
            BitConverter.GetBytes(dato.packs.spel.baseCharges).CopyTo(bloque, 16);
            BitConverter.GetBytes(dato.packs.spel.charges).CopyTo(bloque, 24);
            BitConverter.GetBytes(dato.packs.spel.equipment).CopyTo(bloque, 32);
            BitConverter.GetBytes(dato.packs.spel.discount).CopyTo(bloque, 40);
            BitConverter.GetBytes(dato.packs.spel.deposit).CopyTo(bloque, 48);
        }

        archivo!.Write(bloque);
    }

}
