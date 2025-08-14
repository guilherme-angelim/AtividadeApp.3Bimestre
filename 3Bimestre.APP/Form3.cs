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
    public partial class frmex2 : Form
    {
        public frmex2()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            double livro, result, unit = 0;
            livro = Convert.ToDouble(txtqtdl.Text);

            if (livro > 10)
            {
                unit = 8;
            }
            else
            {
                unit = 12;
            }

            result = unit * livro;
            txttotal.Text = result.ToString();
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtqtdl.Clear();
            txttotal.Clear();
            txtqtdl.Focus();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Hide();
            frmmenu menu = new frmmenu();
            menu.Show();
        }
    }
}
