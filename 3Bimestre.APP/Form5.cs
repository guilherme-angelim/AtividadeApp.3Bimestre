using System;
using System.Collections;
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
    public partial class frmex4 : Form
    {
        public frmex4()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            int codigo;
            string produto = "";
            double preco = 0;

            codigo = Convert.ToInt32(txtcod.Text);

            switch (codigo)
            {
                case 100:
                    produto = "cachorro quente";
                    preco = 25.00;
                    break;
                case 101:
                    produto = "bauru";
                    preco = 15.00;
                    break;
                case 102:
                    produto = "x-burguer";
                    preco = 35.00;
                    break;
                case 103:
                    produto = "triplo-xburguer";
                    preco = 47.00;
                    break;
                default:
                    MessageBox.Show("Código inválido");
                    produto = "";
                    preco = 0;
                    break;
            }

            txtnomep.Text = produto;
            txtpreco.Text = preco.ToString();




        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtnomep.Clear();
            txtcod.Clear();
            txtpreco.Clear();
            txtcod.Focus();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Hide();
            frmmenu menu = new frmmenu();
            menu.Show();
        }
    }
}
