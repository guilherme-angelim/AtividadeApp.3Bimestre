namespace _3Bimestre.APP
{
    partial class frmmenu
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
            menuStrip1 = new MenuStrip();
            exercíciosToolStripMenuItem = new ToolStripMenuItem();
            tsmiex1 = new ToolStripMenuItem();
            tsmiex2 = new ToolStripMenuItem();
            tsmiex3 = new ToolStripMenuItem();
            tsmiex4 = new ToolStripMenuItem();
            tsmiex5 = new ToolStripMenuItem();
            tsmisair = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { exercíciosToolStripMenuItem, tsmisair });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // exercíciosToolStripMenuItem
            // 
            exercíciosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tsmiex1, tsmiex2, tsmiex3, tsmiex4, tsmiex5 });
            exercíciosToolStripMenuItem.Name = "exercíciosToolStripMenuItem";
            exercíciosToolStripMenuItem.Size = new Size(70, 20);
            exercíciosToolStripMenuItem.Text = "Exercícios";
            // 
            // tsmiex1
            // 
            tsmiex1.Name = "tsmiex1";
            tsmiex1.Size = new Size(180, 22);
            tsmiex1.Text = "Exercício n°1";
            tsmiex1.Click += tsmiex1_Click;
            // 
            // tsmiex2
            // 
            tsmiex2.Name = "tsmiex2";
            tsmiex2.Size = new Size(180, 22);
            tsmiex2.Text = "Exercício n°2";
            tsmiex2.Click += tsmiex2_Click;
            // 
            // tsmiex3
            // 
            tsmiex3.Name = "tsmiex3";
            tsmiex3.Size = new Size(180, 22);
            tsmiex3.Text = "Exercício n°3";
            tsmiex3.Click += tsmiex3_Click;
            // 
            // tsmiex4
            // 
            tsmiex4.Name = "tsmiex4";
            tsmiex4.Size = new Size(180, 22);
            tsmiex4.Text = "Exercício n°4";
            tsmiex4.Click += tsmiex4_Click;
            // 
            // tsmiex5
            // 
            tsmiex5.Name = "tsmiex5";
            tsmiex5.Size = new Size(180, 22);
            tsmiex5.Text = "Exercício n°5";
            tsmiex5.Click += tsmiex5_Click;
            // 
            // tsmisair
            // 
            tsmisair.Name = "tsmisair";
            tsmisair.Size = new Size(38, 20);
            tsmisair.Text = "Sair";
            tsmisair.Click += tsmisair_Click;
            // 
            // frmmenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmmenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem exercíciosToolStripMenuItem;
        private ToolStripMenuItem tsmiex1;
        private ToolStripMenuItem tsmiex2;
        private ToolStripMenuItem tsmiex3;
        private ToolStripMenuItem tsmiex4;
        private ToolStripMenuItem tsmisair;
        private ToolStripMenuItem tsmiex5;
    }
}