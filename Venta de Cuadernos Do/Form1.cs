using MySql.Data.MySqlClient;

namespace Venta_de_Cuadernos_Do
{
    public partial class Form1 : Form
    {
        int numero = 1;
        double subtotalGeneral = 0;

        //Conexion 
        MySqlConnection conn = new MySqlConnection("server=127.0.0.1;port=3306;database=Ventas;user=root;password=Belindapg10082006;");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboProducto.Items.Add("Cuadernos Justus");
            cboProducto.Items.Add("Cuadernos College");
            cboProducto.Items.Add("Cuadernos David");

            try
            {
                conn.Open();
                MessageBox.Show("Conectado correctamente");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR REAL: " + ex.Message);
            }
        }

        private void btnComprar_Click(object sender, EventArgs e)
        {
            string producto = cboProducto.Text;
            int cantidad = int.Parse(txtCantidad.Text);
            double precio = 0;

            if (producto == "Cuadernos Justus")
                precio = 5.90;

            if (producto == "Cuadernos College")
                precio = 7.00;

            if (producto == "Cuadernos David")
                precio = 6.50;

            double subtotal = precio * cantidad;
            
            //Conexion
            conn.Open();

            string query = "INSERT INTO compras(producto, cantidad, precio, subtotal) VALUES (@producto, @cantidad, @precio, @subtotal)";

            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@producto", producto);
            cmd.Parameters.AddWithValue("@cantidad", cantidad);
            cmd.Parameters.AddWithValue("@precio", precio);
            cmd.Parameters.AddWithValue("@subtotal", subtotal);

            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Compra guardada en la base de datos");

            lstNumero.Items.Add(numero);
            lstDescripción.Items.Add(producto);
            lstPrecio.Items.Add(precio);
            lstCantidad.Items.Add(cantidad);
            lstSubtotal.Items.Add(subtotal);

            numero++;

            subtotalGeneral += subtotal;

            double descuento = subtotalGeneral * 0.10;
            double neto = subtotalGeneral - descuento;

            txtSubtotal.Text = subtotalGeneral.ToString();
            txtDescuento.Text = descuento.ToString();
            txtNeto.Text = neto.ToString();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            lstNumero.Items.Clear();
            lstDescripción.Items.Clear();
            lstPrecio.Items.Clear();
            lstCantidad.Items.Clear();
            lstSubtotal.Items.Clear();

            lblSubtotal.Text = "0";
            lblDescuento.Text = "0";
            lblNeto.Text = "0";

            numero = 1;
            subtotalGeneral = 0;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblNeto_Click(object sender, EventArgs e)
        {

        }
    }
}
