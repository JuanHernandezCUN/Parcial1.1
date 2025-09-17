namespace GestorDeDatos
{
    partial class Form1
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            listBox1 = new ListBox();
            label1 = new Label();
            label2 = new Label();
            label9 = new Label();
            textBox1 = new TextBox();
            textBox7 = new TextBox();
            tabControl1 = new TabControl();
            tabRegistro = new TabPage();
            textBox12 = new TextBox();
            textBox11 = new TextBox();
            textBox10 = new TextBox();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            textBox9 = new TextBox();
            label12 = new Label();
            textBox8 = new TextBox();
            label11 = new Label();
            button5 = new Button();
            checkBox3 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox1 = new CheckBox();
            label10 = new Label();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            label3 = new Label();
            tabVisualizacion = new TabPage();
            pictureBox1 = new PictureBox();
            dataGridView1 = new DataGridView();
            tabCorreos = new TabPage();
            tabControl1.SuspendLayout();
            tabRegistro.SuspendLayout();
            tabVisualizacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabCorreos.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(306, 308);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "Cargar CSV";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(171, 308);
            button2.Name = "button2";
            button2.Size = new Size(91, 23);
            button2.TabIndex = 2;
            button2.Text = "Guardar CSV";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(6, 23);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 3;
            button3.Text = "Enviar";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(32, 308);
            button4.Name = "button4";
            button4.Size = new Size(99, 23);
            button4.TabIndex = 4;
            button4.Text = "Generar Ficha";
            button4.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(6, 77);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(167, 94);
            listBox1.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 13);
            label1.Name = "label1";
            label1.Size = new Size(100, 15);
            label1.TabIndex = 6;
            label1.Text = "Buscar Estudiante";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 43);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 7;
            label2.Text = "Promedio:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(112, 27);
            label9.Name = "label9";
            label9.Size = new Size(46, 15);
            label9.TabIndex = 14;
            label9.Text = "Correo:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(112, 13);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 15;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(164, 23);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(100, 23);
            textBox7.TabIndex = 21;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabRegistro);
            tabControl1.Controls.Add(tabVisualizacion);
            tabControl1.Controls.Add(tabCorreos);
            tabControl1.Location = new Point(12, 24);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(722, 470);
            tabControl1.TabIndex = 22;
            // 
            // tabRegistro
            // 
            tabRegistro.Controls.Add(textBox12);
            tabRegistro.Controls.Add(textBox11);
            tabRegistro.Controls.Add(textBox10);
            tabRegistro.Controls.Add(label15);
            tabRegistro.Controls.Add(label14);
            tabRegistro.Controls.Add(label13);
            tabRegistro.Controls.Add(textBox9);
            tabRegistro.Controls.Add(label12);
            tabRegistro.Controls.Add(textBox8);
            tabRegistro.Controls.Add(label11);
            tabRegistro.Controls.Add(button5);
            tabRegistro.Controls.Add(checkBox3);
            tabRegistro.Controls.Add(checkBox2);
            tabRegistro.Controls.Add(checkBox1);
            tabRegistro.Controls.Add(label10);
            tabRegistro.Controls.Add(radioButton2);
            tabRegistro.Controls.Add(radioButton1);
            tabRegistro.Controls.Add(label3);
            tabRegistro.Location = new Point(4, 24);
            tabRegistro.Name = "tabRegistro";
            tabRegistro.Padding = new Padding(3);
            tabRegistro.Size = new Size(714, 442);
            tabRegistro.TabIndex = 0;
            tabRegistro.Text = "Registro";
            tabRegistro.UseVisualStyleBackColor = true;
            // 
            // textBox12
            // 
            textBox12.Location = new Point(441, 112);
            textBox12.Name = "textBox12";
            textBox12.Size = new Size(100, 23);
            textBox12.TabIndex = 20;
            // 
            // textBox11
            // 
            textBox11.Location = new Point(441, 81);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(100, 23);
            textBox11.TabIndex = 19;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(441, 51);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(100, 23);
            textBox10.TabIndex = 18;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(390, 112);
            label15.Name = "label15";
            label15.Size = new Size(45, 15);
            label15.TabIndex = 17;
            label15.Text = "Nota 3:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(390, 87);
            label14.Name = "label14";
            label14.Size = new Size(45, 15);
            label14.TabIndex = 16;
            label14.Text = "Nota 2:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(390, 57);
            label13.Name = "label13";
            label13.Size = new Size(45, 15);
            label13.TabIndex = 15;
            label13.Text = "Nota 1:";
            // 
            // textBox9
            // 
            textBox9.Location = new Point(242, 87);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(100, 23);
            textBox9.TabIndex = 14;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(188, 87);
            label12.Name = "label12";
            label12.Size = new Size(36, 15);
            label12.TabIndex = 13;
            label12.Text = "Edad:";
            // 
            // textBox8
            // 
            textBox8.Location = new Point(242, 54);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(100, 23);
            textBox8.TabIndex = 12;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(182, 62);
            label11.Name = "label11";
            label11.Size = new Size(54, 15);
            label11.TabIndex = 11;
            label11.Text = "Nombre:";
            // 
            // button5
            // 
            button5.Location = new Point(10, 183);
            button5.Name = "button5";
            button5.Size = new Size(75, 23);
            button5.TabIndex = 10;
            button5.Text = "Registrar";
            button5.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(6, 133);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(48, 19);
            checkBox3.TabIndex = 9;
            checkBox3.Text = "Arte";
            checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(6, 108);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(64, 19);
            checkBox2.TabIndex = 8;
            checkBox2.Text = "Musica";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(6, 83);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(73, 19);
            checkBox1.TabIndex = 7;
            checkBox1.Text = "Deportes";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 54);
            label10.Name = "label10";
            label10.Size = new Size(71, 15);
            label10.TabIndex = 6;
            label10.Text = "Actividades:";
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(146, 12);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(78, 19);
            radioButton2.TabIndex = 5;
            radioButton2.TabStop = true;
            radioButton2.Text = "Femenino";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(60, 12);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(80, 19);
            radioButton1.TabIndex = 4;
            radioButton1.TabStop = true;
            radioButton1.Text = "Masculino";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 12);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 3;
            label3.Text = "Genero:";
            // 
            // tabVisualizacion
            // 
            tabVisualizacion.Controls.Add(pictureBox1);
            tabVisualizacion.Controls.Add(textBox1);
            tabVisualizacion.Controls.Add(button1);
            tabVisualizacion.Controls.Add(button4);
            tabVisualizacion.Controls.Add(dataGridView1);
            tabVisualizacion.Controls.Add(button2);
            tabVisualizacion.Controls.Add(label1);
            tabVisualizacion.Controls.Add(label2);
            tabVisualizacion.Location = new Point(4, 24);
            tabVisualizacion.Name = "tabVisualizacion";
            tabVisualizacion.Padding = new Padding(3);
            tabVisualizacion.Size = new Size(714, 442);
            tabVisualizacion.TabIndex = 1;
            tabVisualizacion.Text = "Visualizacion";
            tabVisualizacion.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(281, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(18, 82);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(561, 220);
            dataGridView1.TabIndex = 0;
            // 
            // tabCorreos
            // 
            tabCorreos.Controls.Add(button3);
            tabCorreos.Controls.Add(textBox7);
            tabCorreos.Controls.Add(listBox1);
            tabCorreos.Controls.Add(label9);
            tabCorreos.Location = new Point(4, 24);
            tabCorreos.Name = "tabCorreos";
            tabCorreos.Padding = new Padding(3);
            tabCorreos.Size = new Size(714, 442);
            tabCorreos.TabIndex = 2;
            tabCorreos.Text = "Correos";
            tabCorreos.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 506);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabRegistro.ResumeLayout(false);
            tabRegistro.PerformLayout();
            tabVisualizacion.ResumeLayout(false);
            tabVisualizacion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabCorreos.ResumeLayout(false);
            tabCorreos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private ListBox listBox1;
        private Label label1;
        private Label label2;
        private Label label9;
        private TextBox textBox1;
        private TextBox textBox7;
        private TabControl tabControl1;
        private TabPage tabRegistro;
        private TabPage tabVisualizacion;
        private TabPage tabCorreos;
        private Button button5;
        private CheckBox checkBox3;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private Label label10;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Label label3;
        private PictureBox pictureBox1;
        private TextBox textBox12;
        private TextBox textBox11;
        private TextBox textBox10;
        private Label label15;
        private Label label14;
        private Label label13;
        private TextBox textBox9;
        private Label label12;
        private TextBox textBox8;
        private Label label11;
        private DataGridView dataGridView1;
    }
}
