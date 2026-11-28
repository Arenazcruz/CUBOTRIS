using UnityEngine;
using UnityEngine.SceneManagement;

namespace Cubotris.Gameplay
{
    // Adaptación del aporte de Jona: escucha al controlador actual, sin recuperar el Board antiguo.
    [RequireComponent(typeof(AudioSource))]
    public sealed class SonidoCaida : MonoBehaviour
    {
        [SerializeField] private GameController controller;
        [SerializeField] private AudioClip sonidoCaida;
        [SerializeField, Range(0f, 1f)] private float volumen = 0.8f;
        [SerializeField, Range(0f, 0.3f)] private float variacionTono = 0.1f;
        private AudioSource fuente;

        private void Awake()
        {
            fuente = GetComponent<AudioSource>();
            fuente.playOnAwake = false;
            if (GetComponent<AudioVolumeBinding>() == null) gameObject.AddComponent<AudioVolumeBinding>();
            if (controller == null) controller = FindAnyObjectByType<GameController>();
            if (sonidoCaida == null) sonidoCaida = Resources.Load<AudioClip>("Audio/caida");
        }

        private void OnEnable() { if (controller != null) controller.PiecePlaced += ReproducirCaida; }
        private void OnDisable() { if (controller != null) controller.PiecePlaced -= ReproducirCaida; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Registrar()
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            SceneManager.sceneLoaded += AlCargarEscena;
            AlCargarEscena(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
        {
            if (FindAnyObjectByType<SonidoCaida>() != null || FindAnyObjectByType<GameController>() == null) return;
            new GameObject("SonidoCaida").AddComponent<SonidoCaida>();
        }

        private void ReproducirCaida(int lineas)
        {
            if (sonidoCaida == null) return;
            fuente.pitch = 1f + Random.Range(-variacionTono, variacionTono);
            fuente.PlayOneShot(sonidoCaida, volumen);
        }
    }
}
