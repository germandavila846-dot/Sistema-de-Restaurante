
namespace Sistema_de_Restaurante
{
    partial class FmrMenu
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Panel panelSuperior;
        private System.Windows.Forms.Label lblTitulo;

        private System.Windows.Forms.Button btn_Categorias;
        private System.Windows.Forms.Button btn_Productos;
        private System.Windows.Forms.Button btn_Pedido;
        private System.Windows.Forms.Button btn_Detalle_del_pedido;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.Button btnSalir;

        /// <summary>
        /// Limpiar recursos.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador

        private void InitializeComponent()
        {
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btn_Categorias = new System.Windows.Forms.Button();
            this.btn_Productos = new System.Windows.Forms.Button();
            this.btn_Pedido = new System.Windows.Forms.Button();
            this.btn_Detalle_del_pedido = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.panelSuperior = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelMenu.SuspendLayout();
            this.panelSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.panelMenu.Controls.Add(this.btn_Categorias);
            this.panelMenu.Controls.Add(this.btn_Productos);
            this.panelMenu.Controls.Add(this.btn_Pedido);
            this.panelMenu.Controls.Add(this.btn_Detalle_del_pedido);
            this.panelMenu.Controls.Add(this.btnReportes);
            this.panelMenu.Controls.Add(this.btnSalir);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 80);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(230, 669);
            this.panelMenu.TabIndex = 0;
            // 
            // btn_Categorias
            // 
            this.btn_Categorias.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(110)))), ((int)(((byte)(99)))));
            this.btn_Categorias.FlatAppearance.BorderSize = 0;
            this.btn_Categorias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Categorias.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Categorias.ForeColor = System.Drawing.Color.White;
            this.btn_Categorias.Location = new System.Drawing.Point(15, 30);
            this.btn_Categorias.Name = "btn_Categorias";
            this.btn_Categorias.Size = new System.Drawing.Size(200, 50);
            this.btn_Categorias.TabIndex = 0;
            this.btn_Categorias.Text = "Categorías";
            this.btn_Categorias.UseVisualStyleBackColor = false;
            this.btn_Categorias.Click += new System.EventHandler(this.btn_Categorias_Click);
            // 
            // btn_Productos
            // 
            this.btn_Productos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(110)))), ((int)(((byte)(99)))));
            this.btn_Productos.FlatAppearance.BorderSize = 0;
            this.btn_Productos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Productos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Productos.ForeColor = System.Drawing.Color.White;
            this.btn_Productos.Location = new System.Drawing.Point(15, 95);
            this.btn_Productos.Name = "btn_Productos";
            this.btn_Productos.Size = new System.Drawing.Size(200, 50);
            this.btn_Productos.TabIndex = 1;
            this.btn_Productos.Text = "Productos";
            this.btn_Productos.UseVisualStyleBackColor = false;
            this.btn_Productos.Click += new System.EventHandler(this.btn_Productos_Click);
            // 
            // btn_Pedido
            // 
            this.btn_Pedido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(110)))), ((int)(((byte)(99)))));
            this.btn_Pedido.FlatAppearance.BorderSize = 0;
            this.btn_Pedido.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Pedido.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Pedido.ForeColor = System.Drawing.Color.White;
            this.btn_Pedido.Location = new System.Drawing.Point(15, 160);
            this.btn_Pedido.Name = "btn_Pedido";
            this.btn_Pedido.Size = new System.Drawing.Size(200, 50);
            this.btn_Pedido.TabIndex = 2;
            this.btn_Pedido.Text = "Pedidos";
            this.btn_Pedido.UseVisualStyleBackColor = false;
            this.btn_Pedido.Click += new System.EventHandler(this.btn_Pedido_Click);
            // 
            // btn_Detalle_del_pedido
            // 
            this.btn_Detalle_del_pedido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(110)))), ((int)(((byte)(99)))));
            this.btn_Detalle_del_pedido.FlatAppearance.BorderSize = 0;
            this.btn_Detalle_del_pedido.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Detalle_del_pedido.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Detalle_del_pedido.ForeColor = System.Drawing.Color.White;
            this.btn_Detalle_del_pedido.Location = new System.Drawing.Point(15, 225);
            this.btn_Detalle_del_pedido.Name = "btn_Detalle_del_pedido";
            this.btn_Detalle_del_pedido.Size = new System.Drawing.Size(200, 50);
            this.btn_Detalle_del_pedido.TabIndex = 3;
            this.btn_Detalle_del_pedido.Text = "Detalle Pedido";
            this.btn_Detalle_del_pedido.UseVisualStyleBackColor = false;
            this.btn_Detalle_del_pedido.Click += new System.EventHandler(this.btn_Detalle_del_pedido_Click);
            // 
            // btnReportes
            // 
            this.btnReportes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(110)))), ((int)(((byte)(99)))));
            this.btnReportes.FlatAppearance.BorderSize = 0;
            this.btnReportes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReportes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReportes.ForeColor = System.Drawing.Color.White;
            this.btnReportes.Location = new System.Drawing.Point(15, 290);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(200, 50);
            this.btnReportes.TabIndex = 4;
            this.btnReportes.Text = "Reportes";
            this.btnReportes.UseVisualStyleBackColor = false;
            this.btnReportes.Click += new System.EventHandler(this.btnReportes_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.Firebrick;
            this.btnSalir.FlatAppearance.BorderSize = 0;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(15, 600);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(200, 50);
            this.btnSalir.TabIndex = 5;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // panelSuperior
            // 
            this.panelSuperior.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(64)))), ((int)(((byte)(51)))));
            this.panelSuperior.Controls.Add(this.lblTitulo);
            this.panelSuperior.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSuperior.Location = new System.Drawing.Point(0, 0);
            this.panelSuperior.Name = "panelSuperior";
            this.panelSuperior.Size = new System.Drawing.Size(1200, 80);
            this.panelSuperior.TabIndex = 1;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(25, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(478, 41);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "SISTEMA DE COMIDAS RAPIDAS";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Sistema_de_Restaurante.Properties.Resources._1c65511a_4416_46ca_88bd_dae979fed1ab;
            this.pictureBox1.Location = new System.Drawing.Point(396, 175);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(598, 445);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // FmrMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1200, 749);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.panelSuperior);
            this.Name = "FmrMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Restaurante";
            this.Load += new System.EventHandler(this.FmrMenu_Load);
            this.panelMenu.ResumeLayout(false);
            this.panelSuperior.ResumeLayout(false);
            this.panelSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

