using Cubotris.Gameplay;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
public static partial class FeatureAuthoring
{
    /// <summary>Cinta del anillo debajo del tablero (el tablero ocupa x≈600..1050 y termina en y≈990).</summary>
    public static void RingStrip()=>Complete(()=>
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");var canvas=GameObject.Find("GameCanvas").transform;Theme(canvas);
        if(canvas.Find("RingStripPanel"))Object.DestroyImmediate(canvas.Find("RingStripPanel").gameObject);
        var panel=Node("RingStripPanel",canvas);Place(panel,590,1004,530,70);panel.SetSiblingIndex(canvas.Find("GameInfoPanel").GetSiblingIndex());
        var image=panel.gameObject.AddComponent<Image>();image.sprite=panelSprite;image.type=Image.Type.Sliced;image.color=Dark;image.raycastTarget=false;
        var group=panel.gameObject.AddComponent<CanvasGroup>();group.interactable=false;group.blocksRaycasts=false;
        var strip=Node("Strip",panel);Place(strip,10,6,450,58);
        var view=strip.gameObject.AddComponent<RingStripView>();view.raycastTarget=false;view.game=Object.FindAnyObjectByType<GameController>();view.group=group;
        for(int i=0;i<4;i++)Label("Face"+(char)('A'+i),strip,((char)('A'+i)).ToString(),i*112.5f+4,0,30,22,16).color=Muted;
        view.progressText=Label("Progress",panel,"0/40",462,0,66,70,22,TextAnchor.MiddleCenter);view.progressText.color=Mint;
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    });
}
