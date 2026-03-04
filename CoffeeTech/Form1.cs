using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeTech
{
    public partial class Form1 : Form
    {
        double saldo = 0;
        double precioFinal = 0;
        string productoSeleccionado = "";

        string conexion = "Server=DESKTOP-CEC7C88\\ADONAY;Database=CoffeeTechDB;Trusted_Connection=True;";

        public Form1()
        {
            InitializeComponent();
        }

        // BOTONES DINERO
        private void btn1_Click(object sender, EventArgs e)
        {
            saldo += 1;
            ActualizarSaldo();
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            saldo += 5;
            ActualizarSaldo();
        }

        private void btn10_Click(object sender, EventArgs e)
        {
            saldo += 10;
            ActualizarSaldo();
        }

        private void ActualizarSaldo()
        {
            lblSaldo.Text = "Saldo: $" + saldo.ToString("0.00");
        }

        // OBTENER PRECIO DESDE BD
        private double ObtenerPrecioDesdeBD(string nombreProducto)
        {
            double precio = 0;

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT Precio FROM Productos WHERE Nombre = @nombre", con);

                cmd.Parameters.AddWithValue("@nombre", nombreProducto);
                object result = cmd.ExecuteScalar();

                if (result != null)
                    precio = Convert.ToDouble(result);
            }

            return precio;
        }

        // DESCONTAR STOCK
        private void DescontarStock(string producto)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Productos SET Stock = Stock - 1 WHERE Nombre = @nombre AND Stock > 0",
                    con);

                cmd.Parameters.AddWithValue("@nombre", producto);
                cmd.ExecuteNonQuery();
            }
        }

        // GUARDAR VENTA
        private void GuardarVenta(string producto, double precio)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Ventas (Producto, Precio, Fecha) VALUES (@producto, @precio, GETDATE())",
                    con);

                cmd.Parameters.AddWithValue("@producto", producto);
                cmd.Parameters.AddWithValue("@precio", precio);

                cmd.ExecuteNonQuery();
            }
        }

        // BOTON COMPRAR
        private void btnComprar_Click(object sender, EventArgs e)
        {
            productoSeleccionado = "";

            if (rbNegro.Checked) productoSeleccionado = "Café Negro";
            else if (rbLeche.Checked) productoSeleccionado = "Café con Leche";
            else if (rbCapuccino.Checked) productoSeleccionado = "Capuccino";
            else if (rbLatte.Checked) productoSeleccionado = "Latte";
            else if (rbChocolate.Checked) productoSeleccionado = "Chocolate Caliente";
            else
            {
                MessageBox.Show("Seleccione un café");
                return;
            }

            precioFinal = ObtenerPrecioDesdeBD(productoSeleccionado);

            if (rbMediano.Checked) precioFinal += 0.50;
            if (rbGrande.Checked) precioFinal += 1.00;
            if (chkCrema.Checked) precioFinal += 0.25;

            if (saldo >= precioFinal)
            {
                saldo -= precioFinal;
                ActualizarSaldo();

                DescontarStock(productoSeleccionado);
                GuardarVenta(productoSeleccionado, precioFinal);

                btnComprar.Enabled = false;
                MessageBox.Show("☕ Preparando tu café...");
                timer1.Start();
            }
            else
            {
                MessageBox.Show("❌ Dinero insuficiente");
            }
        }

        // TIMER 3 SEGUNDOS
        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            btnComprar.Enabled = true;

            MessageBox.Show("✅ Tu café está listo. ¡Disfrútalo!");

            LimpiarSeleccion();
        }

        private void LimpiarSeleccion()
        {
            rbNegro.Checked = false;
            rbLeche.Checked = false;
            rbCapuccino.Checked = false;
            rbLatte.Checked = false;
            rbChocolate.Checked = false;

            rbPequeno.Checked = false;
            rbMediano.Checked = false;
            rbGrande.Checked = false;

            chkCrema.Checked = false;
        }

        // BOTON INTEGRANTES
        private void btnIntegrantes_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Proyecto: CoffeeTech\n\n" +
                "Integrantes:\n" +
                "- Ingeniero Jose Adonay Martinez Martinez\n" +
                "- Ingeniero Adrian enrique rodriguez montalvo\n",
                "Información",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}