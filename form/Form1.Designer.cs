namespace form
{
    partial class Form1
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
            groupBox1 = new GroupBox();
            button1 = new Button();
            txtniveau = new TextBox();
            txtid = new TextBox();
            mfa = new CheckBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            IsbUtilisateur = new ListBox();
            txtmdp = new TextBox();
            label7 = new Label();
            cmbProfilSecurite = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            txtemail = new TextBox();
            button2 = new Button();
            txtnom = new TextBox();
            txtidd = new TextBox();
            label3 = new Label();
            label4 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(txtniveau);
            groupBox1.Controls.Add(txtid);
            groupBox1.Controls.Add(mfa);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(34, 89);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(364, 306);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Profil";
            // 
            // button1
            // 
            button1.Location = new Point(72, 235);
            button1.Name = "button1";
            button1.Size = new Size(134, 34);
            button1.TabIndex = 4;
            button1.Text = "Valider";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtniveau
            // 
            txtniveau.Location = new Point(111, 138);
            txtniveau.Name = "txtniveau";
            txtniveau.Size = new Size(158, 27);
            txtniveau.TabIndex = 3;
            // 
            // txtid
            // 
            txtid.Location = new Point(111, 71);
            txtid.Name = "txtid";
            txtid.Size = new Size(158, 27);
            txtid.TabIndex = 2;
            // 
            // mfa
            // 
            mfa.AutoSize = true;
            mfa.Location = new Point(77, 186);
            mfa.Name = "mfa";
            mfa.Size = new Size(60, 24);
            mfa.TabIndex = 1;
            mfa.Text = "MFA";
            mfa.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 138);
            label2.Name = "label2";
            label2.Size = new Size(55, 20);
            label2.TabIndex = 1;
            label2.Text = "Niveau";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 71);
            label1.Name = "label1";
            label1.Size = new Size(22, 20);
            label1.TabIndex = 0;
            label1.Text = "Id";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(IsbUtilisateur);
            groupBox2.Controls.Add(txtmdp);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(cmbProfilSecurite);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(txtemail);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(txtnom);
            groupBox2.Controls.Add(txtidd);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label4);
            groupBox2.Location = new Point(465, 39);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(445, 558);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Utilisateur";
            // 
            // IsbUtilisateur
            // 
            IsbUtilisateur.FormattingEnabled = true;
            IsbUtilisateur.Location = new Point(81, 382);
            IsbUtilisateur.Name = "IsbUtilisateur";
            IsbUtilisateur.Size = new Size(268, 124);
            IsbUtilisateur.TabIndex = 12;
            IsbUtilisateur.SelectedIndexChanged += IsbUtilisateur_SelectedIndexChanged;
            // 
            // txtmdp
            // 
            txtmdp.Location = new Point(111, 211);
            txtmdp.Name = "txtmdp";
            txtmdp.Size = new Size(158, 27);
            txtmdp.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(31, 214);
            label7.Name = "label7";
            label7.Size = new Size(40, 20);
            label7.TabIndex = 10;
            label7.Text = "Mdp";
            // 
            // cmbProfilSecurite
            // 
            cmbProfilSecurite.FormattingEnabled = true;
            cmbProfilSecurite.Location = new Point(112, 257);
            cmbProfilSecurite.Name = "cmbProfilSecurite";
            cmbProfilSecurite.Size = new Size(157, 28);
            cmbProfilSecurite.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(31, 257);
            label6.Name = "label6";
            label6.Size = new Size(57, 20);
            label6.TabIndex = 8;
            label6.Text = "IdProfil";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(31, 172);
            label5.Name = "label5";
            label5.Size = new Size(46, 20);
            label5.TabIndex = 7;
            label5.Text = "email";
            // 
            // txtemail
            // 
            txtemail.Location = new Point(111, 165);
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(158, 27);
            txtemail.TabIndex = 5;
            // 
            // button2
            // 
            button2.Location = new Point(153, 323);
            button2.Name = "button2";
            button2.Size = new Size(134, 34);
            button2.TabIndex = 4;
            button2.Text = "Valider";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // txtnom
            // 
            txtnom.Location = new Point(111, 120);
            txtnom.Name = "txtnom";
            txtnom.Size = new Size(158, 27);
            txtnom.TabIndex = 3;
            // 
            // txtidd
            // 
            txtidd.Location = new Point(111, 71);
            txtidd.Name = "txtidd";
            txtidd.Size = new Size(158, 27);
            txtidd.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 123);
            label3.Name = "label3";
            label3.Size = new Size(42, 20);
            label3.TabIndex = 1;
            label3.Text = "Nom";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(31, 71);
            label4.Name = "label4";
            label4.Size = new Size(22, 20);
            label4.TabIndex = 0;
            label4.Text = "Id";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1347, 654);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtniveau;
        private TextBox txtid;
        private CheckBox mfa;
        private Label label2;
        private Label label1;
        private Button button1;
        private GroupBox groupBox2;
        private TextBox txtmdp;
        private Label label7;
        private ComboBox cmbProfilSecurite;
        private Label label6;
        private Label label5;
        private TextBox txtemail;
        private Button button2;
        private TextBox txtnom;
        private TextBox txtidd;
        private Label label3;
        private Label label4;
        private ListBox IsbUtilisateur;
    }
}
