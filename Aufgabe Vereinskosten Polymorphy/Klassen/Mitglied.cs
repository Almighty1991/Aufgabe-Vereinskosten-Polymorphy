using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe_Vereinskosten_Polymorphy.Klassen
{
    internal abstract class Mitglied
    {
        protected string _name;
        protected int _mitgliedsnr=0;
        protected double _einnahmen;
        protected double _ausgaben;



        public Mitglied(string name)
        {
            _mitgliedsnr = Mitgliedsnr();
            
        }

        public int Mitgliedsnr()
        {
            _mitgliedsnr++;
            return _mitgliedsnr;
        }

        public double GetEinnahmen()
        {
            return _einnahmen;
        }
        
        public double GetAusgaben()
        {
            return _ausgaben;
        }

        public double GetÜberschuss()
        {
            return _einnahmen - _ausgaben > 0 ? _einnahmen - _ausgaben : 0;
        }

        public int GetMitgliedsnr()
        {
            return _mitgliedsnr;
        }
        
        public void NeuesMitglied(Verein verein)
        {
            verein.GetMitgliederListe().Add(this);
        }
        

        public abstract void Ausgabe();

        public abstract double AusgabenRechner();

        public abstract double EinnahmenRechner();


    }
}
