using System;

namespace ClockworkHeist
{
    public sealed class Heist
    {
        private readonly string[] map = { "#######", "#....E#", "#.#...#", "#..#..#", "#K....#", "#######" };
        private readonly int[] patrol = { 3, 4, 5, 4 };
        public int X { get; private set; } = 1;
        public int Y { get; private set; } = 1;
        public int Turns { get; private set; }
        public bool HasKey { get; private set; }
        public bool Detected { get; private set; }
        public bool Escaped { get; private set; }
        public int GuardX => patrol[Turns % patrol.Length];

        public bool Move(int dx, int dy)
        {
            if (Detected || Escaped || dx < -1 || dx > 1 || dy < -1 || dy > 1 ||
                Math.Abs(dx) + Math.Abs(dy) > 1 || map[Y + dy][X + dx] == '#') return false;

            X += dx;
            Y += dy;
            Turns++;
            Detected = X == GuardX && Math.Abs(Y - 2) <= 1;
            if (Detected) return true;
            HasKey |= map[Y][X] == 'K';
            Escaped = HasKey && map[Y][X] == 'E';
            return true;
        }

        public char Tile(int x, int y) => map[y][x];
    }
}
