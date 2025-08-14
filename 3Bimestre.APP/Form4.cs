using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3Bimestre.APP
{
    public partial class frmex3 : Form
    {
        public frmex3()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            Double salario, resul, abono = 0;
            String nome;
            char genero;
            int idade;

            nome = Convert.ToString(txtnome.Text);
            genero = Convert.ToChar(txtsexo.Text);
            idade = Convert.ToInt32(txtidade.Text);
            salario = Convert.ToDouble(txtsalario.Text);

            if (genero == 'M')
                if (idade >= 30)
                {
                    abono = 100;
                }
                else
                {
                    abono = 50;
                }
            if (genero == 'F')
                if (idade >= 30)
                {
                    abono = 200;
                }
                else
                {
                    abono = 100;
                }
            resul = abono + salario;
            txtatualizado.Text = resul.ToString();
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtatualizado.Clear();
            txtidade.Clear();
            txtnome.Clear();
            txtsalario.Clear();
            txtsexo.Clear();
            txtnome.Focus();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Hide();
            frmmenu menu = new frmmenu();
            menu.Show();
        }
    }
}
