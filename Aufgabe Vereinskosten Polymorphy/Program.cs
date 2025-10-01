using Aufgabe_Vereinskosten_Polymorphy.Klassen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe_Vereinskosten_Polymorphy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Mitglied amateur1 = new Amateure("Herbert", 4);

            amateur1.Ausgabe();

            Mitglied trainer1 = new Trainer("Rolf", 4);

            trainer1.Ausgabe();




        }
    }
}
