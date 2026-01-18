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
    public partial class Editar_Animal : Form
    {
        byte[] imagenByte1;
        byte[] imagenByte2;
        int id_ecosistema;
        string EdTipo_Alimentacion;
        string EdTipo_reproduccion;
        string nombreOriginal;

        private int ecosistemaActual;

        public Editar_Animal(string nombreAnimal, int idEcosistemas)
        {
            InitializeComponent();

            AplicarDecoracionNatural();

            nombreOriginal = nombreAnimal;

            ecosistemaActual = idEcosistemas;


            // Carga de opciones al iniciar
            cbEcosistema.Items.Add("Terrestres");
            cbEcosistema.Items.Add("Acuáticos");
            cbEcosistema.Items.Add("Aéreos");

            cbEdAlimentacion.Items.Add("Herbivoro");
            cbEdAlimentacion.Items.Add("Carnivoro");
            cbEdAlimentacion.Items.Add("Omnivoro");
            cbEdAlimentacion.Items.Add("Insectivoro");

            cbEdReproduccion.Items.Add("Viviparo");
            cbEdReproduccion.Items.Add("Oviparo");
            cbEdReproduccion.Items.Add("Ovoviviparo");

            CargarDatosAnimal(nombreAnimal); //Carga los datos del animal
        }

        private void AplicarDecoracionNatural()
        {
            //////Boton Cargar Imagen 1
            btnEdImagen.FlatStyle = FlatStyle.Flat;
            btnEdImagen.BackColor = ColorTranslator.FromHtml("#F1F6F3");       // Fondo principal suave
            btnEdImagen.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            btnEdImagen.Font = new Font("Spectral", 10.5f, FontStyle.Bold);
            btnEdImagen.Text = "Cargar Imagen";

            // Ícono de cámara reducido a 24x24 px para que no lo tape
            Image iconoReducido = new Bitmap(Properties.Resources.camara_icon, new Size(24, 24));
            btnEdImagen.Image = iconoReducido;

            //  Alineación equilibrada
            btnEdImagen.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEdImagen.ImageAlign = ContentAlignment.MiddleLeft;
            btnEdImagen.TextAlign = ContentAlignment.MiddleCenter;
            btnEdImagen.Padding = new Padding(8, 4, 8, 4);  // Espacio interno

            //  Ajusta el tamaño general del botón si lo deseas más ancho
            btnEdImagen.Size = new Size(200, 45);

            // Efecto Hover visual
            btnEdImagen.MouseEnter += (s, e) =>
            {
                btnEdImagen.BackColor = ColorTranslator.FromHtml("#8AB9A3");   // Verde húmedo medio
            };
            btnEdImagen.MouseLeave += (s, e) =>
            {
                btnEdImagen.BackColor = ColorTranslator.FromHtml("#F1F6F3");
            };

            // Centrar el botón horizontalmente debajo del ícono de paisaje
            btnEdImagen.Location = new Point(
                pbEdImagen1.Left + (pbEdImagen1.Width - btnEdImagen.Width) / 2,
                pbEdImagen1.Bottom + 20 // ← separa 10 píxeles hacia abajo del PictureBox
            );

            btnEdImagen.BringToFront(); // Asegura que sea visible si hay otros elementos


            //////Botón Cargar Imagen 2
            btnEdImagen2.FlatStyle = FlatStyle.Flat;
            btnEdImagen2.BackColor = ColorTranslator.FromHtml("#F1F6F3");       // Fondo principal suave
            btnEdImagen2.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            btnEdImagen2.Font = new Font("Spectral", 10.5f, FontStyle.Bold);
            btnEdImagen2.Text = "Cargar Imagen";

            // Ícono de cámara reducido a 24x24 px para que no lo tape
            Image iconoReducido2 = new Bitmap(Properties.Resources.camara_icon, new Size(24, 24));
            btnEdImagen2.Image = iconoReducido2;

            // Alineación equilibrada
            btnEdImagen2.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEdImagen2.ImageAlign = ContentAlignment.MiddleLeft;
            btnEdImagen2.TextAlign = ContentAlignment.MiddleCenter;
            btnEdImagen2.Padding = new Padding(8, 4, 8, 4);  // Espacio interno

            // Ajusta el tamaño general del botón si lo deseas más ancho
            btnEdImagen2.Size = new Size(200, 45);

            // Efecto Hover visual
            btnEdImagen2.MouseEnter += (s, e) =>
            {
                btnEdImagen2.BackColor = ColorTranslator.FromHtml("#8AB9A3");   // Verde húmedo medio
            };
            btnEdImagen2.MouseLeave += (s, e) =>
            {
                btnEdImagen2.BackColor = ColorTranslator.FromHtml("#F1F6F3");
            };

            // Centrar el botón horizontalmente debajo del ícono de paisaje
            btnEdImagen2.Location = new Point(
                pbEdImagen2.Left + (pbEdImagen2.Width - btnEdImagen2.Width) / 2,
                pbEdImagen2.Bottom + 20 // ← separa 10 píxeles hacia abajo del PictureBox
            );

            btnEdImagen2.BringToFront(); // Asegura que sea visible si hay otros elementos

            //Campos de textos
            txtEdNombre.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            txtEdNombre.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            txtEdNombre.Font = new Font("Spectral", 12f, FontStyle.Regular);
            txtEdNombre.BorderStyle = BorderStyle.FixedSingle;

            txtEdCientifico.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            txtEdCientifico.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            txtEdCientifico.Font = new Font("Spectral", 12f, FontStyle.Regular);
            txtEdCientifico.BorderStyle = BorderStyle.FixedSingle;

            txtEdAlDescripcion.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            txtEdAlDescripcion.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            txtEdAlDescripcion.Font = new Font("Spectral", 12f, FontStyle.Regular);
            txtEdAlDescripcion.BorderStyle = BorderStyle.FixedSingle;

            txtEdReDescripcion.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            txtEdReDescripcion.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            txtEdReDescripcion.Font = new Font("Spectral", 12f, FontStyle.Regular);
            txtEdReDescripcion.BorderStyle = BorderStyle.FixedSingle;

            txtEdHabitat.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            txtEdHabitat.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            txtEdHabitat.Font = new Font("Spectral", 12f, FontStyle.Regular);
            txtEdHabitat.BorderStyle = BorderStyle.FixedSingle;

            txtEdCaracteristicas.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            txtEdCaracteristicas.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            txtEdCaracteristicas.Font = new Font("Spectral", 12f, FontStyle.Regular);
            txtEdCaracteristicas.BorderStyle = BorderStyle.FixedSingle;

            //De los comboBox
            cbEdAlimentacion.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            cbEdAlimentacion.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            cbEdAlimentacion.Font = new Font("Spectral", 12f, FontStyle.Regular);
            cbEdAlimentacion.FlatStyle = FlatStyle.Flat;
            cbEdAlimentacion.DropDownStyle = ComboBoxStyle.DropDownList;

            cbEdReproduccion.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            cbEdReproduccion.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            cbEdReproduccion.Font = new Font("Spectral", 12f, FontStyle.Regular);
            cbEdReproduccion.FlatStyle = FlatStyle.Flat;
            cbEdReproduccion.DropDownStyle = ComboBoxStyle.DropDownList;

            cbEcosistema.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            cbEcosistema.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            cbEcosistema.Font = new Font("Spectral", 12f, FontStyle.Regular);
            cbEcosistema.FlatStyle = FlatStyle.Flat;
            cbEdAlimentacion.DropDownStyle = ComboBoxStyle.DropDownList;


            // 💾 Estilo de botón Guardar
            btnEdGuardar.FlatStyle = FlatStyle.Flat;
            btnEdGuardar.BackColor = ColorTranslator.FromHtml("#3B6A5B");
            btnEdGuardar.ForeColor = Color.White;
            btnEdGuardar.Font = new Font("Spectral", 13, FontStyle.Bold);
            btnEdGuardar.Text = "Guardar";
            btnEdGuardar.ImageAlign = ContentAlignment.MiddleLeft;
        }

        private void Editar_Animal_Load(object sender, EventArgs e)
        {

        }

        private void CargarDatosAnimal(string nombre)
        {
            Conexion reconexion3 = new Conexion();
            MySqlConnection conn = reconexion3.EstablecerConexion(); //Se conecta a la base de datos

            string consultaCargar = "SELECT Nombre, NombreCientifico, Tipo_reproduccion, Reproduccion_carac, Tipo_alimentacion, Comida, Habitat, Caracteristicas, Imagen, Imagen2, id_ecosistema FROM animales WHERE Nombre = @nombre"; //Busca el nombre del animal en la base de datos


            //Carga toda la información almacenada en el formulario
            using (MySqlCommand cmd = new MySqlCommand(consultaCargar, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);

                try
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtEdNombre.Text = reader["Nombre"].ToString();
                            txtEdCientifico.Text = reader["NombreCientifico"].ToString();
                            txtEdReDescripcion.Text = reader["Reproduccion_carac"].ToString();
                            txtEdAlDescripcion.Text = reader["Comida"].ToString();
                            txtEdHabitat.Text = reader["Habitat"].ToString();
                            txtEdCaracteristicas.Text = reader["Caracteristicas"].ToString();

                            cbEdReproduccion.Text = reader["Tipo_reproduccion"].ToString();
                            cbEdAlimentacion.Text = reader["Tipo_Alimentacion"].ToString();
                            id_ecosistema = Convert.ToInt32(reader["id_ecosistema"]);
                            cbEcosistema.SelectedIndex = id_ecosistema - 1;


                            //Carga la imagen 1 guardada 
                            if (reader["Imagen"] != DBNull.Value)
                            {
                                byte[] imagenBytes1 = (byte[])reader["Imagen"];

                                using (MemoryStream ms1 = new MemoryStream(imagenBytes1))
                                {
                                    pbEdImagen1.Image = Image.FromStream(ms1);
                                }
                            }

                            else
                            {
                                pbEdImagen1.Image = Properties.Resources.modo_paisaje;
                            }

                            //Carga la imagen 2 guardada
                            if (reader["Imagen2"] != DBNull.Value)
                            {
                                try
                                {
                                    byte[] imagenBytes2 = (byte[])reader["Imagen2"];

                                    using (MemoryStream ms2 = new MemoryStream(imagenBytes2))
                                    {
                                        pbEdImagen2.Image = Image.FromStream(ms2);
                                    }

                                }

                                catch
                                {
                                    pbEdImagen2.Image = Properties.Resources.modo_paisaje; // Si los bytes no forman una imagen válida
                                }

                            }
                        
                            else
                            {
                                pbEdImagen2.Image = Properties.Resources.modo_paisaje; //Si no hay imagen muestra el icono 
                            }
                        }

                        else
                        {
                            MessageBox.Show("No se encontró el animal con ese nombre.", "Advertencia");
                        }
                    }
                }

                catch (Exception ex)
                {
                    MessageBox.Show("Ocurrió un error al cargar el animal:\n" + ex.Message, "Error");
                }

                reconexion3.CerrarConexion();
            }
        }

        private void btnEdGuardar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtEdNombre.Text))
            {
                string nuevoNombre = txtEdNombre.Text.Trim();

                if (!nuevoNombre.Equals(nombreOriginal, StringComparison.OrdinalIgnoreCase) && Validar.NombreAnimalExiste(nuevoNombre))
                {
                    MessageBox.Show($"Ya existe otro animal llamado \"{nuevoNombre}\". No se puede guardar.",
                                    "Nombre duplicado",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                //Validación de campos pequeños
                int maxCaracteresNom = 45;
                int maxCarateresCienti = 150;

                List<string> errores = new List<string>();

                //Se hace la validación de campos
                if (txtEdNombre.Text.Length > maxCaracteresNom) //Nombre
                {
                    errores.Add($"Nombre ({txtEdNombre.Text.Length} / {maxCaracteresNom})"); //Muestra el número de caracteres ingresados y el límite
                }

                if (txtEdCientifico.Text.Length > maxCarateresCienti) //Nombre Científico
                {
                    errores.Add($"Nombre científico ({txtEdCientifico.Text.Length} / {maxCarateresCienti})"); //Muestra el número de cararcteres ingresados y el límite
                }


                //Validación de campos largos
                int maxCaracteresDesc = 350;

                //Se hace la validación de campos 
                if (txtEdAlDescripcion.Text.Length > maxCaracteresDesc)
                {
                    errores.Add($"Descripción de alimentación ({txtEdAlDescripcion.Text.Length} / {maxCaracteresDesc})");
                }

                if (txtEdHabitat.Text.Length > maxCaracteresDesc)
                {
                    errores.Add($"Hábitat ({txtEdHabitat.Text.Length} / {maxCaracteresDesc})");
                }

                int maxCaracteresRepro = 650;
                int maxCaracteresCarac = 900;

                if (txtEdReDescripcion.Text.Length > maxCaracteresRepro)
                {
                    errores.Add($"Descripción de reproducción ({txtEdReDescripcion.Text.Length} / {maxCaracteresRepro})");
                }

                //Muestra el número de cararcteres ingresados y el límite


                if (txtEdCaracteristicas.Text.Length > maxCaracteresCarac)
                {                                                                                                              //Muestra el número de cararcteres ingresados y el límite
                    errores.Add($"Características ({txtEdCaracteristicas.Text.Length} / {maxCaracteresCarac})");
                }

                //Valida la cantidad de campos que superan el límite
                if (errores.Count > 0)
                {
                    string mensajeError = string.Join("\n-", errores);

                    MessageBox.Show($"Los siguientes campos superan el límite:\n\n- {mensajeError}", "Límites de caracteres", MessageBoxButtons.OK, MessageBoxIcon.Warning); //Muestra los campos en donde se supera el límite de caracteres

                    return; //Retorna el valor
                }

                Conexion conexionGuardar = new Conexion();
                MySqlConnection conn = conexionGuardar.EstablecerConexion();

                string consultActualizar = @"UPDATE animales SET  
                     Nombre = @nuevoNombre,
                     NombreCientifico = @nuevoCientifico,
                     Tipo_reproduccion = @nuevoTrepro,
                     Reproduccion_carac = @nuevoReproCarac,
                     Tipo_alimentacion = @nuevoTAlimentacion,
                     Comida = @nuevaComida,
                     Habitat = @nuevaHabitat,
                     Caracteristicas = @nuevaCaracteristica,
                     Imagen = @nuevaImagen,
                     Imagen2 = @nuevaImagen2,
                     id_ecosistema = @nuevoIdEco
                     WHERE Nombre = @nombreOriginal"; //Actualiza la información

                //Se guardan todos los cambios
                using (MySqlCommand cmd = new MySqlCommand(consultActualizar, conn))
                {
                    cmd.Parameters.AddWithValue("@nuevoNombre", txtEdNombre.Text);
                    cmd.Parameters.AddWithValue("@nuevoCientifico", txtEdCientifico.Text);
                    cmd.Parameters.AddWithValue("@nuevoTrepro", EdTipo_reproduccion);
                    cmd.Parameters.AddWithValue("@nuevoReproCarac", txtEdReDescripcion.Text);
                    cmd.Parameters.AddWithValue("@nuevoTAlimentacion", EdTipo_Alimentacion);
                    cmd.Parameters.AddWithValue("@nuevaComida", txtEdAlDescripcion.Text);
                    cmd.Parameters.AddWithValue("@nuevaHabitat", txtEdHabitat.Text);
                    cmd.Parameters.AddWithValue("@nuevaCaracteristica", txtEdCaracteristicas.Text);
                    cmd.Parameters.AddWithValue("@nuevoIdEco", id_ecosistema);
                    cmd.Parameters.AddWithValue("@nombreOriginal", nombreOriginal);


                    //Imagen 1

                    //En caso de que el usuario no selecciona nada en imagen 1 se guardará el anterior registrado
                    if (imagenByte1 != null && imagenByte1.Length > 0)
                    {
                        cmd.Parameters.AddWithValue("@nuevaImagen", imagenByte1);
                    }

                    else if (pbEdImagen1.Image != null)
                    {
                        using (MemoryStream ms1 = new MemoryStream())
                        {
                            pbEdImagen1.Image.Save(ms1, System.Drawing.Imaging.ImageFormat.Png);
                            cmd.Parameters.AddWithValue("@nuevaImagen", ms1.ToArray());
                        }
                    }

                    else
                    {
                        cmd.Parameters.AddWithValue("@nuevaImagen", DBNull.Value);
                    }

                    //Imagen 2

                    //En caso de que el usuario no se seleccione nada en imagen 2, se guardará el anterior registrado
                    if (imagenByte2 != null && imagenByte2.Length > 0)
                    {
                        cmd.Parameters.AddWithValue("@nuevaImagen2", imagenByte2);
                    }

                    else if (pbEdImagen2.Image != null)
                    {
                        using (MemoryStream ms2 = new MemoryStream())
                        {
                            pbEdImagen2.Image.Save(ms2, System.Drawing.Imaging.ImageFormat.Png);
                            cmd.Parameters.AddWithValue("@nuevaImagen2", ms2.ToArray());
                        }
                    }

                    else
                    {
                        cmd.Parameters.AddWithValue("@nuevaImagen2", DBNull.Value);
                    }


                    try
                    {
                        int resultado = cmd.ExecuteNonQuery();

                        if (resultado > 0)
                        {
                            MessageBox.Show("Animal actualizado correctamente.");
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("No se pudo actualizar el animal.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al actualizar el animal:\n" + ex.Message, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    conexionGuardar.CerrarConexion();
                }

            }

            else
            {
                MessageBox.Show("Completa los campos obligatorios.");
            }
        }

        //Cargar Imagen 1
        private void btnEdImagen_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog selectorImagen1 = new OpenFileDialog();
                selectorImagen1.Title = "Seleccionar imagen";

                if (selectorImagen1.ShowDialog() == DialogResult.OK)
                {
                    pbEdImagen1.Image = Image.FromStream(selectorImagen1.OpenFile());
                    MemoryStream memoria1 = new MemoryStream();
                    pbEdImagen1.Image.Save(memoria1, System.Drawing.Imaging.ImageFormat.Png);

                    imagenByte1 = memoria1.ToArray();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al cargar la imagen 1: \n" + ex.Message, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //Cargar Imagen 2
        private void btnEdImagen2_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog selectorImagen2 = new OpenFileDialog();
                selectorImagen2.Title = "Seleccionar imagen";

                if (selectorImagen2.ShowDialog() == DialogResult.OK)
                {
                    pbEdImagen2.Image = Image.FromStream(selectorImagen2.OpenFile());
                    MemoryStream memoria2 = new MemoryStream();
                    pbEdImagen2.Image.Save(memoria2, System.Drawing.Imaging.ImageFormat.Png);

                    imagenByte2 = memoria2.ToArray();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al cargar la imagen 1: \n" + ex.Message, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        //Botón para regresar a la sección de "Animales Terrestres"
        private void iconPictureBox1_Click(object sender, EventArgs e)
        {
            Edicion ventanaA = new Edicion(ecosistemaActual);
            ventanaA.StartPosition = this.StartPosition;
            this.DialogResult = DialogResult.Cancel; //Cancela la los cambios si los realizó o no
            this.Close();
        }




        //Información de los tipos de alimentación
        private void cbAlimentacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbEdAlimentacion.Text)
            {
                case "Herbivoro":
                    EdTipo_Alimentacion = "Herbivoro";
                    break;
                case "Carnivoros":
                    EdTipo_Alimentacion = "Carnivoro";
                    break;
                case "Omnivoro":
                    EdTipo_Alimentacion = "Omnivoro";
                    break;
                case "Insectivoro":
                    EdTipo_Alimentacion = "Insectivoro";
                    break;
            }
        }

        //Información de tipos de reproducción
        private void cbReproduccion_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbEdReproduccion.Text)
            {
                case "Viviparo":
                    EdTipo_reproduccion = "Viviparo";
                    break;
                case "Oviparo":
                    EdTipo_reproduccion = "Oviparo";
                    break;
                case "Ovoviviparo":
                    EdTipo_reproduccion = "Ovoviviparo";
                    break;
            }
        }

        //Muestra la información en el comboBox de "Tipo de Reproducción"
        private void cbEdReproduccion_SelectedIndexChanged(object sender, EventArgs e)
        {
            EdTipo_reproduccion = cbEdReproduccion.Text;
        }

        //Muestra la información en ek comboBox de "Tipo de Alimentación"
        private void cbEdAlimentacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            EdTipo_Alimentacion = cbEdAlimentacion.Text;
        }

        //Id de los ecosistemas y sus opciones
        private void cbEcosistema_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            switch (cbEcosistema.Text)
            {
                case "Terrestres":
                    id_ecosistema = 1;
                    break;
                case "Acuáticos":
                    id_ecosistema = 2;
                    break;
                case "Aéreos":
                    id_ecosistema = 3;
                    break;
                default:
                    id_ecosistema = 0;
                    break;
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
