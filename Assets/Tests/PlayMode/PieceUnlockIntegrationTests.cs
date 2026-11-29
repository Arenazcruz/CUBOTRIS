using System.Collections;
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
        public IEnumerator UnlockingPiecesShowsANoticeOnlyInRingMode()
        {
            var notice=Object.FindAnyObjectByType<PieceUnlockNotice>();
            Assert.That(notice,Is.Not.Null);yield return null;
            Assert.That(notice.text.enabled,Is.False,"En Clásico no hay bolsa con desbloqueos.");
            GameSelection.LineRule=LineRuleKind.Vuelta;
            yield return SceneManager.LoadSceneAsync("Game");yield return null;yield return null;
            var game=Object.FindAnyObjectByType<GameController>();notice=Object.FindAnyObjectByType<PieceUnlockNotice>();
            Assert.That(notice.text.enabled,Is.False,"TriI y TriL están desde el inicio: no se anuncian.");
            game.Session.Bag.TotalLoops=4;yield return null;
            Assert.That(notice.text.enabled,Is.True);
            Assert.That(notice.text.text,Is.EqualTo("¡PIEZAS NUEVAS: DUPLA, PUNTO, PUENTE Y ESCALERA!"));
            yield return new WaitForSeconds(3f);
            Assert.That(notice.text.enabled,Is.False);
        }
    }
}
