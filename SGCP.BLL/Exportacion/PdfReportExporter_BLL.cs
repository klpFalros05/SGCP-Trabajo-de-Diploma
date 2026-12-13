using System.Data;
using System.Drawing.Printing;
using SGCP.BE;

namespace SGCP.BLL
{
    // Usa la impresora "Microsoft Print to PDF" que viene con Windows
    public class PdfReportExporter_BLL : IReportExporter_BLL
    {
        private ResultadoReporte_BE resultado;
        private Image grafico;
        private int filaActual;

        public bool Export(ResultadoReporte_BE resultado, Image grafico, string ruta)
        {
            this.resultado = resultado;
            this.grafico = grafico;
            filaActual = 0;

            PrintDocument documento = new PrintDocument();
            documento.PrinterSettings.PrinterName = "Microsoft Print to PDF";
            if (!documento.PrinterSettings.IsValid)
                return false;
            documento.PrinterSettings.PrintToFile = true;
            documento.PrinterSettings.PrintFileName = ruta;
            documento.PrintController = new StandardPrintController();
            documento.PrintPage += DibujarPagina;
            documento.Print();
            return true;
        }

        private void DibujarPagina(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font titulo = new Font("Arial", 16, FontStyle.Bold);
            Font normal = new Font("Arial", 9);
            Font negrita = new Font("Arial", 9, FontStyle.Bold);
            int izquierda = e.MarginBounds.Left;
            int ancho = e.MarginBounds.Width;
            int y = e.MarginBounds.Top;

            if (filaActual == 0)
            {
                // El título puede ocupar más de una línea si el reporte tiene filtros
                string textoTitulo = "SGCP - " + resultado.Titulo;
                SizeF tamanio = g.MeasureString(textoTitulo, titulo, ancho);
                g.DrawString(textoTitulo, titulo, Brushes.Black, new RectangleF(izquierda, y, ancho, tamanio.Height));
                y += (int)tamanio.Height + 5;
                g.DrawString("Generado: " + resultado.FechaGeneracion.ToString("dd/MM/yyyy HH:mm"), normal, Brushes.Gray, izquierda, y);
                y += 25;
                if (grafico != null)
                {
                    int altoGrafico = grafico.Height * ancho / grafico.Width;
                    if (altoGrafico > 380) altoGrafico = 380;
                    int anchoGrafico = grafico.Width * altoGrafico / grafico.Height;
                    g.DrawImage(grafico, izquierda, y, anchoGrafico, altoGrafico);
                    y += altoGrafico + 20;
                }
            }

            int columnas = resultado.Tabla.Columns.Count;
            int anchoColumna = ancho / columnas;
            for (int c = 0; c < columnas; c++)
                g.DrawString(resultado.Tabla.Columns[c].ColumnName, negrita, Brushes.Black, izquierda + c * anchoColumna, y);
            y += 20;
            g.DrawLine(Pens.Gray, izquierda, y - 3, izquierda + ancho, y - 3);

            while (filaActual < resultado.Tabla.Rows.Count)
            {
                if (y + 18 > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
                DataRow row = resultado.Tabla.Rows[filaActual];
                for (int c = 0; c < columnas; c++)
                    g.DrawString(FormatearValor(row[c]), normal, Brushes.Black, new RectangleF(izquierda + c * anchoColumna, y, anchoColumna - 4, 18));
                y += 18;
                filaActual++;
            }
            e.HasMorePages = false;
        }

        private string FormatearValor(object valor)
        {
            if (valor is decimal importe)
                return importe.ToString("C2");
            if (valor is DateTime fecha)
                return fecha.ToString("dd/MM/yyyy");
            return valor == null ? "" : valor.ToString();
        }
    }
}
