using GuiaEjercitacion1___Nazareno_Zapata;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using static GuiaEjercitacion1___Nazareno_Zapata.EjercicioD;
using static GuiaEjercitacion1___Nazareno_Zapata.EjercicioE;
using static GuiaEjercitacion1___Nazareno_Zapata.EjercicioE.Animal;
namespace GuiaEjercitacion1___Nazareno_Zapata
{
    class Program
    {
        /*B1
        static void Main()
        {
            Figura f1 = new Circulo("rojo", 5);
            Figura f2 = new Cuadrado("azul", 4);
            f1.Mostrar();
            f2.Mostrar();

        }
        B1*/

        /*B2
        static void Main()
        {
            List<ISonido> animales = new List<ISonido>();
            animales.Add(new Perro("Rex"));
            animales.Add(new Gato("Misi"));
            animales.Add(new Perro("Bobi"));
            foreach (ISonido a in animales)
            {
                a.HacerSonido();
            }

        }
        B2*/
        /*B3
        static void Main()
        {
            Vehiculo v1 = new Vehiculo("Ford");
            Vehiculo v2 = new Auto("Toyota");
            Vehiculo v3 = new AutoElectrico("Tesla");
            Console.WriteLine(v1.Marca + ": " + v1.TipoMotor());
            Console.WriteLine(v2.Marca + ": " + v2.TipoMotor());
            Console.WriteLine(v3.Marca + ": " + v3.TipoMotor());
        }
        B3*/
        // En Program.cs:

        /*-----------------------D2 SIN RELLENAR------------------------------------------
        
        ICalculable figura = ___ Circulo(5);
        Console.WriteLine(figura.Descripcion() + " Area: " + figura.Calcular());
        -----------------------D2 SIN RELLENAR------------------------------------------*/

        /*-----------------------D2 COMPLETO------------------------------------------
        static void Main()
        {
            ICalculable figura = new Circulo(5);
            Console.WriteLine(figura.Descripcion() + " Area: " + figura.Calcular());
        }
        -----------------------D2 COMPLETO------------------------------------------*/
        static void Main()
        {
            Veterinaria miVeterinaria = new Veterinaria();
            bool salir = false;
            while(true)
            {
                Console.Clear();
                Console.WriteLine("===== SISTEMA DE VETERINARIA =====");
                Console.WriteLine("1. Agregar Perro");
                Console.WriteLine("2. Agregar Gato");
                Console.WriteLine("3. Mostrar todos los pacientes");
                Console.WriteLine("4. Vacunar a todos");
                Console.WriteLine("5. Salir");
                Console.Write("Elija una opción: ");

                string entrada = Console.ReadLine();

                if(int.TryParse(entrada, out int opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            Console.Clear();
                            Console.WriteLine("=====AGREGAR PERRO=====");
                            Console.WriteLine();
                            Console.Write("Nombre del perro: ");
                            string nombrePerro = Console.ReadLine();
                            miVeterinaria.AgregarAnimal(new Perro(nombrePerro));
                            Console.WriteLine(nombrePerro + " ah sido agregado a la lista de pacientes.");
                            Console.ReadLine();
                            break;
                        case 2:
                            Console.Clear();
                            Console.WriteLine("=====AGREGAR GATO=====");
                            Console.WriteLine();
                            Console.Write("Nombre del Gato: ");
                            string nombreGato = Console.ReadLine();
                            miVeterinaria.AgregarAnimal(new Perro(nombreGato));
                            Console.WriteLine(nombreGato + " ah sido agregado a la lista de pacientes.");
                            Console.ReadLine();
                            break;
                        case 3:
                            Console.Clear();
                            Console.WriteLine("=====LISTA DE PACIENTES=====");
                            Console.WriteLine();
                            miVeterinaria.MostrarPacientes();
                            Console.ReadLine();
                            break;
                        case 4:
                            Console.Clear();
                            Console.WriteLine("=====VACUNAR A TODOS=====");
                            Console.WriteLine();
                            Console.Write("Ingrese el nombre de la vacuna: ");
                            string vacuna = Console.ReadLine();
                            miVeterinaria.VacunarTodos(vacuna);
                            Console.WriteLine("Todos los pacientes han sido vacunados.");
                            Console.ReadLine();
                            break;
                        case 5:
                            Console.WriteLine("Saliendo de la app...");
                            Console.ReadLine();
                            break;
                        default:
                            Console.WriteLine("Esa opcion no forma parte de las disponibles.");
                            Console.ReadLine();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("Valor invalido, elija un numero del 1 al 5.");
                    Console.ReadLine();
                }

            }
            /*
            Veterinaria miVeterinaria = new Veterinaria();

            Perro Rocco = new Perro("Rocco");
            Gato Garufa = new Gato("Garufa");
            Perro Marco = new Perro("Marco");
            Perro Sofy = new Perro("Sofy");


            miVeterinaria.AgregarAnimal(Rocco);
            miVeterinaria.AgregarAnimal(Garufa);
            miVeterinaria.AgregarAnimal(Marco);
            miVeterinaria.AgregarAnimal(Sofy);

            //Lista de pacientes
            Console.WriteLine();
            Console.WriteLine("Lista de Pacientes");
            Console.WriteLine();
            Console.WriteLine("==============================");
            Console.WriteLine();
            miVeterinaria.MostrarPacientes();
            Console.WriteLine();
            
            Console.WriteLine("==============================");
            Console.WriteLine();
            Console.WriteLine("Presione Enter para Entrenar a Rocco y a Sofy...");
            Console.ReadLine();

            //Entrenamiento
            Console.WriteLine();
            Console.WriteLine("Entrenamiento");
            Console.WriteLine();
            Sofy.Entrenar("Saltar");
            Rocco.Entrenar("Atrapar la pelota");
            Console.WriteLine();
            Console.WriteLine("==============================");
            Console.WriteLine();
            Console.WriteLine("Presione Enter para vacunar a todos...");
            Console.ReadLine();

            //Vacunacion a todos
            miVeterinaria.VacunarTodos("Antirrabica");
            Console.WriteLine();
            Console.WriteLine("==============================");
            Console.WriteLine();
            Console.WriteLine("Presione Enter para hacer hablar a Sofy y Rocco");
            Console.ReadLine();

            //Hablar

            Sofy.Hablar();
            Rocco.Hablar();
            */
           
            

        }

    }

}
