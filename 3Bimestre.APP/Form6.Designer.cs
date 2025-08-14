namespace _3Bimestre.APP
{
    partial class frmex5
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
            txtimc = new TextBox();
            lblimc = new Label();
            btnvoltar = new Button();
            btnlimpar = new Button();
            txtpeso = new TextBox();
            lblpeso = new Label();
            btncalcular = new Button();
            txtaltura = new TextBox();
            lblaltura = new Label();
            SuspendLayout();
            // 
            // txtimc
            // 
            txtimc.Location = new Point(227, 237);
            txtimc.Name = "txtimc";
            txtimc.ReadOnly = true;
            txtimc.Size = new Size(100, 23);
            txtimc.TabIndex = 31;
            // 
            // lblimc
            // 
            lblimc.AutoSize = true;
            lblimc.Location = new Point(71, 245);
            lblimc.Name = "lblimc";
            lblimc.Size = new Size(29, 15);
            lblimc.TabIndex = 30;
            lblimc.Text = "IMC";
            // 
            // btnvoltar
            // 
            btnvoltar.Location = new Point(538, 366);
            btnvoltar.Name = "btnvoltar";
            btnvoltar.Size = new Size(75, 23);
            btnvoltar.TabIndex = 29;
            btnvoltar.Text = "voltar";
            btnvoltar.UseVisualStyleBackColor = true;
            btnvoltar.Click += btnvoltar_Click;
            // 
            // btnlimpar
            // 
            btnlimpar.Location = new Point(375, 366);
            btnlimpar.Name = "btnlimpar";
            btnlimpar.Size = new Size(75, 23);
            btnlimpar.TabIndex = 28;
            btnlimpar.Text = "limpar";
            btnlimpar.UseVisualStyleBackColor = true;
            btnlimpar.Click += btnlimpar_Click;
            // 
            // txtpeso
            // 
            txtpeso.Location = new Point(227, 169);
            txtpeso.Name = "txtpeso";
            txtpeso.Size = new Size(100, 23);
            txtpeso.TabIndex = 27;
            // 
            // lblpeso
            // 
            lblpeso.AutoSize = true;
            lblpeso.Location = new Point(71, 177);
            lblpeso.Name = "lblpeso";
            lblpeso.Size = new Size(32, 15);
            lblpeso.TabIndex = 26;
            lblpeso.Text = "Peso";
            // 
            // btncalcular
            // 
            btncalcular.Location = new Point(187, 366);
            btncalcular.Name = "btncalcular";
            btncalcular.Size = new Size(75, 23);
            btncalcular.TabIndex = 25;
            btncalcular.Text = "calcular";
            btncalcular.UseVisualStyleBackColor = true;
            btncalcular.Click += btncalcular_Click;
            // 
            // txtaltura
            // 
            txtaltura.Location = new Point(227, 92);
            txtaltura.Name = "txtaltura";
            txtaltura.Size = new Size(100, 23);
            txtaltura.TabIndex = 24;
            // 
            // lblaltura
            // 
            lblaltura.AutoSize = true;
            lblaltura.Location = new Point(71, 100);
            lblaltura.Name = "lblaltura";
            lblaltura.Size = new Size(39, 15);
            lblaltura.TabIndex = 23;
            lblaltura.Text = "Altura";
            // 
            // frmex5
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(txtimc);
            Controls.Add(lblimc);
            Controls.Add(btnvoltar);
            Controls.Add(btnlimpar);
            Controls.Add(txtpeso);
            Controls.Add(lblpeso);
            Controls.Add(btncalcular);
            Controls.Add(txtaltura);
            Controls.Add(lblaltura);
            Name = "frmex5";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Exercício n°5";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtimc;
        private Label lblimc;
        private Button btnvoltar;
        private Button btnlimpar;
        private TextBox txtpeso;
        private Label lblpeso;
        private Button btncalcular;
        private TextBox txtaltura;
        private Label lblaltura;
    }
}