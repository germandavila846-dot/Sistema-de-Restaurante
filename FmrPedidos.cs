using Sistema_de_Restaurante.Datos;
using Sistema_de_Restaurante.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_de_Restaurante
{
    public partial class FmrPedidos : Form
    {

                PedidoDAO dAO = new PedidoDAO();

        public FmrPedidos()
        {
            InitializeComponent();
        }

        private void FmrPedidos_Load(object sender, EventArgs e)
        {
            CargarPedidos();

            cmbEstado.Items.Add("Pendiente");
            cmbEstado.Items.Add("En Proceso");
            cmbEstado.Items.Add("Completado");
            cmbEstado.Items.Add("Cancelado");
        }

        private void CargarPedidos()
        {
            dgv_Pedidos.DataSource = dAO.ObtenerPedidos();
        }

        private void btn_Crear_Pedido_Click(object sender, EventArgs e)
        {
            Pedido pedido = new Pedido();

            pedido.NombreCliente = txt_Cliente.Text;
            pedido.telefono = txt_telefono.Text;
            Limpiar();
            dAO.CrearPedido(pedido);
            MessageBox.Show("Pedido creado correctamente");
            
            CargarPedidos();
        }
        private void Limpiar()
        {
            txt_Cliente.Text = "";
            txt_telefono.Text = "";
            cmbEstado.SelectedIndex = -1;
        }

        private void btn_Cambiar_Estado_Click(object sender, EventArgs e)
        {

        }
    }
}
