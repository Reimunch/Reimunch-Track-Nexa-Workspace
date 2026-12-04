namespace Track_Nexa
{
    partial class Form4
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            bindingSource1 = new BindingSource(components);
            Ingresar_reporte_btn = new Button();
            Modificar_reporte_btn = new Button();
            Actualizar_reporte_btn = new Button();
            Eliminar_reporte_btn = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 28);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 0;
            label1.Text = "Reportes";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 177);
            label2.Name = "label2";
            label2.Size = new Size(104, 15);
            label2.TabIndex = 1;
            label2.Text = "Resumen mensual";
            label2.Click += label2_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(34, 206);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(615, 150);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Ingresar_reporte_btn
            // 
            Ingresar_reporte_btn.Location = new Point(80, 377);
            Ingresar_reporte_btn.Name = "Ingresar_reporte_btn";
            Ingresar_reporte_btn.Size = new Size(75, 23);
            Ingresar_reporte_btn.TabIndex = 3;
            Ingresar_reporte_btn.Text = "Ingresar venta";
            Ingresar_reporte_btn.UseVisualStyleBackColor = true;
            Ingresar_reporte_btn.Click += Ingresar_reporte_btn_Click;
            // 
            // Modificar_reporte_btn
            // 
            Modificar_reporte_btn.Location = new Point(216, 377);
            Modificar_reporte_btn.Name = "Modificar_reporte_btn";
            Modificar_reporte_btn.Size = new Size(75, 23);
            Modificar_reporte_btn.TabIndex = 4;
            Modificar_reporte_btn.Text = "Modificar";
            Modificar_reporte_btn.UseVisualStyleBackColor = true;
            Modificar_reporte_btn.Click += Modificar_reporte_btn_Click;
            // 
            // Actualizar_reporte_btn
            // 
            Actualizar_reporte_btn.Location = new Point(355, 377);
            Actualizar_reporte_btn.Name = "Actualizar_reporte_btn";
            Actualizar_reporte_btn.Size = new Size(75, 23);
            Actualizar_reporte_btn.TabIndex = 5;
            Actualizar_reporte_btn.Text = "Actualizar";
            Actualizar_reporte_btn.UseVisualStyleBackColor = true;
            Actualizar_reporte_btn.Click += Actualizar_reporte_btn_Click;
            // 
            // Eliminar_reporte_btn
            // 
            Eliminar_reporte_btn.Location = new Point(492, 377);
            Eliminar_reporte_btn.Name = "Eliminar_reporte_btn";
            Eliminar_reporte_btn.Size = new Size(75, 23);
            Eliminar_reporte_btn.TabIndex = 6;
            Eliminar_reporte_btn.Text = "Eliminar";
            Eliminar_reporte_btn.UseVisualStyleBackColor = true;
            Eliminar_reporte_btn.Click += Eliminar_reporte_btn_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            ClientSize = new Size(800, 450);
            Controls.Add(Eliminar_reporte_btn);
            Controls.Add(Actualizar_reporte_btn);
            Controls.Add(Modificar_reporte_btn);
            Controls.Add(Ingresar_reporte_btn);
            Controls.Add(dataGridView1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form4";
            Text = "Form4";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DataGridView dataGridView1;
        private BindingSource bindingSource1;
        private Button Ingresar_reporte_btn;
        private Button Modificar_reporte_btn;
        private Button Actualizar_reporte_btn;
        private Button Eliminar_reporte_btn;
    }
}