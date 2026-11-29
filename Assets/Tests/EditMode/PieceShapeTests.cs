using System;
using System.Linq;
using Cubotris.Gameplay;
using NUnit.Framework;
using UnityEngine;
namespace Cubotris.Tests
{
    public class PieceShapeTests
    {
        private static TetrominoType[] All=>(TetrominoType[])Enum.GetValues(typeof(TetrominoType));

        [Test] public void CellsHaveTheLengthOfTheShapeAndNeverExceedMaxCells()
        {
            foreach(var type in All)
                for(int r=0;r<4;r++)
                {
                    var cells=TetrominoData.Cells(type,r,new Vector2Int(4,10));
                    Assert.That(cells.Length,Is.EqualTo(TetrominoData.CellCount(type)),type+" r"+r);
                    Assert.That(cells.Length,Is.InRange(1,TetrominoData.MaxCells));
                    Assert.That(cells.Distinct().Count(),Is.EqualTo(cells.Length));
                }
        }

        [Test] public void ClassicPiecesKeepFourCellsAndTheirPivots()
        {
            foreach(var type in new[]{TetrominoType.I,TetrominoType.O,TetrominoType.T,TetrominoType.S,TetrominoType.Z,TetrominoType.J,TetrominoType.L})
                Assert.That(TetrominoData.CellCount(type),Is.EqualTo(4));
            Assert.That(TetrominoData.Pivot(TetrominoType.I),Is.EqualTo(PieceRotation.Medio));
            Assert.That(TetrominoData.Pivot(TetrominoType.O),Is.EqualTo(PieceRotation.NoRota));
            Assert.That(TetrominoData.Pivot(TetrominoType.T),Is.EqualTo(PieceRotation.Entero));
            Assert.That(TetrominoData.Cells(TetrominoType.O,1,Vector2Int.zero),Is.EqualTo(TetrominoData.Cells(TetrominoType.O,0,Vector2Int.zero)));
        }

        [Test] public void NoShapeHasCellsAboveDyOneInRotationZero()
        {foreach(var type in All)Assert.That(TetrominoData.Cells(type,0,Vector2Int.zero).All(c=>c.y<=1),Is.True,type.ToString());}
    }
}
