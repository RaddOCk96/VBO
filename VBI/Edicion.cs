using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using VBI.Clase;

namespace VBI
{
    public partial class Edicion : Form
    {
        private int ecosistemaSeleccionado;
        public Edicion(int idEcosistemas)
        {
            InitializeComponent();

            dgvAnimales.AutoGenerateColumns = false; //Evitar columnas duplicadas
            CrearColumnasPersonalizadas(); // Se agregan las columnas

            ecosistemaSeleccionado = idEcosistemas; //Almacena el identificador del ecosistema

            AplicarEstiloVisual(); //Se aplican los estilos a la Lista de Animales
            MostrarAnimalesFiltrados(); //LLama a la Lista de animales dependiendo del ecosistema elegido
        }

        private void AplicarEstiloVisual()
        {
            switch (ecosistemaSeleccionado)
            {
                case 1: // Terrestre
                    this.BackColor = Color.ForestGreen;
                    lblTituloAnimal.Text = "🐾 Animales Terrestres";

                    dgvAnimales.BackgroundColor = Color.White;
                    dgvAnimales.DefaultCellStyle.BackColor = Color.Honeydew;
                    dgvAnimales.DefaultCellStyle.SelectionBackColor = Color.DarkOliveGreen;
                    dgvAnimales.ColumnHeadersDefaultCellStyle.BackColor = Color.ForestGreen;
                    dgvAnimales.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    this.BackgroundImage = Properties.Resources.textura_terrestres_animales;
                    this.BackgroundImageLayout = ImageLayout.Stretch;
                    break;

                case 2: // Acuático
                    this.BackColor = Color.SkyBlue;
                    lblTituloAnimal.Text = "🐟 Animales Acuáticos";

                    dgvAnimales.BackgroundColor = Color.White;
                    dgvAnimales.DefaultCellStyle.BackColor = Color.AliceBlue;
                    dgvAnimales.DefaultCellStyle.SelectionBackColor = Color.DeepSkyBlue;
                    dgvAnimales.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
                    dgvAnimales.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    this.BackgroundImage = Properties.Resources.textura_acuatico;
                    this.BackgroundImageLayout = ImageLayout.Stretch;
                    break;

                case 3: // Aéreo
                    this.BackColor = Color.Orange;
                    lblTituloAnimal.Text = "🕊️ Animales Aéreos";
                    dgvAnimales.BackgroundColor = Color.White;
                    dgvAnimales.DefaultCellStyle.BackColor = Color.Moccasin;
                    dgvAnimales.DefaultCellStyle.SelectionBackColor = Color.SandyBrown;
                    dgvAnimales.ColumnHeadersDefaultCellStyle.BackColor = Color.OrangeRed;
                    dgvAnimales.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    this.BackgroundImage = Properties.Resources.textura_aereo_definitivo;
                    this.BackgroundImageLayout = ImageLayout.Stretch;
                    break;
            }

            dgvAnimales.EnableHeadersVisualStyles = false;
        }

        private void MostrarAnimalesFiltrados()
        {
            Clase.Mostrar mostrar = new Clase.Mostrar();
            mostrar.MostrarNombresEcosistemas(dgvAnimales, ecosistemaSeleccionado); //Muestra la información en el DataGridView
        }




        private void CrearColumnasPersonalizadas()
        {
            // Configuración general del DataGridView
            dgvAnimales.Dock = DockStyle.Fill; // Que ocupe todo el contenedor
            dgvAnimales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Repartir columnas proporcionalmente
            dgvAnimales.RowTemplate.Height = 52; // Altura para íconos grandes
            dgvAnimales.AllowUserToAddRows = false;
            dgvAnimales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAnimales.RowHeadersVisible = false; //  Esto elimina la columna lateral
            dgvAnimales.BackgroundColor = Color.WhiteSmoke;
            dgvAnimales.BorderStyle = BorderStyle.None;
            dgvAnimales.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAnimales.ColumnHeadersVisible = false;
            dgvAnimales.DefaultCellStyle.Font = new Font("Spectral", 12);
            dgvAnimales.Columns.Clear(); // Por si se ejecuta más de una vez

            // Columna de Nombre del Animal
            DataGridViewTextBoxColumn columnaNombre = new DataGridViewTextBoxColumn();
            columnaNombre.Name = "Nombre";
            columnaNombre.DataPropertyName = "Nombre";
            columnaNombre.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnaNombre.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            columnaNombre.DefaultCellStyle.Padding = new Padding(6, 6, 16, 6);
            dgvAnimales.Columns.Add(columnaNombre);

            // Columna Editar
            DataGridViewImageColumn columnaEditar = new DataGridViewImageColumn();
            columnaEditar.Name = "Editar";
            columnaEditar.Image = new Bitmap(Properties.Resources.boligrafo_cuadrado, new Size(40, 40));
            columnaEditar.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            columnaEditar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            columnaEditar.DefaultCellStyle.Padding = new Padding(10, 6, 10, 6);
            dgvAnimales.Columns.Add(columnaEditar);

            // Columna Eliminar
            DataGridViewImageColumn columnaEliminar = new DataGridViewImageColumn();
            columnaEliminar.Name = "Eliminar";
            columnaEliminar.Image = new Bitmap(Properties.Resources.basura_circular, new Size(40, 40));
            columnaEliminar.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            columnaEliminar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            columnaEliminar.DefaultCellStyle.Padding = new Padding(10, 6, 10, 6);
            dgvAnimales.Columns.Add(columnaEliminar);

            //Tabla
            dgvAnimales.ReadOnly = true; //Evita que el usuario  edite directamente

            //Evita que el usuario cambie el tamaño de las columnas o filas
            dgvAnimales.AllowUserToResizeColumns = false;
            dgvAnimales.AllowUserToResizeRows = false;

        }

