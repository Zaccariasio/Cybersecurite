using Cybersecurite;
using System.Linq;

namespace form
{
    public partial class Form1 : Form
    {


        List<Utilisateur> mesUtilisateur;
        List<ProfilSecurite> mesProfil;
        public Form1()
        {
            InitializeComponent();
            mesUtilisateur = new List<Utilisateur>();
            mesProfil = new List<ProfilSecurite>();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            mesProfil.Add(new ProfilSecurite(Convert.ToInt32(txtid.Text), Convert.ToInt32(txtniveau.Text)));
            cmbProfilSecurite.Items.Clear();
            foreach (ProfilSecurite profil in mesProfil)
            {
                cmbProfilSecurite.Items.Add(profil.Id);
            }
            txtid.Clear();
            txtniveau.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            mesUtilisateur.Add(new Utilisateur(Convert.ToInt32(txtidd.Text), txtnom.Text, txtemail.Text, txtmdp.Text));
            IsbUtilisateur.Items.Clear();
            foreach (Utilisateur utilisateur in mesUtilisateur)
            {
                IsbUtilisateur.Items.Add(utilisateur.Id);
            }
            txtidd.Clear();
            txtnom.Clear();
            txtemail.Clear();
            txtmdp.Clear();
        }

        private void IsbUtilisateur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsbUtilisateur.SelectedItem != null)
            {
                int idSelectionne = Convert.ToInt32(IsbUtilisateur.SelectedItem);

                Utilisateur u = mesUtilisateur.FirstOrDefault(x => x.Id == idSelectionne);

                if (u != null)
                {
                    txtidd.Text = u.Id.ToString();
                    txtnom.Text = u.Nom;
                    txtemail.Text = u.email;
                    txtmdp.Text = u.MotDePasse;
                }
            }

        }
    }
}
