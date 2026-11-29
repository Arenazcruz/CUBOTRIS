using System;

namespace Cubotris.Gameplay
{
    /// <summary>
    /// Busca una "vuelta": un camino cerrado con exactamente un bloque por columna del anillo,
    /// donde columnas vecinas difieren como mucho en maxStep filas. Devuelve la más baja o null.
    /// </summary>
    public static class RingLoopFinder
    {
        public static int[] FindLowest(Func<int, int, bool> filled, int width, int height, int maxStep = 1)
        {
            int[] best = null;
            long bestSum = long.MaxValue;
            var cost = new long[width, height];
            var prev = new int[width, height];

            // Se fija la altura de la columna 0 y se recorre el anillo con programación dinámica.
            for (int y0 = 0; y0 < height; y0++)
            {
                if (!filled(0, y0)) continue;
                for (int x = 0; x < width; x++)
                    for (int y = 0; y < height; y++) { cost[x, y] = long.MaxValue; prev[x, y] = -1; }
                cost[0, y0] = y0;

                for (int x = 1; x < width; x++)
                    for (int y = 0; y < height; y++)
                    {
                        if (!filled(x, y)) continue;
                        for (int d = -maxStep; d <= maxStep; d++)
                        {
                            int py = y + d;
                            if (py < 0 || py >= height || cost[x - 1, py] == long.MaxValue) continue;
                            long c = cost[x - 1, py] + y;
                            if (c < cost[x, y]) { cost[x, y] = c; prev[x, y] = py; }
                        }
                    }

                // Cierre: la última columna debe tocar a la primera con la misma regla.
                for (int y = 0; y < height; y++)
                {
                    long c = cost[width - 1, y];
                    if (c == long.MaxValue || Math.Abs(y - y0) > maxStep || c >= bestSum) continue;
                    bestSum = c;
                    best = new int[width];
                    best[width - 1] = y;
                    for (int x = width - 1; x > 0; x--) best[x - 1] = prev[x, best[x]];
                }
            }
            return best;
        }
    }
}
