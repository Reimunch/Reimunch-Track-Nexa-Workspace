namespace Track_Nexa
{
    partial class Form5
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
            label1 = new Label();
            label2 = new Label();
            checkedListBox1 = new CheckedListBox();
            label3 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(54, 14);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 0;
            label1.Text = "Ficha de cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 55);
            label2.Name = "label2";
            label2.Size = new Size(237, 15);
            label2.TabIndex = 1;
            label2.Text = "Seleccione el cliente y tipo de ficha a revisar";
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Items.AddRange(new object[] { "check 1", "check 2", "check 3" });
            checkedListBox1.Location = new Point(37, 88);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(115, 148);
            checkedListBox1.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(52, 255);
            label3.Name = "label3";
            label3.Size = new Size(76, 15);
            label3.TabIndex = 3;
            label3.Text = "Tipo de ficha";
            // 
            // button1
            // 
            button1.Location = new Point(64, 352);
            button1.Name = "button1";
            button1.Size = new Size(147, 23);
            button1.TabIndex = 4;
            button1.Text = "Ficha de cosmetología";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(310, 352);
            button2.Name = "button2";
            button2.Size = new Size(159, 23);
            button2.TabIndex = 5;
            button2.Text = "Ficha de peluquería";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(574, 352);
            button3.Name = "button3";
            button3.Size = new Size(141, 23);
            button3.TabIndex = 6;
            button3.Text = "Ficha de masoterapia";
            button3.UseVisualStyleBackColor = true;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            ClientSize = new Size(800, 450);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(checkedListBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form5";
            Text = "Fichas de cliente";
            Load += Form5_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private CheckedListBox checkedListBox1;
        private Label label3;
        private Button button1;
        private Button button2;
        private Button button3;
    }
}