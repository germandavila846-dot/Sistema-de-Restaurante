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
    public partial class FmrCategorias : Form
    {
        CategoriaDAO categoriaDAO = new CategoriaDAO();
        int categoriaID = 0;
        public FmrCategorias()
        {
            InitializeComponent();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Categoria categoria = new Categoria();
            categoria.categoriaID = categoriaID;
            categoria.nombre = txt_Nombre.Text;
            categoria.Descripcion = txt_Descripcion.Text;

            categoriaDAO.ActualizarCategoria(categoria);
            MessageBox.Show("Categoria Actualizada Correctamente");
            CargarCategoria();
        }

        private void FmrCategorias_Load(object sender, EventArgs e)
        {
            CargarCategoria();
        }

        private void CargarCategoria()
        {
            dgvCategorias.DataSource=
                categoriaDAO.ObtenerCategorias();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Categoria categoria = new Categoria();
            categoria.nombre = txt_Nombre.Text;
            categoria.Descripcion = txt_Descripcion.Text;

            categoriaDAO.InsertarCategoria(categoria);
            MessageBox.Show("Categoria Guardada Correctamente");
            CargarCategoria();
            txt_Nombre.Clear();
            txt_Descripcion.Clear();
        }

        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
               categoriaID = Convert.ToInt32(dgvCategorias.Rows[e.RowIndex].Cells["categoriaID"].Value);
                txt_Nombre.Text = dgvCategorias.Rows[e.RowIndex].Cells["nombre"].Value.ToString();
                txt_Descripcion.Text = dgvCategorias.Rows[e.RowIndex].Cells["Descripcion"].Value.ToString();
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {

        }
    }
}
