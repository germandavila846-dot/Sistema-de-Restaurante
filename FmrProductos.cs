using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema_de_Restaurante.Datos;
using Sistema_de_Restaurante.Entidades;

namespace Sistema_de_Restaurante
{
    public partial class FmrProductos : Form
    {

        CategoriaDAO categoriaDAO = new CategoriaDAO();
        ProductoDAO productoDAO = new ProductoDAO();
        int productoId = 0;
        public FmrProductos()
        {
            InitializeComponent();
        }

        private void FmrProductos_Load(object sender, EventArgs e)
        {
            CargarCategoria();
            CargarProductos();

        }
        private void CargarCategoria()
        {
           cmb_Categorias.DataSource= categoriaDAO.ObtenerCategorias();

            cmb_Categorias.DisplayMember = "Nombre";
            cmb_Categorias.ValueMember = "CategoriaID";
        }
        private void CargarProductos()
        {
            dgvProductos.DataSource = productoDAO.ObtenerProductos();

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Producto producto = new Producto();

            producto.categoriaID =

                Convert.ToInt32(cmb_Categorias.SelectedValue);

            producto.nombre =

                txtNombre.Text;

            producto.precio =

                Convert.ToDecimal(txtPrecio.Text);

            producto.disponible  =

                chkDisponible.Checked;

            productoDAO.insertarProductos(producto);

            MessageBox.Show(

                "Producto guardado correctamente");

            CargarProductos();

            txtNombre.Clear();

            txtPrecio.Clear();

            chkDisponible.Checked = false;

        }

        private void dgv_productos_CellClick(

            object sender,

            DataGridViewCellEventArgs e)

        {

            if (e.RowIndex >= 0)

            {

                productoId = Convert.ToInt32(

                    dgvProductos.Rows[e.RowIndex]

                    .Cells["ProductoID"].Value);

                cmb_Categorias.SelectedValue =

                    dgvProductos.Rows[e.RowIndex]

                    .Cells["CategoriaID"].Value;

                txtNombre.Text =

                    dgvProductos.Rows[e.RowIndex]

                    .Cells["Producto"].Value.ToString();

                txtPrecio.Text =

                    dgvProductos.Rows[e.RowIndex]

                    .Cells["Precio"].Value.ToString();

                chkDisponible.Checked =

                    Convert.ToBoolean(

                    dgvProductos.Rows[e.RowIndex]

                    .Cells["Disponible"].Value);
            }
    }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Producto producto = new Producto();
            producto.productoID = productoId;
            producto.categoriaID = Convert.ToInt32(cmb_Categorias.SelectedValue);
            producto.nombre = txtNombre.Text;
            producto.precio = Convert.ToDecimal(txtPrecio.Text);
            producto.disponible = chkDisponible.Checked;

            productoDAO.ActualizarProducto(producto);

            MessageBox.Show("Producto actualizado correctamente");

            CargarProductos();

            txtNombre.Clear();
            txtPrecio.Clear();
            chkDisponible.Checked = false;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (productoId > 0)
            {
                productoDAO.EliminarProducto(productoId);
                MessageBox.Show("Producto eliminado correctamente");
                CargarProductos();
                txtNombre.Clear();
                txtPrecio.Clear();
                chkDisponible.Checked = false;
            }
            else
            {
                MessageBox.Show("Seleccione un producto para eliminar");
            }
        }
    }
}
