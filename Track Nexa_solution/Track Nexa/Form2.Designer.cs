namespace Track_Nexa
{
    partial class Form2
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
            Reg_cliente_label_f2 = new Label();
            sub_label_f2 = new Label();
            Label_correo_f2 = new Label();
            correo_box_f2 = new TextBox();
            Label_nombre_f2 = new Label();
            Label_rut_f2 = new Label();
            Label_telefono_f2 = new Label();
            box_nombre_f2 = new TextBox();
            box_rut_f2 = new TextBox();
            box_telefono_f2 = new TextBox();
            guardar_cliente_btn_f2 = new Button();
            cancelar_cliente_btn_f2 = new Button();
            SuspendLayout();
            // 
            // Reg_cliente_label_f2
            // 
            Reg_cliente_label_f2.AutoSize = true;
            Reg_cliente_label_f2.Location = new Point(327, 24);
            Reg_cliente_label_f2.Name = "Reg_cliente_label_f2";
            Reg_cliente_label_f2.Size = new Size(127, 15);
            Reg_cliente_label_f2.TabIndex = 0;
            Reg_cliente_label_f2.Text = "Registrar nuevo cliente";
            Reg_cliente_label_f2.Click += Reg_cliente_label_f2_Click;
            // 
            // sub_label_f2
            // 
            sub_label_f2.AutoSize = true;
            sub_label_f2.Location = new Point(217, 59);
            sub_label_f2.Name = "sub_label_f2";
            sub_label_f2.Size = new Size(364, 15);
            sub_label_f2.TabIndex = 1;
            sub_label_f2.Text = "Completa la información para crear un nuevo registro en el sistema.";
            sub_label_f2.Click += sub_label_f2_Click;
            // 
            // Label_correo_f2
            // 
            Label_correo_f2.AutoSize = true;
            Label_correo_f2.Location = new Point(146, 148);
            Label_correo_f2.Name = "Label_correo_f2";
            Label_correo_f2.Size = new Size(110, 15);
            Label_correo_f2.TabIndex = 6;
            Label_correo_f2.Text = "Correo electrónico*";
            Label_correo_f2.Click += Label_correo_f2_Click;
            // 
            // correo_box_f2
            // 
            correo_box_f2.CharacterCasing = CharacterCasing.Upper;
            correo_box_f2.Cursor = Cursors.IBeam;
            correo_box_f2.Location = new Point(146, 166);
            correo_box_f2.Name = "correo_box_f2";
            correo_box_f2.PlaceholderText = "CorreoEjemplo@gmail.com";
            correo_box_f2.Size = new Size(306, 23);
            correo_box_f2.TabIndex = 5;
            correo_box_f2.TextChanged += correo_box_f2_TextChanged;
            // 
            // Label_nombre_f2
            // 
            Label_nombre_f2.AutoSize = true;
            Label_nombre_f2.Location = new Point(146, 207);
            Label_nombre_f2.Name = "Label_nombre_f2";
            Label_nombre_f2.Size = new Size(110, 15);
            Label_nombre_f2.TabIndex = 7;
            Label_nombre_f2.Text = "Nombre completo*";
            Label_nombre_f2.Click += Label_nombre_f2_Click;
            // 
            // Label_rut_f2
            // 
            Label_rut_f2.AutoSize = true;
            Label_rut_f2.Location = new Point(146, 264);
            Label_rut_f2.Name = "Label_rut_f2";
            Label_rut_f2.Size = new Size(30, 15);
            Label_rut_f2.TabIndex = 8;
            Label_rut_f2.Text = "Rut*";
            Label_rut_f2.Click += Label_rut_f2_Click;
            // 
            // Label_telefono_f2
            // 
            Label_telefono_f2.AutoSize = true;
            Label_telefono_f2.Location = new Point(146, 319);
            Label_telefono_f2.Name = "Label_telefono_f2";
            Label_telefono_f2.Size = new Size(58, 15);
            Label_telefono_f2.TabIndex = 9;
            Label_telefono_f2.Text = "Teléfono*";
            Label_telefono_f2.Click += Label_telefono_f2_Click;
            // 
            // box_nombre_f2
            // 
            box_nombre_f2.Cursor = Cursors.IBeam;
            box_nombre_f2.Location = new Point(146, 225);
            box_nombre_f2.Name = "box_nombre_f2";
            box_nombre_f2.PlaceholderText = "Nombres Apellidos";
            box_nombre_f2.Size = new Size(308, 23);
            box_nombre_f2.TabIndex = 10;
            box_nombre_f2.TextChanged += box_nombre_f2_TextChanged;
            // 
            // box_rut_f2
            // 
            box_rut_f2.Cursor = Cursors.IBeam;
            box_rut_f2.Location = new Point(146, 282);
            box_rut_f2.Name = "box_rut_f2";
            box_rut_f2.PlaceholderText = "12.345.678-9";
            box_rut_f2.Size = new Size(308, 23);
            box_rut_f2.TabIndex = 11;
            box_rut_f2.TextChanged += box_rut_f2_TextChanged;
            // 
            // box_telefono_f2
            // 
            box_telefono_f2.Cursor = Cursors.IBeam;
            box_telefono_f2.Location = new Point(144, 337);
            box_telefono_f2.Name = "box_telefono_f2";
            box_telefono_f2.PlaceholderText = "+56998765432";
            box_telefono_f2.Size = new Size(308, 23);
            box_telefono_f2.TabIndex = 12;
            box_telefono_f2.TextChanged += box_telefono_f2_TextChanged;
            // 
            // guardar_cliente_btn_f2
            // 
            guardar_cliente_btn_f2.Cursor = Cursors.Hand;
            guardar_cliente_btn_f2.Location = new Point(144, 387);
            guardar_cliente_btn_f2.Name = "guardar_cliente_btn_f2";
            guardar_cliente_btn_f2.Size = new Size(126, 40);
            guardar_cliente_btn_f2.TabIndex = 13;
            guardar_cliente_btn_f2.Text = "Guardar cliente";
            guardar_cliente_btn_f2.UseVisualStyleBackColor = true;
            // 
            // cancelar_cliente_btn_f2
            // 
            cancelar_cliente_btn_f2.Cursor = Cursors.Hand;
            cancelar_cliente_btn_f2.Location = new Point(311, 387);
            cancelar_cliente_btn_f2.Name = "cancelar_cliente_btn_f2";
            cancelar_cliente_btn_f2.Size = new Size(126, 40);
            cancelar_cliente_btn_f2.TabIndex = 14;
            cancelar_cliente_btn_f2.Text = "Cancelar";
            cancelar_cliente_btn_f2.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            ClientSize = new Size(800, 450);
            Controls.Add(cancelar_cliente_btn_f2);
            Controls.Add(guardar_cliente_btn_f2);
            Controls.Add(box_telefono_f2);
            Controls.Add(box_rut_f2);
            Controls.Add(box_nombre_f2);
            Controls.Add(Label_telefono_f2);
            Controls.Add(Label_rut_f2);
            Controls.Add(Label_nombre_f2);
            Controls.Add(Label_correo_f2);
            Controls.Add(correo_box_f2);
            Controls.Add(sub_label_f2);
            Controls.Add(Reg_cliente_label_f2);
            Name = "Form2";
            Text = "Registrar cliente";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Reg_cliente_label_f2;
        private Label sub_label_f2;
        private Label Label_correo_f2;
        private TextBox correo_box_f2;
        private Label Label_nombre_f2;
        private Label Label_rut_f2;
        private Label Label_telefono_f2;
        private TextBox box_nombre_f2;
        private TextBox box_rut_f2;
        private TextBox box_telefono_f2;
        private Button guardar_cliente_btn_f2;
        private Button cancelar_cliente_btn_f2;
    }
}