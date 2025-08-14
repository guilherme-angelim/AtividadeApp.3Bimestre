namespace _3Bimestre.APP
{
    partial class frmex4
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
            btnvoltar = new Button();
            btnlimpar = new Button();
            txtnomep = new TextBox();
            lblnomep = new Label();
            btncalcular = new Button();
            txtcod = new TextBox();
            lblcod = new Label();
            txtpreco = new TextBox();
            lblpreco = new Label();
            SuspendLayout();
            // 
            // btnvoltar
            // 
            btnvoltar.Location = new Point(503, 345);
            btnvoltar.Name = "btnvoltar";
            btnvoltar.Size = new Size(75, 23);
            btnvoltar.TabIndex = 20;
            btnvoltar.Text = "voltar";
            btnvoltar.UseVisualStyleBackColor = true;
            btnvoltar.Click += btnvoltar_Click;
            // 
            // btnlimpar
            // 
            btnlimpar.Location = new Point(340, 345);
            btnlimpar.Name = "btnlimpar";
            btnlimpar.Size = new Size(75, 23);
            btnlimpar.TabIndex = 19;
            btnlimpar.Text = "limpar";
            btnlimpar.UseVisualStyleBackColor = true;
            btnlimpar.Click += btnlimpar_Click;
            // 
            // txtnomep
            // 
            txtnomep.Location = new Point(192, 148);
            txtnomep.Name = "txtnomep";
            txtnomep.ReadOnly = true;
            txtnomep.Size = new Size(100, 23);
            txtnomep.TabIndex = 18;
            // 
            // lblnomep
            // 
            lblnomep.AutoSize = true;
            lblnomep.Location = new Point(36, 156);
            lblnomep.Name = "lblnomep";
            lblnomep.Size = new Size(103, 15);
            lblnomep.TabIndex = 17;
            lblnomep.Text = "Nome do produto";
            // 
            // btncalcular
            // 
            btncalcular.Location = new Point(152, 345);
            btncalcular.Name = "btncalcular";
            btncalcular.Size = new Size(75, 23);
            btncalcular.TabIndex = 16;
            btncalcular.Text = "calcular";
            btncalcular.UseVisualStyleBackColor = true;
            btncalcular.Click += btncalcular_Click;
            // 
            // txtcod
            // 
            txtcod.Location = new Point(192, 71);
            txtcod.Name = "txtcod";
            txtcod.Size = new Size(100, 23);
            txtcod.TabIndex = 15;
            // 
            // lblcod
            // 
            lblcod.AutoSize = true;
            lblcod.Location = new Point(36, 79);
            lblcod.Name = "lblcod";
            lblcod.Size = new Size(113, 15);
            lblcod.TabIndex = 14;
            lblcod.Text = "Código do alimento";
            // 
            // txtpreco
            // 
            txtpreco.Location = new Point(192, 216);
            txtpreco.Name = "txtpreco";
            txtpreco.ReadOnly = true;
            txtpreco.Size = new Size(100, 23);
            txtpreco.TabIndex = 22;
            // 
            // lblpreco
            // 
            lblpreco.AutoSize = true;
            lblpreco.Location = new Point(36, 224);
            lblpreco.Name = "lblpreco";
            lblpreco.Size = new Size(81, 15);
            lblpreco.TabIndex = 21;
            lblpreco.Text = "Preço unitário";
            // 
            // frmex4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(txtpreco);
            Controls.Add(lblpreco);
            Controls.Add(btnvoltar);
            Controls.Add(btnlimpar);
            Controls.Add(txtnomep);
            Controls.Add(lblnomep);
            Controls.Add(btncalcular);
            Controls.Add(txtcod);
            Controls.Add(lblcod);
            Name = "frmex4";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Exercício n°4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnvoltar;
        private Button btnlimpar;
        private TextBox txtnomep;
        private Label lblnomep;
        private Button btncalcular;
        private TextBox txtcod;
        private Label lblcod;
        private TextBox txtpreco;
        private Label lblpreco;
    }
}