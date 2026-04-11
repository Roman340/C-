using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Text;
using System.ComponentModel;

namespace WinFormsApp4
{
    public class RoundedButton: Button
    {
        private int _borderRadiusPercent = 50;

        [Category("Appearance")]
        [Description("Закругление краев в процентах (0-100). 100% — максимальное скругление.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int BorderRadiusPercent
        {
            get => _borderRadiusPercent;
            set
            {
                // Ограничиваем диапазон от 0 до 100
                _borderRadiusPercent = Math.Clamp(value, 0, 100);
                this.Invalidate(); // Заставляем кнопку перерисоваться при изменении
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF rect = new RectangleF(0, 0, this.Width, this.Height);

            // Вычисляем радиус на основе процента. 
            // Максимальный радиус — это половина самой короткой стороны.
            float maxRadius = Math.Min(rect.Width, rect.Height);
            float currentRadius = maxRadius * (_borderRadiusPercent / 100f);

            // Если радиус слишком мал, рисуем обычный прямоугольник
            if (currentRadius < 1) currentRadius = 1;

            using (GraphicsPath path = GetRoundPath(rect, currentRadius))
            {
                this.Region = new Region(path);

                using (SolidBrush brush = new SolidBrush(this.BackColor))
                {
                    e.Graphics.FillPath(brush, path);
                }

                TextRenderer.DrawText(e.Graphics, this.Text, this.Font,
                    Rectangle.Round(rect), this.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private GraphicsPath GetRoundPath(RectangleF Rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            // Смещение на 0.5 пикселя помогает избежать обрезки краев
            float r = radius;
            path.AddArc(Rect.X, Rect.Y, r, r, 180, 90);
            path.AddArc(Rect.Right - r, Rect.Y, r, r, 270, 90);
            path.AddArc(Rect.Right - r, Rect.Bottom - r, r, r, 0, 90);
            path.AddArc(Rect.X, Rect.Bottom - r, r, r, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}

