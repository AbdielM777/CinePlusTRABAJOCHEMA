using CinePlus.Clases;

namespace CinePlus
{
    public partial class Form1 : Form
    {
        Cine cine = new Cine();
        Funcion funcionActual;

        public Form1()
        {
            InitializeComponent();
        }

        private void MostrarBoletos()
        {
            dgvBoletos.DataSource = null;
            dgvBoletos.DataSource = cine.ObtenerBoletos(funcionActual);
        }

        private void MostrarEstado()
        {
            var (ocupados, libres) = cine.ObtenerEstado(funcionActual);
            lblEstado.Text = $"Ocupados: {ocupados} | Libres: {libres}";
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            cbFunciones.Items.AddRange(cine.ObtenerFunciones().ToArray());

        }

        private void btnComprar_Click_1(object sender, EventArgs e)
        {
            if (funcionActual == null)
            {
                MessageBox.Show("Selecciona una función primero.");
                return;
            }

            if (!int.TryParse(txtAsiento.Text, out int asiento))
            {
                MessageBox.Show("Número de asiento inválido.");
                return;
            }

            if (cine.ComprarBoleto(funcionActual, asiento))
                MessageBox.Show("Boleto comprado con éxito.");
            else
                MessageBox.Show("Asiento ocupado.");

            MostrarBoletos();
            MostrarEstado();
        }

        private void dgvBoletos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtAsiento_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbFunciones_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            funcionActual = cine.BuscarFuncion(cbFunciones.Text);
            MostrarBoletos();
            MostrarEstado();
        }
    }
}
