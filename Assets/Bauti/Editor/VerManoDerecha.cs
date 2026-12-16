using UnityEngine;
using UnityEditor;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using System.Reflection;
using System.Text;

public static class VerManoDerecha
{
    [MenuItem("Tepet/aa Ver mano derecha")]
    static void Ver()
    {
        var sb = new StringBuilder();
        var hm = Object.FindObjectOfType<HandsManager>(true);
        var f = BindingFlags.NonPublic | BindingFlags.Instance;
        var right = (Transform)typeof(HandsManager).GetField("rightArm", f).GetValue(hm);
        var left = (Transform)typeof(HandsManager).GetField("leftArm", f).GetValue(hm);
        sb.AppendLine("playing=" + Application.isPlaying + " t=" + Time.time);
        sb.AppendLine("right=" + Ruta(right) + "  left=" + Ruta(left));
        for (var p = right.parent; p; p = p.parent)
            sb.AppendLine("PADRE " + Ruta(p) + " lp=" + V(p.localPosition) + " lr=" + V(p.localEulerAngles) + " ls=" + V(p.localScale));
        Arbol(right, sb, 0);
        foreach (var a in Object.FindObjectsOfType<Animator>(true))
        {
            if (!(right.IsChildOf(a.transform) || a.transform.IsChildOf(right))) continue;
            sb.AppendLine("ANIMATOR " + Ruta(a.transform) + " enabled=" + a.enabled + " ctrl=" + (a.runtimeAnimatorController ? a.runtimeAnimatorController.name : "null") + " applyRoot=" + a.applyRootMotion);
            if (a.runtimeAnimatorController)
                foreach (var c in a.runtimeAnimatorController.animationClips)
                {
                    sb.AppendLine("  clip " + c.name + " len=" + c.length);
                    foreach (var b in AnimationUtility.GetCurveBindings(c))
                    {
                        var curve = AnimationUtility.GetEditorCurve(c, b);
                        sb.AppendLine("    " + b.path + " " + b.propertyName + " v0=" + curve.keys[0].value + " vEnd=" + curve.keys[curve.length - 1].value);
                    }
                }
        }
        foreach (var d in Object.FindObjectsOfType<PlayableDirector>(true))
        {
            var tl = d.playableAsset as TimelineAsset; if (!tl) continue;
            foreach (var tr in tl.GetOutputTracks())
            {
                var bind = d.GetGenericBinding(tr);
                Transform bt = bind is Component cc ? cc.transform : bind is GameObject go ? go.transform : null;
                if (!bt) continue;
                if (right.IsChildOf(bt) || bt.IsChildOf(right) || bt == right)
                {
                    sb.AppendLine("TIMELINE " + d.name + "/" + tl.name + " track " + tr.name + " -> " + Ruta(bt));
                    foreach (var clip in tr.GetClips())
                    {
                        sb.AppendLine("  tclip " + clip.displayName + " start=" + clip.start + " dur=" + clip.duration);
                        var ac = clip.animationClip;
                        if (ac) foreach (var b in AnimationUtility.GetCurveBindings(ac)) { var curve = AnimationUtility.GetEditorCurve(ac, b); sb.AppendLine("    " + b.path + " " + b.propertyName + " v0=" + curve.keys[0].value + " vEnd=" + curve.keys[curve.length - 1].value); }
                    }
                    if (tr is AnimationTrack at && at.infiniteClip) { sb.AppendLine("  infiniteClip " + at.infiniteClip.name + " len=" + at.infiniteClip.length + " post=" + d.extrapolationMode); foreach (var b in AnimationUtility.GetCurveBindings(at.infiniteClip)) { var curve = AnimationUtility.GetEditorCurve(at.infiniteClip, b); sb.AppendLine("    " + b.path + " " + b.propertyName + " keys=" + curve.length + " v0=" + curve.keys[0].value + " vEnd=" + curve.keys[curve.length - 1].value + " tEnd=" + curve.keys[curve.length-1].time); } }
                }
            }
        }
        string file = Application.isPlaying ? "ver_mano_play.txt" : "ver_mano_edit.txt";
        System.IO.File.WriteAllText(file, sb.ToString());
        Debug.Log("[Mano] escrito " + file);
    }

    static void Arbol(Transform t, StringBuilder sb, int n)
    {
        sb.AppendLine(new string(' ', n * 2) + t.name + " lp=" + V(t.localPosition) + " lr=" + V(t.localEulerAngles) + " ls=" + V(t.localScale) + " act=" + t.gameObject.activeSelf);
        foreach (var c in t.GetComponents<MonoBehaviour>()) if (c) sb.AppendLine(new string(' ', n * 2) + "  [" + c.GetType().Name + " en=" + c.enabled + "]");
        foreach (Transform c in t) Arbol(c, sb, n + 1);
    }
    static string V(Vector3 v) => v.x.ToString("F4") + "," + v.y.ToString("F4") + "," + v.z.ToString("F4");
    static string Ruta(Transform t) { if (!t) return "null"; string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
}
