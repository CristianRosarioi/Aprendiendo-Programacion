// Sigue los datos desde el mensaje «Lista de los estudiantes» hasta «LA NOTA MAYOR ES».
using System;

class Programa
{
    class Estudiantes
    {
        public string matricula = "";
        public string primernombre = "";
        public string primerapellido = "";
        public int edad = 0;
        public char sexo = '\0';
        public double notafinal = 0;
    }

    static double notamayor = 0;
    static Estudiantes estudiante1 = new();
    static Estudiantes estudiante2 = new();
    static Estudiantes estudiante3 = new();
    static Estudiantes estudiante4 = new();

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Estudiantes estudiante1 = new Estudiantes { matricula = "121128", primernombre = "Cristian", primerapellido = "Rosario", edad = 29, sexo = 'M', notafinal = 84 };
        Estudiantes estudiante2 = new Estudiantes { matricula = "212321", primernombre = "Manuel", primerapellido = "martinez", edad = 36, sexo = 'M', notafinal = 93 };
        Estudiantes estudiante3 = new Estudiantes { matricula = "323651", primernombre = "Madelin", primerapellido = "Baez", edad = 19, sexo = 'F', notafinal = 78 };
        Estudiantes estudiante4 = new Estudiantes { matricula = "214659", primernombre = "Esther", primerapellido = "Beltre", edad = 18, sexo = 'F', notafinal = 71 };

        Console.WriteLine("\nLista de los estudiantes:");
        Console.WriteLine("Matricula | Nombre | Apellido | Edad | Sexo | Nota");
        Console.WriteLine("------------------------------------------------");
        Console.WriteLine($"{estudiante1.matricula} | {estudiante1.primernombre} | {estudiante1.primerapellido} | {estudiante1.edad} | {estudiante1.sexo} | {estudiante1.notafinal:g6}");
        Console.WriteLine($"{estudiante2.matricula} | {estudiante2.primernombre} | {estudiante2.primerapellido} | {estudiante2.edad} | {estudiante2.sexo} | {estudiante2.notafinal:g6}");
        Console.WriteLine($"{estudiante3.matricula} | {estudiante3.primernombre} | {estudiante3.primerapellido} | {estudiante3.edad} | {estudiante3.sexo} | {estudiante3.notafinal:g6}");
        Console.WriteLine($"{estudiante4.matricula} | {estudiante4.primernombre} | {estudiante4.primerapellido} | {estudiante4.edad} | {estudiante4.sexo} | {estudiante4.notafinal:g6}");

        if (((estudiante1.notafinal >= estudiante2.notafinal) && (estudiante1.notafinal >= estudiante3.notafinal)) && (estudiante1.notafinal >= estudiante4.notafinal))
        {
            notamayor = estudiante1.notafinal;
        }
        else if (((estudiante2.notafinal >= estudiante1.notafinal) && (estudiante2.notafinal >= estudiante3.notafinal)) && (estudiante2.notafinal >= estudiante4.notafinal))
        {
            notamayor = estudiante2.notafinal;
        }
        else if (((estudiante3.notafinal >= estudiante1.notafinal) && (estudiante3.notafinal >= estudiante2.notafinal)) && (estudiante3.notafinal >= estudiante4.notafinal))
        {
            notamayor = estudiante3.notafinal;
        }
        else
        {
            notamayor = estudiante4.notafinal;
        }

        Console.WriteLine($"\nLA NOTA MAYOR ES: {notamayor:g6}");

        return 0;
    }

}
