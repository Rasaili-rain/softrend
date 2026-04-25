using Raylib_cs;

namespace SoftRend
{
    public static class Renderer
    {
        public static int WindowWidth { get; private set; }
        public static int WindowHeight { get; private set; }
        public static int LogicalWidth { get; private set; }
        public static int LogicalHeight { get; private set; }
        public static bool ShowGrid { get; private set; }

        public static float PixelW { get; private set; }
        public static float PixelH { get; private set; }

        static uint[] pixels = [];
        static byte[] texData = [];

        public static uint[] Buffer => pixels;

        public static void Init(
            int windowWidth,
            int windowHeight,
            int logicalWidth,
            int logicalHeight,
            bool showGrid = false
        )
        {
            WindowWidth = windowWidth;
            WindowHeight = windowHeight;
            LogicalWidth = logicalWidth;
            LogicalHeight = logicalHeight;
            ShowGrid = showGrid;

            PixelW = (float)windowWidth / logicalWidth;
            PixelH = (float)windowHeight / logicalHeight;

            pixels = new uint[LogicalWidth * LogicalHeight];
            texData = new byte[LogicalWidth * LogicalHeight * 4];
        }

        public static Texture2D CreateTexture()
        {
            return Raylib.LoadTextureFromImage(
                Raylib.GenImageColor(LogicalWidth, LogicalHeight, Raylib_cs.Color.Black)
            );
        }

        public static void Render()
        {
            Primitives.Clear(new Color(30, 30, 30));
            Primitives.DrawRect(10, 10, 30, 20, new Color(255, 0, 0));
            Primitives.DrawLine(new Vec2U(20, 40), new Vec2U(140, 90), new Color(0, 255, 0));
        }

        public static void Update(Texture2D texture)
        {
            for (int i = 0; i < pixels.Length; i++)
            {
                uint p = pixels[i];
                int idx = i * 4;

                texData[idx] = (byte)(p >> 16);
                texData[idx + 1] = (byte)(p >> 8);
                texData[idx + 2] = (byte)p;
                texData[idx + 3] = 255;
            }

            Raylib.UpdateTexture(texture, texData);
        }

        public static void DrawGrid()
        {
            var gridColor = new Raylib_cs.Color(60, 60, 60, 180);

            for (int x = 0; x <= LogicalWidth; x++)
            {
                int sx = (int)MathF.Round(x * PixelW);
                Raylib.DrawLine(sx, 0, sx, WindowHeight, gridColor);
            }

            for (int y = 0; y <= LogicalHeight; y++)
            {
                int sy = (int)MathF.Round(y * PixelH);
                Raylib.DrawLine(0, sy, WindowWidth, sy, gridColor);
            }
        }
    }
}
