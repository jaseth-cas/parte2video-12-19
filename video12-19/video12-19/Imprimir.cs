using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using video12_19.Interface;

namespace video12_19
{
    internal class Imprimir
    {
        public void Imprimirsuperheroe(ISuperHeroe superHeroe)
        {
            Console.WriteLine($"ID: {superHeroe.id}");
            Console.WriteLine($"Nombre: {superHeroe.Nombre}");
            Console.WriteLine($"Identidad Secreta: {superHeroe.identidad}");
        }
    }
}
