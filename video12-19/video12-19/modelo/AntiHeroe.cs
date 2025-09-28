using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace video12_19.modelo
{
    //con tan solo poner ':' una clase puede heredar todo de otra clase
    internal class AntiHeroe: Superheroe
    {
        public string realizaraccionantiheroe(string accion)
        {
            return $"El Antiheroe {NombreIdentidadSecreta} Ha hecho {accion}";
        }
    }
}
