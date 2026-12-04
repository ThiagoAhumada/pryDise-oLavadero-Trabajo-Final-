namespace pryDiseñoLavadero
{
    public partial class fmrLavados : Form
    {
        public fmrLavados()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void txtPatente_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtPatente_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && e.KeyChar != 8)
                if (e.KeyChar <= 64 || e.KeyChar >= 90)
                {
                    e.Handled = true;
                }
        }

        private void txtVehiculos_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }

        private void cboServicio_SelectedIndexChanged(object sender, EventArgs e)
        {



        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int precio = 0;
            string servicio = cboServicio.Text;

            switch (servicio)
            {
                case ("Lavado Completo"):
                    precio = 14000;
                    break;

                case ("Lavado Exterior"):
                    precio = 8000;
                    break;

                case ("Lavado con Encerado"):
                    precio = 20000;
                    break;

            }
            lblSubtotal.Text = precio.ToString("N2");

            string cliente = (txtCliente.Text);
            if (cliente == "")
            {
                MessageBox.Show("Tiene que completar el cliente para poder continuar");
                txtCliente.Clear();
                txtCliente.Focus();
            }

            if (servicio == "")
            {
                MessageBox.Show("Tiene que seleccionar un servicio para poder continuar");
                cboServicio.Focus();
            }
            if (txtVehiculos.Text == "")
            {
                MessageBox.Show("Ingrese la cantidad de vehículos");
                txtVehiculos.Focus();
                return;
            }
            int cantidad = int.Parse(txtVehiculos.Text);

            if (cantidad < 1 || cantidad > 5)
            {
                MessageBox.Show("La cantidad debe estar entre 1 y 5");
                txtVehiculos.Focus();
                return;
            }
            if (!rdbNormal.Checked && !rdbExpress.Checked)
            {
                MessageBox.Show("Seleccione el tipo de entrega");
                rdbNormal.Focus();
                return;
            }
            decimal subtotal = 0;
            decimal recargo = 0;

            if (rdbExpress.Checked)
            {
                recargo = subtotal * 0.25m;
            }
            decimal porcentaje = 0;

            if (cantidad >= 2 && cantidad <= 3)
            {
                porcentaje = 0.10m;
            }
            else if (cantidad >= 4 && cantidad <= 5)
            {
                porcentaje = 0.15m;
            }

            if (chkClienteFrecuente.Checked)
            {
                porcentaje = porcentaje + 0.05m;
            }

            decimal descuento = subtotal * porcentaje;
            decimal total = subtotal + recargo - descuento;
            
            lblSubtotal.Text = "Subtotal: $" + subtotal.ToString("N2");
            lblRecargo.Text = "Recargo: $" + recargo.ToString("N2");
            lblDescuento.Text = "Descuento: $" + descuento.ToString("N2");
            lblTotal.Text = "Total: $" + total.ToString("N2");
        }
        

        private void txtCliente_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
