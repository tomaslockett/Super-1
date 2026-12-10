using BE;
using BLL;
using System;
using System.Windows.Forms;

namespace View
{
    public partial class Form1 : Form
    {
        private readonly BLL_Cliente BLLCliente = new BLL_Cliente();
        private readonly BLL_Producto BLLProdcuto = new BLL_Producto();
        private readonly BLL_Compra BLLCompra = new BLL_Compra();
        public Form1()
        {
            InitializeComponent();
            ConfigurarGrilla(dataGridViewCliente);
            ConfigurarGrilla(dataGridViewProducto);
            ConfigurarGrilla(dataGridViewCompras);
        }

        private Cliente ClienteSeleccionado() => dataGridViewCliente.CurrentRow?.DataBoundItem as Cliente;
        private Producto ProductoSeleccionado() => dataGridViewProducto.CurrentRow?.DataBoundItem as Producto;

        private void ConfigurarGrilla(DataGridView DGV)
        {
            DGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGV.MultiSelect = false;
            DGV.ReadOnly = true;
            DGV.AllowUserToAddRows = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                dataGridViewProducto.DataSource = BLLProdcuto.Listar();
                RefrescarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message);
            }
        }

        private void RefrescarClientes()
        {
            dataGridViewCliente.DataSource = null;
            dataGridViewCliente.DataSource = BLLCliente.Listar();
            //if (dataGridViewCliente.Columns["Borrado"] != null)
            //{
            //    dataGridViewCliente.Columns["Borrado"].Visible = false;
            //}

        }

        private void buttonAltaProducto_Click(object sender, EventArgs e)
        {
            try
            {
                var Cliente = ClienteSeleccionado() ?? throw new Exception("Seleccioná un cliente.");
                var Producto = ProductoSeleccionado() ?? throw new Exception("Seleccioná un producto.");

                if (!userControl1Cantidad.Validar())
                {
                    throw new Exception("Ingresá una cantidad numérica mayor a 0.");
                }


                BLLCompra.Alta(new Compra
                {
                    IdCliente = Cliente.id,
                    IdProducto = Producto.IdProducto,
                    Cantidad = int.Parse(userControl1Cantidad.Texto)
                });

                userControl1Cantidad.Texto = "";
                dataGridViewCompras.DataSource = null;
                dataGridViewCompras.DataSource = BLLCompra.Listar(Cliente.id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonAltaCliente_Click(object sender, EventArgs e)
        {
            try
            {
                BLLCliente.Alta(new Cliente { Nombre = textBoxNombre.Text.Trim() });
                textBoxNombre.Clear();
                RefrescarClientes();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void buttonModificar_Click(object sender, EventArgs e)
        {
            try
            {
                var cli = ClienteSeleccionado() ?? throw new Exception("Seleccioná un cliente.");
                cli.Nombre = textBoxNombre.Text.Trim();
                BLLCliente.Modificar(cli);
                RefrescarClientes();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void buttonBaja_Click(object sender, EventArgs e)
        {
            try
            {
                var Cliente = ClienteSeleccionado() ?? throw new Exception("Seleccioná un cliente.");
                BLLCliente.Baja(Cliente.id);
                textBoxNombre.Clear();
                RefrescarClientes();
            }
            catch (Exception ex) 
            { 
                MessageBox.Show(ex.Message); 
            }
        }

        private void dataGridViewCliente_SelectionChanged(object sender, EventArgs e)
        {
            var Cliente = ClienteSeleccionado();
            if (Cliente == null)
            {
                dataGridViewCompras.DataSource = null;
                return;
            }

            textBoxNombre.Text = Cliente.Nombre;
            dataGridViewCompras.DataSource = null;
            dataGridViewCompras.DataSource = BLLCompra.Listar(Cliente.id);
        }
    }
}
