using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe_Vereinskosten_Polymorphy.Klassen
{
    internal class Verein : Mitglied
    {
        private List<Mitglied> mitgliedList;

        public Verein(string name) : base(name)
        {
            List<Mitglied> list = new List<Mitglied>();
        }

        public List<Mitglied> GetMitgliederListe()
        {
            return mitgliedList;
        }

        public override double AusgabenRechner()
        {
            double gesamt = 0;
            for(int i = 0; i < mitgliedList.Count; i++)
            {

            }
        }

        public override double EinnahmenRechner()
        {
            _einnahmen = _beitrag * 12;
            return _einnahmen;
        }

    }
}
