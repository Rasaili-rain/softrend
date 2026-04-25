using Raylib_cs;

// raylib is only used for opening up the window and
// loading texture from the window
// might use something minimal like sdl in the future

namespace SoftRend
{
    class Program
    {
        static void Main()
        {
            Raylib.InitWindow(Renderer.Width, Renderer.Height, "Soft Renderer");
            Raylib.SetTargetFPS(60);

            var texture = Renderer.CreateTexture();

            Renderer.Render();

            while (!Raylib.WindowShouldClose())
            {
                Renderer.Update(texture);

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Raylib_cs.Color.Black);
                Raylib.DrawTexture(texture, 0, 0, Raylib_cs.Color.White);
                Raylib.EndDrawing();
            }

            Raylib.CloseWindow();
        }
    }
}
