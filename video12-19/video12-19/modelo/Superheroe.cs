using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using video12_19.Interface;
using video12_19.modelo;

namespace video12_19.modelo
{
    /*diferencias entre internal y public
     * internal puede ejecutar en este codigo donde sea
     * pero si se le hace referencia a este proyecto en otro proyecto
     * esta clase no se sera visible
     */
    class Superheroe : Heroe, ISuperHeroe
    {
        private string _nombre;
        public int id { get; set; }
        public override string Nombre 
        { get // encapsulamos un valor en este caso nombre para guardar un valor diferente en propiedad priv

            {
                return _nombre;
            }
                set
            {
                _nombre = value.Trim();
            }
        }
        public string NombreIdentidadSecreta
        {
            get
            {
                return $"{Nombre} ({identidad})";
            }
        }

        public string identidad { get; set; }
        public string ciudad;
        public List<Superpoder> poderes;
        public bool volar;

        //creamos un metodo
        public Superheroe()
        {
            id = 1;
            poderes = new List<Superpoder>();
            volar = false;
        }

        public String UsarSuperPoderes()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var item in poderes)
            {
                sb.AppendLine($"{NombreIdentidadSecreta} esta usando el superpoder {item.nombre}!!");
            }
            return sb.ToString();
        }

        public override string Salvarmundo()
        {
            return $"{NombreIdentidadSecreta} ha salvado el mundo";
        }

        public override string SalvarTierra()
        {
            //return base.SalvarTierra();
            return $"{NombreIdentidadSecreta} ha salvado la tierran\n";
        }
    }

}
