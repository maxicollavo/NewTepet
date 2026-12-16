using UnityEngine;
using UnityEditor;
using System.Text;
using System.Linq;

public static class DumpMallaEsfera
{
    [MenuItem("Tepet/aa Dump malla esfera")]
    static void Dump()
    {
        var rs = Object.FindObjectsByType<RotateSphere>(FindObjectsInactive.Include, FindObjectsSortMode.None).First();
        var mf = rs.transform.GetChild(0).GetComponent<MeshFilter>();
        var m = mf.sharedMesh;
        var sb = new StringBuilder();
        sb.AppendLine("mesh " + m.name + " v=" + m.vertexCount + " sub=" + m.subMeshCount + " path=" + AssetDatabase.GetAssetPath(m) + " readable=" + m.isReadable);
        var v = m.vertices; var uv = m.uv;
        for (int i = 0; i < v.Length; i++) sb.AppendLine("v " + v[i].x.ToString("F5") + " " + v[i].y.ToString("F5") + " " + v[i].z.ToString("F5") + " " + uv[i].x.ToString("F5") + " " + uv[i].y.ToString("F5"));
        for (int s = 0; s < m.subMeshCount; s++) { var t = m.GetTriangles(s); for (int i = 0; i < t.Length; i += 3) sb.AppendLine("f " + s + " " + t[i] + " " + t[i + 1] + " " + t[i + 2]); }
        System.IO.File.WriteAllText("ver_malla.txt", sb.ToString());
        Debug.Log("[Malla] ok " + m.vertexCount);
    }
}
