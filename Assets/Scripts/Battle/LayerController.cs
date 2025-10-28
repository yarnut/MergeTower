using UnityEngine;

public class LayerController : MonoBehaviour
{
    void Update()
    {
        float z = -.5f + transform.position.y * 0.001f;
        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, z);
    }
}
