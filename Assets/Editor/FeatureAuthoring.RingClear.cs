using Cubotris.Gameplay;
using UnityEditor.SceneManagement;
using UnityEngine;
public static partial class FeatureAuthoring
{
    /// <summary>Animación de vuelta cerrada. Va en su propio objeto: el tablero se copia en cada giro y no debe llevar scripts extra.</summary>
    public static void RingClear()=>Complete(()=>
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
        var old=GameObject.Find("RingClearAnimation");if(old!=null)Object.DestroyImmediate(old);
        var view=new GameObject("RingClearAnimation").AddComponent<RingClearView>();
        view.game=Object.FindAnyObjectByType<GameController>();view.transition=Object.FindAnyObjectByType<FaceTransitionView>();
        view.board=Object.FindAnyObjectByType<BoardView>().transform;view.strip=Object.FindAnyObjectByType<RingStripView>();
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    });
}
