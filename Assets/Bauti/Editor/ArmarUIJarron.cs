using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class ArmarUIJarron
{
    const string CARPETA = "Assets/Art/2D/UI JARRONES";

    [MenuItem("Tepet/Vasijas/Armar UI de nivel de arena")]
    static void Armar()
    {
        var sprites = new Sprite[5];
        for (int i = 0; i < 5; i++)
        {
            string p = CARPETA + "/JarronUI_" + i + ".png";
            var ti = AssetImporter.GetAtPath(p) as TextureImporter;
            if (ti == null) { Debug.LogError("Falta " + p); return; }
            if (ti.textureType != TextureImporterType.Sprite)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.SaveAndReimport();
            }
            sprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>(p);
        }

        var viejo = GameObject.Find("UIJarron");
        if (viejo != null) Undo.DestroyObjectImmediate(viejo);

        var go = new GameObject("UIJarron", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(go, "UI Jarron");
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        go.GetComponent<GraphicRaycaster>().enabled = false;

        var img = new GameObject("NivelArena", typeof(RectTransform), typeof(Image));
        img.transform.SetParent(go.transform, false);
        var rt = img.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 0f);
        rt.anchoredPosition = new Vector2(-60f, 60f);
        rt.sizeDelta = new Vector2(150f, 222f);
        var image = img.GetComponent<Image>();
        image.sprite = sprites[0];
        image.preserveAspect = true;
        image.raycastTarget = false;

        var comp = go.AddComponent<HandVaseUIVisual>();
        var so = new SerializedObject(comp);
        so.FindProperty("imagen").objectReferenceValue = image;
        var arr = so.FindProperty("niveles");
        arr.arraySize = 5;
        for (int i = 0; i < 5; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(go.scene);
        EditorSceneManager.SaveScene(go.scene);
        Selection.activeGameObject = go;
        Debug.Log("UI de jarron armada");
    }
}
