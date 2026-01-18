namespace VBI
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            Catalogo ventana1 = new Catalogo();
            ventana1.StartPosition = this.StartPosition;
            ventana1.Size = this.Size;
            ventana1.Show();
            this.Hide();
        }

        private void btnCreditos_Click(object sender, EventArgs e)
        {
            Fuentes ventanaFuentes = new Fuentes();
            ventanaFuentes.StartPosition = this.StartPosition;
            ventanaFuentes.Size = this.Size;
            ventanaFuentes.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
