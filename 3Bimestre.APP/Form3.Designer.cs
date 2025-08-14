namespace _3Bimestre.APP
{
    partial class frmex2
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
            txttotal = new TextBox();
            lblrendatotal = new Label();
            btncalcular = new Button();
            txtqtdl = new TextBox();
            lblqtdl = new Label();
            SuspendLayout();
            // 
            // btnvoltar
            // 
            btnvoltar.Location = new Point(514, 352);
            btnvoltar.Name = "btnvoltar";
            btnvoltar.Size = new Size(75, 23);
            btnvoltar.TabIndex = 13;
            btnvoltar.Text = "voltar";
            btnvoltar.UseVisualStyleBackColor = true;
            btnvoltar.Click += btnvoltar_Click;
            // 
            // btnlimpar
            // 
            btnlimpar.Location = new Point(351, 352);
            btnlimpar.Name = "btnlimpar";
            btnlimpar.Size = new Size(75, 23);
            btnlimpar.TabIndex = 12;
            btnlimpar.Text = "limpar";
            btnlimpar.UseVisualStyleBackColor = true;
            btnlimpar.Click += btnlimpar_Click;
            // 
            // txttotal
            // 
            txttotal.Location = new Point(203, 155);
            txttotal.Name = "txttotal";
            txttotal.ReadOnly = true;
            txttotal.Size = new Size(100, 23);
            txttotal.TabIndex = 11;
            // 
            // lblrendatotal
            // 
            lblrendatotal.AutoSize = true;
            lblrendatotal.Location = new Point(47, 163);
            lblrendatotal.Name = "lblrendatotal";
            lblrendatotal.Size = new Size(100, 15);
            lblrendatotal.TabIndex = 10;
            lblrendatotal.Text = "O total a ser pago";
            // 
            // btncalcular
            // 
            btncalcular.Location = new Point(163, 352);
            btncalcular.Name = "btncalcular";
            btncalcular.Size = new Size(75, 23);
            btncalcular.TabIndex = 9;
            btncalcular.Text = "calcular";
            btncalcular.UseVisualStyleBackColor = true;
            btncalcular.Click += btncalcular_Click;
            // 
            // txtqtdl
            // 
            txtqtdl.Location = new Point(260, 78);
            txtqtdl.Name = "txtqtdl";
            txtqtdl.Size = new Size(100, 23);
            txtqtdl.TabIndex = 8;
            // 
            // lblqtdl
            // 
            lblqtdl.AutoSize = true;
            lblqtdl.Location = new Point(47, 86);
            lblqtdl.Name = "lblqtdl";
            lblqtdl.Size = new Size(172, 15);
            lblqtdl.TabIndex = 7;
            lblqtdl.Text = "Quatidade de livros comprados";
            // 
            // frmex2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(btnvoltar);
            Controls.Add(btnlimpar);
            Controls.Add(txttotal);
            Controls.Add(lblrendatotal);
            Controls.Add(btncalcular);
            Controls.Add(txtqtdl);
            Controls.Add(lblqtdl);
            Name = "frmex2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Exercício n°2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnvoltar;
        private Button btnlimpar;
        private TextBox txttotal;
        private Label lblrendatotal;
        private Button btncalcular;
        private TextBox txtqtdl;
        private Label lblqtdl;
    }
}