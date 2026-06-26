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
    public partial class FmrDetalle_del_producto : Form
    {
        public FmrDetalle_del_producto()
        {
            InitializeComponent();
        }

        private void FmrDetalle_del_producto_Load(object sender, EventArgs e)
        {
            CargarPedidos();
            CargarProductos();
            CargarDetalle();
        }

        private void CargarPedidos()
        {
            PedidoDAO dAO = new PedidoDAO();
            cmbPedido.DataSource = dAO.ObtenerPedidos();
            cmbPedido.DisplayMember = "NombreCliente";  
            cmbPedido.ValueMember = "PedidoID"; 
        }

        private void CargarProductos()
        {
            ProductoDAO dAO = new ProductoDAO();
            cmbProducto.DataSource = dAO.ObtenerProductos();
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.ValueMember = "ProductoID";
        }

        private void CargarDetalle()
        {
            Detalle_Del_PedidoDAO dAO = new Detalle_Del_PedidoDAO();
            dgvDetalle_producto.DataSource = dAO.ObtenerDetalle();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Detalle_Del_Pedido detalle = new Detalle_Del_Pedido();
            detalle.pedidoID = Convert.ToInt32(cmbPedido.SelectedValue);
            detalle.productoID = Convert.ToInt32(cmbProducto.SelectedValue);    
            detalle.cantidad = Convert.ToInt32(nudCantidad.Text);
            Detalle_Del_PedidoDAO dAO = new Detalle_Del_PedidoDAO();
            MessageBox.Show("Detalle agregado correctamente");
            dgvDetalle_producto.DataSource = dAO.ObtenerDetalle();
        }

        private void btn_Actualizar_Click(object sender, EventArgs e)
        {
            Detalle_Del_Pedido detalle = new Detalle_Del_Pedido();
            detalle.DetalleID = Convert.ToInt32(dgvDetalle_producto.CurrentRow.Cells["DetalleID"].Value);
            detalle.pedidoID = Convert.ToInt32(cmbPedido.SelectedValue);
            detalle.productoID = Convert.ToInt32(cmbProducto.SelectedValue);
            detalle.cantidad = Convert.ToInt32(nudCantidad.Text);

            Detalle_Del_PedidoDAO dAO = new Detalle_Del_PedidoDAO();
           dAO.ActualizarDetalle(detalle);

            MessageBox.Show("Detalle actualizado correctamente");
            dgvDetalle_producto.DataSource = dAO.ObtenerDetalle();
        }

        private void btn_Eliminar_Click(object sender, EventArgs e)
        {
            int detalleID = Convert.ToInt32(dgvDetalle_producto.CurrentRow.Cells["DetalleID"].Value);
            Detalle_Del_PedidoDAO dAO = new Detalle_Del_PedidoDAO();
            dAO.EliminarDetalle(detalleID);
            MessageBox.Show("Detalle eliminado correctamente");
            dgvDetalle_producto.DataSource = dAO.ObtenerDetalle();
        }
    }
}



