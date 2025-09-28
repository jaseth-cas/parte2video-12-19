using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace video12_19.Interface
{
    //interface funciona como un contrato que define muchos tipos de propiedad
    //y funciona como abstract, ya que interface hace llegar los datos sin importar el tipo de datos que se quiera imprimir
    internal interface ISuperHeroe
    {
        int id { get; set; }
        string Nombre { get; set; }
        string identidad { get; set; }
    }
}
