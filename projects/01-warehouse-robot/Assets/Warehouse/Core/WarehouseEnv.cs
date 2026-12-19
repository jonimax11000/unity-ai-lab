using System;
using System.Collections.Generic;

namespace Warehouse
{
    public enum Move { Up, Right, Down, Left }

    public readonly struct StepResult
    {
        public readonly int State;
        public readonly float Reward;
        /// <summary>El episodio acabó de verdad (entrega o trampa): no hay futuro.</summary>
        public readonly bool Terminated;
        /// <summary>Se cortó por límite de pasos: el mundo habría seguido.</summary>
        public readonly bool Truncated;
        public bool Done => Terminated || Truncated;

        public StepResult(int state, float reward, bool terminated, bool truncated)
        {
            State = state;
            Reward = reward;
            Terminated = terminated;
            Truncated = truncated;
        }
    }

    /// <summary>
    /// Las reglas del juego, sin nada de Unity. El origen (0,0) es la esquina superior izquierda.
    /// Casillas: '.' suelo, '#' estantería, 'X' trampa, 'P' paquete, 'D' entrega, 'R' salida, '~' mojado.
    /// </summary>
    public sealed class WarehouseEnv
    {
        public const int ActionCount = 4;
        public const float StepReward = -0.1f;
        public const float BumpReward = -0.5f;
        public const float TrapReward = -10f;
        public const float PickupReward = 5f;
        public const float DeliverReward = 10f;
        public const double SlipChance = 0.2;

        static readonly int[] Dx = { 0, 1, 0, -1 };
        static readonly int[] Dy = { -1, 0, 1, 0 };

        readonly string[] rows;
        readonly Random rng;
        readonly int startX, startY;

        public int Width => rows[0].Length;
        public int Height => rows.Length;
        public int MaxSteps => Width * Height * 4;
        public int StateCount => Width * Height * 2;

        public int X { get; private set; }
        public int Y { get; private set; }
        public bool Carrying { get; private set; }
        public int Steps { get; private set; }
        public bool Delivered { get; private set; }
        public bool Done { get; private set; }
        public int State => StateOf(X, Y, Carrying);

        public WarehouseEnv(string[] rows, int seed = 0)
        {
            this.rows = rows;
            rng = new Random(seed);
            for (int y = 0; y < rows.Length; y++)
            {
                int x = rows[y].IndexOf('R');
                if (x >= 0) { startX = x; startY = y; }
            }
            Reset();
        }

        public int StateOf(int x, int y, bool carrying) => (y * Width + x) * 2 + (carrying ? 1 : 0);

        public char Tile(int x, int y) =>
            x < 0 || y < 0 || x >= Width || y >= Height ? '#' : rows[y][x];

        public int Reset()
        {
            X = startX;
            Y = startY;
            Steps = 0;
            Carrying = Delivered = Done = false;
            return State;
        }

        public StepResult Step(int action)
        {
            if (Done) throw new InvalidOperationException("El episodio ha terminado: llama a Reset().");
            if (action < 0 || action >= ActionCount) throw new ArgumentOutOfRangeException(nameof(action));

            // En suelo mojado, a veces el robot se va hacia un lado.
            if (Tile(X, Y) == '~' && rng.NextDouble() < SlipChance)
                action = (action + (rng.Next(2) == 0 ? 1 : 3)) % ActionCount;

            Steps++;
            float reward = StepReward;
            bool terminated = false;
            int nx = X + Dx[action], ny = Y + Dy[action];
            char tile = Tile(nx, ny);

            if (tile == '#') reward = BumpReward;
            else
            {
                X = nx;
                Y = ny;
                if (tile == 'X') { reward = TrapReward; terminated = true; }
                else if (tile == 'P' && !Carrying) { reward = PickupReward; Carrying = true; }
                else if (tile == 'D' && Carrying) { reward = DeliverReward; terminated = Delivered = true; }
            }

            bool truncated = !terminated && Steps >= MaxSteps;
            Done = terminated || truncated;
            return new StepResult(State, reward, terminated, truncated);
        }

        /// <summary>Pasos del camino más corto (sin resbalones) para recoger y entregar; -1 si es imposible.</summary>
        public int ShortestPath()
        {
            var distance = new Dictionary<int, int> { [StateOf(startX, startY, false)] = 0 };
            var queue = new Queue<(int x, int y, bool carrying)>();
            queue.Enqueue((startX, startY, false));
            while (queue.Count > 0)
            {
                var (x, y, carrying) = queue.Dequeue();
                int d = distance[StateOf(x, y, carrying)];
                for (int a = 0; a < ActionCount; a++)
                {
                    int nx = x + Dx[a], ny = y + Dy[a];
                    char tile = Tile(nx, ny);
                    if (tile == '#' || tile == 'X') continue;
                    if (tile == 'D' && carrying) return d + 1;
                    bool c = carrying || tile == 'P';
                    if (distance.ContainsKey(StateOf(nx, ny, c))) continue;
                    distance[StateOf(nx, ny, c)] = d + 1;
                    queue.Enqueue((nx, ny, c));
                }
            }
            return -1;
        }
    }
}
