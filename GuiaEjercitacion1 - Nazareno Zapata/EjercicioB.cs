using GuiaEjercitacion1___Nazareno_Zapata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjercitacion1___Nazareno_Zapata
{
    /*B1
    //internal class EjercicioB
    //{
    //-------------------- B1 ---------------------------------------------------------------------------------------------------------------------------------------------------------
        abstract class Figura
        {
            public string Color { get; private set; }
            public Figura(string color) 
            { 
                Color = color; 
            }
            public abstract double Area();
            public void Mostrar()
            {
                Console.WriteLine("Color: " + Color + " Area: " + Area());
            }
        }
        class Circulo : Figura
        {
            public double Radio { get; private set; }
            public Circulo(string color, double radio) : base(color) 
            { 
                Radio = radio; 
            }
            public override double Area() { return 3.14 * Radio * Radio; }
        }
        class Cuadrado : Figura
        {
            public double Lado { get; private set; }
            public Cuadrado(string color, double lado) : base(color) { Lado = lado; }
            public override double Area() { return Lado * Lado; }
        }
    // ============================================
    // SECCIÓN B — 1
    // Respuesta: El codigo imprime:
    //Color: rojo Area: 78,5
    //Color: azul Area: 16
    //Porque:Se crea una clase padre abstracta llamada figura que guarda el color y crea un metodo abstracto llamado Area()
    //Las clases hijas le pasan al constructor el valor que ellas tienen de color, y el constructor de la figura se encarga de guardarlo,
    //tambien en las hijas se crean sus propios valores (Radio y Lado) que luego se usan para calcular el area()
    //las clases hijas crear su instruccion de como debe funcionar area().
    // ============================================
    B1


    //-------------------- B2 ------------------------------------------------------------------------------------------------------------------------------------------------------------------
    
    interface ISonido
    {
        void HacerSonido();
    }
    class Animal
    {
        public string Nombre { get; private set; }
        public Animal(string nombre) 
        { 
            Nombre = nombre; 
        }
    }
    class Perro : Animal, ISonido
    {
        public Perro(string nombre) : base(nombre) { }
        public void HacerSonido()
        {
            Console.WriteLine(Nombre + " dice: Guau!");
        }
    }
    class Gato : Animal, ISonido
    {
        public Gato(string nombre) : base(nombre) { }
        public void HacerSonido()
        {
            Console.WriteLine(Nombre + " dice: Miau!");
        }
    }
    // SECCIÓN B — 2
    // Respuesta: El codigo imprime:
    //Rex dice: Guau!
    //Misi dice: Miau!
    //Bobi dice: Guau!
    //Porque:Se crea una clase Animal la cual es padre 2 clases llamadas Perro y Gato, estas heredan de Animal el nombre y tambien una
    //interfaz aparte llamada ISonido. En el program se crea una lista llamada ISonido en la cual se agregan los objetos que hacen sonidos
    //y luego muestra por pantalla con un foreach.
    // ============================================


    //-------------------- B3 ---------------------------------------------------------------------------------------------------------------------------------------
    
    class Vehiculo
    {
        public string Marca { get; private set; }
        public Vehiculo(string marca) 
        { 
            Marca = marca; 
        }
        public virtual string TipoMotor()
        {
            return "nafta";
        }
    }
    class Auto : Vehiculo
    {
        public Auto(string marca) : base(marca) { }
        public override string TipoMotor() { return "diesel"; }
    }
    class AutoElectrico : Vehiculo
    {
        public AutoElectrico(string marca) : base(marca) { }
        public override string TipoMotor() { return "electrico"; }
    }
    // SECCIÓN B — 3
    // Respuesta: El codigo imprime:
    //Ford: nafta
    //Toyota: diesel
    //Tesla: electrico
    //Porque:se crea una clase padre llamada Vehiculo la cual va a tener una variable nombre y un metodo virtual llamado TipoMotor().
    //A su vez existen 2 clases hijas llamadas Auto y AutoElectrico que heredan de la clase Vehiculo el metodo solo que lo reescriben
    //con un override y lo cambian por diese, o por electrico.
    // ============================================
    B3------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
}

