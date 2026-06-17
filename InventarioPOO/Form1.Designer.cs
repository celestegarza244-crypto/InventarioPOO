namespace InventarioPOO
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();

            label1 = new Label();
            label2 = new Label();
            grpDetalle = new GroupBox();
            txtUbicacion = new TextBox();       // FIX: TextBox en lugar de NumericUpDown
            nudCantidad = new NumericUpDown();
            nudPrecio = new NumericUpDown();
            label6 = new Label();
            label5 = new Label();
            labelCantidad = new Label();
            txtCategoria = new TextBox();
            label4 = new Label();
            txtArticuloNombre = new TextBox();
            label3 = new Label();
            pnlAccion = new Panel();
            btnSalir = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            btnRegistrar = new Button();
            label7 = new Label();
            txtBuscar = new TextBox();
            btnRefresh = new Button();
            dgvArticulos = new DataGridView();
            colNombre = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colCantidad = new DataGridViewTextBoxColumn();
            colPrecio = new DataGridViewTextBoxColumn();
            colUbicacion = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();

            grpDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            pnlAccion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArticulos).BeginInit();
            SuspendLayout();

            // label1
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Symbol", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 28);
            label1.Name = "label1";
            label1.Size = new Size(603, 31);
            label1.TabIndex = 0;
            label1.Text = "SISTEMAS DE CONTROL DE INVENTARIO INDUSTRIAL";

            // label2
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(12, 84);
            label2.Name = "label2";
            label2.Size = new Size(437, 25);
            label2.TabIndex = 1;
            label2.Text = "SECCIÓN DE ENTRADA Y GESTIÓN DE ARTÍCULOS";

            // grpDetalle
            grpDetalle.Controls.Add(txtUbicacion);
            grpDetalle.Controls.Add(nudCantidad);
            grpDetalle.Controls.Add(nudPrecio);
            grpDetalle.Controls.Add(label6);
            grpDetalle.Controls.Add(labelCantidad);
            grpDetalle.Controls.Add(label5);
            grpDetalle.Controls.Add(txtCategoria);
            grpDetalle.Controls.Add(label4);
            grpDetalle.Controls.Add(txtArticuloNombre);
            grpDetalle.Controls.Add(label3);
            grpDetalle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDetalle.ForeColor = Color.White;
            grpDetalle.Location = new Point(21, 112);
            grpDetalle.Name = "grpDetalle";
            grpDetalle.Size = new Size(428, 290);
            grpDetalle.TabIndex = 2;
            grpDetalle.TabStop = false;
            grpDetalle.Text = "Detalles del Artículo";

            // txtUbicacion  -- FIX: ahora es TextBox para texto libre (ej. "Pasillo A")
            txtUbicacion.Location = new Point(157, 238);
            txtUbicacion.Name = "txtUbicacion";
            txtUbicacion.Size = new Size(265, 27);
            txtUbicacion.TabIndex = 5;
            txtUbicacion.BackColor = Color.White;

            // nudCantidad
            nudCantidad.Location = new Point(157, 168);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(265, 27);
            nudCantidad.TabIndex = 4;
            nudCantidad.Minimum = 0;
            nudCantidad.Maximum = 99999;

            // nudPrecio
            nudPrecio.Location = new Point(157, 98);
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(265, 27);
            nudPrecio.TabIndex = 3;
            nudPrecio.Minimum = 0;
            nudPrecio.Maximum = 9999999;
            nudPrecio.DecimalPlaces = 2;

            // label6 - Ubicacion
            label6.AutoSize = true;
            label6.Location = new Point(6, 241);
            label6.Name = "label6";
            label6.Size = new Size(81, 20);
            label6.TabIndex = 6;
            label6.Text = "Ubicación:";

            // labelCantidad
            labelCantidad.AutoSize = true;
            labelCantidad.Location = new Point(6, 171);
            labelCantidad.Name = "labelCantidad";
            labelCantidad.Size = new Size(75, 20);
            labelCantidad.TabIndex = 7;
            labelCantidad.Text = "Cantidad:";

            // label5 - Precio
            label5.AutoSize = true;
            label5.Location = new Point(6, 101);
            label5.Name = "label5";
            label5.Size = new Size(117, 20);
            label5.TabIndex = 3;
            label5.Text = "Precio Unitario:";

            // txtCategoria
            txtCategoria.Location = new Point(157, 57);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(265, 27);
            txtCategoria.TabIndex = 2;

            // label4
            label4.AutoSize = true;
            label4.Location = new Point(6, 60);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 3;
            label4.Text = "Categoría:";

            // txtArticuloNombre
            txtArticuloNombre.BackColor = Color.White;
            txtArticuloNombre.Location = new Point(157, 23);
            txtArticuloNombre.Name = "txtArticuloNombre";
            txtArticuloNombre.Size = new Size(265, 27);
            txtArticuloNombre.TabIndex = 1;

            // label3
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(6, 26);
            label3.Name = "label3";
            label3.Size = new Size(152, 20);
            label3.TabIndex = 3;
            label3.Text = "Nombre del Artículo:";

            // pnlAccion
            pnlAccion.Controls.Add(btnSalir);
            pnlAccion.Controls.Add(btnEliminar);
            pnlAccion.Controls.Add(btnActualizar);
            pnlAccion.Controls.Add(btnRegistrar);
            pnlAccion.Controls.Add(label7);
            pnlAccion.Location = new Point(21, 420);
            pnlAccion.Name = "pnlAccion";
            pnlAccion.Size = new Size(428, 226);
            pnlAccion.TabIndex = 3;

            // btnSalir
            btnSalir.BackColor = Color.Gray;
            btnSalir.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(37, 172);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(364, 35);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "✖ SALIR";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;

            // btnEliminar
            btnEliminar.BackColor = Color.FromArgb(192, 0, 0);
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(37, 131);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(364, 35);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "🗑 ELIMINAR SELECCIONADO";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;

            // btnActualizar
            btnActualizar.BackColor = Color.FromArgb(255, 200, 0);
            btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.ForeColor = Color.Black;
            btnActualizar.Location = new Point(37, 90);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(364, 35);
            btnActualizar.TabIndex = 4;
            btnActualizar.Text = "✏ ACTUALIZAR ARTÍCULO";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;

            // btnRegistrar
            btnRegistrar.BackColor = Color.FromArgb(0, 153, 76);
            btnRegistrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(37, 49);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(364, 35);
            btnRegistrar.TabIndex = 4;
            btnRegistrar.Text = "+ REGISTRAR NUEVO";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;

            // label7
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(18, 17);
            label7.Name = "label7";
            label7.Size = new Size(194, 20);
            label7.TabIndex = 4;
            label7.Text = "ACCIONES DE INVENTARIO";

            // txtBuscar
            txtBuscar.Location = new Point(713, 85);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(451, 27);
            txtBuscar.TabIndex = 4;
            txtBuscar.Text = "Buscar";
            txtBuscar.TextChanged += txtBuscar_TextChanged;

            // btnRefresh
            btnRefresh.Location = new Point(1186, 85);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(43, 29);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "🔄";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;

            // dgvArticulos
            dgvArticulos.AllowUserToAddRows = false;
            dgvArticulos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArticulos.Columns.AddRange(new DataGridViewColumn[] { colNombre, colCategoria, colCantidad, colPrecio, colUbicacion, colEstado });
            dgvArticulos.Location = new Point(521, 135);
            dgvArticulos.Name = "dgvArticulos";
            dgvArticulos.RowHeadersWidth = 51;
            dgvArticulos.Size = new Size(800, 300);
            dgvArticulos.TabIndex = 6;
            dgvArticulos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvArticulos.MultiSelect = false;
            dgvArticulos.CellContentClick += dgvArticulos_CellContentClick;

            // colNombre
            dataGridViewCellStyle1.BackColor = Color.Silver;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            colNombre.DefaultCellStyle = dataGridViewCellStyle1;
            colNombre.HeaderText = "Nombre Artículo";
            colNombre.MinimumWidth = 6;
            colNombre.Name = "colNombre";
            colNombre.Width = 130;

            // colCategoria
            dataGridViewCellStyle2.BackColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            colCategoria.DefaultCellStyle = dataGridViewCellStyle2;
            colCategoria.HeaderText = "Categoría";
            colCategoria.MinimumWidth = 6;
            colCategoria.Name = "colCategoria";
            colCategoria.Width = 120;

            // colCantidad
            dataGridViewCellStyle3.BackColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCantidad.DefaultCellStyle = dataGridViewCellStyle3;
            colCantidad.HeaderText = "Cantidad";
            colCantidad.MinimumWidth = 6;
            colCantidad.Name = "colCantidad";
            colCantidad.Width = 80;

            // colPrecio
            dataGridViewCellStyle4.BackColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPrecio.DefaultCellStyle = dataGridViewCellStyle4;
            colPrecio.HeaderText = "Precio Unitario";
            colPrecio.MinimumWidth = 6;
            colPrecio.Name = "colPrecio";
            colPrecio.Width = 120;

            // colUbicacion
            dataGridViewCellStyle5.BackColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            colUbicacion.DefaultCellStyle = dataGridViewCellStyle5;
            colUbicacion.HeaderText = "Ubicación";
            colUbicacion.MinimumWidth = 6;
            colUbicacion.Name = "colUbicacion";
            colUbicacion.Width = 120;

            // colEstado
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colEstado.DefaultCellStyle = dataGridViewCellStyle6;
            colEstado.HeaderText = "Estado de Stock";
            colEstado.MinimumWidth = 6;
            colEstado.Name = "colEstado";
            colEstado.Width = 120;

            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(1333, 680);
            Controls.Add(dgvArticulos);
            Controls.Add(btnRefresh);
            Controls.Add(txtBuscar);
            Controls.Add(pnlAccion);
            Controls.Add(grpDetalle);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "SISTEMA DE CONTROL DE INVENTARIO";
            grpDetalle.ResumeLayout(false);
            grpDetalle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            pnlAccion.ResumeLayout(false);
            pnlAccion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArticulos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private GroupBox grpDetalle;
        private Label label5;
        private TextBox txtCategoria;
        private Label label4;
        private TextBox txtArticuloNombre;
        private Label label3;
        private TextBox txtUbicacion;        // FIX: cambiado de NumericUpDown a TextBox
        private NumericUpDown nudCantidad;
        private NumericUpDown nudPrecio;
        private Label label6;
        private Label labelCantidad;
        private Panel pnlAccion;
        private Button btnActualizar;
        private Button btnRegistrar;
        private Label label7;
        private Button btnSalir;
        private Button btnEliminar;
        private TextBox txtBuscar;
        private Button btnRefresh;
        private DataGridView dgvArticulos;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colCategoria;
        private DataGridViewTextBoxColumn colCantidad;
        private DataGridViewTextBoxColumn colPrecio;
        private DataGridViewTextBoxColumn colUbicacion;
        private DataGridViewTextBoxColumn colEstado;
    }
}
