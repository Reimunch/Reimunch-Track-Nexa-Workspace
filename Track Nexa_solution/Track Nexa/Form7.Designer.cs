namespace Track_Nexa
{
    partial class Form7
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
            Estética_label = new Label();
            Inicio_btn = new Button();
            Clientes_btn = new Button();
            Agenda_btn = new Button();
            Servicios_btn = new Button();
            Reportes_btn = new Button();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // Estética_label
            // 
            Estética_label.AutoSize = true;
            Estética_label.Location = new Point(42, 35);
            Estética_label.Name = "Estética_label";
            Estética_label.Size = new Size(47, 15);
            Estética_label.TabIndex = 0;
            Estética_label.Text = "Estética";
            Estética_label.Click += Estética_label_Click;
            // 
            // Inicio_btn
            // 
            Inicio_btn.Location = new Point(25, 121);
            Inicio_btn.Name = "Inicio_btn";
            Inicio_btn.Size = new Size(96, 28);
            Inicio_btn.TabIndex = 1;
            Inicio_btn.Text = "Inicio";
            Inicio_btn.UseVisualStyleBackColor = true;
            Inicio_btn.Click += Inicio_btn_Click;
            // 
            // Clientes_btn
            // 
            Clientes_btn.Location = new Point(25, 165);
            Clientes_btn.Name = "Clientes_btn";
            Clientes_btn.Size = new Size(96, 27);
            Clientes_btn.TabIndex = 2;
            Clientes_btn.Text = "Clientes";
            Clientes_btn.UseVisualStyleBackColor = true;
            Clientes_btn.Click += Clientes_btn_Click;
            // 
            // Agenda_btn
            // 
            Agenda_btn.Location = new Point(25, 211);
            Agenda_btn.Name = "Agenda_btn";
            Agenda_btn.Size = new Size(96, 27);
            Agenda_btn.TabIndex = 3;
            Agenda_btn.Text = "Agenda";
            Agenda_btn.UseVisualStyleBackColor = true;
            Agenda_btn.Click += Agenda_btn_Click;
            // 
            // Servicios_btn
            // 
            Servicios_btn.Location = new Point(25, 256);
            Servicios_btn.Name = "Servicios_btn";
            Servicios_btn.Size = new Size(96, 30);
            Servicios_btn.TabIndex = 4;
            Servicios_btn.Text = "Servicios";
            Servicios_btn.UseVisualStyleBackColor = true;
            Servicios_btn.Click += Servicios_btn_Click;
            // 
            // Reportes_btn
            // 
            Reportes_btn.Location = new Point(25, 302);
            Reportes_btn.Name = "Reportes_btn";
            Reportes_btn.Size = new Size(96, 27);
            Reportes_btn.TabIndex = 5;
            Reportes_btn.Text = "Reportes";
            Reportes_btn.UseVisualStyleBackColor = true;
            Reportes_btn.Click += Reportes_btn_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.track;
            pictureBox2.Location = new Point(236, 1);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(497, 88);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 12;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // Form7
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox2);
            Controls.Add(Reportes_btn);
            Controls.Add(Servicios_btn);
            Controls.Add(Agenda_btn);
            Controls.Add(Clientes_btn);
            Controls.Add(Inicio_btn);
            Controls.Add(Estética_label);
            Name = "Form7";
            Text = "Form7";
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Estética_label;
        private Button Inicio_btn;
        private Button Clientes_btn;
        private Button Agenda_btn;
        private Button Servicios_btn;
        private Button Reportes_btn;
        private PictureBox pictureBox2;
    }
}