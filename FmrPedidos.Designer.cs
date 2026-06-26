namespace Sistema_de_Restaurante
{
    partial class FmrPedidos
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
            this.txt_Cliente = new System.Windows.Forms.TextBox();
            this.txt_telefono = new System.Windows.Forms.TextBox();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.btn_Crear_Pedido = new System.Windows.Forms.Button();
            this.btn_Cambiar_Estado = new System.Windows.Forms.Button();
            this.dgv_Pedidos = new System.Windows.Forms.DataGridView();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panelForm = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Pedidos)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.panelForm.SuspendLayout();
            this.SuspendLayout();

            // ── Paleta ────────────────────────────────────────────────────
            System.Drawing.Color rojo = System.Drawing.Color.FromArgb(204, 34, 0);
            System.Drawing.Color rojoOscuro = System.Drawing.Color.FromArgb(122, 16, 0);
            System.Drawing.Color naranja = System.Drawing.Color.FromArgb(224, 80, 32);
            System.Drawing.Color amarillo = System.Drawing.Color.FromArgb(245, 168, 0);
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
            this.label1.Text = "🍔  Gestión de Pedidos";

            // ── panelForm (panel izquierdo con campos) ────────────────────
            this.panelForm.BackColor = crema;
            this.panelForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelForm.Location = new System.Drawing.Point(12, 62);
            this.panelForm.Name = "panelForm";
            this.panelForm.Size = new System.Drawing.Size(300, 310);
            this.panelForm.TabIndex = 21;
            this.panelForm.Controls.Add(this.label2);
            this.panelForm.Controls.Add(this.label3);
            this.panelForm.Controls.Add(this.label4);
            this.panelForm.Controls.Add(this.txt_Cliente);
            this.panelForm.Controls.Add(this.txt_telefono);
            this.panelForm.Controls.Add(this.cmbEstado);
            this.panelForm.Controls.Add(this.btn_Crear_Pedido);
            this.panelForm.Controls.Add(this.btn_Cambiar_Estado);

            // ── label2 (Cliente) ──────────────────────────────────────────
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.5F,
                                        System.Drawing.FontStyle.Bold,
                                        System.Drawing.GraphicsUnit.Point);
            this.label2.ForeColor = rojoOscuro;
            this.label2.Location = new System.Drawing.Point(16, 18);
            this.label2.Name = "label2";
            this.label2.TabIndex = 1;
            this.label2.Text = "Cliente:";

            // ── txt_Cliente ───────────────────────────────────────────────
            this.txt_Cliente.BackColor = blanco;
            this.txt_Cliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Cliente.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txt_Cliente.ForeColor = textOscuro;
            this.txt_Cliente.Location = new System.Drawing.Point(16, 40);
            this.txt_Cliente.Name = "txt_Cliente";
            this.txt_Cliente.Size = new System.Drawing.Size(200, 26);
            this.txt_Cliente.TabIndex = 3;

            // ── label3 (Teléfono) ─────────────────────────────────────────
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.5F,
                                        System.Drawing.FontStyle.Bold,
                                        System.Drawing.GraphicsUnit.Point);
            this.label3.ForeColor = rojoOscuro;
            this.label3.Location = new System.Drawing.Point(16, 82);
            this.label3.Name = "label3";
            this.label3.TabIndex = 2;
            this.label3.Text = "Teléfono:";

            // ── txt_telefono ──────────────────────────────────────────────
            this.txt_telefono.BackColor = blanco;
            this.txt_telefono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_telefono.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txt_telefono.ForeColor = textOscuro;
            this.txt_telefono.Location = new System.Drawing.Point(16, 104);
            this.txt_telefono.Name = "txt_telefono";
            this.txt_telefono.Size = new System.Drawing.Size(160, 26);
            this.txt_telefono.TabIndex = 4;

            // ── label4 (Estado) ───────────────────────────────────────────
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.5F,
                                        System.Drawing.FontStyle.Bold,
                                        System.Drawing.GraphicsUnit.Point);
            this.label4.ForeColor = rojoOscuro;
            this.label4.Location = new System.Drawing.Point(16, 148);
            this.label4.Name = "label4";
            this.label4.TabIndex = 5;
            this.label4.Text = "Estado:";

            // ── cmbEstado ─────────────────────────────────────────────────
            this.cmbEstado.BackColor = blanco;
            this.cmbEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbEstado.ForeColor = textOscuro;
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Items.AddRange(new object[] {
                "Pendiente", "En preparación", "Listo", "Entregado", "Cancelado" });
            this.cmbEstado.Location = new System.Drawing.Point(16, 170);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(160, 25);
            this.cmbEstado.TabIndex = 6;

            // ── btn_Crear_Pedido (Rojo sólido) ────────────────────────────
            this.btn_Crear_Pedido.BackColor = rojo;
            this.btn_Crear_Pedido.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Crear_Pedido.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(150, 20, 0);
            this.btn_Crear_Pedido.FlatAppearance.BorderSize = 1;
            this.btn_Crear_Pedido.Font = new System.Drawing.Font("Segoe UI", 10F,
                                                   System.Drawing.FontStyle.Bold);
            this.btn_Crear_Pedido.ForeColor = blanco;
            this.btn_Crear_Pedido.Location = new System.Drawing.Point(16, 230);
            this.btn_Crear_Pedido.Name = "btn_Crear_Pedido";
            this.btn_Crear_Pedido.Size = new System.Drawing.Size(130, 36);
            this.btn_Crear_Pedido.TabIndex = 7;
            this.btn_Crear_Pedido.Text = "+ Crear Pedido";
            this.btn_Crear_Pedido.UseVisualStyleBackColor = false;
            this.btn_Crear_Pedido.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Crear_Pedido.Click += new System.EventHandler(this.btn_Crear_Pedido_Click);

            // ── btn_Cambiar_Estado (Naranja) ──────────────────────────────
            this.btn_Cambiar_Estado.BackColor = naranja;
            this.btn_Cambiar_Estado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Cambiar_Estado.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(160, 50, 10);
            this.btn_Cambiar_Estado.FlatAppearance.BorderSize = 1;
            this.btn_Cambiar_Estado.Font = new System.Drawing.Font("Segoe UI", 10F,
                                                      System.Drawing.FontStyle.Bold);
            this.btn_Cambiar_Estado.ForeColor = blanco;
            this.btn_Cambiar_Estado.Location = new System.Drawing.Point(156, 230);
            this.btn_Cambiar_Estado.Name = "btn_Cambiar_Estado";
            this.btn_Cambiar_Estado.Size = new System.Drawing.Size(130, 36);
            this.btn_Cambiar_Estado.TabIndex = 8;
            this.btn_Cambiar_Estado.Text = "↻ Cambiar Estado";
            this.btn_Cambiar_Estado.UseVisualStyleBackColor = false;
            this.btn_Cambiar_Estado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Cambiar_Estado.Click += new System.EventHandler(this.FmrPedidos_Load);

            // ── dgv_Pedidos ───────────────────────────────────────────────
            this.dgv_Pedidos.BackgroundColor = crema;
            this.dgv_Pedidos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgv_Pedidos.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            this.dgv_Pedidos.ColumnHeadersDefaultCellStyle.BackColor = rojo;
            this.dgv_Pedidos.ColumnHeadersDefaultCellStyle.ForeColor = blanco;
            this.dgv_Pedidos.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgv_Pedidos.ColumnHeadersDefaultCellStyle.SelectionBackColor = rojo;
            this.dgv_Pedidos.ColumnHeadersDefaultCellStyle.SelectionForeColor = blanco;
            this.dgv_Pedidos.EnableHeadersVisualStyles = false;

            this.dgv_Pedidos.DefaultCellStyle.BackColor = blanco;
            this.dgv_Pedidos.DefaultCellStyle.ForeColor = textOscuro;
            this.dgv_Pedidos.DefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.dgv_Pedidos.DefaultCellStyle.SelectionBackColor = amarillo;
            this.dgv_Pedidos.DefaultCellStyle.SelectionForeColor =
                System.Drawing.Color.FromArgb(58, 31, 0);

            this.dgv_Pedidos.AlternatingRowsDefaultCellStyle.BackColor = cremaAlter;
            this.dgv_Pedidos.GridColor = System.Drawing.Color.FromArgb(224, 192, 144);
            this.dgv_Pedidos.Location = new System.Drawing.Point(326, 62);
            this.dgv_Pedidos.Name = "dgv_Pedidos";
            this.dgv_Pedidos.RowHeadersWidth = 40;
            this.dgv_Pedidos.RowTemplate.Height = 26;
            this.dgv_Pedidos.Size = new System.Drawing.Size(455, 310);
            this.dgv_Pedidos.TabIndex = 9;
            this.dgv_Pedidos.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // ── FmrPedidos ────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = crema;
            this.ClientSize = new System.Drawing.Size(800, 420);
            this.Text = "Pedidos — Sistema de Restaurante";
            this.Name = "FmrPedidos";

            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelForm);
            this.Controls.Add(this.dgv_Pedidos);

            this.Load += new System.EventHandler(this.FmrPedidos_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgv_Pedidos)).EndInit();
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
        private System.Windows.Forms.TextBox txt_Cliente;
        private System.Windows.Forms.TextBox txt_telefono;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Button btn_Crear_Pedido;
        private System.Windows.Forms.Button btn_Cambiar_Estado;
        private System.Windows.Forms.DataGridView dgv_Pedidos;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelForm;
    }
}