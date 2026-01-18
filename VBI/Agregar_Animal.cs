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
    public partial class Agregar_Animal : Form
    {
        byte[] imagenByte1;
        byte[] imagenByte2;
        int id_ecosistema;
        string Tipo_reproduccion;
        string Tipo_alimentacion;

        private int ecosistemaActual;

        public Agregar_Animal(int idEcosistemas)
        {
            InitializeComponent();

            AplicarDecoracionNatural();      //Inicia todas las decoraciones 

            ecosistemaActual = idEcosistemas;

            cbEcosistema.Items.Add("Terrestres");
            cbEcosistema.Items.Add("Acuáticos");
            cbEcosistema.Items.Add("Aéreos");

            cbAlimentacion.Items.Add("Herbivoro");
            cbAlimentacion.Items.Add("Carnivoro");
            cbAlimentacion.Items.Add("Omnivoro");
            cbAlimentacion.Items.Add("Insectivoro");

            cbReproduccion.Items.Add("Viviparo");
            cbReproduccion.Items.Add("Oviparo");
            cbReproduccion.Items.Add("Ovoviviparo");

            //Muestra el icono de imagen por defecto en los pictureBox
            pbAgImagen1.Image = Properties.Resources.modo_paisaje;                  
            pbAgImagen2.Image = Properties.Resources.modo_paisaje;

        }

        private void AplicarDecoracionNatural()
        {
            //////Boton Cargar Imagen 1
            btnAgImagen1.FlatStyle = FlatStyle.Flat;
            btnAgImagen1.BackColor = ColorTranslator.FromHtml("#F1F6F3");       // Fondo principal suave
            btnAgImagen1.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            btnAgImagen1.Font = new Font("Spectral", 10.5f, FontStyle.Bold);
            btnAgImagen1.Text = "Cargar Imagen";

            // Ícono de cámara reducido a 24x24 px para que no lo tape
            Image iconoReducido = new Bitmap(Properties.Resources.camara_icon, new Size(24, 24));
            btnAgImagen1.Image = iconoReducido;

            //  Alineación equilibrada
            btnAgImagen1.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAgImagen1.ImageAlign = ContentAlignment.MiddleLeft;
            btnAgImagen1.TextAlign = ContentAlignment.MiddleCenter;
            btnAgImagen1.Padding = new Padding(8, 4, 8, 4);  // Espacio interno

            //  Ajusta el tamaño general del botón si lo deseas más ancho
            btnAgImagen1.Size = new Size(200, 45);

            // Efecto Hover visual
            btnAgImagen1.MouseEnter += (sender, eventArgs) =>
            {
                btnAgImagen1.BackColor = ColorTranslator.FromHtml("#8AB9A3");   // Verde húmedo medio
            };
            btnAgImagen1.MouseLeave += (sender, eventArgs) =>
            {
                btnAgImagen1.BackColor = ColorTranslator.FromHtml("#F1F6F3");
            };

            // Centrar el botón horizontalmente debajo del ícono de paisaje
            btnAgImagen1.Location = new Point(
                pbAgImagen1.Left + (pbAgImagen1.Width - btnAgImagen1.Width) / 2,
                pbAgImagen1.Bottom + 20 // ← separa 10 píxeles hacia abajo del PictureBox
            );

            btnAgImagen1.BringToFront(); // Asegura que sea visible si hay otros elementos


            //////Botón Cargar Imagen 2
            btnAgImagen2.FlatStyle = FlatStyle.Flat;
            btnAgImagen2.BackColor = ColorTranslator.FromHtml("#F1F6F3");       // Fondo principal suave
            btnAgImagen2.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            btnAgImagen2.Font = new Font("Spectral", 10.5f, FontStyle.Bold);
            btnAgImagen2.Text = "Cargar Imagen";

            // Ícono de cámara reducido a 24x24 px para que no lo tape
            Image iconoReducido2 = new Bitmap(Properties.Resources.camara_icon, new Size(24, 24));
            btnAgImagen2.Image = iconoReducido2;

            // Alineación equilibrada
            btnAgImagen2.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAgImagen2.ImageAlign = ContentAlignment.MiddleLeft;
            btnAgImagen2.TextAlign = ContentAlignment.MiddleCenter;
            btnAgImagen2.Padding = new Padding(8, 4, 8, 4);  // Espacio interno

            // Ajusta el tamaño general del botón si lo deseas más ancho
            btnAgImagen2.Size = new Size(200, 45);

            // Efecto Hover visual
            btnAgImagen2.MouseEnter += (sender, eventArgs) =>
            {
                btnAgImagen2.BackColor = ColorTranslator.FromHtml("#8AB9A3");   // Verde húmedo medio
            };
            btnAgImagen2.MouseLeave += (sender, eventArgs) =>
            {
                btnAgImagen2.BackColor = ColorTranslator.FromHtml("#F1F6F3");
            };

            // Centrar el botón horizontalmente debajo del ícono de paisaje
            btnAgImagen2.Location = new Point(
                pbAgImagen2.Left + (pbAgImagen2.Width - btnAgImagen2.Width) / 2,
                pbAgImagen2.Bottom + 20 // ← separa 10 píxeles hacia abajo del PictureBox
            );

            btnAgImagen2.BringToFront(); // Asegura que sea visible si hay otros elementos

            //Campos de textos
            txtAgNombre.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            txtAgNombre.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            txtAgNombre.Font = new Font("Spectral", 12f, FontStyle.Regular);
            txtAgNombre.BorderStyle = BorderStyle.FixedSingle;

            txtAgCientifico.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            txtAgCientifico.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            txtAgCientifico.Font = new Font("Spectral", 12f, FontStyle.Regular);
            txtAgCientifico.BorderStyle = BorderStyle.FixedSingle;

            txtAgAlDescripcion.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            txtAgAlDescripcion.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            txtAgAlDescripcion.Font = new Font("Spectral", 12f, FontStyle.Regular);
            txtAgAlDescripcion.BorderStyle = BorderStyle.FixedSingle;

            txtAgReDescripcion.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            txtAgReDescripcion.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            txtAgReDescripcion.Font = new Font("Spectral", 12f, FontStyle.Regular);
            txtAgReDescripcion.BorderStyle = BorderStyle.FixedSingle;

            txtAgHaDescripcion.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            txtAgHaDescripcion.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            txtAgHaDescripcion.Font = new Font("Spectral", 12f, FontStyle.Regular);
            txtAgHaDescripcion.BorderStyle = BorderStyle.FixedSingle;

            txtAgCaracteristicas.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            txtAgCaracteristicas.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            txtAgCaracteristicas.Font = new Font("Spectral", 12f, FontStyle.Regular);
            txtAgCaracteristicas.BorderStyle = BorderStyle.FixedSingle;

            //De los comboBox
            cbAlimentacion.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            cbAlimentacion.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            cbAlimentacion.Font = new Font("Spectral", 12f, FontStyle.Regular);
            cbAlimentacion.FlatStyle = FlatStyle.Flat;
            cbAlimentacion.DropDownStyle = ComboBoxStyle.DropDownList;


            cbReproduccion.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            cbReproduccion.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            cbReproduccion.Font = new Font("Spectral", 12f, FontStyle.Regular);
            cbReproduccion.FlatStyle = FlatStyle.Flat;
            cbReproduccion.DropDownStyle = ComboBoxStyle.DropDownList;


            cbEcosistema.BackColor = ColorTranslator.FromHtml("#F7FBF9");
            cbEcosistema.ForeColor = ColorTranslator.FromHtml("#3B6A5B");
            cbEcosistema.Font = new Font("Spectral", 12f, FontStyle.Regular);
            cbEcosistema.FlatStyle = FlatStyle.Flat;
            cbEcosistema.DropDownStyle = ComboBoxStyle.DropDownList;

            // 💾 Estilo de botón Guardar
            btnAgGuardar.FlatStyle = FlatStyle.Flat;
            btnAgGuardar.BackColor = ColorTranslator.FromHtml("#3B6A5B");
            btnAgGuardar.ForeColor = Color.White;
            btnAgGuardar.Font = new Font("Spectral", 13, FontStyle.Bold);
            btnAgGuardar.Text = "Guardar";
            btnAgGuardar.ImageAlign = ContentAlignment.MiddleLeft;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void Agregar_Animal_Load(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtAgNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAgImagen2_Click(object sender, EventArgs e)
        {
            //Carga la una imagen en el pictureBox 2
            try
            {
                OpenFileDialog selectorImagen2 = new OpenFileDialog();
                selectorImagen2.Title = "Seleccionar imagen";

                if (selectorImagen2.ShowDialog() == DialogResult.OK)
                {
                    pbAgImagen2.Image = Image.FromStream(selectorImagen2.OpenFile());
                    MemoryStream memoria2 = new MemoryStream();
                    pbAgImagen2.Image.Save(memoria2, System.Drawing.Imaging.ImageFormat.Png);

                    imagenByte2 = memoria2.ToArray();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al cargar la imagen 2: \n" + ex.Message, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btnAgGuardar_Click(object sender, EventArgs e)
        {
            Conexion Rconexion = new Conexion();                             //Se crea un objeto para la conexión
            using (MySqlConnection conexion = Rconexion.EstablecerConexion())   //Se inicia la conexión 
            {


                if (!string.IsNullOrWhiteSpace(txtAgAlDescripcion.Text) &&
                  !string.IsNullOrWhiteSpace(cbAlimentacion.Text) &&
                  !string.IsNullOrWhiteSpace(txtAgCaracteristicas.Text) &&
                  !string.IsNullOrWhiteSpace(txtAgCientifico.Text) &&      //Si todos los campos seleccionados están llenados
                  !string.IsNullOrWhiteSpace(txtAgHaDescripcion.Text) &&   //procede con el registro
                  !string.IsNullOrWhiteSpace(txtAgNombre.Text) &&
                  !string.IsNullOrWhiteSpace(cbEcosistema.Text) &&
                  !string.IsNullOrWhiteSpace(cbReproduccion.Text) &&
                  !string.IsNullOrWhiteSpace(txtAgReDescripcion.Text) &&
                   id_ecosistema != 0)
                {
                    string nombreAnimal = txtAgNombre.Text.Trim();

                    if (Clase.Validar.NombreAnimalExiste(nombreAnimal))
                    {
                        MessageBox.Show($"El animal \"{nombreAnimal}\". No se puede registrar.", "Nombre duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    //Validación de campos pequeños
                    int maxCaracteresNom = 45;
                    int maxCarateresCienti = 150;

                    List<string> errores = new List<string>();

                    //Se hace la validación de campos
                    if (txtAgNombre.Text.Length > maxCaracteresNom) //Nombre
                    {
                        errores.Add($"Nombre ({txtAgNombre.Text.Length} / {maxCaracteresNom})"); //Muestra el número de caracteres ingresados y el límite
                    }

                    if (txtAgCientifico.Text.Length > maxCarateresCienti) //Nombre Científico
                    {
                        errores.Add($"Nombre científico ({txtAgCientifico.Text.Length} / {maxCarateresCienti})"); //Muestra el número de cararcteres ingresados y el límite
                    }


                    //Validación de campos largos
                    int maxCaracteresDesc = 350;

                    //Se hace la validación de campos 
                    if (txtAgAlDescripcion.Text.Length > maxCaracteresDesc)
                    {
                        errores.Add($"Descripción de alimentación ({txtAgAlDescripcion.Text.Length} / {maxCaracteresDesc})");
                    }

                    if (txtAgHaDescripcion.Text.Length > maxCaracteresDesc)
                    {
                        errores.Add($"Hábitat ({txtAgHaDescripcion.Text.Length} / {maxCaracteresDesc})");
                    }

                    int maxCaracteresRepro = 650;
                    int maxCaracteresCarac = 900;

                    if (txtAgReDescripcion.Text.Length > maxCaracteresRepro)
                    {
                        errores.Add($"Descripción de reproducción ({txtAgReDescripcion.Text.Length} / {maxCaracteresRepro})");
                    }

                    //Muestra el número de cararcteres ingresados y el límite
                    if (txtAgCaracteristicas.Text.Length > maxCaracteresCarac)
                    {                                                                                                              //Muestra el número de cararcteres ingresados y el límite
                        errores.Add($"Características ({txtAgCaracteristicas.Text.Length} / {maxCaracteresCarac})");
                    }

                    //Valida la cantidad de campos que superan el límite
                    if (errores.Count > 0)
                    {
                        string mensajeError = string.Join("\n-", errores);

                        MessageBox.Show($"Los siguientes campos superan el límite:\n\n- {mensajeError}", "Límites de caracteres", MessageBoxButtons.OK, MessageBoxIcon.Warning); //Muestra los campos en donde se supera el límite de caracteres

                        return; //Retorna el valor
                    }


                    try
                    {
                        //Concatena los valores en una variable donde se envían a la tabla 
                        string consultaI = @"INSERT INTO animales
                     (Nombre, NombreCientifico, Tipo_reproduccion, Reproduccion_carac, Tipo_alimentacion, Comida, Habitat, Caracteristicas, Imagen, Imagen2, id_ecosistema)
                     VALUES 
                     (@Nombre, @NombreCientifico, @Tipo_reproduccion, @Reproduccion_carac, @Tipo_alimentacion, @Comida, @Habitat, @Caracteristicas, @Imagen, @Imagen2, @id_ecosistema)";


                        using (MySqlCommand comando = new MySqlCommand(consultaI, conexion))
                        {

                            //Se asignan los valores de los TextBox
                            comando.Parameters.AddWithValue("@Nombre", txtAgNombre.Text);
                            comando.Parameters.AddWithValue("@NombreCientifico", txtAgCientifico.Text);
                            comando.Parameters.AddWithValue("@Tipo_Reproduccion", Tipo_reproduccion);
                            comando.Parameters.AddWithValue("@Reproduccion_carac", txtAgReDescripcion.Text);
                            comando.Parameters.AddWithValue("@Tipo_alimentacion", Tipo_alimentacion);
                            comando.Parameters.AddWithValue("@Comida", txtAgAlDescripcion.Text);
                            comando.Parameters.AddWithValue("@Habitat", txtAgHaDescripcion.Text);
                            comando.Parameters.AddWithValue("@Caracteristicas", txtAgCaracteristicas.Text);
                            comando.Parameters.AddWithValue("@id_ecosistema", id_ecosistema);
                            comando.Parameters.AddWithValue("@Imagen", imagenByte1 ?? new byte[0]);   //En caso que no se seleccione una imagen


                            // Imagen 2 – Opcional
                            if (imagenByte2 != null && imagenByte2.Length > 0)
                            {
                                comando.Parameters.AddWithValue("@Imagen2", imagenByte2);

                            }
                            else
                            {
                                comando.Parameters.AddWithValue("@Imagen2", DBNull.Value);
                            }


                            //Ejecuta la consulta y devulve el número de filas afectadas 
                            int resultado = comando.ExecuteNonQuery();
                            if (resultado > 0) //1 si todo está bien
                            {
                                MessageBox.Show("Animal registrado");
                                Limpiar();  //Limpia todos los campos 
                            }
                            else
                            {
                                MessageBox.Show("No se pudo registrar el animal"); //Mensaje de error
                            }
                        }
                    }


                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al guardar    Error:{ex}");
                    }
                }

                else
                {
                    MessageBox.Show("Completa los campos obligatorios");
                }
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnAgImagen1_Click(object sender, EventArgs e)
        {
            //carga una imagen en el pictureBoxn 1
            try
            {
                OpenFileDialog selectorImagen1 = new OpenFileDialog();
                selectorImagen1.Title = "Seleccionar imagen";

                if (selectorImagen1.ShowDialog() == DialogResult.OK)
                {
                    pbAgImagen1.Image = Image.FromStream(selectorImagen1.OpenFile());
                    MemoryStream memoria1 = new MemoryStream();
                    pbAgImagen1.Image.Save(memoria1, System.Drawing.Imaging.ImageFormat.Png);

                    imagenByte1 = memoria1.ToArray();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al cargar la imagen 1: \n" + ex.Message, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void txtAgCientifico_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAgReproduccion_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void Limpiar()  //Metodo que limpia todos los campos de la textbox y picturebox
        {
            txtAgNombre.Clear();
            txtAgCientifico.Clear();
            txtAgReDescripcion.Clear();
            txtAgHaDescripcion.Clear();
            txtAgAlDescripcion.Clear();
            txtAgCaracteristicas.Clear();

            //Reinician los comboBox
            cbEcosistema.SelectedIndex = -1;
            cbAlimentacion.SelectedIndex = -1;
            cbReproduccion.SelectedIndex = -1;

            //Al vaciar las imagenes, muestra el icono
            pbAgImagen1.Image = Properties.Resources.modo_paisaje;
            pbAgImagen2.Image = Properties.Resources.modo_paisaje;


        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void cbEcosistema_SelectedIndexChanged(object sender, EventArgs e)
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

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void cbAlimentacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbAlimentacion.Text)
            {
                case "Herbivoro":
                    Tipo_alimentacion = "Herbivoro";
                    break;
                case "Carnivoro":
                    Tipo_alimentacion = "Carnivoro";
                    break;
                case "Omnivoro":
                    Tipo_alimentacion = "Omnivoro";
                    break;
                case "Insectivoro":
                    Tipo_alimentacion = "Insectivoro";
                    break;
            }
        }

        private void cbReproduccion_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbReproduccion.Text)
            {
                case "Viviparo":
                    Tipo_reproduccion = "Viviparo";
                    break;
                case "Oviparo":
                    Tipo_reproduccion = "Oviparo";
                    break;
                case "Ovoviviparo":
                    Tipo_reproduccion = "Ovoviviparo";
                    break;
            }
        }

        private void iconPictureBox1_Click(object sender, EventArgs e)
        {
            Edicion ventanaA = new Edicion(ecosistemaActual);
            ventanaA.StartPosition = this.StartPosition;
            ventanaA.Show();
            this.Close();
        }
    }
}
