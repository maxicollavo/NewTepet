using UnityEditor;
using UnityEngine;

public static class RenombrarUIJarron
{
    // El archivo UIJarronNivel.cs tiene la clase HandVaseUIVisual: Unity necesita que se llamen igual.
    // MoveAsset mantiene el GUID, asi que la escena no pierde la referencia.
    [MenuItem("Tepet/Vasijas/Renombrar UI a HandVaseUIVisual")]
    static void Renombrar()
    {
        string err = AssetDatabase.MoveAsset("Assets/Bauti/UIJarronNivel.cs", "Assets/Bauti/HandVaseUIVisual.cs");
        Debug.Log(string.IsNullOrEmpty(err) ? "UI renombrada a HandVaseUIVisual.cs" : "Error: " + err);
        AssetDatabase.Refresh();
    }
}
