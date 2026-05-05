using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GuiaEjercitacion1___Nazareno_Zapata
{
    internal class EjercicioD
    {
        /*
        //----------------------------CODIGO D1 SIN RELLENAR------------------------------------------------------------
        public class Persona
        {
            public string Nombre { ___; ___; }
            public int Edad { ___; ___; }
            public ___ Persona(string nombre, int edad)
            {
                Nombre = nombre;
                Edad = edad;
            }
            public ___ void Saludar()
            {
                Console.WriteLine("Hola, soy " + Nombre + ", tengo " + Edad + "
               años.");
            }
        }
        public class Estudiante ___ Persona
        {
            public string Carrera { get; ___; }
            public Estudiante(string nombre, int edad, string carrera)
            ___(nombre, edad)
            {
                Carrera = carrera;
            }
            public ___ void Saludar()
            {
                Console.WriteLine("Soy " + Nombre + ", estudiante de " + Carrera +
            ".");
            }
        }
    */
        //-----------------------------------CODIGO D1 RELLENADO------------------------------------------------------------------------
        /*
        public class Persona
            {
                public string Nombre { get; set; }
                public int Edad { get; set; }
                public Persona(string nombre, int edad)
                {
                    Nombre = nombre;
                    Edad = edad;
                }
                public virtual void Saludar()
                {
                    Console.WriteLine("Hola, soy " + Nombre + ", tengo " + Edad + "años.");
                }
            }
            public class Estudiante : Persona
            {
                public string Carrera { get; set; }
                public Estudiante(string nombre, int edad, string carrera) : base(nombre, edad)
                {
                    Carrera = carrera;
                }
                public override void Saludar()
                {
                    Console.WriteLine("Soy " + Nombre + ", estudiante de " + Carrera + ".");
                }
            }
        =======================================CODIGO D2 SIN RELLENAR===================================================================*/
        /*
        public ___ ICalculable
        {
            ___ Calcular();
            string Descripcion();
        }
        public class Circulo ___ ICalculable
        {
            public double Radio { get; private set; }
            public Circulo(double radio) { Radio = radio; }
            public ___ double Calcular()
            {
                return 3.14 * Radio * Radio;
            }
            public ___ string Descripcion()
            {
                return "Circulo de radio " + Radio;
            }
        }
        
        =======================================CODIGO D2 RELLENO===================================================================*/
        /*
        public interface ICalculable
        {
            double Calcular();
            string Descripcion();
        }
        public class Circulo : ICalculable
        {
            public double Radio { get; private set; }
            public Circulo(double radio) { Radio = radio; }
            public double Calcular()
            {
                return 3.14 * Radio * Radio;
            }
            public string Descripcion()
            {
                return "Circulo de radio " + Radio;
            }
        }
        ============================================================================================================================*/
    }
}
