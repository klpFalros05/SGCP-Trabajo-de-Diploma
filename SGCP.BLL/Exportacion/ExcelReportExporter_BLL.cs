using System.Data;
using System.Drawing.Imaging;
using ClosedXML.Excel;
using SGCP.BE;

namespace SGCP.BLL
{
    public class ExcelReportExporter_BLL : IReportExporter_BLL
    {
        public bool Export(ResultadoReporte_BE resultado, Image grafico, string ruta)
        {
            using (XLWorkbook libro = new XLWorkbook())
            using (MemoryStream imagen = new MemoryStream())
            {
                IXLWorksheet hoja = libro.Worksheets.Add("Reporte");
                hoja.Cell(1, 1).Value = resultado.Titulo;
                hoja.Cell(1, 1).Style.Font.Bold = true;
                hoja.Cell(1, 1).Style.Font.FontSize = 14;
                hoja.Cell(2, 1).Value = "Generado: " + resultado.FechaGeneracion.ToString("dd/MM/yyyy HH:mm");

                int fila = 4;
                for (int c = 0; c < resultado.Tabla.Columns.Count; c++)
                {
                    hoja.Cell(fila, c + 1).Value = resultado.Tabla.Columns[c].ColumnName;
                    hoja.Cell(fila, c + 1).Style.Font.Bold = true;
                    hoja.Cell(fila, c + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                }
                foreach (DataRow row in resultado.Tabla.Rows)
                {
                    fila++;
                    for (int c = 0; c < resultado.Tabla.Columns.Count; c++)
                        EscribirCelda(hoja.Cell(fila, c + 1), row[c]);
                }
                hoja.Columns().AdjustToContents();

                if (grafico != null)
                {
                    grafico.Save(imagen, ImageFormat.Png);
                    imagen.Position = 0;
                    hoja.AddPicture(imagen).MoveTo(hoja.Cell(fila + 2, 1));
                }
                libro.SaveAs(ruta);
            }
            return true;
        }

        private void EscribirCelda(IXLCell celda, object valor)
        {
            if (valor is decimal importe)
            {
                celda.Value = (double)importe;
                celda.Style.NumberFormat.Format = "$ #,##0.00";
            }
            else if (valor is int numero)
                celda.Value = (double)numero;
            else if (valor is DateTime fecha)
            {
                celda.Value = fecha;
                celda.Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
            }
            else
                celda.Value = valor == null ? "" : valor.ToString();
        }
    }
}
