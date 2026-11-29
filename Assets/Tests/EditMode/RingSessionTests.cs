using System.Linq;
using Cubotris.Gameplay;
using NUnit.Framework;
using UnityEngine;
namespace Cubotris.Tests
{
    public class RingSessionTests
    {
        private sealed class OnlyI : IPieceSource { public TetrominoType Peek()=>TetrominoType.I; public TetrominoType Next()=>TetrominoType.I; }
        private const int Ring = 40;

        // Contorno: plano en y=0, pero en la cara B sube a 1 (col. 11), a 2 (cols. 12..16) y baja a 1 (col. 17).
        private static int Contour(int x)=>x==11 || x==17?1:x>=12 && x<=16?2:0;
        private static void Put(CubotrisSession s,int x,int y,Color color)=>s.Faces[x/10].TryLock(TetrominoType.T,new[]{new Vector2Int(x%10,y)},color);
        private static int Count(CubotrisSession s,int x)=>Enumerable.Range(0,20).Count(y=>s.Faces[x/10][x%10,y].HasValue);

        private static CubotrisSession RingWithHole()
        {
            var s=new CubotrisSession(new OnlyI(),lineRule:LineRuleKind.Vuelta);
            // Hueco en la cara A, columnas 3..6 de la fila 0: lo cierra la I horizontal que cae ahí.
            for(int x=0;x<Ring;x++)if(x<3 || x>6)Put(s,x,Contour(x),Color.white);
            Put(s,14,0,Color.red);    // debajo del contorno en una columna alta: no debe moverse
            Put(s,14,3,Color.green);  // encima del contorno: baja 1
            Put(s,25,1,Color.blue);   // encima del contorno plano en la cara C: baja 1
            return s;
        }

        [Test] public void ClosingTheRingClearsOneLoopAndDropsEachColumnByOne()
        {
            var s=RingWithHole();
            var before=Enumerable.Range(0,Ring).Select(x=>Count(s,x)+(x>=3 && x<=6?1:0)).ToArray();

            s.Game.HardDrop();

            Assert.That(s.Game.LastClearCount,Is.EqualTo(1));
            Assert.That(s.Game.Score,Is.EqualTo(400));
            Assert.That(s.Game.LinesCleared,Is.EqualTo(1));
            Assert.That(s.LastLoops.Count,Is.EqualTo(1));
            Assert.That(s.LastLoops[0],Is.EqualTo(Enumerable.Range(0,Ring).Select(Contour).ToArray()));
            for(int x=0;x<Ring;x++)Assert.That(Count(s,x),Is.EqualTo(before[x]-1),"Columna "+x);
            // Escalones: lo que estaba debajo del contorno se queda y lo de encima baja 1.
            Assert.That(s.Faces[1].BlockColorAt(4,0),Is.EqualTo(Color.red));
            Assert.That(s.Faces[1].BlockColorAt(4,2),Is.EqualTo(Color.green));
            Assert.That(s.Faces[1][4,3],Is.Null);
            Assert.That(s.Faces[2].BlockColorAt(5,0),Is.EqualTo(Color.blue));
            Assert.That(s.CycleClearMask,Is.Zero,"En Vuelta no se acumula el bonus de 4 caras.");
        }

        [Test] public void ClassicIsStillTheDefaultAndPracticeIsAlwaysClassic()
        {
            Assert.That(new CubotrisSession().LineRule,Is.EqualTo(LineRuleKind.Clasico));
            Assert.That(new CubotrisSession(lineRule:LineRuleKind.Vuelta,practiceFace:2).LineRule,Is.EqualTo(LineRuleKind.Clasico));
            Assert.That(new CubotrisSession().LastLoops,Is.Empty);
        }

        [Test] public void RingModeDoesNotClearSingleFaceRowsNorAwardRotationBonus()
        {
            var s=new CubotrisSession(new OnlyI(),lineRule:LineRuleKind.Vuelta);
            for(int i=0;i<4;i++)
            {
                s.Game.Board.TryLock(TetrominoType.I,Enumerable.Range(0,10).Where(x=>x<3 || x>6).Select(x=>new Vector2Int(x,0)).ToArray());
                s.Game.HardDrop();
            }
            // Las 4 caras tienen la fila 0 llena: eso ES una vuelta plana y se borra al fijar la cuarta pieza.
            Assert.That(s.Game.LastClearCount,Is.EqualTo(1));
            Assert.That(s.CompletedRotations,Is.EqualTo(1));
            Assert.That(s.CycleBonusScore,Is.Zero);
            Assert.That(s.Game.Score,Is.EqualTo(400));
            Assert.That(s.Faces.All(f=>Enumerable.Range(0,10).All(x=>!f[x,0].HasValue)),Is.True);
        }

        [Test] public void PointsTable()
        {
            var rule=new RingLineRule(new CubotrisSession().Faces);
            Assert.That(new[]{0,1,2,3,4,7}.Select(rule.Points),Is.EqualTo(new[]{0,400,1000,1800,3000,3000}));
        }
    }
}
