using UnityEngine;

namespace Cubotris.Gameplay
{
    // Las piezas nuevas van AL FINAL para no cambiar los números guardados de las clásicas.
    public enum TetrominoType { I, O, T, S, Z, J, L, Punto, Dupla, TriI, TriL, Puente, Escalera }

    /// <summary>Cómo gira una forma: sobre una celda (entero), sobre una esquina entre celdas (medio, como la I) o nada.</summary>
    public enum PieceRotation { Entero, Medio, NoRota }

    public static class TetrominoData
    {
        /// <summary>Máximo de bloques por pieza: las vistas reservan este número y ocultan los que sobran.</summary>
        public const int MaxCells = 5;

        // Formas de largo variable (de 1 a MaxCells celdas). En rotación 0 ninguna celda puede tener dy > 1,
        // porque las piezas aparecen en y = Height - 2.
        private static readonly PieceRotation[] Pivots =
        {
            PieceRotation.Medio, PieceRotation.NoRota, PieceRotation.Entero, PieceRotation.Entero,
            PieceRotation.Entero, PieceRotation.Entero, PieceRotation.Entero,
            // Punto, Dupla, TriI, TriL, Puente, Escalera
            PieceRotation.NoRota, PieceRotation.Medio, PieceRotation.Entero, PieceRotation.Entero,
            PieceRotation.Entero, PieceRotation.Entero
        };

        // Las piezas nuevas reutilizan la textura de una clásica parecida (el color lo pone cada pieza).
        private static readonly int[] SpriteIndices = { 0, 1, 2, 3, 4, 5, 6, 1, 0, 0, 5, 2, 3 };
        public static int SpriteIndex(TetrominoType type) => SpriteIndices[(int)type];

        private static readonly Vector2Int[][] Shapes =
        {
            new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(2, 0) },
            new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(1, 1) },
            new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1) },
            new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(1, 1) },
            new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(-1, 1), new Vector2Int(0, 1) },
            new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(-1, 1) },
            new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, 1) },
            // Piezas nuevas del Modo Vuelta: chicas para rellenar escalones y de 5 para relieves complicados.
            new[] { new Vector2Int(0, 0) },
            new[] { new Vector2Int(0, 0), new Vector2Int(1, 0) },
            new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0) },
            new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1) },
            new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(-1, 1), new Vector2Int(1, 1) },
            new[] { new Vector2Int(-1, -1), new Vector2Int(0, -1), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, 1) }
        };

        public static int CellCount(TetrominoType type) => Shapes[(int)type].Length;
        public static PieceRotation Pivot(TetrominoType type) => Pivots[(int)type];

        public static Vector2Int[] Cells(TetrominoType type, int rotation, Vector2Int position)
        {
            var shape = Shapes[(int)type];
            var pivot = Pivots[(int)type];
            var result = new Vector2Int[shape.Length];
            int turns = ((rotation % 4) + 4) % 4;
            for (int i = 0; i < shape.Length; i++)
            {
                Vector2Int cell = shape[i];
                if (pivot != PieceRotation.NoRota)
                {
                    // Pivote medio: gira sobre la esquina entre celdas (como la I); entero: sobre una celda.
                    for (int turn = 0; turn < turns; turn++)
                        cell = pivot == PieceRotation.Medio
                            ? new Vector2Int(cell.y + 1, -cell.x)
                            : new Vector2Int(cell.y, -cell.x);
                }
                result[i] = cell + position;
            }
            return result;
        }
    }

    public readonly struct ActivePiece
    {
        public TetrominoType Type { get; }
        public int Rotation { get; }
        public Vector2Int Position { get; }
        public Color Color { get; }
        public Vector2Int[] Cells => TetrominoData.Cells(Type, Rotation, Position);

        public ActivePiece(TetrominoType type, int rotation, Vector2Int position)
            : this(type, rotation, position, UnityEngine.Color.white)
        {
        }

        public ActivePiece(TetrominoType type, int rotation, Vector2Int position, Color color)
        {
            Type = type;
            Rotation = rotation;
            Position = position;
            Color = color;
        }
    }
}
