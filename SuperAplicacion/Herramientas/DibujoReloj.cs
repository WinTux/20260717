using System;
using System.Collections.Generic;
using System.Text;

namespace SuperAplicacion.Herramientas
{
    public class DibujoReloj : IDrawable
    {
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            DateTime actual = DateTime.Now;
            PointF centro = new PointF(200,300);
            int radio = 100;

            canvas.StrokeColor = Colors.Tomato;
            canvas.StrokeSize = 6;

            canvas.DrawCircle(centro, radio);
            canvas.DrawCircle(centro, 6);

            canvas.StrokeSize = 3;
            var horero = GetManecillaDeHora(actual, radio,centro);
            canvas.DrawLine(centro, horero);
            var minutero = GetManecillaDeMinuto(actual, radio, centro);
            canvas.DrawLine(centro, minutero);
            var segundero = GetManecillaDelSegundo(actual, radio, centro);
            canvas.DrawLine(centro, segundero);
        }

        private PointF GetManecillaDelSegundo(DateTime actual, int radio, PointF centro)
        {
            int segundo = actual.Second;
            var anguloGrad = segundo * 360 / 60;
            var anguloRad = anguloGrad * Math.PI / 180;
            var largoSegundero = radio * 0.8;
            return new PointF(
                (float)(centro.X + largoSegundero * Math.Sin(anguloRad)),
                (float)(centro.Y - largoSegundero * Math.Cos(anguloRad))
            );
        }

        private PointF GetManecillaDeMinuto(DateTime actual, int radio, PointF centro)
        {
            int minuto = actual.Minute;
            var anguloGrad = minuto * 360 / 60;
            var anguloRad = anguloGrad * Math.PI / 180;
            var largoMinutero = radio * 0.7;
            return new PointF(
                (float)(centro.X + largoMinutero * Math.Sin(anguloRad)),
                (float)(centro.Y - largoMinutero * Math.Cos(anguloRad))
            );
        }

        private PointF GetManecillaDeHora(DateTime actual, int radio, PointF centro)
        {
            int hora = actual.Hour;
            if(hora > 12)
            {
                hora -= 12;
            }
            var anguloGrad = hora * 360 / 12;
            var anguloRad = anguloGrad * Math.PI / 180;
            var largoHorero = radio * 0.5;
            return new PointF(
                (float)(centro.X + largoHorero * Math.Sin(anguloRad)),
                (float)(centro.Y - largoHorero * Math.Cos(anguloRad))
            );
        }
    }
}
