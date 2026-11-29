using System.Collections.Generic;
using System.Linq;
using Cubotris.Gameplay;
using NUnit.Framework;
using UnityEngine;
namespace Cubotris.Tests
{
    public class NewPiecesTests
    {
        private sealed class Only : IPieceSource { private readonly TetrominoType type; public Only(TetrominoType t){type=t;} public TetrominoType Peek()=>type; public TetrominoType Next()=>type; }
        private static readonly TetrominoType[] NewPieces={TetrominoType.Punto,TetrominoType.Dupla,TetrominoType.TriI,TetrominoType.TriL,TetrominoType.Puente,TetrominoType.Escalera};

        [Test] public void NewPiecesAreAppendedSoClassicNumbersDoNotChange()
        {
            Assert.That((int)TetrominoType.L,Is.EqualTo(6));
            Assert.That(NewPieces.Select(t=>(int)t),Is.EqualTo(new[]{7,8,9,10,11,12}));
            Assert.That(NewPieces.Select(TetrominoData.CellCount),Is.EqualTo(new[]{1,2,3,3,5,5}));
            Assert.That(NewPieces.Select(TetrominoData.Pivot),Is.EqualTo(new[]{PieceRotation.NoRota,PieceRotation.Medio,PieceRotation.Entero,PieceRotation.Entero,PieceRotation.Entero,PieceRotation.Entero}));
        }

        [TestCaseSource(nameof(NewPieces))] public void FourRotationsReturnToTheStart(TetrominoType type)
        {
            var start=new Vector2Int(4,10);
            Assert.That(TetrominoData.Cells(type,4,start),Is.EqualTo(TetrominoData.Cells(type,0,start)));
            var model=new TetrisGame(source:new Only(type));var first=model.Active.Cells;
            for(int i=0;i<4;i++)Assert.That(model.RotateClockwise(),Is.True);
            Assert.That(model.Active.Rotation,Is.Zero);Assert.That(model.Active.Cells,Is.EqualTo(first));
        }

        [TestCaseSource(nameof(NewPieces))] public void CellsStayConnectedInEveryRotation(TetrominoType type)
        {
            for(int r=0;r<4;r++)
            {
                var cells=new HashSet<Vector2Int>(TetrominoData.Cells(type,r,Vector2Int.zero));
                var seen=new HashSet<Vector2Int>();var pending=new Stack<Vector2Int>();pending.Push(cells.First());
                while(pending.Count>0){var c=pending.Pop();if(!seen.Add(c))continue;foreach(var d in new[]{Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right})if(cells.Contains(c+d))pending.Push(c+d);}
                Assert.That(seen.Count,Is.EqualTo(cells.Count),type+" rotación "+r);
            }
        }

        [TestCaseSource(nameof(NewPieces))] public void SpawnsAndFitsOnAnEmptyBoard(TetrominoType type)
        {
            Assert.That(TetrominoData.Cells(type,0,Vector2Int.zero).All(c=>c.y<=1),Is.True,"Ninguna celda con dy > 1 en rotación 0.");
            var model=new TetrisGame(source:new Only(type));
            Assert.That(model.HasActivePiece,Is.True);Assert.That(model.IsGameOver,Is.False);
            Assert.That(model.Active.Cells.Length,Is.EqualTo(TetrominoData.CellCount(type)));
            model.HardDrop();
            Assert.That(model.IsGameOver,Is.False);
            int filled=0;for(int x=0;x<10;x++)for(int y=0;y<20;y++)if(model.Board[x,y].HasValue)filled++;
            Assert.That(filled,Is.EqualTo(TetrominoData.CellCount(type)));
        }
    }
}
