using System.Linq;
using Cubotris.Gameplay;
using NUnit.Framework;
namespace Cubotris.Tests
{
    public class RingLoopFinderTests
    {
        private const int Width = 40, Height = 20;
        // Anillo de 4 caras de 10 columnas: se marcan las alturas que se quieren llenar en cada columna.
        private static bool[,] Grid(params System.Func<int,int>[] heights)
        {
            var grid=new bool[Width,Height];
            foreach(var h in heights)for(int x=0;x<Width;x++)grid[x,h(x)]=true;
            return grid;
        }
        private static int[] Find(bool[,] grid,int maxStep=1)=>RingLoopFinder.FindLowest((x,y)=>grid[x,y],Width,Height,maxStep);

        [Test] public void FullBottomRowIsALoop()
        {Assert.That(Find(Grid(x=>0)),Is.EqualTo(new int[Width]));}

        [Test] public void BottomRowWithAHoleIsNotALoop()
        {var grid=Grid(x=>0);grid[17,0]=false;Assert.That(Find(grid),Is.Null);}

        [Test] public void ZigzagWithStepsOfOneIsFound()
        {
            int[] contour=Enumerable.Range(0,Width).Select(x=>x%2==0?3:4).ToArray();
            Assert.That(Find(Grid(x=>contour[x])),Is.EqualTo(contour));
        }

        [Test] public void StepOfTwoNeedsMaxStepTwo()
        {
            int[] contour=Enumerable.Range(0,Width).Select(x=>x<20?0:2).ToArray();
            var grid=Grid(x=>contour[x]);
            Assert.That(Find(grid,1),Is.Null);
            Assert.That(Find(grid,2),Is.EqualTo(contour));
        }

        [Test] public void ClosingFromFaceDToFaceAMustRespectTheStep()
        {
            // Alturas 0,1,2,3 por cara: cada esquina sube 1, pero el cierre D→A baja 3.
            Assert.That(Find(Grid(x=>x/10)),Is.Null);
        }

        [Test] public void TwoPossibleLoopsReturnTheLowestSum()
        {
            int[] high=Enumerable.Range(0,Width).Select(x=>x%2==0?7:8).ToArray();
            Assert.That(Find(Grid(x=>high[x],x=>2)),Is.EqualTo(Enumerable.Repeat(2,Width).ToArray()));
        }
    }
}
