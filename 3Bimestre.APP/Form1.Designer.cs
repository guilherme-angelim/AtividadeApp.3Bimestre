namespace _3Bimestre.APP
{
    partial class frmex1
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
            lblqtd = new Label();
            txtqtd = new TextBox();
            btncalcular = new Button();
            txtrendatotal = new TextBox();
            lblrendatotal = new Label();
            btnlimpar = new Button();
            btnvoltar = new Button();
            SuspendLayout();
            // 
            // lblqtd
            // 
            lblqtd.AutoSize = true;
            lblqtd.Location = new Point(50, 82);
            lblqtd.Name = "lblqtd";
            lblqtd.Size = new Size(122, 15);
            lblqtd.TabIndex = 0;
            lblqtd.Text = "Quatidade de pessoas";
            // 
            // txtqtd
            // 
            txtqtd.Location = new Point(238, 74);
            txtqtd.Name = "txtqtd";
            txtqtd.Size = new Size(100, 23);
            txtqtd.TabIndex = 1;
            // 
            // btncalcular
            // 
            btncalcular.Location = new Point(141, 348);
            btncalcular.Name = "btncalcular";
            btncalcular.Size = new Size(75, 23);
            btncalcular.TabIndex = 2;
            btncalcular.Text = "calcular";
            btncalcular.UseVisualStyleBackColor = true;
            btncalcular.Click += btncalcular_Click;
            // 
            // txtrendatotal
            // 
            txtrendatotal.Location = new Point(238, 151);
            txtrendatotal.Name = "txtrendatotal";
            txtrendatotal.ReadOnly = true;
            txtrendatotal.Size = new Size(100, 23);
            txtrendatotal.TabIndex = 4;
            // 
            // lblrendatotal
            // 
            lblrendatotal.AutoSize = true;
            lblrendatotal.Location = new Point(61, 159);
            lblrendatotal.Name = "lblrendatotal";
            lblrendatotal.Size = new Size(92, 15);
            lblrendatotal.TabIndex = 3;
            lblrendatotal.Text = "Renda total é de";
            // 
            // btnlimpar
            // 
            btnlimpar.Location = new Point(329, 348);
            btnlimpar.Name = "btnlimpar";
            btnlimpar.Size = new Size(75, 23);
            btnlimpar.TabIndex = 5;
            btnlimpar.Text = "limpar";
            btnlimpar.UseVisualStyleBackColor = true;
            btnlimpar.Click += btnlimpar_Click;
            // 
            // btnvoltar
            // 
            btnvoltar.Location = new Point(492, 348);
            btnvoltar.Name = "btnvoltar";
            btnvoltar.Size = new Size(75, 23);
            btnvoltar.TabIndex = 6;
            btnvoltar.Text = "voltar";
            btnvoltar.UseVisualStyleBackColor = true;
            btnvoltar.Click += btnvoltar_Click;
            // 
            // frmex1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(btnvoltar);
            Controls.Add(btnlimpar);
            Controls.Add(txtrendatotal);
            Controls.Add(lblrendatotal);
            Controls.Add(btncalcular);
            Controls.Add(txtqtd);
            Controls.Add(lblqtd);
            Name = "frmex1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Exercício 1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblqtd;
        private TextBox txtqtd;
        private Button btncalcular;
        private TextBox txtrendatotal;
        private Label lblrendatotal;
        private Button btnlimpar;
        private Button btnvoltar;
    }
}
