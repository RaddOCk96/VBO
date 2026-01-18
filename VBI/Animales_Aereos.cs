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
using VBI.Clase;

namespace VBI
{
    public partial class Animales_Aereos : Form
    {
        private int ecosistemaActual;
        private DataGridView dataGridViewAereos;

        public Animales_Aereos(int idEcosistemas)
        {
            InitializeComponent();

            ecosistemaActual = idEcosistemas;

            AnimalesAereos();
            AgregarAereos();
        }
        private void AnimalesAereos()
        {
            dataGridViewAereos = new DataGridView();
            dataGridViewAereos.Name = "dataGridViewAereos";
            dataGridViewAereos.Location = new Point(50, 250); // debajo de los botones visibles
            dataGridViewAereos.Size = new Size(this.ClientSize.Width - 100, this.ClientSize.Height - 300);
            dataGridViewAereos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // Apariencia
            dataGridViewAereos.BackgroundColor = Color.White;
            dataGridViewAereos.BorderStyle = BorderStyle.FixedSingle;
            dataGridViewAereos.GridColor = Color.LightBlue;
            dataGridViewAereos.RowHeadersVisible = false; //Elimina la columna lateral
            dataGridViewAereos.ColumnHeadersVisible = false;  //Elimina los encabezados
            dataGridViewAereos.DefaultCellStyle.SelectionBackColor = Color.SandyBrown; //Color de seleccion de celda 
            
            dataGridViewAereos.RowTemplate.Height = 40; //Define el alto de cada celda

            dataGridViewAereos.AutoGenerateColumns = false;
            dataGridViewAereos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridViewAereos.ColumnHeadersDefaultCellStyle.BackColor = Color.OrangeRed;
            dataGridViewAereos.ColumnHeadersHeight = 30;

            // Columnas: ID, Nombre y Botón
            dataGridViewAereos.Columns.Clear();

            dataGridViewAereos.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Id",
                HeaderText = "ID",
                Visible = false // No se muestra en pantalla
            });

            dataGridViewAereos.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Nombre",
                HeaderText = "Nombre",
                DataPropertyName = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true
            });

            DataGridViewButtonColumn columnaBoton = new DataGridViewButtonColumn()
            {
                Name = "VerInfo",
                HeaderText = "Ver más",
                Text = "Detalles",
                UseColumnTextForButtonValue = true,
                Width = 100
            };
            dataGridViewAereos.Columns.Add(columnaBoton);

            // Estilos de fila
            dataGridViewAereos.DefaultCellStyle.Font = new Font("Spectral", 12);
            dataGridViewAereos.RowsDefaultCellStyle.BackColor = Color.White;
            dataGridViewAereos.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;

            // Evento de clic en el botón de cada fila
            dataGridViewAereos.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                    dataGridViewAereos.Columns[e.ColumnIndex].Name == "VerInfo")
                {
                    var fila = dataGridViewAereos.Rows[e.RowIndex];
                    int idAnimalActual = Convert.ToInt32(fila.Cells["Id"].Value);
                    InformacionAnimalAE ventanaS = new InformacionAnimalAE(idAnimalActual, ecosistemaActual);
                    ventanaS.StartPosition = this.StartPosition;
                    ventanaS.Show();
                    this.Hide();

                }
            };
            dataGridViewAereos.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dataGridViewAereos.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 180);
            };
            dataGridViewAereos.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dataGridViewAereos.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(253, 248, 240);
            };

            this.Controls.Add(dataGridViewAereos);
            dataGridViewAereos.BringToFront();
        }

        private void AgregarAereos()
        {
            try
            {
                Conexion Rconexion = new Conexion();
                using (MySqlConnection conexion = Rconexion.EstablecerConexion())
                {
                    string query = "SELECT ID_animal, Nombre FROM animales WHERE id_ecosistema = 3";
                    using (MySqlCommand comando = new MySqlCommand(query, conexion))
                    {
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int idAnimalObtenido = Convert.ToInt32(reader["ID_animal"]);
                                string nombreDelAnimal = reader["Nombre"].ToString();

                                dataGridViewAereos.Rows.Add(idAnimalObtenido, nombreDelAnimal, "Detalles");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al cargar los animales aéreos:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Animales_Acuaticos_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int idAnimalActual = 3;
            InformacionAnimalAE ventanaS = new InformacionAnimalAE(idAnimalActual, ecosistemaActual);
            ventanaS.StartPosition = this.StartPosition;
            ventanaS.Show();
            this.Hide();
        }

        private void iconPictureBox1_Click(object sender, EventArgs e)
        {
            Catalogo ventanaAnterior = new Catalogo();
            ventanaAnterior.StartPosition = this.StartPosition;
            ventanaAnterior.Show();
            this.Close();
        }

        private void btnListaAnimalesAe_Click(object sender, EventArgs e)
        {
         
        }

        private void Animales_Aereos_Load(object sender, EventArgs e)
        {

        }

        private void iconPictureBox2_Click(object sender, EventArgs e)
        {
            Edicion ventanaLista = new Edicion(ecosistemaActual);
            ventanaLista.StartPosition = this.StartPosition;
            ventanaLista.Show();
            this.Hide();
        }
    }
}
