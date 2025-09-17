using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace GestorDeDatos
{
    public partial class Form1 : Form
    {
        private readonly string[] dominiosPermitidos = { "gmail.com", "hotmail.com", "outlook.com" };
        private DataTable tablaEstudiantes;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (button1 != null) { button1.Click -= button1_Click; button1.Click += button1_Click; }
            if (button2 != null) { button2.Click -= button2_Click; button2.Click += button2_Click; }
            if (button3 != null) { button3.Click -= button3_Click; button3.Click += button3_Click; }
            if (button4 != null) { button4.Click -= button4_Click; button4.Click += button4_Click; }
            if (button5 != null) { button5.Click -= button5_Click; button5.Click += button5_Click; }

            if (textBox1 != null) { textBox1.TextChanged -= textBox1_TextChanged; textBox1.TextChanged += textBox1_TextChanged; }

            if (dataGridView1 != null)
            {
                dataGridView1.SelectionChanged -= dataGridView1_SelectionChanged;
                dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            }

            if (listBox1 != null)
            {
                listBox1.Items.Clear();
                listBox1.Items.Add("Formulario cargado. Eventos enlazados en runtime.");
            }
        }

        // BOTÓN CARGAR CSV
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "estudiantes.csv");

                if (!File.Exists(ruta))
                {
                    using (OpenFileDialog ofd = new OpenFileDialog())
                    {
                        ofd.Filter = "CSV files (.csv)|.csv|All files (.)|.";
                        ofd.Title = "Selecciona estudiantes.csv";
                        if (ofd.ShowDialog() == DialogResult.OK)
                            ruta = ofd.FileName;
                        else return;
                    }
                }

                string[] lines = File.ReadAllLines(ruta);
                var parsed = lines.Where(l => !string.IsNullOrWhiteSpace(l))
                                  .Select(l => l.Split(',').Select(p => p.Trim()).ToArray())
                                  .ToList();

                if (parsed.Count == 0) return;

                var dt = new DataTable();
                foreach (var col in parsed[0]) dt.Columns.Add(col);

                for (int r = 1; r < parsed.Count; r++)
                    dt.Rows.Add(parsed[r]);

                // 🔹 Asegurar columnas extra
                if (!dt.Columns.Contains("Genero"))
                    dt.Columns.Add("Genero");

                if (!dt.Columns.Contains("Actividades"))
                    dt.Columns.Add("Actividades");

                tablaEstudiantes = dt;
                dataGridView1.DataSource = tablaEstudiantes;

                listBox1.Items.Add("Archivo cargado: " + ruta);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar CSV:\n" + ex.Message);
            }
        }

        // BOTÓN GUARDAR CSV
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1 == null || dataGridView1.DataSource == null) return;

                var filas = new List<string[]>();
                var headers = dataGridView1.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText ?? "").ToArray();
                filas.Add(headers);

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;
                    filas.Add(row.Cells.Cast<DataGridViewCell>().Select(c => c.Value?.ToString() ?? "").ToArray());
                }

                string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "estudiantes.csv");
                using (var sw = new StreamWriter(ruta, false, Encoding.UTF8))
                    foreach (var fila in filas) sw.WriteLine(string.Join(",", fila));

                listBox1.Items.Add("Archivo guardado en: " + ruta);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar CSV:\n" + ex.Message);
            }
        }

        // BOTÓN REGISTRAR
        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                if (tablaEstudiantes == null)
                {
                    tablaEstudiantes = new DataTable();
                    tablaEstudiantes.Columns.Add("Nombre");
                    tablaEstudiantes.Columns.Add("Edad");
                    tablaEstudiantes.Columns.Add("Nota1");
                    tablaEstudiantes.Columns.Add("Nota2");
                    tablaEstudiantes.Columns.Add("Nota3");
                    tablaEstudiantes.Columns.Add("Genero");
                    tablaEstudiantes.Columns.Add("Actividades");
                    dataGridView1.DataSource = tablaEstudiantes;
                }

                string nombre = textBox8.Text.Trim();
                string edad = textBox9.Text.Trim();
                string nota1 = textBox10.Text.Trim();
                string nota2 = textBox11.Text.Trim();
                string nota3 = textBox12.Text.Trim();

                if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(edad))
                {
                    MessageBox.Show("Nombre y Edad son obligatorios.");
                    return;
                }

                string genero = radioButton1.Checked ? "Masculino" :
                                radioButton2.Checked ? "Femenino" : "";

                var actividades = new List<string>();
                if (checkBox1.Checked) actividades.Add("Deportes");
                if (checkBox2.Checked) actividades.Add("Musica");
                if (checkBox3.Checked) actividades.Add("Arte");
                string actividadesStr = string.Join(", ", actividades);

                var nuevaFila = tablaEstudiantes.NewRow();
                nuevaFila["Nombre"] = nombre;
                nuevaFila["Edad"] = edad;
                nuevaFila["Nota1"] = nota1;
                nuevaFila["Nota2"] = nota2;
                nuevaFila["Nota3"] = nota3;
                nuevaFila["Genero"] = genero;
                nuevaFila["Actividades"] = actividadesStr;

                tablaEstudiantes.Rows.Add(nuevaFila);

                listBox1.Items.Add("Estudiante registrado: " + nombre);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar estudiante:\n" + ex.Message);
            }
        }

        // BOTÓN GENERAR FICHA
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null) return;

                string nombre = dataGridView1.CurrentRow.Cells["Nombre"].Value?.ToString();
                string edad = dataGridView1.CurrentRow.Cells["Edad"].Value?.ToString();
                string nota1 = dataGridView1.CurrentRow.Cells["Nota1"].Value?.ToString();
                string nota2 = dataGridView1.CurrentRow.Cells["Nota2"].Value?.ToString();
                string nota3 = dataGridView1.CurrentRow.Cells["Nota3"].Value?.ToString();
                string genero = dataGridView1.CurrentRow.Cells["Genero"].Value?.ToString();
                string actividades = dataGridView1.CurrentRow.Cells["Actividades"].Value?.ToString();

                string ficha = $"FICHA DEL ESTUDIANTE\n-------------------\n" +
                               $"Nombre: {nombre}\nEdad: {edad}\n" +
                               $"Notas: {nota1}, {nota2}, {nota3}\n" +
                               $"Genero: {genero}\n" +
                               $"Actividades: {actividades}\n";

                string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"{nombre}_ficha.txt");
                File.WriteAllText(ruta, ficha, Encoding.UTF8);

                listBox1.Items.Add("Ficha generada en: " + ruta);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:\n" + ex.Message);
            }
        }

        // BOTÓN ENVIAR CORREO
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string destinatario = textBox7.Text.Trim();
                if (string.IsNullOrEmpty(destinatario) || !destinatario.Contains("@"))
                {
                    MessageBox.Show("Ingrese un correo válido.");
                    return;
                }

                string dominio = destinatario.Split('@').Last();
                if (!dominiosPermitidos.Contains(dominio))
                {
                    MessageBox.Show("Dominio no permitido. Use Gmail, Hotmail u Outlook.");
                    return;
                }

                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Debe seleccionar un estudiante en la tabla.");
                    return;
                }

                string nombre = dataGridView1.CurrentRow.Cells["Nombre"].Value?.ToString();
                string edad = dataGridView1.CurrentRow.Cells["Edad"].Value?.ToString();
                string nota1 = dataGridView1.CurrentRow.Cells["Nota1"].Value?.ToString();
                string nota2 = dataGridView1.CurrentRow.Cells["Nota2"].Value?.ToString();
                string nota3 = dataGridView1.CurrentRow.Cells["Nota3"].Value?.ToString();
                string genero = dataGridView1.CurrentRow.Cells["Genero"].Value?.ToString();
                string actividades = dataGridView1.CurrentRow.Cells["Actividades"].Value?.ToString();

                string ficha = $"FICHA DEL ESTUDIANTE\n" +
                               $"-------------------\n" +
                               $"Nombre: {nombre}\nEdad: {edad}\n" +
                               $"Notas: {nota1}, {nota2}, {nota3}\n" +
                               $"Género: {genero}\n" +
                               $"Actividades: {actividades}\n";

                string rutaFicha = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"{nombre}_ficha.txt");
                File.WriteAllText(rutaFicha, ficha, Encoding.UTF8);

                string smtpUser = Environment.GetEnvironmentVariable("SMTP_USER");
                string smtpPass = Environment.GetEnvironmentVariable("SMTP_PASS");

                if (string.IsNullOrEmpty(smtpUser) || string.IsNullOrEmpty(smtpPass))
                {
                    MessageBox.Show("Error: No se encontraron las credenciales SMTP en las variables de entorno.");
                    return;
                }

                using (SmtpClient cliente = new SmtpClient("smtp.gmail.com", 587))
                {
                    cliente.Credentials = new NetworkCredential(smtpUser, smtpPass);
                    cliente.EnableSsl = true;

                    using (MailMessage mail = new MailMessage())
                    {
                        mail.From = new MailAddress(smtpUser);
                        mail.To.Add(destinatario);
                        mail.Subject = $"Ficha del estudiante: {nombre}";
                        mail.Body = "Se adjunta la ficha del estudiante.";
                        mail.Attachments.Add(new Attachment(rutaFicha));

                        cliente.Send(mail);
                    }
                }

                listBox1.Items.Add("Correo enviado a " + destinatario);
                MessageBox.Show("Correo enviado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al enviar correo:\n" + ex.Message);
            }
        }

        // BÚSQUEDA Y PROMEDIO
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (tablaEstudiantes == null) return;
            string nombre = textBox1.Text.Trim();
            var row = tablaEstudiantes.AsEnumerable()
                                      .FirstOrDefault(r => r["Nombre"].ToString().Equals(nombre, StringComparison.OrdinalIgnoreCase));
            if (row != null)
            {
                double n1 = double.TryParse(row["Nota1"].ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var v1) ? v1 : 0;
                double n2 = double.TryParse(row["Nota2"].ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var v2) ? v2 : 0;
                double n3 = double.TryParse(row["Nota3"].ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var v3) ? v3 : 0;
                double promedio = (n1 + n2 + n3) / 3;
                label2.Text = $"Promedio: {promedio:F2}";
            }
            else
            {
                label2.Text = "Estudiante no encontrado";
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            // ya no llenamos textBox2–6, todo se ve en el grid
        }
    }
}