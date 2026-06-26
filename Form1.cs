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

namespace Sistema_de_Restaurante
{
    public partial class FmrMenu : Form
    {
        public FmrMenu()
        {
            InitializeComponent();
        }

        private void btn_Categorias_Click(object sender, EventArgs e)
        {
            FmrCategorias categoriasForm = new FmrCategorias();
            categoriasForm.Show();
        }

        private void btn_Productos_Click(object sender, EventArgs e)
        {
            FmrProductos frm = new FmrProductos();
            frm.Show();
        }

        private void btn_Pedido_Click(object sender, EventArgs e)
        {
            FmrPedidos frm = new FmrPedidos();
            frm.Show();
        }

        private void btn_Detalle_del_pedido_Click(object sender, EventArgs e)
        {
            FmrDetalle_del_producto frm = new FmrDetalle_del_producto();
            frm.Show();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            FmrReportes frm = new FmrReportes();
            frm.Show();
        }

        private void FmrMenu_Load(object sender, EventArgs e)
        {
            pictureBox1.BorderStyle = BorderStyle.None;
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Anchor = AnchorStyles.None;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro de que desea salir del sistema?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
       "Sistema de Restaurante\nVersión 1.0",
       "Información",
       MessageBoxButtons.OK,
       MessageBoxIcon.Information);
        }
    }
}
