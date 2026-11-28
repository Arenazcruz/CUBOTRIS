using System.Linq;
using Cubotris.Gameplay;
using Cubotris.UI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
public static partial class FeatureAuthoring
{
    /// <summary>Selector "MODO: VUELTA / CLÁSICO" en el menú y HUD adaptado a la regla de la partida.</summary>
    public static void LineRuleMode()=>Complete(()=>
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        var canvas=GameObject.Find("Canvas").transform;Theme(canvas);var menu=Object.FindAnyObjectByType<MainMenuController>();
        var parent=canvas.Find("MenuButtons");if(parent.Find("LineRuleButton"))Object.DestroyImmediate(parent.Find("LineRuleButton").gameObject);
        var toggle=Button("LineRuleButton",parent,"MODO: "+GameSelection.LineRuleLabel(LineRuleKind.Vuelta),248,480,520,80,menu.ToggleLineRule);
        menu.lineRuleText=toggle.GetComponentInChildren<Text>();
        // Mismo orden visual que la navegación del menú.
        toggle.transform.SetSiblingIndex(parent.Find("ModeButton").GetSiblingIndex());
        RelayoutMainMenu(canvas);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);

        scene=EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
        var gameCanvas=GameObject.Find("GameCanvas").transform;
        var label=gameCanvas.GetComponentsInChildren<Text>(true).First(t=>t.name=="LinesLabel");
        var hud=label.GetComponent<LineRuleHud>();if(hud==null)hud=label.gameObject.AddComponent<LineRuleHud>();
        hud.game=Object.FindAnyObjectByType<GameController>();hud.linesLabel=label;hud.rotationBonusPanel=gameCanvas.Find("RotationBonusPanel").gameObject;
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    });
}
