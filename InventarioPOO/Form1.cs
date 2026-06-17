namespace InventarioPOO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public List<Articulo> articulos = new List<Articulo>();

        // Aplica color de fondo a la celda de estado segun su valor
        private void ColorearEstado(DataGridViewRow row)
        {
            var cell = row.Cells["colEstado"];
            if (cell.Value == null) return;
            string estado = cell.Value.ToString();
            switch (estado)
            {
                case "AGOTADO":
                    cell.Style.BackColor = Color.FromArgb(192, 0, 0);
                    cell.Style.ForeColor = Color.White;
                    cell.Style.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                    break;
                case "BAJO STOCK":
                    cell.Style.BackColor = Color.FromArgb(255, 140, 0);
                    cell.Style.ForeColor = Color.White;
                    cell.Style.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                    break;
                default: // EN STOCK
                    cell.Style.BackColor = Color.FromArgb(0, 153, 76);
                    cell.Style.ForeColor = Color.White;
                    cell.Style.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                    break;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArticuloNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del artículo.");
                return;
            }

            Articulo nuevo = new Articulo();
            nuevo.Nombre = txtArticuloNombre.Text;
            nuevo.Categoria = txtCategoria.Text;
            nuevo.Precio = (double)nudPrecio.Value;
            nuevo.Cantidad = (int)nudCantidad.Value;
            nuevo.Ubicacion = txtUbicacion.Text;   // FIX: TextBox en lugar de NumericUpDown

            articulos.Add(nuevo);

            int rowIndex = dgvArticulos.Rows.Add(
                nuevo.Nombre,
                nuevo.Categoria,
                nuevo.Cantidad,
                nuevo.Precio.ToString("C2"),        // FIX: formato moneda
                nuevo.Ubicacion,
                nuevo.EstadoStock
            );
            ColorearEstado(dgvArticulos.Rows[rowIndex]);  // FIX: colorear al agregar

            txtArticuloNombre.Clear();
            txtCategoria.Clear();
            txtUbicacion.Clear();
            nudPrecio.Value = 0;
            nudCantidad.Value = 0;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvArticulos.SelectedRows.Count > 0)
            {
                int index = dgvArticulos.SelectedRows[0].Index;
                articulos.RemoveAt(index);
                dgvArticulos.Rows.RemoveAt(index);
            }
            else
            {
                MessageBox.Show("Seleccione un artículo para eliminar.");
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvArticulos.SelectedRows.Count > 0)
            {
                int index = dgvArticulos.SelectedRows[0].Index;
                Articulo articulo = articulos[index];
                articulo.Nombre = txtArticuloNombre.Text;
                articulo.Categoria = txtCategoria.Text;
                articulo.Precio = (double)nudPrecio.Value;
                articulo.Cantidad = (int)nudCantidad.Value;
                articulo.Ubicacion = txtUbicacion.Text;  // FIX: TextBox

                dgvArticulos.Rows[index].SetValues(
                    articulo.Nombre,
                    articulo.Categoria,
                    articulo.Cantidad,
                    articulo.Precio.ToString("C2"),      // FIX: formato moneda
                    articulo.Ubicacion,
                    articulo.EstadoStock
                );
                ColorearEstado(dgvArticulos.Rows[index]);  // FIX: colorear al actualizar
                dgvArticulos.ClearSelection();
            }
            else
            {
                MessageBox.Show("Seleccione un artículo para actualizar correctamente.");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            string busqueda = txtBuscar.Text.ToLower();
            var resultados = articulos.Where(x => x.Nombre.ToLower().Contains(busqueda)).ToList();
            ActualizarGrid(resultados);
        }

        private void ActualizarGrid(List<Articulo> lista)
        {
            dgvArticulos.Rows.Clear();
            foreach (var articulo in lista)
            {
                int rowIndex = dgvArticulos.Rows.Add(
                    articulo.Nombre,
                    articulo.Categoria,
                    articulo.Cantidad,
                    articulo.Precio.ToString("C2"),   // FIX: formato moneda
                    articulo.Ubicacion,
                    articulo.EstadoStock
                );
                ColorearEstado(dgvArticulos.Rows[rowIndex]);  // FIX: colorear en búsqueda
            }
        }

        // Ya no se necesita el click para colorear, pero se mantiene por compatibilidad
        private void dgvArticulos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // colores se aplican automáticamente en ActualizarGrid/btnRegistrar/btnActualizar
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.ToLower();
            var resultados = articulos.Where(a => a.Nombre.ToLower().Contains(filtro)).ToList();
            ActualizarGrid(resultados);
        }
    }
}
