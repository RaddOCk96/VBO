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
    public partial class Animales_Terrestres : Form
    {
        private int ecosistemaActual;
        private DataGridView dataGridViewTerrestre;

        public Animales_Terrestres(int idEcosistemas)
        {
            InitializeComponent();
            AnimalesTerrestre();
            AgregarTerrestre();
            ecosistemaActual = idEcosistemas;
        }
        private void AnimalesTerrestre()
        {
            dataGridViewTerrestre = new DataGridView();
            dataGridViewTerrestre.Name = "dataGridViewTerrestres";
            dataGridViewTerrestre.Location = new Point(50, 250); // debajo de los botones visibles
            dataGridViewTerrestre.Size = new Size(this.ClientSize.Width - 100, this.ClientSize.Height - 300);
            dataGridViewTerrestre.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewTerrestre.RowHeadersVisible = false; //  Esto elimina la columna lateral
            dataGridViewTerrestre.ColumnHeadersVisible = false;

            // Apariencia
            dataGridViewTerrestre.BackgroundColor = Color.White;
            dataGridViewTerrestre.BorderStyle = BorderStyle.FixedSingle;
            dataGridViewTerrestre.GridColor = Color.LightBlue;
            dataGridViewTerrestre.DefaultCellStyle.SelectionBackColor = Color.DarkOliveGreen; //Color de seleccion de celda 
            dataGridViewTerrestre.RowTemplate.Height = 40; //Define el alto de cada celda 

            dataGridViewTerrestre.AutoGenerateColumns = false;
            dataGridViewTerrestre.ColumnHeadersDefaultCellStyle.Font = new Font("Spectral", 12);
            dataGridViewTerrestre.ColumnHeadersDefaultCellStyle.BackColor = Color.SpringGreen;
            dataGridViewTerrestre.ColumnHeadersHeight = 30;

            // Columnas: ID, Nombre y Botón
            dataGridViewTerrestre.Columns.Clear();

            dataGridViewTerrestre.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ID_animal",
                HeaderText = "ID",
                Visible = false // No se muestra en pantalla
            });

            dataGridViewTerrestre.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Nombre",
                HeaderText = "Nombre",
                DataPropertyName = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly=true
            });

            DataGridViewButtonColumn columnaBoton = new DataGridViewButtonColumn()
            {
                
                Name = "VerInfo",
                HeaderText = "Ver más",
                Text = "Detalles",
                UseColumnTextForButtonValue = true,
                Width = 100
                
            };
            dataGridViewTerrestre.Columns.Add(columnaBoton);

            // Estilos de fila
            dataGridViewTerrestre.DefaultCellStyle.Font = new Font("Spectral", 12);
            dataGridViewTerrestre.RowsDefaultCellStyle.BackColor = Color.White;
            dataGridViewTerrestre.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;

            // Evento de clic en el botón de cada fila
            dataGridViewTerrestre.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                    dataGridViewTerrestre.Columns[e.ColumnIndex].Name == "VerInfo")
                {
                    var fila = dataGridViewTerrestre.Rows[e.RowIndex];
                    int id_ecosistema = 1;
                    int idAnimalActual = Convert.ToInt32(fila.Cells["ID_animal"].Value);
                    InformacionAnimalT ventanaIA = new InformacionAnimalT(idAnimalActual, id_ecosistema);
                    ventanaIA.StartPosition = this.StartPosition;
                    ventanaIA.Show();
                    this.Hide();


                }
            };
            dataGridViewTerrestre.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dataGridViewTerrestre.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(200, 230, 200);
            };
            dataGridViewTerrestre.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dataGridViewTerrestre.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(240, 250, 240);
            };
            this.Controls.Add(dataGridViewTerrestre);
            dataGridViewTerrestre.BringToFront();
        }

        private void AgregarTerrestre()
        {
            try
            {
                Conexion Rconexion = new Conexion();
                using (MySqlConnection conexion = Rconexion.EstablecerConexion())
                {
                    string query = "SELECT ID_animal, Nombre FROM animales WHERE id_ecosistema = 1";
                    using (MySqlCommand comando = new MySqlCommand(query, conexion))
                    {
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int idAnimalObtenido = Convert.ToInt32(reader["ID_animal"]);
                                string nombreDelAnimal = reader["Nombre"].ToString();

                                dataGridViewTerrestre.Rows.Add(idAnimalObtenido, nombreDelAnimal, "Detalles");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al cargar los animales terrestres:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Animales_Acuaticos_Load(object sender, EventArgs e)
        {

        }

        private void iconPictureBox1_Click(object sender, EventArgs e)
        {
            Catalogo ventanaA = new Catalogo();
            ventanaA.StartPosition = this.StartPosition;
            ventanaA.Show();
            this.Close();
        }

        private void iconPictureBox2_Click(object sender, EventArgs e)
        {
            Edicion ventanaS = new Edicion(ecosistemaActual);
            ventanaS.StartPosition = this.StartPosition;
            ventanaS.Show();
            this.Hide();
        }

        private void Animales_Terrestres_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
