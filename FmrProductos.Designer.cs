namespace Sistema_de_Restaurante
{
    partial class FmrProductos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmb_Categorias = new System.Windows.Forms.ComboBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.chkDisponible = new System.Windows.Forms.CheckBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panelForm = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.panelForm.SuspendLayout();
            this.SuspendLayout();

            // ── Paleta ────────────────────────────────────────────────────
            System.Drawing.Color rojo = System.Drawing.Color.FromArgb(204, 34, 0);
            System.Drawing.Color rojoOscuro = System.Drawing.Color.FromArgb(122, 16, 0);
            System.Drawing.Color naranja = System.Drawing.Color.FromArgb(224, 80, 32);
            System.Drawing.Color amarillo = System.Drawing.Color.FromArgb(245, 168, 0);
            System.Drawing.Color verde = System.Drawing.Color.FromArgb(34, 139, 34);
            System.Drawing.Color crema = System.Drawing.Color.FromArgb(255, 248, 240);
            System.Drawing.Color cremaAlter = System.Drawing.Color.FromArgb(255, 243, 224);
            System.Drawing.Color textOscuro = System.Drawing.Color.FromArgb(42, 18, 0);
            System.Drawing.Color blanco = System.Drawing.Color.White;

            // ── panelHeader ───────────────────────────────────────────────
            this.panelHeader.BackColor = rojo;
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 52;
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.TabIndex = 20;
            this.panelHeader.Controls.Add(this.label1);

            // ── label1 (título en header) ─────────────────────────────────
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13F,
                                        System.Drawing.FontStyle.Bold,
                                        System.Drawing.GraphicsUnit.Point);
            this.label1.ForeColor = blanco;
            this.label1.Location = new System.Drawing.Point(16, 13);
            this.label1.Name = "label1";
            this.label1.TabIndex = 0;
            this.label1.Text = "🍔  Gestión de Productos";

            // ── panelForm ─────────────────────────────────────────────────
            this.panelForm.BackColor = crema;
            this.panelForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelForm.Location = new System.Drawing.Point(12, 62);
            this.panelForm.Name = "panelForm";
            this.panelForm.Size = new System.Drawing.Size(760, 220);
            this.panelForm.TabIndex = 21;
            this.panelForm.Controls.Add(this.label2);
            this.panelForm.Controls.Add(this.cmb_Categorias);
            this.panelForm.Controls.Add(this.label3);
            this.panelForm.Controls.Add(this.txtNombre);
            this.panelForm.Controls.Add(this.label4);
            this.panelForm.Controls.Add(this.txtPrecio);
            this.panelForm.Controls.Add(this.chkDisponible);
            this.panelForm.Controls.Add(this.btnGuardar);
            this.panelForm.Controls.Add(this.btnActualizar);
            this.panelForm.Controls.Add(this.btnEliminar);

            // ── label2 (Categorías) ───────────────────────────────────────
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.5F,
                                        System.Drawing.FontStyle.Bold,
                                        System.Drawing.GraphicsUnit.Point);
            this.label2.ForeColor = rojoOscuro;
            this.label2.Location = new System.Drawing.Point(16, 16);
            this.label2.Name = "label2";
            this.label2.TabIndex = 1;
            this.label2.Text = "Categoría:";

            // ── cmb_Categorias ────────────────────────────────────────────
            this.cmb_Categorias.BackColor = blanco;
            this.cmb_Categorias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_Categorias.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmb_Categorias.ForeColor = textOscuro;
            this.cmb_Categorias.FormattingEnabled = true;
            this.cmb_Categorias.Location = new System.Drawing.Point(110, 13);
            this.cmb_Categorias.Name = "cmb_Categorias";
            this.cmb_Categorias.Size = new System.Drawing.Size(180, 25);
            this.cmb_Categorias.TabIndex = 2;

            // ── label3 (Nombre) ───────────────────────────────────────────
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.5F,
                                        System.Drawing.FontStyle.Bold,
                                        System.Drawing.GraphicsUnit.Point);
            this.label3.ForeColor = rojoOscuro;
            this.label3.Location = new System.Drawing.Point(16, 60);
            this.label3.Name = "label3";
            this.label3.TabIndex = 3;
            this.label3.Text = "Nombre:";

            // ── txtNombre ─────────────────────────────────────────────────
            this.txtNombre.BackColor = blanco;
            this.txtNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNombre.ForeColor = textOscuro;
            this.txtNombre.Location = new System.Drawing.Point(110, 57);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(280, 26);
            this.txtNombre.TabIndex = 5;

            // ── label4 (Precio) ───────────────────────────────────────────
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.5F,
                                        System.Drawing.FontStyle.Bold,
                                        System.Drawing.GraphicsUnit.Point);
            this.label4.ForeColor = rojoOscuro;
            this.label4.Location = new System.Drawing.Point(16, 105);
            this.label4.Name = "label4";
            this.label4.TabIndex = 4;
            this.label4.Text = "Precio:";

            // ── txtPrecio ─────────────────────────────────────────────────
            this.txtPrecio.BackColor = blanco;
            this.txtPrecio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrecio.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPrecio.ForeColor = textOscuro;
            this.txtPrecio.Location = new System.Drawing.Point(110, 102);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(120, 26);
            this.txtPrecio.TabIndex = 6;

            // ── chkDisponible (verde para indicar disponibilidad) ─────────
            this.chkDisponible.AutoSize = true;
            this.chkDisponible.Font = new System.Drawing.Font("Segoe UI", 9.5F,
                                               System.Drawing.FontStyle.Bold,
                                               System.Drawing.GraphicsUnit.Point);
            this.chkDisponible.ForeColor = verde;
            this.chkDisponible.Location = new System.Drawing.Point(260, 104);
            this.chkDisponible.Name = "chkDisponible";
            this.chkDisponible.Size = new System.Drawing.Size(115, 22);
            this.chkDisponible.TabIndex = 7;
            this.chkDisponible.Text = "✔ Disponible";
            this.chkDisponible.UseVisualStyleBackColor = true;
            this.chkDisponible.Cursor = System.Windows.Forms.Cursors.Hand;

            // ── btnGuardar (Rojo sólido) ──────────────────────────────────
            this.btnGuardar.BackColor = rojo;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(150, 20, 0);
            this.btnGuardar.FlatAppearance.BorderSize = 1;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9.5F,
                                              System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = blanco;
            this.btnGuardar.Location = new System.Drawing.Point(16, 162);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(110, 34);
            this.btnGuardar.TabIndex = 8;
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            // ── btnActualizar (Naranja) ───────────────────────────────────
            this.btnActualizar.BackColor = naranja;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(160, 50, 10);
            this.btnActualizar.FlatAppearance.BorderSize = 1;
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 9.5F,
                                                System.Drawing.FontStyle.Bold);
            this.btnActualizar.ForeColor = blanco;
            this.btnActualizar.Location = new System.Drawing.Point(136, 162);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(110, 34);
            this.btnActualizar.TabIndex = 9;
            this.btnActualizar.Text = "↻ Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActualizar.Click += new System.EventHandler(this.FmrProductos_Load);

            // ── btnEliminar (Blanco borde rojo) ───────────────────────────
            this.btnEliminar.BackColor = blanco;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.FlatAppearance.BorderColor = rojo;
            this.btnEliminar.FlatAppearance.BorderSize = 2;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9.5F,
                                               System.Drawing.FontStyle.Bold);
            this.btnEliminar.ForeColor = rojo;
            this.btnEliminar.Location = new System.Drawing.Point(256, 162);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(110, 34);
            this.btnEliminar.TabIndex = 10;
            this.btnEliminar.Text = "🗑 Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;

            // ── dgvProductos ──────────────────────────────────────────────
            this.dgvProductos.BackgroundColor = crema;
            this.dgvProductos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvProductos.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            this.dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = rojo;
            this.dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = blanco;
            this.dgvProductos.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvProductos.ColumnHeadersDefaultCellStyle.SelectionBackColor = rojo;
            this.dgvProductos.ColumnHeadersDefaultCellStyle.SelectionForeColor = blanco;
            this.dgvProductos.EnableHeadersVisualStyles = false;

            this.dgvProductos.DefaultCellStyle.BackColor = blanco;
            this.dgvProductos.DefaultCellStyle.ForeColor = textOscuro;
            this.dgvProductos.DefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.dgvProductos.DefaultCellStyle.SelectionBackColor = amarillo;
            this.dgvProductos.DefaultCellStyle.SelectionForeColor =
                System.Drawing.Color.FromArgb(58, 31, 0);

            this.dgvProductos.AlternatingRowsDefaultCellStyle.BackColor = cremaAlter;
            this.dgvProductos.GridColor = System.Drawing.Color.FromArgb(224, 192, 144);
            this.dgvProductos.Location = new System.Drawing.Point(12, 296);
            this.dgvProductos.Name = "dgvProductos";
            this.dgvProductos.RowHeadersWidth = 40;
            this.dgvProductos.RowTemplate.Height = 26;
            this.dgvProductos.Size = new System.Drawing.Size(760, 130);
            this.dgvProductos.TabIndex = 11;
            this.dgvProductos.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // ── FmrProductos ──────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = crema;
            this.ClientSize = new System.Drawing.Size(784, 446);
            this.Text = "Productos — Sistema de Restaurante";
            this.Name = "FmrProductos";

            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelForm);
            this.Controls.Add(this.dgvProductos);

            this.Load += new System.EventHandler(this.FmrProductos_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelForm.ResumeLayout(false);
            this.panelForm.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmb_Categorias;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.CheckBox chkDisponible;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.DataGridView dgvProductos;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelForm;
    }
}