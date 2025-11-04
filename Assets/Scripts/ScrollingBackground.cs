using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    public float speed = 0.1f;

    [SerializeField]
    private Renderer bgRenderer;

    void Update()
    {
        bgRenderer.material.mainTextureOffset += new Vector2(0, speed * Time.deltaTime);
    }
}
