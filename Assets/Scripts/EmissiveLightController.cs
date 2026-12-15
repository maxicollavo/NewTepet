using UnityEngine;

public class EmissiveLightController : MonoBehaviour
{
    public Renderer targetRenderer;
    public Light controlledLight;
    private Material shaderGraphMaterial;

    public float frequency = 1f;
    public float threshold = 0.5f;

    void Start()
    {
        Material[] materials = targetRenderer.materials;
        foreach (var mat in materials)
        {
            if (mat.HasProperty("_Timer"))
            {
                shaderGraphMaterial = mat;
                break;
            }
        }
    }

    void Update()
    {
        float rawSin = Mathf.Sin(Time.time * frequency);
        float timeValue = rawSin * 0.5f + 0.5f;

        shaderGraphMaterial.SetFloat("_Timer", timeValue);

        controlledLight.enabled = timeValue > threshold;
    }
}