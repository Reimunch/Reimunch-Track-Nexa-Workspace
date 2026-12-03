namespace Track_Nexa
{
    partial class correo_label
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
            ingreso_btn = new Button();
            correo_box = new TextBox();
            contra_box = new TextBox();
            Label_correo = new Label();
            Contra_label = new Label();
            Title_label = new Label();
            sub_label1 = new Label();
            sub_label2 = new Label();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // ingreso_btn
            // 
<<<<<<< Updated upstream
            ingreso_btn.Location = new Point(258, 364);
=======
            ingreso_btn.Cursor = Cursors.Hand;
            ingreso_btn.Location = new Point(152, 364);
>>>>>>> Stashed changes
            ingreso_btn.Name = "ingreso_btn";
            ingreso_btn.Size = new Size(200, 34);
            ingreso_btn.TabIndex = 1;
            ingreso_btn.Text = "Ingresar";
            ingreso_btn.UseVisualStyleBackColor = true;
            ingreso_btn.Click += ingreso_btn_Click;
            // 
            // correo_box
            // 
<<<<<<< Updated upstream
            correo_box.CharacterCasing = CharacterCasing.Upper;
=======
            correo_box.Cursor = Cursors.IBeam;
>>>>>>> Stashed changes
            correo_box.Location = new Point(152, 239);
            correo_box.Name = "correo_box";
            correo_box.Size = new Size(306, 23);
            correo_box.TabIndex = 2;
            correo_box.TextChanged += correo_box_TextChanged;
            // 
            // contra_box
            // 
            contra_box.Location = new Point(152, 319);
            contra_box.Name = "contra_box";
            contra_box.Size = new Size(306, 23);
            contra_box.TabIndex = 3;
            contra_box.TextChanged += contra_box_TextChanged;
            // 
            // Label_correo
            // 
            Label_correo.AutoSize = true;
            Label_correo.Location = new Point(161, 210);
            Label_correo.Name = "Label_correo";
            Label_correo.Size = new Size(105, 15);
            Label_correo.TabIndex = 4;
            Label_correo.Text = "Correo electrónico";
            Label_correo.Click += label1_Click;
            // 
            // Contra_label
            // 
            Contra_label.AutoSize = true;
            Contra_label.Location = new Point(161, 301);
            Contra_label.Name = "Contra_label";
            Contra_label.Size = new Size(67, 15);
            Contra_label.TabIndex = 5;
            Contra_label.Text = "Contraseña";
            Contra_label.Click += Contra_label_Click;
            // 
            // Title_label
            // 
            Title_label.AutoSize = true;
            Title_label.BorderStyle = BorderStyle.FixedSingle;
            Title_label.Location = new Point(326, 9);
            Title_label.Name = "Title_label";
            Title_label.Padding = new Padding(10);
            Title_label.Size = new Size(69, 37);
            Title_label.TabIndex = 6;
            Title_label.Text = "Estética";
            Title_label.Click += Title_label_Click;
            // 
            // sub_label1
            // 
            sub_label1.AutoSize = true;
            sub_label1.Location = new Point(314, 70);
            sub_label1.Name = "sub_label1";
            sub_label1.Size = new Size(90, 15);
            sub_label1.TabIndex = 7;
            sub_label1.Text = "Gestión integral";
            sub_label1.Click += sub_label1_Click;
            // 
            // sub_label2
            // 
            sub_label2.AutoSize = true;
            sub_label2.Location = new Point(236, 113);
            sub_label2.Name = "sub_label2";
            sub_label2.Size = new Size(264, 15);
            sub_label2.TabIndex = 8;
            sub_label2.Text = "Plataforma para administrar tu centro de estética";
            sub_label2.Click += sub_label2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(425, 364);
            button1.Name = "button1";
            button1.Size = new Size(168, 34);
            button1.TabIndex = 9;
            button1.Text = "Ir al ingreso de clientes ";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.track;
            pictureBox1.Location = new Point(-825, 49);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.track;
            pictureBox2.Location = new Point(25, -3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(229, 88);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 11;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // correo_label
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(sub_label2);
            Controls.Add(sub_label1);
            Controls.Add(Title_label);
            Controls.Add(Contra_label);
            Controls.Add(Label_correo);
            Controls.Add(contra_box);
            Controls.Add(correo_box);
            Controls.Add(ingreso_btn);
            Name = "correo_label";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button ingreso_btn;
        private TextBox correo_box;
        private TextBox contra_box;
        private Label Label_correo;
        private Label Contra_label;
        private Label Title_label;
        private Label sub_label1;
        private Label sub_label2;
        private Button button1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}
