
using System.Text;
using video12_19;
using video12_19.modelo;

var imprimir = new Imprimir();

var poderaraña = new Superpoder();
poderaraña.nombre = "lanza telaraña";
poderaraña.descripcion = "capacidad de lanzar telarañas";
poderaraña.Nivel = Nivelpoder.Niveldos;

var superFuerza = new Superpoder();
superFuerza.nombre = "fuerza";
superFuerza.descripcion = "capacidad de tener mas fuerza de lo normal";
superFuerza.Nivel = Nivelpoder.Niveltres;

var regeneracion = new Superpoder();
regeneracion.nombre = "Regenaracion";
regeneracion.descripcion = "capacidad de regenerar partes del cuerpo o curarse heridas";
regeneracion.Nivel = Nivelpoder.Niveltres;


//crea la clase
var spiderman = new Superheroe();


spiderman.id = 1;
spiderman.Nombre = "    Spiderman   ";
spiderman.identidad = "Peter Parker";
spiderman.ciudad = "Brooklyn";
spiderman.volar = false;

imprimir.Imprimirsuperheroe(spiderman);

Superherorecord superherorecord = new(1, "Spiderman", " Peter Parker");
Superherorecord superherorecord2 = new(1, "Spiderman", " Peter Parker");

Console.WriteLine(superherorecord == superherorecord2); // son iguales

List<Superpoder> poderesSpiderman = new List<Superpoder>();
poderesSpiderman.Add(superFuerza);
poderesSpiderman.Add(poderaraña);
spiderman.poderes = poderesSpiderman;
String result = spiderman.UsarSuperPoderes();//se llama al metodo de la clase superheore
Console.WriteLine(result);
string resultsalvarmundo = spiderman.Salvarmundo();
Console.WriteLine(resultsalvarmundo);

string resultsalvartierra = spiderman.SalvarTierra();
Console.WriteLine(resultsalvartierra);

var Deadpool = new AntiHeroe();
Deadpool.id = 3;
Deadpool.Nombre = "Deadpool";
Deadpool.identidad = "Wade Winston";
Deadpool.volar = false;

imprimir.Imprimirsuperheroe(Deadpool);

List<Superpoder> poderesDeadpool = new List<Superpoder>();
poderesDeadpool.Add(regeneracion);
poderesDeadpool.Add(superFuerza);
Deadpool.poderes = poderesDeadpool;
String result2 = Deadpool.UsarSuperPoderes();//se llama al metodo de la clase superheore
Console.WriteLine(result2);

string accionantiheroe = Deadpool.realizaraccionantiheroe("atraco a un banco");
Console.WriteLine(accionantiheroe);

//enumeracion para el nivel de poder
enum Nivelpoder
{
    Niveluno,
    Niveldos,
    Niveltres,
}

public record Superherorecord(int id, string nombre, string identidad);