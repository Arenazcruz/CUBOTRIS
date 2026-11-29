using UnityEngine;
using UnityEngine.UI;
namespace Cubotris.Gameplay
{
    /// <summary>
    /// Mapa 3×3 visto desde arriba: el centro es el cubo y los lados son las caras A, B, C, D.
    /// La cara activa queda siempre abajo (hacia el jugador) y la siguiente a la derecha, con flecha.
    /// Gira 90° en sincronía con FaceTransitionView cada vez que cambia la cara.
    /// </summary>
    public sealed class CubeMapView : MonoBehaviour
    {
        public GameController game;
        public FaceTransitionView transition;
        public RectTransform rotor;
        public Image[] faces=new Image[CubotrisSession.FaceCount];
        public Text[] labels=new Text[CubotrisSession.FaceCount];
        public Text arrow;
        [SerializeField,Range(0f,1f)] private float idleOpacity=.28f;
        private CubotrisSession session;
        private int face=-1,turns;
        private float from,to;
        public float Angle { get; private set; }
        public int DisplayedFace => face;

        private void LateUpdate()
        {
            var current=game!=null?game.Session:null;if(current==null)return;
            int active=current.ActiveFace;
            if(current!=session || active!=face)
            {
                // Avanzar una cara gira el mapa 90° a la derecha (el cubo gira a la izquierda).
                // Cualquier otro cambio (reinicio, partida cargada) se coloca sin animación.
                bool step=current==session && active==(face+1)%CubotrisSession.FaceCount;
                turns=step?turns+1:active;from=step?to:-90f*active;to=-90f*turns;
                session=current;face=active;Refresh();
            }
            // Mientras dura el cambio de cara se interpola con su mismo progreso; luego queda fijo.
            float t=transition!=null && transition.IsPlaying?Mathf.SmoothStep(0,1,transition.Progress):1;
            Angle=Mathf.Lerp(from,to,t);
            rotor.localRotation=Quaternion.Euler(0,0,Angle);
            foreach(var label in labels)label.rectTransform.localRotation=Quaternion.Euler(0,0,-Angle); // letras siempre derechas
        }

        private void Refresh()
        {
            int next=(face+1)%CubotrisSession.FaceCount;
            for(int i=0;i<faces.Length;i++)
            {
                Color c=transition!=null?transition.FaceColor(i):Color.white;
                c.a=i==face?1:i==next && !session.IsPractice?.65f:idleOpacity;
                faces[i].color=c;
                labels[i].color=i==face?new Color(.06f,.10f,.15f):Color.white;
            }
            // En práctica la cara no cambia: no hay "siguiente".
            if(arrow!=null)arrow.enabled=!session.IsPractice;
        }
    }
}
