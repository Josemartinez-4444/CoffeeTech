namespace CoffeeTech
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
            components = new System.ComponentModel.Container();
            lblSaldo = new Label();
            btn1 = new Button();
            btn5 = new Button();
            btn10 = new Button();
            groupCafe = new GroupBox();
            rbChocolate = new RadioButton();
            rbLatte = new RadioButton();
            rbCapuccino = new RadioButton();
            rbLeche = new RadioButton();
            rbNegro = new RadioButton();
            groupTamano = new GroupBox();
            rbGrande = new RadioButton();
            rbMediano = new RadioButton();
            rbPequeno = new RadioButton();
            chkCrema = new CheckBox();
            btnComprar = new Button();
            btnIntegrantes = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            groupCafe.SuspendLayout();
            groupTamano.SuspendLayout();
            SuspendLayout();
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSaldo.ForeColor = Color.SaddleBrown;
            lblSaldo.Location = new Point(106, 39);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(62, 17);
            lblSaldo.TabIndex = 0;
            lblSaldo.Text = "Saldo: $0";
            // 
            // btn1
            // 
            btn1.Location = new Point(12, 75);
            btn1.Name = "btn1";
            btn1.Size = new Size(75, 23);
            btn1.TabIndex = 1;
            btn1.Text = "$1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // btn5
            // 
            btn5.Location = new Point(93, 75);
            btn5.Name = "btn5";
            btn5.Size = new Size(75, 23);
            btn5.TabIndex = 2;
            btn5.Text = "$5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += btn5_Click;
            // 
            // btn10
            // 
            btn10.Location = new Point(174, 75);
            btn10.Name = "btn10";
            btn10.Size = new Size(75, 23);
            btn10.TabIndex = 3;
            btn10.Text = "$10";
            btn10.UseVisualStyleBackColor = true;
            btn10.Click += btn10_Click;
            // 
            // groupCafe
            // 
            groupCafe.Controls.Add(rbChocolate);
            groupCafe.Controls.Add(rbLatte);
            groupCafe.Controls.Add(rbCapuccino);
            groupCafe.Controls.Add(rbLeche);
            groupCafe.Controls.Add(rbNegro);
            groupCafe.Location = new Point(29, 129);
            groupCafe.Name = "groupCafe";
            groupCafe.Size = new Size(210, 170);
            groupCafe.TabIndex = 4;
            groupCafe.TabStop = false;
            groupCafe.Text = "Seleccione su Café";
            // 
            // rbChocolate
            // 
            rbChocolate.AutoSize = true;
            rbChocolate.Location = new Point(12, 111);
            rbChocolate.Name = "rbChocolate";
            rbChocolate.Size = new Size(125, 19);
            rbChocolate.TabIndex = 4;
            rbChocolate.TabStop = true;
            rbChocolate.Text = "Chocolate Caliente";
            rbChocolate.UseVisualStyleBackColor = true;
            // 
            // rbLatte
            // 
            rbLatte.AutoSize = true;
            rbLatte.Location = new Point(14, 88);
            rbLatte.Name = "rbLatte";
            rbLatte.Size = new Size(51, 19);
            rbLatte.TabIndex = 3;
            rbLatte.TabStop = true;
            rbLatte.Text = "Latte";
            rbLatte.UseVisualStyleBackColor = true;
            // 
            // rbCapuccino
            // 
            rbCapuccino.AutoSize = true;
            rbCapuccino.Location = new Point(13, 66);
            rbCapuccino.Name = "rbCapuccino";
            rbCapuccino.Size = new Size(82, 19);
            rbCapuccino.TabIndex = 2;
            rbCapuccino.TabStop = true;
            rbCapuccino.Text = "Capuccino";
            rbCapuccino.UseVisualStyleBackColor = true;
            // 
            // rbLeche
            // 
            rbLeche.AutoSize = true;
            rbLeche.Location = new Point(13, 45);
            rbLeche.Name = "rbLeche";
            rbLeche.Size = new Size(106, 19);
            rbLeche.TabIndex = 1;
            rbLeche.TabStop = true;
            rbLeche.Text = "Café con Leche";
            rbLeche.UseVisualStyleBackColor = true;
            // 
            // rbNegro
            // 
            rbNegro.AutoSize = true;
            rbNegro.Location = new Point(13, 20);
            rbNegro.Name = "rbNegro";
            rbNegro.Size = new Size(85, 19);
            rbNegro.TabIndex = 0;
            rbNegro.TabStop = true;
            rbNegro.Text = "Café Negro";
            rbNegro.UseVisualStyleBackColor = true;
            // 
            // groupTamano
            // 
            groupTamano.Controls.Add(rbGrande);
            groupTamano.Controls.Add(rbMediano);
            groupTamano.Controls.Add(rbPequeno);
            groupTamano.Location = new Point(319, 159);
            groupTamano.Name = "groupTamano";
            groupTamano.Size = new Size(200, 100);
            groupTamano.TabIndex = 5;
            groupTamano.TabStop = false;
            groupTamano.Text = "Tamaño";
            // 
            // rbGrande
            // 
            rbGrande.AutoSize = true;
            rbGrande.Location = new Point(19, 74);
            rbGrande.Name = "rbGrande";
            rbGrande.Size = new Size(109, 19);
            rbGrande.TabIndex = 2;
            rbGrande.TabStop = true;
            rbGrande.Text = "Grande (+$1.00)";
            rbGrande.UseVisualStyleBackColor = true;
            // 
            // rbMediano
            // 
            rbMediano.AutoSize = true;
            rbMediano.Location = new Point(19, 48);
            rbMediano.Name = "rbMediano";
            rbMediano.Size = new Size(118, 19);
            rbMediano.TabIndex = 1;
            rbMediano.TabStop = true;
            rbMediano.Text = "Mediano (+$0.50)";
            rbMediano.UseVisualStyleBackColor = true;
            // 
            // rbPequeno
            // 
            rbPequeno.AutoSize = true;
            rbPequeno.Location = new Point(19, 22);
            rbPequeno.Name = "rbPequeno";
            rbPequeno.Size = new Size(72, 19);
            rbPequeno.TabIndex = 0;
            rbPequeno.TabStop = true;
            rbPequeno.Text = "Pequeño";
            rbPequeno.UseVisualStyleBackColor = true;
            // 
            // chkCrema
            // 
            chkCrema.AutoSize = true;
            chkCrema.Location = new Point(338, 258);
            chkCrema.Name = "chkCrema";
            chkCrema.Size = new Size(143, 19);
            chkCrema.TabIndex = 6;
            chkCrema.Text = "Crema batida (+$0.25)";
            chkCrema.UseVisualStyleBackColor = true;
            // 
            // btnComprar
            // 
            btnComprar.BackColor = Color.SaddleBrown;
            btnComprar.Location = new Point(614, 196);
            btnComprar.Name = "btnComprar";
            btnComprar.Size = new Size(93, 41);
            btnComprar.TabIndex = 7;
            btnComprar.Text = "Comprar";
            btnComprar.UseVisualStyleBackColor = false;
            btnComprar.Click += btnComprar_Click;
            // 
            // btnIntegrantes
            // 
            btnIntegrantes.Location = new Point(664, 381);
            btnIntegrantes.Name = "btnIntegrantes";
            btnIntegrantes.Size = new Size(75, 23);
            btnIntegrantes.TabIndex = 8;
            btnIntegrantes.Text = "Integrantes";
            btnIntegrantes.UseVisualStyleBackColor = true;
            btnIntegrantes.Click += btnIntegrantes_Click;
            // 
            // timer1
            // 
            timer1.Interval = 3000;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnIntegrantes);
            Controls.Add(btnComprar);
            Controls.Add(chkCrema);
            Controls.Add(groupTamano);
            Controls.Add(groupCafe);
            Controls.Add(btn10);
            Controls.Add(btn5);
            Controls.Add(btn1);
            Controls.Add(lblSaldo);
            Name = "Form1";
            Text = "Form1";
            groupCafe.ResumeLayout(false);
            groupCafe.PerformLayout();
            groupTamano.ResumeLayout(false);
            groupTamano.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSaldo;
        private Button btn1;
        private Button btn5;
        private Button btn10;
        private GroupBox groupCafe;
        private RadioButton rbLeche;
        private RadioButton rbNegro;
        private RadioButton rbChocolate;
        private RadioButton rbLatte;
        private RadioButton rbCapuccino;
        private GroupBox groupTamano;
        private RadioButton rbGrande;
        private RadioButton rbMediano;
        private RadioButton rbPequeno;
        private CheckBox chkCrema;
        private Button btnComprar;
        private Button btnIntegrantes;
        private System.Windows.Forms.Timer timer1;
    }
}
