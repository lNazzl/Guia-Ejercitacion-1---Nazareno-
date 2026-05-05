using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjercitacion1___Nazareno_Zapata
{
    internal class EjercicioE
    {
        interface IVacunable
        {
            bool EstaVacunado{get;}
            void Vacunar(string vacuna);
        }
        interface IEntrenable
        {
            int NivelEntrenamiento{get;}
            void Entrenar(string ejercicio);
        }

        public abstract class Animal
        {
            public string Nombre { get; set; }
            public string Especie { get; }

            public Animal(string nombre, string especie)
            {
                this.Nombre = nombre;
                this.Especie = especie;
            }
            public abstract void Hablar();

            public virtual string Descripcion()
            {
                return "Nombre: " + Nombre + ", Especie: " + Especie;
            }

            public class Perro : Animal, IVacunable, IEntrenable
            {
                public bool EstaVacunado { get; private set; }

                public int NivelEntrenamiento { get; private set; }
                public Perro(string nombre) : base(nombre, "Perro") { }

                public override void Hablar()
                {
                    Console.WriteLine("Guau! No sere caniche pero toy");
                }
                public void Vacunar(string vacuna)
                {
                    EstaVacunado = true;
                    Console.WriteLine(Nombre + " ha sido vacunado con: " + vacuna);
                }
                public void Entrenar(string ejercicio)
                {
                    NivelEntrenamiento++;
                    Console.WriteLine(Nombre + " entreno " + ejercicio + ". Cantidad de veces entrenadas: " + NivelEntrenamiento);
                }
            }
            public class Gato : Animal, IVacunable
            {
                public bool EstaVacunado { get; private set; }

                public Gato(string nombre) : base(nombre, "Gato") { }
                public override void Hablar()
                {
                    Console.WriteLine("Miau! que onda pa");
                }
                public void Vacunar(string vacuna)
                {
                    EstaVacunado = true;
                    Console.WriteLine(Nombre + " ha sido vacunado con: " + vacuna);
                }
            }    
        }
        public class Veterinaria
        {
            private List<Animal> pacientes = new List<Animal>();

            public void AgregarAnimal(Animal a)
            {
                pacientes.Add(a);
            }
            public void MostrarPacientes()
            {
                foreach (var animal in pacientes)
                {
                    Console.WriteLine(animal.Descripcion());
                }
            }
            public void VacunarTodos(string nombreVacuna)
            {
                foreach (var animal in pacientes)
                {
                    if(animal is IVacunable animalVacunable)
                    {
                        animalVacunable.Vacunar(nombreVacuna);
                    }
                    else
                    {
                        Console.WriteLine(animal.Nombre + " no se puede vacunar aca.");
                    }
                }
            }
        }











        /*nterface IVacunable
        
        public class Gato : Animal, IVacunable
        {
            public bool estaVacunado { get; private set; }
            public void Vacunar(string vacuna)
            {
                estaVacunado = true;
            }
        }*/
    }
}
