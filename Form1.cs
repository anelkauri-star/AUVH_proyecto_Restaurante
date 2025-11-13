using Restaurante;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AUVH_ejer_Tiendita
{
    /// <summary>
    /// Formulario principal para la gestión del menú del restaurante (operaciones CRUD).
    /// </summary>
    public partial class frmRestaurante : Form
    {
        /// <summary>
        /// Constructor principal del formulario.
        /// </summary>
        public frmRestaurante()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Método auxiliar para limpiar todos los campos de entrada del formulario.
        /// (Se aplica el principio DRY: Don't Repeat Yourself).
        /// </summary>
        private void LimpiarCampos()
        {
            txtNombre.Text = "";
            txtCategoria.Text = "";
            txtDescripcion.Text = "";
            txtPrecio.Text = "";
        }

        /// <summary>
        /// Maneja el evento Click del botón 'Buscar' (READ).
        /// Busca un ítem del menú en la base de datos por nombre.
        /// </summary>
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Por favor, ingrese el nombre del platillo a buscar.");
                return;
            }

            // Consulta parametrizada (Seguridad: previene Inyección SQL)
            string sql = "SELECT nombre, categoria, descripcion, precio FROM menu WHERE nombre LIKE @nombre LIMIT 1";

            try
            {
                // Usando 'using' para garantizar que la conexión y el reader se cierren.
                using (MySqlConnection conexionBD = Conexion.conexion())
                {
                    conexionBD.Open();
                    using (MySqlCommand comando = new MySqlCommand(sql, conexionBD))
                    {
                        // Asignación de parámetro seguro. Se usa LIKE para la búsqueda flexible.
                        comando.Parameters.AddWithValue("@nombre", "%" + nombre + "%");

                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    // Rellena los campos con los datos encontrados
                                    txtNombre.Text = reader.GetString(0);
                                    txtCategoria.Text = reader.GetString(1);
                                    txtDescripcion.Text = reader.GetString(2);
                                    txtPrecio.Text = reader.GetDecimal(3).ToString();
                                }
                            }
                            else
                            {
                                MessageBox.Show("No se encontraron registros.");
                                LimpiarCampos();
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error de BD al buscar: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al buscar: " + ex.Message);
            }
        }

        /// <summary>
        /// Maneja el evento Click del botón 'Guardar' (CREATE).
        /// Inserta un nuevo ítem del menú en la base de datos.
        /// </summary>
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones iniciales
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtCategoria.Text) || string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Debe completar todos los campos de texto.");
                return;
            }

            // Validación de precio usando TryParse para manejar FormatException de manera segura
            if (!double.TryParse(txtPrecio.Text, out double precio) || precio <= 0)
            {
                MessageBox.Show("El precio debe ser un número válido y positivo.");
                return;
            }

            string nombre = txtNombre.Text;
            string categoria = txtCategoria.Text;
            string descripcion = txtDescripcion.Text;

            // Consulta parametrizada (Seguridad: previene Inyección SQL)
            string sql = "INSERT INTO menu (nombre, categoria, descripcion, precio) VALUES (@nombre, @categoria, @descripcion, @precio)";

            try
            {
                using (MySqlConnection conexionBD = Conexion.conexion())
                {
                    conexionBD.Open();
                    using (MySqlCommand comando = new MySqlCommand(sql, conexionBD))
                    {
                        // Asignación de parámetros
                        comando.Parameters.AddWithValue("@nombre", nombre);
                        comando.Parameters.AddWithValue("@categoria", categoria);
                        comando.Parameters.AddWithValue("@descripcion", descripcion);
                        comando.Parameters.AddWithValue("@precio", precio);

                        // ExecuteNonQuery para INSERT
                        comando.ExecuteNonQuery();

                        MessageBox.Show("Registro guardado correctamente.");
                        LimpiarCampos();
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error de BD al guardar: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al guardar: " + ex.Message);
            }
        }

        /// <summary>
        /// Maneja el evento Click del botón 'Limpiar'.
        /// Llama al método auxiliar para borrar el contenido de los campos.
        /// </summary>
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        /// <summary>
        /// Maneja el evento Click del botón 'Eliminar' (DELETE).
        /// Elimina un ítem del menú identificado por el nombre.
        /// </summary>
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Por favor, ingrese el nombre para eliminar.");
                return;
            }

            // Consulta parametrizada (Seguridad: previene Inyección SQL)
            string sql = "DELETE FROM menu WHERE nombre = @nombre LIMIT 1";

            try
            {
                using (MySqlConnection conexionBD = Conexion.conexion())
                {
                    conexionBD.Open();
                    using (MySqlCommand comando = new MySqlCommand(sql, conexionBD))
                    {
                        comando.Parameters.AddWithValue("@nombre", nombre);

                        // ExecuteNonQuery para DELETE. Devuelve filas afectadas.
                        int filasAfectadas = comando.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("Registro eliminado correctamente.");
                            LimpiarCampos();
                        }
                        else
                        {
                            MessageBox.Show("Registro no encontrado. No se eliminó nada.");
                            LimpiarCampos();
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error de BD al eliminar: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al eliminar: " + ex.Message);
            }
        }

        /// <summary>
        /// Maneja el evento Click del botón 'Actualizar' (UPDATE).
        /// Modifica un ítem del menú existente, identificado por su nombre.
        /// </summary>
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            // Validación de campos de texto vacíos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtCategoria.Text) || string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Debe completar todos los campos de texto.");
                return;
            }

            // Validación de precio
            if (!double.TryParse(txtPrecio.Text, out double precio) || precio <= 0)
            {
                MessageBox.Show("El precio debe ser un número válido y positivo.");
                return;
            }

            string nombre = txtNombre.Text;
            string categoria = txtCategoria.Text;
            string descripcion = txtDescripcion.Text;

            // Consulta parametrizada (Seguridad: previene Inyección SQL)
            // Se actualizan todos los campos, buscando por el nombre actual.
            string sql = "UPDATE menu SET nombre = @nombre, categoria = @categoria, descripcion = @descripcion, precio = @precio WHERE nombre = @nombre";

            try
            {
                using (MySqlConnection conexionBD = Conexion.conexion())
                {
                    conexionBD.Open();
                    using (MySqlCommand comando = new MySqlCommand(sql, conexionBD))
                    {
                        // Asignación de parámetros
                        comando.Parameters.AddWithValue("@nombre", nombre);
                        comando.Parameters.AddWithValue("@categoria", categoria);
                        comando.Parameters.AddWithValue("@descripcion", descripcion);
                        comando.Parameters.AddWithValue("@precio", precio);

                        // ExecuteNonQuery para UPDATE. Devuelve filas afectadas.
                        int filasAfectadas = comando.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("Registro actualizado correctamente.");
                        }
                        else
                        {
                            MessageBox.Show("No se encontró el registro con el Nombre especificado. No se actualizó nada.");
                        }
                        LimpiarCampos();
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error de BD al actualizar: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al actualizar: " + ex.Message);
            }
        }
    }
}
