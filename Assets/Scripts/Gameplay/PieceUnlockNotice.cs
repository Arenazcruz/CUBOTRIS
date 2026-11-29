using System.Linq;
using UnityEngine;
using UnityEngine.UI;
namespace Cubotris.Gameplay
{
    /// <summary>Muestra "¡PIEZA NUEVA: PUENTE!" unos segundos cada vez que la bolsa desbloquea piezas.</summary>
    public sealed class PieceUnlockNotice : MonoBehaviour
    {
        public GameController game;
        public Text text;
        [SerializeField, Min(.5f)] private float seconds = 2.5f;
        private PieceBag bag;
        private int shownVersion;
        private float left;

        private void LateUpdate()
        {
            var current = game != null && game.Session != null ? game.Session.Bag : null;
            // Partida nueva: lo desbloqueado antes no se anuncia otra vez.
            if (current != bag) { bag = current; shownVersion = bag?.UnlockVersion ?? 0; left = 0; }
            if (bag != null && bag.UnlockVersion != shownVersion)
            {
                shownVersion = bag.UnlockVersion;
                var names = bag.LastUnlocked.Select(PieceBag.Label).ToArray();
                string list = names.Length > 1 ? string.Join(", ", names.Take(names.Length - 1)) + " Y " + names[names.Length - 1] : names[0];
                text.text = (names.Length > 1 ? "¡PIEZAS NUEVAS: " : "¡PIEZA NUEVA: ") + list + "!";
                left = seconds;
            }
            if (left > 0) left -= Time.deltaTime; // se congela en pausa, igual que la partida
            text.enabled = left > 0;
        }
    }
}
