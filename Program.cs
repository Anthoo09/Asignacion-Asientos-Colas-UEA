using System;
using System.Collections.Generic;

namespace AsignacionAsientos
{
    class Persona
    {
        public string Nombre { get; set; }

        public Persona(string nombre)
        {
            Nombre = nombre;
        }
    }

    class ColaAsientos
    {
        private Queue<Persona> cola;
        private int capacidad;

        public ColaAsientos(int capacidad)
        {
            this.capacidad = capacidad;
            cola = new Queue<Persona>();
        }

        public void AgregarPersona(Persona persona)
        {
            if (cola.Count < capacidad)
            {
                cola.Enqueue(persona);
                Console.WriteLine($"Persona {persona.Nombre} agregada a la cola.");
            }
            else
            {
                Console.WriteLine("❌ Todos los asientos ya están vendidos.");
            }
        }

        public void MostrarCola()
        {
            Console.WriteLine("\n📋 Personas en la cola:");
            if (cola.Count == 0)
            {
                Console.WriteLine("La cola está vacía.");
                return;
            }

            foreach (var persona in cola)
            {
                Console.WriteLine($"- {persona.Nombre}");
            }
        }

        public void AsignarAsientos()
        {
            Console.WriteLine("\n🎟️ Asignación de asientos:");
            int asiento = 1;

            while (cola.Count > 0)
            {
                var persona = cola.Dequeue();
                Console.WriteLine($"Asiento {asiento} asignado a {persona.Nombre}");
                asiento++;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ColaAsientos colaAsientos = new ColaAsientos(30);

            for (int i = 1; i <= 30; i++)
            {
                colaAsientos.AgregarPersona(new Persona($"Persona {i}"));
            }

            colaAsientos.MostrarCola();
            colaAsientos.AsignarAsientos();

            Console.WriteLine("\n✅ Proceso finalizado.");
        }
    }
}

