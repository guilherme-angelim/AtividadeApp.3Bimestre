namespace _3Bimestre.APP
{
    public partial class frmex1 : Form
    {
        public frmex1()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            double publico, tik_popular, tik_geral, tik_arquibancada, tik_cadeiras, rendapopular = 0, rendageral = 0, rendaarquibancada = 0, rendacadeiras = 0, rendatotal = 0;
            publico = Convert.ToDouble(txtqtd.Text);
            tik_popular = publico * 0.10;
            tik_geral = publico * 0.50;
            tik_arquibancada = publico * 0.30;
            tik_cadeiras = publico * 0.10;

            if (tik_popular > 0)
            {
                rendapopular = tik_popular * 5;
            }
            if (tik_geral > 0)
            {
                rendageral = tik_geral * 10;
            }
            if (tik_arquibancada > 0)
            {
                rendaarquibancada = tik_arquibancada * 20;
            }
            if (tik_cadeiras > 0)
            {
                rendacadeiras = tik_cadeiras * 30;
            }

            rendatotal = rendacadeiras + rendaarquibancada + rendageral + rendapopular;
            txtrendatotal.Text = rendatotal.ToString();


        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtqtd.Clear();
            txtrendatotal.Clear();
            txtqtd.Focus();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Hide();
            frmmenu menu = new frmmenu();
            menu.Show();
        }
    }
}
