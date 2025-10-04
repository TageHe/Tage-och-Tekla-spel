using UnityEngine;

[ExecuteAlways]
public class ToonLightUpdater : MonoBehaviour
{
    public Light mainLight;
    public Material toonMaterial;

    void Update()
    {
        if (mainLight != null && toonMaterial != null)
        {
            // Direction pointing **towards the light**
            Vector3 lightDir = -mainLight.transform.forward;
            toonMaterial.SetVector("_LightDir", lightDir);
        }
    }
}
