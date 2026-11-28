using UnityEngine;
using UnityEngine.SceneManagement;

namespace Cubotris.Gameplay
{
    // Reacciona al evento real: pausa, reserva y cambios de cara no simulan acciones del jugador.
    [RequireComponent(typeof(AudioSource))]
    public sealed class SonidoLinea : MonoBehaviour
    {
        [SerializeField] private GameController controller;
        [SerializeField] private AudioClip sonidoLinea;
        [SerializeField, Range(0f, 1f)] private float volumen = 0.8f;
        [SerializeField, Range(0f, 0.3f)] private float subidaTonoPorLinea = 0.08f;
        private AudioSource fuente;

        private void Awake()
        {
            fuente = GetComponent<AudioSource>();
            fuente.playOnAwake = false;
            if (GetComponent<AudioVolumeBinding>() == null) gameObject.AddComponent<AudioVolumeBinding>();
            if (controller == null) controller = FindAnyObjectByType<GameController>();
            if (sonidoLinea == null) sonidoLinea = Resources.Load<AudioClip>("Audio/linea");
        }

        private void OnEnable() { if (controller != null) controller.PiecePlaced += Reproducir; }
        private void OnDisable() { if (controller != null) controller.PiecePlaced -= Reproducir; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Registrar()
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            SceneManager.sceneLoaded += AlCargarEscena;
            AlCargarEscena(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
        {
            if (FindAnyObjectByType<SonidoLinea>() != null || FindAnyObjectByType<GameController>() == null) return;
            new GameObject("SonidoLinea").AddComponent<SonidoLinea>();
        }

        private void Reproducir(int lineas)
        {
            if (lineas <= 0) return;
            if (sonidoLinea == null) return;
            fuente.pitch = 1f + (Mathf.Clamp(lineas, 1, 4) - 1) * subidaTonoPorLinea;
            fuente.PlayOneShot(sonidoLinea, volumen);
        }
    }
}
