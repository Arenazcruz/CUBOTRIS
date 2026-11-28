using System.Collections;
using System.Linq;
using Cubotris.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Cubotris.Tests
{
    public sealed partial class GameIntegrationTests
    {
        [UnityTest]
        public IEnumerator MusicAndEffectsSlidersControlTheirSourcesAndSurviveSceneChanges()
        {
            bool hadMusic = PlayerPrefs.HasKey(AudioVolumes.MusicKey), hadEffects = PlayerPrefs.HasKey(AudioVolumes.EffectsKey);
            int oldMusic = PlayerPrefs.GetInt(AudioVolumes.MusicKey), oldEffects = PlayerPrefs.GetInt(AudioVolumes.EffectsKey);
            try
            {
                yield return SceneManager.LoadSceneAsync("MainMenu"); yield return null;
                GameObject.Find("Canvas/MenuButtons/OptionsButton").GetComponent<Button>().onClick.Invoke(); yield return null;
                var music = GameObject.Find("Audio Source").GetComponent<AudioSource>();
                Assert.That(music.clip, Is.Not.Null); Assert.That(music.loop, Is.True);
                var musicSlider = GameObject.Find("Canvas/OptionsPanel/PanelBackground/MusicVolume/Slider").GetComponent<Slider>();
                foreach (int percent in new[] { 0, 25, 70, 100 })
                {
                    musicSlider.value = percent;
                    Assert.That(music.volume, Is.EqualTo(percent / 100f).Within(.001f));
                }
                musicSlider.value = 25;
                GameObject.Find("Canvas/OptionsPanel/PanelBackground/EffectsVolume/Slider").GetComponent<Slider>().value = 40;
                Assert.That(music.volume, Is.EqualTo(.25f).Within(.001f), "Effects must not change music");
                yield return SceneManager.LoadSceneAsync("Game"); yield return null;
                var sounds = new[] { GameObject.Find("SonidoLinea"), GameObject.Find("SonidoRotacion"), GameObject.Find("SonidoCaida") };
                foreach (var sound in sounds)
                {
                    Assert.That(sound, Is.Not.Null);
                    Assert.That(sound.GetComponent<AudioSource>().volume, Is.EqualTo(.4f).Within(.001f));
                }
                foreach (string resource in new[] { "linea", "rotar", "caida" })
                    Assert.That(Resources.Load<AudioClip>("Audio/" + resource).samples, Is.GreaterThan(0));
                yield return Tap(Key.Escape);
                ButtonAt("PausePanel/PanelBackground/OptionsButton").onClick.Invoke(); yield return null;
                GameObject.Find("GameCanvas/PauseOptionsPanel/PanelBackground/EffectsVolume/Slider").GetComponent<Slider>().value = 0;
                foreach (var sound in sounds) Assert.That(sound.GetComponent<AudioSource>().volume, Is.Zero);
                yield return SceneManager.LoadSceneAsync("MainMenu"); yield return null;
                Assert.That(GameObject.Find("Audio Source").GetComponent<AudioSource>().volume, Is.EqualTo(.25f).Within(.001f));
            }
            finally
            {
                AudioVolumes.Save(AudioVolumes.MusicKey, hadMusic ? oldMusic : AudioVolumes.DefaultMusic);
                AudioVolumes.Save(AudioVolumes.EffectsKey, hadEffects ? oldEffects : AudioVolumes.DefaultEffects);
                if (!hadMusic) PlayerPrefs.DeleteKey(AudioVolumes.MusicKey);
                if (!hadEffects) PlayerPrefs.DeleteKey(AudioVolumes.EffectsKey);
                PlayerPrefs.Save();
            }
        }

        [UnityTest]
        public IEnumerator SoundEventsOccurOnceForAcceptedActionsAndNeverForHoldPauseOrRestart()
        {
            var game = Object.FindAnyObjectByType<GameController>();
            int turns = 0, placements = 0, lines = 0;
            game.PieceRotated += () => turns++;
            game.PiecePlaced += cleared => { placements++; lines += cleared; };
            game.Rotate(); Assert.That(turns, Is.EqualTo(1));
            game.Hold(); Assert.That(turns, Is.EqualTo(1)); Assert.That(placements, Is.Zero);
            yield return null; yield return null;
            game.Model.Board.TryLock(TetrominoType.I, Enumerable.Range(0, 10).Select(x => new Vector2Int(x, 0)).ToArray());
            game.HardDrop(); game.HardDrop(); game.Rotate();
            Assert.That(placements, Is.EqualTo(1)); Assert.That(lines, Is.EqualTo(1)); Assert.That(turns, Is.EqualTo(1));
            game.SetPaused(true); game.Rotate(); game.HardDrop();
            Assert.That(turns, Is.EqualTo(1)); Assert.That(placements, Is.EqualTo(1));
            game.SetPaused(false); yield return Settled(game);
            game.Restart(); yield return null;
            Assert.That(turns, Is.EqualTo(1)); Assert.That(placements, Is.EqualTo(1));
            Assert.That(Object.FindObjectsByType<SonidoLinea>().Length, Is.EqualTo(1));
            Assert.That(Object.FindObjectsByType<SonidoRotacion>().Length, Is.EqualTo(1));
            Assert.That(Object.FindObjectsByType<SonidoCaida>().Length, Is.EqualTo(1));
            yield return LoseGame(game);
            int afterLoss = placements, turnsAfterLoss = turns;
            game.Rotate(); game.HardDrop(); game.Hold();
            Assert.That(placements, Is.EqualTo(afterLoss)); Assert.That(turns, Is.EqualTo(turnsAfterLoss));
        }

        [UnityTest]
        public IEnumerator FlipPausesAndSurvivesFaceChangesButRestartRestoresTheBoard()
        {
            var game = Object.FindAnyObjectByType<GameController>();
            var board = Object.FindAnyObjectByType<BoardView>();
            var transition = Object.FindAnyObjectByType<FaceTransitionView>();
            var origin = board.transform.localPosition; var rotation = board.transform.localRotation;
            game.Session.AdvanceActiveTime(10.01);
            yield return null; yield return null;
            Assert.That(transition.IsFlipping, Is.True);
            game.SetPaused(true);
            var pausedPosition = board.transform.localPosition; var pausedRotation = board.transform.localRotation;
            yield return new WaitForSecondsRealtime(.2f);
            Assert.That(board.transform.localPosition, Is.EqualTo(pausedPosition)); Assert.That(board.transform.localRotation, Is.EqualTo(pausedRotation));
            game.SetPaused(false); yield return new WaitForSeconds(.7f);
            Assert.That(game.IsBoardUpsideDown, Is.True); Assert.That(transition.IsFlipping, Is.False);
            int beforeX = game.Model.Active.Position.x;
            game.Move(-1); Assert.That(game.Model.Active.Position.x, Is.EqualTo(beforeX - 1));
            game.HardDrop(); yield return Settled(game);
            Assert.That(game.IsBoardUpsideDown, Is.True); Assert.That(GameObject.Find("OutgoingFace"), Is.Null);
            Assert.That(Object.FindObjectsByType<BoardView>().Length, Is.EqualTo(1));
            game.Restart(); yield return null;
            Assert.That(game.IsBoardUpsideDown, Is.False); Assert.That(transition.IsFlipping, Is.False);
            Assert.That(board.transform.localPosition, Is.EqualTo(origin)); Assert.That(Quaternion.Angle(board.transform.localRotation, rotation), Is.LessThan(.01f));
        }

        [UnityTest]
        public IEnumerator ContinueRestoresUpsideDownOrientationWhilePaused()
        {
            var game = Object.FindAnyObjectByType<GameController>();
            game.Session.AdvanceActiveTime(11); game.SetPaused(true);
            Assert.That(GameSave.Store.TrySave(game.Session, out var error), Is.True, error);
            Assert.That(GameSave.Store.TryLoad(out var resumed, out error), Is.True, error);
            game.MarkSaved(); GameSave.ResumeSession = resumed;
            yield return SceneManager.LoadSceneAsync("Game"); yield return null;
            game = Object.FindAnyObjectByType<GameController>();
            Assert.That(game.IsPaused, Is.True); Assert.That(Time.timeScale, Is.Zero);
            Assert.That(game.IsBoardUpsideDown, Is.True);
            var board = Object.FindAnyObjectByType<BoardView>();
            Assert.That(Quaternion.Angle(board.transform.localRotation, Quaternion.Euler(180, 0, 0)), Is.LessThan(.01f));
            Assert.That(game.Session.RunId, Is.EqualTo(resumed.RunId));
        }

        [UnityTest]
        public IEnumerator TurningCubeStaysInsideTheBoardAreaWithoutCoveringTheHud()
        {
            var game = Object.FindAnyObjectByType<GameController>();
            var board = Object.FindAnyObjectByType<BoardView>();
            var transition = Object.FindAnyObjectByType<FaceTransitionView>();
            var bounds = board.GetComponentsInChildren<SpriteRenderer>().Where(r => r.enabled).Select(r => r.bounds).ToArray();
            float left = bounds.Min(b => b.min.x), right = bounds.Max(b => b.max.x);
            game.HardDrop(); game.enabled = false;
            for (int step = 0; step < 12; step++)
            {
                transition.Advance(transition.Duration / 12f);
                var visible = board.GetComponentsInChildren<SpriteRenderer>().Where(r => r.enabled);
                var outgoing = GameObject.Find("OutgoingFace");
                if (outgoing != null) visible = visible.Concat(outgoing.GetComponentsInChildren<SpriteRenderer>().Where(r => r.enabled));
                foreach (var renderer in visible)
                {
                    Assert.That(renderer.bounds.min.x, Is.GreaterThanOrEqualTo(left - .06f), renderer.name);
                    Assert.That(renderer.bounds.max.x, Is.LessThanOrEqualTo(right + .06f), renderer.name);
                }
                yield return null;
            }
            game.enabled = true;
        }

        [UnityTest, Category("Visual")]
        public IEnumerator CaptureIntegratedCubeTurnAndFlipAtBothResolutions()
        {
            var game = Object.FindAnyObjectByType<GameController>();
            var transition = Object.FindAnyObjectByType<FaceTransitionView>();
            game.HardDrop(); game.enabled = false;
            transition.Advance(transition.Duration * .35f); yield return CaptureViews("repair-cube-turn");
            transition.Advance(transition.Duration); transition.Flip(); transition.TickFlip(1.5f);
            yield return CaptureViews("repair-upside-down");
            game.enabled = true; game.Restart(); yield return null;
        }
    }
}
