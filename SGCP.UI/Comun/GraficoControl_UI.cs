using SGCP.BE;

namespace SGCP.UI
{
    // Dibuja un gráfico de barras o de torta con GDI+
    public class GraficoControl_UI : Panel
    {
        private List<string> etiquetas = new List<string>();
        private List<decimal> valores = new List<decimal>();
        private TipoGrafico tipo = TipoGrafico.Barras;
        private bool esMoneda = true;

        private static readonly Color[] colores =
        {
            Color.FromArgb(37, 99, 235), Color.FromArgb(16, 185, 129), Color.FromArgb(245, 158, 11),
            Color.FromArgb(239, 68, 68), Color.FromArgb(139, 92, 246), Color.FromArgb(6, 182, 212),
            Color.FromArgb(236, 72, 153), Color.FromArgb(100, 116, 139)
        };

        public GraficoControl_UI()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
        }

        public void Mostrar(List<string> etiquetas, List<decimal> valores, TipoGrafico tipo, bool esMoneda)
        {
            this.etiquetas = etiquetas;
            this.valores = valores;
            this.tipo = tipo;
            this.esMoneda = esMoneda;
            Invalidate();
        }

        public void Limpiar()
        {
            etiquetas = new List<string>();
            valores = new List<decimal>();
            Invalidate();
        }

        public Bitmap ObtenerImagen()
        {
            Bitmap imagen = new Bitmap(Width, Height);
            DrawToBitmap(imagen, new Rectangle(0, 0, Width, Height));
            return imagen;
        }

        private string Formatear(decimal valor)
        {
            return esMoneda ? valor.ToString("C0") : valor.ToString("N0");
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (valores.Count == 0 || valores.Sum() == 0)
            {
                g.DrawString("Sin datos para mostrar", Font, Brushes.Gray, 10, 10);
                return;
            }
            if (tipo == TipoGrafico.Barras)
                DibujarBarras(g);
            else
                DibujarTorta(g);
        }

        private void DibujarBarras(Graphics g)
        {
            Font letra = new Font("Segoe UI", 8F);
            int izquierda = 80, arriba = 25, abajo = 45, derecha = 15;
            int anchoArea = Width - izquierda - derecha;
            int altoArea = Height - arriba - abajo;
            decimal maximo = valores.Max();
            if (maximo <= 0) maximo = 1;

            for (int i = 0; i <= 4; i++)
            {
                int y = arriba + altoArea - altoArea * i / 4;
                g.DrawLine(Pens.Gainsboro, izquierda, y, izquierda + anchoArea, y);
                g.DrawString(Formatear(maximo * i / 4), letra, Brushes.DimGray, 2, y - 7);
            }
            g.DrawLine(Pens.Gray, izquierda, arriba, izquierda, arriba + altoArea);

            float espacio = (float)anchoArea / valores.Count;
            float anchoBarra = espacio * 0.6f;
            for (int i = 0; i < valores.Count; i++)
            {
                float alto = (float)(valores[i] / maximo) * altoArea;
                float x = izquierda + i * espacio + (espacio - anchoBarra) / 2;
                float y = arriba + altoArea - alto;
                using (SolidBrush pincel = new SolidBrush(colores[i % colores.Length]))
                    g.FillRectangle(pincel, x, y, anchoBarra, alto);

                string valor = Formatear(valores[i]);
                SizeF tamValor = g.MeasureString(valor, letra);
                g.DrawString(valor, letra, Brushes.Black, x + (anchoBarra - tamValor.Width) / 2, y - 15);

                string etiqueta = etiquetas[i].Length > 14 ? etiquetas[i].Substring(0, 14) + "." : etiquetas[i];
                SizeF tamEtiqueta = g.MeasureString(etiqueta, letra);
                g.DrawString(etiqueta, letra, Brushes.Black, x + (anchoBarra - tamEtiqueta.Width) / 2, arriba + altoArea + 6);
            }
        }

        private void DibujarTorta(Graphics g)
        {
            Font letra = new Font("Segoe UI", 8.5F);
            int diametro = Math.Min(Height - 30, Width / 2 - 20);
            Rectangle area = new Rectangle(15, (Height - diametro) / 2, diametro, diametro);
            decimal total = valores.Sum();
            float inicio = -90;

            for (int i = 0; i < valores.Count; i++)
            {
                float barrido = (float)(valores[i] / total * 360);
                using (SolidBrush pincel = new SolidBrush(colores[i % colores.Length]))
                    g.FillPie(pincel, area, inicio, barrido);
                g.DrawPie(Pens.White, area, inicio, barrido);
                inicio += barrido;
            }

            int xLeyenda = area.Right + 20;
            int yLeyenda = Math.Max(10, (Height - valores.Count * 22) / 2);
            for (int i = 0; i < valores.Count; i++)
            {
                using (SolidBrush pincel = new SolidBrush(colores[i % colores.Length]))
                    g.FillRectangle(pincel, xLeyenda, yLeyenda + i * 22, 12, 12);
                decimal porcentaje = valores[i] / total * 100;
                string texto = etiquetas[i] + "  " + porcentaje.ToString("N1") + "%";
                g.DrawString(texto, letra, Brushes.Black, xLeyenda + 18, yLeyenda + i * 22 - 2);
            }
        }
    }
}
