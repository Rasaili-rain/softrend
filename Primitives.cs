namespace SoftRend
{
    public static class Primitives
    {
        static int W => Renderer.LogicalWidth;
        static int H => Renderer.LogicalHeight;

        static uint[] Pixels => Renderer.Buffer;

        static void SetPixel(int x, int y, Color color)
        {
            if ((uint)x < W && (uint)y < H)
                Pixels[y * W + x] = color.Packed;
        }

        public static void Clear(Color color)
        {
            Array.Fill(Pixels, color.Packed);
        }

        public static void DrawRect(int x, int y, int w, int h, Color color)
        {
            for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
                SetPixel(x + i, y + j, color);
        }

        public static void DrawLine(Vec2U start, Vec2U end, Color color)
        { // Digital Diffrential Analyzer Algorithm
            bool DDA = true;
            if (DDA)
            {
                int x0 = (int)start.X,
                    y0 = (int)start.Y;
                int x1 = (int)end.X,
                    y1 = (int)end.Y;
                int dx = x1 - x0,
                    dy = y1 - y0;
                int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));
                float xInc = dx / (float)steps;
                float yInc = dy / (float)steps;
                float x = x0,
                    y = y0;
                for (int i = 0; i <= steps; i++, x += xInc, y += yInc)
                    SetPixel((int)MathF.Round(x), (int)MathF.Round(y), color);
            }
            // direct Method
            else
            {
                int x0 = (int)start.X,
                    y0 = (int)start.Y;
                int x1 = (int)end.X,
                    y1 = (int)end.Y;
                int dx = x1 - x0,
                    dy = y1 - y0;
                float slope = dy / (float)dx;
                float x = x0,
                    y = y0;
                if (Math.Abs(dx) > Math.Abs(dy))
                {
                    for (; x <= x1; x++)
                    {
                        SetPixel((int)MathF.Round(x), (int)MathF.Round(y), color);
                        y = slope * (x - x1) + y1;
                    }
                }
                else
                {
                    for (; y <= y1; y++)
                    {
                        SetPixel((int)MathF.Round(x), (int)MathF.Round(y), color);
                        x = (y - y1) / slope + x1;
                    }
                }
            }
        }
    }
}
