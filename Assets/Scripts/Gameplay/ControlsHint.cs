using UnityEngine;
using UnityEngine.UI;
namespace Cubotris.Gameplay
{
    [RequireComponent(typeof(Text))]
    public sealed class ControlsHint : MonoBehaviour
    {
        public const string RingHint = "Cierra una línea que dé la vuelta al cubo";
        private int version = -1;
        private bool? ring;
        private GameController game;
        private void Update()
        {
            if (game == null) game = FindAnyObjectByType<GameController>();
            // En Modo Vuelta se agrega una línea con el objetivo nuevo; en Clásico no aplica.
            bool isRing = game != null && game.Session != null && game.Session.LineRule == LineRuleKind.Vuelta;
            if (version == ControlBindings.Version && ring == isRing) return;
            version = ControlBindings.Version; ring = isRing; var keys = ControlBindings.Current;
            GetComponent<Text>().text = $"{ControlBindings.KeyName(keys[0].primary)} / {ControlBindings.KeyName(keys[1].primary)}  MOVER    {ControlBindings.KeyName(keys[2].primary)}  GIRAR\n"
                + $"{ControlBindings.KeyName(keys[3].primary)}  BAJAR    {ControlBindings.KeyName(keys[4].primary)}  CAÍDA\n"
                + $"{ControlBindings.KeyName(keys[6].primary)}  RESERVA    ESC / {ControlBindings.KeyName(keys[5].primary)}  PAUSA"
                + (isRing ? "\n" + RingHint : "");
        }
    }
}
