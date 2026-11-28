using System.Linq;
using Cubotris.Gameplay;
using NUnit.Framework;
namespace Cubotris.Tests
{
    public class RingProgressTests
    {
        private const int Width = 40, Height = 20;
        private static RingRun Best(bool[,] grid,int maxStep=1)=>RingProgress.Best((x,y)=>grid[x,y],Width,Height,maxStep);
        private static bool[,] Row(int y,System.Func<int,bool> columns)
        {var grid=new bool[Width,Height];for(int x=0;x<Width;x++)if(columns(x))grid[x,y]=true;return grid;}

        [Test] public void EmptyRingHasNoRun()
        {Assert.That(Best(new bool[Width,Height]).Length,Is.Zero);}

        [Test] public void OneHoleLeavesTheRestOfTheRingStartingAfterIt()
        {
            var run=Best(Row(0,x=>x!=17));
            Assert.That(run.Length,Is.EqualTo(39));Assert.That(run.Start,Is.EqualTo(18));
            Assert.That(run.Heights,Is.EqualTo(new int[39]));
            Assert.That(run.Contains(17,Width),Is.False);Assert.That(run.Contains(16,Width),Is.True);
        }

        [Test] public void ClosedRingCountsAllColumns()
        {Assert.That(Best(Row(0,x=>true)).Length,Is.EqualTo(40));}

        [Test] public void FullChainThatDoesNotCloseCountsOneLess()
        {
            var grid=new bool[Width,Height];for(int x=0;x<Width;x++)grid[x,x/10]=true;
            var run=Best(grid);
            Assert.That(run.Length,Is.EqualTo(39));Assert.That(run.Start,Is.Zero);
            Assert.That(run.Heights,Is.EqualTo(Enumerable.Range(0,39).Select(x=>x/10).ToArray()));
        }

        [Test] public void LongestSegmentWinsAndRespectsTheStep()
        {
            var grid=Row(0,x=>x<10);for(int x=20;x<35;x++)grid[x,5]=true;
            var run=Best(grid);Assert.That(run.Length,Is.EqualTo(15));Assert.That(run.Start,Is.EqualTo(20));
            Assert.That(run.Heights.All(h=>h==5),Is.True);
            grid[19,3]=true;Assert.That(Best(grid).Length,Is.EqualTo(15),"Un escalón de 2 no une columnas.");
            Assert.That(Best(grid,2).Length,Is.EqualTo(16));
        }

        [Test] public void StripShowsTheBestRunOfTheSessionAndUpdatesWithTheFaces()
        {
            var session=new CubotrisSession(lineRule:LineRuleKind.Vuelta);
            var go=new UnityEngine.GameObject("Strip",typeof(UnityEngine.RectTransform));
            try
            {
                var view=go.AddComponent<RingStripView>();view.progressText=new UnityEngine.GameObject("Text").AddComponent<UnityEngine.UI.Text>();
                for(int x=0;x<Width;x++)if(x!=25)session.Faces[x/10].TryLock(TetrominoType.T,new[]{new UnityEngine.Vector2Int(x%10,0)});
                view.Display(session,0);Assert.That(view.progressText.text,Is.EqualTo("39/40"));Assert.That(view.Run.Start,Is.EqualTo(26));
                session.Faces[2].TryLock(TetrominoType.T,new[]{new UnityEngine.Vector2Int(5,1)});
                view.Display(session,0);Assert.That(view.progressText.text,Is.EqualTo("40/40"),"Cambió la Version de una cara: se recalcula.");
                UnityEngine.Object.DestroyImmediate(view.progressText.gameObject);
            }
            finally{UnityEngine.Object.DestroyImmediate(go);}
        }

        [Test] public void RunsWrapAroundFromFaceDToFaceA()
        {
            var run=Best(Row(0,x=>x>=30 || x<5));
            Assert.That(run.Length,Is.EqualTo(15));Assert.That(run.Start,Is.EqualTo(30));
            Assert.That(run.Contains(2,Width),Is.True);Assert.That(run.Contains(29,Width),Is.False);
        }
    }
}
