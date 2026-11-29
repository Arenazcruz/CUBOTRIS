using System;
using System.Collections.Generic;
using System.Linq;

namespace Cubotris.Gameplay
{
    /// <summary>
    /// Bolsa del Modo Vuelta: cada bolsa trae las 7 clásicas + 1 pieza extra al azar entre las desbloqueadas,
    /// todo mezclado. Así las clásicas siguen saliendo igual de seguido y las nuevas aparecen de forma justa.
    /// </summary>
    public sealed partial class PieceBag : IPieceSource
    {
        public const int ClassicCount = 7, Size = ClassicCount + 1;
        // Vueltas totales necesarias para cada pieza nueva.
        private static readonly (int loops, TetrominoType type)[] Unlocks =
        {
            (0, TetrominoType.TriI), (0, TetrominoType.TriL),
            (2, TetrominoType.Dupla), (2, TetrominoType.Punto),
            (4, TetrominoType.Puente), (4, TetrominoType.Escalera)
        };

        private readonly StatefulRandom random;
        private readonly TetrominoType[] bag = new TetrominoType[Size];
        private int cursor = Size;
        private int totalLoops;

        /// <summary>Piezas que se desbloquearon en el último cambio de vueltas (para el aviso del HUD).</summary>
        public IReadOnlyList<TetrominoType> LastUnlocked { get; private set; } = Array.Empty<TetrominoType>();
        /// <summary>Sube cada vez que se desbloquea algo; el HUD la compara para saber si avisar.</summary>
        public int UnlockVersion { get; private set; }

        public PieceBag(int? seed = null)
        {
            random = new StatefulRandom(seed);
        }

        /// <summary>Vueltas cerradas en la partida. La sesión lo actualiza tras cada pieza fijada.</summary>
        public int TotalLoops
        {
            get => totalLoops;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));
                var fresh = Unlocks.Where(u => u.loops > totalLoops && u.loops <= value).Select(u => u.type).ToArray();
                totalLoops = value;
                if (fresh.Length == 0) return;
                LastUnlocked = fresh;
                UnlockVersion++;
            }
        }

        public static IEnumerable<TetrominoType> UnlockedFor(int loops) => Unlocks.Where(u => u.loops <= loops).Select(u => u.type);
        public IEnumerable<TetrominoType> Unlocked => UnlockedFor(totalLoops);

        public TetrominoType Next()
        {
            var next = Peek();
            cursor++;
            return next;
        }

        public TetrominoType Peek()
        {
            if (cursor == bag.Length)
            {
                for (int i = 0; i < ClassicCount; i++) bag[i] = (TetrominoType)i;
                var unlocked = Unlocked.ToArray();
                bag[ClassicCount] = unlocked[random.Next(unlocked.Length)];
                for (int i = bag.Length - 1; i > 0; i--)
                {
                    int other = random.Next(i + 1);
                    (bag[i], bag[other]) = (bag[other], bag[i]);
                }
                cursor = 0;
            }
            return bag[cursor];
        }

        public static string Label(TetrominoType type) => type switch
        {
            TetrominoType.Punto => "PUNTO", TetrominoType.Dupla => "DUPLA", TetrominoType.TriI => "TRI-I",
            TetrominoType.TriL => "TRI-L", TetrominoType.Puente => "PUENTE", TetrominoType.Escalera => "ESCALERA",
            _ => type.ToString()
        };
    }
}
