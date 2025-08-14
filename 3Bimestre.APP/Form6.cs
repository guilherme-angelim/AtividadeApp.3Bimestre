using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3Bimestre.APP
{
    public partial class frmex5 : Form
    {
        public frmex5()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            Double peso, altura, imc;
            string result = "";

            peso = Convert.ToDouble(txtpeso.Text);
            altura = Convert.ToDouble(txtaltura.Text);

            imc = peso / Math.Pow(altura, 2);

            if (imc < 17)
            {
                result = "Magreza severa!";
            }
            else if (imc >= 17 & imc < 18.5)
            {
                result = "Magreza leve!";
            }
            else if (imc >= 18.5 & imc < 25)
            {
                result = "Peso normal";

            }
            else if (imc >= 25 & imc < 30)
            {
                result = "Sobrepeso!";
            }
            else if (imc >= 30 & imc < 35)
            {
                result = "Obesidade classe I";
            }
            else if (imc >= 35 & imc < 40)
            {
                result = "Obesidade classe II";
            }
            else
            {
                result = "Obesidade classe III";
            }

            txtimc.Text = result;
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtaltura.Clear();
            txtpeso.Clear();
            txtimc.Clear();
            txtaltura.Focus();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Hide();
            frmmenu menu = new frmmenu();
            menu.Show();
        }
    }
}
