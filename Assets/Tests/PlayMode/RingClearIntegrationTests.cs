using System.Collections;
using System.Linq;
using Cubotris.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
namespace Cubotris.Tests
{
    public sealed partial class GameIntegrationTests
    {
        [UnityTest]
        public IEnumerator ClosingALoopFlashesThenDropsWithoutBlockingInputLonger()
        {
            GameSelection.LineRule=LineRuleKind.Vuelta;
            yield return SceneManager.LoadSceneAsync("Game");yield return null;
            var game=Object.FindAnyObjectByType<GameController>();var view=Object.FindAnyObjectByType<RingClearView>();var strip=Object.FindAnyObjectByType<RingStripView>();
            Assert.That(view,Is.Not.Null);
            // Fila 0 llena en las 4 caras: la próxima pieza fijada cierra una vuelta plana.
            foreach(var face in game.Session.Faces)face.TryLock(TetrominoType.I,Enumerable.Range(0,10).Select(x=>new Vector2Int(x,0)).ToArray());
            yield return null;
            game.HardDrop();yield return null;
            Assert.That(game.Model.LastClearCount,Is.EqualTo(1));
            Assert.That(view.IsPlaying,Is.True);Assert.That(strip.IsHighlighting,Is.True);
            var flashes=GameObject.Find("RingFlash").GetComponentsInChildren<SpriteRenderer>().Where(r=>r.enabled).ToArray();
            Assert.That(flashes.Length,Is.EqualTo(10),"Una celda iluminada por columna de la cara visible.");
            float started=Time.time;
            while(view.IsPlaying)yield return null;
            Assert.That(Time.time-started,Is.LessThanOrEqualTo(.4f+.1f));
            yield return Settled(game);yield return null;
            Assert.That(game.AcceptsInput,Is.True);Assert.That(strip.IsHighlighting,Is.False);
            // Al terminar, cada bloque dibujado está en la celda que dice la lógica.
            var board=game.Session.Faces[game.Session.ActiveFace];
            var placed=Object.FindAnyObjectByType<BoardView>().transform.GetComponentsInChildren<Transform>().First(t=>t.name=="PlacedBlocksRoot");
            foreach(Transform block in placed)
            {
                var p=block.localPosition;Assert.That(p.x%1,Is.EqualTo(.5f).Within(.001f));Assert.That(p.y%1,Is.EqualTo(.5f).Within(.001f));
                Assert.That(board[Mathf.FloorToInt(p.x),Mathf.FloorToInt(p.y)].HasValue,Is.True,block.name);
            }
        }
    }
}
