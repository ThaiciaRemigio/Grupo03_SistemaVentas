using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grupo03_SistemaVentas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 4;
            dataGridView1.Columns[0].Name = "Producto";
            dataGridView1.Columns[1].Name = "Precio";
            dataGridView1.Columns[2].Name = "Cantidad";
            dataGridView1.Columns[3].Name = "Total";

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            double precio;
            int cantidad;

            precio = Convert.ToDouble(txtPrecio.Text);
            cantidad = Convert.ToInt32(txtCantidad.Text);

            double total = precio * cantidad;

            dataGridView1.Rows.Add(
              txtProducto.Text,
              precio,
              cantidad,
              total
            );

            MessageBox.Show("Venta registrada");
        }
    }
}
