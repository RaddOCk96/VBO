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
    public partial class Animales_Acuaticos : Form
    {
        private int ecosistemaActual;
        private DataGridView dataGridViewAcuaticos;

        public Animales_Acuaticos(int idEcosistemas)
        {
            InitializeComponent();
            AnimalesAcuaticos();
            AgregarAcuatico();
            ecosistemaActual = idEcosistemas;
        }
        private void AnimalesAcuaticos()
        {
            dataGridViewAcuaticos = new DataGridView();
            dataGridViewAcuaticos.Name = "dataGridViewAcuaticos";
            dataGridViewAcuaticos.Location = new Point(50, 250); // debajo de los botones visibles
            dataGridViewAcuaticos.Size = new Size(this.ClientSize.Width - 100, this.ClientSize.Height - 300);
            dataGridViewAcuaticos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // Apariencia
            dataGridViewAcuaticos.BackgroundColor = Color.White;
            dataGridViewAcuaticos.BorderStyle = BorderStyle.FixedSingle;
            dataGridViewAcuaticos.GridColor = Color.LightGray;
            dataGridViewAcuaticos.RowHeadersVisible = false; //  Esto elimina la columna lateral
            dataGridViewAcuaticos.ColumnHeadersVisible = false;  //Elimina los encabezados
            dataGridViewAcuaticos.DefaultCellStyle.SelectionBackColor = Color.DeepSkyBlue; //Color de seleccion de celda 
            dataGridViewAcuaticos.RowTemplate.Height = 40; //Define el alto de cada celda 

            dataGridViewAcuaticos.AutoGenerateColumns = false;
            dataGridViewAcuaticos.ColumnHeadersDefaultCellStyle.Font = new Font("Spectral", 12);
            dataGridViewAcuaticos.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;
            dataGridViewAcuaticos.ColumnHeadersHeight = 30;

            // Columnas: ID, Nombre y Botón
            dataGridViewAcuaticos.Columns.Clear();

            dataGridViewAcuaticos.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ID_animal",
                HeaderText = "ID",
                Visible = false // Si no quieres mostrarlo
            });

            dataGridViewAcuaticos.Columns.Add(new DataGridViewTextBoxColumn()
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

            dataGridViewAcuaticos.Columns.Add(columnaBoton);

            // Estilos de fila
            dataGridViewAcuaticos.DefaultCellStyle.Font = new Font("Spectral", 12); //Fuente y tamaño 
            dataGridViewAcuaticos.RowsDefaultCellStyle.BackColor = Color.White;
            dataGridViewAcuaticos.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;

            // Evento de clic en el botón de cada fila
            dataGridViewAcuaticos.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                dataGridViewAcuaticos.Columns[e.ColumnIndex].Name == "VerInfo")
                {
                    var fila = dataGridViewAcuaticos.Rows[e.RowIndex];
                    int idAnimalActual = Convert.ToInt32(fila.Cells["ID_animal"].Value);
                    InformacionAnimalA ventanaS = new InformacionAnimalA(idAnimalActual, ecosistemaActual);
                    ventanaS.StartPosition = this.StartPosition;
                    ventanaS.Show();
                    this.Hide();

                }
            };
            dataGridViewAcuaticos.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dataGridViewAcuaticos.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(200, 230, 250);
            };
            dataGridViewAcuaticos.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dataGridViewAcuaticos.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(230, 245, 255);
            };

            this.Controls.Add(dataGridViewAcuaticos);
            dataGridViewAcuaticos.BringToFront();
        }

        private void AgregarAcuatico()
        {
            try
            {
                Conexion Rconexion = new Conexion();
                using (MySqlConnection conexion = Rconexion.EstablecerConexion())
                {
                    string query = "SELECT ID_animal, Nombre FROM animales WHERE id_ecosistema = 2";
                    using (MySqlCommand comando = new MySqlCommand(query, conexion))
                    {
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = Convert.ToInt32(reader["ID_animal"]);
                                string nombre = reader["Nombre"].ToString();

                                dataGridViewAcuaticos.Rows.Add(id, nombre, "Detalles");
                            }
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar animales acuáticos:\n" + ex.Message);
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

        private void btnAnimalesAcua_Click(object sender, EventArgs e)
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

