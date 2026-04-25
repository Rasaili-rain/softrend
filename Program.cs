using Raylib_cs;

namespace SoftRend
{
    class Program
    {
        static void Main()
        {
            int windowWidth = 800;
            int windowHeight = 600;
            int logicalWidth = 160; // pixel columns in the buffer
            int logicalHeight = 100; // pixel rows in the buffer
            bool showGrid = true;

            Raylib.InitWindow(windowWidth, windowHeight, "Soft Renderer");
            Raylib.SetTargetFPS(60);

            Renderer.Init(windowWidth, windowHeight, logicalWidth, logicalHeight, showGrid);

            var texture = Renderer.CreateTexture();
            Renderer.Render();

            while (!Raylib.WindowShouldClose())
            {
                Renderer.Update(texture);

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Raylib_cs.Color.Black);

                var src = new Rectangle(0, 0, Renderer.LogicalWidth, Renderer.LogicalHeight);
                var dest = new Rectangle(0, 0, Renderer.WindowWidth, Renderer.WindowHeight);
                Raylib.DrawTexturePro(
                    texture,
                    src,
                    dest,
                    new System.Numerics.Vector2(0, 0),
                    0f,
                    Raylib_cs.Color.White
                );

                if (Renderer.ShowGrid)
                    Renderer.DrawGrid();

                Raylib.EndDrawing();
            }

            Raylib.CloseWindow();
        }
    }
}
