using Cubotris.Gameplay;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
public static partial class FeatureAuthoring
{
    /// <summary>Mapa 3×3 del cubo en la esquina del panel de caras (al lado del título "CUATRO CARAS").</summary>
    public static void CubeMap()=>Complete(()=>
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");var canvas=GameObject.Find("GameCanvas").transform;Theme(canvas);
        var panel=canvas.Find("FacesOverview");
        if(panel.Find("CubeMap"))Object.DestroyImmediate(panel.Find("CubeMap").gameObject);
        const float cell=18,size=cell*3;
        var map=Node("CubeMap",panel);Place(map,276,5,size+28,size);
        var view=map.gameObject.AddComponent<CubeMapView>();view.game=Object.FindAnyObjectByType<GameController>();view.transition=Object.FindAnyObjectByType<FaceTransitionView>();
        // El rotor gira alrededor del cubo central.
        var rotor=Node("Rotor",map);rotor.anchorMin=rotor.anchorMax=new Vector2(0,1);rotor.pivot=new Vector2(.5f,.5f);rotor.sizeDelta=new Vector2(size,size);rotor.anchoredPosition=new Vector2(size/2,-size/2);view.rotor=rotor;
        var cube=Square("Cube",rotor,1,1,cell);cube.color=Muted;
        // Desde arriba: A abajo (hacia el jugador), B a la derecha, C arriba y D a la izquierda.
        var spots=new[]{new Vector2Int(1,2),new Vector2Int(2,1),new Vector2Int(1,0),new Vector2Int(0,1)};
        for(int i=0;i<CubotrisSession.FaceCount;i++)
        {
            view.faces[i]=Square("Face"+(char)('A'+i),rotor,spots[i].x,spots[i].y,cell);
            view.labels[i]=Label("Label",view.faces[i].transform,((char)('A'+i)).ToString(),0,0,cell-2,cell-2,13,TextAnchor.MiddleCenter);
            // Pivote al centro para que la letra gire sobre sí misma y se mantenga derecha.
            var r=view.labels[i].rectTransform;r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=new Vector2((cell-2)/2,-(cell-2)/2);
        }
        // La siguiente cara siempre queda a la derecha del mapa: la flecha la señala.
        view.arrow=Label("NextArrow",map,"←",size+2,cell-6,26,cell+12,18,TextAnchor.MiddleCenter);view.arrow.color=Mint;view.arrow.verticalOverflow=VerticalWrapMode.Overflow;
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    });
    private static Image Square(string name,Transform parent,int column,int row,float cell)
    {
        var r=Node(name,parent);Place(r,column*cell+1,row*cell+1,cell-2,cell-2);
        var image=r.gameObject.AddComponent<Image>();image.raycastTarget=false;return image;
    }
}
