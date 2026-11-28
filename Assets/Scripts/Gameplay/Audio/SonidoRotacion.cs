using UnityEngine;
using UnityEngine.SceneManagement;

namespace Cubotris.Gameplay
{
    // Reacciona al evento real: pausa, reserva y cambios de cara no simulan acciones del jugador.
    [RequireComponent(typeof(AudioSource))]
    public sealed class SonidoRotacion : MonoBehaviour
    {
        [SerializeField] private GameController controller;
        [SerializeField] private AudioClip sonidoRotar;
        [SerializeField, Range(0f, 1f)] private float volumen = 0.6f;
        [SerializeField, Range(0f, 0.2f)] private float variacionTono = 0.05f;
        private AudioSource fuente;

        private void Awake()
        {
            fuente = GetComponent<AudioSource>();
            fuente.playOnAwake = false;
            if (GetComponent<AudioVolumeBinding>() == null) gameObject.AddComponent<AudioVolumeBinding>();
            if (controller == null) controller = FindAnyObjectByType<GameController>();
            if (sonidoRotar == null) sonidoRotar = Resources.Load<AudioClip>("Audio/rotar");
        }

        private void OnEnable() { if (controller != null) controller.PieceRotated += Reproducir; }
        private void OnDisable() { if (controller != null) controller.PieceRotated -= Reproducir; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Registrar()
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            SceneManager.sceneLoaded += AlCargarEscena;
            AlCargarEscena(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
        {
            if (FindAnyObjectByType<SonidoRotacion>() != null || FindAnyObjectByType<GameController>() == null) return;
            new GameObject("SonidoRotacion").AddComponent<SonidoRotacion>();
        }

        private void Reproducir()
        {
            if (sonidoRotar == null) return;
            fuente.pitch = 1f + Random.Range(-variacionTono, variacionTono);
            fuente.PlayOneShot(sonidoRotar, volumen);
        }
    }
}
