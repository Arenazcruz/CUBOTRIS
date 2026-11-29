using Cubotris.Gameplay;
using UnityEditor.SceneManagement;
using UnityEngine;
public static partial class FeatureAuthoring
{
    /// <summary>Aviso de pieza desbloqueada, centrado sobre la parte alta del tablero (x≈600..1050).</summary>
    public static void PieceUnlock()=>Complete(()=>
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");var canvas=GameObject.Find("GameCanvas").transform;Theme(canvas);
        if(canvas.Find("PieceUnlockNotice"))Object.DestroyImmediate(canvas.Find("PieceUnlockNotice").gameObject);
        var text=Label("PieceUnlockNotice",canvas,"",575,30,500,50,28,TextAnchor.MiddleCenter);text.color=Mint;text.enabled=false;
        text.horizontalOverflow=HorizontalWrapMode.Overflow;
        var outline=text.gameObject.AddComponent<UnityEngine.UI.Outline>();outline.effectColor=Dark;outline.effectDistance=new Vector2(2,-2);
        var notice=text.gameObject.AddComponent<PieceUnlockNotice>();notice.game=Object.FindAnyObjectByType<GameController>();notice.text=text;
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    });
}
