namespace VBI
{
    partial class Menu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            label2 = new Label();
            btnInicio = new Button();
            btnCreditos = new Button();
            btnSalir = new Button();
            label1 = new Label();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            pictureBox4 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Croissant One", 80.2000046F, FontStyle.Bold);
            label2.ForeColor = Color.DarkGreen;
            label2.Location = new Point(102, 115);
            label2.Name = "label2";
            label2.Size = new Size(466, 190);
            label2.TabIndex = 1;
            label2.Text = "ViBio";
            label2.Click += label2_Click;
            // 
            // btnInicio
            // 
            btnInicio.BackColor = Color.SeaGreen;
            btnInicio.Font = new Font("Spectral SemiBold", 18F, FontStyle.Bold);
            btnInicio.ForeColor = SystemColors.ButtonHighlight;
            btnInicio.Location = new Point(272, 327);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(226, 75);
            btnInicio.TabIndex = 2;
            btnInicio.Text = "Inicio ";
            btnInicio.UseVisualStyleBackColor = false;
            btnInicio.Click += btnInicio_Click;
            // 
            // btnCreditos
            // 
            btnCreditos.BackColor = Color.SeaGreen;
            btnCreditos.Font = new Font("Spectral SemiBold", 18F, FontStyle.Bold);
            btnCreditos.ForeColor = SystemColors.ButtonHighlight;
            btnCreditos.Location = new Point(272, 437);
            btnCreditos.Name = "btnCreditos";
            btnCreditos.Size = new Size(226, 75);
            btnCreditos.TabIndex = 3;
            btnCreditos.Text = "Fuentes";
            btnCreditos.UseVisualStyleBackColor = false;
            btnCreditos.Click += btnCreditos_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.SeaGreen;
            btnSalir.Font = new Font("Spectral SemiBold", 18F, FontStyle.Bold);
            btnSalir.ForeColor = SystemColors.ButtonHighlight;
            btnSalir.Location = new Point(272, 550);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(226, 75);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir ";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Croissant One", 40F);
            label1.ForeColor = Color.DarkGreen;
            label1.Location = new Point(102, 10);
            label1.Name = "label1";
            label1.Size = new Size(536, 95);
            label1.TabIndex = 5;
            label1.Text = "Bienvenido a ";
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(-4, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(533, 698);
            panel1.TabIndex = 6;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(528, 695);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(pictureBox4);
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(btnSalir);
            panel2.Controls.Add(btnInicio);
            panel2.Controls.Add(btnCreditos);
            panel2.Controls.Add(pictureBox3);
            panel2.Location = new Point(535, -1);
            panel2.Name = "panel2";
            panel2.Size = new Size(749, 695);
            panel2.TabIndex = 7;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(526, 129);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(175, 164);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 8;
            pictureBox4.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(535, 243);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(227, 606);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(-10, 327);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(276, 365);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 7;
            pictureBox3.TabStop = false;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SpringGreen;
            ClientSize = new Size(1283, 691);
            Controls.Add(panel2);
            Controls.Add(panel1);
            ForeColor = Color.DarkOliveGreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Menu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ViBio";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label label2;
        private Button btnInicio;
        private Button btnCreditos;
        private Button btnSalir;
        private Label label1;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Panel panel2;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
    }
}
