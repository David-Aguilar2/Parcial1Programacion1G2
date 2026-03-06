using System;
using System.Collections.Generic;
using System.Text;

namespace Parcial1Programacion1G2
{
    public class Moto : Vehiculo
    {
        public int Cilindraje { get; set; }

        public Moto(string marca, string modelo, int anio, int cilindraje) : base(marca, modelo, anio)
        {
            Cilindraje = cilindraje;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine("Cilindraje: " + Cilindraje);
        }

        public override void Encender()
        {
            Console.WriteLine($"La moto {Marca} {Modelo} se está encendiendo...");
        }
    }

}
