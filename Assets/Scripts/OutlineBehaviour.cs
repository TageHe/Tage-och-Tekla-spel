using UnityEngine;

public class OutlineBehaviour : MonoBehaviour
{

    LayerMask outlineLayerMask;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        outlineLayerMask = LayerMask.GetMask("Default");
    }

    // Update is called once per frame
    void Update()
    {
        Ray cameraToCursor = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hitInfo;
        if (Physics.Raycast(cameraToCursor, out hitInfo, 100, outlineLayerMask))
        {
            layerMask = LayerMask.GetMask("Outline");
        }
    }
}