        private void dgvAnimales_CellMouseEnter(object sender, DataGridViewCellEventArgs eventoMouse)
        {
            //Se ignoran encabezados o celdas inválidas
            if (eventoMouse.RowIndex < 0 || eventoMouse.ColumnIndex < 0 || eventoMouse.RowIndex >= dgvAnimales.Rows.Count)
                return;

            //string obtiene el nombre de la columna actual
            string columna = dgvAnimales.Columns[eventoMouse.ColumnIndex].Name;

            //En caso de que el cursor pase por la columna de "Editar" se muestra el icono de hover
            if (columna == "Editar")
            {
                dgvAnimales.Rows[eventoMouse.RowIndex].Cells["Editar"].Value = new Bitmap(Properties.Resources.boligrafo_hover, new Size(40, 40));
            }

            //En caso de que el cursor pase por la columna de "Eliminar" se muestra el icono de hover
            else if (columna == "Eliminar")
            {
                dgvAnimales.Rows[eventoMouse.RowIndex].Cells["Eliminar"].Value = new Bitmap(Properties.Resources.basura_hover, new Size(40, 40));
            }
        }



        private void dgvAnimales_SelectionChanged(object sender, EventArgs e)
        {
            //Recorre todas las fila del DataGridView para actualizar los iconos según su elección
            foreach (DataGridViewRow fila in dgvAnimales.Rows)
            {
                bool seleccionado = fila.Selected;

                //Verifica que las celdas sean imagenes
                if (fila.Cells["Editar"] is DataGridViewImageCell editarCell &&
                    fila.Cells["Eliminar"] is DataGridViewImageCell eliminarCell)
                {
                    //Cambia el color de la celda de edición
                    editarCell.Tag = seleccionado ? "blanco" : "verde"; // guardar estado
                    editarCell.Value = seleccionado
                        ? new Bitmap(Properties.Resources.boligrafo_blanco, new Size(40, 40))
                        : new Bitmap(Properties.Resources.boligrafo_cuadrado, new Size(40, 40));

                    //Cambia el color de la celda de eliminación
                    eliminarCell.Tag = seleccionado ? "blanco" : "verde";
                    eliminarCell.Value = seleccionado
                        ? new Bitmap(Properties.Resources.basura_blanco, new Size(40, 40))
                        : new Bitmap(Properties.Resources.basura_circular, new Size(40, 40));
                }
            }
        }

