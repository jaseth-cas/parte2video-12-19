using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace video12_19.modelo
{
    // abstract es un metodo que no tiene logica ademas de que tiene que ser una clase abstracta
    // la clase hija esta forzada a tener una implementacion sobreescrita
    internal abstract class Heroe
    {
        public abstract string Nombre { get; set; }
        public abstract string Salvarmundo();

        //con virtual hace que el metodo que herede la clase hija no tenga que poner obligatoria mente el override
        //el polimorfismo hace que una clase padre haga una cosa completamente diferente a el metodo que hereda la clase hija
        public virtual string SalvarTierra()
        {
            return $"{Nombre} ha salvado la tierra";
        }
    }
}
