namespace AP7_Kelvinchauvel
{
    partial class Verif
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btn_reinitialiser = new Button();
            tb_cidr = new TextBox();
            label2 = new Label();
            tb_adresse = new TextBox();
            btn_suivant = new Button();
            label3 = new Label();
            btn_confirmer = new Button();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            tb_binaire = new TextBox();
            btn_quitter = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(281, 120);
            label1.Name = "label1";
            label1.Size = new Size(80, 20);
            label1.TabIndex = 0;
            label1.Text = "Adresse IP:";
            // 
            // btn_reinitialiser
            // 
            btn_reinitialiser.Location = new Point(357, 329);
            btn_reinitialiser.Name = "btn_reinitialiser";
            btn_reinitialiser.Size = new Size(94, 29);
            btn_reinitialiser.TabIndex = 1;
            btn_reinitialiser.Text = "Reinitialiser";
            btn_reinitialiser.UseVisualStyleBackColor = true;
            btn_reinitialiser.Click += btn_reinitialiser_Click;
            // 
            // tb_cidr
            // 
            tb_cidr.Location = new Point(411, 158);
            tb_cidr.Name = "tb_cidr";
            tb_cidr.Size = new Size(125, 27);
            tb_cidr.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(296, 161);
            label2.Name = "label2";
            label2.Size = new Size(45, 20);
            label2.TabIndex = 3;
            label2.Text = "CIDR:";
            // 
            // tb_adresse
            // 
            tb_adresse.Location = new Point(411, 117);
            tb_adresse.Name = "tb_adresse";
            tb_adresse.Size = new Size(125, 27);
            tb_adresse.TabIndex = 4;
            // 
            // btn_suivant
            // 
            btn_suivant.Enabled = false;
            btn_suivant.Location = new Point(657, 392);
            btn_suivant.Name = "btn_suivant";
            btn_suivant.Size = new Size(131, 46);
            btn_suivant.TabIndex = 5;
            btn_suivant.Text = "Suivant";
            btn_suivant.UseVisualStyleBackColor = true;
            btn_suivant.Click += btn_suivant_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Showcard Gothic", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(134, 26);
            label3.Name = "label3";
            label3.Size = new Size(601, 50);
            label3.TabIndex = 6;
            label3.Text = "Verification de l'adresse IP";
            // 
            // btn_confirmer
            // 
            btn_confirmer.Location = new Point(312, 215);
            btn_confirmer.Name = "btn_confirmer";
            btn_confirmer.Size = new Size(84, 29);
            btn_confirmer.TabIndex = 7;
            btn_confirmer.Text = "Confirmer";
            btn_confirmer.UseVisualStyleBackColor = true;
            btn_confirmer.Click += btn_confirmer_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(397, 205);
            label4.Name = "label4";
            label4.Size = new Size(88, 38);
            label4.TabIndex = 8;
            label4.Text = "    |    ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(430, 233);
            label5.Name = "label5";
            label5.Size = new Size(21, 20);
            label5.TabIndex = 9;
            label5.Text = "\\/";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(211, 279);
            label6.Name = "label6";
            label6.Size = new Size(150, 20);
            label6.TabIndex = 10;
            label6.Text = "Adresse IP en Binaire:";
            // 
            // tb_binaire
            // 
            tb_binaire.Location = new Point(382, 272);
            tb_binaire.Name = "tb_binaire";
            tb_binaire.ReadOnly = true;
            tb_binaire.Size = new Size(308, 27);
            tb_binaire.TabIndex = 11;
            // 
            // btn_quitter
            // 
            btn_quitter.Location = new Point(12, 392);
            btn_quitter.Name = "btn_quitter";
            btn_quitter.Size = new Size(131, 46);
            btn_quitter.TabIndex = 12;
            btn_quitter.Text = "Quitter";
            btn_quitter.UseVisualStyleBackColor = true;
            btn_quitter.Click += btn_quitter_Click;
            // 
            // Verif
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_quitter);
            Controls.Add(tb_binaire);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btn_confirmer);
            Controls.Add(label3);
            Controls.Add(btn_suivant);
            Controls.Add(tb_adresse);
            Controls.Add(label2);
            Controls.Add(tb_cidr);
            Controls.Add(btn_reinitialiser);
            Controls.Add(label1);
            Name = "Verif";
            Text = "Verification";
            Load += Verif_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btn_confirmer;
        private TextBox tb_binaire;
        private Label label2;
        private TextBox textBox2;
        private Button button2;
        private Label label3;
        private Button btn_reinitialiser;
        private Button btn_suivant;
        private TextBox tb_cidr;
        private TextBox tb_adresse;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btn_quitter;
    }
}