        //Al pasar el cursor a los iconos se le cambia el color
        private void dgvAnimales_CellMouseLeave(object sender, DataGridViewCellEventArgs eventoMouseLeave)
        {
            //Ignora el indice que está fuera de los límites
            if (eventoMouseLeave.RowIndex < 0 || eventoMouseLeave.ColumnIndex < 0 || eventoMouseLeave.RowIndex >= dgvAnimales.Rows.Count)
                return;

            DataGridViewRow fila = dgvAnimales.Rows[eventoMouseLeave.RowIndex]; //Accede a la fila quue corresponde
            string columna = dgvAnimales.Columns[eventoMouseLeave.ColumnIndex].Name; //Se  meustra el nombre del animal

            //Cambia el color del icono en "Editar"
            if (columna == "Editar" && fila.Cells["Editar"] is DataGridViewImageCell editarCell)
            {
                editarCell.Value = editarCell.Tag?.ToString() == "blanco"
                    ? new Bitmap(Properties.Resources.boligrafo_blanco, new Size(40, 40))
                    : new Bitmap(Properties.Resources.boligrafo_cuadrado, new Size(40, 40));
            }

            //Cambia el color del icono en "Eliminar"
            else if (columna == "Eliminar" && fila.Cells["Eliminar"] is DataGridViewImageCell eliminarCell)
            {
                eliminarCell.Value = eliminarCell.Tag?.ToString() == "blanco"
                    ? new Bitmap(Properties.Resources.basura_blanco, new Size(40, 40))
                    : new Bitmap(Properties.Resources.basura_circular, new Size(40, 40));
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ptboxRegresar_Click(object sender, EventArgs e)
        {
            //Dependiendo del ecosistema elegido, se regresa al apartado anterior
            Form ventanaAnimal;

            switch (ecosistemaSeleccionado)
            {
                case 1: // Terrestres
                   ventanaAnimal = new Animales_Terrestres(ecosistemaSeleccionado);
                    break;
                case 2: // Acuáticos
                    ventanaAnimal = new Animales_Acuaticos(ecosistemaSeleccionado);
                    break;
                case 3: // Aéreos
                    ventanaAnimal = new Animales_Aereos(ecosistemaSeleccionado);
                    break;
                default:
                    MessageBox.Show("Ecosistema no reconocido.");
                    return;
            }

            ventanaAnimal.StartPosition = this.StartPosition;
            ventanaAnimal.Show();
            this.Close();


        }

        private void ptboxEdicion_Click(object sender, EventArgs e)
        {
            Agregar_Animal ventanaS = new Agregar_Animal(ecosistemaSeleccionado);
            ventanaS.StartPosition = this.StartPosition;
            ventanaS.Show();
            this.Hide();
        }

        //Verifica que el nombre sea único
        private bool NombreEsUnico(string nombre)
        {
            Conexion conexion = new Conexion();
            MySqlConnection conn = conexion.EstablecerConexion();

            string consulNomUnico = "SELECT COUNT(*) FROM animales WHERE Nombre = @nombre";

            using (MySqlCommand cmd = new MySqlCommand(consulNomUnico, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                conexion.CerrarConexion();

                return cantidad == 1; // Solo acepta si hay exactamente uno
            }
        }

        private bool bloqueoEvento = false;
        private void dgvAnimales_CellContentClick(object sender, DataGridViewCellEventArgs evento)
        {
            //Por cada encabezado se evita errores por clic
            if (bloqueoEvento || evento.RowIndex < 0 || evento.ColumnIndex < 0)
                return;

            bloqueoEvento = true; //Se bloquea el evento hasta que termine de ejecutarse

            //Obtiene el nombre del animal registrado
            string nombreAnimal = dgvAnimales.Rows[evento.RowIndex].Cells["Nombre"].Value?.ToString();

            //En caso de que no se pueda, se cancela la operación
            if (string.IsNullOrWhiteSpace(nombreAnimal))
            {
                MessageBox.Show("No se pudo obtener el nombre del animal.", "Advertencia");
                bloqueoEvento = false;
                return;
            }

            //Acción al dar clic en la colimna de "Eliminar"
            if (dgvAnimales.Columns[evento.ColumnIndex].Name == "Eliminar")
            {
                DialogResult confirmacion = MessageBox.Show("¿Eliminar este animal?", "Confirmar", MessageBoxButtons.YesNo); //Muestra un mensaje de confirmación
                if (confirmacion == DialogResult.Yes)
                {
                    Eliminar_Animal(nombreAnimal);
                    Clase.Mostrar mostrar = new Clase.Mostrar();
                    mostrar.MostrarNombresEcosistemas(dgvAnimales, ecosistemaSeleccionado); // Actualiza lista después de eliminar
                }
            }

            //Acción al dar clic en la columna de "Editar"
            else if (dgvAnimales.Columns[evento.ColumnIndex].Name == "Editar")
            {
                //Verifica que el Nombre del animal sea único antes de editar
                if (NombreEsUnico(nombreAnimal))
                {
                    this.Hide(); // Oculta la ventana actual

                    Editar_Animal formEditar = new Editar_Animal(nombreAnimal, ecosistemaSeleccionado); //Abre el form de "Editar Animal"

                    formEditar.StartPosition = this.StartPosition;
                    DialogResult resultado = formEditar.ShowDialog();

                    this.Show(); //Vuelve a mostrar la ventena de lista

                    //Evalúa si se editó correctamente
                    if (resultado == DialogResult.OK)
                    {

                        Clase.Mostrar mostrar = new Clase.Mostrar();
                        mostrar.MostrarNombresEcosistemas(dgvAnimales, ecosistemaSeleccionado); // Actualiza lista después de editar
                    }
                }
                else
                {
                    MessageBox.Show("Este nombre está duplicado o no existe. No se puede editar de forma segura.", "Advertencia");
                }
            }

            bloqueoEvento = false; //Libera el evento para futuras interacciones 
        }

        public void Eliminar_Animal(string nombre)
        {
            Conexion conexion = new Conexion();
            MySqlConnection conn = conexion.EstablecerConexion();

            string consulEliminar = "DELETE FROM animales WHERE Nombre = @nombre"; //Elimina la información del animal de la base de datos
            using (MySqlCommand cmd = new MySqlCommand(consulEliminar, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.ExecuteNonQuery();
            }

            string reiniciarContador = "ALTER TABLE animales AUTO_INCREMENT = 1"; //Reinicia el contador despues de eliminarlo de la base de datos

            using (MySqlCommand cmdReinicio = new MySqlCommand(reiniciarContador, conn))
            {
                cmdReinicio.ExecuteNonQuery();
            }

            conexion.CerrarConexion();
        }

        private void Lista_Animales_Terrestres_Load(object sender, EventArgs e)
        {
            //LLama a los eventos para su ejecución
            dgvAnimales.CellMouseEnter += dgvAnimales_CellMouseEnter;
            dgvAnimales.CellMouseLeave += dgvAnimales_CellMouseLeave;
            dgvAnimales.SelectionChanged += dgvAnimales_SelectionChanged;
        }
            
      
        
    }
}
