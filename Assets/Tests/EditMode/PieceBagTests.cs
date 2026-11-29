using System.Linq;
using Cubotris.Gameplay;
using NUnit.Framework;
using UnityEngine;
namespace Cubotris.Tests
{
    public class PieceBagTests
    {
        private static readonly TetrominoType[] Classic={TetrominoType.I,TetrominoType.O,TetrominoType.T,TetrominoType.S,TetrominoType.Z,TetrominoType.J,TetrominoType.L};
        private static TetrominoType[] Take(IPieceSource source,int count)=>Enumerable.Range(0,count).Select(_=>source.Next()).ToArray();

        [Test] public void EachBagHasEightPiecesWithTheSevenClassicsAndOneUnlockedExtra()
        {
            var bag=new PieceBag(123);
            for(int b=0;b<20;b++)
            {
                var pieces=Take(bag,PieceBag.Size);
                Assert.That(pieces.Length,Is.EqualTo(8));
                CollectionAssert.IsSubsetOf(Classic,pieces);
                var extra=pieces.Where(p=>!Classic.Contains(p)).ToArray();
                Assert.That(extra.Length,Is.EqualTo(1));
                Assert.That(extra[0],Is.EqualTo(TetrominoType.TriI).Or.EqualTo(TetrominoType.TriL),"Sin vueltas solo están TriI y TriL.");
            }
        }

        [Test] public void FixedSeedRepeatsTheSequence()
        {Assert.That(Take(new PieceBag(77),80),Is.EqualTo(Take(new PieceBag(77),80)));}

        [Test] public void UnlocksDependOnTotalLoopsAndAreAnnouncedOnce()
        {
            var bag=new PieceBag(5);
            Assert.That(bag.Unlocked,Is.EquivalentTo(new[]{TetrominoType.TriI,TetrominoType.TriL}));
            bag.TotalLoops=1;Assert.That(bag.UnlockVersion,Is.Zero);
            bag.TotalLoops=2;Assert.That(bag.UnlockVersion,Is.EqualTo(1));Assert.That(bag.LastUnlocked,Is.EquivalentTo(new[]{TetrominoType.Dupla,TetrominoType.Punto}));
            bag.TotalLoops=3;Assert.That(bag.UnlockVersion,Is.EqualTo(1));
            bag.TotalLoops=6;Assert.That(bag.UnlockVersion,Is.EqualTo(2));Assert.That(bag.LastUnlocked,Is.EquivalentTo(new[]{TetrominoType.Puente,TetrominoType.Escalera}));
            Assert.That(bag.Unlocked.Count(),Is.EqualTo(6));
            var extras=Take(bag,PieceBag.Size*200).Where(p=>!Classic.Contains(p)).Distinct();
            Assert.That(extras,Is.EquivalentTo(bag.Unlocked),"Con el tiempo salen todas las desbloqueadas.");
            Assert.That(PieceBag.Label(TetrominoType.Puente),Is.EqualTo("PUENTE"));
        }

        [Test] public void RingSessionUsesThePieceBagAndClassicKeepsTheSevenBag()
        {
            var ring=new CubotrisSession(lineRule:LineRuleKind.Vuelta);
            Assert.That(ring.Bag,Is.Not.Null);
            Assert.That(new CubotrisSession().Bag,Is.Null);
            Assert.That(new CubotrisSession(lineRule:LineRuleKind.Vuelta,practiceFace:1).Bag,Is.Null);
            // Dos vueltas planas: la sesión le pasa las vueltas totales a la bolsa al fijar.
            for(int loop=0;loop<2;loop++)
            {
                // Se rellenan solo las celdas vacías: la pieza anterior pudo quedar en la fila 0.
                foreach(var face in ring.Faces)for(int x=0;x<10;x++)if(!face[x,0].HasValue)face.TryLock(TetrominoType.I,new[]{new Vector2Int(x,0)});
                ring.Game.HardDrop();
            }
            Assert.That(ring.Game.LinesCleared,Is.EqualTo(2));
            Assert.That(ring.Bag.TotalLoops,Is.EqualTo(2));Assert.That(ring.Bag.UnlockVersion,Is.EqualTo(1));
        }
    }
}
