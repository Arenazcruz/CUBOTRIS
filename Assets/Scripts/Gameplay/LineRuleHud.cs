using UnityEngine;
using UnityEngine.UI;
namespace Cubotris.Gameplay
{
    /// <summary>Adapta el HUD a la regla de la partida: en Modo Vuelta se cuentan vueltas y no hay bonus de 4 caras.</summary>
    public sealed class LineRuleHud : MonoBehaviour
    {
        public GameController game;
        public Text linesLabel;
        public GameObject rotationBonusPanel;
        private void LateUpdate()
        {
            var session=game.Session;if(session==null)return;
            bool ring=session.LineRule==LineRuleKind.Vuelta;
            linesLabel.text=ring?"VUELTAS\nCERRADAS":"LÍNEAS\nELIMINADAS";
            // El bonus de 4 caras está apagado en Vuelta (cada vuelta ya pasa por las 4 caras).
            if(rotationBonusPanel.activeSelf==ring)rotationBonusPanel.SetActive(!ring);
        }
    }
}
