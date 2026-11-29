namespace Cubotris.Gameplay
{
    /// <summary>
    /// Regla que decide qué se borra al fijar una pieza y cuántos puntos vale.
    /// La sesión la inyecta porque algunas reglas necesitan ver más de una cara.
    /// </summary>
    public interface ILineRule
    {
        int Clear(BoardState activeBoard);
        int Points(int cleared);
    }

    /// <summary>Reglas clásicas: filas llenas de pared a pared en la cara activa.</summary>
    public sealed class ClassicLineRule : ILineRule
    {
        public int Clear(BoardState activeBoard) => activeBoard.ClearFullRows();

        public int Points(int cleared) => cleared switch { 1 => 100, 2 => 300, 3 => 500, 4 => 800, _ => 0 };
    }
}
