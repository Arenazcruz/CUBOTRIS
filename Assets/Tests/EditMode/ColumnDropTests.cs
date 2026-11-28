using System;
using Cubotris.Gameplay;
using NUnit.Framework;
using UnityEngine;
namespace Cubotris.Tests
{
    public class ColumnDropTests
    {
        private static Color Shade(int y)=>new Color(y/10f,.5f,1-y/10f,1);

        [Test] public void RemovingACellDropsOnlyWhatIsAboveInThatColumn()
        {
            var board=new BoardState();
            for(int y=0;y<=5;y++)board.TryLock(TetrominoType.T,new[]{new Vector2Int(4,y)},Shade(y));
            board.TryLock(TetrominoType.S,new[]{new Vector2Int(3,4),new Vector2Int(5,1)},Color.red);
            int version=board.Version;

            board.RemoveAndDrop(4,2);

            for(int y=0;y<=4;y++)Assert.That(board[4,y],Is.EqualTo(TetrominoType.T),"La columna debe quedar contigua de 0 a 4.");
            Assert.That(board[4,5],Is.Null);
            Assert.That(board.BlockColorAt(4,2),Is.EqualTo(Shade(3)),"El color de la celda 3 original baja a la 2.");
            Assert.That(board.BlockColorAt(4,1),Is.EqualTo(Shade(1)),"Lo que estaba debajo no se mueve.");
            Assert.That(board[3,4],Is.EqualTo(TetrominoType.S));Assert.That(board[5,1],Is.EqualTo(TetrominoType.S));
            Assert.That(board[3,3],Is.Null);Assert.That(board[5,0],Is.Null);
            Assert.That(board.Version,Is.EqualTo(version+1));
        }

        [Test] public void TopRowIsLeftEmptyAfterDropping()
        {
            var board=new BoardState();board.TryLock(TetrominoType.I,new[]{new Vector2Int(0,0),new Vector2Int(0,19)},Color.green);
            board.RemoveAndDrop(0,0);
            Assert.That(board[0,18],Is.EqualTo(TetrominoType.I));Assert.That(board[0,19],Is.Null);Assert.That(board.BlockColorAt(0,19),Is.Null);
        }

        [Test] public void OutOfRangeThrows()
        {
            var board=new BoardState();
            Assert.Throws<ArgumentOutOfRangeException>(()=>board.RemoveAndDrop(-1,0));
            Assert.Throws<ArgumentOutOfRangeException>(()=>board.RemoveAndDrop(10,0));
            Assert.Throws<ArgumentOutOfRangeException>(()=>board.RemoveAndDrop(0,20));
        }
    }
}
