using System;
using System.Collections.Generic;
using System.Drawing;

namespace snake_game
{
    /// <summary>
    /// Отвечает за отрисовку игрового поля (GDI+).
    /// </summary>
    public class GameRenderer
    {
        private readonly int _cell, _gridW, _gridH;

        /// <summary>
        /// Создаёт рендерер для сетки.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Если cell ≤ 0.</exception>
        public GameRenderer(int cell, int gridW, int gridH)
        {
            if (cell <= 0) throw new ArgumentOutOfRangeException(nameof(cell));
            _cell = cell; _gridW = gridW; _gridH = gridH;
        }

        /// <summary>Рисует фон и сетку.</summary>
        public void DrawBackground(Graphics g)
        {
            using (var bg = new SolidBrush(Color.FromArgb(10, 12, 20)))
                g.FillRectangle(bg, 0, 0, _gridW * _cell, _gridH * _cell);

            using (var pen = new Pen(Color.FromArgb(28, 28, 45)))
            {
                for (int x = 0; x <= _gridW; x++) g.DrawLine(pen, x * _cell, 0, x * _cell, _gridH * _cell);
                for (int y = 0; y <= _gridH; y++) g.DrawLine(pen, 0, y * _cell, _gridW * _cell, y * _cell);
            }
        }

        /// <summary>Рисует стены уровня.</summary>
        public void DrawWalls(Graphics g, GameLevel level)
        {
            foreach (var w in level.Walls)
            {
                var rect = new Rectangle(w.X * _cell, w.Y * _cell, _cell, _cell);
                using (var brush = new SolidBrush(Color.FromArgb(60, 60, 80))) g.FillRectangle(brush, rect);
                using (var pen = new Pen(Color.FromArgb(120, 120, 160), 1)) g.DrawRectangle(pen, rect);
            }
        }

        /// <summary>Рисует порталы с анимацией пульсации.</summary>
        public void DrawPortals(Graphics g, GameLevel level, int pulse)
        {
            foreach (var p in level.Portals)
            {
                int cx = p.X * _cell + _cell / 2, cy = p.Y * _cell + _cell / 2, baseR = _cell / 2 - 2;
                for (int k = 0; k < 3; k++)
                {
                    int r = baseR - k * 3 + (pulse % 3);
                    if (r <= 0) continue;
                    using (var pen = new Pen(Color.FromArgb(200 - k * 60, Color.DeepSkyBlue), 2))
                        g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);
                }
                using (var b = new SolidBrush(Color.FromArgb(180, Color.White)))
                    g.FillEllipse(b, cx - 2, cy - 2, 4, 4);
            }
        }

        /// <summary>Рисует еду и бонусы.</summary>
        public void DrawFoods(Graphics g, IReadOnlyList<Food> foods)
        {
            foreach (var f in foods)
            {
                Color c = f.Type == FoodType.Normal ? Color.Crimson
                        : f.Type == FoodType.Golden ? Color.Gold
                        : f.Type == FoodType.Scissors ? Color.Silver
                        : f.Type == FoodType.Freeze ? Color.Cyan
                        : Color.MediumPurple;

                int x = f.Position.X * _cell, y = f.Position.Y * _cell;
                int pad = f.Type == FoodType.Normal ? 3 : 2;

                using (var glow = new SolidBrush(Color.FromArgb(60, c))) g.FillEllipse(glow, x - 2, y - 2, _cell + 4, _cell + 4);
                using (var b = new SolidBrush(c)) g.FillEllipse(b, x + pad, y + pad, _cell - pad * 2, _cell - pad * 2);
                using (var pen = new Pen(Color.White, 1)) g.DrawEllipse(pen, x + pad, y + pad, _cell - pad * 2, _cell - pad * 2);
            }
        }

        /// <summary>Рисует змейку (голова — первый элемент).</summary>
        public void DrawSnake(Graphics g, IReadOnlyList<Point> snake, bool ghost)
        {
            for (int i = snake.Count - 1; i >= 0; i--)
            {
                Color c = i == 0 ? Color.LimeGreen : ghost ? Color.FromArgb(120, 0, 255, 0) : Color.FromArgb(40, 160, 60);
                var rect = new Rectangle(snake[i].X * _cell + 1, snake[i].Y * _cell + 1, _cell - 2, _cell - 2);
                if (i == 0) using (var glow = new SolidBrush(Color.FromArgb(80, Color.LimeGreen))) g.FillRectangle(glow, rect.X - 3, rect.Y - 3, rect.Width + 6, rect.Height + 6);
                using (var b = new SolidBrush(c)) g.FillRectangle(b, rect);
                using (var pen = new Pen(i == 0 ? Color.White : Color.FromArgb(80, 255, 255, 255), 1)) g.DrawRectangle(pen, rect);
            }
        }

        /// <summary>Рисует полупрозрачный оверлей с текстом (старт/пауза/конец).</summary>
        public void DrawOverlay(Graphics g, int width, int height, string title, string subtitle, Color titleColor)
        {
            using (var b = new SolidBrush(Color.FromArgb(170, 0, 0, 0))) g.FillRectangle(b, 0, 0, width, height);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using (var f = new Font("Arial", 46, FontStyle.Bold)) g.DrawString(title, f, new SolidBrush(titleColor), new RectangleF(0, 0, width, height - 40), sf);
            using (var f = new Font("Arial", 22, FontStyle.Bold)) g.DrawString(subtitle, f, Brushes.White, new RectangleF(0, 60, width, height), sf);
        }
    }
}