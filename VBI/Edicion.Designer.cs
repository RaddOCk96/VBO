namespace VBI
{
    partial class Edicion
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Edicion));
            ptboxRegresar = new FontAwesome.Sharp.IconPictureBox();
            panel1 = new Panel();
            dgvAnimales = new DataGridView();
            lblTituloAnimal = new Label();
            ptboxEdicion = new FontAwesome.Sharp.IconPictureBox();
            ((System.ComponentModel.ISupportInitialize)ptboxRegresar).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAnimales).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptboxEdicion).BeginInit();
            SuspendLayout();
            // 
            // ptboxRegresar
            // 
            ptboxRegresar.BackColor = Color.Transparent;
            ptboxRegresar.Cursor = Cursors.Hand;
            ptboxRegresar.ForeColor = SystemColors.ControlText;
            ptboxRegresar.IconChar = FontAwesome.Sharp.IconChar.ArrowLeft;
            ptboxRegresar.IconColor = SystemColors.ControlText;
            ptboxRegresar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ptboxRegresar.IconSize = 51;
            ptboxRegresar.Location = new Point(26, 26);
            ptboxRegresar.Name = "ptboxRegresar";
            ptboxRegresar.Size = new Size(54, 51);
            ptboxRegresar.TabIndex = 0;
            ptboxRegresar.TabStop = false;
            ptboxRegresar.Click += ptboxRegresar_Click;
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.BackColor = Color.SpringGreen;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(dgvAnimales);
            panel1.Location = new Point(300, 135);
            panel1.Name = "panel1";
            panel1.Size = new Size(744, 505);
            panel1.TabIndex = 1;
            // 
            // dgvAnimales
            // 
            dgvAnimales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAnimales.Location = new Point(-1, -1);
            dgvAnimales.Name = "dgvAnimales";
            dgvAnimales.RowHeadersWidth = 51;
            dgvAnimales.Size = new Size(719, 618);
            dgvAnimales.TabIndex = 0;
            dgvAnimales.CellContentClick += dgvAnimales_CellContentClick;
            // 
            // lblTituloAnimal
            // 
            lblTituloAnimal.AutoSize = true;
            lblTituloAnimal.BackColor = Color.Transparent;
            lblTituloAnimal.Font = new Font("Croissant One", 30F);
            lblTituloAnimal.Location = new Point(367, 26);
            lblTituloAnimal.Name = "lblTituloAnimal";
            lblTituloAnimal.Size = new Size(503, 71);
            lblTituloAnimal.TabIndex = 2;
            lblTituloAnimal.Text = "Lista de Animales";
            lblTituloAnimal.Click += label1_Click;
            // 
            // ptboxEdicion
            // 
            ptboxEdicion.BackColor = Color.Transparent;
            ptboxEdicion.Cursor = Cursors.Hand;
            ptboxEdicion.ForeColor = SystemColors.ControlText;
            ptboxEdicion.IconChar = FontAwesome.Sharp.IconChar.PlusSquare;
            ptboxEdicion.IconColor = SystemColors.ControlText;
            ptboxEdicion.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ptboxEdicion.IconSize = 55;
            ptboxEdicion.Location = new Point(177, 135);
            ptboxEdicion.Name = "ptboxEdicion";
            ptboxEdicion.Size = new Size(59, 55);
            ptboxEdicion.TabIndex = 3;
            ptboxEdicion.TabStop = false;
            ptboxEdicion.Click += ptboxEdicion_Click;
            // 
            // Lista_Animales
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SpringGreen;
            ClientSize = new Size(1283, 691);
            Controls.Add(lblTituloAnimal);
            Controls.Add(panel1);
            Controls.Add(ptboxEdicion);
            Controls.Add(ptboxRegresar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Lista_Animales";
            Text = "Lista_Animales_Terrestres";
            Load += Lista_Animales_Terrestres_Load;
            ((System.ComponentModel.ISupportInitialize)ptboxRegresar).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAnimales).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptboxEdicion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FontAwesome.Sharp.IconPictureBox ptboxRegresar;
        private Panel panel1;
        private Label lblTituloAnimal;
        private FontAwesome.Sharp.IconPictureBox ptboxEdicion;
        private DataGridView dgvAnimales;
        private Label lblGuardado;
    }
}