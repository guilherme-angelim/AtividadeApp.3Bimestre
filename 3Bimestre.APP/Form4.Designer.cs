namespace _3Bimestre.APP
{
    partial class frmex3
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
            txtatualizado = new TextBox();
            lblnewsalario = new Label();
            btncalcular = new Button();
            txtnome = new TextBox();
            lblnome = new Label();
            txtidade = new TextBox();
            lblidade = new Label();
            txtsexo = new TextBox();
            lblsexo = new Label();
            txtsalario = new TextBox();
            lblsalario = new Label();
            SuspendLayout();
            // 
            // btnvoltar
            // 
            btnvoltar.Location = new Point(515, 382);
            btnvoltar.Name = "btnvoltar";
            btnvoltar.Size = new Size(75, 23);
            btnvoltar.TabIndex = 20;
            btnvoltar.Text = "voltar";
            btnvoltar.UseVisualStyleBackColor = true;
            btnvoltar.Click += btnvoltar_Click;
            // 
            // btnlimpar
            // 
            btnlimpar.Location = new Point(352, 382);
            btnlimpar.Name = "btnlimpar";
            btnlimpar.Size = new Size(75, 23);
            btnlimpar.TabIndex = 19;
            btnlimpar.Text = "limpar";
            btnlimpar.UseVisualStyleBackColor = true;
            btnlimpar.Click += btnlimpar_Click;
            // 
            // txtatualizado
            // 
            txtatualizado.Location = new Point(198, 284);
            txtatualizado.Name = "txtatualizado";
            txtatualizado.ReadOnly = true;
            txtatualizado.Size = new Size(100, 23);
            txtatualizado.TabIndex = 18;
            // 
            // lblnewsalario
            // 
            lblnewsalario.AutoSize = true;
            lblnewsalario.Location = new Point(57, 292);
            lblnewsalario.Name = "lblnewsalario";
            lblnewsalario.Size = new Size(99, 15);
            lblnewsalario.TabIndex = 17;
            lblnewsalario.Text = "Salário atualizado";
            // 
            // btncalcular
            // 
            btncalcular.Location = new Point(164, 382);
            btncalcular.Name = "btncalcular";
            btncalcular.Size = new Size(75, 23);
            btncalcular.TabIndex = 16;
            btncalcular.Text = "calcular";
            btncalcular.UseVisualStyleBackColor = true;
            btncalcular.Click += btncalcular_Click;
            // 
            // txtnome
            // 
            txtnome.Location = new Point(270, 80);
            txtnome.Name = "txtnome";
            txtnome.Size = new Size(100, 23);
            txtnome.TabIndex = 15;
            // 
            // lblnome
            // 
            lblnome.AutoSize = true;
            lblnome.Location = new Point(57, 88);
            lblnome.Name = "lblnome";
            lblnome.Size = new Size(121, 15);
            lblnome.TabIndex = 14;
            lblnome.Text = "Nome do funcionário";
            // 
            // txtidade
            // 
            txtidade.Location = new Point(270, 131);
            txtidade.Name = "txtidade";
            txtidade.Size = new Size(100, 23);
            txtidade.TabIndex = 22;
            // 
            // lblidade
            // 
            lblidade.AutoSize = true;
            lblidade.Location = new Point(57, 139);
            lblidade.Name = "lblidade";
            lblidade.Size = new Size(117, 15);
            lblidade.TabIndex = 21;
            lblidade.Text = "Idade do funcionário";
            // 
            // txtsexo
            // 
            txtsexo.Location = new Point(270, 184);
            txtsexo.Name = "txtsexo";
            txtsexo.Size = new Size(100, 23);
            txtsexo.TabIndex = 24;
            // 
            // lblsexo
            // 
            lblsexo.AutoSize = true;
            lblsexo.Location = new Point(57, 192);
            lblsexo.Name = "lblsexo";
            lblsexo.Size = new Size(159, 15);
            lblsexo.TabIndex = 23;
            lblsexo.Text = "Gênero do funcionário (M/F)";
            // 
            // txtsalario
            // 
            txtsalario.Location = new Point(270, 236);
            txtsalario.Name = "txtsalario";
            txtsalario.Size = new Size(100, 23);
            txtsalario.TabIndex = 26;
            // 
            // lblsalario
            // 
            lblsalario.AutoSize = true;
            lblsalario.Location = new Point(57, 244);
            lblsalario.Name = "lblsalario";
            lblsalario.Size = new Size(123, 15);
            lblsalario.TabIndex = 25;
            lblsalario.Text = "Salário do funcionário";
            // 
            // frmex3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(txtsalario);
            Controls.Add(lblsalario);
            Controls.Add(txtsexo);
            Controls.Add(lblsexo);
            Controls.Add(txtidade);
            Controls.Add(lblidade);
            Controls.Add(btnvoltar);
            Controls.Add(btnlimpar);
            Controls.Add(txtatualizado);
            Controls.Add(lblnewsalario);
            Controls.Add(btncalcular);
            Controls.Add(txtnome);
            Controls.Add(lblnome);
            Name = "frmex3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Exercício n°3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnvoltar;
        private Button btnlimpar;
        private TextBox txtatualizado;
        private Label lblnewsalario;
        private Button btncalcular;
        private TextBox txtnome;
        private Label lblnome;
        private TextBox txtidade;
        private Label lblidade;
        private TextBox txtsexo;
        private Label lblsexo;
        private TextBox txtsalario;
        private Label lblsalario;
    }
}