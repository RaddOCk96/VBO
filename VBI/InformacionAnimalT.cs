using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using VBI.Clase;

namespace VBI
{
    public partial class InformacionAnimalT : Form
    {

        private int idAnimalActual;

        private int ecosistemaActual;
        public InformacionAnimalT(int id, int idEcosistemas)
        {
            InitializeComponent();
            idAnimalActual = id;

            ecosistemaActual = idEcosistemas;


        }


        private void label1_Click(object sender, EventArgs e)
        {
            ActualizarNombreAnimal(idAnimalActual);
        }

        private void ActualizarNombreAnimal(int id)
        {
            try
            {
                Conexion Rconexion = new Conexion();                                 //Crea un objeto y el metodo para establecer conexion 
                using (MySqlConnection conexion = Rconexion.EstablecerConexion())
                {
                    string consulta = "SELECT Nombre FROM animales WHERE ID_animal = @id";    //Se almacena la consulta dentro de una variable 
                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))      //Se envian de parametros la consulta y la conexion 
                    {
                        comando.Parameters.AddWithValue("@id", id);

                        using (MySqlDataReader reader = comando.ExecuteReader())          //Lee la información de la base de datos 
                        {
                            if (reader.Read())
                            {
                                lbNombre.Text = reader["Nombre"].ToString();             //Agrega el texto leido al label 
                            }
                            else
                            {
                                lbNombre.Text = "Animal no encontrado.";               //Sustituye el label en caso de no encontrar el animal 
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar el nombre: " + ex.Message);         //Muestra un error 
            }
        }



        private void ActualizarNombreCientifico(int id)
        {
            try
            {
                Conexion Rconexion = new Conexion();
                using (MySqlConnection conexion = Rconexion.EstablecerConexion())     //Crea un objeto y lo guarda en una variable para la conexion 
                {
                    string consulta = "SELECT NombreCientifico FROM animales WHERE ID_animal =@id";    //Se guarda la consulta en una variable
                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@id", id);                            //Se realiza la consulta 
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lbNombreCientifico.Text = reader["NombreCientifico"].ToString();         //Se reemplaza el texto del label 
                            }
                            else
                            {
                                lbNombreCientifico.Text = "Animal no encontrado";
                            }
                        }
                    }
                }
            }
            catch
            {

            }
        }

        private void InformacionAnimalT_Load(object sender, EventArgs e)     //Cambia todos los valores en cuanto se inicia 
        {
            ActualizarNombreAnimal(idAnimalActual);
            ActualizarNombreCientifico(idAnimalActual);
            MostrarImagen(idAnimalActual);
            MostrarImagen2(idAnimalActual);
            AgregarHabitat(idAnimalActual);
            AgregarAlimentacion(idAnimalActual);
            AgregarReproduccion(idAnimalActual);
            AgregarCaracteristicas(idAnimalActual);
        }

