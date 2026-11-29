using System;

namespace Cubotris.Gameplay
{
    /// <summary>Mejor tramo del anillo: columnas consecutivas (circulares) unidas con escalones permitidos.</summary>
    public readonly struct RingRun
    {
        public int Length { get; }
        public int Start { get; }
        /// <summary>Altura elegida en cada columna del tramo; Heights[i] es la columna (Start + i) % ancho.</summary>
        public int[] Heights { get; }
        public RingRun(int length, int start, int[] heights) { Length = length; Start = start; Heights = heights; }
        public bool Contains(int column, int width) => Length > 0 && ((column - Start) % width + width) % width < Length;
    }

    public static class RingProgress
    {
        /// <summary>
        /// Busca el tramo más largo; si hay empate, el más bajo. Un tramo de todo el ancho solo cuenta
        /// completo si además se cierra sobre sí mismo (eso ya sería una vuelta); si no, cuenta ancho - 1.
        /// </summary>
        public static RingRun Best(Func<int, int, bool> filled, int width, int height, int maxStep = 1)
        {
            int bestLength = 0, bestStart = 0;
            long bestSum = long.MaxValue;
            int[] bestHeights = Array.Empty<int>();
            var cost = new long[width, height];
            var prev = new int[width, height];

            for (int start = 0; start < width; start++)
                for (int y0 = 0; y0 < height; y0++)
                {
                    if (!filled(start, y0)) continue;
                    // Programación dinámica hacia la derecha: cost[k, y] = suma mínima de alturas del tramo de largo k+1.
                    for (int k = 0; k < width; k++)
                        for (int y = 0; y < height; y++) { cost[k, y] = long.MaxValue; prev[k, y] = -1; }
                    cost[0, y0] = y0;
                    int reached = 0;
                    for (int k = 1; k < width; k++)
                    {
                        int x = (start + k) % width;
                        bool any = false;
                        for (int y = 0; y < height; y++)
                        {
                            if (!filled(x, y)) continue;
                            for (int d = -maxStep; d <= maxStep; d++)
                            {
                                int py = y + d;
                                if (py < 0 || py >= height || cost[k - 1, py] == long.MaxValue) continue;
                                long c = cost[k - 1, py] + y;
                                if (c < cost[k, y]) { cost[k, y] = c; prev[k, y] = py; any = true; }
                            }
                        }
                        if (!any) break;
                        reached = k;
                    }

                    int endK = reached, endY = -1;
                    long sum = long.MaxValue;
                    for (int y = 0; y < height; y++)
                    {
                        long c = cost[endK, y];
                        // Un tramo de todo el anillo que no cierra no es una vuelta: se descarta su última columna.
                        if (c == long.MaxValue || (endK == width - 1 && Math.Abs(y - y0) > maxStep)) continue;
                        if (c < sum) { sum = c; endY = y; }
                    }
                    if (endY < 0)
                    {
                        endK--;
                        for (int y = 0; y < height; y++)
                            if (cost[endK, y] < sum) { sum = cost[endK, y]; endY = y; }
                    }

                    int length = endK + 1;
                    if (length < bestLength || (length == bestLength && sum >= bestSum)) continue;
                    bestLength = length; bestStart = start; bestSum = sum;
                    bestHeights = new int[length];
                    bestHeights[length - 1] = endY;
                    for (int k = length - 1; k > 0; k--) bestHeights[k - 1] = prev[k, bestHeights[k]];
                }
            return new RingRun(bestLength, bestStart, bestHeights);
        }
    }
}
