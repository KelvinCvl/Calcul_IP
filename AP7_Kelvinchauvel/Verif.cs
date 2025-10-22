using System.Runtime.InteropServices.Marshalling;

namespace AP7_Kelvinchauvel
{
    public partial class Verif : Form
    {
        public Verif()
        {
            InitializeComponent();

        }

        private void btn_confirmer_Click(object sender, EventArgs e)
        {
            //je met l'adresse dans une variable
            string adresse = tb_adresse.Text;
            //je divise ses 4 parties 
            string[] vadresse = adresse.Split('.');
            //je met le CIDR dans une variable
            string cidr = tb_cidr.Text;

            //je vérifie si l'IP et le CIDR son valide et je met les messages d'erreurs
            bool verif = false;
            if ((vadresse.Length == 4) && (Int16.Parse(vadresse[0]) < 256) && (Int16.Parse(vadresse[1]) < 256) && (Int16.Parse(vadresse[2]) < 256) && (Int16.Parse(vadresse[3]) < 256))
            {
                if (Int16.Parse(cidr) < 33)
                {
                    //je met verif en true pour débloquer la suite du code
                    verif = true;
                    //je met le CIDR dans le Global 
                    Global.CIDR = int.Parse(cidr);
                }
                else
                {
                    MessageBox.Show("Veuillez bien insérer un CIDR valide");
                }
            }
            else
            {
                MessageBox.Show("Veuillez bien insérer une adresse IP valide");
            }

            if (verif == true)
            {
                //j'active le bouton suivant car l'IP et le CIDR ont été validé
                btn_suivant.Enabled = true;

                //je convertis les 4 parties de l'IP en binaire
                Int16 base2 = 2;
                Int16 v0 = Int16.Parse(vadresse[0]);
                Int16 v1 = Int16.Parse(vadresse[1]);
                Int16 v2 = Int16.Parse(vadresse[2]);
                Int16 v3 = Int16.Parse(vadresse[3]);

                Global.ip1 = v0;
                Global.ip2 = v1;
                Global.ip3 = v2;
                Global.ip4 = v3;

                //je met toutes les parties sur 8 bits 
                string premier = Convert.ToString(v0, base2);
                while (premier.Length < 8)
                {
                    premier = "0" + premier;
                }
                string deuxième = Convert.ToString(v1, base2);
                while (deuxième.Length < 8)
                {
                    deuxième = "0" + deuxième;
                }
                string troisième = Convert.ToString(v2, base2);
                while (troisième.Length < 8)
                {
                    troisième = "0" + troisième;
                }
                string quatrième = Convert.ToString(v3, base2);
                while (quatrième.Length < 8)
                {
                    quatrième = "0" + quatrième;
                }

                //je met les 4 parties de l'IP sur le Global 
                Global.ip_binaire1 = premier;
                Global.ip_binaire2 = deuxième;
                Global.ip_binaire3 = troisième;
                Global.ip_binaire4 = quatrième;

                //je reconstitue l'adresse IP et l'affiche
                tb_binaire.Text = premier.ToString() + "." + deuxième.ToString() + "." + troisième.ToString() + "." + quatrième.ToString();
                Global.ip_binaire = tb_binaire.Text;
            }
        }

        private void btn_suivant_Click(object sender, EventArgs e)
        {
            //pour ouvrir la nouvelle page et fermer la 1ère
            Détails ouvrir = new Détails();
            ouvrir.Show();
            this.Hide();
        }

        private void btn_reinitialiser_Click(object sender, EventArgs e)
        {
            //pour reinitialiser la page
            tb_adresse.Clear();
            tb_cidr.Clear();
            tb_binaire.Clear();
            btn_suivant.Enabled = false;


        }

        private void btn_quitter_Click(object sender, EventArgs e)
        {
            //pour quitter le projet
            Application.Exit();
        }

        private void Verif_Load(object sender, EventArgs e)
        {
            //pour clear la page quand elle se lance,afin qu'elle soit vide quand on appuye sur le bouton retour de la page 2
            tb_adresse.Clear();
            tb_cidr.Clear();
            tb_binaire.Clear();

        }
    }
}
