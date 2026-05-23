using System;

class Program
{
    static void Main()
    {
        string continuar = "S";

        while (continuar.ToUpper() == "S")
        {
            // Entrada de datos
            Console.Write("Cédula: ");
            string cedula = Console.ReadLine();

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Tipo de empleado (1-Operario, 2-Técnico, 3-Profesional): ");
            int tipo = int.Parse(Console.ReadLine());

            Console.Write("Horas laboradas: ");
            int horas = int.Parse(Console.ReadLine());

            Console.Write("Salario por hora: ");
            double salarioHora = double.Parse(Console.ReadLine());

            // Cálculos
            double salarioOrdinario = horas * salarioHora;
            double aumento = 0;

            if (tipo == 1) aumento = salarioOrdinario * 0.15;
            if (tipo == 2) aumento = salarioOrdinario * 0.10;
            if (tipo == 3) aumento = salarioOrdinario * 0.05;

            double salarioBruto = salarioOrdinario + aumento;
            double deduccion = salarioBruto * 0.0917;
            double salarioNeto = salarioBruto - deduccion;

            // Salida
            Console.WriteLine("\n--- Datos del empleado ---");
            Console.WriteLine("Cédula: " + cedula);
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Tipo: " + (tipo == 1 ? "Operario" : tipo == 2 ? "Técnico" : "Profesional"));
            Console.WriteLine("Salario por hora: " + salarioHora);
            Console.WriteLine("Horas: " + horas);
            Console.WriteLine("Salario Ordinario: " + salarioOrdinario);
            Console.WriteLine("Aumento: " + aumento);
            Console.WriteLine("Salario Bruto: " + salarioBruto);
            Console.WriteLine("Deducción CCSS: " + deduccion);
            Console.WriteLine("Salario Neto: " + salarioNeto);

            // Preguntar si desea continuar
            Console.Write("\n¿Desea ingresar otro empleado? (S/N): ");
            continuar = Console.ReadLine();
            Console.WriteLine();
        }

        Console.WriteLine("Fin del programa.");
    }
}

