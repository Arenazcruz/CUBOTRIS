using System;
using System.Collections.Generic;

namespace Cubotris.Gameplay
{
    public enum LineRuleKind { Clasico, Vuelta }

    /// <summary>
    /// Modo Vuelta: las 4 caras forman un anillo y se borra una cadena que da la vuelta completa.
    /// Necesita ver todas las caras, por eso la crea la sesión y no TetrisGame.
    /// </summary>
    public sealed class RingLineRule : ILineRule
    {
        public const int EscalonMaximo = 1;
        private readonly IReadOnlyList<BoardState> faces;
        private readonly List<int[]> lastLoops = new List<int[]>();

        public int FaceWidth { get; }
        public int MaxStep { get; }
        public int RingWidth => faces.Count * FaceWidth;
        public int Height => faces[0].Height;
        /// <summary>Alturas de cada vuelta borrada en el último fijado, en el orden en que se borraron.</summary>
        public IReadOnlyList<int[]> LastLoops => lastLoops;

        public RingLineRule(IReadOnlyList<BoardState> faces, int faceWidth = 10, int maxStep = EscalonMaximo)
        {
            if (faces == null || faces.Count == 0) throw new ArgumentNullException(nameof(faces));
            if (maxStep < 0) throw new ArgumentOutOfRangeException(nameof(maxStep));
            foreach (var face in faces)
                if (face.Width != faceWidth || face.Height != faces[0].Height) throw new ArgumentException("Todas las caras deben medir lo mismo.", nameof(faces));
            this.faces = faces;
            FaceWidth = faceWidth;
            MaxStep = maxStep;
        }

        // Anillo virtual: la columna 9 de una cara toca la 0 de la siguiente, y la última cierra con la primera.
        public bool Filled(int x, int y) => faces[x / FaceWidth][x % FaceWidth, y].HasValue;

        public int Clear(BoardState activeBoard)
        {
            lastLoops.Clear();
            int[] loop;
            // Tras cada borrado el anillo cambia, así que se vuelve a buscar hasta que no quede ninguna vuelta.
            while ((loop = RingLoopFinder.FindLowest(Filled, RingWidth, Height, MaxStep)) != null)
            {
                for (int x = 0; x < loop.Length; x++) faces[x / FaceWidth].RemoveAndDrop(x % FaceWidth, loop[x]);
                lastLoops.Add(loop);
            }
            return lastLoops.Count;
        }

        // Una vuelta son 40 bloques: vale lo mismo que 4 líneas sueltas.
        public int Points(int cleared) => cleared switch { 0 => 0, 1 => 400, 2 => 1000, 3 => 1800, _ => 3000 };
    }
}
