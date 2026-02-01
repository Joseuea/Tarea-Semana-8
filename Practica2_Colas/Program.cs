
using System;
using System.Collections.Generic;

namespace ParqueDiversiones
{
    class Persona
    {
        public string Nombre { get; set; }

        public Persona(string nombre)
        {
            Nombre = nombre;
        }
    }

    class Atraccion
    {
        private Queue<Persona> cola;
        private int capacidad;

        public Atraccion(int capacidad)
        {
            this.capacidad = capacidad;
            cola = new Queue<Persona>();
        }

        public void AgregarPersona(Persona persona)
        {
            cola.Enqueue(persona);
        }

        public void AsignarAsientos()
        {
            Console.WriteLine("Asignación de asientos:\n");

            int asiento = 1;
            while (cola.Count > 0 && asiento <= capacidad)
            {
                Persona p = cola.Dequeue();
                Console.WriteLine($"Asiento {asiento}: {p.Nombre}");
                asiento++;
            }

            if (cola.Count > 0)
            {
                Console.WriteLine("\nPersonas en espera:");
                foreach (var p in cola)
                {
                    Console.WriteLine(p.Nombre);
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Atraccion atraccion = new Atraccion(30);

            for (int i = 1; i <= 35; i++)
            {
                atraccion.AgregarPersona(new Persona("Persona " + i));
            }

            atraccion.AsignarAsientos();
            Console.ReadKey();
        }
    }
}
