using UnityEngine;
using UnityEditor;

public static class PiramideCercaMano
{
    // Corre la animacion IdleOnRead (la que usa la piramide al entrar a un jeroglifico)
    // para que flote al lado de la mano, cerca de su posicion normal.
    static readonly Vector3 destino = new Vector3(-0.224f, 0.08f, 0.64f);

    [MenuItem("Tepet/aa Piramide cerca de la mano")]
    static void Mover()
    {
        foreach (var pa in Object.FindObjectsByType<PyramidAnimations>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var a = pa.GetComponent<Animator>();
            if (!a || !a.runtimeAnimatorController) continue;
            foreach (var c in a.runtimeAnimatorController.animationClips)
            {
                if (c.name != "IdleOnRead") continue;
                Undo.RecordObject(c, "piramide");
                string[] ejes = { "x", "y", "z" };
                for (int i = 0; i < 3; i++)
                {
                    var b = EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalPosition." + ejes[i]);
                    var cu = AnimationUtility.GetEditorCurve(c, b);
                    if (cu == null) continue;
                    float delta = destino[i] - cu.keys[0].value;
                    var keys = cu.keys;
                    for (int k = 0; k < keys.Length; k++) keys[k].value += delta;
                    cu.keys = keys;
                    AnimationUtility.SetEditorCurve(c, b, cu);
                    Debug.Log("[Piramide] eje " + ejes[i] + " corrido " + delta.ToString("F3"));
                }
                EditorUtility.SetDirty(c);
                AssetDatabase.SaveAssets();
                Debug.Log("[Piramide] IdleOnRead ahora en " + destino + " (" + AssetDatabase.GetAssetPath(c) + ")");
            }
        }
    }

    // Acomoda la piramide a mano (Transform, en modo edicion) y corre este menu:
    // copia esa posicion a la animacion IdleOnRead, que es la que manda en el juego.
    [MenuItem("Tepet/aa Piramide: usar posicion actual del Transform")]
    static void UsarActual()
    {
        foreach (var pa in Object.FindObjectsByType<PyramidAnimations>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var a = pa.GetComponent<Animator>();
            if (!a || !a.runtimeAnimatorController) continue;
            Vector3 d = pa.transform.localPosition;
            foreach (var c in a.runtimeAnimatorController.animationClips)
            {
                if (c.name != "IdleOnRead") continue;
                Undo.RecordObject(c, "piramide");
                string[] ejes = { "x", "y", "z" };
                for (int i = 0; i < 3; i++)
                {
                    var b = EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalPosition." + ejes[i]);
                    var cu = AnimationUtility.GetEditorCurve(c, b);
                    if (cu == null) continue;
                    float delta = d[i] - cu.keys[0].value;
                    var keys = cu.keys;
                    for (int k = 0; k < keys.Length; k++) keys[k].value += delta;
                    cu.keys = keys;
                    AnimationUtility.SetEditorCurve(c, b, cu);
                }
                EditorUtility.SetDirty(c);
                AssetDatabase.SaveAssets();
                Debug.Log("[Piramide] IdleOnRead ahora en " + d.ToString("F3"));
            }
        }
    }
}
