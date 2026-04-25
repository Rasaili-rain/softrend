using Raylib_cs;

namespace SoftRend
{
    public static class Renderer
    {
        public const int Width = 800;
        public const int Height = 600;

        static readonly uint[] pixels = new uint[Width * Height];
        static readonly byte[] texData = new byte[Width * Height * 4];

        public static Texture2D CreateTexture()
        {
            return Raylib.LoadTextureFromImage(
                Raylib.GenImageColor(Width, Height, Raylib_cs.Color.Black)
            );
        }

        public static void Render()
        {
            Primitives.Clear(new Color(30, 30, 30));

            Primitives.DrawRect(50, 50, 120, 80, new Color(255, 0, 0));
            Primitives.DrawLine(new Vec2U(100, 200), new Vec2U(600, 400), new Color(0, 255, 0));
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

        // --- internal access for Primitives ---
        public static uint[] Buffer => pixels;
    }
}
