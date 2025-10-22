namespace AP7_Kelvinchauvel
{
    partial class Détails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            tb_CIDR_B = new TextBox();
            tb_masque = new TextBox();
            btn_quitter = new Button();
            tb_RS = new TextBox();
            label4 = new Label();
            label5 = new Label();
            tb_hotes = new TextBox();
            label6 = new Label();
            tb_classe = new TextBox();
            label7 = new Label();
            tb_hotes_souhaité = new TextBox();
            btn_calcul = new Button();
            tb_nv_CIDR = new TextBox();
            label8 = new Label();
            btn_retour = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(105, 9);
            label1.Name = "label1";
            label1.Size = new Size(599, 50);
            label1.TabIndex = 0;
            label1.Text = "Les détails de votre réseau";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(136, 132);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 1;
            label2.Text = "Masque:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(136, 84);
            label3.Name = "label3";
            label3.Size = new Size(105, 20);
            label3.TabIndex = 2;
            label3.Text = "CIDR (binaire):";
            // 
            // tb_CIDR_B
            // 
            tb_CIDR_B.Location = new Point(381, 77);
            tb_CIDR_B.Name = "tb_CIDR_B";
            tb_CIDR_B.ReadOnly = true;
            tb_CIDR_B.Size = new Size(291, 27);
            tb_CIDR_B.TabIndex = 3;
            // 
            // tb_masque
            // 
            tb_masque.Location = new Point(381, 125);
            tb_masque.Name = "tb_masque";
            tb_masque.ReadOnly = true;
            tb_masque.Size = new Size(291, 27);
            tb_masque.TabIndex = 4;
            // 
            // btn_quitter
            // 
            btn_quitter.Location = new Point(12, 409);
            btn_quitter.Name = "btn_quitter";
            btn_quitter.Size = new Size(155, 29);
            btn_quitter.TabIndex = 5;
            btn_quitter.Text = "Quitter";
            btn_quitter.UseVisualStyleBackColor = true;
            btn_quitter.Click += btn_details_Click;
            // 
            // tb_RS
            // 
            tb_RS.Location = new Point(381, 177);
            tb_RS.Name = "tb_RS";
            tb_RS.ReadOnly = true;
            tb_RS.Size = new Size(291, 27);
            tb_RS.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(136, 184);
            label4.Name = "label4";
            label4.Size = new Size(120, 20);
            label4.TabIndex = 7;
            label4.Text = "Réseau Principal:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(136, 236);
            label5.Name = "label5";
            label5.Size = new Size(189, 20);
            label5.TabIndex = 8;
            label5.Text = "Nombre d'hôtes maximum:";
            // 
            // tb_hotes
            // 
            tb_hotes.Location = new Point(381, 229);
            tb_hotes.Name = "tb_hotes";
            tb_hotes.ReadOnly = true;
            tb_hotes.Size = new Size(291, 27);
            tb_hotes.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(136, 284);
            label6.Name = "label6";
            label6.Size = new Size(53, 20);
            label6.TabIndex = 10;
            label6.Text = "Classe:";
            // 
            // tb_classe
            // 
            tb_classe.Location = new Point(381, 277);
            tb_classe.Name = "tb_classe";
            tb_classe.ReadOnly = true;
            tb_classe.Size = new Size(291, 27);
            tb_classe.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(136, 332);
            label7.Name = "label7";
            label7.Size = new Size(228, 20);
            label7.TabIndex = 12;
            label7.Text = "Nombre de sous réseau souhaité:";
            // 
            // tb_hotes_souhaité
            // 
            tb_hotes_souhaité.Location = new Point(381, 325);
            tb_hotes_souhaité.Name = "tb_hotes_souhaité";
            tb_hotes_souhaité.Size = new Size(227, 27);
            tb_hotes_souhaité.TabIndex = 13;
            // 
            // btn_calcul
            // 
            btn_calcul.Location = new Point(614, 325);
            btn_calcul.Name = "btn_calcul";
            btn_calcul.Size = new Size(76, 29);
            btn_calcul.TabIndex = 14;
            btn_calcul.Text = "Calculer";
            btn_calcul.UseVisualStyleBackColor = true;
            btn_calcul.Click += btn_calcul_Click;
            // 
            // tb_nv_CIDR
            // 
            tb_nv_CIDR.Location = new Point(381, 358);
            tb_nv_CIDR.Name = "tb_nv_CIDR";
            tb_nv_CIDR.ReadOnly = true;
            tb_nv_CIDR.Size = new Size(227, 27);
            tb_nv_CIDR.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(136, 365);
            label8.Name = "label8";
            label8.Size = new Size(108, 20);
            label8.TabIndex = 16;
            label8.Text = "Nouveau CIDR:";
            // 
            // btn_retour
            // 
            btn_retour.Location = new Point(633, 409);
            btn_retour.Name = "btn_retour";
            btn_retour.Size = new Size(155, 29);
            btn_retour.TabIndex = 17;
            btn_retour.Text = "Retour";
            btn_retour.UseVisualStyleBackColor = true;
            btn_retour.Click += btn_retour_Click;
            // 
            // Détails
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_retour);
            Controls.Add(label8);
            Controls.Add(tb_nv_CIDR);
            Controls.Add(btn_calcul);
            Controls.Add(tb_hotes_souhaité);
            Controls.Add(label7);
            Controls.Add(tb_classe);
            Controls.Add(label6);
            Controls.Add(tb_hotes);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(tb_RS);
            Controls.Add(btn_quitter);
            Controls.Add(tb_masque);
            Controls.Add(tb_CIDR_B);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Détails";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tb_CIDR_B;
        private TextBox tb_masque;
        private Button btn_quitter;
        private TextBox tb_RS;
        private Label label4;
        private Label label5;
        private TextBox tb_hotes;
        private Label label6;
        private TextBox tb_classe;
        private Label label7;
        private TextBox tb_hotes_souhaité;
        private Button button1;
        private TextBox tb_nv_CIDR;
        private Label label8;
        private Button btn_retour;
        private Button btn_calcul;
    }
}