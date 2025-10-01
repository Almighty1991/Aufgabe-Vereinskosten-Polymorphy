using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe_Vereinskosten_Polymorphy.Klassen
{
    internal class Amateure:AktivesMitglied
    {
        public Amateure(string name, int aktivitätsgrad) : base(name, aktivitätsgrad)
        {

        }

        public override double AusgabenRechner()
        {
            _ausgaben = _aktivitätsgrad*1.5*12;
            return _ausgaben;
        }

        public override double EinnahmenRechner()
        {
            _einnahmen = _beitrag * 12;
            return _einnahmen;
        }

        public override double Beitrag()
        {
            return 25;
        }

        public override void Ausgabe()
        {
            Console.WriteLine($"Ausgaben: {_ausgaben}\nEinnahmen: {_einnahmen}\nÜberschuss: {this.GetÜberschuss()}");
        }

    }
}