        private void label2_Click(object sender, EventArgs e)
        {
            ActualizarNombreCientifico(idAnimalActual);
        }
        private void MostrarImagen(int idAnimal)
        {
            try
            {
                Conexion Rconexion = new Conexion();
                using (MySqlConnection conexion = Rconexion.EstablecerConexion())
                {
                    string consulta = "SELECT Imagen FROM animales WHERE ID_animal = @id";
                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@id", idAnimal);
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read() && reader["Imagen"] != DBNull.Value)
                            {
                                byte[] datosImagen = (byte[])reader["Imagen"];
                                using (MemoryStream ms = new MemoryStream(datosImagen))
                                {
                                    pbImagen.Image = Image.FromStream(ms); // Asignar imagen al PictureBox
                                }
                            }
                            else
                            {
                                pbImagen.Image = null;
                                MessageBox.Show("No se encontró imagen para este animal.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la imagen: " + ex.Message);
            }
        }


        private void pbImagen_Click(object sender, EventArgs e)
        {
            MostrarImagen(idAnimalActual);
        }


        private void MostrarImagen2(int idAnimal)
        {
            try
            {
                Conexion Rconexion = new Conexion();
                using (MySqlConnection conexion = Rconexion.EstablecerConexion())
                {
                    string consulta = "SELECT Imagen2 FROM animales WHERE ID_animal = @id";
                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@id", idAnimal);
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read() && reader["Imagen2"] != DBNull.Value && ((byte[])reader["Imagen2"]).Length > 0)
                            {
                                byte[] datosImagen = (byte[])reader["Imagen2"];
                                using (MemoryStream ms = new MemoryStream(datosImagen))
                                {
                                    pbImagen2.Image = Image.FromStream(ms);
                                }

                                pbImagen2.Visible = true;
                            }
                            else
                            {
                                pbImagen2.Image = null;
                                pbImagen2.Visible = false;
                            }
                        }
                    }
                }
            }
            catch
            {
                // Silencioso: no mostrar MessageBox si falla al cargar Imagen2
                pbImagen2.Image = null;
                pbImagen2.Visible = false;
                // Ya no se muestra el mensaje de error
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void iconPictureBox1_Click(object sender, EventArgs e)
        {
            Animales_Terrestres ventanaAa = new Animales_Terrestres(ecosistemaActual);
            ventanaAa.StartPosition = this.StartPosition;
            ventanaAa.Show();
            this.Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            AgregarHabitat(idAnimalActual);
        }
        private void AgregarHabitat(int id)
        {
            try
            {
                Conexion Rconexion = new Conexion();
                using (MySqlConnection conexion = Rconexion.EstablecerConexion())     //Crea un objeto y lo guarda en una variable para la conexion 
                {
                    string consulta = "SELECT Habitat FROM animales WHERE ID_animal =@id";    //Se guarda la consulta en una variable
                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@id", id);                            //Se realiza la consulta 
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lbHabitat.Text = reader["Habitat"].ToString();         //Se reemplaza el texto del label 
                            }
                            else
                            {
                                lbHabitat.Text = "Animal no encontrado";
                            }
                        }
                    }
                }
            }
            catch
            {

            }
        }


        private void AgregarAlimentacion(int id)
        {
            try
            {
                Conexion Rconexion = new Conexion();
                using (MySqlConnection conexion = Rconexion.EstablecerConexion())     //Crea un objeto y lo guarda en una variable para la conexion 
                {
                    string consulta = "SELECT Comida FROM animales WHERE ID_animal =@id";    //Se guarda la consulta en una variable
                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@id", id);                            //Se realiza la consulta 
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lbAlimentacion.Text = reader["Comida"].ToString();         //Se reemplaza el texto del label 
                            }
                            else
                            {
                                lbAlimentacion.Text = "Animal no encontrado";
                            }
                        }
                    }
                }
            }
            catch
            {

            }
        }
        private void label5_Click(object sender, EventArgs e)
        {
            AgregarAlimentacion(idAnimalActual);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            MostrarImagen2(idAnimalActual);
        }


        private void AgregarReproduccion(int id)
        {
            try
            {
                Conexion Rconexion = new Conexion();
                using (MySqlConnection conexion = Rconexion.EstablecerConexion())     //Crea un objeto y lo guarda en una variable para la conexion 
                {
                    string consulta = "SELECT Reproduccion_carac FROM animales WHERE ID_animal =@id";    //Se guarda la consulta en una variable
                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@id", id);                            //Se realiza la consulta 
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lbReproduccion.Text = reader["Reproduccion_carac"].ToString();         //Se reemplaza el texto del label 
                            }
                            else
                            {
                                lbReproduccion.Text = "Animal no encontrado";
                            }
                        }
                    }
                }
            }
            catch
            {

            }
        }

        private void label8_Click(object sender, EventArgs e)
        {
            AgregarReproduccion(idAnimalActual);
        }

        private void label10_Click(object sender, EventArgs e)
        {
            AgregarCaracteristicas(idAnimalActual);
        }
        private void AgregarCaracteristicas(int id)
        {
            try
            {
                Conexion Rconexion = new Conexion();
                using (MySqlConnection conexion = Rconexion.EstablecerConexion())     //Crea un objeto y lo guarda en una variable para la conexion 
                {
                    string consulta = "SELECT Caracteristicas FROM animales WHERE ID_animal =@id";    //Se guarda la consulta en una variable
                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@id", id);                            //Se realiza la consulta 
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lbCaracteristicas.Text = reader["Caracteristicas"].ToString();         //Se reemplaza el texto del label 
                            }
                            else
                            {
                                lbCaracteristicas.Text = "Animal no encontrado";
                            }
                        }
                    }
                }
            }
            catch
            {

            }
        }

        private void iconPictureBox1_Click_1(object sender, EventArgs e)
        {
            Animales_Terrestres ventanaA = new Animales_Terrestres(ecosistemaActual);
            ventanaA.StartPosition = this.StartPosition;
            ventanaA.Show();
            this.Close();
        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void lbNombre_Click(object sender, EventArgs e)
        {

        }

        private void lbNombreCientifico_Click(object sender, EventArgs e)
        {

        }
    }
}
