using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AP7_Kelvinchauvel
{
    public partial class Détails : Form
    {
        public Détails()
        {
            InitializeComponent();

            //je crée une variable pour mon CIDR en binaire
            string CIDR_B = "";

            //je convertie le CIDR décimal en binaire
            for (int i = 0; CIDR_B.Length != Global.CIDR; i++)
            {
                CIDR_B = CIDR_B + "1";
            }
            for (int i = 0; CIDR_B.Length != 32; i++)
            {
                CIDR_B = CIDR_B + "0";
            }

            //je divise le CIDR binaire en 4 parties
            tb_CIDR_B.Text = CIDR_B.Substring(0, 8) + "." + CIDR_B.Substring(8, 8) + "." + CIDR_B.Substring(16, 8) + "." + CIDR_B.Substring(24, 8);

            //variable qui prend une partie du CIDR binaire
            string CIDR_B_Part;
            //la variable qui détient le bit du réseau à convertir
            string bit_R;
            //la variable qui détient le bit du réseau converti en décimale
            int bit_R_I;
            //la variable qui détient le CIDR binaire que je vais convertir en décimale
            int CIDR_B_I;
            //la variable qui détient le CIDR en décimale
            string CIDR_I_S;
            //la variable qui détient le resaeu principale
            string Reseau;



            //calcul si le CIDR est entre 0 et 8
            if (Global.CIDR <= 8)
            {
                //je prend le 1er bit du CIDR binaire 
                CIDR_B_Part = CIDR_B.Substring(0, 8);
                // je fait le ETlogique entre le 1er bit du CIDR et de l'IP (binaire)
                bit_R = ETlogique(CIDR_B_Part, Global.ip_binaire1.ToString());
                //je converti le résultat en base 10
                bit_R_I = Convert.ToInt32(bit_R, 2);
                //je rajoute le reste du base 10 a mon résultat
                Reseau = bit_R_I.ToString() + ".0.0.0";
                //je converti le 1er bit du masque en décimale
                CIDR_B_I = Convert.ToInt32(CIDR_B_Part, 2);
                //je fini le masque en décimale
                CIDR_I_S = CIDR_B_I.ToString() + ".0.0.0";
            }
            // calcul si le CIDR est entre 9 et 16
            else if (Global.CIDR <= 16)
            {
                CIDR_B_Part = CIDR_B.Substring(8, 8);
                bit_R = ETlogique(CIDR_B_Part, Global.ip_binaire2.ToString());
                bit_R_I = Convert.ToInt32(bit_R, 2);
                Reseau = Global.ip1 + "." + bit_R_I.ToString() + ".0.0";
                CIDR_B_I = Convert.ToInt32(CIDR_B_Part, 2);
                CIDR_I_S = "255." + CIDR_B_I.ToString() + ".0.0";
            }
            // calcul si le CIDR est entre 17 et 24 
            else if (Global.CIDR <= 24)
            {
                CIDR_B_Part = CIDR_B.Substring(16, 8);
                bit_R = ETlogique(CIDR_B_Part, Global.ip_binaire3.ToString());
                bit_R_I = Convert.ToInt32(bit_R, 2);
                Reseau = Global.ip1 + "." + Global.ip2 + "." + bit_R_I.ToString() + ".0";
                CIDR_B_I = Convert.ToInt32(CIDR_B_Part, 2);
                CIDR_I_S = "255.255." + CIDR_B_I.ToString() + ".0";
            }
            // calcul si le CIDR est entre 25 et 32
            else
            {
                CIDR_B_Part = CIDR_B.Substring(24, 8);
                bit_R = ETlogique(CIDR_B_Part, Global.ip_binaire4.ToString());
                bit_R_I = Convert.ToInt32(bit_R, 2);
                Reseau = Global.ip1 + "." + Global.ip2 + "." + Global.ip3 + "." + bit_R_I.ToString();
                CIDR_B_I = Convert.ToInt32(CIDR_B_Part, 2);
                CIDR_I_S = "255.255.255." + CIDR_B_I.ToString();
            }

            //j'affiche les résultats obtenues
            tb_masque.Text = CIDR_I_S;
            tb_RS.Text = Reseau;
            tb_hotes.Text = (32 - Global.CIDR).ToString();

            //je détermine la classe de l'IP
            if (int.Parse(Global.ip_binaire1) < 128)
            {
                tb_classe.Text = "A";
            }
            else if (int.Parse(Global.ip_binaire1) < 192)
            {
                tb_classe.Text = "B";
            }
            else if (int.Parse(Global.ip_binaire1) < 224)
            {
                tb_classe.Text = "C";
            }
            else if (int.Parse(Global.ip_binaire1) < 240)
            {
                tb_classe.Text = "D";
            }
            else
            {
                tb_classe.Text = "E";
            }

        }
        public string ETlogique(string binaire1, string binaire2)
        {
            //la fontion appelé pour le ETlogique
            char[] bit_binaire = new char[binaire1.Length];

            for (int i = 0; i < binaire1.Length; i++)
            {
                if (binaire1[i] == '1' && binaire2[i] == '1')
                {
                    bit_binaire[i] = '1';
                }
                else
                {
                    bit_binaire[i] = '0';
                }
            }
            return new string(bit_binaire);
        }


        private void btn_details_Click(object sender, EventArgs e)
        {
            //pour quitter le projet
            Application.Exit();
        }

        private void btn_calcul_Click(object sender, EventArgs e)
        {
            //pour calculer le nouveau masque
            if(tb_hotes_souhaité.Text != "")
            {
                Int64 hotes_souhaité = Int64.Parse(tb_hotes_souhaité.Text);
                int nb_hotes = 1;
                int nv_CIDR = 0;

                while (nb_hotes < hotes_souhaité)
                {
                    nb_hotes = nb_hotes * 2;
                    nv_CIDR++;
                }
                nv_CIDR = 32 - nv_CIDR;
                tb_nv_CIDR.Text = nv_CIDR.ToString();
            }
            else
            {
                MessageBox.Show("Entrez un nombre");
            }
        }

        private void btn_retour_Click(object sender, EventArgs e)
        {
            //pour retourner à la page 1 (et clear la page 2, pour sa réouverture)
            tb_CIDR_B.Clear();
            tb_classe.Clear();
            tb_hotes.Clear();
            tb_hotes_souhaité.Clear();
            tb_masque.Clear();
            tb_RS.Clear();
            tb_nv_CIDR.Clear();

            this.Close();
            Verif Verif = new Verif();
            Verif.Show();
        }
    }
}
