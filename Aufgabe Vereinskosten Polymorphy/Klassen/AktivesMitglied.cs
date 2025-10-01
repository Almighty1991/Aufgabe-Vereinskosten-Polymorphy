using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe_Vereinskosten_Polymorphy.Klassen
{
    internal abstract class AktivesMitglied:Mitglied
    {
        protected int _aktivitätsgrad;
        protected double _beitrag;

        public AktivesMitglied(string name, int aktivitätsgrad) : base(name)
        {
            _aktivitätsgrad = aktivitätsgrad;
            _beitrag = Beitrag();
            _einnahmen = EinnahmenRechner();
            _ausgaben = AusgabenRechner();
            
        }

        public abstract double Beitrag();
    }
}
