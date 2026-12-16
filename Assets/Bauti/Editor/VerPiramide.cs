using UnityEngine;
using UnityEditor;
using System.Text;

public static class VerPiramide
{
    static string Ruta(Transform t) { string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    static string V(Vector3 v) => v.x.ToString("F3") + "," + v.y.ToString("F3") + "," + v.z.ToString("F3");
    [MenuItem("Tepet/aa Ver piramide")]
    static void Ver()
    {
        var sb = new StringBuilder();
        sb.AppendLine("playing=" + Application.isPlaying + " t=" + Time.time);
        foreach (var pa in Object.FindObjectsByType<PyramidAnimations>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var t = pa.transform;
            sb.AppendLine("PIRAMIDE " + Ruta(t) + " act=" + t.gameObject.activeInHierarchy + " lp=" + V(t.localPosition) + " lr=" + V(t.localEulerAngles) + " ls=" + V(t.localScale) + " initial=" + V(pa.initialLocalPosition));
            for (var p = t.parent; p; p = p.parent) sb.AppendLine("  padre " + p.name + " lp=" + V(p.localPosition) + " lr=" + V(p.localEulerAngles) + " act=" + p.gameObject.activeSelf);
            var a = t.GetComponent<Animator>();
            if (a && a.runtimeAnimatorController)
            {
                sb.AppendLine("  animator " + a.runtimeAnimatorController.name + " en=" + a.enabled + " applyRoot=" + a.applyRootMotion);
                foreach (var c in a.runtimeAnimatorController.animationClips)
                {
                    sb.AppendLine("   clip " + c.name + " len=" + c.length + " loop=" + c.isLooping);
                    foreach (var b in AnimationUtility.GetCurveBindings(c))
                    {
                        var cu = AnimationUtility.GetEditorCurve(c, b);
                        sb.AppendLine("     '" + b.path + "' " + b.propertyName + " v0=" + cu.keys[0].value.ToString("F3") + " vEnd=" + cu.keys[cu.length - 1].value.ToString("F3") + " keys=" + cu.length);
                    }
                }
            }
            foreach (Transform h in t) sb.AppendLine("  hijo " + h.name + " lp=" + V(h.localPosition) + " act=" + h.gameObject.activeSelf);
        }
        // camaras de puzzle de jeroglificos
        foreach (var tm in Object.FindObjectsByType<TrackerManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var cam = new SerializedObject(tm).FindProperty("CM_PuzzleCamera").objectReferenceValue as GameObject;
            sb.AppendLine("TRACKER " + Ruta(tm.transform) + " cam=" + (cam ? Ruta(cam.transform) : "null"));
        }
        System.IO.File.WriteAllText(Application.isPlaying ? "ver_piramide_play.txt" : "ver_piramide.txt", sb.ToString());
        Debug.Log("[Piramide] listo");
    }
}
