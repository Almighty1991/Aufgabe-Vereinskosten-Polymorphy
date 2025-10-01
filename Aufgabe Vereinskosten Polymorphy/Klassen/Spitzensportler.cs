using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe_Vereinskosten_Polymorphy.Klassen
{
    internal class Spitzensportler:AktivesMitglied
    {
        public Spitzensportler(string name, int aktivitätsgrad) : base(name, aktivitätsgrad)
        {

        }

        public override double AusgabenRechner()
        {
            _ausgaben = _aktivitätsgrad * 5;
            return _ausgaben;
        }

        public override double EinnahmenRechner()
        {
            _einnahmen = _beitrag * 12;
            return _einnahmen;
        }

        public override double Beitrag()
        {
            return 10;
        }

        public override void Ausgabe()
        {
            Console.WriteLine($"Ausgaben: {_ausgaben}\nEinnahmen: {_einnahmen}\nÜberschuss: {this.GetÜberschuss()}");
        }
    }
}
