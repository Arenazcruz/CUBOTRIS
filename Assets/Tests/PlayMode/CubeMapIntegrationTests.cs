using System.Collections;
using Cubotris.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
namespace Cubotris.Tests
{
    public sealed partial class GameIntegrationTests
    {
        [UnityTest]
        public IEnumerator CubeMapTurnsWithEachFaceChangeAndResetsOnRestart()
        {
            var game=Object.FindAnyObjectByType<GameController>();var map=Object.FindAnyObjectByType<CubeMapView>();
            Assert.That(map,Is.Not.Null,"El mapa debe estar en el panel de caras.");
            yield return null;
            Assert.That(map.Angle,Is.EqualTo(0).Within(.01f));Assert.That(map.DisplayedFace,Is.Zero);
            game.HardDrop();yield return null;
            Assert.That(game.IsTransitioning,Is.True);
            Assert.That(map.Angle,Is.InRange(-90f,0f),"Gira durante el cambio de cara.");
            yield return Settled(game);yield return null;
            Assert.That(map.Angle,Is.EqualTo(-90).Within(.01f));Assert.That(map.DisplayedFace,Is.EqualTo(1));
            for(int i=0;i<3;i++){game.HardDrop();yield return Settled(game);}
            yield return null;
            Assert.That(map.Angle,Is.EqualTo(-360).Within(.01f),"De D a A sigue girando en el mismo sentido.");
            game.Restart();yield return null;
            Assert.That(map.Angle,Is.EqualTo(0).Within(.01f));Assert.That(map.DisplayedFace,Is.Zero);
        }
    }
}
