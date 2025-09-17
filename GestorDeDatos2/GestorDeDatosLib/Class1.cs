using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace GestorDeDatosLib
{
    public static class CsvHelper
    {
        public static DataTable CargarCsv(string ruta)
        {
            var dt = new DataTable();
            string[] lineas = File.ReadAllLines(ruta, Encoding.UTF8);

            if (lineas.Length == 0) return dt;

            // Encabezados
            string[] headers = lineas[0].Split(',');
            foreach (var h in headers)
                dt.Columns.Add(h);

            // Filas
            for (int i = 1; i < lineas.Length; i++)
            {
                string[] valores = lineas[i].Split(',');
                dt.Rows.Add(valores);
            }

            return dt;
        }

        public static void GuardarCsv(DataTable dt, string ruta)
        {
            using (var sw = new StreamWriter(ruta, false, Encoding.UTF8))
            {
                // Encabezados
                string header = string.Join(",", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
                sw.WriteLine(header);

                // Filas
                foreach (DataRow row in dt.Rows)
                {
                    string linea = string.Join(",", row.ItemArray.Select(v => v.ToString()));
                    sw.WriteLine(linea);
                }
            }
        }
    }
}
