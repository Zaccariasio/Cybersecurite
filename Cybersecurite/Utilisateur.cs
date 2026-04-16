namespace Cybersecurite
{
    public class Utilisateur
    {
        private DateTime DateCreation { get; set; }
        public string email { get; set; }
        public int Id { get; set; }
        public string MotDePasse { get; set; }
        public string Nom { get; set; }
        private string ProfilSecuriteId { get; set; }
        private ProfilSecurite ProfilSecurite { get; set; }

        public Utilisateur(DateTime DateCreation, string email, int Id, string MotDePasse, string Nom, string ProfilSecuriteId, ProfilSecurite profilSecurite)
        {
            this.DateCreation = DateCreation;
            this.email = email;
            this.Id = Id;
            this.MotDePasse = MotDePasse;
            this.Nom = Nom;
            this.ProfilSecuriteId = ProfilSecuriteId;
            this.ProfilSecurite = ProfilSecurite;
        }
        public Utilisateur(int Id, string Nom, string email, string MotDePasse) {
            this.Id = Id;
            this.Nom = Nom;
            this.email = email;
            this.MotDePasse = MotDePasse;
        }
        public override string ToString()
        {
            return $" ID={Id} Nom={Nom} email={email} mdp={DateCreation} profil={ProfilSecuriteId} date de creation={DateCreation} 21:43:47";
        }
    }
}
