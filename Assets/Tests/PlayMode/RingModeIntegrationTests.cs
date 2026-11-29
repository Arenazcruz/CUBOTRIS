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
        public IEnumerator RingModeComesFromTheMenuSelectionAndAdaptsTheHud()
        {
            var game=Object.FindAnyObjectByType<GameController>();
            Assert.That(game.Session.LineRule,Is.EqualTo(LineRuleKind.Clasico));
            yield return null;
            Assert.That(GameObject.Find("GameCanvas/RotationBonusPanel"),Is.Not.Null);
            Assert.That(Object.FindAnyObjectByType<LineRuleHud>().linesLabel.text,Is.EqualTo("LÍNEAS\nELIMINADAS"));
            Assert.That(Object.FindAnyObjectByType<ControlsHint>().GetComponent<UnityEngine.UI.Text>().text,Does.Not.Contain(ControlsHint.RingHint));

            GameSelection.LineRule=LineRuleKind.Vuelta;
            yield return SceneManager.LoadSceneAsync("Game");yield return null;yield return null;
            game=Object.FindAnyObjectByType<GameController>();
            Assert.That(game.Session.LineRule,Is.EqualTo(LineRuleKind.Vuelta));
            Assert.That(Object.FindAnyObjectByType<LineRuleHud>().linesLabel.text,Is.EqualTo("VUELTAS\nCERRADAS"));
            Assert.That(Object.FindAnyObjectByType<ControlsHint>().GetComponent<UnityEngine.UI.Text>().text,Does.EndWith("\n"+ControlsHint.RingHint));
            Assert.That(GameObject.Find("GameCanvas/RotationBonusPanel"),Is.Null,"El bonus de 4 caras se oculta en Vuelta.");
            game.Restart();yield return null;
            Assert.That(game.Session.LineRule,Is.EqualTo(LineRuleKind.Vuelta));
        }
    }
}
