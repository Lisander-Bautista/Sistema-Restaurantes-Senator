using System;
using System.Collections.Generic;
using System.Linq;

class Program
{

    //========= Capacidades maximas
    static Dictionary<string, int> capacidades = new Dictionary<string, int>()
    {
      { "Ember🥩", 3},
      { "Zao🍣", 4},
      { "Grappa🍝", 2},
      { "Larimar🦞", 3}
    };

    //========= Lista de reservas
    static List<Reserva> reservas = new List<Reserva>();
    static void Main(string[] args)
    {
        bool salir = false;

        while (!salir)
        {
            //========= Menu
            Console.WriteLine("\n==========> Sistema de reservas Senator <==========");
            Console.WriteLine("\n1. Realizar reservacion.");
            Console.WriteLine("2. Eliminar reserva.");
            Console.WriteLine("3. Ver disponibilidad.");
            Console.WriteLine("4. Imprimir listado.");
            Console.WriteLine("5. Salir.\n");

            Console.Write("Seleccione una de las opciones: ");
            string opcion = Console.ReadLine();

            //========= Opciones
            switch (opcion)
            {
                case "1":
                    RealizarReserva();
                    break;

                case "2":
                    EliminarReserva();
                    break;

                case "3":
                    VerDisponibilidad();
                    break;

                case "4":
                    ImprimirListado();
                    break;

                case "5":
                    Console.WriteLine("\nGracias por visitarnos. :)");
                    salir = true;
                    break;

                default:
                    Console.WriteLine("\nOpcion invalida.");
                    break;
            }
        }
    }

    //========= Realizar reserva
    static void RealizarReserva()
    {
        Console.Write("\n-) Nombre del cliente: ");
        string nombre = Console.ReadLine().Trim().ToUpper();

        Console.Write("-) Cantidad de personas: ");
        int personas = Convert.ToInt32(Console.ReadLine());

        string restaurante = SeleccionarRestaurante();
        string turno = SeleccionarTurno();

        if (HayDisponibilidad(restaurante, turno))
        {
            reservas.Add(new Reserva(nombre, personas, restaurante, turno));
            Console.WriteLine("\n--> Reserva confirmada. <--");
        }
        else
        {
            Console.WriteLine("\n --> No hay cupo disponible en ese restaurante y turno. <--");
        }

    }

    //========= Eliminar reserva
    static void EliminarReserva()
    {
        Console.Write("\n-) Ingrese el nombre del cliente: ");
        string nombre = Console.ReadLine().Trim().ToUpper();

        var reserva = reservas.FirstOrDefault(r => r.Nombre == nombre);

        if (reserva != null)
        {
            reservas.Remove(reserva);
            Console.WriteLine("\n--> Reserva eliminada. <--");
        }
        else
        {
            Console.WriteLine("\n-->Reserva no encontrada. <--");
        }
    }

    //========= Ver disponibilidad
    static void VerDisponibilidad()
    {
        string turno = SeleccionarTurno();

        foreach (var item in capacidades)
        {
            int ocupados = reservas.Count(r => r.Restaurante == item.Key && r.Turno == turno);
            int disponibles = item.Value - ocupados;

            Console.WriteLine($"{item.Key} - Disponibles: {disponibles}");
        }
    }

    //========= Imprimir listado
    static void ImprimirListado()
    {
        string restaurante = SeleccionarRestaurante();
        string turno = SeleccionarTurno();


        var lista = reservas
        .Where(r => r.Restaurante == restaurante && r.Turno == turno)
        .ToList();

        if (lista.Count == 0)
        {
            Console.WriteLine("\n--> No hay reservas. <--");
            return;
        }

        Console.WriteLine($"\nReservas en {restaurante} - {turno}");

        foreach (var r in lista)
        {
            Console.WriteLine($"Cliente: {r.Nombre} | Personas: {r.Personas}");
        }
    }

    //========= Validacion del cupo
    static bool HayDisponibilidad(string restaurante, string turno)
    {
        int ocupados = reservas.Count(r => r.Restaurante == restaurante && r.Turno == turno);
        return ocupados < capacidades[restaurante];
    }

    // Metodos para seleccionar restaurante y turno
    static string SeleccionarRestaurante()
    {
        Console.WriteLine("\nSeleccione el restaurante:");
        Console.WriteLine("1. Ember.🥩");
        Console.WriteLine("2. Zao.🍣");
        Console.WriteLine("3. Grappa.🍝");
        Console.WriteLine("4. Larimar.🦞");

        string opcion = Console.ReadLine();

        switch (opcion)
        {
            case "1":
                return "Ember🥩";

            case "2":
                return "Zao🍣";

            case "3":
                return "Grappa🍝";

            case "4":
                return "Larimar🦞";

            default:
                return "Ember🥩";
        }
    }

    static string SeleccionarTurno()
    {
        Console.WriteLine("\nSeleccione el turno:");
        Console.WriteLine("A. 6PM - 8PM");
        Console.WriteLine("B. 8PM - 10PM");

        string opcion = Console.ReadLine().ToUpper();

        return opcion == "B" ? "Turno B" : "Turno A";
    }
}

//========= Clase reserva
class Reserva
{
    public string Nombre { get; set; }
    public int Personas { get; set; }
    public string Restaurante { get; set; }
    public string Turno { get; set; }

    public Reserva(string nombre, int personas, string restaurante, string turno)
    {
        Nombre = nombre;
        Personas = personas;
        Restaurante = restaurante;
        Turno = turno;
    }
}