namespace Track_Nexa
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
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
            components = new System.ComponentModel.Container();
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
            Ver_Clientes_btn = new Button();
            dataGridViewClientes = new DataGridView();
            bindingSource1 = new BindingSource(components);
            Eliminar_registro_btn = new Button();
            Modificar_registro_btn = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewClientes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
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
            Label_correo_f2.Location = new Point(23, 136);
            Label_correo_f2.Name = "Label_correo_f2";
            Label_correo_f2.Size = new Size(110, 15);
            Label_correo_f2.TabIndex = 6;
            Label_correo_f2.Text = "Correo electrónico*";
            Label_correo_f2.Click += Label_correo_f2_Click;
            // 
            // correo_box_f2
            // 
            correo_box_f2.Cursor = Cursors.IBeam;
            correo_box_f2.Location = new Point(23, 154);
            correo_box_f2.Name = "correo_box_f2";
            correo_box_f2.PlaceholderText = "CorreoEjemplo@gmail.com";
            correo_box_f2.Size = new Size(306, 23);
            correo_box_f2.TabIndex = 5;
            correo_box_f2.TextChanged += correo_box_f2_TextChanged;
            // 
            // Label_nombre_f2
            // 
            Label_nombre_f2.AutoSize = true;
            Label_nombre_f2.Location = new Point(23, 195);
            Label_nombre_f2.Name = "Label_nombre_f2";
            Label_nombre_f2.Size = new Size(110, 15);
            Label_nombre_f2.TabIndex = 7;
            Label_nombre_f2.Text = "Nombre completo*";
            Label_nombre_f2.Click += Label_nombre_f2_Click;
            // 
            // Label_rut_f2
            // 
            Label_rut_f2.AutoSize = true;
            Label_rut_f2.Location = new Point(23, 252);
            Label_rut_f2.Name = "Label_rut_f2";
            Label_rut_f2.Size = new Size(30, 15);
            Label_rut_f2.TabIndex = 8;
            Label_rut_f2.Text = "Rut*";
            Label_rut_f2.Click += Label_rut_f2_Click;
            // 
            // Label_telefono_f2
            // 
            Label_telefono_f2.AutoSize = true;
            Label_telefono_f2.Location = new Point(23, 307);
            Label_telefono_f2.Name = "Label_telefono_f2";
            Label_telefono_f2.Size = new Size(58, 15);
            Label_telefono_f2.TabIndex = 9;
            Label_telefono_f2.Text = "Teléfono*";
            Label_telefono_f2.Click += Label_telefono_f2_Click;
            // 
            // box_nombre_f2
            // 
            box_nombre_f2.Cursor = Cursors.IBeam;
            box_nombre_f2.Location = new Point(23, 213);
            box_nombre_f2.Name = "box_nombre_f2";
            box_nombre_f2.PlaceholderText = "Nombres Apellidos";
            box_nombre_f2.Size = new Size(308, 23);
            box_nombre_f2.TabIndex = 10;
            box_nombre_f2.TextChanged += box_nombre_f2_TextChanged;
            // 
            // box_rut_f2
            // 
            box_rut_f2.Cursor = Cursors.IBeam;
            box_rut_f2.Location = new Point(23, 270);
            box_rut_f2.Name = "box_rut_f2";
            box_rut_f2.PlaceholderText = "12.345.678-9";
            box_rut_f2.Size = new Size(308, 23);
            box_rut_f2.TabIndex = 11;
            box_rut_f2.TextChanged += box_rut_f2_TextChanged;
            // 
            // box_telefono_f2
            // 
            box_telefono_f2.Cursor = Cursors.IBeam;
            box_telefono_f2.Location = new Point(21, 325);
            box_telefono_f2.Name = "box_telefono_f2";
            box_telefono_f2.PlaceholderText = "+56998765432";
            box_telefono_f2.Size = new Size(308, 23);
            box_telefono_f2.TabIndex = 12;
            box_telefono_f2.TextChanged += box_telefono_f2_TextChanged;
            // 
            // guardar_cliente_btn_f2
            // 
            guardar_cliente_btn_f2.Cursor = Cursors.Hand;
            guardar_cliente_btn_f2.Location = new Point(37, 386);
            guardar_cliente_btn_f2.Name = "guardar_cliente_btn_f2";
            guardar_cliente_btn_f2.Size = new Size(126, 40);
            guardar_cliente_btn_f2.TabIndex = 13;
            guardar_cliente_btn_f2.Text = "Guardar cliente";
            guardar_cliente_btn_f2.UseVisualStyleBackColor = true;
            guardar_cliente_btn_f2.Click += guardar_cliente_btn_f2_Click;
            // 
            // cancelar_cliente_btn_f2
            // 
            cancelar_cliente_btn_f2.Cursor = Cursors.Hand;
            cancelar_cliente_btn_f2.Location = new Point(204, 386);
            cancelar_cliente_btn_f2.Name = "cancelar_cliente_btn_f2";
            cancelar_cliente_btn_f2.Size = new Size(126, 40);
            cancelar_cliente_btn_f2.TabIndex = 14;
            cancelar_cliente_btn_f2.Text = "Cancelar";
            cancelar_cliente_btn_f2.UseVisualStyleBackColor = true;
            cancelar_cliente_btn_f2.Click += cancelar_cliente_btn_f2_Click;
            // 
            // Ver_Clientes_btn
            // 
            Ver_Clientes_btn.Location = new Point(392, 352);
            Ver_Clientes_btn.Name = "Ver_Clientes_btn";
            Ver_Clientes_btn.Size = new Size(100, 74);
            Ver_Clientes_btn.TabIndex = 15;
            Ver_Clientes_btn.Text = "Ver clientes";
            Ver_Clientes_btn.UseVisualStyleBackColor = true;
            Ver_Clientes_btn.Click += Ver_Clientes_btn_Click;
            // 
            // dataGridViewClientes
            // 
            dataGridViewClientes.AllowUserToAddRows = false;
            dataGridViewClientes.AllowUserToDeleteRows = false;
            dataGridViewClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewClientes.Location = new Point(361, 110);
            dataGridViewClientes.Name = "dataGridViewClientes";
            dataGridViewClientes.ReadOnly = true;
            dataGridViewClientes.RowHeadersVisible = false;
            dataGridViewClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewClientes.Size = new Size(412, 236);
            dataGridViewClientes.TabIndex = 16;
            dataGridViewClientes.SelectionChanged += dataGridViewClientes_SelectionChanged;
            // 
            // Eliminar_registro_btn
            // 
            Eliminar_registro_btn.Location = new Point(659, 352);
            Eliminar_registro_btn.Name = "Eliminar_registro_btn";
            Eliminar_registro_btn.Size = new Size(100, 74);
            Eliminar_registro_btn.TabIndex = 17;
            Eliminar_registro_btn.Text = "Eliminar registro";
            Eliminar_registro_btn.UseVisualStyleBackColor = true;
            Eliminar_registro_btn.Click += Eliminar_registro_btn_Click;
            // 
            // Modificar_registro_btn
            // 
            Modificar_registro_btn.Location = new Point(527, 352);
            Modificar_registro_btn.Name = "Modificar_registro_btn";
            Modificar_registro_btn.Size = new Size(100, 74);
            Modificar_registro_btn.TabIndex = 18;
            Modificar_registro_btn.Text = "Modificar registro";
            Modificar_registro_btn.UseVisualStyleBackColor = true;
            Modificar_registro_btn.Click += Modificar_registro_btn_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            ClientSize = new Size(800, 450);
            Controls.Add(Modificar_registro_btn);
            Controls.Add(Eliminar_registro_btn);
            Controls.Add(dataGridViewClientes);
            Controls.Add(Ver_Clientes_btn);
            Controls.Add(cancelar_cliente_btn_f2);
            Controls.Add(guardar_cliente_btn_f2);
            Controls.Add(box_telefono_f2);
            Controls.Add(box_rut_f2);
            Controls.Add(box_nombre_f2);
            Controls.Add(Label_telefono_f2);
            Controls.Add(Label_rut_f2);
            Controls.Add(Label_nombre_f2);
            Controls.Add(correo_box_f2);
            Controls.Add(Label_correo_f2);
            Controls.Add(sub_label_f2);
            Controls.Add(Reg_cliente_label_f2);
            Name = "Form2";
            Text = "Registrar cliente";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewClientes).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Ver_Clientes_btn;
        private DataGridView dataGridViewClientes;
        private BindingSource bindingSource1;
        private Button Eliminar_registro_btn;
        private Button Modificar_registro_btn;
    }
}