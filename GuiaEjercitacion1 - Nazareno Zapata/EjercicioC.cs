using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjercitacion1___Nazareno_Zapata
{
    internal class EjercicioC
    {
        /*---------------------------------------C1--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        abstract class Forma
        {
            public abstract double Calcular();
        }
        class Rectangulo : Forma
        {
            public double Ancho { get; private set; }
            public double Alto { get; private set; }
            public Rectangulo(double ancho, double alto)
            {
                Ancho = ancho;
                Alto = alto;
            }
            public double Calcular() // ← algo está mal acá
            {
                return Ancho * Alto;
            }
        }
        // SECCIÓN C — 1
        // Respuesta: El error es que la clase Rectangulo intenta implementar el metodo Calcular() pero no usa override.
        // Como se corrige: se corrige agregando la palabra override despues del public, quedando "public override double Calcular()".
        // ============================================
        -------------------------------------------C1---------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        /*
        class CuentaBancaria
        {
            private decimal saldo;
            public CuentaBancaria(decimal saldoInicial)
            {
                saldo = saldoInicial;
            }
            public decimal ObtenerSaldo() { return saldo; }
        }
        class CuentaCorriente : CuentaBancaria
        {
            public CuentaCorriente(decimal saldoInicial) : base(saldoInicial) { }
            public void Depositar(decimal monto)
            {
                saldo = saldo + monto; // ← algo está mal acá
            }
        }
        // SECCIÓN C — 2
        // Respuesta: El error es que el metodo Depositar() intenta modificar la variable "saldo" de la clase padre la cual esta definida como private.
        // Como se corrige: Se corrige cambiando el modificador de acceso de "saldo" pasando de private a protected. Asi las clases hijas pueden acceder.
        // ============================================
        */

        /*
         -------------------------------------------C3---------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        interface IGuardable
        {
            void Guardar();
            void Cargar();
            bool EstaGuardado();
            
        }
        class Documento : IGuardable
        {
            public string Titulo { get; private set; }
            public Documento(string titulo) { Titulo = titulo; }
            public void Guardar()
            {
                Console.WriteLine(Titulo + " guardado.");
            }
            // fin de la clase
        }
        // SECCIÓN C — 3
        // Respuesta: El error es que la clase Documento no termina de implementar la interfaz que hereda, declarando unicamente 1 de las 3.
        // Como se corrige: Se corrige agregando los metodos faltantes de la interface y verificar que el metodo EstaGuardado retorne un valor booleano.
        // ============================================
        */
        //-------------------------------------------C3---------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
    }
}
