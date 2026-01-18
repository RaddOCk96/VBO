namespace VBI
{
    partial class Catalogo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Catalogo));
            label1 = new Label();
            btnTerrestres = new Button();
            btnAcuaticos = new Button();
            btnAereos = new Button();
            btnRegresar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Croissant One", 40.1999969F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkGreen;
            label1.Location = new Point(405, 62);
            label1.Name = "label1";
            label1.Size = new Size(490, 95);
            label1.TabIndex = 0;
            label1.Text = "Ecosistemas ";
            // 
            // btnTerrestres
            // 
            btnTerrestres.BackgroundImage = Properties.Resources.Terrestre;
            btnTerrestres.BackgroundImageLayout = ImageLayout.Stretch;
            btnTerrestres.Font = new Font("Spectral", 23.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTerrestres.ForeColor = SystemColors.Info;
            btnTerrestres.Location = new Point(169, 208);
            btnTerrestres.Name = "btnTerrestres";
            btnTerrestres.Size = new Size(387, 205);
            btnTerrestres.TabIndex = 1;
            btnTerrestres.Text = "Terrestres ";
            btnTerrestres.UseVisualStyleBackColor = true;
            btnTerrestres.Click += btnTerrestres_Click;
            // 
            // btnAcuaticos
            // 
            btnAcuaticos.BackgroundImage = Properties.Resources.Acuatico_;
            btnAcuaticos.BackgroundImageLayout = ImageLayout.Stretch;
            btnAcuaticos.Font = new Font("Spectral SemiBold", 23.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAcuaticos.ForeColor = SystemColors.Info;
            btnAcuaticos.Location = new Point(695, 208);
            btnAcuaticos.Name = "btnAcuaticos";
            btnAcuaticos.Size = new Size(387, 205);
            btnAcuaticos.TabIndex = 2;
            btnAcuaticos.Text = "Acuáticos ";
            btnAcuaticos.UseVisualStyleBackColor = true;
            btnAcuaticos.Click += btnAcuaticos_Click;
            // 
            // btnAereos
            // 
            btnAereos.BackgroundImage = Properties.Resources.Aereos;
            btnAereos.BackgroundImageLayout = ImageLayout.Stretch;
            btnAereos.Font = new Font("Spectral SemiBold", 23.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAereos.ForeColor = SystemColors.Info;
            btnAereos.Location = new Point(446, 449);
            btnAereos.Name = "btnAereos";
            btnAereos.Size = new Size(387, 205);
            btnAereos.TabIndex = 3;
            btnAereos.Text = "Aéreos ";
            btnAereos.UseVisualStyleBackColor = true;
            btnAereos.Click += btnAereos_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.BackColor = Color.Green;
            btnRegresar.Font = new Font("Spectral", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegresar.ForeColor = SystemColors.ControlText;
            btnRegresar.Location = new Point(33, 604);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(141, 50);
            btnRegresar.TabIndex = 4;
            btnRegresar.Text = "Regresar ";
            btnRegresar.UseVisualStyleBackColor = false;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // Catalogo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SpringGreen;
            BackgroundImage = Properties.Resources.make_the_sky_clearer;
            ClientSize = new Size(1283, 691);
            Controls.Add(btnRegresar);
            Controls.Add(btnAereos);
            Controls.Add(btnAcuaticos);
            Controls.Add(btnTerrestres);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Catalogo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Catalogo";
            Load += catalogo_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnTerrestres;
        private Button btnAcuaticos;
        private Button btnAereos;
        private Button btnRegresar;
    }
}