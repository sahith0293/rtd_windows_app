using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PublicConfigTool
{
    public class RoundedButton : Button
    {
        private int _borderRadius = 8;
        private Color _normalColor = Color.FromArgb(76, 175, 80);   // #4CAF50
        private Color _hoverColor = Color.FromArgb(56, 142, 60);    // Darker on hover
        private Color _clickColor = Color.FromArgb(38, 109, 48);     // Even darker on click
        private Color _disabledColor = Color.FromArgb(180, 180, 180); // Light gray for disabled

        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = value; Invalidate(); }
        }

        public RoundedButton()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.BackColor = _normalColor;
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.Size = new Size(100, 36);
            this.TextAlign = ContentAlignment.MiddleCenter;
            this.Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            if (Enabled)
                BackColor = _hoverColor;
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (Enabled)
                BackColor = _normalColor;
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            if (Enabled)
                BackColor = _clickColor;
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            if (Enabled)
                BackColor = _hoverColor;
            base.OnMouseUp(mevent);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            if (!Enabled)
            {
                BackColor = _disabledColor;
                ForeColor = Color.White;
            }
            else
            {
                BackColor = _normalColor;
                ForeColor = Color.White;
            }
            base.OnEnabledChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (var path = new GraphicsPath())
            {
                var rect = new Rectangle(0, 0, Width - 1, Height - 1);
                path.AddArc(rect.X, rect.Y, _borderRadius, _borderRadius, 180, 90);
                path.AddArc(rect.X + rect.Width - _borderRadius, rect.Y, _borderRadius, _borderRadius, 270, 90);
                path.AddArc(rect.X + rect.Width - _borderRadius, rect.Y + rect.Height - _borderRadius, _borderRadius, _borderRadius, 0, 90);
                path.AddArc(rect.X, rect.Y + rect.Height - _borderRadius, _borderRadius, _borderRadius, 90, 90);
                path.CloseFigure();

                // Fill background based on enabled state
                Color fillColor = Enabled ? BackColor : _disabledColor;
                using (var brush = new SolidBrush(fillColor))
                {
                    e.Graphics.FillPath(brush, path);
                }

                // Draw border (optional)
                using (var pen = new Pen(Color.FromArgb(100, 0, 0, 0), 1))
                {
                    e.Graphics.DrawPath(pen, path);
                }

                // Draw text
                using (var textBrush = new SolidBrush(ForeColor))
                {
                    var textSize = e.Graphics.MeasureString(Text, Font);
                    float x = (Width - textSize.Width) / 2;
                    float y = (Height - textSize.Height) / 2;
                    e.Graphics.DrawString(Text, Font, textBrush, x, y);
                }
            }
        }
    }

}

