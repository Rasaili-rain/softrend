namespace SoftRend
{
    public readonly struct Color(byte r, byte g, byte b)
    {
        public readonly byte R = r;
        public readonly byte G = g;
        public readonly byte B = b;

        public uint Packed => (uint)((R << 16) | (G << 8) | B);
    }

    public readonly struct Vec2U(uint x, uint y)
    {
        public readonly uint X = x;
        public readonly uint Y = y;
    }
}
