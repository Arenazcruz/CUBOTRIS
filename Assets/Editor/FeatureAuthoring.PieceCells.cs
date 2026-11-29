using Cubotris.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static partial class FeatureAuthoring
{
    /// <summary>Deja MaxCells bloques en la siguiente pieza, el fantasma y la reserva (las vistas ocultan los que sobran).</summary>
    public static void PieceCells()=>Complete(()=>
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
        Grow(Object.FindAnyObjectByType<GameHudView>(),"nextBlocks","Block");
        Grow(Object.FindAnyObjectByType<BoardView>(),"ghostBlocks","GhostBlock");
        Grow(Object.FindAnyObjectByType<HoldView>(),"blocks","Block");
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    });
    // Copia el último bloque de la lista hasta llegar a MaxCells, con el mismo padre y estilo.
    private static void Grow(Component owner,string field,string prefix)
    {
        var serialized=new SerializedObject(owner);var list=serialized.FindProperty(field);
        var last=(Component)list.GetArrayElementAtIndex(list.arraySize-1).objectReferenceValue;
        // Sigue la numeración del último (la vista previa empieza en Block1 y la reserva en Block0).
        int number=int.Parse(System.Text.RegularExpressions.Regex.Match(last.name,@"\d+$").Value);
        while(list.arraySize<TetrominoData.MaxCells)
        {
            var copy=Object.Instantiate(last.gameObject,last.transform.parent);copy.name=prefix+(++number);
            list.arraySize++;list.GetArrayElementAtIndex(list.arraySize-1).objectReferenceValue=copy.GetComponent(last.GetType());
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
