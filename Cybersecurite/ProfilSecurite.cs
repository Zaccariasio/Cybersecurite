using System;
using System.Collections.Generic;
using System.Text;

namespace Cybersecurite
{
    public class ProfilSecurite
    {
        private bool CompteVerrouiller { get; set; }
        private DateTime DateVerrouillage { get; set; }
        private DateTime DerniereConnction { get; set; }
        public int Id { get; set; }
        private bool MfaActive { get; set; }
        private int NbTentatives { get; set; }
        private int NiveauAcces { get; set; }

        public ProfilSecurite(bool compteVerrouiller, DateTime dateVerrouillage, DateTime derniereConnction, int id, bool mfaActive, int nbTentatives, int niveauAcces)
        {
            CompteVerrouiller = compteVerrouiller;
            DateVerrouillage = dateVerrouillage;
            DerniereConnction = derniereConnction;
            Id = id;
            MfaActive = mfaActive;
            NbTentatives = nbTentatives;
            NiveauAcces = niveauAcces;
        }
        public ProfilSecurite(int id, int niveauAcces) {
            Id = id;
            NiveauAcces = niveauAcces;
        }
        public override string ToString()
        {
            return $" {Id} {NiveauAcces} {MfaActive} {CompteVerrouiller}";
        }
    }
}
